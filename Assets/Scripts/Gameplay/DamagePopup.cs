using TMPro;
using UnityEngine;

// Số sát thương bay lên rồi mờ dần. Không cần prefab: gọi DamagePopup.Spawn(...)
public class DamagePopup : MonoBehaviour
{
    const float Life = 0.8f;
    const float RiseSpeed = 1.6f;

    TextMeshPro tmp;
    float t;
    Color baseColor;

    public static void Spawn(Vector3 pos, string text, Color color, float size = 5f)
    {
        pos.x += Random.Range(-0.3f, 0.3f);
        pos.z = 0f;

        var go = new GameObject("DamagePopup");
        go.transform.position = pos;
        go.AddComponent<DamagePopup>().Init(text, color, size);
    }

    void Init(string text, Color color, float size)
    {
        baseColor = color;
        tmp = gameObject.AddComponent<TextMeshPro>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;
        tmp.sortingLayerID = SortingLayer.NameToID("Foreground");
        tmp.sortingOrder = 200;
    }

    void Update()
    {
        t += Time.deltaTime;
        transform.position += Vector3.up * RiseSpeed * Time.deltaTime;

        float a = 1f - Mathf.Clamp01((t - Life * 0.4f) / (Life * 0.6f));
        tmp.color = new Color(baseColor.r, baseColor.g, baseColor.b, a);

        if (t >= Life) Destroy(gameObject);
    }
}
