using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Creates two standalone maps from the approved artwork, preserving Map1 gameplay and UI.</summary>
public static class BiomeMapBuilder
{
    static readonly string[] Terrain = "Ground_Left Ground_Center Ground_Right Ground_Short Ground_Long Ground_Pillar Ground_RampUp Ground_RampDown Ground_TallPillar Ground_Ledge Ground_Special Ground_Bank".Split(' ');
    static readonly string[] DesertProps = "Cactus_Tall Cactus_Round Palm_Dry Shrub_Dry Tumbleweed Pebbles Boulder Rock_Spire Crystal_Small Crystal_Large Ore_Amber Mineral_Salt Fossil_Skull Fossil_Ribs Arch_Sandstone Oasis_Pool Succulent Sand_Wisp".Split(' ');
    static readonly string[] SnowProps = "Pine_Tall Pine_Medium Pine_Small Boulder_Snow Rock_Jagged Rock_Icy Snowdrift Icicles Crystal_Small Crystal_Large Ore_Sapphire Frost_Flower Berry_Bush Branch_Frozen Waterfall_Frozen Pond_Frozen Ice_Spikes Snow_Sparkles".Split(' ');
    const float Left = -5;
    const string BaseScene = "Assets/Scenes/GamePlayMap1.unity";
    static Material material;
    static Dictionary<string, GameObject> bank;
    static System.Random random;
    static float right;
    static bool snow;
    static string biome;
    static Transform groundGroup, detailGroup, effectGroup;
    static int instanceCount;

    [MenuItem("Tools/Biome Maps/Build Desert and Snow")]
    public static void BuildAll()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play mode first.");
        var source = SceneManager.GetActiveScene();
        if (source.path != BaseScene || source.isDirty) throw new InvalidOperationException("Open the saved GamePlayMap1 before building.");
        foreach (var path in new[] { "Assets/Scenes/GamePlayMap2.unity", "Assets/Scenes/GamePlayMap3.unity" })
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path)) throw new InvalidOperationException("Scene already exists: " + path);
        var forest = source.GetRootGameObjects().First(g => g.name == "ForestMap_Designed").transform.Find("03_Ground_WithColliders");
        float forestWidth = forest.GetComponentsInChildren<Collider2D>().Max(c => c.bounds.max.x) - forest.GetComponentsInChildren<Collider2D>().Min(c => c.bounds.min.x);
        if (forestWidth > 136) throw new InvalidOperationException("Forest is wider than planned new maps; increase new map dimensions first.");
        Folder("Assets/Art/Sprites/Environment/Desert"); Folder("Assets/Art/Sprites/Environment/Snow");
        Folder("Assets/Prefabs/Environment/Desert"); Folder("Assets/Prefabs/Environment/Snow");
        material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Materials/Environment/Forest_Unlit.mat");
        if (!material) throw new InvalidOperationException("Shared unlit sprite material missing.");
        BuildAssets("Desert", false); BuildAssets("Snow", true);
        if (!EditorSceneManager.SaveScene(source, "Assets/Scenes/GamePlayMap2.unity", true) || !EditorSceneManager.SaveScene(source, "Assets/Scenes/GamePlayMap3.unity", true))
            throw new InvalidOperationException("Could not create standalone scene copies.");
        BuildMap("Assets/Scenes/GamePlayMap2.unity", "Desert", 131, false);
        BuildMap("Assets/Scenes/GamePlayMap3.unity", "Snow", 143, true);
        var scenes = EditorBuildSettings.scenes.ToList();
        foreach (string path in new[] { "Assets/Scenes/GamePlayMap2.unity", "Assets/Scenes/GamePlayMap3.unity" })
            if (!scenes.Any(s => s.path == path)) scenes.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/Scenes/GamePlayMap2.unity");
        Debug.Log("Built Desert (136 units) and Snow (148 units); measured forest width=" + forestWidth + ".");
    }

    static void Folder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/'); Folder(path.Substring(0, slash)); AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
    }

    static void CopyArt(string name, string suffix)
    {
        string target = "Assets/Art/Sprites/Environment/" + name + "/" + name + "_" + suffix + ".png";
        if (File.Exists(target)) return;
        File.Copy("Art/MapPacks/" + name + "/" + name + "_" + suffix + ".png", target);
        AssetDatabase.ImportAsset(target);
    }

    static void BuildAssets(string name, bool isSnow)
    {
        CopyArt(name, "Atlas"); CopyArt(name, "Background");
        string path = "Assets/Art/Sprites/Environment/" + name + "/" + name + "_Atlas.png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = 100; importer.alphaIsTransparency = true; importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Bilinear; importer.wrapMode = TextureWrapMode.Clamp;
        importer.maxTextureSize = 2048; importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.isReadable = true; importer.SaveAndReimport();
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path); var pixels = texture.GetPixels32();
        int w = texture.width, h = texture.height; var labels = new int[w * h];
        var factories = new SpriteDataProviderFactories(); factories.Init();
        var provider = factories.GetSpriteEditorDataProviderFromObject(importer); provider.InitSpriteEditorDataProvider();
        var previous = provider.GetSpriteRects().ToDictionary(r => r.name, r => r.spriteID);
        var rects = new List<SpriteRect>(); var outlines = new Dictionary<GUID, List<Vector2[]>>();
        var names = Terrain.Concat(isSnow ? SnowProps : DesertProps).ToArray();
        for (int index = 0; index < 30; index++)
        {
            int col = index % 6, row = index / 6;
            var cell = new RectInt(col * w / 6, h - (row + 1) * h / 5, (col + 1) * w / 6 - col * w / 6, (row + 1) * h / 5 - row * h / 5);
            var component = LargestComponent(pixels, w, cell);
            if (component.Count < 20) throw new InvalidOperationException("Empty sprite cell: " + name + "/" + names[index]);
            foreach (int p in component) labels[p] = index + 1;
            int minX = component.Min(p => p % w), maxX = component.Max(p => p % w), minY = component.Min(p => p / w), maxY = component.Max(p => p / w);
            var rect = new RectInt(Math.Max(cell.x, minX - 1), Math.Max(cell.y, minY - 1), 0, 0);
            rect.width = Math.Min(cell.xMax, maxX + 2) - rect.x; rect.height = Math.Min(cell.yMax, maxY + 2) - rect.y;
            GUID id = previous.ContainsKey(names[index]) ? previous[names[index]] : GUID.Generate();
            rects.Add(new SpriteRect { name = names[index], rect = new Rect(rect.x, rect.y, rect.width, rect.height), alignment = SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0), spriteID = id });
            outlines[id] = ForestMapBuilder.GetSpriteOutlines(rect, component, labels, w, h, index + 1);
        }
        provider.SetSpriteRects(rects.ToArray());
        provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
        var outlineProvider = provider.GetDataProvider<ISpriteOutlineDataProvider>();
        foreach (var item in outlines) outlineProvider.SetOutlines(item.Key, item.Value);
        provider.Apply(); importer.SaveAndReimport(); importer.isReadable = false; importer.SaveAndReimport();
        var ice = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Art/Materials/Environment/Snow_Ice.physicsMaterial2D");
        if (isSnow && !ice) { ice = new PhysicsMaterial2D("Snow_Ice") { friction = 0.02f, bounciness = 0 }; AssetDatabase.CreateAsset(ice, "Assets/Art/Materials/Environment/Snow_Ice.physicsMaterial2D"); }
        foreach (var sprite in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>())
        {
            var go = new GameObject(sprite.name); var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = sprite; sr.sharedMaterial = material;
            sr.sortingLayerName = "Ground";
            if (sprite.name.StartsWith("Ground_"))
            {
                go.layer = LayerMask.NameToLayer("Ground");
                float width = sprite.rect.width / 100, height = sprite.rect.height / 100;
                if (sprite.name.Contains("Ramp"))
                {
                    var collider = go.AddComponent<PolygonCollider2D>();
                    float l = height * (sprite.name.EndsWith("Up") ? 0.35f : 0.87f), r = height * (sprite.name.EndsWith("Up") ? 0.87f : 0.35f);
                    collider.points = new[] { new Vector2(-width * 0.47f, height * 0.12f), new Vector2(width * 0.47f, height * 0.12f), new Vector2(width * 0.47f, r), new Vector2(-width * 0.47f, l) };
                }
                else
                {
                    var collider = go.AddComponent<BoxCollider2D>(); collider.size = new Vector2(width * 0.97f, height * 0.58f); collider.offset = new Vector2(0, height * 0.57f);
                    if (isSnow && sprite.name == "Ground_Special") collider.sharedMaterial = ice;
                }
            }
            if (sprite.name == "Snow_Sparkles" || sprite.name == "Sand_Wisp")
            {
                var ambient = go.AddComponent<ForestAmbient>(); ambient.amplitude = 0.08f; ambient.speed = 0.6f; ambient.floatVertically = isSnow;
            }
            PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Environment/" + name + "/" + sprite.name + ".prefab"); UnityEngine.Object.DestroyImmediate(go);
        }
        var bg = (TextureImporter)AssetImporter.GetAtPath("Assets/Art/Sprites/Environment/" + name + "/" + name + "_Background.png");
        bg.textureType = TextureImporterType.Sprite; bg.spriteImportMode = SpriteImportMode.Single; bg.spritePixelsPerUnit = 100;
        bg.mipmapEnabled = false; bg.filterMode = FilterMode.Bilinear; bg.wrapMode = TextureWrapMode.Clamp; bg.maxTextureSize = 2048;
        bg.textureCompression = TextureImporterCompression.Uncompressed; bg.SaveAndReimport();
    }

    static List<int> LargestComponent(Color32[] pixels, int w, RectInt cell)
    {
        var visited = new HashSet<int>(); var queue = new Queue<int>(); var best = new List<int>();
        for (int y = cell.y; y < cell.yMax; y++) for (int x = cell.x; x < cell.xMax; x++)
        {
            int seed = y * w + x; if (pixels[seed].a < 64 || !visited.Add(seed)) continue;
            var component = new List<int>(); queue.Enqueue(seed);
            while (queue.Count > 0)
            {
                int p = queue.Dequeue(), cx = p % w, cy = p / w; component.Add(p);
                foreach (var d in new[] { -1, 1, -w, w })
                {
                    int n = p + d, nx = n % w, ny = n / w;
                    if (nx < cell.x || nx >= cell.xMax || ny < cell.y || ny >= cell.yMax || Math.Abs(nx - cx) > 1 || pixels[n].a < 64 || !visited.Add(n)) continue;
                    queue.Enqueue(n);
                }
            }
            if (component.Count > best.Count) best = component;
        }
        return best;
    }

    static void BuildMap(string path, string name, float end, bool isSnow)
    {
        var scene = EditorSceneManager.OpenScene(path);
        foreach (var root in scene.GetRootGameObjects())
            if (new[] { "ForestMap_Designed", "Environment", "Player_Wolf", "Walls" }.Contains(root.name)) UnityEngine.Object.DestroyImmediate(root);
        biome = name; snow = isSnow; right = end; instanceCount = 0; random = new System.Random(isSnow ? 3029 : 2029);
        bank = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/Environment/" + name }).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<GameObject>).ToDictionary(g => g.name);
        var map = new GameObject(name + "Map_Designed");
        groundGroup = Group(map.transform, "01_Ground_WithColliders");
        detailGroup = Group(map.transform, "02_Decorations"); effectGroup = Group(map.transform, "03_AmbientEffects");
        var markers = Group(map.transform, "04_GameplayMarkers");
        var backdrop = new GameObject(name + "_DistantBackground"); backdrop.transform.SetParent(map.transform, false);
        var backgroundRenderer = backdrop.AddComponent<SpriteRenderer>(); backgroundRenderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Sprites/Environment/" + name + "/" + name + "_Background.png");
        backgroundRenderer.sharedMaterial = material; backgroundRenderer.sortingLayerName = "Background"; backgroundRenderer.sortingOrder = -100;
        var background = backdrop.AddComponent<BiomeBackdrop>(); background.levelCenterX = (Left + right) * 0.5f;
        if (isSnow) SnowLayout(); else DesertLayout();
        Marker(markers, "PlayerSpawn", new Vector3(1, 0.82f, 0));
        Marker(markers, "Checkpoint_One", new Vector3(isSnow ? 48 : 44, 1.2f, 0));
        Marker(markers, "Checkpoint_Two", new Vector3(isSnow ? 103 : 95, 1.2f, 0));
        Marker(markers, "LevelExit", new Vector3(right - 4, 1, 0));
        Marker(markers, "Zone_01_Entrance", new Vector3(8, 0, 0));
        Marker(markers, isSnow ? "Zone_02_FrozenBasin" : "Zone_02_FossilCanyon", new Vector3(43, 0, 0));
        Marker(markers, isSnow ? "Zone_03_CrystalRidge" : "Zone_03_AmberMesa", new Vector3(85, 0, 0));
        Marker(markers, isSnow ? "Zone_04_FrozenFalls" : "Zone_04_Oasis", new Vector3(right - 15, 0, 0));
        PrefabUtility.SaveAsPrefabAssetAndConnect(map, "Assets/Prefabs/Environment/" + name + "Map_Designed.prefab", InteractionMode.AutomatedAction);
        var camera = scene.GetRootGameObjects().Select(g => g.GetComponent<Camera>()).First(c => c);
        var player = scene.GetRootGameObjects().First(g => g.GetComponent<PlayerController2D>());
        player.transform.position = new Vector3(1, 0.82f, 0);
        var follow = camera.GetComponent<ForestCameraFollow>(); follow.target = player.transform; follow.mapMin = new Vector2(Left, -3); follow.mapMax = new Vector2(right, 13);
        camera.orthographicSize = 5.1f; follow.SnapToTarget();
        background.viewCamera = camera; background.FitToCamera(); PrefabUtility.RecordPrefabInstancePropertyModifications(background);
        // Camera references remain scene overrides, so each map prefab is reusable in another scene.
        PrefabUtility.RecordPrefabInstancePropertyModifications(backdrop.transform);
        var walls = new GameObject("Walls");
        Wall(walls.transform, "WallLeft", new Vector2(Left - 0.5f, 5), new Vector2(1, 17));
        Wall(walls.transform, "WallRight", new Vector2(right + 0.5f, 5), new Vector2(1, 17));
        Wall(walls.transform, "MapFloor", new Vector2((Left + right) / 2, -3.5f), new Vector2(right - Left + 2, 1));
        Wall(walls.transform, "MapCeiling", new Vector2((Left + right) / 2, 13.5f), new Vector2(right - Left + 2, 1));
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        Debug.Log(name + ": width=" + (right - Left) + ", placed=" + instanceCount + ", terrain colliders=" + groundGroup.GetComponentsInChildren<Collider2D>().Length);
    }

    static void DesertLayout()
    {
        Stretch(-5, 38, 0, "Ground_Center"); Stretch(40, 75, 0, "Ground_Center"); Stretch(77, 107, 0, "Ground_Center"); Stretch(110, right, 0, "Ground_Center");
        Platform("Ground_Short", 39, 0.5f, 1.2f); Platform("Ground_Pillar", 76, 0.75f, 1.2f); Platform("Ground_Short", 108.5f, 0.5f, 1.5f);
        float[] x = { 24, 48, 59, 84, 92, 101, 119, 127 }; float[] y = { 1.5f, 1.8f, 3.2f, 1.7f, 3, 1.8f, 1.5f, 2.8f };
        for (int i = 0; i < x.Length; i++) { Platform(i % 3 == 1 ? "Ground_Long" : "Ground_Short", x[i], y[i], 1.5f); Place(i % 2 == 0 ? "Crystal_Small" : "Mineral_Salt", detailGroup, x[i] + .6f, y[i], .65f, 2); }
        foreach (float p in new[] { -2.5f, 30, 68, 104, 128 }) Place("Cactus_Tall", detailGroup, p, 0.02f, 1.6f, -2);
        foreach (float p in new[] { 15f, 52, 86, 123 }) Place("Cactus_Round", detailGroup, p, 0.01f, 1.1f, 2);
        Place("Palm_Dry", detailGroup, 20, 0.01f, 2.2f, -5); Pool("Oasis_Pool", 22, 1.8f);
        Place("Fossil_Skull", detailGroup, 46, 0.02f, 2.1f, -4); Place("Fossil_Ribs", detailGroup, 50.5f, 0.02f, 2.4f, -5);
        Place("Arch_Sandstone", detailGroup, 62, 0, 2.6f, -6);
        Place("Crystal_Large", detailGroup, 86, 0.01f, 1.65f, -2); Place("Ore_Amber", detailGroup, 90, 0.01f, 1.4f, -1);
        Place("Palm_Dry", detailGroup, 119, 0.01f, 2.1f, -5); Pool("Oasis_Pool", 122, 2);
        string[] small = { "Pebbles", "Shrub_Dry", "Succulent", "Tumbleweed", "Mineral_Salt", "Crystal_Small", "Boulder" };
        for (int i = 0; i < 42; i++) { float p = Rand(-4, right - 1); if (Gap(p)) continue; Place(small[i % small.Length], detailGroup, p, .01f, Rand(.45f, .85f), i % 2 == 0 ? -2 : 3, i % 3 == 0); }
        foreach (float p in new[] { 36f, 73, 105 }) Place("Rock_Spire", detailGroup, p, 0, 1.8f, -6);
        for (int i = 0; i < 12; i++) Place("Sand_Wisp", effectGroup, Rand(0, right), Rand(.3f, .8f), Rand(.6f, 1), 5);
        Platform("Ground_RampUp", 58, 1.1f, 1.4f); Platform("Ground_RampDown", 97, 1.0f, 1.4f);
    }

    static void SnowLayout()
    {
        Stretch(-5, 31, 0, "Ground_Center"); Stretch(31, 43, 0, "Ground_Special"); Stretch(45, 66, 0, "Ground_Special");
        Stretch(68, 100, 0, "Ground_Center"); Stretch(102, 121, 0, "Ground_Center"); Stretch(121, right, 0, "Ground_Special");
        Platform("Ground_Special", 44, .5f, 1.15f); Platform("Ground_Special", 67, .6f, 1.15f); Platform("Ground_Short", 101, .7f, 1.2f);
        float[] x = { 12, 18, 24, 38, 51, 58, 76, 82, 88, 94, 113, 120, 128, 136 };
        float[] y = { 1.7f, 3.0f, 1.8f, 2, 1.8f, 3.3f, 1.7f, 3, 4.3f, 2.0f, 1.7f, 3, 1.9f, 3.3f };
        for (int i = 0; i < x.Length; i++)
        {
            Platform(i % 3 == 0 ? "Ground_Special" : "Ground_Long", x[i], y[i], 1.4f);
            Place(i % 2 == 0 ? "Crystal_Small" : "Frost_Flower", detailGroup, x[i] + .5f, y[i], .65f, 3);
            if (i % 3 == 1) Place("Icicles", detailGroup, x[i] - .1f, y[i] - 1.25f, .7f, 2);
        }
        for (int i = 0; i < 23; i++)
        {
            float p = -3 + i * 6.4f; if (Gap(p) || (p > 32 && p < 61)) continue;
            Place(i % 3 == 0 ? "Pine_Tall" : "Pine_Medium", detailGroup, p, 0, Rand(1.6f, 2.2f), -8, i % 2 == 0);
        }
        Place("Pine_Tall", detailGroup, -4, 0, 2.4f, -5); Place("Pine_Tall", detailGroup, right - 2, 0, 2.3f, -5);
        Pool("Pond_Frozen", 44, 2.3f); Pool("Pond_Frozen", 67, 1.7f);
        Place("Waterfall_Frozen", detailGroup, 118, 0, 2.8f, -5);
        Place("Rock_Jagged", detailGroup, 122, 0, 2, -6);
        string[] small = { "Snowdrift", "Boulder_Snow", "Rock_Icy", "Berry_Bush", "Ice_Spikes", "Frost_Flower", "Pine_Small" };
        for (int i = 0; i < 68; i++) { float p = Rand(-4, right - 1); if (Gap(p)) continue; Place(small[i % small.Length], detailGroup, p, .01f, Rand(.5f, 1.0f), i % 4 == 0 ? 4 : -3, i % 2 == 0); }
        foreach (float p in new[] { 9f, 28, 70, 79, 90, 108, 131, 140 })
        {
            Place("Crystal_Large", detailGroup, p, .01f, 1.2f, -2); Place("Ore_Sapphire", detailGroup, p + 1.5f, .01f, .9f, 1);
        }
        Place("Branch_Frozen", detailGroup, 29, .01f, 1.5f, -3); Place("Branch_Frozen", detailGroup, 109, .01f, 1.3f, -3);
        for (int i = 0; i < 46; i++) Place("Snow_Sparkles", effectGroup, Rand(-3, right), Rand(.5f, 7), Rand(.18f, .4f), 8);
        Platform("Ground_RampUp", 74, 1, 1.5f); Platform("Ground_RampDown", 98, 1, 1.5f);
    }

    static bool Gap(float x) { return snow ? (x > 43 && x < 45) || (x > 66 && x < 68) || (x > 100 && x < 102) : (x > 38 && x < 40) || (x > 75 && x < 77) || (x > 107 && x < 110); }
    static float Rand(float min, float max) { return min + (float)random.NextDouble() * (max - min); }
    static Transform Group(Transform parent, string name) { var g = new GameObject(name); g.transform.SetParent(parent, false); return g.transform; }
    static void Marker(Transform parent, string name, Vector3 position) { var g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.localPosition = position; }
    static GameObject Place(string name, Transform parent, float x, float y, float scale, int order, bool flip = false)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(bank[name], parent);
        go.transform.localPosition = new Vector3(x, y, 0); go.transform.localScale = new Vector3(scale, scale, 1);
        var sr = go.GetComponent<SpriteRenderer>(); sr.sortingOrder = order; sr.flipX = flip;
        var ambient = go.GetComponent<ForestAmbient>(); if (ambient) ambient.phase = Rand(0, 6.28f);
        instanceCount++; return go;
    }
    static void Platform(string name, float x, float top, float scale)
    {
        var prefab = bank[name]; var collider = prefab.GetComponent<Collider2D>();
        float localTop = collider is BoxCollider2D ? ((BoxCollider2D)collider).offset.y + ((BoxCollider2D)collider).size.y * .5f : prefab.GetComponent<SpriteRenderer>().sprite.rect.height / 100 * .87f;
        Place(name, groundGroup, x, top - localTop * scale, scale, 0);
    }
    static void Pool(string name, float x, float scale)
    {
        float height = bank[name].GetComponent<SpriteRenderer>().sprite.rect.height / 100f;
        Place(name, detailGroup, x, .04f - height * scale * (snow ? .72f : .6f), scale, snow ? -1 : 1);
    }
    static void Stretch(float start, float end, float top, string tile)
    {
        var prefab = bank[tile]; var collider = prefab.GetComponent<BoxCollider2D>();
        float width = collider.size.x, height = collider.offset.y + collider.size.y * .5f;
        int count = Mathf.CeilToInt((end - start) / 4.8f); float step = (end - start) / count;
        for (int i = 0; i < count; i++)
        {
            var go = Place(tile, groundGroup, start + step * (i + .5f), top - height * 1.5f, 1.5f, 0);
            go.transform.localScale = new Vector3((step + .04f) / width, 1.5f, 1);
        }
    }
    static void Wall(Transform parent, string name, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.localPosition = new Vector3(position.x, position.y, 0);
        go.layer = LayerMask.NameToLayer("Ground"); go.AddComponent<BoxCollider2D>().size = size;
    }
}
