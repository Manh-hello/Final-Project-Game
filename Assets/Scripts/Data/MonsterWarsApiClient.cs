using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>Small Unity client for the Monster Wars REST API. Tokens are kept between scenes.</summary>
public sealed class MonsterWarsApiClient : MonoBehaviour
{
    public static MonsterWarsApiClient Instance { get; private set; }
    const string DefaultServer = "http://127.0.0.1:3000";
    static string ServerScope => ServerUrl(DefaultServer) == DefaultServer ? "" : ServerUrl(DefaultServer) + "/";
    public static string TokenKey => ServerScope + "accessToken";
    public static string RefreshKey => ServerScope + "mw.refreshToken";
    public static string LegacyRefreshKey => ServerScope + "refreshToken";
    public string Endpoint => baseUrl;
    static readonly string[] CachedApiPaths =
    {
        "/api/me", "/api/pets", "/api/maps", "/api/quests", "/api/achievements", "/api/inventory"
    };
    [SerializeField] string baseUrl = "http://127.0.0.1:3000";
    public string AccessToken => PlayerPrefs.GetString(TokenKey, "");
    public bool IsAuthenticated => !string.IsNullOrEmpty(AccessToken);

    [Serializable] public class AuthResult { public string accessToken; public string refreshToken; public string tokenType; public string expiresIn; public User user; }
    [Serializable] public class User { public string id; public string username; public string email; public string role; }
    [Serializable] public class ErrorBody { public Error error; }
    [Serializable] public class Error { public string code; public string message; }

    public static bool NormalizeServer(string value, out string url)
    {
        url = null;
        if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != "http" && uri.Scheme != "https") || uri.Port < 1 ||
            uri.UserInfo.Length != 0 || uri.PathAndQuery != "/" || uri.Fragment.Length != 0) return false;
        url = uri.GetLeftPart(UriPartial.Authority);
        return true;
    }

    static string LaunchServer {
        get {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-mwServer");
            return i >= 0 && i+1 < args.Length && NormalizeServer(args[i+1],out var url) ? url : null;
        }
    }
    public static bool FixedServer => LaunchServer != null;
    public static string ServerUrl(string fallback) => LaunchServer ?? PlayerPrefs.GetString("mw.server", fallback);
    public static void SelectServer(string url)
    {
        if (!FixedServer) {
            PlayerPrefs.SetString("mw.server", url);
            PlayerPrefs.Save();
        }
        if (Instance) Instance.baseUrl = ServerUrl(url);
    }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        baseUrl = ServerUrl(baseUrl);
        Instance = this; DontDestroyOnLoad(gameObject);
    }

    public static MonsterWarsApiClient Ensure()
    {
        if (Instance != null) return Instance;
        var go = new GameObject("MonsterWarsApiClient");
        return go.AddComponent<MonsterWarsApiClient>();
    }

    // Only account reads can be shared. Never merge purchases, claims or battle input.
    sealed class ReadJob { public string data,error; public bool done; }
    readonly Dictionary<string,ReadJob> pending=new();
    readonly Dictionary<string,float> freshUntil=new();
    int accountVersion;
    int dataVersion;

    public void Prefetch(params string[] paths)
    {
        if (!IsAuthenticated) return;
        foreach(var path in paths) StartCoroutine(Request("GET",path,null,null));
    }

    IEnumerator Download(string path,ReadJob job,int version)
    {
        try {
            yield return Send("GET",path,null,raw=>job.data=raw,error=>job.error=error);
            if(version==dataVersion && job.data!=null){
                CacheResponse(path,job.data);
                freshUntil[path]=Time.realtimeSinceStartup+5f;
            }
        } finally {
            if(pending.TryGetValue(path,out var current) && current==job)pending.Remove(path);
            job.done=true;
        }
    }

    void InvalidateReads()
    {
        dataVersion++;
        freshUntil.Clear();
        pending.Clear();
    }

    public IEnumerator Request(string method, string path, string json, Action<string> success, Action<string> failure = null, bool authenticated = true, bool allowRefresh = true)
    {
        if(method!="GET" || !authenticated || !allowRefresh || !IsAuthenticated || GetCacheKey(path)==null){
            yield return Send(method,path,json,success,failure,authenticated,allowRefresh);
            yield break;
        }
        int account=accountVersion;
        while(account==accountVersion){
            if(freshUntil.TryGetValue(path,out float until) && Time.realtimeSinceStartup<until &&
               TryGetCachedResponse(path,out var cached)){
                success?.Invoke(cached);
                yield break;
            }
            int version=dataVersion;
            if(!pending.TryGetValue(path,out var job)){
                pending[path]=job=new ReadJob();
                StartCoroutine(Download(path,job,version));
            }
            while(!job.done)yield return null;
            if(version!=dataVersion)continue;
            if(job.data!=null)success?.Invoke(job.data);
            else failure?.Invoke(job.error??"Không tải được dữ liệu.");
            yield break;
        }
        failure?.Invoke("Phiên đã thay đổi.");
    }

    IEnumerator Send(string method, string path, string json, Action<string> success, Action<string> failure = null, bool authenticated = true, bool allowRefresh = true)
    {
        string sentToken = authenticated ? AccessToken : null;
        using (var req = new UnityWebRequest(baseUrl + path, method))
        {
            if (!string.IsNullOrEmpty(json)) req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Accept", "application/json");
            if (!string.IsNullOrEmpty(json)) req.SetRequestHeader("Content-Type", "application/json");
            if (!string.IsNullOrEmpty(sentToken)) req.SetRequestHeader("Authorization", "Bearer " + sentToken);
            req.timeout = 12;
            yield return req.SendWebRequest();
            bool expired=authenticated && allowRefresh && req.responseCode==401 && !string.IsNullOrEmpty(sentToken);
            bool rotated=sentToken==renewedFrom && AccessToken==renewedTo && IsAuthenticated;
            if(authenticated && sentToken!=AccessToken && !rotated){
                failure?.Invoke("Phiên đã thay đổi.");
                yield break;
            }
            if(expired)
            {
                // One rotation per expired token, shared by concurrent scene requests.
                if(!rotated && !refreshing)StartCoroutine(Renew(sentToken));
                while (refreshing) yield return null;
                if (renewedFrom == sentToken && AccessToken == renewedTo && IsAuthenticated)
                {
                    yield return Send(method,path,json,success,failure,true,false);
                    yield break;
                }
                if (refreshUnavailable) {
                    failure?.Invoke("Không thể kết nối để gia hạn phiên. Hãy thử lại.");
                    yield break;
                }
            }
            if (req.result == UnityWebRequest.Result.Success)
            {
                string response = req.downloadHandler.text;
                if (authenticated && method != "GET") InvalidateReads();
                success?.Invoke(response);
            }
            else
            {
                var message = req.error;
                try
                {
                    string apiMessage = JsonUtility.FromJson<ErrorBody>(req.downloadHandler.text)?.error?.message;
                    if (!string.IsNullOrEmpty(apiMessage)) message = apiMessage;
                }
                catch { }
                if (req.responseCode == 401) message = "401: " + (string.IsNullOrEmpty(message) ? "Phiên đăng nhập đã hết hạn hoặc không hợp lệ." : message);
                if (req.responseCode == 403) message = "403: " + message;
                failure?.Invoke(message);
            }
        }
    }

    bool refreshing, refreshUnavailable;
    string renewedFrom, renewedTo;
    IEnumerator Renew(string previous)
    {
        refreshing=true;
        refreshUnavailable=false;
        renewedFrom=renewedTo=null;
        try
        {
            string token=PlayerPrefs.GetString(RefreshKey,PlayerPrefs.GetString(LegacyRefreshKey,""));
            if(string.IsNullOrEmpty(token)) yield break;
            var body=JsonUtility.ToJson(new RefreshTokenBody { refreshToken=token });
            yield return Request("POST","/api/auth/refresh",body,raw=>{
                if(AccessToken!=previous)return;
                var pair=JsonUtility.FromJson<AuthResult>(raw);
                if(string.IsNullOrEmpty(pair?.accessToken)||string.IsNullOrEmpty(pair.refreshToken))return;
                PlayerPrefs.SetString(TokenKey,pair.accessToken);
                PlayerPrefs.SetString(RefreshKey,pair.refreshToken);
                PlayerPrefs.SetString(LegacyRefreshKey,pair.refreshToken);
                PlayerPrefs.Save();
                renewedFrom=previous;
                renewedTo=pair.accessToken;
            },e=>refreshUnavailable=!e.StartsWith("401:")&&!e.StartsWith("403:"),false);
        }
        finally {refreshing=false;}
    }

    public IEnumerator Login(string login, string password, Action<string> done)
    {
        string result = null;
        yield return Request("POST", "/api/auth/login", JsonUtility.ToJson(new LoginBody { login = login, password = password }),
            raw => { SaveTokens(JsonUtility.FromJson<AuthResult>(raw)); result = "Đăng nhập thành công"; }, e => result = e, false);
        done?.Invoke(result);
    }
    [Serializable] class LoginBody { public string login; public string password; }
    [Serializable] class RefreshTokenBody { public string refreshToken; }
    [Serializable] class RegisterBody { public string username; public string email; public string password; public string displayName; public string starterPetCode; }
    public IEnumerator Register(string username, string email, string password, string petCode, Action<string> done)
    {
        string result = null;
        var body = new RegisterBody { username = username, email = email, password = password, displayName = username, starterPetCode = petCode };
        yield return Request("POST", "/api/auth/register", JsonUtility.ToJson(body), raw => { SaveTokens(JsonUtility.FromJson<AuthResult>(raw)); result = "Đăng ký thành công"; }, e => result = e, false);
        done?.Invoke(result);
    }
    void SaveTokens(AuthResult result)
    {
        if (result == null || string.IsNullOrEmpty(result.accessToken)) return;
        ClearCachedAccountData();
        PlayerPrefs.SetString(TokenKey, result.accessToken);
        PlayerPrefs.SetString(RefreshKey, result.refreshToken ?? "");
        PlayerPrefs.SetString(LegacyRefreshKey, result.refreshToken ?? "");
        if (result.user != null && !string.IsNullOrEmpty(result.user.username)) PlayerPrefs.SetString("username", result.user.username);
        PlayerPrefs.Save();
    }

    public IEnumerator LogoutFromServer(Action<string> done = null)
    {
        string refreshToken = PlayerPrefs.GetString(RefreshKey, PlayerPrefs.GetString(LegacyRefreshKey, ""));
        Logout(); // End the local session immediately, even if the API is offline.
        if (string.IsNullOrEmpty(refreshToken)) { done?.Invoke(null); yield break; }

        string error = null;
        string body = JsonUtility.ToJson(new RefreshTokenBody { refreshToken = refreshToken });
        yield return Request("POST", "/api/auth/logout", body, _ => { }, e => error = e, false);
        done?.Invoke(error);
    }

    public void Logout()
    {
        PlayerPrefs.DeleteKey(TokenKey);
        PlayerPrefs.DeleteKey(RefreshKey);
        PlayerPrefs.DeleteKey(LegacyRefreshKey);
        PlayerPrefs.DeleteKey("username");
        ClearCachedAccountData();
        PlayerPrefs.Save();
    }

    public bool TryGetCachedResponse(string path, out string response)
    {
        string key = GetCacheKey(path);
        response = string.IsNullOrEmpty(key) ? "" : PlayerPrefs.GetString(key, "");
        return !string.IsNullOrEmpty(response);
    }

    public void ClearCachedAccountData()
    {
        accountVersion++;
        InvalidateReads();
        PlayerPrefs.DeleteKey("mw.wallet.gold");
        PlayerPrefs.DeleteKey("mw.wallet.gems");
        PlayerPrefs.DeleteKey("mw.selectedMap");
        PlayerPrefs.DeleteKey("mw.selectedMapId");
        foreach (string path in CachedApiPaths)
        {
            string key = GetCacheKey(path);
            if (!string.IsNullOrEmpty(key)) PlayerPrefs.DeleteKey(key);
        }
        PlayerPrefs.Save();
    }

    static void CacheResponse(string path, string response)
    {
        string key = GetCacheKey(path);
        if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(response)) return;
        if(PlayerPrefs.GetString(key,"")!=response)PlayerPrefs.SetString(key,response);
    }

    static string GetCacheKey(string path)
    {
        switch (path)
        {
            case "/api/me": return ServerScope + "mw.cache.me";
            case "/api/pets": return ServerScope + "mw.cache.pets";
            case "/api/maps": return ServerScope + "mw.cache.maps";
            case "/api/quests": return ServerScope + "mw.cache.quests";
            case "/api/achievements": return ServerScope + "mw.cache.achievements";
            case "/api/inventory": return ServerScope + "mw.cache.inventory";
            default: return null;
        }
    }
}
