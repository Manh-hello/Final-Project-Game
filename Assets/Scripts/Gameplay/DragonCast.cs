using System.Collections;
using UnityEngine;

public sealed partial class BattleSession
{
    int castFace=1;
    float castDuration=.4f;
    readonly Sprite[] cleanPoses=new Sprite[16];
    readonly Sprite[] meteors=new Sprite[36];

    // The atlas was drawn in breath, claw, fireball, roar order.
    // Trim baked projectiles from launch/recovery poses without shifting the body pivot.
    Sprite DragonPose(BattleCatalog.Kit dragon,int slot,float age,float windup,float duration)
    {
        int row=slot<2?1-slot:slot;
        int phase=age<windup*.48f?0:age<windup?1:age<duration-.10f?2:3;
        int index=row*4+phase;
        // Use the clean recoil pose instead of the baked explosion below the muzzle.
        if(index==11)index=15;
        if(cleanPoses[index])return cleanPoses[index];
        var source=dragon.casts[index];
        // Keep the bright seed at the muzzle, crop the baked plume and smoke.
        float keep=index switch {2=>371f/512,10=>.717f,13=>.71f,14=>.704f,15=>.718f,_=>1};
        if(keep==1)return source;
        var rect=source.rect;
        rect.width=Mathf.Round(rect.width*keep);
        return cleanPoses[index]=Sprite.Create(source.texture,rect,new Vector2(.5f/keep,.5f),
            source.pixelsPerUnit,0,SpriteMeshType.FullRect);
    }

    // The original meteor descends diagonally inside each cell. Anchor its core
    // instead of the cell centre so the projectile travels on the damage path.
    Sprite MeteorFrame(Texture2D texture,int index)
    {
        if(meteors[index])return meteors[index];
        float w=texture.width/12f,h=texture.height/13f;
        var rect=new Rect(index%12*w,texture.height-(index/12+1)*h,w,h);
        float t=Mathf.Clamp01((index-12)/6f);
        var pivot=index<19?new Vector2(.36f+.17f*t,.34f-.19f*t):new Vector2(.55f,.23f);
        return meteors[index]=Sprite.Create(texture,rect,pivot,w/2.72f,0,SpriteMeshType.FullRect);
    }

    Sprite fireCore;
    Sprite FireCore(BattleCatalog.Kit dragon)
    {
        if(fireCore)return fireCore;
        var charge=dragon.casts[9];
        var cell=charge.rect;
        // Follow the circular core in the second charge pose, excluding the horns.
        float size=cell.width*(60f/512);
        var rect=new Rect(cell.x+cell.width*(338f/512),cell.y+cell.height*(305f/512),size,size);
        fireCore=Sprite.Create(charge.texture,rect,Vector2.one*.5f,size/.56f,0,SpriteMeshType.FullRect);
        return fireCore;
    }

    void ClearDragonArt(){
        if(fireCore)Destroy(fireCore);
        foreach(var sprite in cleanPoses)if(sprite)Destroy(sprite);
        foreach(var sprite in meteors)if(sprite)Destroy(sprite);
    }

    // One clock drives the pose, sound, visual origin and combat window.
    IEnumerator DragonEffect(BattleCatalog.Kit dragon,int slot,Transform caster,int facing,float began,
        float windup,float active,float speed,bool online,Vector3 launch)
    {
        float release=began+windup;
        while(Time.time<release && !Ended && caster)yield return null;
        if(!caster||Ended||Time.time>=release+active)yield break;
        bool claw=slot==0,breath=slot==1,ball=slot==2;
        var direction=Vector3.right*facing;
        var origin=online&&Time.time-release>.08f?launch:caster.position;
        var prefab=dragon.effects[slot];
        sound.PlayOneShot(dragon.sounds[slot],online?.22f:.36f);
        // The claw is drawn in the attack frames. A second slash would lag behind it.
        GameObject fx=null;
        SpriteRenderer art=null;
        Animator animator=null;
        Texture2D atlas=null;
        SpriteRenderer core=null;
        if(!claw){
            fx=Instantiate(prefab,origin,Quaternion.identity);
            foreach(var script in fx.GetComponentsInChildren<MonoBehaviour>())script.enabled=false;
            foreach(var col in fx.GetComponentsInChildren<Collider2D>())col.enabled=false;
            foreach(var rb in fx.GetComponentsInChildren<Rigidbody2D>())rb.simulated=false;
            art=fx.GetComponentInChildren<SpriteRenderer>();
            art.sortingLayerID=actor.sortingLayerID;art.sortingOrder=actor.sortingOrder+5;
            animator=fx.GetComponentInChildren<Animator>();
            atlas=art.sprite.texture;
            if(animator){
                animator.enabled=!ball;
                if(!ball){
                    var clip=animator.runtimeAnimatorController.animationClips[0];
                    animator.speed=clip.length/active;
                    animator.Play(0,0,Mathf.Clamp01((Time.time-release)/active));
                }
            }
            if(breath){
                // Anchor to the rendered dragon, including LateUpdate, evolution and remote poses.
                var model=caster==transform?view.transform:caster;
                fx.transform.SetParent(model,false);
                var frame=dragon.casts[2];
                var unit=frame.rect.width/(512f*frame.pixelsPerUnit);
                var mouth=new Vector3(75*facing,-45,0)*unit;
                // Jet starts at (14,72) in the 157x114 effect, measured from top left.
                var scale=new Vector3(5.7f*facing,2.55f,1);
                fx.transform.localScale=scale;
                fx.transform.localPosition=mouth+Vector3.Scale(scale,new Vector3(.645f,.15f,0));
            }else fx.transform.localScale=new Vector3(facing,1,1);
            if(ball){
                fx.transform.rotation=Quaternion.Euler(0,0,52*facing);
                core=new GameObject("Fireball core").AddComponent<SpriteRenderer>();
                core.transform.SetParent(fx.transform,false);
                core.sprite=FireCore(dragon);
                core.sortingLayerID=art.sortingLayerID;
                core.sortingOrder=art.sortingOrder+1;
            }
        }
        var hit=new System.Collections.Generic.HashSet<EnemyAI>();
        float previous=0;
        bool impact=false;
        while(!Ended && caster){
            float elapsed=Time.time-release;
            if(elapsed>=active)break;
            float t=elapsed/active;
            Vector3 center=claw||breath?caster.position+direction*(breath?2.65f:1.15f):
                origin+direction*(1.15f+speed*elapsed);
            if(fx){
                if(!breath)fx.transform.position=center+Vector3.up*(ball?-.18f:.04f);
                if(ball){
                    art.sprite=MeteorFrame(atlas,12+Mathf.Min(6,(int)(t*7)));
                    core.transform.localScale=Vector3.one*(1+.06f*Mathf.Sin(28*elapsed));
                    core.transform.localRotation=Quaternion.Euler(0,0,elapsed*290);
                }
                art.color=new Color(1,1,1,Mathf.Clamp01((1-t)*10));
            }
            if(!online&&Time.timeScale>0){
                float sweep=speed*(elapsed-previous)*.5f;
                var test=center-direction*sweep;
                foreach(var enemy in enemies){
                    if(!enemy.ActiveTarget)continue;
                    var delta=enemy.transform.position-test;
                    if(Mathf.Abs(delta.x)>(breath?2.2f:1.15f)+enemy.Radius+sweep||
                        Mathf.Abs(delta.y)>1.1f+enemy.Radius||!hit.Add(enemy))continue;
                    ApplySkillHit(Data.pet.skills[slot],enemy,facing,hit);
                    if(ball){
                        impact=true;
                        fx.transform.position=enemy.transform.position;
                        break;
                    }
                }
            }
            if(impact)break;
            previous=elapsed;
            yield return null;
        }
        if(impact&&fx&&!Ended){
            core.enabled=false;
            fx.transform.rotation=Quaternion.identity;
            fx.transform.localScale=new Vector3(facing,1,1);
            float start=Time.time;
            while(Time.time-start<.26f&&!Ended){
                float t=(Time.time-start)/.26f;
                art.sprite=MeteorFrame(atlas,19+Mathf.Min(15,(int)(16*t)));
                art.color=new Color(1,1,1,1-t*t);
                yield return null;
            }
        }
        if(fx)Destroy(fx);
    }
}
