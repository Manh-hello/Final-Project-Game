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

    [Header("Authentication Canvas")]
    [SerializeField] GameObject authPanel;
    [SerializeField] TMP_InputField usernameInput, emailInput, displayNameInput, passwordInput;
    [SerializeField] TMP_Text messageText, titleText, submitText, petChoiceText;
    [SerializeField] Button submitButton, modeButton, petChoiceButton;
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
        if (authPanel != null) ConfigureAuthPanel();

        string requestedTarget = SceneLoader.ConsumeTargetScene(fallbackScene);
        string savedToken = PlayerPrefs.GetString(MonsterWarsApiClient.TokenKey, "");
        authenticated = false;
        if (!string.IsNullOrEmpty(savedToken))
        {
            if (loadingText) loadingText.text = "Đang kiểm tra phiên đăng nhập...";
            using (var session = UnityWebRequest.Get(apiBaseUrl.TrimEnd('/') + "/api/me"))
            {
                session.SetRequestHeader("Authorization", "Bearer " + savedToken);
                session.timeout = Mathf.CeilToInt(requestTimeoutSeconds);
                yield return session.SendWebRequest();
                authenticated = session.result == UnityWebRequest.Result.Success;
                if (!authenticated && (session.responseCode == 401 || session.responseCode == 403))
                {
                    PlayerPrefs.DeleteKey(MonsterWarsApiClient.TokenKey);
                    PlayerPrefs.DeleteKey("refreshToken");
                    PlayerPrefs.DeleteKey("mw.refreshToken");
                    PlayerPrefs.DeleteKey("mw.wallet.gold");
                    PlayerPrefs.DeleteKey("mw.wallet.gems");
                    PlayerPrefs.Save();
                }
                else if (!authenticated)
                {
                    // Keep a saved session and cached wallet during a temporary API outage.
                    authenticated = true;
                    Debug.LogWarning("API session check was unavailable; continuing with the saved session and local wallet cache.");
                }
            }
        }

        // Map loading scenes do not contain the login form. If the saved session is
        // missing or expired, send the player to the authentication LoadingScene.
        if (!authenticated && authPanel == null)
        {
            SceneLoader.Load("LoadingScene");
            yield break;
        }

        // A fresh login always lands in the main menu. A saved route is only honored for
        // a session that was already authenticated before this loading screen opened.
        string target = authenticated ? requestedTarget : fallbackScene;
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
        if (!authenticated) ShowAuthPanel();
        while (!authenticated) yield return null;
        yield return new WaitForSecondsRealtime(0.25f);
        op.allowSceneActivation = true;
    }

    void ShowAuthPanel()
    {
        string[] overlayNames = { "GameTitle", "LoadingBar", "LoadingText", "TipText" };
        foreach (var root in gameObject.scene.GetRootGameObjects())
            foreach (var child in root.GetComponentsInChildren<Transform>(true))
                foreach (string overlayName in overlayNames)
                    if (child.name == overlayName) { child.gameObject.SetActive(false); break; }
        if (authPanel) authPanel.SetActive(true);
        if (usernameInput) usernameInput.Select();
    }

    void ConfigureAuthPanel()
    {
        if (authPanel) authPanel.SetActive(false);
        if (submitButton) { submitButton.onClick.RemoveAllListeners(); submitButton.onClick.AddListener(() => StartCoroutine(SubmitAuth())); }
        if (modeButton) { modeButton.onClick.RemoveAllListeners(); modeButton.onClick.AddListener(ToggleMode); }
        if (petChoiceButton) { petChoiceButton.onClick.RemoveAllListeners(); petChoiceButton.onClick.AddListener(CycleStarterPet); }
        ApplyMode();
    }

    void ToggleMode() { if (busy) return; registerMode = !registerMode; ApplyMode(); }
    void ApplyMode()
    {
        if (authPanel)
        {
            var panelRect = authPanel.GetComponent<RectTransform>();
            if (panelRect != null)
            {
                panelRect.anchorMin = new Vector2(0.27f, registerMode ? 0.16f : 0.22f);
                panelRect.anchorMax = new Vector2(0.73f, registerMode ? 0.84f : 0.78f);
                panelRect.offsetMin = Vector2.zero;
                panelRect.offsetMax = Vector2.zero;
            }
        }
        if (titleText) titleText.text = registerMode ? "Tạo tài khoản" : "Chào mừng trở lại";
        if (submitText) submitText.text = registerMode ? "ĐĂNG KÝ" : "ĐĂNG NHẬP";
        if (modeButton)
        {
            var label = modeButton.GetComponentInChildren<TMP_Text>();
            if (label) label.text = registerMode ? "Đã có tài khoản? Đăng nhập" : "Chưa có tài khoản? Đăng ký";
        }
        SetVisible(emailInput, registerMode); SetVisible(displayNameInput, registerMode);
        SetAnchors(usernameInput.GetComponent<RectTransform>(), registerMode ? 0.765f : 0.643f, registerMode ? 0.838f : 0.75f);
        SetAnchors(emailInput.GetComponent<RectTransform>(), 0.676f, 0.75f); SetAnchors(displayNameInput.GetComponent<RectTransform>(), 0.588f, 0.662f);
        SetAnchors(passwordInput.GetComponent<RectTransform>(), registerMode ? 0.50f : 0.50f, registerMode ? 0.574f : 0.607f);
        SetAnchors(petChoiceText.rectTransform, 0.412f, 0.485f);
        SetAnchors(petChoiceButton.GetComponent<RectTransform>(), 0.338f, 0.412f);
        SetVisible(petChoiceText, registerMode); SetVisible(petChoiceButton, registerMode);
        if (petChoiceText) petChoiceText.text = "Thú khởi đầu: " + StarterPetName();
        SetAnchors(submitButton.GetComponent<RectTransform>(), registerMode ? 0.235f : 0.357f, registerMode ? 0.309f : 0.464f);
        SetAnchors(modeButton.GetComponent<RectTransform>(), registerMode ? 0.147f : 0.232f, registerMode ? 0.22f : 0.339f);
        SetAnchors(messageText.rectTransform, registerMode ? 0.059f : 0.107f, registerMode ? 0.132f : 0.214f);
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
                    MonsterWarsApiClient.Ensure().ClearCachedAccountData();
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
        float minX = rect.anchorMin.x;
        float maxX = rect.anchorMax.x;
        rect.anchorMin = new Vector2(minX, minY); rect.anchorMax = new Vector2(maxX, maxY);
        rect.offsetMin = new Vector2(rect.offsetMin.x, 0); rect.offsetMax = new Vector2(rect.offsetMax.x, 0);
    }

    static void SetAnchors(TMP_InputField input, float minY, float maxY)
    {
        SetAnchors(input.GetComponent<RectTransform>(), minY, maxY);
    }

}
