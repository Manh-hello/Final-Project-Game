using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public sealed partial class BattleSession : MonoBehaviour
{
    [Serializable] public class Skill { public string code,nameVi; public int level,damage,manaCost; public float cooldown,speed,lifeTime,windup,active,duration; }
    [Serializable] public class Pet { public string title,element;public int skin,auraStyle; public string code,stageName; public int maxHp,maxMana,level,evolutionStage; public float speed,regen,passiveHeal,crit; public Skill[] skills; }
    [Serializable] public class Spawn { public string element; public float affinity; public string monsterCode,nameVi,rarity,kind; public int level,count; public int maxHp,attackDamage,totalToSpawn,maxAlive; public float spawnInterval; }
    [Serializable] public class Match { public string room; public long sessionId; public Pet pet; public Spawn[] spawns; }
    [Serializable] class Progress { public bool isUnlocked; }
    [Serializable] class Map { public Progress progress; public string code,nameVi; public int id; }
    [Serializable] class Maps { public Map[] maps; }
    [Serializable] class Reward { public long id; public string status; public SavedDrop[] drops; public int expGained,goldGained,durationSec; }
    [Serializable] class SavedDrop { public int quantity; public Drop item; }
    [Serializable] class History { public Reward[] sessions; }
    [Serializable] class Drop { public string nameVi; public int quantity; }
    [Serializable] class Summary { public Reward session; public Drop[] drops; public string newPet; public Map[] unlockedMaps; }
    [Serializable] class StartRequest { public int mapId,difficulty; }
    [Serializable] class ZoneRequest { public bool rank; public int difficulty; }
    public static int Difficulty;
    public static readonly string[] Modes={"Thường","Khó","Ác mộng"};
    public static Match PendingRoom;
    public Match Data {get;private set;}
    public bool Ready {get;private set;}
    public bool Ended {get;private set;}
    public bool Saved {get;private set;}
    public int Kills {get; private set;}
    public int Wave {get;private set;}
    readonly Dictionary<string,int> kills = new();
    readonly Dictionary<GameObject,Stack<GameObject>> pool = new();
    readonly List<EnemyAI> enemies = new();
    public IEnumerable<EnemyAI> Targets => enemies.Where(e=>e.ActiveTarget);
    bool Full(Spawn spec){
        int all=0,same=0;
        foreach(var e in enemies){
            if(!e.ActiveTarget)continue;
            if(++all>=3)return true;
            if(e.name==spec.monsterCode && ++same>=Mathf.Max(1,spec.maxAlive))return true;
        }
        return false;
    }
    float nextHud;
    readonly float[] next = new float[4];
    MonsterWarsApiClient api;
    BattleCatalog catalog;
    BattleCatalog.Kit kit;
    BattleHud hud;
    Health hp;
    Mana mana;
    SpriteRenderer actor;
    PlayerController2D motor;
    Rigidbody2D body;
    AudioSource sound;
    int region, total, castIndex;
    float castTime = -10, hurtUntil;
    string map, payload;
    Sprite[][] enemyFrames;
    public bool Dashing => Ready && kit.code=="Wolf" && castIndex==3 && Time.time-castTime<.22f;

    T Ensure<T>() where T:Component => GetComponent<T>() ?? gameObject.AddComponent<T>();
    void Awake()
    {
        map=gameObject.scene.name;
        mode=CrystalField.TakeMode();
        region=map[^1]-'1';
        gameObject.tag="Player";
        foreach(var g in FindObjectsByType<GameManager>()) g.enabled=false;
        foreach(var s in FindObjectsByType<EnemySpawner>()) s.enabled=false;
        foreach(var panel in new[]{"WinPanel","GameOverPanel","HPBar","MPBar"})
            GameObject.Find("GameCanvas/"+panel)?.SetActive(false);
        hp=Ensure<Health>(); mana=Ensure<Mana>(); motor=GetComponent<PlayerController2D>();
        body=GetComponent<Rigidbody2D>(); actor=GetComponent<SpriteRenderer>();
        motor.enabled=false;
        sound=gameObject.AddComponent<AudioSource>();
        sound.playOnAwake=false;
        catalog=Resources.Load<BattleCatalog>("BattleCatalog");
        hp.OnDied+=Knockout;
        hp.OnDamaged+=_=>{hurtUntil=Time.time+.16f;Cue("hit");};
    }

    IEnumerator Start()
    {
        Time.timeScale=1;
        hud=gameObject.AddComponent<BattleHud>();
        hud.Build(this);
        api=MonsterWarsApiClient.Ensure();
        if(!api.IsAuthenticated) { hud.Error("Đăng nhập để vào trận",Restart); yield break; }
        string error=null;
        if(Mine || Arena){
            RegionName=Arena?"Đấu trường Thiên Vân":"Hang Ngọc Bích";
            if(Arena && PendingRoom!=null){
                Data=PendingRoom;PendingRoom=null;
            }else yield return api.Request("POST","/api/zones/join",JsonUtility.ToJson(new ZoneRequest{rank=Arena,difficulty=Arena?0:Difficulty}),s=>Data=JsonUtility.FromJson<Match>(s),e=>error=e);
        }else{
            Maps list=null;
            yield return api.Request("GET","/api/maps",null,s=>list=JsonUtility.FromJson<Maps>(s),e=>error=e);
            var selected=list?.maps?.FirstOrDefault(m=>m.code==map);
            if(selected==null){hud.Error(error??"Không tìm thấy bản đồ",Restart);yield break;}
            RegionName=selected.nameVi;
            nextUnlocked=list.maps.Any(m=>m.code=="GamePlayMap"+(region+2) && m.progress?.isUnlocked==true);
            var request=new StartRequest{mapId=selected.id,difficulty=Difficulty};
            yield return api.Request("POST","/api/sessions/start",JsonUtility.ToJson(request),s=>Data=JsonUtility.FromJson<Match>(s),e=>error=e);
        }
        if(Data?.pet?.skills?.Length!=4 || Data.spawns==null || (!Arena && Data.spawns.Length==0))
        {hud.Error(error??"Thiếu dữ liệu trận đấu",Restart);yield break;}
        if(!Arena)RegionName+=" • "+Modes[Difficulty];
        var pet=Data.pet;
        kit=catalog.Get(pet.code);
        hp.ResetForBattle(pet.maxHp); mana.ResetForBattle(pet.maxMana,pet.regen);
        motor.enabled=true;
        var animator=GetComponent<Animator>();
        animator.runtimeAnimatorController=kit.animator;
        // Display the directional frames directly, including all four cast rows.
        animator.enabled=false;
        actor.enabled=false;
        var child=new GameObject("Pet artwork");
        child.transform.SetParent(transform,false);
        var art=child.AddComponent<SpriteRenderer>();
        art.sortingLayerID=actor.sortingLayerID; art.sortingOrder=actor.sortingOrder;
        view=art;
        total=Data.spawns.Sum(x=>x.totalToSpawn);
        BuildFrames();
        hud.Bind(kit,pet);
        PrepareRoute();
        if(pet.evolutionStage>1||pet.auraStyle>0){
            Color tint=kit.code=="Dragon"?new Color(1,.42f,.07f):kit.code=="Wolf"?new Color(.14f,.8f,1):new Color(.88f,.33f,1);
            if(pet.auraStyle>0)tint=pet.auraStyle==1?Color.cyan:new Color(1,.35f,.8f);
            aura=Orb(0,0,3,.52f,tint);
            aura.sortingOrder=actor.sortingOrder-1;
            aura.transform.SetParent(transform,false);
            aura.transform.localPosition=Vector3.down*.67f;
            if(pet.auraStyle>0){
                motes=new SpriteRenderer[6];
                for(int i=0;i<motes.Length;i++){
                    var mote=motes[i]=Orb(0,0,.16f,.16f,tint);
                    mote.transform.SetParent(transform,false);
                }
            }
        }
        Theme(Arena?"boss":themes[region]);
        Ready=true;
        Debug.Log($"Battle ready {map} {pet.code} x{total}");
        if(Arena)yield return Duel();
        else if(Mine)yield return Vaults();
        else yield return Waves();
    }
    SpriteRenderer view,aura;
    SpriteRenderer[] motes;
    void LateUpdate()
    {
        if(!view)return;
        if(Ready && !Ended && !Arena)ConstrainPlayer();
        float age=Time.time-castTime;
        bool casting=age<castDuration;
        bool dragon=kit.code=="Dragon";
        bool moving=Arena?movingOnline:body.linearVelocity.sqrMagnitude>.1f;
        view.sprite=casting ? (dragon?DragonPose(kit,castIndex,age,Data.pet.skills[castIndex].windup,castDuration):kit.casts[4*castIndex+Mathf.Min(3,(int)(age*10))]) : kit.movement[(moving?6:0)+(int)(Time.time*(moving?11:6))%6];
        if(!casting && !moving && Data.pet.evolutionStage>1)
            view.sprite=PetForms.Get(kit.code,Data.pet.evolutionStage);
        if(aura){
            if(motes!=null)for(int i=0;i<motes.Length;i++){
                float t=Time.time*1.9f+i*Mathf.PI/3;
                motes[i].transform.localPosition=new Vector3(Mathf.Cos(t)*1.17f,-.4f+Mathf.Sin(t)*.21f+.22f*Mathf.Sin(3*t),0);
                motes[i].sortingOrder=actor.sortingOrder+(Mathf.Sin(t)>0?-1:2);
            }
            float pulse=.65f+.18f*Mathf.Sin(Time.time*4);
            aura.color=new Color(aura.color.r,aura.color.g,aura.color.b,casting?1:pulse);
            aura.transform.localScale=new Vector3((casting?3.5f:2.6f)*Data.pet.evolutionStage/2f,.34f,1);
        }
        if(kit.code=="FrostCub")casting=false;
        view.flipX=casting&&dragon?castFace<0:actor.flipX^(kit.code=="FrostCub");
        float scale=1+.05f*(Data.pet.evolutionStage-1);
        view.transform.localScale=Vector3.one*scale*(casting?.55f:1);
        view.transform.localPosition=casting?new Vector3(view.flipX?-.17f:.17f,.08f,0):Vector3.zero;
        view.color=Time.time<hurtUntil?new Color(1,.43f,.42f):PetForms.Tint(Data.pet.skin);
    }
    public float Remaining(int i)=>Mathf.Max(0,next[i]-Time.time);
    public void Cast(int i)
    {
        if(!Ready||Ended||Time.timeScale==0||i<0||i>3||Remaining(i)>0||Time.time-castTime<(kit.code=="Dragon"?castDuration:.28f))return;
        if(Arena){pendingCast=i;return;}
        var skill=Data.pet.skills[i];
        if(skill.code=="plant_heal" && hp.Current==hp.Max)return;
        if(!mana.TrySpend(skill.manaCost))return;
        castIndex=i;castTime=Time.time;next[i]=Time.time+skill.cooldown;
        int facing=actor.flipX?-1:1;
        if(kit.code=="Dragon"){
            castFace=facing;
            castDuration=skill.duration;
            StartCoroutine(DragonEffect(kit,i,transform,facing,castTime,skill.windup,skill.active,skill.speed,false,transform.position));
            return;
        }
        sound.PlayOneShot(kit.sounds[i],.36f);
        if(skill.code=="wolf_dash")motor.Dash(facing);
        if(skill.code=="plant_heal")hp.Heal(Mathf.RoundToInt(hp.Max*(.3f+.02f*(skill.level-1))));
        StartCoroutine(Release(skill,kit.effects[i],facing));
    }
    void ApplySkillHit(Skill s,EnemyAI enemy,int facing,HashSet<EnemyAI> hit)
    {
        float factor=(1+.04f*(Data.pet.level-1)+.12f*(s.level-1)+.15f*(Data.pet.evolutionStage-1));
        int tier=Data.pet.evolutionStage-1;
        bool crit=UnityEngine.Random.value<Data.pet.crit+(kit.code=="Dragon"?.05f*tier:0);
        int amount=Mathf.RoundToInt(s.damage*factor*enemy.Affinity*(crit?1.6f:1));
        enemy.Strike(s.code,amount,facing,crit);
        if(tier>0 && kit.code=="Wolf" && hp.Current<hp.Max)hp.Heal(Mathf.Max(1,amount*tier/20));
        if(tier>0 && kit.code=="CarnivorousPlant")mana.Restore(2*tier);
        if(s.code=="wolf_fang")hp.Heal(Mathf.Max(1,amount/5));
        if(crit||s.code=="ice_roar"||s.code=="plant_bite"||s.code=="dragon_echo")hud.Shake();
        if(s.code=="fire_ball"){
            foreach(var other in enemies)
                if(other.ActiveTarget && Vector2.Distance(other.transform.position,enemy.transform.position)<2.2f&&hit.Add(other))
                    other.Strike(s.code,amount/2,facing,false);
        }
    }
    IEnumerator Release(Skill s, GameObject prefab,int facing)
    {
        if(s.code!="wolf_dash")yield return new WaitForSeconds(.12f);
        if(Ended)yield break;
        if(!pool.TryGetValue(prefab,out var stack))pool[prefab]=stack=new Stack<GameObject>();
        GameObject fx;
        if(stack.Count>0)fx=stack.Pop();
        else{
            fx=Instantiate(prefab);
            foreach(var script in fx.GetComponentsInChildren<MonoBehaviour>())script.enabled=false;
            foreach(var col in fx.GetComponentsInChildren<Collider2D>())col.enabled=false;
            foreach(var rb in fx.GetComponentsInChildren<Rigidbody2D>())rb.simulated=false;
        }
        bool heal=s.code=="plant_heal",dash=s.code=="wolf_dash",beam=s.code=="fire_breath";
        var dir=Vector3.right*facing;
        var origin=transform.position+(heal||dash?Vector3.zero:dir*(beam?2.3f:1.15f));
        fx.transform.position=origin;
        fx.transform.localScale=new Vector3(facing*(beam?1.7f:1),1,1);
        fx.SetActive(true);
        foreach(var sr in fx.GetComponentsInChildren<SpriteRenderer>()){if(kit.code=="FrostCub")sr.color=Color.cyan;sr.sortingLayerID=actor.sortingLayerID;sr.sortingOrder=actor.sortingOrder+5;}
        foreach(var animator in fx.GetComponentsInChildren<Animator>())animator.Play(0,0,0);
        var hit=new HashSet<EnemyAI>();
        float elapsed=0;
        while(elapsed<s.lifeTime && !Ended){
            if(Time.timeScale==0){yield return null;continue;}
            fx.transform.position=heal||dash?transform.position:origin+dir*(s.speed*elapsed);
            if(!heal){
                foreach(var enemy in enemies){
                    if(!enemy.ActiveTarget)continue;
                    var delta=enemy.transform.position-fx.transform.position;
                    float radius=enemy.Radius;
                    if(Mathf.Abs(delta.x)>(beam?2.2f:1.15f)+radius||Mathf.Abs(delta.y)>1.1f+radius||!hit.Add(enemy))continue;
                    ApplySkillHit(s,enemy,facing,hit);

                }
            }
            elapsed+=Time.deltaTime;
            yield return null;
        }
        fx.SetActive(false);stack.Push(fx);
    }
    public static readonly string[][] codes={
        new[]{"Mushroom","Toad","Treant"},new[]{"Scorpion","Cobra","Emperor"},new[]{"Cub","Wraith","Golem"}};
    void BuildFrames()
    {
        enemyFrames=MakeFrames(catalog,region);
    }
    public static Sprite[][] MakeFrames(BattleCatalog catalog,int region)
    {
        var tex=catalog.regions[region];
        var yy=region==0?new[]{0,207,421,724}:region==1?new[]{0,365,725,1254}:new[]{0,209,444,724};
        int width=region==1?1254:2172;
        float sx=(float)tex.width/width,sy=(float)tex.height/yy[3];
        var enemyFrames=new Sprite[3][];
        for(int r=0;r<3;r++){
            enemyFrames[r]=new Sprite[3];
            int[] xx=region==1?new[]{0,385,785,1254}:new[]{0,724,1448,2172};
            for(int c=0;c<3;c++){
                var rect=new Rect(Mathf.Round(xx[c]*sx),tex.height-Mathf.Round(yy[r+1]*sy),Mathf.Floor((xx[c+1]-xx[c])*sx),Mathf.Floor((yy[r+1]-yy[r])*sy));
                enemyFrames[r][c]=Sprite.Create(tex,rect,new Vector2(.5f,.5f),rect.height/1.45f,0,SpriteMeshType.FullRect);
            }
        }
        return enemyFrames;
    }
    void OnDestroy(){
        CloseArena();
        if(enemyFrames!=null)foreach(var row in enemyFrames)foreach(var frame in row)Destroy(frame);
        if(chestArt){Destroy(chestArt.texture);Destroy(chestArt);}
        if(panorama)Destroy(panorama);
        ClearDragonArt();
        ReleaseArt();
        if(markSprite)Destroy(markSprite);
        Time.timeScale=1;
    }
    IEnumerator Waves()
    {
        var queue=new List<Spawn>[] {new(),new(),new()};
        foreach(var s in Data.spawns){
            int rank=Array.IndexOf(codes[region],s.monsterCode);
            for(int n=0;n<s.totalToSpawn;n++)queue[rank==2?2:rank==1||rank==0&&n>=2?1:0].Add(s);
        }
        for(int w=0;w<3;w++){
            yield return Approach(w);
            Wave=w+1;
            yield return new WaitForSeconds(1);
            int count=0;
            foreach(var s in queue[w]){
                while(Full(s))yield return null;
                var pos=SpawnPoint(count++);
                var ai=enemies.FirstOrDefault(e=>!e.gameObject.activeSelf && e.name==s.monsterCode);
                if(!ai){
                    ai=Instantiate(catalog.enemy,pos,Quaternion.identity).GetComponent<EnemyAI>();
                    ai.name=s.monsterCode;
                    enemies.Add(ai);
                    ai.GetComponent<Health>().OnDied+=()=>CountKill(s.monsterCode);
                }else{
                    ai.transform.position=pos;
                    ai.gameObject.SetActive(true);
                }
                int rank=Array.IndexOf(codes[region],s.monsterCode);
                ai.Setup(s,rank<0?null:enemyFrames[rank],rank,this);
                if(rank==2){Theme("boss");hud.Boss(ai.GetComponent<Health>(),s.nameVi+" • "+PetForms.Element(s.element));}
                yield return new WaitForSeconds(s.spawnInterval);
            }
            while(enemies.Exists(e=>e.ActiveTarget))yield return null;
            ClearZone(w);
        }
        if(Kills==total)End(true);
    }
    void End(bool win){
        if(Ended)return;
        Ended=true;Time.timeScale=0;
        music.Stop();
        Cue(win?"win":"loss");
        hud.Refresh(hp,mana,Wave,Kills,total);
        if(Mine){VaultResult(win);return;}
        string counts=string.Join(",",kills.Select(k=>"\""+k.Key+"\":"+k.Value));
        payload="{\"result\":\""+(win?"win":"lose")+"\",\"kills\":{"+counts+"}}";
        StartCoroutine(Finish());
    }
    IEnumerator Finish(){
        hud.Status("Đang lưu kết quả…");
        Summary result=null;
        string error=null;
        yield return api.Request("POST","/api/sessions/"+Data.sessionId+"/finish",payload,s=>result=JsonUtility.FromJson<Summary>(s),e=>error=e);
        if(!this)yield break;
        // A connection may drop after the server commits. Confirm this exact
        // session from history before asking the player to retry the same id.
        if(result?.session==null){
            yield return api.Request("GET","/api/sessions?limit=10",null,raw=>{
                var receipt=JsonUtility.FromJson<History>(raw)?.sessions?.FirstOrDefault(r=>r.id==Data.sessionId);
                if(receipt==null || receipt.status!=(hp.IsDead?"lose":"win"))return;
                result=new Summary{
                    session=receipt,
                    drops=(receipt.drops??Array.Empty<SavedDrop>()).Select(d=>new Drop{nameVi=d.item.nameVi,quantity=d.quantity}).ToArray(),
                    unlockedMaps=Array.Empty<Map>()
                };
            });
            if(result!=null && !hp.IsDead && region<2)
                yield return api.Request("GET","/api/maps",null,raw=>nextUnlocked=JsonUtility.FromJson<Maps>(raw).maps.Any(m=>m.code=="GamePlayMap"+(region+2)&&m.progress.isUnlocked));
        }
        if(result?.session==null){hud.Error(error??"Chưa lưu được kết quả",()=>StartCoroutine(Finish()));yield break;}
        Saved=true;
        string rewards=$"+{result.session.goldGained} vàng     •     +{result.session.expGained} EXP";
        if(result.drops.Length>0)rewards+="\n"+string.Join("   ",result.drops.Select(d=>d.nameVi+" ×"+d.quantity));
        if(result.unlockedMaps.Length>0)rewards+="\nMở khóa "+result.unlockedMaps[0].nameVi;
        if(!string.IsNullOrEmpty(result.newPet))rewards+="\nThú mới: "+result.newPet;
        bool advance=!hp.IsDead && region<2 && (nextUnlocked || result.unlockedMaps.Any(m=>m.code=="GamePlayMap"+(region+2)));
        hud.Result(!hp.IsDead,rewards,result.session.durationSec,Restart,advance?NextMap:null);
        Debug.Log("Battle saved "+rewards);
    }
    public void Restart(){Time.timeScale=1;SceneManager.LoadScene(mode??map);}
    public void Hub(){if(Arena && !Ended && Data!=null)SendLeave();Time.timeScale=1;SceneLoader.Load("MainMenu");}
    void Update(){
        if(!Ready||Ended||choosing)return;
        if(!Arena && Data.pet.passiveHeal>0 && Time.time>=healAt){
            healAt=Time.time+2;
            if(hp.Current<hp.Max)hp.Heal(Mathf.CeilToInt(hp.Max*Data.pet.passiveHeal*2));
        }
        var keys=Keyboard.current;
        if(Arena && Data.pet.code!="Dragon" && keys!=null &&
            (keys.wKey.wasPressedThisFrame||keys.upArrowKey.wasPressedThisFrame||keys.spaceKey.wasPressedThisFrame))jumpRequested=true;
        if(Keyboard.current?.bKey.wasPressedThisFrame==true)hud.ToggleBag();
        if(Keyboard.current?.qKey.wasPressedThisFrame==true)UseFruit();
        if(Keyboard.current?.escapeKey.wasPressedThisFrame==true)hud.Pause();
        if(Time.timeScale>0 && Time.unscaledTime>=nextHud){
            nextHud=Time.unscaledTime+.05f;
            hud.Refresh(hp,mana,Wave,Kills,total);
        }
    }
}
