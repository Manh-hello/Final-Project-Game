using UnityEngine;

public class BattleCatalog : ScriptableObject
{
    [System.Serializable] public class Kit
    {
        public string code;
        public RuntimeAnimatorController animator;
        public Sprite[] movement, casts, icons;
        public GameObject[] effects;
        public AudioClip[] sounds;
    }
    public Sprite fruit,crystal,stone,upgrade;
    readonly Sprite[] gear=new Sprite[4];
    public Sprite Icon(string code)
    {
        switch(code){
            case "health_fruit":return fruit;
            case "xp_crystal":return crystal;
            case "evolution_stone":return stone;
            case "upgrade_stone":return upgrade;
        }
        int i=code switch{"starter_charm"=>0,"forest_gem"=>1,"sand_boots"=>2,"frost_charm"=>3,_=>-1};
        if(i<0)return null;
        if(!gear[i]){
            var t=Resources.Load<Texture2D>("GearIcons");
            if(!t)return null;
            int w=t.width/2,h=t.height/2;
            gear[i]=Sprite.Create(t,new Rect(i%2*w,(1-i/2)*h,w,h),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
        }
        return gear[i];
    }
    public Kit[] kits;
    public GameObject enemy;
    public Texture2D[] regions;
    Kit frost;
    public Kit Get(string code)
    {
        if(code!="FrostCub")return System.Array.Find(kits,k=>k.code==code);
        if(frost!=null && frost.movement[0])return frost;
        var wolf=Get("Wolf");
        frost=new Kit{code=code,animator=wolf.animator,icons=wolf.icons,effects=wolf.effects,sounds=wolf.sounds,
            movement=new Sprite[12],casts=new Sprite[16]};
        var tex=regions[2];
        float sx=tex.width/720f,sy=tex.height/240f;
        Sprite Frame(int x,int width){
            var art=Sprite.Create(tex,new Rect(x*sx,tex.height-69*sy,width*sx,69*sy),
                new Vector2(.5f,.5f),sy*46,0,SpriteMeshType.FullRect);
            art.name="Form_Cub"+x;return art;
        }
        var idle=Frame(82,100);var run=Frame(302,106);var strike=Frame(526,116);
        for(int i=0;i<12;i++)frost.movement[i]=i<6||i%3==0?idle:run;
        for(int i=0;i<16;i++)frost.casts[i]=i%4==0?run:i%4==3?idle:strike;
        return frost;
    }
}
