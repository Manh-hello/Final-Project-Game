using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Connects the three map illustrations and the existing map info panel.</summary>
public sealed class MainMenuMapSelector : MonoBehaviour
{
    const string SelectedMapKey = "mw.selectedMap";
    static MainMenuMapSelector instance;

    readonly string[] mapNames = { "Rừng nguyên sinh", "Sa mạc tử địa", "Băng nguyên" };
    readonly string[] descriptions =
    {
        "ĐỘ NGUY HIỂM: Thấp\nQUÁI THÚ XUẤT HIỆN: Slime, Sói, Cây ăn thịt\nPHẦN THƯỞNG: EXP, Đá tiến hóa",
        "ĐỘ NGUY HIỂM: Trung bình\nQUÁI THÚ XUẤT HIỆN: Bọ cạp, Thằn lằn cát, Golem\nPHẦN THƯỞNG: EXP, Vàng, Đá tiến hóa",
        "ĐỘ NGUY HIỂM: Cao\nQUÁI THÚ XUẤT HIỆN: Sói băng, Người tuyết, Rồng băng\nPHẦN THƯỞNG: EXP, Vật phẩm hiếm, Đá tiến hóa"
    };
    readonly string[] scenes = { "GamePlayMap1", "GamePlayMap2", "GamePlayMap3" };
    TMP_Text selectedName;
    TMP_Text selectedInfo;
    Button exploreButton;
    int selectedIndex;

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
    void Start() => OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "MainMenu") return;
        selectedName = FindText("NameMap");
        selectedInfo = FindText("InfomationMap");
        exploreButton = FindButton("EnterButton");
        if (exploreButton != null)
        {
            exploreButton.onClick.RemoveAllListeners();
            exploreButton.onClick.AddListener(ExploreSelectedMap);
        }

        BindMapButtons();
        selectedIndex = Mathf.Clamp(PlayerPrefs.GetInt(SelectedMapKey, 0), 0, scenes.Length - 1);
        SelectMap(selectedIndex);
    }

    void BindMapButtons()
    {
        for (int i = 0; i < scenes.Length; i++)
        {
            string objectName = "MapCardHitArea" + (i + 1);
            var button = FindButton(objectName);
            if (button == null)
            {
                Debug.LogError($"Missing {objectName} on MainCanvas. Run the MainMenu map hit-area setup once in the Editor.");
                continue;
            }

            button.onClick.RemoveAllListeners();
            int index = i;
            button.onClick.AddListener(() => SelectMap(index));
        }
    }

    void SelectMap(int index)
    {
        selectedIndex = Mathf.Clamp(index, 0, scenes.Length - 1);
        PlayerPrefs.SetInt(SelectedMapKey, selectedIndex);
        PlayerPrefs.Save();
        if (selectedName != null) selectedName.text = mapNames[selectedIndex];
        if (selectedInfo != null) selectedInfo.text = descriptions[selectedIndex];

        var cardName = FindText("MapName" + (selectedIndex + 1));
        if (cardName != null) cardName.color = new Color(0.68f, 0.94f, 1f, 1f);
        for (int i = 0; i < 3; i++)
        {
            if (i == selectedIndex) continue;
            var label = FindText("MapName" + (i + 1));
            if (label != null) label.color = Color.white;
        }
    }

    void ExploreSelectedMap()
    {
        string loadingScene = selectedIndex == 0 ? "LoadingMap1Scene" : "LoadingScene";
        SceneLoader.Load(scenes[selectedIndex], loadingScene);
    }

    static TMP_Text FindText(string objectName)
    {
        var go = GameObject.Find(objectName);
        return go != null ? go.GetComponent<TMP_Text>() ?? go.GetComponentInChildren<TMP_Text>(true) : null;
    }

    static Button FindButton(string objectName)
    {
        var go = GameObject.Find(objectName);
        return go != null ? go.GetComponent<Button>() : null;
    }
}
