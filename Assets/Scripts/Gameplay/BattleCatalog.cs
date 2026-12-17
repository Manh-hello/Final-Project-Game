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
    public Kit Get(string code) => System.Array.Find(kits, k => k.code == code);
}
