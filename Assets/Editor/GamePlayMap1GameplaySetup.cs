using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Moves the working combat setup from GameLogicTest into the playable forest map.</summary>
public static class GamePlayMap1GameplaySetup
{
    const string MapScenePath = "Assets/Scenes/GamePlayMap1.unity";
    const string TestScenePath = "Assets/Scenes/GameLogicTest.unity";
    const string EnemyPrefabPath = "Assets/Prefabs/Enemies/Enemy_Slime.prefab";

    [MenuItem("Monster Wars/Gameplay/Set up GamePlayMap1")]
    public static void Apply()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Stop Play Mode before changing the gameplay scene.");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Scene mapScene = EditorSceneManager.OpenScene(MapScenePath, OpenSceneMode.Single);
        Scene testScene = default;
        try
        {
            testScene = EditorSceneManager.OpenScene(TestScenePath, OpenSceneMode.Additive);
            EditorSceneManager.SetActiveScene(mapScene);

            Transform mapCanvas = FindTransform(mapScene, "GameCanvas");
            Transform testCanvas = FindTransform(testScene, "GameCanvas");
            GameObject playerObject = FindGameObject(mapScene, "Player");
            if (!mapCanvas || !testCanvas || !playerObject)
                throw new InvalidOperationException("GameCanvas or Player is missing from one of the scenes.");

            playerObject.tag = "Player";
            EditorUtility.SetDirty(playerObject);
            Health playerHealth = playerObject.GetComponent<Health>();
            if (!playerHealth) playerHealth = Undo.AddComponent<Health>(playerObject);
            Mana playerMana = playerObject.GetComponent<Mana>();
            if (!playerMana) playerMana = Undo.AddComponent<Mana>(playerObject);

            foreach (Transform child in testCanvas)
            {
                bool hasCombatBar = child.GetComponentInChildren<UIBar>(true) != null;
                bool isResultPanel = child.name == "WinPanel" || child.name == "GameOverPanel";
                if (!hasCombatBar && !isResultPanel) continue;
                if (mapCanvas.Find(child.name)) continue;

                GameObject clone = UnityEngine.Object.Instantiate(child.gameObject);
                clone.name = child.name;
                SceneManager.MoveGameObjectToScene(clone, mapScene);
                clone.transform.SetParent(mapCanvas, false);
                clone.transform.SetAsLastSibling();
            }

            Transform systems = mapScene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .FirstOrDefault(transform => transform.name == "GameplaySystems");
            GameObject systemsObject = systems ? systems.gameObject : new GameObject("GameplaySystems");
            if (!systems) SceneManager.MoveGameObjectToScene(systemsObject, mapScene);

            EnemySpawner spawner = systemsObject.GetComponent<EnemySpawner>();
            if (!spawner) spawner = Undo.AddComponent<EnemySpawner>(systemsObject);
            ConfigureSpawner(spawner);

            GameManager manager = systemsObject.GetComponent<GameManager>();
            if (!manager) manager = Undo.AddComponent<GameManager>(systemsObject);
            GameObject winPanel = FindDirectChild(mapCanvas, "WinPanel");
            GameObject gameOverPanel = FindDirectChild(mapCanvas, "GameOverPanel");
            ConfigureManager(manager, playerHealth, spawner, gameOverPanel, winPanel);
            BindResultButtons(winPanel, manager);
            BindResultButtons(gameOverPanel, manager);

            EditorSceneManager.MarkSceneDirty(mapScene);
            EditorSceneManager.CloseScene(testScene, false);
            EditorSceneManager.SetActiveScene(mapScene);
            EditorSceneManager.SaveScene(mapScene);
            Debug.Log("GamePlayMap1 now has the GameLogicTest combat setup, player health/mana, HUD bars, and result screens.");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            if (testScene.IsValid() && testScene.isLoaded) EditorSceneManager.CloseScene(testScene, false);
            if (mapScene.IsValid() && mapScene.isLoaded) EditorSceneManager.SetActiveScene(mapScene);
        }
    }

    static void ConfigureSpawner(EnemySpawner spawner)
    {
        GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
        if (!enemyPrefab) throw new InvalidOperationException($"Enemy prefab not found: {EnemyPrefabPath}");

        spawner.transform.position = new Vector3(5f, 1f, 0f);
        var serialized = new SerializedObject(spawner);
        serialized.FindProperty("enemyPrefab").objectReferenceValue = enemyPrefab;
        serialized.FindProperty("totalToSpawn").intValue = 10;
        serialized.FindProperty("maxAlive").intValue = 4;
        serialized.FindProperty("interval").floatValue = 2f;
        serialized.FindProperty("startDelay").floatValue = 1f;
        serialized.FindProperty("areaWidth").floatValue = 20f;
        serialized.FindProperty("rayHeight").floatValue = 10f;
        serialized.FindProperty("groundMask").intValue = 65;
        serialized.FindProperty("spawnLift").floatValue = 0.6f;
        serialized.FindProperty("spawnPoints").arraySize = 0;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(spawner);
    }

    static void ConfigureManager(GameManager manager, Health player, EnemySpawner spawner, GameObject gameOver, GameObject win)
    {
        var serialized = new SerializedObject(manager);
        serialized.FindProperty("player").objectReferenceValue = player;
        serialized.FindProperty("spawner").objectReferenceValue = spawner;
        serialized.FindProperty("gameOverPanel").objectReferenceValue = gameOver;
        serialized.FindProperty("winPanel").objectReferenceValue = win;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(manager);
    }

    static void BindResultButtons(GameObject panel, GameManager manager)
    {
        if (!panel) return;
        panel.SetActive(false);
        foreach (Button button in panel.GetComponentsInChildren<Button>(true))
        {
            string label = button.GetComponentInChildren<TMP_Text>(true)?.text ?? string.Empty;
            string identity = (button.name + " " + label).ToLowerInvariant();
            button.onClick.RemoveAllListeners();
            while (button.onClick.GetPersistentEventCount() > 0)
                UnityEventTools.RemovePersistentListener(button.onClick, button.onClick.GetPersistentEventCount() - 1);
            if (identity.Contains("menu") || identity.Contains("hub") || identity.Contains("trang chủ") || identity.Contains("về sảnh"))
                UnityEventTools.AddPersistentListener(button.onClick, manager.ReturnToHub);
            else
                UnityEventTools.AddPersistentListener(button.onClick, manager.Restart);
            EditorUtility.SetDirty(button);
        }
    }

    static Transform FindTransform(Scene scene, string name)
    {
        return scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .FirstOrDefault(transform => transform.name == name);
    }

    static GameObject FindGameObject(Scene scene, string name)
    {
        Transform found = FindTransform(scene, name);
        return found ? found.gameObject : null;
    }

    static GameObject FindDirectChild(Transform parent, string name)
    {
        Transform found = parent.Find(name);
        return found ? found.gameObject : null;
    }
}
