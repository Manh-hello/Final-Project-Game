using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Loads map progress from the API and writes it into MainMenu's existing MapInfoGroup.</summary>
public sealed class MainMenuMapSelector : MonoBehaviour
{
    const string SelectedMapIndexKey = "mw.selectedMap";
    const string SelectedMapIdKey = "mw.selectedMapId";
    static readonly string[] GameplayScenes = { "GamePlayMap1", "GamePlayMap2", "GamePlayMap3" };
    static MainMenuMapSelector instance;

    [Serializable] class MapList { public MapData[] maps = Array.Empty<MapData>(); }
    [Serializable] class MapData
    {
        public int id = 0;
        public string code = "";
        public string nameVi = "";
        public string description = "";
        public string biome = "";
        public int dangerLevel = 1;
        public int recommendedLevel = 1;
        public int rewardGold = 0;
        public int rewardExp = 0;
        public MapMonster[] monsters = Array.Empty<MapMonster>();
        public MapProgress progress = new MapProgress();
    }
    [Serializable] class MapMonster { public string nameVi = ""; public int totalToSpawn = 0; }
    [Serializable] class MapProgress { public bool isUnlocked = false; public int bestTimeSec = 0; public int timesWon = 0; }
    [Serializable] class SelectMapBody { public int lastMapId; }

    MonsterWarsApiClient api;
    TMP_Text selectedName;
    TMP_Text selectedInfo;
    Button exploreButton;
    MapData[] maps = Array.Empty<MapData>();
    int selectedIndex;
    string boundScenePath;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (instance != null) return;
        var go = new GameObject(nameof(MainMenuMapSelector));
        instance = go.AddComponent<MainMenuMapSelector>();
        DontDestroyOnLoad(go);
    }

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void Start()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.name == "MainMenu" && boundScenePath != activeScene.path)
            OnSceneLoaded(activeScene, LoadSceneMode.Single);
    }

    void OnSceneLoaded(Scene loaded, LoadSceneMode mode)
    {
        if (loaded.name != "MainMenu")
        {
            boundScenePath = "";
            return;
        }
        if (boundScenePath == loaded.path) return;
        boundScenePath = loaded.path;

        api = MonsterWarsApiClient.Ensure();
        BindMapInfoGroup(loaded);
        exploreButton = FindButton(loaded, "EnterButton");
        if (exploreButton != null)
        {
            exploreButton.onClick.RemoveAllListeners();
            exploreButton.onClick.AddListener(ExploreSelectedMap);
        }
        BindMapButtons(loaded);

        selectedIndex = Mathf.Clamp(PlayerPrefs.GetInt(SelectedMapIndexKey, 0), 0, GameplayScenes.Length - 1);
        if (api.TryGetCachedResponse("/api/maps", out var cached)) ApplyMaps(cached, false);
        else ShowMapStatus(api.IsAuthenticated ? "Đang tải dữ liệu bản đồ..." : "Hãy đăng nhập để tải dữ liệu bản đồ.");

        if (api.IsAuthenticated) StartCoroutine(LoadMaps());
    }

    void BindMapInfoGroup(Scene loaded)
    {
        Transform infoGroup = null;
        foreach (GameObject root in loaded.GetRootGameObjects())
        {
            foreach (Transform node in root.GetComponentsInChildren<Transform>(true))
            {
                if (node.name != "MapInfoGroup") continue;
                if (FindDescendant(node, "NameMap") == null || FindDescendant(node, "InfomationMap") == null) continue;
                infoGroup = node;
                break;
            }
            if (infoGroup != null) break;
        }

        if (infoGroup == null)
        {
            Debug.LogError("MainMenu MapInfoGroup is missing NameMap or InfomationMap.");
            return;
        }

        selectedName = FindDescendant(infoGroup, "NameMap")?.GetComponent<TMP_Text>();
        selectedInfo = FindDescendant(infoGroup, "InfomationMap")?.GetComponent<TMP_Text>();
    }

    IEnumerator LoadMaps()
    {
        yield return api.Request("GET", "/api/maps", null, raw => ApplyMaps(raw, true), error =>
        {
            if (maps.Length == 0) ShowMapStatus("Không tải được dữ liệu bản đồ. Hãy thử lại khi API hoạt động.");
        });
    }

    void ApplyMaps(string raw, bool updateSelectedMap)
    {
        MapList response;
        try { response = JsonUtility.FromJson<MapList>(raw); }
        catch (Exception e)
        {
            Debug.LogWarning("Could not parse /api/maps response: " + e.Message);
            if (maps.Length == 0) ShowMapStatus("Dữ liệu bản đồ không hợp lệ.");
            return;
        }

        var validMaps = new List<MapData>();
        if (response?.maps != null)
        {
            foreach (MapData map in response.maps)
            {
                if (map != null && SceneIndex(map.code) >= 0) validMaps.Add(map);
            }
        }
        maps = validMaps.ToArray();
        if (maps.Length == 0)
        {
            ShowMapStatus("API chưa có dữ liệu cho các bản đồ này.");
            SetExploreEnabled(false);
            return;
        }

        int savedMapId = PlayerPrefs.GetInt(SelectedMapIdKey, 0);
        int savedIndex = PlayerPrefs.GetInt(SelectedMapIndexKey, selectedIndex);
        for (int i = 0; i < maps.Length; i++)
        {
            if (maps[i].id == savedMapId) { savedIndex = i; break; }
        }
        selectedIndex = Mathf.Clamp(savedIndex < 0 ? 0 : savedIndex, 0, maps.Length - 1);
        RenderSelectedMap();
    }

    void BindMapButtons(Scene loaded)
    {
        for (int i = 0; i < GameplayScenes.Length; i++)
        {
            Button button = FindButton(loaded, "MapCardHitArea" + (i + 1));
            if (button == null)
            {
                Debug.LogError($"Missing MapCardHitArea{i + 1} on MainCanvas.");
                continue;
            }
            button.onClick.RemoveAllListeners();
            int index = i;
            button.onClick.AddListener(() => SelectMap(index));
        }
    }

    void SelectMap(int index)
    {
        if (maps.Length == 0) return;
        int mapIndex = FindMapIndexForScene(GameplayScenes[Mathf.Clamp(index, 0, GameplayScenes.Length - 1)]);
        if (mapIndex < 0) return;

        selectedIndex = mapIndex;
        PlayerPrefs.SetInt(SelectedMapIndexKey, index);
        PlayerPrefs.SetInt(SelectedMapIdKey, maps[selectedIndex].id);
        PlayerPrefs.Save();
        RenderSelectedMap();

        MapData selected = maps[selectedIndex];
        if (selected.progress != null && selected.progress.isUnlocked && api.IsAuthenticated)
            StartCoroutine(SaveSelectedMap(selected.id));
    }

    public static void RestoreServerSelection(int mapId)
    {
        if (mapId <= 0) return;
        PlayerPrefs.SetInt(SelectedMapIdKey, mapId);
        PlayerPrefs.Save();
        if (instance == null || instance.maps.Length == 0) return;
        int index = instance.FindMapIndexForId(mapId);
        if (index < 0) return;
        instance.selectedIndex = index;
        PlayerPrefs.SetInt(SelectedMapIndexKey, SceneIndex(instance.maps[index].code));
        PlayerPrefs.Save();
        instance.RenderSelectedMap();
    }

    IEnumerator SaveSelectedMap(int mapId)
    {
        string error = null;
        yield return api.Request("PATCH", "/api/me", JsonUtility.ToJson(new SelectMapBody { lastMapId = mapId }), _ => { }, message => error = message);
        if (!string.IsNullOrEmpty(error) && selectedInfo != null)
            selectedInfo.text = BuildMapInfo(maps[selectedIndex]) + "\nLựa chọn chưa đồng bộ với máy chủ.";
    }

    public static void RefreshDifficulty(){ if(instance)instance.RenderSelectedMap(); }

    void RenderSelectedMap()
    {
        if (maps.Length == 0) return;
        selectedIndex = Mathf.Clamp(selectedIndex, 0, maps.Length - 1);
        MapData map = maps[selectedIndex];
        bool unlocked = map.progress != null && map.progress.isUnlocked;
        if (selectedName != null) selectedName.text = string.IsNullOrEmpty(map.nameVi) ? map.code : map.nameVi;
        if (selectedInfo != null)
        {
            selectedInfo.text = BuildMapInfo(map);
            if (!unlocked) selectedInfo.text += "\nYêu cầu: thắng bản đồ trước để mở khóa.";
        }
        SetExploreEnabled(unlocked);

        for (int i = 0; i < GameplayScenes.Length; i++)
        {
            TMP_Text label = FindText(SceneManager.GetActiveScene(), "MapName" + (i + 1));
            if (label != null) label.color = FindMapIndexForScene(GameplayScenes[i]) == selectedIndex
                ? new Color(0.68f, 0.94f, 1f, 1f)
                : Color.white;
        }
    }

    string BuildMapInfo(MapData map)
    {
        string danger = map.dangerLevel <= 1 ? "Thấp" : map.dangerLevel == 2 ? "Trung bình" : map.dangerLevel == 3 ? "Cao" : "Rất cao";
        string unlocked = map.progress != null && map.progress.isUnlocked ? "ĐÃ MỞ" : "CHƯA MỞ";
        string record = map.progress != null && map.progress.timesWon > 0 && map.progress.bestTimeSec > 0
            ? " • Kỷ lục " + TimeSpan.FromSeconds(map.progress.bestTimeSec).ToString(@"mm\:ss")
            : "";
        var monsterNames = new List<string>();
        if (map.monsters != null)
        {
            foreach (MapMonster monster in map.monsters)
                if (monster != null && !string.IsNullOrEmpty(monster.nameVi))
                    monsterNames.Add(monster.nameVi + " ×" + monster.totalToSpawn.ToString(CultureInfo.InvariantCulture));
        }
        string monsters = monsterNames.Count > 0 ? string.Join(", ", monsterNames) : "Chưa có dữ liệu quái";
        string description = string.IsNullOrWhiteSpace(map.description) ? "" : "\n" + map.description.Trim();
        string factor=BattleSession.Difficulty==2?" ×2,25":BattleSession.Difficulty==1?" ×1,5":"";
        string rewardLine = $"THƯỞNG MAP{factor}  •  Gốc {map.rewardExp:N0} EXP, {map.rewardGold:N0} coin{record}";
        if (!string.IsNullOrEmpty(description)) rewardLine += description;
        return $"ĐỘ NGUY HIỂM: {danger} • {unlocked}\nQUÁI THÚ XUẤT HIỆN: {monsters}\n{rewardLine}";
    }

    void ShowMapStatus(string message)
    {
        if (selectedName != null) selectedName.text = "BẢN ĐỒ";
        if (selectedInfo != null) selectedInfo.text = message;
        SetExploreEnabled(false);
    }

    void SetExploreEnabled(bool enabled)
    {
        if (exploreButton == null) return;
        exploreButton.interactable = enabled;
    }

    void ExploreSelectedMap()
    {
        if (maps.Length == 0) return;
        MapData map = maps[Mathf.Clamp(selectedIndex, 0, maps.Length - 1)];
        if (map.progress == null || !map.progress.isUnlocked)
        {
            if (selectedInfo != null && !selectedInfo.text.Contains("CHƯA MỞ"))
                selectedInfo.text += "\nBản đồ chưa được mở khóa.";
            return;
        }

        if (map.code == "GamePlayMap1")
            SceneLoader.Load("GamePlayMap1", "LoadingMap1Scene");
        else if (map.code == "GamePlayMap2")
            SceneLoader.Load("GamePlayMap2", "LoadingMap2Scene");
        else if (map.code == "GamePlayMap3")
            SceneLoader.Load("GamePlayMap3", "LoadingMap3Scene");
        else
            ShowMapStatus("Bản đồ này chưa có màn hình tải tương ứng.");
    }

    int FindMapIndexForScene(string sceneName)
    {
        for (int i = 0; i < maps.Length; i++)
            if (string.Equals(maps[i].code, sceneName, StringComparison.Ordinal)) return i;
        return -1;
    }

    int FindMapIndexForId(int mapId)
    {
        for (int i = 0; i < maps.Length; i++)
            if (maps[i].id == mapId) return i;
        return -1;
    }

    static int SceneIndex(string code)
    {
        for (int i = 0; i < GameplayScenes.Length; i++)
            if (string.Equals(GameplayScenes[i], code, StringComparison.Ordinal)) return i;
        return -1;
    }

    static Transform FindDescendant(Transform root, string name)
    {
        if (root == null) return null;
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            if (child.name == name) return child;
        return null;
    }

    static Button FindButton(Scene scene, string objectName)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == objectName) return child.GetComponent<Button>();
        }
        return null;
    }

    static TMP_Text FindText(Scene scene, string objectName)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name != objectName) continue;
                return child.GetComponent<TMP_Text>() ?? child.GetComponentInChildren<TMP_Text>(true);
            }
        }
        return null;
    }
}
