using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Uses the open panel already painted into BGMain for account and audio settings.</summary>
public sealed class MainMenuSettingsPanel : MonoBehaviour
{
    const string AudioEnabledKey = "mw.audioEnabled";
    static MainMenuSettingsPanel active;

    Canvas canvas;
    Button audioButton;
    TMP_Text audioLabel;
    Button logoutButton;
    TMP_Text logoutLabel;
    bool isOpen;
    bool isLoggingOut;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (active != null) return;
        var go = new GameObject("MainMenuSettingsPanel");
        active = go.AddComponent<MainMenuSettingsPanel>();
        DontDestroyOnLoad(go);
    }

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void Start() => OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);

    public static void Toggle()
    {
        if (active == null || SceneManager.GetActiveScene().name != "MainMenu") return;
        active.SetOpen(!active.isOpen);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "MainMenu")
        {
            isOpen = false;
            if (canvas != null) canvas.enabled = false;
            return;
        }

        EnsurePanel();
        canvas.enabled = true;
        SetOpen(false);
    }

    void EnsurePanel()
    {
        if (canvas != null) return;

        var canvasObject = new GameObject("Settings Overlay", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1671, 938);
        scaler.matchWidthOrHeight = 0.5f;

        // BGMain already has an empty framed area on the right; place settings in that slot.
        var panel = new GameObject("Settings Content", typeof(RectTransform), typeof(Image), typeof(Outline));
        panel.transform.SetParent(canvasObject.transform, false);
        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.755f, 0.285f);
        panelRect.anchorMax = new Vector2(0.98f, 0.745f);
        panelRect.offsetMin = new Vector2(8, 8);
        panelRect.offsetMax = new Vector2(-8, -8);
        panel.GetComponent<Image>().color = new Color(0.015f, 0.075f, 0.2f, 0.92f);
        panel.GetComponent<Outline>().effectColor = new Color(0.05f, 0.78f, 1f, 0.9f);
        panel.GetComponent<Outline>().effectDistance = new Vector2(2, 2);

        CreateText(panel.transform, "Title", "CÀI ĐẶT", 38, new Color(0.82f, 0.96f, 1f),
            new Vector2(0.06f, 0.77f), new Vector2(0.94f, 0.96f), TextAlignmentOptions.Center);
        string username = PlayerPrefs.GetString("username", "Nhà thám hiểm");
        CreateText(panel.transform, "Account", "Tài khoản: " + username, 20, new Color(0.7f, 0.87f, 1f),
            new Vector2(0.08f, 0.66f), new Vector2(0.92f, 0.76f), TextAlignmentOptions.Center);

        (audioButton, audioLabel) = CreateButton(panel.transform, "Audio", "", new Vector2(0.1f, 0.49f), new Vector2(0.9f, 0.62f),
            new Color(0.03f, 0.28f, 0.52f, 0.94f));
        audioButton.onClick.AddListener(ToggleAudio);
        UpdateAudioLabel();

        (logoutButton, logoutLabel) = CreateButton(panel.transform, "Logout", "ĐĂNG XUẤT", new Vector2(0.1f, 0.29f), new Vector2(0.9f, 0.43f),
            new Color(0.23f, 0.1f, 0.32f, 0.96f));
        logoutButton.onClick.AddListener(BeginLogout);

        var close = CreateButton(panel.transform, "Close", "ĐÓNG", new Vector2(0.1f, 0.08f), new Vector2(0.9f, 0.22f),
            new Color(0.02f, 0.16f, 0.34f, 0.94f));
        close.button.onClick.AddListener(() => SetOpen(false));
    }

    void SetOpen(bool value)
    {
        isOpen = value;
        if (canvas != null) canvas.enabled = SceneManager.GetActiveScene().name == "MainMenu" && value;
    }

    void ToggleAudio()
    {
        bool enabled = PlayerPrefs.GetInt(AudioEnabledKey, 1) != 1;
        PlayerPrefs.SetInt(AudioEnabledKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
        UpdateAudioLabel();
    }

    void UpdateAudioLabel()
    {
        bool enabled = PlayerPrefs.GetInt(AudioEnabledKey, 1) == 1;
        AudioListener.volume = enabled ? 1f : 0f;
        if (audioLabel != null) audioLabel.text = "ÂM THANH: " + (enabled ? "BẬT" : "TẮT");
    }

    void BeginLogout()
    {
        if (!isLoggingOut) StartCoroutine(LogoutAndReturnToLogin());
    }

    IEnumerator LogoutAndReturnToLogin()
    {
        isLoggingOut = true;
        if (logoutButton != null) logoutButton.interactable = false;
        if (logoutLabel != null) logoutLabel.text = "ĐANG ĐĂNG XUẤT...";

        string error = null;
        var api = MonsterWarsApiClient.Ensure();
        yield return api.LogoutFromServer(message => error = message);
        if (!string.IsNullOrEmpty(error)) Debug.LogWarning("Đã xóa phiên đăng nhập trên thiết bị; API không xác nhận thu hồi refresh token: " + error);

        SceneManager.LoadScene("LoadingScene");
    }

    static TMP_Text CreateText(Transform parent, string objectName, string value, float fontSize, Color color,
        Vector2 anchorMin, Vector2 anchorMax, TextAlignmentOptions alignment)
    {
        var go = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin; rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        var text = go.GetComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.text = value; text.fontSize = fontSize; text.color = color;
        text.alignment = alignment; text.textWrappingMode = TextWrappingModes.NoWrap;
        return text;
    }

    static (Button button, TMP_Text label) CreateButton(Transform parent, string objectName, string caption,
        Vector2 anchorMin, Vector2 anchorMax, Color color)
    {
        var go = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin; rect.anchorMax = anchorMax;
        rect.offsetMin = new Vector2(4, 2); rect.offsetMax = new Vector2(-4, -2);
        var image = go.GetComponent<Image>(); image.color = color;
        var button = go.GetComponent<Button>(); button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.72f, 0.94f, 1f, 1f);
        colors.pressedColor = new Color(0.5f, 0.78f, 0.95f, 1f);
        button.colors = colors;
        var label = CreateText(go.transform, "Label", caption, 25, Color.white, Vector2.zero, Vector2.one, TextAlignmentOptions.Center);
        label.fontStyle = FontStyles.Bold;
        return (button, label);
    }
}
