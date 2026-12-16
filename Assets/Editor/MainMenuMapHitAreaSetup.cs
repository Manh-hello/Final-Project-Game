using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class MainMenuMapHitAreaSetup
{
    [MenuItem("Tools/Monster Wars/Save MainMenu map click areas")]
    static void SaveMapClickAreas()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.name != "MainMenu")
        {
            EditorUtility.DisplayDialog("Monster Wars", "Open MainMenu before saving map click areas.", "OK");
            return;
        }

        var canvasObject = GameObject.Find("MainCanvas");
        var canvas = canvasObject != null ? canvasObject.GetComponent<Canvas>() : null;
        if (canvas == null)
        {
            EditorUtility.DisplayDialog("Monster Wars", "MainCanvas was not found in the open scene.", "OK");
            return;
        }

        var bounds = new[]
        {
            new Rect(0.15f, 0.285f, 0.20f, 0.365f),
            new Rect(0.35f, 0.285f, 0.18f, 0.365f),
            new Rect(0.53f, 0.285f, 0.17f, 0.365f),
        };

        for (var i = 0; i < bounds.Length; i++)
        {
            var name = "MapCardHitArea" + (i + 1);
            var existing = canvas.transform.Find(name);
            var go = existing != null
                ? existing.gameObject
                : new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            if (existing == null)
            {
                Undo.RegisterCreatedObjectUndo(go, "Create MainMenu map click area");
                go.transform.SetParent(canvas.transform, false);
            }

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(bounds[i].xMin, bounds[i].yMin);
            rect.anchorMax = new Vector2(bounds[i].xMax, bounds[i].yMax);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = go.GetComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0f);
            image.raycastTarget = true;

            var button = go.GetComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.targetGraphic = image;
            EditorUtility.SetDirty(go);
        }

        SetWalletPlaceholder("CoinText");
        SetWalletPlaceholder("GemText");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Saved three transparent map click areas to MainMenu/MainCanvas.");
    }

    static void SetWalletPlaceholder(string objectName)
    {
        var go = GameObject.Find(objectName);
        var text = go != null ? go.GetComponent<TMP_Text>() : null;
        if (text == null) return;
        text.text = "--";
        EditorUtility.SetDirty(text);
    }
}
