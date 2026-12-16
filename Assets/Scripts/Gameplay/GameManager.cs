using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] Health player;
    [SerializeField] EnemySpawner spawner;       // tuỳ chọn
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject winPanel;

    bool ended;
    bool seenEnemy;

    void Start()
    {
        Time.timeScale = 1f;
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (winPanel) winPanel.SetActive(false);
        if (player) player.OnDied += GameOver;
    }

    void OnDisable()
    {
        if (player) player.OnDied -= GameOver;
        Time.timeScale = 1f;
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k != null && k.rKey.wasPressedThisFrame) Restart();
        if (ended) return;

        if (EnemyAI.Alive > 0) seenEnemy = true;

        bool spawnerDone = spawner == null || spawner.Finished;
        if (seenEnemy && spawnerDone && EnemyAI.Alive == 0) Win();
    }

    void GameOver() { ended = true; if (gameOverPanel) gameOverPanel.SetActive(true); Time.timeScale = 0f; }
    void Win()      { ended = true; if (winPanel) winPanel.SetActive(true); Time.timeScale = 0f; }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToHub()
    {
        Time.timeScale = 1f;
        SceneLoader.Load("MainMenu");
    }
}
