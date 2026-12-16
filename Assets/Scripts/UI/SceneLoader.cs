using UnityEngine.SceneManagement;

public static class SceneLoader
{
    public static string TargetScene { get; private set; }

    public static string ConsumeTargetScene(string fallbackScene)
    {
        string target = string.IsNullOrEmpty(TargetScene) ? fallbackScene : TargetScene;
        TargetScene = null;
        return target;
    }

    // Dùng màn load mặc định
    public static void Load(string sceneName) => Load(sceneName, "LoadingScene");

    // Dùng màn load riêng cho từng map
    public static void Load(string sceneName, string loadingScene)
    {
        TargetScene = sceneName;
        SceneManager.LoadScene(loadingScene);
    }
}
