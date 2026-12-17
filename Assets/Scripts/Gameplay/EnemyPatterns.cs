using UnityEngine;
using System.Collections;

public partial class EnemyAI
{
    enum MoveType { Leap, Spore, Acid, Charge, Frost, Combo, Root, Slam, Summon, Storm, Blink, Spike, Freeze }
    enum Step { Track, Warn, Action, Rest }
    Step step;
    MoveType move;
    string species;
    float until, duration, origin, destination, reach, baseY, aimY;
    bool enraged, landed;
    int cycle;
    SpriteRenderer warning;
    static readonly Color Poison = new Color(.52f,1,.13f);
    static readonly Color Sand = new Color(1,.66f,.13f);

    void BeginPattern(string code)
    {
        species=code;
        step=Step.Track;
        until=Time.time+.45f;
        cycle=0;
        enraged=false;
        baseY=battle.Ground+(rank==2?.58f:rank==1?.1f:0);
        rb.position=new Vector2(transform.position.x,baseY);
        transform.position=new Vector3(rb.position.x,baseY,0);
        rb.linearVelocity=Vector2.zero;
        if(rank==2)DamagePopup.Spawn(transform.position+Vector3.up*2,"BOSS",Sand);
    }
    void ClearWarning()
    {
        if(warning) Destroy(warning.gameObject);
        warning=null;
        step=Step.Track;
    }
    float Limit(float x)=>Mathf.Clamp(x,battle.Left+.4f,battle.Right-.4f);
    bool Missile => move==MoveType.Spore || move==MoveType.Acid || move==MoveType.Frost;
    bool Rush => move==MoveType.Leap || move==MoveType.Charge || move==MoveType.Combo;

    MoveType Pattern()
    {
        int i=cycle%3;
        return species switch {
            "Mushroom"=>MoveType.Spore,
            "Cobra"=>MoveType.Acid,
            "Scorpion"=>MoveType.Charge,
            "Cub"=>MoveType.Combo,
            "Wraith"=>MoveType.Frost,
            "Treant"=>i==0?MoveType.Root:i==1?MoveType.Slam:MoveType.Summon,
            "Emperor"=>i==0?MoveType.Storm:i==1?MoveType.Blink:MoveType.Summon,
            "Golem"=>i==0?MoveType.Spike:i==1?MoveType.Freeze:MoveType.Slam,
            _=>MoveType.Leap
        };
    }

    void TickPattern()
    {
        if(battle.Ended)return;
        float now=Time.time, dt=Time.fixedDeltaTime;
        Vector2 target=battle.transform.position;
        float x=Limit(rb.position.x);
        rb.linearVelocity=Vector2.zero;
        if(rank==2 && !enraged && health.Current*2<=health.Max){
            enraged=true;
            DamagePopup.Spawn(transform.position+Vector3.up*2,"CUỒNG NỘ",Color.red);
        }
        if(step==Step.Action){
            float t=Mathf.Clamp01(1-(until-now)/duration);
            if(Rush){
                float y=baseY+(move==MoveType.Leap?Mathf.Sin(Mathf.PI*t)*(species=="Toad"?1.65f:.85f):0);
                x=Mathf.Lerp(origin,destination,t);
                rb.MovePosition(new Vector2(x,y));
                if(!landed && (move!=MoveType.Leap || t>.64f) && Vector2.Distance(target,new Vector2(x,y))<1.2f){
                    landed=true;
                    battle.Impact(attackDamage);
                }
            }
            if(t>=1){
                if(species=="Toad" || species=="Scorpion")StartCoroutine(Pool(destination));
                step=Step.Rest;
                until=now+(enraged?.38f:rank==2?.86f:1f);
            }
            return;
        }
        if(step==Step.Warn){
            if(move!=MoveType.Frost)rb.MovePosition(new Vector2(x,baseY));
            if(warning)warning.color=new Color(1,.12f,.06f,.35f+.24f*Mathf.Sin(now*20));
            if(now>=until)Execute(target);
            return;
        }
        dir=target.x>=x?1:-1;
        float ground=species=="Wraith"?baseY+.65f+.28f*Mathf.Sin(now*3):baseY;
        if(step==Step.Rest && now<until){rb.MovePosition(new Vector2(x,ground));return;}
        step=Step.Track;
        move=Pattern();
        float range=Missile?6.5f:move==MoveType.Slam?2.7f:rank==2?8:species=="Slime"?2.4f:4.6f;
        if(Mathf.Abs(target.x-x)>range){
            x=Limit(x+dir*dt*chaseSpeed*(now<slow?.4f:1)*(enraged?1.35f:1));
        }else if(now>=until){
            origin=x;
            aimY=target.y;
            destination=Limit(move==MoveType.Slam?x:target.x);
            reach=move==MoveType.Slam?2.8f:move==MoveType.Storm?2.2f:move==MoveType.Freeze?1.8f:1.25f;
            if(enraged)reach+=.3f;
            float width=Rush?Mathf.Abs(destination-origin)+1.4f:reach*2;
            warning=battle.Mark(Rush?(origin+destination)*.5f:destination,battle.Ground-.52f,width,.18f,Color.red);
            step=Step.Warn;
            until=now+(rank==2?(enraged?.56f:.88f):.44f);
            cycle++;
        }
        rb.MovePosition(new Vector2(x,ground));
    }

    void Execute(Vector2 target)
    {
        ClearWarning();
        step=Step.Action;
        landed=false;
        duration=move==MoveType.Leap?.58f:move==MoveType.Combo?.33f:.25f;
        swing=until=Time.time+duration;
        if(Rush){
            if(move==MoveType.Combo)StartCoroutine(SecondBite());
            return;
        }
        if(Missile){StartCoroutine(Projectile(move==MoveType.Frost?Color.cyan:Poison,move==MoveType.Acid));return;}
        if(move==MoveType.Blink)rb.position=new Vector2(destination,baseY);
        if(move==MoveType.Summon){
            StartCoroutine(Phantom(dir));
            if(enraged)StartCoroutine(Phantom(-dir));
            return;
        }
        float height=move==MoveType.Slam?.9f:2.6f;
        battle.Erupt(destination,reach,height);
        if(Mathf.Abs(target.x-destination)<=reach && target.y-battle.Ground<height)
            battle.Impact(attackDamage,move==MoveType.Freeze);
    }

    IEnumerator SecondBite()
    {
        yield return new WaitForSeconds(.54f);
        if(Time.time<stun)yield break;
        swing=Time.time+.2f;
        if(Vector2.Distance(transform.position,battle.transform.position)<1.35f)battle.Impact(attackDamage/2);
    }
    IEnumerator Pool(float x)
    {
        var puddle=battle.Orb(x,battle.Ground-.5f,2.6f,.48f,Poison);
        Destroy(puddle.gameObject,2);
        for(int n=0;n<3;n++){
            yield return new WaitForSeconds(.6f);
            if(Mathf.Abs(battle.transform.position.x-x)<1 && battle.transform.position.y<battle.Ground+.6f)
                battle.Impact(Mathf.Max(1,attackDamage/3));
        }
    }
    IEnumerator Projectile(Color color,bool acid)
    {
        Vector2 point=rb.position;
        Vector2 delta=new Vector2(destination,aimY)-point;
        Vector2 velocity=(delta.sqrMagnitude<.01f?Vector2.right*dir:delta.normalized)*6;
        var bolt=battle.Orb(point.x,point.y,.72f,.72f,color);
        Destroy(bolt.gameObject,2.1f);
        for(float t=0;t<2 && bolt;t+=Time.deltaTime){
            point+=velocity*Time.deltaTime;
            bolt.transform.position=point;
            if(Vector2.Distance(point,battle.transform.position)<.75f){
                battle.Impact(attackDamage);
                if(acid)StartCoroutine(Pool(point.x));
                break;
            }
            yield return null;
        }
        if(bolt)Destroy(bolt.gameObject);
    }
    IEnumerator Phantom(int side)
    {
        // Temporary summons never affect the server's kill quota.
        float x=Limit(destination-side*4);
        var shade=battle.Mark(x,battle.Ground,.9f,.9f,new Color(1,1,1,.78f));
        shade.sprite=battle.Minion;
        shade.flipX=side>0;
        Destroy(shade.gameObject,2);
        for(float t=0;t<1.8f && shade;t+=Time.deltaTime){
            x+=side*Time.deltaTime*5;
            shade.transform.position=new Vector3(x,battle.Ground+.3f*Mathf.Abs(Mathf.Sin(t*7)),0);
            if(Vector2.Distance(shade.transform.position,battle.transform.position)<.85f){
                battle.Impact(attackDamage/2);break;
            }
            yield return null;
        }
        if(shade)Destroy(shade.gameObject);
    }
}
