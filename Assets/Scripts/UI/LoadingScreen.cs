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
    static readonly string[] StarterCodes = { "Dragon", "Wolf", "CarnivorousPlant" };
    static readonly string[] StarterNames = { "Rồng Địa Ngục", "Sói", "Hoa ăn thịt" };
    readonly Button[] starterButtons = new Button[StarterCodes.Length];
    int selectedStarter;
    bool registerMode, busy, authenticated;

    [Serializable] class LoginBody { public string login; public string password; }
    [Serializable] class RegisterBody { public string username; public string email; public string password; public string displayName; public string starterPetCode; }
    [Serializable] class AuthReply { public UserReply user; public string accessToken; public string refreshToken; }
    [Serializable] class UserReply { public int id; public string username; public string email; public string role; }
    [Serializable] class ErrorReply { public ApiError error; }
    [Serializable] class ApiError { public string code; public string message; }

    IEnumerator Start()
    {
        apiBaseUrl = MonsterWarsApiClient.ServerUrl(apiBaseUrl);
        if (tipText && tips.Length > 0) tipText.text = tips[UnityEngine.Random.Range(0, tips.Length)];
        if (authPanel != null) ConfigureAuthPanel();

        string requestedTarget = SceneLoader.ConsumeTargetScene(fallbackScene);
        string savedToken = PlayerPrefs.GetString(MonsterWarsApiClient.TokenKey, "");
        authenticated = false;
        Coroutine checking=null;
        if (!string.IsNullOrEmpty(savedToken))
        {
            if (loadingText) loadingText.text = "Đang kiểm tra phiên đăng nhập...";
            var api=MonsterWarsApiClient.Ensure();
            if(requestedTarget=="MainMenu")api.Prefetch("/api/pets","/api/maps");
            checking=StartCoroutine(api.Request("GET","/api/me",null,_=>authenticated=true,e=>{
                if(e.StartsWith("401:")||e.StartsWith("403:"))api.Logout();
                else authenticated=api.IsAuthenticated;
            }));
            // Only preload the login destination. Protected maps still wait for validation.
            if(!authPanel || requestedTarget!=fallbackScene){ yield return checking; checking=null; }
        }

        // Map loading scenes do not contain the login form. If the saved session is
        // missing or expired, send the player to the authentication LoadingScene.
        if (!authenticated && authPanel == null)
        {
            SceneManager.LoadScene("LoadingScene");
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
            float duration = authPanel ? Mathf.Min(.35f,minDuration) : minDuration;
            float timeLimit = duration <= 0 ? 1f : Mathf.Clamp01(elapsed / duration);
            shown = Mathf.MoveTowards(shown, Mathf.Min(real, timeLimit), (authPanel ? Mathf.Max(3f,fillSpeed) : fillSpeed) * Time.unscaledDeltaTime);
            if (fill) fill.fillAmount = shown;
            if (loadingText) loadingText.text = $"Đang chuẩn bị... {Mathf.RoundToInt(shown * 100)}%";
            yield return null;
        }

        if (fill) fill.fillAmount = 1f;
        if(checking!=null){
            if(loadingText)loadingText.text="Đang đồng bộ tài khoản…";
            yield return checking;
        }
        if (loadingText) loadingText.text = "Sẵn sàng";
        if (!authenticated) ShowAuthPanel();
        while (!authenticated) yield return null;
        if(target=="MainMenu")MonsterWarsApiClient.Ensure().Prefetch("/api/me","/api/pets","/api/maps");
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
        BuildServerPicker();
        ApplyMode();
    }

    TMP_InputField serverInput;
    Button checkServer;
    [Serializable] class HealthReply { public string status, arena; }

    void BuildServerPicker()
    {
        serverInput=Instantiate(usernameInput,authPanel.transform);
        serverInput.name="ServerAddress";
        serverInput.characterLimit=160;
        serverInput.contentType=TMP_InputField.ContentType.Standard;
        serverInput.text=apiBaseUrl;
        serverInput.onValueChanged.AddListener(_=>ShowMessage(""));
        serverInput.readOnly=MonsterWarsApiClient.FixedServer;
        if(serverInput.placeholder is TMP_Text hint)hint.text="http://IP:3000";
        var field=(RectTransform)serverInput.transform;
        field.anchorMin=new Vector2(.1f,.73f);
        field.anchorMax=new Vector2(.64f,.813f);
        field.offsetMin=field.offsetMax=Vector2.zero;
        checkServer=Instantiate(petChoiceButton,authPanel.transform);
        checkServer.name="CheckServer";
        var rect=(RectTransform)checkServer.transform;
        rect.anchorMin=new Vector2(.655f,.73f);
        rect.anchorMax=new Vector2(.9f,.813f);
        rect.offsetMin=rect.offsetMax=Vector2.zero;
        checkServer.GetComponentInChildren<TMP_Text>(true).text="KIỂM TRA";
        checkServer.onClick.RemoveAllListeners();
        checkServer.onClick.AddListener(()=>StartCoroutine(CheckServer()));
    }

    bool ReadServer(out string url)
    {
        if(MonsterWarsApiClient.NormalizeServer(serverInput.text,out url))return true;
        ShowMessage("Nhập địa chỉ máy chủ, ví dụ http://192.168.1.10:3000");
        return false;
    }

    IEnumerator CheckServer()
    {
        if(busy || !ReadServer(out var url))yield break;
        busy=true;
        serverInput.interactable=false;
        ShowMessage("Đang kiểm tra máy chủ…");
        using(var req=UnityWebRequest.Get(url+"/health")){
            req.timeout=5;
            req.redirectLimit=0;
            var start=Time.realtimeSinceStartup;
            yield return req.SendWebRequest();
            HealthReply reply=null;
            if(req.result==UnityWebRequest.Result.Success){
                try{reply=JsonUtility.FromJson<HealthReply>(req.downloadHandler.text);}catch(ArgumentException){}
            }
            if(reply?.status=="ok" && reply.arena=="ws-v1"){
                apiBaseUrl=serverInput.text=url;
                MonsterWarsApiClient.SelectServer(url);
                messageText.color=new Color(.38f,1f,.81f);
                messageText.text=("Máy chủ sẵn sàng • "+Mathf.RoundToInt((Time.realtimeSinceStartup-start)*1000)+" ms");
            }else ShowMessage("Không tìm thấy máy chủ Monster Wars hỗ trợ WebSocket.");
        }
        serverInput.interactable=true;
        busy=false;
    }

    void ToggleMode() { if (busy) return; registerMode = !registerMode; ApplyMode(); }
    void ApplyMode()
    {
        if (authPanel)
        {
            var panelRect = authPanel.GetComponent<RectTransform>();
            if (panelRect != null)
            {
                panelRect.anchorMin = new Vector2(0.27f, registerMode ? 0.075f : 0.16f);
                panelRect.anchorMax = new Vector2(0.73f, registerMode ? 0.925f : 0.84f);
                panelRect.offsetMin = Vector2.zero;
                panelRect.offsetMax = Vector2.zero;
            }
        }
        var subtitle = authPanel.transform.Find("Subtitle")?.GetComponent<TMP_Text>();
        if (subtitle) subtitle.text = registerMode ? "Nhấn vào hình để chọn thú đồng hành" : "Đăng nhập để tiếp tục hành trình";
        if (titleText) titleText.text = registerMode ? "Tạo tài khoản" : "Chào mừng trở lại";
        if (submitText) submitText.text = registerMode ? "ĐĂNG KÝ" : "ĐĂNG NHẬP";
        if (modeButton)
        {
            var label = modeButton.GetComponentInChildren<TMP_Text>();
            if (label) label.text = registerMode ? "Đã có tài khoản? Đăng nhập" : "Chưa có tài khoản? Đăng ký";
        }
        SetVisible(serverInput,!registerMode); SetVisible(checkServer,!registerMode);
        SetVisible(emailInput, registerMode); SetVisible(displayNameInput, registerMode);
        SetAnchors(usernameInput.GetComponent<RectTransform>(), registerMode ? 0.765f : 0.619f, registerMode ? 0.838f : 0.707f);
        SetAnchors(emailInput.GetComponent<RectTransform>(), 0.676f, 0.75f); SetAnchors(displayNameInput.GetComponent<RectTransform>(), 0.588f, 0.662f);
        SetAnchors(passwordInput.GetComponent<RectTransform>(), registerMode ? 0.50f : 0.50f, registerMode ? 0.574f : 0.593f);
        SetAnchors(petChoiceText.rectTransform, 0.435f, 0.495f);
        SetVisible(petChoiceText, registerMode);
        if (registerMode && !starterButtons[0]) BuildStarterChoices();
        if (!starterButtons[0]) SetVisible(petChoiceButton, false);
        foreach (var button in starterButtons) SetVisible(button, registerMode);
        if (registerMode) SelectStarter(selectedStarter);
        SetAnchors(submitButton.GetComponent<RectTransform>(), registerMode ? 0.174f : 0.357f, registerMode ? 0.244f : 0.464f);
        SetAnchors(modeButton.GetComponent<RectTransform>(), registerMode ? 0.1f : 0.232f, registerMode ? 0.166f : 0.339f);
        SetAnchors(messageText.rectTransform, registerMode ? 0.025f : 0.107f, registerMode ? 0.094f : 0.214f);
        if (messageText) messageText.text = "";
    }

    IEnumerator SubmitAuth()
    {
        if (busy) yield break;
        if (!ReadServer(out var server)) {
            if (registerMode) { registerMode=false; ApplyMode(); ShowMessage("Kiểm tra lại địa chỉ máy chủ."); }
            yield break;
        }
        string password = passwordInput.text;
        if (registerMode && (usernameInput.text.Trim().Length < 3 || string.IsNullOrWhiteSpace(emailInput.text))) { ShowMessage("Nhập tên đăng nhập (ít nhất 3 ký tự) và email."); yield break; }
        if (string.IsNullOrWhiteSpace(password) || (registerMode && password.Length < 8)) { ShowMessage(registerMode ? "Mật khẩu cần ít nhất 8 ký tự." : "Vui lòng nhập mật khẩu."); yield break; }

        apiBaseUrl=server;
        serverInput.interactable=false;
        busy = true; submitButton.interactable = false; submitText.text = "ĐANG KẾT NỐI..."; ShowMessage("");
        string path, json;
        if (registerMode)
        {
            path = "/api/auth/register";
            json = JsonUtility.ToJson(new RegisterBody { username = usernameInput.text.Trim(), email = emailInput.text.Trim(), password = password, displayName = displayNameInput.text.Trim(), starterPetCode = StarterCodes[selectedStarter] });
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
            request.redirectLimit=0;
            request.timeout = Mathf.CeilToInt(requestTimeoutSeconds);
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                AuthReply reply = null;
                try { reply = JsonUtility.FromJson<AuthReply>(request.downloadHandler.text); } catch { }
                if (reply == null || string.IsNullOrEmpty(reply.accessToken)) ShowMessage("API trả dữ liệu đăng nhập không hợp lệ.");
                else
                {
                    MonsterWarsApiClient.SelectServer(server);
                    MonsterWarsApiClient.Ensure().ClearCachedAccountData();
                    PlayerPrefs.SetString(MonsterWarsApiClient.TokenKey, reply.accessToken);
                    PlayerPrefs.SetString(MonsterWarsApiClient.RefreshKey,reply.refreshToken??"");
                    PlayerPrefs.SetString(MonsterWarsApiClient.LegacyRefreshKey, reply.refreshToken ?? "");
                    PlayerPrefs.SetString("username", reply.user != null ? reply.user.username : usernameInput.text.Trim());
                    PlayerPrefs.Save();
                    authenticated = true;
                }
            }
            else ShowMessage(ReadError(request));
        }
        busy = false;
        serverInput.interactable=true;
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

    void ShowMessage(string text) { if (messageText) { messageText.color = new Color(1f,.64f,.47f); messageText.text = text; } }
    void ShowFatal(string text) { Debug.LogError(text); ShowAuthPanel(); ShowMessage(text); }
    static void SetVisible(TMP_InputField input, bool visible) { if (input) input.gameObject.SetActive(visible); }
    static void SetVisible(TMP_Text text, bool visible) { if (text) text.gameObject.SetActive(visible); }
    static void SetVisible(Button button, bool visible) { if (button) button.gameObject.SetActive(visible); }
    void BuildStarterChoices()
    {
        // Reuse the authored button style and font for all three portraits.
        starterButtons[0] = petChoiceButton;
        for (int i = 1; i < starterButtons.Length; i++)
            starterButtons[i] = Instantiate(petChoiceButton, petChoiceButton.transform.parent);
        for (int i = 0; i < starterButtons.Length; i++)
        {
            int index = i;
            var button = starterButtons[i];
            button.name = "Starter_" + StarterCodes[i];
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => SelectStarter(index));
            var rect = (RectTransform)button.transform;
            float left = .1f + i * .27f;
            rect.anchorMin = new Vector2(left, .263f);
            rect.anchorMax = new Vector2(left + .26f, .428f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;

            var label = button.GetComponentInChildren<TMP_Text>(true);
            label.text = StarterNames[i];
            label.enableAutoSizing = true;
            label.fontSizeMin = 10;
            label.fontSizeMax = 23;
            label.alignment = TextAlignmentOptions.Center;
            SetAnchors(label.rectTransform, .035f, .265f);

            var portrait = new GameObject("Portrait", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            portrait.rectTransform.SetParent(rect, false);
            portrait.rectTransform.anchorMin = new Vector2(.05f, .27f);
            portrait.rectTransform.anchorMax = new Vector2(.95f, .97f);
            portrait.rectTransform.offsetMin = portrait.rectTransform.offsetMax = Vector2.zero;
            portrait.preserveAspect = true;
            portrait.raycastTarget = false;
            portrait.sprite = PetForms.Get(StarterCodes[i], 1);
        }
    }

    void SelectStarter(int index)
    {
        if (busy) return;
        selectedStarter = index;
        petChoiceText.text = "Thú khởi đầu: " + StarterNames[index];
        for (int i = 0; i < starterButtons.Length; i++)
        {
            bool chosen = i == index;
            var button = starterButtons[i];
            button.image.color = chosen ? new Color(1f, .76f, .27f) : new Color(.03f, .19f, .39f);
            button.GetComponentInChildren<TMP_Text>(true).color = chosen ? new Color(.08f, .12f, .2f) : Color.white;
        }
    }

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
