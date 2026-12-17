using System;
using UnityEngine;

public class Mana : MonoBehaviour
{
    [SerializeField] int maxMana = 100;
    [SerializeField] float regenPerSecond = 5f;

    float current;
    int lastShown;

    public int Current => Mathf.FloorToInt(current);
    public int Max => maxMana;

    public event Action<int, int> OnChanged;   // (hiện tại, tối đa)

    void Awake() { current = maxMana; lastShown = maxMana; }
    public void ResetForBattle(int amount,float regen)
    {
        maxMana = Mathf.Max(1,amount);
        current = maxMana;
        regenPerSecond = regen;
        lastShown = -1;
        Notify();
    }
    void Start() => OnChanged?.Invoke(Current, maxMana);

    void Update()
    {
        if (regenPerSecond <= 0f || current >= maxMana) return;
        current = Mathf.Min(maxMana, current + regenPerSecond * Time.deltaTime);
        Notify();
    }

    public bool TrySpend(int cost)
    {
        if (cost <= 0) return true;
        if (current < cost) return false;
        current -= cost;
        Notify();
        return true;
    }

    public void Restore(int amount)
    {
        current = Mathf.Min(maxMana, current + amount);
        Notify();
    }

    void Notify()
    {
        int now = Current;
        if (now == lastShown) return;
        lastShown = now;
        OnChanged?.Invoke(now, maxMana);
    }
}
