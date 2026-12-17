using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ApiSceneController
{
    [Serializable] class Look { public int skin,titleStyle,auraStyle,unlocked,totalWins; }
    [Serializable] class StyleChoice { public int skin,titleStyle,auraStyle; }
    [Serializable] class EnhanceOrder { public string itemCode; public int level; }
    Look look=new Look();
    Text modeLabel;

    void DifficultyPage()
    {
        Header("CHỌN ĐỘ KHÓ",false);
        Note("Áp dụng cho ba bản đồ PvE và Hang Ngọc Bích",0,192,860,46,22,aqua);
        string[] details={"Máu ×1   •   Công ×1","Máu ×1,5   •   Công ×1,3","Máu ×2,2   •   Công ×1,7"};
        string[] rewards={"×1","×1,5","×2,25"};
        for(int i=0;i<3;i++){
            int k=i,x=(i-1)*316;
            Card(sheet,"Mode",x,32,298,215,panelBlue);
            Note(details[i],x,101,282,46,20,Color.white);
            Note("Thưởng "+rewards[i],x,42,278,42,23,goldInk);
            Chip("Mode"+i,BattleSession.Modes[i],x,-25,248,60,()=>{
                BattleSession.Difficulty=k;
                MainMenuMapSelector.RefreshDifficulty();
                modeLabel.text="Độ khó • "+BattleSession.Modes[k];
                CloseBook();
            },BattleSession.Difficulty==i);
        }
        Note("Điều chỉnh EXP và coin cơ bản hoặc số vật phẩm trong rương. PvP có luật riêng.",0,-116,937,45,19,Color.white);
        Note("Hỏa → Mộc → Phong → Băng → Hỏa",0,-184,850,44,25,goldInk);
        Note("Thuận hệ +25% sát thương trực tiếp   •   Nghịch hệ −15%",0,-243,912,43,21,aqua);
    }

    void Customize(Pet p,int skin,int title,int aura)
    {
        Header("NGOẠI HÌNH");
        Note($"Thắng {look.totalWins} trận PvE    •    Mở cột 2 sau 1 trận thắng và cột 3 sau 10 trận thắng",0,192,960,43,20,aqua);
        void Choices(string label,string id,string[] names,int selected,int y,Action<int> change){
            Note(label,-367,y,205,54,22,goldInk);
            for(int j=0;j<3;j++){
                int k=j;
                var b=Chip(id+k,names[k],-150+k*244,y,224,60,()=>change(k),selected==k);
                b.interactable=k<=look.unlocked;
            }
        }
        Choices("Skin","Skin",new[]{"Gốc","Lam ngọc","Anh đào"},skin,108,k=>Customize(p,k,title,aura));
        Choices("Danh hiệu","Title",new[]{"Không","Thợ săn","Chinh phục"},title,24,k=>Customize(p,skin,k,aura));
        Choices("Hào quang","Aura",new[]{"Mặc định","Băng lam","Hồng tinh"},aura,-60,k=>Customize(p,skin,title,k));
        var icon=Card(sheet,"Preview",-194,-191,176,146,PetForms.Tint(skin)).GetComponent<Image>();
        icon.sprite=PetForms.Get(p.code,p.evolutionStage);icon.preserveAspect=true;
        if(aura>0)Card(sheet,"Glow",-194,-267,155,6,aura==1?aqua:new Color(1,.35f,.8f));
        Chip("SaveStyle","Lưu ngoại hình",120,-197,277,62,()=>StartCoroutine(SaveLook(new StyleChoice{skin=skin,titleStyle=title,auraStyle=aura})),true);
    }

    IEnumerator SaveLook(StyleChoice choice)
    {
        if(processing)yield break;
        processing=true;string error=null;
        yield return api.Request("PUT","/api/pets/appearance",JsonUtility.ToJson(choice),
            raw=>look=JsonUtility.FromJson<Look>(raw),e=>error=e);
        processing=false;
        if(error!=null){ErrorPage(error);yield break;}
        CloseBook();RenderPetList();
    }

    void EnhancePreview(Item item)
    {
        Header("CƯỜNG HÓA TRANG BỊ");
        int next=item.enhancement+1;
        Picture(Resources.Load<BattleCatalog>("BattleCatalog").Icon(item.code),0,95,110,110);
        Note($"{item.nameVi}     +{item.enhancement} → +{next}",0,-4,840,57,30,goldInk);
        string bonus=item.slot=="Bùa"?"+5 HP":item.slot=="Ngọc"?"+6 MP":"+0,2 tốc độ";
        Note(item.description+"    •    Tăng thêm "+bonus,0,-78,860,44,23,mint);
        Note($"{150*next} coin + {next} đá cường hóa",0,-146,820,46,23,Color.white);
        Chip("ConfirmGear","Xác nhận",0,-237,259,62,()=>StartCoroutine(Enhance(item)),true);
    }

    IEnumerator Enhance(Item item)
    {
        if(processing)yield break;
        processing=true;string error=null;
        var order=new EnhanceOrder{itemCode=item.code,level=item.enhancement};
        yield return api.Request("POST","/api/inventory/enhance",JsonUtility.ToJson(order),_=>{},e=>error=e);
        processing=false;
        if(error!=null){ErrorPage(error);yield break;}
        ShowPage(1);yield return RefreshWallet();yield return LoadPets();
    }
}
