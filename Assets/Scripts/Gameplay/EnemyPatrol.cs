using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] float speed = 2f;
    [SerializeField] float patrolDistance = 4f;
    [SerializeField] int contactDamage = 10;
    [SerializeField] float damageCooldown = 1f;

    Rigidbody2D rb;
    Health health;
    Vector2 startPos;
    int dir = 1;
    float nextDamageTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        startPos = transform.position;
        health.OnDied += () => Destroy(gameObject);
    }

    void FixedUpdate()
    {
        float dx = transform.position.x - startPos.x;
        if (dx > patrolDistance) dir = -1;
        else if (dx < -patrolDistance) dir = 1;

        rb.linearVelocity = new Vector2(dir * speed, rb.linearVelocity.y);

        var sr = GetComponent<SpriteRenderer>();
        if (sr) sr.flipX = dir < 0;
    }

    void OnCollisionStay2D(Collision2D c)
    {
        if (!c.collider.CompareTag("Player") || Time.time < nextDamageTime) return;
        var hp = c.collider.GetComponent<Health>();
        if (hp == null) return;
        hp.TakeDamage(contactDamage);
        nextDamageTime = Time.time + damageCooldown;
    }
}