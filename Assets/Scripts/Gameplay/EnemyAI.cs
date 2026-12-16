using UnityEngine;

// Thay thế EnemyPatrol: tuần tra -> thấy Player thì đuổi -> đủ gần thì tấn công.
[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    public static int Alive { get; private set; }

    [Header("Di chuyển")]
    [SerializeField] float patrolSpeed = 1.5f;
    [SerializeField] float chaseSpeed = 3f;
    [SerializeField] float patrolDistance = 4f;

    [Header("Phát hiện")]
    [SerializeField] float detectRange = 6f;
    [SerializeField] float loseRange = 9f;

    [Header("Tấn công")]
    [SerializeField] float attackRange = 0.5f;          // khoảng cách giữa MÉP hai collider
    [SerializeField] int attackDamage = 10;
    [SerializeField] float attackCooldown = 1f;
    [SerializeField] string attackTrigger = "Attack";   // để trống nếu không có animation

    enum State { Patrol, Chase, Attack }
    State state = State.Patrol;

    Rigidbody2D rb;
    Health health;
    SpriteRenderer sr;
    Collider2D myCol, playerCol;
    Animator anim;
    Transform player;
    Health playerHealth;
    Vector2 startPos;
    int dir = 1;
    float nextAttack;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Alive = 0;

    void OnEnable() => Alive++;
    void OnDisable() => Alive--;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        sr = GetComponentInChildren<SpriteRenderer>();
        myCol = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
        startPos = transform.position;
        health.OnDied += () => Destroy(gameObject);
    }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) { player = p.transform; playerHealth = p.GetComponent<Health>(); playerCol = p.GetComponentInChildren<Collider2D>(); }
    }

    void FixedUpdate()
    {
        bool playerAlive = player && playerHealth && !playerHealth.IsDead;
        float dist = playerAlive ? Vector2.Distance(transform.position, player.position) : float.MaxValue;

        // khoảng cách giữa mép hai collider (đúng cả khi Player bay cao hơn enemy)
        float gap = dist;
        if (playerAlive && myCol && playerCol) gap = Mathf.Max(0f, myCol.Distance(playerCol).distance);

        if (!playerAlive) state = State.Patrol;
        else if (gap <= attackRange) state = State.Attack;
        else if (dist <= detectRange || (state == State.Chase && dist <= loseRange)) state = State.Chase;
        else state = State.Patrol;

        switch (state)
        {
            case State.Patrol: DoPatrol(); break;
            case State.Chase: DoChase(); break;
            case State.Attack: DoAttack(); break;
        }
    }

    void DoPatrol()
    {
        float dx = transform.position.x - startPos.x;
        if (dx > patrolDistance) dir = -1;
        else if (dx < -patrolDistance) dir = 1;
        Move(dir * patrolSpeed);
    }

    void DoChase()
    {
        dir = player.position.x >= transform.position.x ? 1 : -1;
        Move(dir * chaseSpeed);
    }

    void DoAttack()
    {
        dir = player.position.x >= transform.position.x ? 1 : -1;
        Move(0f);
        if (sr) sr.flipX = dir < 0;

        if (Time.time < nextAttack) return;
        nextAttack = Time.time + attackCooldown;

        if (anim && !string.IsNullOrEmpty(attackTrigger)) anim.SetTrigger(attackTrigger);
        playerHealth.TakeDamage(attackDamage);
    }

    void Move(float vx)
    {
        rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);
        if (sr && vx != 0f) sr.flipX = vx < 0f;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
