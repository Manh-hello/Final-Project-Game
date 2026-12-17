using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ApiSceneController
{
    [Serializable] class Offer {
        public string code,nameVi,info;
        public int gold,gems,owned,limit;
        public bool equipment,sale;
    }
    [Serializable] class Market {
        public Offer[] offers;
        public Profile profile;
        public string version;
    }
    [Serializable] class Purchase {
        public string code,currency,version;
        public int quantity,unitPrice;
    }

    Market market;
    string selectedCode;
    int units;
    readonly Color gemInk=new Color(1,.63f,1);

    void OpenShop()
    {
        if(processing)return;
        Header("CỬA HÀNG",false);
        Note("Đang tải vật phẩm…",0,0,680,64,22,aqua);
        ReadPage("/api/shop",raw=>{
            market=JsonUtility.FromJson<Market>(raw);
            ApplyWallet(market.profile);
            selectedCode=market.offers.FirstOrDefault()?.code;
            units=1;
            ShopPage();
        });
    }

    void ShopPage(string message="",string payment=null)
    {
        Header("CỬA HÀNG",false);
        var offer=market.offers.FirstOrDefault(o=>o.code==selectedCode);
        if(offer==null){Note("Chưa có vật phẩm đang bán.",0,0,660,60,24,aqua);return;}
        var catalog=Resources.Load<BattleCatalog>("BattleCatalog");
        ulong.TryParse(market.profile.gold,out ulong balance);
        Card(sheet,"Line",0,228,956,2,new Color(.19f,.4f,.61f));
        Note("VẬT PHẨM",-385,194,200,38,20,aqua);
        Note($"{balance:N0} coin",150,194,206,40,23,goldInk);
        Note($"{market.profile.gems:N0} gem",368,194,190,40,23,gemInk);
        var surface=new Color(.055f,.14f,.29f);
        for(int i=0;i<market.offers.Length;i++){
            var item=market.offers[i];
            int x=-421+148*(i%4),y=72-(i/4)*184;
            bool active=item.code==selectedCode;
            Card(sheet,"Edge",x,y,138,166,active?goldInk:new Color(.15f,.35f,.55f));
            Card(sheet,"Tile",x,y,active?132:136,active?160:164,active?new Color(.12f,.26f,.42f):surface);
            Picture(catalog.Icon(item.code),x,y+34,74,70);
            Note(item.nameVi,x,y-18,127,36,17,Color.white);
            Note(item.owned>=item.limit?(item.equipment?"Đã sở hữu":"Đã đầy"):(item.sale?"−20%  ":"")+$"{item.gold:N0} coin",x,y-48,130,24,16,goldInk);
            if(item.owned<item.limit)Note($"{item.gems} gem",x,y-67,128,21,15,gemInk);
            var tile=Card(sheet,item.code,x,y,138,166,Color.clear);
            tile.GetComponent<Image>().raycastTarget=true;
            tile.gameObject.AddComponent<Button>().onClick.AddListener(()=>{
                if(processing)return;
                selectedCode=item.code;
                units=1;
                ShopPage();
            });
        }

        const int cx=300;
        Card(sheet,"Preview",cx,-20,382,354,surface);
        Note(offer.nameVi+(offer.sale?"   •   −20% coin":""),cx,123,352,46,24,goldInk);
        Picture(catalog.Icon(offer.code),cx,63,84,78);
        Note(offer.info,cx,0,350,44,18,Color.white);
        Note($"Đang có  {offer.owned} / {offer.limit}",cx,-37,346,30,17,aqua);
        int max=Math.Min(99,offer.limit-offer.owned);
        if(max<=0){
            Note(offer.equipment?"Đã sở hữu trang bị":"Túi đã đầy",cx,-119,350,58,21,goldInk);
        }else if(payment==null){
            units=Mathf.Clamp(units,1,max);
            Chip("Minus","−",cx-89,-84,56,43,()=>{units--;ShopPage();}).interactable=units>1;
            Note("× "+units,cx,-84,104,44,21,Color.white);
            Chip("Plus","+",cx+89,-84,56,43,()=>{units++;ShopPage();}).interactable=units<max;
            var coin=Chip("BuyGold",$"{offer.gold*units:N0} coin",cx-90,-149,172,55,()=>ShopPage("","gold"),true);
            var gem=Chip("BuyGems",$"{offer.gems*units} gem",cx+90,-149,172,55,()=>ShopPage("","gems"),true);
            gem.GetComponentInChildren<Text>().color=gemInk;
            coin.interactable=balance>=(ulong)(units*offer.gold);
            gem.interactable=market.profile.gems>=units*offer.gems;
            if(!coin.interactable && !gem.interactable && message=="")message="Không đủ số dư cho số lượng đã chọn.";
        }else{
            bool gold=payment=="gold";
            int price=gold?offer.gold:offer.gems;
            Note($"Mua ×{units} với {price*units:N0} {(gold?"coin":"gem")}?",cx,-84,360,42,21,gold?goldInk:gemInk);
            Chip("Back","Quay lại",cx-90,-149,168,55,()=>ShopPage());
            Chip("Confirm","Xác nhận",cx+90,-149,168,55,()=>StartCoroutine(Buy(new Purchase{
                code=offer.code,currency=payment,unitPrice=price,quantity=units,version=market.version
            })),true);
        }
        Note(message==""?"Chọn vật phẩm và thanh toán bằng một trong hai loại tiền.":message,0,-251,950,68,21,message==""?Color.white:aqua);
    }

    IEnumerator Buy(Purchase order)
    {
        if(processing)yield break;
        processing=true;
        Header("CỬA HÀNG",false);
        Note("Đang thanh toán…",0,0,660,54,23,aqua);
        string error=null,receipt=null;
        yield return api.Request("POST","/api/shop/buy",JsonUtility.ToJson(order),s=>receipt=s,e=>error=e);
        processing=false;
        if(!overlay || scene!="MainMenu")yield break;
        if(receipt==null){
            Header("CỬA HÀNG",false);
            Note(error??"Chưa xác nhận được giao dịch. Hãy kiểm tra túi đồ.",0,50,850,95,22,Color.white);
            Chip("Reload","Tải lại cửa hàng",0,-60,270,58,OpenShop,true);
            yield break;
        }
        market=JsonUtility.FromJson<Market>(receipt);
        ApplyWallet(market.profile);
        units=1;
        var item=market.offers.First(o=>o.code==order.code);
        ShopPage($"Đã nhận {item.nameVi} ×{order.quantity}    •    −{order.quantity*order.unitPrice:N0} {(order.currency=="gold"?"coin":"gem")}");
        yield return api.Request("GET","/api/inventory",null,_=>{});
    }
}
