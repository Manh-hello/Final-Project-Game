using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    [Header("Loading UI")]
    [SerializeField] Image fill;
    [SerializeField] TMP_Text loadingText;
    [SerializeField] TMP_Text tipText;
    [SerializeField] float minDuration = 1.5f;
    [SerializeField] float fillSpeed = 0.8f;
    [SerializeField] string fallbackScene = "MainMenu";
    [Header("Backend")]
    [SerializeField] string apiBaseUrl = "http://127.0.0.1:3000";
    [SerializeField] float requestTimeoutSeconds = 15f;
    [SerializeField] string[] tips =
    {
        "Mẹo: Tiến hóa thú ở Hub để mở thêm kỹ năng.",
        "Mẹo: Mỗi vùng đất có loại quái và phần thưởng riêng.",
        "Mẹo: Hoàn thành nhiệm vụ để nhận đá tiến hóa.",
    };

    Canvas authCanvas;
    TMP_InputField usernameInput, emailInput, displayNameInput, passwordInput;
    TMP_Text messageText, titleText, submitText;
    Button submitButton, modeButton, petChoiceButton;
    TMP_Text petChoiceText;
    string starterPetCode = "Dragon";
    bool registerMode, busy, authenticated;

    [Serializable] class LoginBody { public string login; public string password; }
    [Serializable] class RegisterBody { public string username; public string email; public string password; public string displayName; public string starterPetCode; }
    [Serializable] class AuthReply { public UserReply user; public string accessToken; public string refreshToken; }
    [Serializable] class UserReply { public int id; public string username; public string email; public string role; }
    [Serializable] class ErrorReply { public ApiError error; }
    [Serializable] class ApiError { public string code; public string message; }

    IEnumerator Start()
    {
        if (tipText && tips.Length > 0) tipText.text = tips[UnityEngine.Random.Range(0, tips.Length)];

        string target = string.IsNullOrEmpty(SceneLoader.TargetScene) ? fallbackScene : SceneLoader.TargetScene;
        AsyncOperation op;
        try { op = SceneManager.LoadSceneAsync(target); }
        catch (Exception e) { ShowFatal($"Không tải được màn chơi '{target}': {e.Message}"); yield break; }
        if (op == null) { ShowFatal($"Không tìm thấy scene '{target}' trong Build Settings."); yield break; }
        op.allowSceneActivation = false;

        float shown = 0f, elapsed = 0f;
        while (shown < 1f)
        {
            elapsed += Time.unscaledDeltaTime;
            float real = Mathf.Clamp01(op.progress / 0.9f);
            float timeLimit = minDuration <= 0 ? 1f : Mathf.Clamp01(elapsed / minDuration);
            shown = Mathf.MoveTowards(shown, Mathf.Min(real, timeLimit), fillSpeed * Time.unscaledDeltaTime);
            if (fill) fill.fillAmount = shown;
            if (loadingText) loadingText.text = $"Đang chuẩn bị... {Mathf.RoundToInt(shown * 100)}%";
            yield return null;
        }

        if (fill) fill.fillAmount = 1f;
        if (loadingText) loadingText.text = "Sẵn sàng";
        string savedToken = PlayerPrefs.GetString(MonsterWarsApiClient.TokenKey, "");
        if (string.IsNullOrEmpty(savedToken)) ShowAuthPanel();
        else
        {
            using (var session = UnityWebRequest.Get(apiBaseUrl.TrimEnd('/') + "/api/me"))
            {
                session.SetRequestHeader("Authorization", "Bearer " + savedToken);
                session.timeout = Mathf.CeilToInt(requestTimeoutSeconds);
                yield return session.SendWebRequest();
                authenticated = session.result == UnityWebRequest.Result.Success;
                if (!authenticated)
                {
                    PlayerPrefs.DeleteKey(MonsterWarsApiClient.TokenKey);
                    PlayerPrefs.DeleteKey("refreshToken");
                    PlayerPrefs.DeleteKey("mw.refreshToken");
                    PlayerPrefs.Save();
                    ShowAuthPanel();
                }
            }
        }
        while (!authenticated) yield return null;
        yield return new WaitForSecondsRealtime(0.25f);
        op.allowSceneActivation = true;
    }

    void ShowAuthPanel()
    {
        var canvasObject = new GameObject("Authentication Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        authCanvas = canvasObject.GetComponent<Canvas>();
        authCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        authCanvas.sortingOrder = 100;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        var shade = Panel(canvasObject.transform, "Soft backdrop", new Color(0.035f, 0.07f, 0.075f, 0.48f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var card = Panel(shade.transform, "Login card", new Color(0.055f, 0.12f, 0.12f, 0.97f), new Vector2(0.1f, 0.2f), new Vector2(0.9f, 0.8f), Vector2.zero, Vector2.zero);
        var cardImage = card.GetComponent<Image>(); cardImage.raycastTarget = true;

        Label(card.transform, "Brand", "QUÁI THÚ ĐẠI CHIẾN", 30, new Color(0.98f, 0.78f, 0.35f), new Vector2(0.08f, 0.84f), new Vector2(0.92f, 0.95f), FontStyles.Bold);
        titleText = Label(card.transform, "Title", "Chào mừng trở lại", 38, Color.white, new Vector2(0.08f, 0.74f), new Vector2(0.92f, 0.84f), FontStyles.Bold);
        Label(card.transform, "Subtitle", "Đăng nhập để tiếp tục hành trình", 21, new Color(0.74f, 0.84f, 0.79f), new Vector2(0.08f, 0.69f), new Vector2(0.92f, 0.75f));

        usernameInput = Input(card.transform, "Username", "Tên đăng nhập", new Vector2(0.08f, 0.57f), new Vector2(0.92f, 0.66f));
        emailInput = Input(card.transform, "Email", "Email", new Vector2(0.08f, 0.46f), new Vector2(0.92f, 0.55f));
        displayNameInput = Input(card.transform, "Display name", "Tên hiển thị (không bắt buộc)", new Vector2(0.08f, 0.35f), new Vector2(0.92f, 0.44f));
        passwordInput = Input(card.transform, "Password", "Mật khẩu (ít nhất 8 ký tự)", new Vector2(0.08f, 0.24f), new Vector2(0.92f, 0.33f), true);
        petChoiceText = Label(card.transform, "Starter pet", "Thú khởi đầu: Rồng Địa Ngục", 20, new Color(0.98f, 0.78f, 0.35f), new Vector2(0.08f, 0.15f), new Vector2(0.92f, 0.22f));
        var petChoice = ButtonView(card.transform, "Choose starter pet", "ĐỔI THÚ KHỞI ĐẦU", new Color(0.12f, 0.2f, 0.19f), new Vector2(0.08f, 0.21f), new Vector2(0.92f, 0.28f));
        petChoiceButton = petChoice.button;
        petChoice.button.onClick.AddListener(CycleStarterPet);

        var submit = ButtonView(card.transform, "Submit", "ĐĂNG NHẬP", new Color(0.88f, 0.57f, 0.19f), new Vector2(0.08f, 0.12f), new Vector2(0.92f, 0.21f));
        submitButton = submit.button; submitText = submit.label;
        submitButton.onClick.AddListener(() => StartCoroutine(SubmitAuth()));
        var switchView = ButtonView(card.transform, "Switch mode", "Chưa có tài khoản? Đăng ký", new Color(0.12f, 0.2f, 0.19f), new Vector2(0.08f, 0.045f), new Vector2(0.92f, 0.11f));
        modeButton = switchView.button;
        modeButton.onClick.AddListener(ToggleMode);
        messageText = Label(card.transform, "Message", "", 19, new Color(1f, 0.73f, 0.58f), new Vector2(0.08f, 0.005f), new Vector2(0.92f, 0.045f));
        ApplyMode();
    }

    void ToggleMode() { if (busy) return; registerMode = !registerMode; ApplyMode(); }
    void ApplyMode()
    {
        if (titleText) titleText.text = registerMode ? "Tạo tài khoản" : "Chào mừng trở lại";
        if (submitText) submitText.text = registerMode ? "ĐĂNG KÝ" : "ĐĂNG NHẬP";
        if (modeButton)
        {
            var label = modeButton.GetComponentInChildren<TMP_Text>();
            if (label) label.text = registerMode ? "Đã có tài khoản? Đăng nhập" : "Chưa có tài khoản? Đăng ký";
        }
        SetVisible(emailInput, registerMode); SetVisible(displayNameInput, registerMode);
        SetAnchors(usernameInput.GetComponent<RectTransform>(), registerMode ? 0.60f : 0.51f, registerMode ? 0.69f : 0.63f);
        SetAnchors(emailInput.GetComponent<RectTransform>(), 0.50f, 0.59f); SetAnchors(displayNameInput.GetComponent<RectTransform>(), 0.40f, 0.49f);
        SetAnchors(passwordInput.GetComponent<RectTransform>(), registerMode ? 0.29f : 0.39f, registerMode ? 0.38f : 0.48f);
        SetVisible(petChoiceText, registerMode); SetVisible(petChoiceButton, registerMode);
        if (petChoiceText) petChoiceText.text = "Thú khởi đầu: " + StarterPetName();
        SetAnchors(submitButton.GetComponent<RectTransform>(), registerMode ? 0.13f : 0.22f, registerMode ? 0.22f : 0.31f);
        SetAnchors(modeButton.GetComponent<RectTransform>(), registerMode ? 0.045f : 0.14f, registerMode ? 0.11f : 0.21f);
        SetAnchors(messageText.rectTransform, registerMode ? 0.005f : 0.08f, registerMode ? 0.04f : 0.13f);
        if (messageText) messageText.text = "";
    }

    IEnumerator SubmitAuth()
    {
        if (busy) yield break;
        string password = passwordInput.text;
        if (registerMode && (usernameInput.text.Trim().Length < 3 || string.IsNullOrWhiteSpace(emailInput.text))) { ShowMessage("Nhập tên đăng nhập (ít nhất 3 ký tự) và email."); yield break; }
        if (string.IsNullOrWhiteSpace(password) || (registerMode && password.Length < 8)) { ShowMessage(registerMode ? "Mật khẩu cần ít nhất 8 ký tự." : "Vui lòng nhập mật khẩu."); yield break; }

        busy = true; submitButton.interactable = false; submitText.text = "ĐANG KẾT NỐI..."; ShowMessage("");
        string path, json;
        if (registerMode)
        {
            path = "/api/auth/register";
            json = JsonUtility.ToJson(new RegisterBody { username = usernameInput.text.Trim(), email = emailInput.text.Trim(), password = password, displayName = displayNameInput.text.Trim(), starterPetCode = starterPetCode });
        }
        else
        {
            path = "/api/auth/login";
            json = JsonUtility.ToJson(new LoginBody { login = usernameInput.text.Trim(), password = password });
        }

        using (var request = new UnityWebRequest(apiBaseUrl.TrimEnd('/') + path, UnityWebRequest.kHttpVerbPOST))
        {
            byte[] body = Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = Mathf.CeilToInt(requestTimeoutSeconds);
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                AuthReply reply = null;
                try { reply = JsonUtility.FromJson<AuthReply>(request.downloadHandler.text); } catch { }
                if (reply == null || string.IsNullOrEmpty(reply.accessToken)) ShowMessage("API trả dữ liệu đăng nhập không hợp lệ.");
                else
                {
                    PlayerPrefs.SetString(MonsterWarsApiClient.TokenKey, reply.accessToken);
                    PlayerPrefs.SetString("refreshToken", reply.refreshToken ?? "");
                    PlayerPrefs.SetString("username", reply.user != null ? reply.user.username : usernameInput.text.Trim());
                    PlayerPrefs.Save();
                    authenticated = true;
                }
            }
            else ShowMessage(ReadError(request));
        }
        busy = false;
        if (submitButton) submitButton.interactable = true;
        if (submitText) submitText.text = registerMode ? "ĐĂNG KÝ" : "ĐĂNG NHẬP";
    }

    string ReadError(UnityWebRequest request)
    {
        string body = request.downloadHandler != null ? request.downloadHandler.text : "";
        try { var parsed = JsonUtility.FromJson<ErrorReply>(body); if (!string.IsNullOrEmpty(parsed?.error?.message)) return parsed.error.message; } catch { }
        if (request.result == UnityWebRequest.Result.ConnectionError)
            return $"Không kết nối được API ({apiBaseUrl}). Hãy kiểm tra server và địa chỉ backend.";
        return $"Yêu cầu thất bại ({request.responseCode}). Thử lại sau.";
    }

    void ShowMessage(string text) { if (messageText) messageText.text = text; }
    void ShowFatal(string text) { Debug.LogError(text); ShowAuthPanel(); ShowMessage(text); }
    static void SetVisible(TMP_InputField input, bool visible) { if (input) input.gameObject.SetActive(visible); }
    static void SetVisible(TMP_Text text, bool visible) { if (text) text.gameObject.SetActive(visible); }
    static void SetVisible(Button button, bool visible) { if (button) button.gameObject.SetActive(visible); }
    void CycleStarterPet()
    {
        starterPetCode = starterPetCode == "Dragon" ? "Wolf" : starterPetCode == "Wolf" ? "CarnivorousPlant" : "Dragon";
        if (petChoiceText) petChoiceText.text = "Thú khởi đầu: " + StarterPetName();
    }
    string StarterPetName() => starterPetCode == "Dragon" ? "Rồng Địa Ngục" : starterPetCode == "Wolf" ? "Sói" : "Hoa ăn thịt";

    static void SetAnchors(RectTransform rect, float minY, float maxY)
    {
        rect.anchorMin = new Vector2(0, minY); rect.anchorMax = new Vector2(1, maxY);
        rect.offsetMin = new Vector2(rect.offsetMin.x, 0); rect.offsetMax = new Vector2(rect.offsetMax.x, 0);
    }

    static void SetAnchors(TMP_InputField input, float minY, float maxY)
    {
        SetAnchors(input.GetComponent<RectTransform>(), minY, maxY);
    }

    static GameObject Panel(Transform parent, string name, Color color, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>(); rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = offsetMin; rect.offsetMax = offsetMax;
        go.GetComponent<Image>().color = color; return go;
    }

    static TMP_Text Label(Transform parent, string name, string value, float size, Color color, Vector2 min, Vector2 max, FontStyles style = FontStyles.Normal)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)); go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>(); rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        var text = go.GetComponent<TextMeshProUGUI>(); text.text = value; text.font = TMP_Settings.defaultFontAsset; text.fontSize = size; text.color = color; text.fontStyle = style;
        text.alignment = TextAlignmentOptions.Center; text.textWrappingMode = TextWrappingModes.Normal; return text;
    }

    static TMP_InputField Input(Transform parent, string name, string placeholder, Vector2 min, Vector2 max, bool password = false)
    {
        var go = Panel(parent, name, new Color(0.96f, 0.94f, 0.86f, 1), min, max, Vector2.zero, Vector2.zero);
        var rect = go.GetComponent<RectTransform>(); rect.offsetMin = new Vector2(20, 0); rect.offsetMax = new Vector2(-20, 0);
        var text = Label(go.transform, "Value", "", 23, new Color(0.12f, 0.16f, 0.14f), new Vector2(0.03f, 0), new Vector2(0.97f, 1));
        text.alignment = TextAlignmentOptions.MidlineLeft;
        var hint = Label(go.transform, "Placeholder", placeholder, 21, new Color(0.38f, 0.43f, 0.39f), new Vector2(0.03f, 0), new Vector2(0.97f, 1));
        hint.alignment = TextAlignmentOptions.MidlineLeft;
        var input = go.AddComponent<TMP_InputField>(); input.targetGraphic = go.GetComponent<Image>(); input.textViewport = rect;
        input.textComponent = text; input.placeholder = hint; input.lineType = TMP_InputField.LineType.SingleLine;
        input.contentType = password ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.Standard;
        return input;
    }

    static (Button button, TMP_Text label) ButtonView(Transform parent, string name, string caption, Color color, Vector2 min, Vector2 max)
    {
        var go = Panel(parent, name, color, min, max, Vector2.zero, Vector2.zero);
        var button = go.AddComponent<Button>(); var image = go.GetComponent<Image>();
        var colors = button.colors; colors.normalColor = color; colors.highlightedColor = Color.Lerp(color, Color.white, 0.12f); colors.pressedColor = Color.Lerp(color, Color.black, 0.15f); button.colors = colors;
        var label = Label(go.transform, "Label", caption, 24, Color.white, Vector2.zero, Vector2.one, FontStyles.Bold);
        return (button, label);
    }
}
