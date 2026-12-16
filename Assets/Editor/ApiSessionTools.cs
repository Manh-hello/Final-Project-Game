#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

static class ApiSessionTools
{
    [MenuItem("Monster Wars/Clear local API session")]
    static void ClearLocalApiSession()
    {
        PlayerPrefs.DeleteKey(MonsterWarsApiClient.TokenKey);
        PlayerPrefs.DeleteKey("refreshToken");
        PlayerPrefs.DeleteKey("mw.refreshToken");
        PlayerPrefs.Save();
        Debug.Log("Local Monster Wars API session cleared. The next Play Mode launch will show the login screen.");
    }
}
#endif
