using UnityEngine;
using UnityEngine.UI;
using System;

public sealed partial class BattleHud
{
    static Color Sky=>new Color(.43f,.92f,1);
    static Color Violet=>new Color(.77f,.57f,1);
    Sprite panelArt,ringArt,buttonArt;
    Text mapName,petName,itemCount,toast,checkpointLabel,stats,subtitle;
    Image portrait;
    RectTransform notification;
    Button advance;
    float hideAt;
    Sprite OutlineArt(bool circle)
    {
        const int n=96;
        var tex=new Texture2D(n,n,TextureFormat.RGBA32,false);
        tex.wrapMode=TextureWrapMode.Clamp;
        for(int j=0;j<n;j++)for(int i=0;i<n;i++){
            float x=Mathf.Abs(i-47.5f), y=Mathf.Abs(j-47.5f);
            float d=circle?47.5f-Mathf.Sqrt(x*x+y*y):Mathf.Min(47.5f-Mathf.Max(x,y),(83-x-y)*.707f);
            float t=j/95f;
            var c=Color.Lerp(new Color(.024f,.046f,.15f,1),new Color(.05f,.21f,.43f,1),t);
            if(d<0)c=Color.clear;
            else if(d<1)c=new Color(.02f,.045f,.22f);
            else if(d<2.6f)c=Color.Lerp(new Color(.17f,.43f,1),Sky,t);
            else if(d<4)c=new Color(.05f,.27f,.66f);
            else if(d<5.5f)c=Color.Lerp(new Color(.2f,.32f,.64f),Color.white,t);
            tex.SetPixel(i,j,c);
        }
        tex.Apply(false,true);
        return Sprite.Create(tex,new Rect(0,0,n,n),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,Vector4.one*18);
    }
    Image Panel(RectTransform r,bool circle=false)
    {
        var im=Paint(r,Color.white);
        im.sprite=circle?ringArt:panelArt;
        if(!circle)im.type=Image.Type.Sliced;
        return im;
    }
    void Gem(RectTransform r,float x,float y,float size,Color color)
    {
        var gem=Box(r,"Gem",Vector2.one*.5f,x,y,size,size);
        gem.localRotation=Quaternion.Euler(0,0,45);
        Paint(gem,color);
        Paint(Box(gem,"Facet",Vector2.one*.5f,0,0,size*.65f,size*.65f),new Color(.18f,.36f,.94f));
    }
    public void Notify(string content)
    {
        toast.text=content;
        notification.gameObject.SetActive(true);
        hideAt=Time.time+2.1f;
    }
    void Arrange(Button button,float x,string caption,Action action)
    {
        button.gameObject.SetActive(true);
        ((RectTransform)button.transform).anchoredPosition=new Vector2(x,-132);
        button.GetComponentInChildren<Text>().text=caption;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(()=>action());
    }
    public void Revive(Action yes,Action no)
    {
        Status("ĐIỂM HỒI SINH");
        detail.text="Hồi đầy HP và MP tại khu vực hiện tại.\nMiễn sát thương trong 3 giây.\n\nCòn 1 lượt hồi sinh trong trận.";
        Arrange(primary,-112,"Hồi sinh",()=>{modal.gameObject.SetActive(false);yes();});
        Arrange(back,112,"Kết thúc",no);
    }
    public void Result(bool won,string rewards,int seconds,Action retry,Action nextMap)
    {
        Status(won?"CHIẾN THẮNG":"THẤT BẠI");
        title.color=won?Gold:new Color(1,.54f,.58f);
        stats.text=$"{seconds/60:00}:{seconds%60:00}     •     {battle.Kills} quái     •     {battle.Chests}/2 rương";
        detail.text=rewards;
        if(nextMap!=null){
            Arrange(advance,-210,"Màn tiếp",nextMap);
            Arrange(primary,0,"Chơi lại",retry);
            Arrange(back,210,"Về menu",battle.Hub);
        }else{
            Arrange(primary,-112,"Chơi lại",retry);
            Arrange(back,112,"Về menu",battle.Hub);
        }
    }
}
