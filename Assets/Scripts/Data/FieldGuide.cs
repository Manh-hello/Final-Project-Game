using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ApiSceneController
{
    [Serializable] class Bestiary {public int discovered,total; public Beast[] monsters;}
    [Serializable] class Beast {public string code,nameVi; public bool discovered; public int kills;public BeastStats stats;public Loot[] drops,maps;}
    [Serializable] class BeastStats {public int maxHp,attackDamage,goldReward,expReward;}
    [Serializable] class Loot {public string nameVi;public float dropRate;}
    [Serializable] class Leaders {public string season;public LastMatch last;public Leader[] entries;}
    [Serializable] class Leader {public int scored;public int rank,timeSec,rankPoints,totalWins; public string displayName;}
    [Serializable] class Regions {public Region[] maps;}
    [Serializable] class Region {public int id;public string nameVi;}
    [Serializable] class Wear {public string itemCode;public bool equipped;}
    RectTransform overlay,sheet;
    int revision,tab;
    bool processing;
    readonly string[] pages={"Sổ quái","Trang bị","Xếp hạng","Hoạt động"};
    readonly Color aqua=new Color(.4f,.91f,1), goldInk=new Color(1,.82f,.38f);
    readonly Color navy=new Color(.025f,.07f,.18f,.99f);
    Sprite trim;
    Text bookTitle;
    [Serializable] class LastMatch {public int place,kills,points;}
    [Serializable] class Activity {
        public string day,week,boss;
        public string[] days;
        public int slot,map,wins,goal,contribution;
        public bool claimed,raidClaimed;
    }
    [Serializable] class ClaimRequest {public string kind,key;}
    int activityPage;
    string lastRank;
    Sprite[][][] portraits;

    RectTransform Card(Transform parent,string id,float x,float y,float w,float h,Color color)
    {
        var r=new GameObject(id,typeof(RectTransform),typeof(Image)).GetComponent<RectTransform>();
        r.SetParent(parent,false);r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);
        var image=r.GetComponent<Image>();image.color=color;image.raycastTarget=false;
        return r;
    }
    Text Note(string value,float x,float y,float w,float h,int size,Color color)
    {
        var r=Card(sheet,"Label",x,y,w,h,Color.clear);
        var t=new GameObject("Caption",typeof(RectTransform),typeof(Text)).GetComponent<Text>();
        t.transform.SetParent(r,false);t.rectTransform.sizeDelta=r.sizeDelta;
        t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.text=value;t.supportRichText=false;
        t.fontSize=size;t.resizeTextForBestFit=true;t.resizeTextMinSize=12;t.resizeTextMaxSize=size;
        t.color=color;t.fontStyle=FontStyle.Bold;t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;
        return t;
    }
    Button Chip(string id,string value,float x,float y,float w,float h,Action action,bool active=false)
    {
        var r=Card(sheet,id,x,y,w,h,active?Color.white:new Color(.56f,.75f,.88f));
        var img=r.GetComponent<Image>();img.sprite=trim;img.raycastTarget=true;
        var b=r.gameObject.AddComponent<Button>();b.targetGraphic=img;
        b.onClick.AddListener(()=>action());
        var text=Note(value,x,y,w-16,h-6,20,active?goldInk:Color.white);
        text.transform.parent.SetParent(r,false);
        ((RectTransform)text.transform.parent).anchoredPosition=Vector2.zero;
        return b;
    }
    void Picture(Sprite s,float x,float y,float w,float h)
    {
        if(!s)return;
        var img=Card(sheet,"Illustration",x,y,w,h,Color.white).GetComponent<Image>();
        img.sprite=s;img.preserveAspect=true;
    }
    void MountBook(bool menu)
    {
        revision++;
        trim=Resources.Load<Sprite>("ClaimButtonBackground");
        var go=new GameObject("Field guide",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=70;
        var scale=go.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution=new Vector2(1280,720);scale.matchWidthOrHeight=Screen.width*9>Screen.height*16?1:0;
        sheet=(RectTransform)go.transform;
        if(menu){
            var mode=Chip("Difficulty","Độ khó • "+BattleSession.Modes[BattleSession.Difficulty],0,169,278,54,DifficultyPage,true);
            modeLabel=mode.GetComponentInChildren<Text>();
            float top=Screen.width*10<Screen.height*16?-153:-49;
            var entry=Chip("Guide","SỔ TAY",-66,top,130,52,()=>ShowPage(0),true);
            foreach (bool ranked in new[]{false,true}) {
                string map=ranked?"CrystalArena":"CrystalMine";
                var button=Chip(map,ranked?"ĐẤU TRƯỜNG":"KHAI THÁC",ranked?82:-205,top,ranked?148:126,52,
                    ()=>{if(ranked)ArenaMenu();else UnityEngine.SceneManagement.SceneManager.LoadScene(map);},true);
                var caption=button.GetComponentInChildren<Text>();
                caption.resizeTextMaxSize=17;
                caption.fontSize=17;caption.horizontalOverflow=HorizontalWrapMode.Overflow;
                var rect=(RectTransform)button.transform;
                rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);
            }
            var store=Chip("Shop","SHOP",220,top,108,52,OpenShop,true);
            var anchor=(RectTransform)store.transform;
            anchor.anchorMin=anchor.anchorMax=new Vector2(.5f,1);
            store.GetComponent<Image>().color=new Color(.65f,1,.84f);
            bookTitle=entry.GetComponentInChildren<Text>();
            StartCoroutine(api.Request("GET","/api/quests",null,raw=>Badge(JsonUtility.FromJson<QuestList>(raw)),_=>{}));
            var r=(RectTransform)entry.transform;r.anchorMin=r.anchorMax=new Vector2(.5f,1);
        }
        overlay=Card(go.transform,"Shade",0,0,6000,6000,new Color(.01f,.02f,.09f,.82f));
        overlay.GetComponent<Image>().raycastTarget=true;
        Card(overlay,"Border",0,0,1044,624,aqua);
        sheet=Card(overlay,"Journal",0,0,1040,620,navy);
        overlay.gameObject.SetActive(false);
    }
    void CloseBook(){
        if(processing)return;
        revision++;overlay.gameObject.SetActive(false);
    }
    void Header(string title,bool tabs=true)
    {
        revision++;
        overlay.gameObject.SetActive(true);
        for(int i=sheet.childCount-1;i>=0;i--){
            var old=sheet.GetChild(i).gameObject;old.SetActive(false);Destroy(old);
        }
        Note(title,0,265,780,50,30,goldInk);
        Chip("CloseGuide","×",470,265,58,48,CloseBook);
        if(!tabs || scene!="MainMenu")return;
        for(int i=0;i<pages.Length;i++){
            int k=i;
            Chip("Page"+i,pages[i],-354+236*i,198,220,54,()=>ShowPage(k),k==tab);
        }
    }
    void ErrorPage(string message)
    {
        Header("Thông báo");Note(message,0,0,820,145,24,Color.white);
    }
    void ShowPage(int index)
    {
        if(processing)return;
        tab=index;Header("SỔ TAY");Note("Đang tải…",0,0,420,64,20,aqua);
        string[] paths={"/api/bestiary","/api/inventory?category=equipment","/api/maps","/api/quests"};
        ReadPage(paths[index],raw=>{
            if(index==0)BestiaryPage(JsonUtility.FromJson<Bestiary>(raw),0);
            if(index==1)GearPage(JsonUtility.FromJson<ItemList>(raw).items);
            if(index==2)Scores(JsonUtility.FromJson<Regions>(raw).maps,-1);
            if(index==3)Daily(JsonUtility.FromJson<QuestList>(raw));
        });
    }
    void ReadPage(string path,Action<string> done)
    {
        int expected=revision;
        StartCoroutine(api.Request("GET",path,null,raw=>{if(overlay&&revision==expected)done(raw);},
            e=>{if(overlay&&revision==expected)ErrorPage(e);}));
    }
    Sprite MonsterArt(string code)
    {
        var cat=Resources.Load<BattleCatalog>("BattleCatalog");
        if(code=="Slime")return cat.enemy.GetComponentInChildren<SpriteRenderer>().sprite;
        portraits??=new Sprite[3][][];
        for(int i=0;i<3;i++){
            int j=Array.IndexOf(BattleSession.codes[i],code);
            if(j<0)continue;
            if(portraits[i]==null||!portraits[i][0][0])portraits[i]=BattleSession.MakeFrames(cat,i);
            return portraits[i][j][0];
        }
        return null;
    }
    void BestiaryPage(Bestiary data,int index)
    {
        Header($"SỔ QUÁI    •    {data.discovered}/{data.total}");
        if(data.monsters.Length==0)return;
        for(int i=0;i<data.monsters.Length;i++){
            var m=data.monsters[i];int k=i;
            Chip("Monster"+i,m.discovered?m.nameVi:"?  ?  ?",-383+209*(i%2),106-77*(i/2),198,62,()=>BestiaryPage(data,k),index==i);
        }
        var b=data.monsters[index];
        if(!b.discovered){Note("Chưa khám phá\nHạ quái để mở thông tin",210,-45,510,145,24,aqua);return;}
        Note(b.nameVi+"   •   Đã hạ "+b.kills,210,125,520,42,24,goldInk);
        Picture(MonsterArt(b.code),210,20,515,160);
        Note($"HP {b.stats.maxHp}     Công {b.stats.attackDamage}     +{b.stats.goldReward} vàng     +{b.stats.expReward} EXP",210,-83,530,36,19,Color.white);
        Note(string.Join("  •  ",b.maps.Select(m=>m.nameVi)),210,-122,540,36,18,aqua);
        Note("Vật phẩm rơi",210,-167,520,34,19,goldInk);
        Note(string.Join("    ",b.drops.Select(d=>$"{d.nameVi} {d.dropRate*100:0.#}%")),210,-220,522,74,18,Color.white);
    }
    void GearPage(Item[] owned)
    {
        Header("TRANG BỊ");
        int col=0;
        foreach(string slot in new[]{"Bùa","Ngọc","Giày"}){
            var worn=owned.FirstOrDefault(a=>a.equipped&&a.slot==slot);
            float x=-310+310*col++;
            Card(sheet,slot,x,100,294,80,new Color(.05f,.2f,.38f));
            Note(slot,x,119,265,30,18,aqua);
            Note(worn?.nameVi??"Trống",x,85,265,36,21,goldInk);
        }
        for(int i=0;i<owned.Length;i++){
            var item=owned[i];int y=15-62*i;
            Picture(Resources.Load<BattleCatalog>("BattleCatalog").Icon(item.code),-411,y,55,55);
            Note(item.nameVi+" +"+item.enhancement+"\n"+item.quality,-282,y,192,55,18,item.quality=="Huyền thoại"?goldInk:Color.white);
            Note(item.description,-88,y,188,42,17,aqua);
            bool max=item.enhancement>=5;
            Chip("Enhance"+i,max?"Tối đa":"Cường hóa",112,y,170,48,()=>EnhancePreview(item),!max).interactable=!max;
            Chip(item.code,item.equipped?"Tháo":"Trang bị",340,y,185,48,()=>StartCoroutine(EquipItem(item,true)),item.equipped);
        }
        int set=owned.Count(a=>a.equipped && (a.code=="forest_gem"||a.code=="sand_boots"||a.code=="frost_charm"));
        Note($"Bộ tam cảnh  {set}/3    •    Ngọc cổ thụ + Giày cát + Bùa băng    •    +50 HP, +5% chí mạng",0,-260,948,52,19,set==3?mint:goldInk);
    }
    IEnumerator EquipItem(Item item,bool book)
    {
        if(processing)yield break;
        processing=true;
        string fail=null;
        var body=JsonUtility.ToJson(new Wear{itemCode=item.code,equipped=!item.equipped});
        yield return api.Request("PUT","/api/inventory/equipment",body,_=>{},e=>fail=e);
        processing=false;
        if(book && overlay){if(fail!=null)ErrorPage(fail);else ShowPage(1);}
        if(!book && scene=="InventoryScene"){yield return LoadItems();if(fail!=null)ShowStatus(fail);else {int i=items.FindIndex(x=>x.code==item.code);if(i>=0)SelectItem(i);}}
    }
    void Scores(Region[] maps,int region)
    {
        Header("BẢNG XẾP HẠNG");
        string path=region==-2?"/api/maps/pvp":region<0?"/api/maps/ranking":$"/api/maps/{maps[region].id}/leaderboard";
        ReadPage(path,raw=>{
            var result=JsonUtility.FromJson<Leaders>(raw);
            var m=result.last;
            lastRank=m==null||m.place==0?"Cần hai người gây sát thương và có hạ gục để tính điểm":
                $"Trận gần nhất   •   Hạng {m.place}   •   {m.kills} hạ gục   •   +{m.points} điểm";
            if(region==-2)lastRank=result.season+"   •   "+lastRank;
            ScorePage(maps,region,result.entries,0);
        });
    }
    void ScorePage(Region[] maps,int region,Leader[] entries,int start)
    {
        Header("BẢNG XẾP HẠNG");
        for(int i=-2;i<maps.Length;i++){
            int k=i;
            Chip("Rank"+i,i==-2?"PvP":i<0?"PvE + điểm cũ":maps[i].nameVi,-380+(i+2)*190,128,178,48,()=>Scores(maps,k),i==region);
        }
        Note(region==-2?lastRank:region<0?"Top 20 theo điểm hạng và số trận thắng":"Top 20 thời gian chiến thắng nhanh nhất",0,75,820,34,18,aqua);
        if(entries.Length==0)Note("Chưa có kết quả",0,-60,700,55,23,Color.white);
        for(int i=start;i<Math.Min(start+6,entries.Length);i++){
            var l=entries[i];int y=28-(i-start)*46;
            Card(sheet,"Row",0,y,918,41,new Color(.07f,.21f,.37f,i%2==0?.9f:.5f));
            Note("#"+l.rank,-395,y,84,36,21,l.rank<=3?goldInk:aqua);
            Note(l.displayName,-128,y,420,36,20,Color.white);
            Note(region==-2?$"{l.rankPoints} điểm   •   {l.scored} trận có điểm":region<0?$"{l.rankPoints} điểm    •    {l.totalWins} thắng":$"{l.timeSec/60:00}:{l.timeSec%60:00}",252,y,335,36,20,goldInk);
        }
        if(start>0)Chip("Prev","Trước",-320,-260,160,46,()=>ScorePage(maps,region,entries,start-6));
        if(start+6<entries.Length)Chip("More","Sau",320,-260,160,46,()=>ScorePage(maps,region,entries,start+6));
    }
    void Badge(QuestList list)
    {
        if(!bookTitle||list?.quests==null)return;
        int n=list.quests.Count(q=>(q.period=="daily"||q.period=="weekly")&&q.status=="completed");
        var a=list.activity;
        if(a!=null && !a.claimed)n++;
        if(a!=null && !a.raidClaimed && a.contribution>0 && a.wins>=a.goal)n++;
        bookTitle.text=n>0?$"SỔ TAY • {n}":"SỔ TAY";
    }
    void Daily(QuestList list)
    {
        Badge(list);
        Header("HOẠT ĐỘNG");
        var a=list.activity;
        string[] tabs={"Điểm danh","Mỗi ngày","Mỗi tuần","Boss tuần"};
        for(int i=0;i<4;i++){
            int k=i;
            Chip("Activity"+k,tabs[k],-354+236*k,128,220,46,()=>{activityPage=k;Daily(list);},activityPage==k);
        }
        if(activityPage==0||activityPage==3){
            bool login=activityPage==0;
            bool claimed=login?a.claimed:a.raidClaimed;
            bool ready=!claimed&&(login||a.wins>=a.goal&&a.contribution>0);
            if(login){
                Note("Mỗi ngày một phần quà   •   Nghỉ một ngày vẫn giữ tiến độ",0,59,905,42,22,aqua);
                for(int i=0;i<a.days.Length;i++){
                    int x=-396+i*132;
                    bool taken=i<a.slot||i==a.slot&&a.claimed;
                    Card(sheet,"Day",x,-59,124,142,i==a.slot?new Color(.13f,.38f,.52f):new Color(.07f,.19f,.31f));
                    Note("Ngày "+(i+1),x,-14,115,32,20,i==a.slot?goldInk:aqua);
                    Note(a.days[i],x,-59,118,51,18,Color.white);
                    Note(taken?"Đã nhận":i==a.slot?"Hôm nay":"",x,-104,118,30,16,goldInk);
                }
            }else{
                Note(a.boss+"    •    Bản đồ "+a.map,0,40,870,54,32,goldInk);
                Note("Cùng cộng đồng thắng bản đồ này trong tuần. Bạn cần đóng góp ít nhất 1 trận.",0,-16,940,47,20,Color.white);
                Note($"Cộng đồng   {a.wins}/{a.goal}     •     Bạn   {a.contribution} trận thắng",0,-73,910,52,25,aqua);
                Note("450 coin   +   8 gem",0,-135,700,43,22,goldInk);
            }
            Chip("CollectActivity",claimed?"Đã nhận":ready?"Nhận thưởng":"Chưa đủ điều kiện",0,-220,290,62,
                ()=>StartCoroutine(CollectActivity(login?"daily":"raid",login?a.day:a.week)),ready).interactable=ready;
            return;
        }
        var rows=list.quests.Where(q=>q.period==(activityPage==1?"daily":"weekly")).OrderBy(q=>q.target).ToArray();
        float step=380f/Math.Max(rows.Length,4);
        for(int i=0;i<rows.Length;i++){
            var q=rows[i];float y=92-step*(i+.5f);
            Card(sheet,"Task",0,y,936,step-9,new Color(.07f,.21f,.37f));
            Note(q.description,-268,y,370,step-14,20,Color.white);
            Note($"{q.progress}/{q.target}    •    {q.reward.gold} coin + {q.reward.gems} gem",66,y,295,step-14,18,aqua);
            bool ready=q.status=="completed";
            Chip("Claim"+q.id,ready?"Nhận thưởng":q.status=="claimed"?"Đã nhận":"Đang làm",343,y,184,50,()=>StartCoroutine(ClaimDay(q.id)),ready).interactable=ready;
        }
    }
    IEnumerator CollectActivity(string kind,string key)
    {
        if(processing)yield break;
        processing=true;
        string error=null;
        yield return api.Request("POST","/api/quests/activity",JsonUtility.ToJson(new ClaimRequest{kind=kind,key=key}),_=>{},e=>error=e);
        processing=false;
        if(error!=null){ErrorPage(error);yield break;}
        ShowPage(3);yield return RefreshWallet();
    }
    IEnumerator ClaimDay(int id)
    {
        if(processing)yield break;
        processing=true;string error=null;
        yield return api.Request("POST",$"/api/quests/{id}/claim","{}",_=>{},e=>error=e);
        processing=false;
        if(!overlay)yield break;
        if(error!=null){ErrorPage(error);yield break;}
        ShowPage(3);yield return RefreshWallet();
    }
    void PreviewForm(Pet p)
    {
        Header("TIẾN HÓA");
        var next=p.nextEvolution;
        bool max=next==null||next.stage<=p.evolutionStage;
        int stage=max?p.evolutionStage:next.stage;
        Note($"{DisplayPetName(p)}   •   Lv. {p.level}",-236,168,422,44,24,aqua);
        Note(max?"Bậc tối đa":next.nameVi,236,168,430,44,24,goldInk);
        Picture(PetForms.Get(p.code,p.evolutionStage),-236,32,310,210);
        Picture(PetForms.Get(p.code,stage),236,32,310,210);
        Note("→",0,30,90,75,52,aqua);
        Note(PetForms.Passive(p.code,stage),0,-115,850,44,23,goldInk);
        if(max)return;
        if(next.stats!=null)Note($"HP {p.stats.maxHp} → {next.stats.maxHp}     MP {p.stats.maxMana} → {next.stats.maxMana}",0,-147,820,29,18,aqua);
        Note($"Yêu cầu cấp {next.requiredLevel}     •     {next.goldCost} vàng     •     {next.stoneQty} đá tiến hóa",0,-182,930,42,21,Color.white);
        bool eligible=p.level>=next.requiredLevel;
        Chip("ConfirmEvolve",eligible?"Xác nhận tiến hóa":"Chưa đủ cấp",0,-239,292,62,()=>StartCoroutine(ChangeForm(p)),eligible).interactable=eligible;
    }
    IEnumerator Reveal(Transform picture)
    {
        for(float t=0;t<.6f && picture;t+=Time.unscaledDeltaTime){
            picture.localScale=Vector3.one*Mathf.SmoothStep(.5f,1,t/.45f);
            picture.GetComponent<Image>().color=Color.Lerp(aqua,Color.white,t/.55f);
            yield return null;
        }
    }
    IEnumerator ChangeForm(Pet p)
    {
        if(processing)yield break;
        processing=true;string fail=null;
        yield return api.Request("POST",$"/api/pets/{p.id}/evolve","{}",_=>{},e=>fail=e);
        processing=false;
        if(!overlay)yield break;
        if(fail!=null){ErrorPage(fail);yield break;}
        Header("TIẾN HÓA THÀNH CÔNG");
        var image=PetForms.Get(p.code,p.nextEvolution.stage);
        Picture(image,0,26,440,350);
        StartCoroutine(Reveal(sheet.GetChild(sheet.childCount-1)));
        Note(p.nextEvolution.nameVi,0,-185,815,50,28,goldInk);
        Note(PetForms.Passive(p.code,p.nextEvolution.stage),0,-241,875,42,21,aqua);
        if(PlayerPrefs.GetInt("mw.audioEnabled",1)==1){
            var source=sheet.gameObject.AddComponent<AudioSource>();
            source.PlayOneShot(Resources.Load<AudioClip>("BattleAudio/revive"),.4f);
            Destroy(source,2);
        }
        yield return LoadPets();yield return RefreshWallet();
    }
}
