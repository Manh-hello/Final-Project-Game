using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [SerializeField] float speed = 6f;          // tốc độ ngang
    [SerializeField] float verticalSpeed = 5f;  // tốc độ lên xuống
    [SerializeField] float acceleration = 30f;  // càng lớn càng "gắt", nhỏ thì trượt mượt
    [SerializeField] SpriteRenderer sprite;
    [SerializeField] Animator anim;

    Rigidbody2D rb;
    Vector2 input;
    float freezeUntil;
    public void Freeze(float seconds) => freezeUntil = Time.time + seconds;
    float dashUntil, dashVelocity;
    bool flying,jumpQueued;
    float floorY,jumpSpeed;
    public void Configure(float value,bool dragon,float floor,float ceiling)
    {
        speed=verticalSpeed=value;
        flying=dragon;
        floorY=floor;
        jumpSpeed=Mathf.Sqrt(2*26f*Mathf.Max(3.5f,ceiling-floor-.05f));
        jumpQueued=false;
    }
    bool Grounded()
    {
        if(rb.position.y<=floorY+.025f)return true;
        if(!hull)hull=GetComponent<Collider2D>();
        int count=hull.Cast(Vector2.down,new ContactFilter2D{useTriggers=false},terrainHits,.055f);
        for(int i=0;i<count;i++){
            var hit=terrainHits[i];
            if(hit.normal.y>.65f && hit.collider.name.StartsWith("Ground_"))return true;
        }
        return false;
    }
    public void Dash(float facing) { dashUntil = Time.time + .18f; dashVelocity = facing * 18; }
    static readonly int IsMoving = Animator.StringToHash("IsMoving");

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        if (!sprite) sprite = GetComponent<SpriteRenderer>();
        if (!anim) anim = GetComponent<Animator>();
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;

        float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1f : 0f)
                - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1f : 0f);
        float y = (k.wKey.isPressed || k.upArrowKey.isPressed || k.spaceKey.isPressed ? 1f : 0f)
                - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1f : 0f);

        input = new Vector2(x, y);
        if(!flying && Time.timeScale>0 && (k.wKey.wasPressedThisFrame||k.upArrowKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame))
            jumpQueued=true;

        if (sprite && x != 0f) sprite.flipX = x < 0f;
        if (anim && anim.enabled) anim.SetBool(IsMoving, input != Vector2.zero);

        // bool attackPressed = k.jKey.wasPressedThisFrame
        //                 || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

        // if (attackPressed && anim) anim.SetTrigger("Attack");
    }

    readonly RaycastHit2D[] terrainHits = new RaycastHit2D[16];
    Collider2D hull;
    Vector2 Sweep(Vector2 velocity)
    {
        if (!hull) hull = GetComponent<Collider2D>();
        if (!hull || hull.isTrigger || velocity.x == 0) return velocity;
        // Prevent the rounded capsule riding up a ledge on a horizontal dash.
        var bounds = hull.bounds;
        float sign = Mathf.Sign(velocity.x);
        float step = Mathf.Abs(velocity.x) * Time.fixedDeltaTime;
        var filter = new ContactFilter2D { useTriggers = false };
        int count = Physics2D.BoxCast(bounds.center,
            new Vector2(.02f, Mathf.Max(.02f,bounds.size.y-.06f)), 0,
            Vector2.right*sign, filter, terrainHits, step + bounds.extents.x + .02f);
        for(int i=0;i<count;i++){
            var hit=terrainHits[i];
            if(hit.rigidbody==rb || !hit.collider.name.StartsWith("Ground_"))continue;
            if(sign*(hit.collider.bounds.center.x-bounds.center.x)<=0 || hit.distance<=0)continue;
            step=Mathf.Min(step,Mathf.Max(0,hit.distance-bounds.extents.x-.015f));
        }
        velocity.x=sign*step/Time.fixedDeltaTime;
        return velocity;
    }

    void FixedUpdate()
    {
        float dt=Time.fixedDeltaTime;
        bool frozen=Time.time<freezeUntil;
        bool dash=Time.time<dashUntil;
        Vector2 velocity=rb.linearVelocity;
        if(flying){
            var target=new Vector2(input.x*speed,input.y*verticalSpeed);
            velocity=frozen?Vector2.zero:Vector2.MoveTowards(velocity,target,acceleration*dt);
        }else{
            velocity.x=frozen?0:dash?dashVelocity:Mathf.MoveTowards(velocity.x,input.x*speed,acceleration*dt);
            if(velocity.y<=.01f && Grounded()){
                velocity.y=jumpQueued&&!frozen?jumpSpeed:0;
            }
            jumpQueued=false;
            velocity.y=Mathf.Max(-24,velocity.y-26f*dt);
            velocity.y=Mathf.Max(velocity.y,(floorY-rb.position.y)/dt);
        }
        rb.linearVelocity=Sweep(velocity);
    }
}
