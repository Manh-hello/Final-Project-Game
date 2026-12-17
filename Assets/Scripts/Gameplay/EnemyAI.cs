using UnityEngine;

// Thay thế EnemyPatrol: tuần tra -> thấy Player thì đuổi -> đủ gần thì tấn công.
[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public partial class EnemyAI : MonoBehaviour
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
    Sprite[] frames;
    BattleSession battle;
    float flash, slow, stun, swing, push;
    int rank;
    public bool ActiveTarget => isActiveAndEnabled && !health.IsDead;
    public float Radius => transform.localScale.x * .5f;

    public float Affinity {get;private set;}=1;
    public void Setup(BattleSession.Spawn spec, Sprite[] poses, int tier, BattleSession owner)
    {
        Affinity=spec.affinity>0?spec.affinity:1;
        state=State.Patrol;
        flash=slow=stun=swing=push=nextAttack=0;
        rb.linearVelocity=Vector2.zero;
        sr.color=Color.white;
        frames=poses; rank=tier;
        if(anim && frames!=null) anim.enabled=false;
        if(frames!=null)sr.sprite=frames[0];
        attackTrigger="";
        sr.sortingOrder=8;
        transform.localScale=Vector3.one*(tier==2?1.95f:tier==1?1.18f:1);
        health.ResetForBattle(spec.maxHp);
        attackDamage=spec.attackDamage;
        chaseSpeed=tier==2?3.3f:tier==1?2.2f:2.75f;
        attackRange=tier==2?.8f:tier==1?.65f:.32f;
        detectRange=loseRange=250;
        rb.gravityScale=0;
        rb.freezeRotation=true;
        myCol.isTrigger=true;
        battle=owner;
        BeginPattern(spec.monsterCode);
        sr.sortingLayerID=battle.GetComponent<SpriteRenderer>().sortingLayerID;
        sr.sharedMaterial=battle.GetComponent<SpriteRenderer>().sharedMaterial;
        Physics2D.IgnoreCollision(myCol,battle.GetComponent<Collider2D>());
    }
    public void Strike(string code,int amount,int facing,bool critical)
    {
        if(health.IsDead)return;
        flash=Time.time+.12f;
        if(code=="ice_roar" || code=="dragon_echo" || code=="plant_bite"){
            stun=Time.time+(rank==2?.25f:.85f);push=facing*(rank==2?3:8);
        }
        if(code=="ice_wave" || code=="ice_bite" || code=="wolf_howl" || code=="thorn_vine")slow=Time.time+2;
        if(critical)DamagePopup.Spawn(transform.position+Vector3.up*1.5f,"CRIT",Color.yellow);
        health.TakeDamage(amount);
        if(!health.IsDead && (code=="plant_venom"||code=="fire_breath"))StartCoroutine(Burn(amount/4));
    }
    System.Collections.IEnumerator Burn(int damage){
        for(int i=0;i<3;i++){
            yield return new WaitForSeconds(.55f);
            if(health.IsDead)yield break;
            health.TakeDamage(damage);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Alive = 0;

    void OnEnable() => Alive++;
    void OnDisable() { Alive--; ClearWarning(); }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        sr = GetComponentInChildren<SpriteRenderer>();
        myCol = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
        startPos = transform.position;
        health.OnDied += () => { if(battle){battle.Fall(sr);gameObject.SetActive(false);} else Destroy(gameObject); };
    }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) { player = p.transform; playerHealth = p.GetComponent<Health>(); playerCol = p.GetComponentInChildren<Collider2D>(); }
    }

    void FixedUpdate()
    {
        if(battle){
            sr.color=Time.time<flash?new Color(1,.35f,.28f):Time.time<slow?Color.cyan:Color.white;
            if(frames!=null)sr.sprite=frames[Time.time<swing?2:(int)(Time.time*5)%2];
            sr.flipX=frames!=null?dir>0:dir<0;
            if(Time.time<stun){
                ClearWarning();
                rb.linearVelocity=new Vector2(push,0);
                push=Mathf.MoveTowards(push,0,35*Time.fixedDeltaTime);
                return;
            }
            TickPattern();
            return;
        }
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
        if(battle){
            Vector2 heading=player.position-transform.position;
            rb.linearVelocity=heading.normalized*chaseSpeed*(Time.time<slow?.4f:1);
        } else Move(dir * chaseSpeed);
    }

    void DoAttack()
    {
        dir = player.position.x >= transform.position.x ? 1 : -1;
        if(battle)rb.linearVelocity=Vector2.zero;
        else Move(0f);
        if (sr) sr.flipX = frames!=null?dir>0:dir<0;

        if (Time.time < nextAttack) return;
        nextAttack = Time.time + attackCooldown;

        if (anim && !string.IsNullOrEmpty(attackTrigger)) anim.SetTrigger(attackTrigger);
        swing=Time.time+.28f;
        if(!battle||!battle.Dashing)playerHealth.TakeDamage(attackDamage);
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
