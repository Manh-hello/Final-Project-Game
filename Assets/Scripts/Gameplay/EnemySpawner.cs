using System.Collections;
using UnityEngine;

// Đặt trong scene, kéo prefab enemy vào. Sinh dần enemy trong một vùng, tối đa maxAlive con cùng lúc.
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] int totalToSpawn = 10;
    [SerializeField] int maxAlive = 4;
    [SerializeField] float interval = 2f;
    [SerializeField] float startDelay = 1f;

    [Header("Vùng sinh (ngang, quanh vị trí spawner)")]
    [SerializeField] float areaWidth = 20f;
    [SerializeField] float rayHeight = 10f;           // bắn tia từ trên xuống để tìm mặt đất
    [SerializeField] LayerMask groundMask = ~0;
    [SerializeField] float spawnLift = 0.6f;
    [SerializeField] Transform[] spawnPoints;         // tuỳ chọn: nếu có thì dùng các điểm này

    int spawned;
    public bool Finished => spawned >= totalToSpawn;

    void Start()
    {
        if (!enemyPrefab) { Debug.LogWarning("EnemySpawner: chưa gán prefab", this); return; }
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        yield return new WaitForSeconds(startDelay);
        while (!Finished)
        {
            if (EnemyAI.Alive < maxAlive) SpawnOne();
            yield return new WaitForSeconds(interval);
        }
    }

    void SpawnOne()
    {
        Vector2 pos;
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            pos = spawnPoints[Random.Range(0, spawnPoints.Length)].position;
        }
        else
        {
            float x = transform.position.x + Random.Range(-areaWidth / 2f, areaWidth / 2f);
            Vector2 from = new Vector2(x, transform.position.y + rayHeight);
            var hit = Physics2D.Raycast(from, Vector2.down, rayHeight * 3f, groundMask);
            if (!hit) return;                          // chỗ này không có đất, thử lại lần sau
            pos = hit.point + Vector2.up * spawnLift;
        }

        Instantiate(enemyPrefab, pos, Quaternion.identity);
        spawned++;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, new Vector3(areaWidth, 0.3f, 0f));
    }
}
