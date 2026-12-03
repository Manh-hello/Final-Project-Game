using TMPro;
using UnityEngine;

// Thanh máu / mana trên HUD (Canvas). Fill là RectTransform có Pivot X = 0, co theo scale X.
public class UIBar : MonoBehaviour
{
    public enum Source { Health, Mana }

    [SerializeField] Source source = Source.Health;
    [SerializeField] GameObject target;       // để trống = tự tìm object tag Player
    [SerializeField] RectTransform fill;
    [SerializeField] TMP_Text label;          // tuỳ chọn: hiện "80/100"
    [SerializeField] float smooth = 10f;

    float shown = 1f, goal = 1f;
    Health health;
    Mana mana;

    void Start()
    {
        if (!target) target = GameObject.FindGameObjectWithTag("Player");
        if (!target) { Debug.LogWarning("UIBar: không tìm thấy Player", this); return; }

        if (source == Source.Health)
        {
            health = target.GetComponent<Health>();
            if (health) { health.OnChanged += Set; Set(health.Current, health.Max); shown = goal; }
        }
        else
        {
            mana = target.GetComponent<Mana>();
            if (mana) { mana.OnChanged += Set; Set(mana.Current, mana.Max); shown = goal; }
        }
    }

    void Set(int cur, int max)
    {
        goal = max > 0 ? (float)cur / max : 0f;
        if (label) label.text = cur + "/" + max;
    }

    void Update()
    {
        shown = Mathf.Lerp(shown, goal, 1f - Mathf.Exp(-smooth * Time.unscaledDeltaTime));
        if (fill) fill.localScale = new Vector3(shown, 1f, 1f);
    }

    void OnDestroy()
    {
        if (health) health.OnChanged -= Set;
        if (mana) mana.OnChanged -= Set;
    }
}
