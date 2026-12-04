using System.Collections;
using UnityEngine;

// Script CHẨN ĐOÁN tạm thời. Gắn vào GameManager, nhấn Play, đọc Console. Xong thì xóa.
public class GameplayDoctor : MonoBehaviour
{
    Transform player;
    Collider2D playerCol;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(1f);
        Check();
        InvokeRepeating(nameof(Report), 1f, 2f);
    }

    void Check()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (!p) { Debug.LogError("[Doctor] KHÔNG có object nào tag 'Player' -> enemy không đánh được, UIBar không tìm thấy Player"); return; }
        player = p.transform;
        playerCol = p.GetComponentInChildren<Collider2D>();
        Debug.Log($"[Doctor] Player = '{p.name}', collider = {(playerCol ? playerCol.GetType().Name + (playerCol.isTrigger ? " (IS TRIGGER)" : "") : "KHÔNG CÓ")}");

        var h = p.GetComponent<Health>();
        if (!h) Debug.LogError("[Doctor] Player KHÔNG có Health (Health phải nằm trên đúng object tag Player)");
        else { h.OnDamaged += d => Debug.Log($"[Doctor] Player bị trừ {d} máu -> {h.Current}/{h.Max}"); Debug.Log($"[Doctor] Player Health {h.Current}/{h.Max}"); }

        var m = p.GetComponent<Mana>();
        if (!m) Debug.LogError("[Doctor] Player KHÔNG có Mana (Mana phải nằm trên CÙNG object với SkillManager)");
        else { m.OnChanged += (c, mx) => Debug.Log($"[Doctor] Mana {c}/{mx}"); Debug.Log($"[Doctor] Player Mana {m.Current}/{m.Max}"); }

        var sm = p.GetComponent<SkillManager>();
        if (!sm) Debug.LogError("[Doctor] SkillManager KHÔNG nằm trên object Player (nên Mana không bị trừ)");
        if (typeof(SkillSlot).GetField("manaCost") == null)
            Debug.LogError("[Doctor] SkillSlot chưa có 'manaCost' -> CHƯA sửa SkillManager.cs nên skill không tốn mana");
        else if (sm != null)
            foreach (var s in sm.skills)
                Debug.Log($"[Doctor] Skill '{s.id}' manaCost = {typeof(SkillSlot).GetField("manaCost").GetValue(s)}");
        if (sm != null && typeof(SkillSlot).GetField("manaCost") != null && !SkillManagerUsesMana())
            Debug.LogWarning("[Doctor] Nhớ kiểm tra hàm Cast có dòng: if (mana != null && !mana.TrySpend(s.manaCost)) return;");

        foreach (var e in FindObjectsByType<EnemyAI>(FindObjectsSortMode.None))
            foreach (var mb in e.GetComponents<MonoBehaviour>())
                if (mb && mb.GetType().Name == "EnemyPatrol")
                    Debug.LogWarning($"[Doctor] '{e.name}' VẪN còn EnemyPatrol cũ -> xóa khỏi prefab Enemy_Slime", e);
        if (FindObjectsByType<EnemyAI>(FindObjectsSortMode.None).Length == 0)
            Debug.LogWarning("[Doctor] Chưa thấy enemy nào mang EnemyAI (nếu spawner chưa sinh thì bỏ qua; nếu đã sinh thì prefab chưa có EnemyAI)");
    }

    static bool SkillManagerUsesMana() => true; // không kiểm tra được bằng reflection, chỉ nhắc

    void Report()
    {
        if (!player) return;
        foreach (var e in FindObjectsByType<EnemyAI>(FindObjectsSortMode.None))
        {
            var col = e.GetComponent<Collider2D>();
            float center = Vector2.Distance(e.transform.position, player.position);
            float gap = (col && playerCol) ? col.Distance(playerCol).distance : -1f;
            Debug.Log($"[Doctor] {e.name}: cách tâm {center:F2}, cách mép {gap:F2}", e);
            break; // chỉ báo con đầu tiên
        }
    }
}