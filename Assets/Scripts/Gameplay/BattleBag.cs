using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class BattleHud
{
    [Serializable] class Stock { public string code; public int quantity; }
    [Serializable] class Contents { public Stock[] items; }
    [Serializable] class Use { public string room,itemCode; public long sessionId; public int quantity; }
    [Serializable] class Receipt { public int left,restored; }
    RectTransform bag;
    Text amount,message;
    int chosen,quantity,revision;
    bool sending;
    readonly string[] codes={"health_fruit","xp_crystal"};
    readonly int[] stock={0,0};
    readonly Text[] rows=new Text[2];

    public Text Tag(Color tint){
        var t=Label(root,"",0,0,250,30,18,tint);
        t.supportRichText=false;
        t.gameObject.AddComponent<Outline>();
        t.transform.SetSiblingIndex(0);
        return t;
    }
    public void Track(Text t,Vector3 pos,string value){
        var center=Camera.main.WorldToScreenPoint(pos);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(root,center,null,out var local);
        t.rectTransform.anchoredPosition=local;
        t.text=value;
    }
    public void ZoneResult(string heading,string sub,string data){
        if(bag)bag.gameObject.SetActive(false);
        if(battle.Arena){
            Status(heading);detail.text=data;
            Arrange(back,0,"Về menu",battle.Hub);
        }
        else Open(heading,data,"Chơi lại",battle.Restart);
        detail.supportRichText=false;
        stats.text=sub;
    }
    void BuildBag(){
        var center=Vector2.one*.5f;
        bag=Box(root,"Supplies",center,0,0,650,358);
        Panel(bag).raycastTarget=true;
        bag.SetSiblingIndex(modal.GetSiblingIndex());
        Label(bag,"TÚI ĐỒ TRONG TRẬN",0,138,450,42,26,Gold);
        ButtonAt(Box(bag,"CloseBag",center,272,133,62,48),"×",ToggleBag);
        var cat=Resources.Load<BattleCatalog>("BattleCatalog");
        for(int i=0;i<2;i++){
            int index=i;
            var box=Box(bag,codes[i],center,i==0?-150:150,58,280,82);
            ButtonAt(box,"",()=>SelectSupply(index));
            var pic=Paint(Box(box,"Icon",center,-96,0,55,55),Color.white);
            pic.sprite=cat.Icon(codes[i]);pic.preserveAspect=true;
            rows[i]=Label(box,"",29,0,208,66,18,Color.white);
        }
        ButtonAt(Box(bag,"Minus",center,-194,-45,62,52),"−",()=>Change(-1));
        ButtonAt(Box(bag,"Plus",center,-50,-45,62,52),"+",()=>Change(1));
        amount=Label(bag,"1",-122,-45,75,50,22,Gold);
        ButtonAt(Box(bag,"Consume",center,139,-45,214,58),"DÙNG",()=>{if(!sending)StartCoroutine(Consume());});
        message=Label(bag,"",0,-120,588,62,18,Sky);
        bag.gameObject.SetActive(false);
    }
    public void ToggleBag(){
        if(!battle.Ready || battle.Ended || sending || modal.gameObject.activeSelf)return;
        if(!bag)BuildBag();
        bool open=!bag.gameObject.activeSelf;
        bag.gameObject.SetActive(open);
        if(!battle.Arena){Time.timeScale=open?0:1;battle.PauseMusic(open);}
        revision++;
        if(open)StartCoroutine(LoadBag(revision));
    }
    IEnumerator LoadBag(int rev){
        stock[0]=stock[1]=0;
        SelectSupply(0);
        message.text="Đang tải…";
        yield return MonsterWarsApiClient.Ensure().Request("GET","/api/inventory",null,raw=>{
            if(rev!=revision)return;
            var inventory=JsonUtility.FromJson<Contents>(raw).items;
            for(int i=0;i<2;i++)stock[i]=inventory.FirstOrDefault(a=>a.code==codes[i])?.quantity??0;
            SelectSupply(stock[0]>0?0:1);
        },e=>message.text=e);
    }
    void SelectSupply(int index){
        if(sending)return;
        chosen=index;
        quantity=1;
        Change(0);
        message.text=battle.Arena?"Trận vẫn tiếp diễn • Dùng 1 món mỗi 8 giây":"Tinh thể dùng trong trận hồi MP thay vì tăng EXP.";
    }
    void Change(int delta){
        if(sending)return;
        quantity=Mathf.Clamp(quantity+delta,0,Math.Min(stock[chosen],battle.Arena?1:10));
        if(quantity==0 && stock[chosen]>0)quantity=1;
        amount.text=quantity.ToString();
        rows[0].text="Quả hồi phục ×"+stock[0]+"\n+30 HP";
        rows[1].text="Tinh thể EXP ×"+stock[1]+"\n+40 MP";
        for(int i=0;i<2;i++)rows[i].color=i==chosen?Gold:Color.white;
    }
    IEnumerator Consume(){
        var hp=GetComponent<Health>();
        var mp=GetComponent<Mana>();
        int gap=chosen==0?hp.Max-hp.Current:mp.Max-mp.Current;
        if(quantity<1){message.text="Đã hết vật phẩm.";yield break;}
        if(gap<=0 || hp.IsDead){message.text="Không cần hồi thêm.";yield break;}
        quantity=Math.Min(quantity,Mathf.CeilToInt(gap/(chosen==0?30f:40f)));
        var request=new Use{room=battle.Data.room,sessionId=battle.Data.sessionId,itemCode=codes[chosen],quantity=quantity};
        sending=true;
        message.text="Đang dùng…";
        Receipt receipt=null;
        yield return MonsterWarsApiClient.Ensure().Request("POST","/api/zones/consume",JsonUtility.ToJson(request),
            raw=>receipt=JsonUtility.FromJson<Receipt>(raw),e=>message.text=e);
        sending=false;
        if(receipt==null)yield break;
        if(!battle.Arena){
            if(chosen==0)hp.Heal(receipt.restored);else mp.Restore(receipt.restored);
        }
        battle.Cue("fruit");
        stock[chosen]=receipt.left;
        message.text=$"Đã dùng {quantity} • Còn {receipt.left}";
        Change(0);
    }
}
