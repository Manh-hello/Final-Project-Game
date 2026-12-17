using UnityEngine;
using UnityEngine.UI;

public sealed partial class ApiSceneController
{
    RectTransform petDetails;
    readonly Color panelBlue=new Color(.04f,.15f,.29f,.98f);
    readonly Color mint=new Color(.4f,1,.72f);

    static int PetDamage(Pet p,PetSkill s,int level) =>
        Mathf.RoundToInt(s.baseDamage*(1+.04f*(p.level-1)+.12f*(level-1)+.15f*(p.evolutionStage-1)));

    static string SkillPower(Pet p,PetSkill s,int level) =>
        s.code=="plant_heal" ? $"{28+level*2}% HP" : $"{PetDamage(p,s,level)} DMG";

    static string Timing(PetSkill s) =>
        $"{s.manaCost} MP   •   Hồi chiêu {s.cooldown:0.##} s"+(s.speed>0?$"   •   Đạn {s.speed:0.#} đv/s":"");

    void RenderPetDetails(Pet p,PetSkill s)
    {
        var old=FindRect("SkillInfoGroup    ");
        if(old)old.gameObject.SetActive(false);
        if(petDetails){petDetails.gameObject.SetActive(false);Destroy(petDetails.gameObject);}
        var journal=sheet;
        petDetails=Card(overlay.parent,"PetDetails",0,0,1280,720,Color.clear);
        petDetails.SetAsFirstSibling();
        sheet=petDetails;
        try {
            Chip("Appearance","Ngoại hình",468,267,238,49,()=>Customize(p,look.skin,look.titleStyle,look.auraStyle),true);
            Card(sheet,"PetName",128,191,293,60,navy);
            Note(DisplayPetName(p)+"   •   Lv."+p.level,128,202,278,29,20,goldInk);
            Note(p.expToNext>0?$"EXP {p.exp}/{p.expToNext}  •  Tiến hóa {p.evolutionStage}":"Cấp tối đa",128,176,278,23,16,aqua);
            DrawAttributes(p);
            DrawSkills(p,s);
        } finally { sheet=journal; }
    }

    void DrawAttributes(Pet p)
    {
        var stats=p.stats;
        int tier=p.evolutionStage-1;
        float crit=stats.crit+(p.code=="Dragon"?.05f*tier:0);
        string trait=p.code=="FrostCub"?"Khống chế • Băng":p.code=="CarnivorousPlant"?$"Hồi {Mathf.CeilToInt(stats.maxHp*stats.passiveHeal*2)} HP mỗi 2 s":
            p.code=="Wolf"?(tier>0?$"Hút máu {tier*5}%":"Tốc độ di chuyển +1"):"Sát thương +22%";
        const int x=468;
        Card(sheet,"AttributeFrame",x,38,294,382,aqua);
        Card(sheet,"Attributes",x,38,290,378,navy);
        Note("PvE   •   Hệ "+PetForms.Element(p.element),x,199,260,39,22,goldInk);
        void Row(int i,string name,string value){
            int y=151-i*42;
            if(i%2==0)Card(sheet,"Strip",x,y,268,40,panelBlue);
            Note(name,x-47,y,152,35,18,Color.white).alignment=TextAnchor.MiddleLeft;
            Note(value,x+78,y,90,35,19,aqua).alignment=TextAnchor.MiddleRight;
        }
        Row(0,"Máu",stats.maxHp+" HP");
        Row(1,"Năng lượng",stats.maxMana+" MP");
        Row(2,"Đánh thường",PetDamage(p,p.skills[0],p.skills[0].level)+" DMG");
        Row(3,"Di chuyển",$"{stats.moveSpeed:0.##} đv/s");
        Row(4,"Chí mạng",$"{crit*100:0.#}%");
        Row(5,"Hồi năng lượng",$"{stats.manaRegen:0.##} MP/s");
        Note(trait,x,-111,266,39,18,mint);
    }

    void DrawSkills(Pet p,PetSkill s)
    {
        var kit=Resources.Load<BattleCatalog>("BattleCatalog")?.Get(p.code);
        Card(sheet,"SkillsFrame",48,-265,606,168,aqua);
        Card(sheet,"SkillPanel",48,-265,602,164,navy);
        var cost=s.nextUpgradeCost;
        bool max=cost==null||cost.gold<=0;
        bool gated=s.level>=p.level && s.level<10;
        for(int i=0;i<p.skills.Length;i++){
            int k=i,x=-208+i*77;
            bool selected=p.skills[i]==s;
            Card(sheet,"SkillBorder",x,-226,67,67,selected?goldInk:panelBlue);
            var icon=Card(sheet,"Skill"+i,x,-226,60,60,Color.white);
            Card(sheet,"IconBack",x,-226,60,60,navy).SetSiblingIndex(icon.GetSiblingIndex());
            var img=icon.GetComponent<Image>();
            img.sprite=kit.icons[i];if(p.code=="FrostCub")img.color=aqua;img.preserveAspect=true;img.raycastTarget=true;
            var button=icon.gameObject.AddComponent<Button>();button.targetGraphic=img;
            button.onClick.AddListener(()=>{skillPage=k;RenderPetList();});
        }
        Note($"{s.nameVi}   Lv.{s.level}",-90,-284,310,35,21,goldInk);
        Note(s.description,-90,-321,310,38,17,Color.white);
        Card(sheet,"Separator",72,-265,2,137,panelBlue);
        string power=SkillPower(p,s,s.level);
        if(!max)power+=" → "+SkillPower(p,s,s.level+1);
        Note(power,210,-207,258,33,21,mint);
        string tempo=$"{s.manaCost} MP   •   Hồi chiêu {s.cooldown:0.##} s";
        if(s.speed>0)tempo+=$"\nTốc độ đạn {s.speed:0.#} đv/s";
        Note(tempo,210,-242,257,41,16,Color.white);
        Note(s.learned>s.level?$"Đã học Lv.{s.learned} • Theo cấp thú":max?"Đã đạt cấp tối đa":$"{cost.gold} coin + {cost.stones} đá cường hóa",210,-276,260,30,17,goldInk);
        var upgrade=Chip("UpgradeSkill",!s.unlocked?"Chưa mở khóa":gated?$"Cần thú Lv.{s.level+1}":max?"Tối đa":"NÂNG CẤP",210,-317,226,48,
            ()=>PreviewSkill(p,s),true);
        upgrade.interactable=s.unlocked&&!max&&!gated&&!upgrading;
    }

    void PreviewSkill(Pet p,PetSkill s)
    {
        Header("NÂNG KỸ NĂNG");
        Note($"{s.nameVi}    •    Lv.{s.level} → {s.level+1}",0,174,830,60,32,goldInk);
        Note(s.description,0,119,850,42,22,Color.white);
        Card(sheet,"Change",0,43,760,75,panelBlue);
        string type=s.code=="plant_heal"?"Hồi máu":"Sát thương trực tiếp";
        Note($"{type}    {SkillPower(p,s,s.level)} → {SkillPower(p,s,s.level+1)}",0,43,730,65,28,mint);
        Note("Không đổi    •    "+Timing(s),0,-40,880,50,22,aqua);
        Note($"{s.nextUpgradeCost.gold} coin   +   {s.nextUpgradeCost.stones} đá cường hóa",0,-120,820,58,24,goldInk);
        Chip("UpgradeConfirm","Xác nhận nâng",0,-216,300,68,()=>{CloseBook();StartCoroutine(UpgradeSkill(p,s));},true);
    }
}
