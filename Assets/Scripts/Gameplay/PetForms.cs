using UnityEngine;
using System.Collections.Generic;

public static class PetForms
{
    static readonly Dictionary<int,Sprite> art = new();
    public static Color Tint(int skin)=>skin==1?new Color(.46f,1f,1f):skin==2?new Color(1f,.52f,.9f):Color.white;
    public static string Element(string element)=>element switch{"fire"=>"Hỏa","plant"=>"Mộc","ice"=>"Băng","wind"=>"Phong",_=>"—"};
    public static Sprite Get(string code,int stage)
    {
        if(code=="FrostCub"){
            var kit=Resources.Load<BattleCatalog>("BattleCatalog").Get(code);
            return stage==3?kit.casts[1]:kit.movement[stage==2?7:0];
        }
        int col=code=="Dragon"?0:code=="Wolf"?1:2;
        int key=3*stage+col;
        if(art.TryGetValue(key,out var sprite)&&sprite)return sprite;
        if(stage<2)return art[key]=Resources.Load<PetSpriteCatalog>("MonsterWarsPetSpriteCatalog").Get(code);
        var tex=Resources.Load<Texture2D>("PetForms");
        int w=tex.width/3,h=tex.height/2;
        sprite=Sprite.Create(tex,new Rect(col*w,stage==2?h:0,w,h),Vector2.one*.5f,w/2.15f,0,SpriteMeshType.FullRect);
        sprite.name="Form_"+key;
        return art[key]=sprite;
    }
    public static string Passive(string code,int stage)
    {
        if(stage<2)return "Chưa mở nội tại";
        if(code=="FrostCub")return $"Sương lạnh   •   +{(stage-1)*2} MP/s";
        if(code=="Dragon")return $"Lửa thiêng   •   +{(stage-1)*5}% chí mạng";
        if(code=="Wolf")return $"Săn đêm   •   +{(stage-1)*5}% hút máu";
        return $"Nảy mầm   •   +{(stage-1)*2} MP mỗi lần đánh trúng";
    }
}