using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed partial class BattleSession
{
    string mode;
    public bool Mine=>mode=="CrystalMine";
    public bool Arena=>mode=="CrystalArena";
    float healAt;
    Sprite panorama;
    readonly List<string> treasure=new();
    static string ItemName(string code)=>code switch{
        "health_fruit"=>"Quả hồi phục","xp_crystal"=>"Tinh thể EXP","upgrade_stone"=>"Đá cường hóa",_=>code
    };

    void Backdrop()
    {
        var cam=Camera.main;
        var tex=Resources.Load<Texture2D>("ZoneFields");
        panorama=Sprite.Create(tex,new Rect(0,Arena?2:tex.height/2+2,tex.width,tex.height/2-4),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
        foreach(var sr in FindObjectsByType<SpriteRenderer>()){
            if(sr.transform.IsChildOf(transform))continue;
            if(!Arena && sr.GetComponent<Collider2D>()){
                sr.color=new Color(.42f,.81f,.85f);
                sr.sortingLayerID=actor.sortingLayerID;
                sr.sortingOrder=actor.sortingOrder-2;
            }else sr.enabled=false;
        }
        var bg=Mark(0,0,1,1,Color.white);
        bg.sprite=panorama;
        bg.sortingOrder=actor.sortingOrder-5;
        bg.transform.SetParent(cam.transform,false);
        bg.transform.localPosition=new Vector3(0,0,15);
        float height=2*cam.orthographicSize;
        bg.transform.localScale=new Vector3(height*cam.aspect/panorama.bounds.size.x,height/panorama.bounds.size.y,1);
    }

    IEnumerator Vaults()
    {
        Backdrop();
        for(int i=0;i<3;i++){
            var spec=Data.spawns[i];
            float goal=i==0?8:i==1?finishX*.5f:finishX;
            var chest=Chest(goal+4);
            chest.transform.localScale=Vector3.one*1.4f;
            chest.color=new Color(.55f,.55f,.65f);
            yield return Approach(i);
            Wave=i+1;
            var guard=Instantiate(catalog.enemy,new Vector3(goal+3,Ground,0),Quaternion.identity).GetComponent<EnemyAI>();
            guard.name=spec.monsterCode;
            enemies.Add(guard);
            var life=guard.GetComponent<Health>();
            life.OnDied+=()=>CountKill(spec.monsterCode);
            guard.Setup(spec,enemyFrames[i],i,this);
            if(i==2)Theme("boss");
            string caption=$"Lv.{spec.level}  •  {spec.rarity}";
            var tag=hud.Tag(i==2?Color.magenta:Color.yellow);
            hud.Boss(life,spec.nameVi+"  "+caption);
            RouteHint="Hạ quái giữ rương   "+(i+1)+"/3";
            while(!life.IsDead && !Ended){
                hud.Track(tag,guard.transform.position+Vector3.up*(i==2?2.1f:1.55f),caption);
                yield return null;
            }
            Destroy(tag.gameObject);
            if(Ended)yield break;
            chest.color=Color.white;
            RouteHint="Đến gần bảo vật để mở";
            while(Mathf.Abs(transform.position.x-chest.transform.position.x)>1.4f && !Ended)yield return null;
            if(Ended)yield break;
            bool saved=false;int received=0;
            for(int retry=0;!saved;retry++){
                string error=null;
                yield return api.Request("POST","/api/zones/chest",JsonUtility.ToJson(new Claim{room=Data.room,index=i,defeated=spec.monsterCode}),raw=>{received=JsonUtility.FromJson<Prize>(raw).count;saved=true;},e=>error=e);
                if(!saved){
                    if(retry>=3){Ended=true;hud.Error(error??"Chưa mở được rương",Restart);yield break;}
                    hud.Notify(error??"Đang thử lưu lại…");
                    yield return new WaitForSecondsRealtime(2);
                }
            }
            treasure.Add(ItemName(spec.kind)+" ×"+received);
            hud.Notify(received>0?"Đã nhận "+treasure.Last():"Đã đầy • "+ItemName(spec.kind));
            Chests++;
            checkpoint=new Vector2(goal+4,Ground);
            Cue("chest");
            Destroy(chest.gameObject);
            ClearZone(i);
            RouteHint=null;
        }
        End(true);
    }
    [Serializable] class Claim { public string room,defeated; public int index; }
    void VaultResult(bool win)
    {
        Saved=true;
        hud.ZoneResult(win?"ĐÃ MỞ HẾT KHO BÁU":"ĐÃ HẾT HP",$"{Chests}/3 rương",string.Join("\n",treasure));
    }

    [Serializable] class Order {public long stamp;public string room;public float dx,dy;public int cast=-1;public bool leave;}
    [Serializable] class Duelist {public int skin;public string title;
        public string id,name,code;
        public bool me,online,shield;
        public float castAge,windup,active,duration,shotSpeed,shotLife,x,y,revive,castX,castY;
        public int hp,maxHp,mp,maxMp,face,cast,castFace,seq,kills,damage;
    }
    [Serializable] class Prize {public string kind;public int id,count;public float x,y;}
    [Serializable] class SharedBoss {
        public int hp,maxHp;
        public bool warning;
        public float target,height;
    }
    [Serializable] class Round {
        public string mode,invite;
        public bool waiting,won;
        public SharedBoss boss;
        public float wait,remaining;
        public bool done;
        public int points,place;
        public Duelist[] players;
        public Prize[] nodes,loot;
        public float[] cooldown;
    }
    class Rival { public BattleHud.RivalBars bars;public SpriteRenderer art;public Text tag;public int seq,life;public float animation,windup,duration;public int row,face; }
    readonly Dictionary<string,Rival> rivals=new();
    readonly Dictionary<int,SpriteRenderer> lootIcons=new();
    int pendingCast=-1,collected;
    bool movingOnline,jumpRequested;
    SpriteRenderer coopBoss,warningZone;
    public int BossHp{get;private set;}
    public int BossMax{get;private set;}
    public string InviteCode{get;private set;}
    public bool Unranked{get;private set;}
    void ShowBoss(SharedBoss b){
        if(b==null || b.maxHp<=0)return;
        if(!coopBoss){
            coopBoss=Mark(0,.6f,2.1f,2.1f,Color.white);
            coopBoss.sortingOrder=actor.sortingOrder-1;
            warningZone=Mark(0,0,4.6f,3,new Color(1,.08f,.04f,.42f));
            warningZone.sortingOrder=actor.sortingOrder-2;
        }
        if(BossHp>b.hp)DamagePopup.Spawn(Vector3.up*2.3f,(BossHp-b.hp).ToString(),Color.yellow);
        BossHp=b.hp;BossMax=b.maxHp;
        coopBoss.enabled=b.hp>0;
        coopBoss.sprite=enemyFrames[2][b.warning?2:(int)(Time.time*3)%2];
        coopBoss.color=b.warning?new Color(1,.54f,.48f):Color.white;
        warningZone.enabled=b.warning;
        warningZone.transform.position=new Vector3(b.target,b.height,0);
    }
    public string RankStatus{get;private set;}
    ArenaConnection connection;
    bool? previousBackground;
    public string NetworkStatus {get; private set;}="Đang kết nối";
    void CloseArena(){
        connection?.Dispose();
        connection=null;
        if(previousBackground.HasValue)Application.runInBackground=previousBackground.Value;
        previousBackground=null;
    }
    void SendLeave(){
        CloseArena();
        api.StartCoroutine(api.Request("POST","/api/zones/sync",JsonUtility.ToJson(new Order{room=Data.room,leave=true}),_=>{},_=>{}));
    }
    IEnumerator Duel()
    {
        motor.enabled=false;
        body.simulated=false;
        mana.enabled=false;
        var cam=Camera.main;
        var follow=cam.GetComponent<ForestCameraFollow>();
        if(follow)follow.enabled=false;
        cam.orthographicSize=Mathf.Max(5.6f,10f/cam.aspect);
        cam.transform.position=new Vector3(0,2,-10);
        Backdrop();
        previousBackground=Application.runInBackground;
        Application.runInBackground=true;
        float last=0,sendAt=0,pingAt=0;
        int failed=0;
        while(!Ended){
            float now=Time.realtimeSinceStartup;
            if(connection==null){
                pendingCast=-1;jumpRequested=false;
                connection=new ArenaConnection(api.Endpoint,api.AccessToken);
                last=now;sendAt=pingAt=0;
            }
            string frame=connection.Take();
            if(frame==null && (connection.Failed || now-last>4f)){
                int code=connection.CloseCode;
                connection.Dispose();connection=null;
                pendingCast=-1;jumpRequested=false;
                if(code==4004||code==4001||++failed>6){
                    Ended=true;
                    CloseArena();
                    NetworkStatus="Đã ngắt";
                    hud.Error(code==4001?"Tài khoản đã kết nối ở máy khác.":code==4004?"Phòng đã đóng.":"Không kết nối được máy chủ.",Hub);
                    yield break;
                }
                NetworkStatus="Đang nối lại "+failed+"/6";
                RouteHint="Đang kết nối lại…";
                if(failed==2)yield return api.Request("GET","/api/me",null,_=>{},_=>{});
                yield return new WaitForSecondsRealtime(Mathf.Min(2,.25f*failed));
                continue;
            }
            if(connection.Writable && (now>=sendAt || pendingCast>=0 || jumpRequested)){
                var k=Keyboard.current;
                var order=new Order{room=Data.room,cast=pendingCast};
                pendingCast=-1;
                if(k!=null){
                    if(k.aKey.isPressed||k.leftArrowKey.isPressed)order.dx--;
                    if(k.dKey.isPressed||k.rightArrowKey.isPressed)order.dx++;
                    if(k.sKey.isPressed||k.downArrowKey.isPressed)order.dy--;
                    if(k.wKey.isPressed||k.upArrowKey.isPressed||k.spaceKey.isPressed)order.dy++;
                }
                if(Data.pet.code!="Dragon"){
                    order.dy=jumpRequested?1:0;
                    jumpRequested=false;
                }
                if(now>=pingAt){order.stamp=ArenaConnection.Now;pingAt=now+1;}
                _=connection.Send(JsonUtility.ToJson(order));
                sendAt=now+.035f;
            }
            if(frame==null){
                if(now-last>1f)NetworkStatus="Chờ máy chủ…";
                yield return null;continue;
            }
            var round=JsonUtility.FromJson<Round>(frame);
            last=now;failed=0;
            NetworkStatus=connection.Ping<0?"Đã kết nối":"Online • "+connection.Ping+" ms";
            ShowRound(round);
            if(round.done){
                CloseArena();
                RouteHint="Kết thúc";
                hud.Refresh(hp,mana,Wave,Kills,total);
                Ended=Saved=true;
                var text=string.Join("\n",round.players.OrderByDescending(p=>p.kills).ThenByDescending(p=>p.damage)
                    .Select(p=>(string.IsNullOrEmpty(p.title)?"":p.title+" • ")+(p.me?"Bạn":p.name)+"   "+p.kills+" mạng   "+p.damage+" DMG"));
                text+="\n"+string.Join("  ",round.loot.Select(d=>ItemName(d.kind)+" ×"+d.count));
                string heading=round.waiting?"HẾT GIỜ CHỜ":round.mode=="coop"?(round.won?"HẠ CỔ THỤ":"CHƯA THẮNG"):"HẠNG "+round.place;
                hud.ZoneResult(heading,Unranked||round.waiting?"Không tính hạng":"+"+round.points+" điểm mùa",text);
                yield break;
            }
            yield return null;
        }
    }
    readonly List<Rect> visibleTags=new();
    void SeparateTag(Text tag,bool hasBars){
        var point=tag.rectTransform.anchoredPosition;
        var bounds=new Rect(point.x-125,point.y-(hasBars?68:15),250,hasBars?83:30);
        for(int i=0;i<visibleTags.Count;i++){
            if(!bounds.Overlaps(visibleTags[i]))continue;
            bounds.y=visibleTags[i].yMax+3;
            i=-1;
        }
        tag.rectTransform.anchoredPosition=new Vector2(point.x,bounds.yMax-15);
        visibleTags.Add(bounds);
    }
    void ShowRound(Round round){
        visibleTags.Clear();
        InviteCode=round.wait>0?round.invite:"";
        Unranked=round.mode!="ranked";
        ShowBoss(round.boss);
        for(int i=0;i<4;i++)next[i]=Time.time+round.cooldown[i];
        foreach(var a in rivals.Values){a.art.enabled=false;}
        foreach(var p in round.players){
            Vector3 pos=new Vector3(p.x,p.y,0);
            var kitP=catalog.Get(p.code);
            if(!rivals.TryGetValue(p.id,out var a)){
                a=rivals[p.id]=new Rival{art=p.me?view:Mark(p.x,p.y,1,1,Color.white),tag=hud.Tag(p.me?Color.yellow:Color.white),life=p.hp};
                if(!p.me)a.bars=hud.AttachBars(a.tag);
                a.art.sortingOrder=actor.sortingOrder+(p.me?2:1);
            }
            bool moving=(a.art.transform.position-pos).sqrMagnitude>.001f;
            a.art.enabled=p.online && p.hp>0;
            if(a.life>p.hp)DamagePopup.Spawn(pos+Vector3.up,(a.life-p.hp).ToString(),Color.red);
            a.life=p.hp;
            hud.Track(a.tag,pos+Vector3.up*(p.me?1.32f:2.04f),(string.IsNullOrEmpty(p.title)?"":p.title+" • ")+(p.me?"Bạn   "+p.hp+"/"+p.maxHp:p.name)+(p.shield?"  ♦":""));
            if(a.art.enabled){
                a.bars?.Refresh(p.hp,p.maxHp,p.mp,p.maxMp);
                SeparateTag(a.tag,!p.me);
            }
            if(p.seq!=a.seq){
                a.seq=p.seq;
                bool dragon=p.code=="Dragon";
                float began=Time.time-(dragon?p.castAge:0);
                a.duration=dragon?p.duration:.4f;
                a.windup=p.windup;a.face=p.castFace;a.row=p.cast;
                a.animation=began+a.duration;
                if(dragon)StartCoroutine(DragonEffect(kitP,p.cast,p.me?transform:a.art.transform,p.castFace,began,p.windup,
                    p.active,p.shotSpeed,true,new Vector3(p.castX,p.castY,0)));
                else StartCoroutine(DuelFx(p,kitP));
                if(p.me){castIndex=p.cast;castTime=began;castFace=p.castFace;castDuration=a.duration;}
            }
            if(p.me){
                transform.position=pos;
                actor.flipX=p.face<0;
                movingOnline=moving;
                hp.Sync(p.hp);
                mana.ResetForBattle(Data.pet.maxMana,0);
                mana.TrySpend(Data.pet.maxMana-p.mp);
                Kills=p.kills;
                RankStatus=round.mode=="coop"?$"{p.damage} DMG":$"{p.kills} mạng  •  {p.damage} DMG";
                if(round.wait>0 && !string.IsNullOrEmpty(round.invite))RankStatus="Mã "+round.invite;
                RouteHint=round.waiting?$"Chờ người chơi • {Mathf.CeilToInt(round.wait)}s":round.wait>0?$"Chờ {Mathf.CeilToInt(round.wait)}s   •   {round.players.Length}/6":
                    p.hp==0?$"Hồi sinh {Mathf.CeilToInt(p.revive)}s":round.mode=="coop"?$"{Mathf.CeilToInt(round.remaining)}s • {(round.boss.warning?"Né vùng đỏ!":"Hạ Cổ thụ")}":$"{Mathf.CeilToInt(round.remaining)}s   •   {(round.players.Length==1?"Luyện tập":round.players.Length+" đấu sĩ")}";
            }else{
                a.art.color=PetForms.Tint(p.skin);
                a.art.flipX=(p.face<0)^(p.code=="FrostCub");
                a.art.transform.position=pos;
                bool casting=Time.time<a.animation;
                float age=Time.time-a.animation+a.duration;
                if(casting&&p.code=="Dragon"){
                    a.art.flipX=a.face<0;
                    a.art.sprite=DragonPose(kitP,a.row,age,a.windup,a.duration);
                    a.art.transform.position+=new Vector3(a.face*.17f,.08f,0);
                }else a.art.sprite=casting?kitP.casts[a.row*4+Mathf.Clamp((int)(age*10),0,3)]:kitP.movement[(moving?6:0)+(int)(Time.time*10)%6];
                a.art.transform.localScale=transform.lossyScale*(casting&&p.code!="FrostCub"?.55f:1);
            }
        }
        foreach(var rival in rivals.Values)
            if(rival.tag.gameObject.activeSelf!=rival.art.enabled)rival.tag.gameObject.SetActive(rival.art.enabled);
        foreach(var key in lootIcons.Keys.Where(id=>!round.nodes.Any(d=>d.id==id)).ToArray()){
            Destroy(lootIcons[key].gameObject);lootIcons.Remove(key);
        }
        foreach(var d in round.nodes){
            if(lootIcons.ContainsKey(d.id))continue;
            var drop=lootIcons[d.id]=Mark(d.x,d.y,1,1,Color.white);
            drop.sprite=catalog.Icon(d.kind);
            StartCoroutine(FallPrize(drop));
            drop.transform.localScale=Vector3.one*.8f/drop.sprite.bounds.size.y;
        }
        int count=round.loot.Sum(d=>d.count);
        if(count>collected){collected=count;Cue("chest");hud.Notify("Đã nhặt "+count+" vật phẩm • Lưu cuối trận");}
    }
    IEnumerator FallPrize(SpriteRenderer drop)
    {
        var end=drop.transform.position;
        for(float t=0;t<.35f && drop;t+=Time.deltaTime){
            drop.transform.position=end+Vector3.up*(1.5f*(1-t*t/.1225f));
            yield return null;
        }
        if(drop)drop.transform.position=end;
    }
    IEnumerator DuelFx(Duelist p,BattleCatalog.Kit k)
    {
        var fx=Instantiate(k.effects[p.cast],new Vector3(p.castX,p.castY,0),Quaternion.identity);
        foreach(var script in fx.GetComponentsInChildren<MonoBehaviour>())script.enabled=false;
        foreach(var col in fx.GetComponentsInChildren<Collider2D>())col.enabled=false;
        foreach(var sr in fx.GetComponentsInChildren<SpriteRenderer>()){if(p.code=="FrostCub")sr.color=Color.cyan;sr.sortingLayerID=actor.sortingLayerID;sr.sortingOrder=actor.sortingOrder+5;}
        sound.PlayOneShot(k.sounds[p.cast],.22f);
        fx.transform.localScale=new Vector3(p.castFace,1,1);
        bool bolt=p.shotSpeed>0;
        bool heal=p.code=="CarnivorousPlant" && p.cast==3;
        fx.transform.position+=Vector3.right*((heal?0:1.15f)*p.castFace);
        for(float t=0;t<(bolt?p.shotLife:.52f) && fx;t+=Time.deltaTime){
            if(bolt)fx.transform.position+=Vector3.right*(p.castFace*p.shotSpeed*Time.deltaTime);
            yield return null;
        }
        if(fx)Destroy(fx);
    }
}
