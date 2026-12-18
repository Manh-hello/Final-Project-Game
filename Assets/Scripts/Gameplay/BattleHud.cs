using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public sealed partial class BattleHud : MonoBehaviour
{
    BattleSession battle;
    RectTransform root,modal;
    Text condition,network;
    Text hpText,mpText,progress,bossText,title,detail;
    Image hpFill,mpFill,bossFill;
    Health boss;
    string bossName;
    readonly Image[] masks=new Image[4];
    readonly Text[] timers=new Text[4];
    readonly Key[] keys={Key.H,Key.J,Key.K,Key.L};
    Button primary,back,pause,copyInvite;
    float shake;
    Font font;
    Sprite maskSprite;
    void OnDestroy(){if(maskSprite)Destroy(maskSprite);
        foreach(var sprite in new[]{panelArt,ringArt})if(sprite){Destroy(sprite.texture);Destroy(sprite);}}
    static Color Ink=>new Color(.045f,.065f,.12f,.91f);
    static Color Gold=>new Color(1,.79f,.36f);
    RectTransform Box(Transform parent,string label,Vector2 anchor,float x,float y,float width,float height){
        var r=new GameObject(label,typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent,false);r.anchorMin=r.anchorMax=anchor;
        r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(width,height);return r;
    }
    Image Paint(RectTransform r,Color color){
        var im=r.gameObject.AddComponent<Image>();im.color=color;im.raycastTarget=false;return im;
    }
    Text Label(Transform parent,string content,float x,float y,float w,float h,int size,Color color){
        var t=Box(parent,"Label",Vector2.one*.5f,x,y,w,h).gameObject.AddComponent<Text>();
        t.font=font;t.text=content;t.fontSize=size;t.alignment=TextAnchor.MiddleCenter;
        t.color=color;t.fontStyle=FontStyle.Bold;t.raycastTarget=false;
        t.resizeTextForBestFit=true;t.resizeTextMinSize=12;t.resizeTextMaxSize=size;
        t.gameObject.AddComponent<Shadow>().effectDistance=new Vector2(1,-1);
        return t;
    }
    Button ButtonAt(RectTransform r,string caption,Action action){
        var bg=Panel(r);bg.raycastTarget=true;
        if(caption!="" && r.name!="Pause" && buttonArt){bg.type=Image.Type.Simple;bg.sprite=buttonArt;}
        var b=r.gameObject.AddComponent<Button>();b.targetGraphic=bg;
        b.onClick.AddListener(()=>action());
        if(caption!="")Label(r,caption,0,0,r.sizeDelta.x-8,r.sizeDelta.y,21,Color.white);
        return b;
    }
    Image Bar(RectTransform parent,float y,Color color,out Text text){
        var box=Box(parent,"Bar",Vector2.one*.5f,0,y,parent.sizeDelta.x-24,25);
        Paint(box,new Color(.015f,.025f,.05f,.85f));
        var line=Box(box,"Value",new Vector2(0,.5f),0,0,box.sizeDelta.x,25);
        line.pivot=new Vector2(0,.5f);
        var fill=Paint(line,color);text=Label(box,"",0,0,box.sizeDelta.x,26,17,Color.white);
        return fill;
    }
    public sealed class RivalBars {
        public Image health,mana;
        public Text hp,mp;
        public void Refresh(int life,int maxLife,int energy,int maxEnergy){
            health.rectTransform.localScale=new Vector3(Mathf.Clamp01((float)life/Mathf.Max(1,maxLife)),1,1);
            mana.rectTransform.localScale=new Vector3(Mathf.Clamp01((float)energy/Mathf.Max(1,maxEnergy)),1,1);
            hp.text=$"HP  {life}/{maxLife}";
            mp.text=maxEnergy>0?$"MP  {energy}/{maxEnergy}":$"MP  {energy}";
        }
    }
    public RivalBars AttachBars(Text nameTag){
        var panel=Box(nameTag.transform,"Rival vitals",Vector2.one*.5f,0,-38,172,56);
        Paint(panel,new Color(.02f,.07f,.16f,.92f));
        var bars=new RivalBars();
        bars.health=Bar(panel,13,new Color(.85f,.15f,.27f),out bars.hp);
        bars.mana=Bar(panel,-13,new Color(.07f,.49f,.92f),out bars.mp);
        return bars;
    }
    public void Build(BattleSession owner){
        battle=owner;font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        panelArt=OutlineArt(false);ringArt=OutlineArt(true);buttonArt=Resources.Load<Sprite>("ClaimButtonBackground");
        root=new GameObject("Battle HUD",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<RectTransform>();
        var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=200;
        var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=0;
        for(int i=1;i<=4;i++)GameObject.Find("Skill"+i)?.SetActive(false);
        var panel=Box(root,"Vitals",Vector2.up,209,-71,318,106);Panel(panel);
        var bars=Box(panel,"Stats",Vector2.one*.5f,27,-12,247,68);
        petName=Label(panel,"",26,32,224,23,17,Gold);
        hpFill=Bar(bars,13,new Color(.85f,.15f,.27f),out hpText);
        mpFill=Bar(bars,-15,new Color(.07f,.49f,.92f),out mpText);
        var face=Box(root,"Portrait",Vector2.up,69,-71,106,106);
        Panel(face,true);
        portrait=Paint(Box(face,"Pet",Vector2.one*.5f,0,0,83,83),Color.white);
        portrait.preserveAspect=true;
        condition=Label(Box(root,"Status",Vector2.up,189,-147,270,40),"",0,0,270,38,22,Gold);
        condition.gameObject.AddComponent<Outline>().effectDistance=new Vector2(2,-2);
        var top=Box(root,"Waves",new Vector2(.5f,1),0,-48,334,72);Panel(top);
        mapName=Label(top,"",0,14,300,26,18,Sky);
        progress=Label(top,"",0,-13,318,28,20,Gold);
        Gem(top,-165,0,13,Sky);Gem(top,165,0,13,Sky);
        var bossPanel=Box(root,"Boss",new Vector2(.5f,1),0,-113,430,44);Panel(bossPanel);
        bossFill=Bar(bossPanel,0,new Color(.7f,.12f,.36f),out bossText);
        bossPanel.gameObject.SetActive(false);
        pause=ButtonAt(Box(root,"Pause",Vector2.one,-54,-46,68,60),"II",Pause);
        checkpointLabel=Label(Box(root,"Checkpoint",Vector2.one,-192,-44,196,36),"",0,0,196,32,18,Color.white);
        Panel((RectTransform)checkpointLabel.transform.parent);
        if(battle.Arena){
            var netBox=Box(root,"Connection",Vector2.one,-192,-81,190,30);
            Panel(netBox);
            network=Label(netBox,"",0,0,180,27,16,Color.white);
            copyInvite=ButtonAt(Box(root,"CopyInvite",Vector2.one,-192,-123,192,45),"Sao chép mã",()=>{
                if(string.IsNullOrEmpty(battle.InviteCode))return;
                GUIUtility.systemCopyBuffer=battle.InviteCode;
                Notify("Đã sao chép mã phòng");
            });
            copyInvite.gameObject.SetActive(false);
        }
        ButtonAt(Box(root,"BattleBag",Vector2.zero,246,57,150,62),"TÚI ĐỒ  B",ToggleBag);
        var item=Box(root,"Fruit",Vector2.zero,89,57,142,80);
        ButtonAt(item,"",battle.UseFruit);
        if(battle.Mine||battle.Arena)item.gameObject.SetActive(false);
        var fruit=Paint(Box(item,"Fruit icon",Vector2.one*.5f,-31,0,56,56),Color.white);
        fruit.sprite=battle.FruitIcon;fruit.preserveAspect=true;
        itemCount=Label(item,"Q  ×0",29,9,65,30,20,Gold);
        Label(item,"35% HP",27,-15,72,19,14,Sky);
        notification=Box(root,"Toast",new Vector2(.5f,1),0,-168,418,46);Panel(notification);
        toast=Label(notification,"",0,0,396,34,18,Gold);
        notification.gameObject.SetActive(false);
        modal=Box(root,"Overlay",Vector2.one*.5f,0,0,4000,4000);
        Paint(modal,new Color(.008f,.018f,.074f,.71f)).raycastTarget=true;
        var dialog=Box(modal,"Summary",Vector2.one*.5f,0,0,680,392);Panel(dialog);
        Gem(dialog,0,196,24,Sky);Gem(dialog,-32,196,10,Violet);Gem(dialog,32,196,10,Violet);
        subtitle=Label(dialog,"",0,155,480,30,18,Sky);
        title=Label(dialog,"",0,110,600,62,42,Gold);
        stats=Label(dialog,"",0,64,580,32,21,Sky);
        detail=Label(dialog,"",0,-19,608,126,22,Color.white);
        primary=ButtonAt(Box(dialog,"Action",Vector2.one*.5f,-112,-132,200,60),"Chơi lại",null);
        advance=ButtonAt(Box(dialog,"Next",Vector2.one*.5f,-210,-132,200,60),"Màn tiếp",null);
        back=ButtonAt(Box(dialog,"Menu",Vector2.one*.5f,112,-132,200,60),"Về menu",battle.Hub);
        Status("Đang vào trận…");
    }
    public void Bind(BattleCatalog.Kit kit,BattleSession.Pet pet){
        mapName.text=battle.RegionName;
        portrait.sprite=PetForms.Get(pet.code,pet.evolutionStage);
        string display=pet.code=="Dragon"?"Rồng địa ngục":pet.code=="Wolf"?"Sói":"Hoa ăn thịt";
        portrait.color=PetForms.Tint(pet.skin);
        petName.text=(string.IsNullOrEmpty(pet.title)?"":pet.title+" • ")+(pet.stageName??display)+"   •   Lv. "+pet.level;
        var manager=GetComponent<SkillManager>();
        maskSprite=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,1,1),new Vector2(.5f,.5f));
        for(int i=0;i<4;i++){
            int index=i;
            manager.skills[i].hotkey=keys[i];
            var slot=Box(root,pet.skills[i].code,Vector2.right,-367+98*i,69,91,110);
            ButtonAt(slot,"",()=>battle.Cast(index));
            var icon=Paint(Box(slot,"Icon",Vector2.one*.5f,0,11,76,70),Color.white);
            icon.sprite=kit.icons[i];icon.preserveAspect=true;
            var mask=Paint(Box(slot,"Cooldown",Vector2.one*.5f,0,11,76,70),new Color(.01f,.02f,.04f,.75f));
            mask.sprite=maskSprite;
            mask.type=Image.Type.Filled;mask.fillMethod=Image.FillMethod.Radial360;mask.fillAmount=0;masks[i]=mask;
            timers[i]=Label(slot,"",0,10,80,44,26,Color.white);
            Label(slot,keys[i]+"   "+pet.skills[i].manaCost+" MP",0,-35,84,24,15,Gold);
        }
        modal.SetAsLastSibling();modal.gameObject.SetActive(false);
    }
    public void Boss(Health target,string name){boss=target;bossName=name;bossText.transform.parent.parent.gameObject.SetActive(true);}
    public void Refresh(Health hp,Mana mp,int wave,int kills,int total){
        if(copyInvite)copyInvite.gameObject.SetActive(!string.IsNullOrEmpty(battle.InviteCode));
        condition.text=battle.Condition;
        itemCount.text="Q  ×"+battle.Fruit;
        if(network)network.text=battle.NetworkStatus;
        checkpointLabel.text=battle.Arena?battle.RankStatus:battle.Mine?$"Kho báu  {battle.Chests}/3":battle.CanRevive?"Hồi sinh  ×1":battle.Chests>0?"Đã hồi sinh":"Rương  0/2";
        if(Time.time>=hideAt)notification.gameObject.SetActive(false);
        hpText.text=$"HP   {hp.Current} / {hp.Max}";mpText.text=$"MP   {mp.Current} / {mp.Max}";
        hpFill.rectTransform.localScale=new Vector3((float)hp.Current/hp.Max,1,1);
        mpFill.rectTransform.localScale=new Vector3((float)mp.Current/mp.Max,1,1);
        progress.text=battle.RouteHint ?? $"Đợt {wave}/3     •     Đã hạ {kills}/{total}";
        bossText.transform.parent.parent.gameObject.SetActive(battle.BossMax>0||boss && !boss.IsDead);
        if(battle.BossMax>0){
            bossText.text=$"Cổ thụ   {battle.BossHp}/{battle.BossMax}";
            bossFill.rectTransform.localScale=new Vector3((float)battle.BossHp/battle.BossMax,1,1);
        }else if(boss){
            bossText.text=$"{bossName}{(boss.Current*2<=boss.Max?" • Cuồng nộ":"")}   {boss.Current}/{boss.Max}";
            bossFill.rectTransform.localScale=new Vector3((float)boss.Current/boss.Max,1,1);
        }
        for(int i=0;i<4;i++){
            float t=battle.Remaining(i);
            var s=battle.Data.pet.skills[i];
            masks[i].fillAmount=t>0?t/s.cooldown:mp.Current<s.manaCost?1:0;
            timers[i].text=t>0?Mathf.Max(.1f,t).ToString("0.0"):"";
        }
    }
    public void Shake()=>shake=.13f;
    void LateUpdate(){
        if(shake<=0||Time.timeScale==0)return;
        shake-=Time.deltaTime;
        if(Camera.main)Camera.main.transform.position+=(Vector3)(UnityEngine.Random.insideUnitCircle*.045f);
    }
    public void Status(string msg){
        modal.gameObject.SetActive(true);title.text=msg;detail.text="";
        advance.gameObject.SetActive(false);stats.text="";subtitle.text=battle.RegionName??"MONSTER WARS";title.color=Gold;
        primary.gameObject.SetActive(false);back.gameObject.SetActive(false);
    }
    void Open(string heading,string msg,string action,Action handler){
        Status(heading);detail.text=msg;
        Arrange(primary,-112,action,handler);
        Arrange(back,112,"Về menu",battle.Hub);
    }
    public void Pause(){
        if(!battle.Ready||battle.Ended)return;
        if(bag && bag.gameObject.activeSelf){ToggleBag();return;}
        if(battle.Arena){
            if(modal.gameObject.activeSelf){modal.gameObject.SetActive(false);return;}
            Open("RỜI ĐẤU TRƯỜNG?","Trận vẫn tiếp diễn. Rời trận sẽ mất thưởng.","Tiếp tục",Pause);
            return;
        }
        if(Time.timeScale==0){Time.timeScale=1;battle.PauseMusic(false);modal.gameObject.SetActive(false);return;}
        Time.timeScale=0;battle.PauseMusic(true);
        Open("TẠM DỪNG","A/D di chuyển • W/Space nhảy hoặc bay • S hạ cánh\nH đánh thường • J, K, L dùng chiêu 1, 2, 3\nQ dùng trái hồi máu   •   Esc tiếp tục","Tiếp tục",Pause);
        stats.text=$"Đã hạ {battle.Kills} quái     •     {battle.Chests}/2 rương";
    }
    public void Error(string msg,Action retry)=>Open("Kết nối trận đấu",msg,"Thử lại",retry);
}
