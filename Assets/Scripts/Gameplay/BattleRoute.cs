using System.Collections;
using UnityEngine;

public sealed partial class BattleSession
{
    public Sprite Minion => enemyFrames[0][0];
    public float Ground { get; private set; }
    public float Left { get; private set; }
    public float Right { get; private set; }
    public string RouteHint { get; private set; }
    float finishX,flightTop;
    Sprite markSprite;
    static readonly string[] Zones = {"Tiền tuyến", "Tinh anh", "Cổng Boss"};

    void PrepareRoute()
    {
        Ground = transform.position.y;
        var collider=GetComponent<Collider2D>();
        collider.isTrigger=false;
        body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
        body.freezeRotation=true;
        body.gravityScale=0;
        // Clear even the highest platform while keeping terrain solid during dash.
        flightTop=Ground+3.8f;
        foreach(var c in FindObjectsByType<Collider2D>())
            if(!c.isTrigger && c.name.StartsWith("Ground_"))
                flightTop=Mathf.Max(flightTop,c.bounds.max.y+collider.bounds.extents.y+.35f);
        motor.Configure(Data.pet.speed,Data.pet.code=="Dragon",Ground,flightTop);
        var cam = Camera.main.GetComponent<ForestCameraFollow>();
        finishX = cam ? cam.mapMax.x - 12 : 94;
        Left = transform.position.x - 3;
        Right = finishX + 8;
        markSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0,0,1,1), Vector2.one*.5f, 1);
        GameObject.Find("Items_Preview")?.SetActive(false);
    }

    void ConstrainPlayer()
    {
        var p = body.position;
        var safe = new Vector2(Mathf.Clamp(p.x, Left, Right), Mathf.Clamp(p.y, Ground, flightTop));
        if (safe != p) body.position = safe;
    }

    IEnumerator Approach(int index)
    {
        float goal = index == 0 ? 8 : index == 1 ? finishX*.5f : finishX;
        float supply = (transform.position.x + goal)*.5f;
        var marker = Mark(goal, Ground+1.9f, .55f, .55f, new Color(1,.75f,.18f),45);
        var pickup = Mine || index == 0 ? null : Chest(supply);
        float trapX=goal-7;
        var trap=Mine || index==0 ? null : Mark(trapX,Ground-.52f,3,.17f,Color.red);
        int lastDistance=-1;
        while (transform.position.x < goal)
        {
            int distance = Mathf.CeilToInt(goal-transform.position.x);
            if(trap && transform.position.x>=trapX-6)
            {
                trap.color=new Color(1,.09f,.03f,.72f+.27f*Mathf.Sin(Time.time*15));
                if(transform.position.x>=trapX-.8f)
                {
                    Destroy(trap.gameObject);
                    trap=null;
                    Erupt(trapX,1.5f,1.3f);
                    if(body.position.y<Ground+1.3f)Impact(6+region*2);
                }
            }
            if(trap && transform.position.x>=trapX-6){RouteHint=Data.pet.code=="Dragon"?"Bẫy! Giữ W để bay lên":"Bẫy! Nhấn Space để nhảy";lastDistance=-1;}
            else if(distance!=lastDistance){lastDistance=distance;RouteHint=$"{(Mine?"Kho báu "+(index+1):Zones[index])}    {distance} m  →";}
            marker.transform.position = new Vector3(goal,Ground+1.9f+.16f*Mathf.Sin(Time.time*4),0);
            if (pickup && transform.position.x >= supply-.4f)
            {
                Collect(supply);
                Destroy(pickup.gameObject);
            }
            yield return null;
        }
        if(trap)Destroy(trap.gameObject);
        if(pickup)Destroy(pickup.gameObject);
        Destroy(marker.gameObject);
        RouteHint = null;
        Left = goal-5;
        if(CanRevive)checkpoint=new Vector2(goal,Ground);
        Right = goal+10;
        DamagePopup.Spawn(transform.position+Vector3.up*2,Zones[index],Color.yellow);
        foreach(float x in new[]{Left,Right})
            fences.Add(Mark(x,Ground+1,.09f,3.6f,new Color(1,.65f,.1f,.6f)));
    }

    readonly System.Collections.Generic.List<SpriteRenderer> fences = new();
    void ClearZone(int index)
    {
        foreach(var f in fences) Destroy(f.gameObject);
        fences.Clear();
        Right = finishX+10;
        if(index<2 && !Mine) DamagePopup.Spawn(transform.position+Vector3.up*1.5f,"Đã mở đường",Color.green);
    }

    Vector3 SpawnPoint(int count)
    {
        float x=transform.position.x;
        float sign = x-Left<4 ? 1 : Right-x<4 ? -1 : count%2==0 ? 1 : -1;
        return new Vector3(Mathf.Clamp(x+sign*5,Left+.4f,Right-.4f),Ground,0);
    }

    public SpriteRenderer Mark(float x,float y,float width,float height,Color color,float angle=0)
    {
        var sr=new GameObject("Battle FX").AddComponent<SpriteRenderer>();
        sr.sprite=markSprite;
        sr.sortingLayerID=actor.sortingLayerID;
        sr.sortingOrder=12;
        sr.transform.SetPositionAndRotation(new Vector3(x,y,0),Quaternion.Euler(0,0,angle));
        sr.transform.localScale=new Vector3(width,height,1);
        sr.color=color;
        return sr;
    }

    public void Fall(SpriteRenderer sr)
    {
        var ghost=Mark(sr.transform.position.x,sr.transform.position.y,1,1,Color.white);
        ghost.sprite=sr.sprite;
        ghost.flipX=sr.flipX;
        ghost.transform.localScale=sr.transform.lossyScale;
        StartCoroutine(Fade(ghost));
    }

    IEnumerator Fade(SpriteRenderer ghost)
    {
        for(float age=0;age<.32f;age+=Time.deltaTime)
        {
            ghost.color=new Color(1,.8f,.6f,1-age/.32f);
            ghost.transform.Rotate(0,0,Time.deltaTime*110);
            ghost.transform.position+=Vector3.down*Time.deltaTime;
            yield return null;
        }
        Destroy(ghost.gameObject);
    }

    public void Impact(int damage,bool freeze=false)
    {
        if(Ended || Protected || Dashing || Time.timeScale==0)return;
        hp.TakeDamage(damage);
        if(freeze && !Ended && !choosing){
            frozenUntil=Time.time+.55f;
            motor.Freeze(.55f);
            DamagePopup.Spawn(transform.position+Vector3.up*1.7f,"Đóng băng",Color.cyan);
        }
    }
}
