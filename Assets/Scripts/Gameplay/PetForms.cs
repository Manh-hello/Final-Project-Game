using UnityEngine;
using System.Collections.Generic;

public static class PetForms
{
    static readonly Dictionary<int,Sprite> art = new();
    public static Sprite Get(string code,int stage)
    {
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
        if(code=="Dragon")return $"Lửa thiêng   •   +{(stage-1)*5}% chí mạng";
        if(code=="Wolf")return $"Săn đêm   •   +{(stage-1)*5}% hút máu";
        return $"Nảy mầm   •   +{(stage-1)*2} MP mỗi lần đánh trúng";
    }
}