using UnityEngine;
using UnityEngine.SceneManagement;

// The zone scenes select rules before loading the shared side-scrolling stage.
public sealed class CrystalField : MonoBehaviour
{
    static string requested;
    void Start()
    {
        requested=gameObject.scene.name;
        SceneManager.LoadScene("GamePlayMap1");
    }
    public static string TakeMode()
    {
        string value=requested;
        requested=null;
        return value;
    }
}