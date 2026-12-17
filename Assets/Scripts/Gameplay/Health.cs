using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 100;

    [Header("Hiện số sát thương")]
    [SerializeField] bool showPopup = true;
    [SerializeField] Color popupColor = Color.white;
    [SerializeField] Vector3 popupOffset = new Vector3(0f, 1f, 0f);

    public int Current { get; private set; }
    public int Max => maxHealth;
    public bool IsDead => Current <= 0;

    public event Action<int, int> OnChanged;   // (hiện tại, tối đa)
    public event Action<int> OnDamaged;        // lượng sát thương vừa nhận
    public event Action OnDied;

    void Awake() => Current = maxHealth;
    public void ResetForBattle(int hp)
    {
        Current = maxHealth = Mathf.Max(1,hp);
        OnChanged?.Invoke(Current, Max);
    }
    void Start() => OnChanged?.Invoke(Current, maxHealth);

    public void Sync(int value)
    {
        Current = Mathf.Clamp(value,0,Max);
        OnChanged?.Invoke(Current,Max);
    }
    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;
        Current = Mathf.Max(0, Current - amount);

        if (showPopup)
            DamagePopup.Spawn(transform.position + popupOffset, amount.ToString(), popupColor);

        OnDamaged?.Invoke(amount);
        OnChanged?.Invoke(Current, maxHealth);
        if (IsDead) OnDied?.Invoke();
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0) return;
        Current = Mathf.Min(maxHealth, Current + amount);

        if (showPopup)
            DamagePopup.Spawn(transform.position + popupOffset, "+" + amount, new Color(0.3f, 1f, 0.4f));

        OnChanged?.Invoke(Current, maxHealth);
    }
}
