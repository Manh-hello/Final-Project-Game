using UnityEditor;
using UnityEngine;

/// <summary>Creates simple display prefabs from the three existing player sprite sheets.</summary>
public static class PetPrefabGenerator
{
    [InitializeOnLoadMethod]
    static void GenerateMissingOnProjectOpen()
    {
        EditorApplication.delayCall += () =>
        {
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Players")) return;
            if (System.IO.File.Exists("Assets/Prefabs/Players/Dragon_Pet.prefab") &&
                System.IO.File.Exists("Assets/Prefabs/Players/Wolf_Pet.prefab") &&
                System.IO.File.Exists("Assets/Prefabs/Players/CarnivorousPlant_Pet.prefab")) return;
            Generate();
        };
    }

    [MenuItem("Monster Wars/Generate pet display prefabs")]
    public static void Generate()
    {
        string[] codes = { "Dragon", "Wolf", "CarnivorousPlant" };
        foreach (var code in codes)
        {
            var path = "Assets/Art/Sprites/Characters/Players/" + code + ".png";
            var sprites = AssetDatabase.LoadAllAssetsAtPath(path);
            Sprite sprite = null;
            foreach (var asset in sprites) if (asset is Sprite s) { sprite = s; break; }
            if (sprite == null) { Debug.LogError("No Sprite found at " + path); continue; }
            var root = new GameObject(code);
            root.AddComponent<SpriteRenderer>().sprite = sprite;
            var prefabPath = "Assets/Prefabs/Players/" + code + "_Pet.prefab";
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
        }
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log("Generated pet prefabs for Dragon, Wolf and CarnivorousPlant.");
    }
}
