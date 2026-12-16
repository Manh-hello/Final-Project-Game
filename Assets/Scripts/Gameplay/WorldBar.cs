using UnityEngine;

// Thanh máu (và mana nếu có) nổi trên đầu. Tự tạo bằng code nên chỉ cần Add Component vào prefab.
public class WorldBar : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] Mana mana;               // để trống = tự tìm; không có Mana thì không vẽ thanh mana
    [SerializeField] float width = 1f;
    [SerializeField] float height = 0.12f;
    [SerializeField] float gap = 0.15f;
    [SerializeField] bool hideWhenFull = false;
    [SerializeField] Color healthColor = new Color(0.85f, 0.15f, 0.15f);
    [SerializeField] Color manaColor = new Color(0.2f, 0.5f, 1f);
    [SerializeField] Color backColor = new Color(0f, 0f, 0f, 0.65f);

    static Sprite pixel;
    Transform root, hpFill, mpFill;

    static Sprite Pixel()
    {
        if (pixel) return pixel;
        var tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        // pivot bên trái để scale X chỉ co về phía trái
        pixel = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);
        return pixel;
    }

    void Awake()
    {
        if (!health) health = GetComponent<Health>();
        if (!mana) mana = GetComponent<Mana>();
    }

    void Start()
    {
        var parentSr = GetComponentInChildren<SpriteRenderer>();
        float top = parentSr ? parentSr.bounds.max.y - transform.position.y : 1f;

        root = new GameObject("Bars").transform;
        root.SetParent(transform, false);
        root.position = new Vector3(transform.position.x, transform.position.y + top + gap, transform.position.z);

        // bù scale của cha để thanh luôn đúng kích thước
        Vector3 ls = transform.lossyScale;
        root.localScale = new Vector3(
            Mathf.Abs(ls.x) > 0.0001f ? 1f / Mathf.Abs(ls.x) : 1f,
            Mathf.Abs(ls.y) > 0.0001f ? 1f / Mathf.Abs(ls.y) : 1f, 1f);

        int layerId = parentSr ? parentSr.sortingLayerID : 0;
        int order = (parentSr ? parentSr.sortingOrder : 0) + 50;

        hpFill = MakeBar(0f, healthColor, layerId, order);
        if (mana) mpFill = MakeBar(-(height + 0.05f), manaColor, layerId, order);

        if (health) { health.OnChanged += OnHealth; OnHealth(health.Current, health.Max); }
        if (mana) { mana.OnChanged += OnMana; OnMana(mana.Current, mana.Max); }
    }

    Transform MakeBar(float y, Color color, int layerId, int order)
    {
        var back = NewSr("Back", backColor, layerId, order);
        back.transform.localPosition = new Vector3(-width / 2f - 0.02f, y, 0f);
        back.transform.localScale = new Vector3(width + 0.04f, height + 0.04f, 1f);

        var fill = NewSr("Fill", color, layerId, order + 1);
        fill.transform.localPosition = new Vector3(-width / 2f, y, 0f);
        fill.transform.localScale = new Vector3(width, height, 1f);
        return fill.transform;
    }

    SpriteRenderer NewSr(string n, Color c, int layerId, int order)
    {
        var go = new GameObject(n);
        go.transform.SetParent(root, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Pixel();
        sr.color = c;
        sr.sortingLayerID = layerId;
        sr.sortingOrder = order;
        return sr;
    }

    void OnHealth(int cur, int max)
    {
        if (!hpFill) return;
        float r = max > 0 ? (float)cur / max : 0f;
        hpFill.localScale = new Vector3(width * r, height, 1f);
        if (hideWhenFull) root.gameObject.SetActive(cur < max && cur > 0);
    }

    void OnMana(int cur, int max)
    {
        if (!mpFill) return;
        float r = max > 0 ? (float)cur / max : 0f;
        mpFill.localScale = new Vector3(width * r, height, 1f);
    }

    void OnDestroy()
    {
        if (health) health.OnChanged -= OnHealth;
        if (mana) mana.OnChanged -= OnMana;
    }
}
