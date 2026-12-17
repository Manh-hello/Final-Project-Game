using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Integrates the forest with the current gameplay scene without replacing its player or skills.</summary>
public static class ForestMapIntegration
{
    const string MapPath = "Assets/Prefabs/Environment/ForestMap_Designed.prefab";

    [MenuItem("Tools/Forest Map/Integrate with current GamePlayMap1")]
    public static void Integrate()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play mode before integrating the map.");
        var scene = SceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/GamePlayMap1.unity") throw new InvalidOperationException("Open GamePlayMap1 first.");
        var roots = scene.GetRootGameObjects();
        var map = roots.FirstOrDefault(g => g.name == "ForestMap_Designed");
        if (!map)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(MapPath);
            if (!asset) throw new InvalidOperationException("Forest map and prefab are both missing.");
            map = (GameObject)PrefabUtility.InstantiatePrefab(asset, scene);
            Undo.RegisterCreatedObjectUndo(map, "Restore forest map");
        }
        var player = roots.FirstOrDefault(g => g.activeSelf && g.GetComponent<PlayerController2D>());
        if (!player) throw new InvalidOperationException("The current Dragon player was not found; no player will be replaced.");
        var camera = roots.Select(g => g.GetComponent<Camera>()).FirstOrDefault(c => c);
        if (!camera) throw new InvalidOperationException("Main Camera is missing.");

        Undo.RegisterFullObjectHierarchyUndo(map, "Integrate forest layers");
        map.SetActive(true);
        map.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        map.transform.localScale = Vector3.one;
        foreach (var renderer in map.GetComponentsInChildren<SpriteRenderer>(true))
        {
            string layer;
            if (renderer.transform.IsChildOf(map.transform.Find("01_DistantForest_NoCollision"))) layer = "Background";
            else if (renderer.transform.IsChildOf(map.transform.Find("02_Midground_NoCollision"))) layer = "Midground";
            else if (renderer.name.StartsWith("Canopy_") || renderer.name.StartsWith("Vine_")) layer = "Foreground";
            else layer = "Ground";
            renderer.sortingLayerName = layer;
        }
        foreach (var collider in map.GetComponentsInChildren<Collider2D>(true)) collider.gameObject.layer = LayerMask.NameToLayer("Ground");
        if (PrefabUtility.IsPartOfPrefabInstance(map) && PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(map) == MapPath)
            PrefabUtility.ApplyPrefabInstance(map, InteractionMode.AutomatedAction);
        else
            PrefabUtility.SaveAsPrefabAssetAndConnect(map, MapPath, InteractionMode.AutomatedAction);

        var legacy = roots.FirstOrDefault(g => g.name == "Environment");
        if (legacy) { Undo.RecordObject(legacy, "Hide earlier draft layout"); legacy.SetActive(false); }
        var wolf = roots.FirstOrDefault(g => g.name == "Player_Wolf");
        if (wolf) { Undo.RecordObject(wolf, "Keep test wolf inactive"); wolf.SetActive(false); }

        // Keep the existing flight controller, skill slots, muzzle transforms and UI callbacks intact.
        Undo.RecordObject(player.transform, "Place current player at forest entrance");
        player.transform.position = new Vector3(1, 0.82f, 0);
        var sprite = player.GetComponent<SpriteRenderer>();
        if (sprite) { Undo.RecordObject(sprite, "Sort player in front of terrain"); sprite.sortingLayerName = "Characters"; sprite.sortingOrder = 10; }
        var body = player.GetComponent<Rigidbody2D>();
        var noFriction = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Art/Materials/Environment/Player_NoFriction.physicsMaterial2D");
        if (body)
        {
            Undo.RecordObject(body, "Configure map flight collisions");
            body.gravityScale = 0;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.sharedMaterial = noFriction;
        }
        foreach (var collider in player.GetComponents<Collider2D>()) { Undo.RecordObject(collider, "Remove terrain friction"); collider.sharedMaterial = noFriction; }
        var capsule = player.GetComponent<CapsuleCollider2D>();
        if (capsule)
        {
            // A vertical capsule wider than its height expands vertically in Unity.
            // Match the idle feet at local Y=-0.8, excluding transparent sprite margins and the tail.
            Undo.RecordObject(capsule, "Fit Dragon collision to body and feet");
            capsule.direction = CapsuleDirection2D.Vertical;
            capsule.size = new Vector2(1.25f, 1.5f);
            capsule.offset = new Vector2(0, -0.05f);
        }

        var walls = roots.FirstOrDefault(g => g.name == "Walls");
        if (!walls) { walls = new GameObject("Walls"); Undo.RegisterCreatedObjectUndo(walls, "Create map boundaries"); }
        Undo.RegisterFullObjectHierarchyUndo(walls, "Fit boundaries to the full forest");
        walls.SetActive(true); walls.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); walls.transform.localScale = Vector3.one;
        Boundary(walls.transform, "WallLeft", new Vector2(-5.5f, 4.5f), new Vector2(1, 17));
        Boundary(walls.transform, "WallRight", new Vector2(107.5f, 4.5f), new Vector2(1, 17));
        Boundary(walls.transform, "MapFloor", new Vector2(51, -3.5f), new Vector2(114, 1));
        Boundary(walls.transform, "MapCeiling", new Vector2(51, 12.5f), new Vector2(114, 1));

        Undo.RecordObject(camera, "Restore forest camera framing");
        Undo.RecordObject(camera.transform, "Restore forest camera framing");
        camera.orthographic = true; camera.orthographicSize = 5.1f;
        camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(0.10f, 0.23f, 0.28f, 1);
        camera.transform.position = new Vector3(4, 3, -10); camera.transform.rotation = Quaternion.identity;
        var follow = camera.GetComponent<ForestCameraFollow>();
        if (!follow) follow = Undo.AddComponent<ForestCameraFollow>(camera.gameObject);
        Undo.RecordObject(follow, "Follow current Dragon player");
        follow.target = player.transform; follow.mapMin = new Vector2(-5, -3); follow.mapMax = new Vector2(107, 12);
        follow.SnapToTarget();
        foreach (var go in new[] { player, camera.gameObject, walls })
            foreach (var component in go.GetComponents<Component>()) if (component) EditorUtility.SetDirty(component);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save integrated scene.");
        Selection.activeGameObject = map;
        Debug.Log("Forest integrated: reusable map prefab, full-width boundaries, Dragon skills and UI preserved.");
    }

    static void Boundary(Transform parent, string name, Vector2 position, Vector2 size)
    {
        var child = parent.Find(name);
        if (!child) { var go = new GameObject(name); child = go.transform; child.SetParent(parent, false); }
        child.gameObject.SetActive(true); child.localPosition = new Vector3(position.x, position.y, 0);
        child.localRotation = Quaternion.identity; child.localScale = Vector3.one;
        child.gameObject.layer = LayerMask.NameToLayer("Ground");
        var collider = child.GetComponent<BoxCollider2D>(); if (!collider) collider = child.gameObject.AddComponent<BoxCollider2D>();
        collider.enabled = true; collider.isTrigger = false; collider.offset = Vector2.zero; collider.size = size;
    }
}
