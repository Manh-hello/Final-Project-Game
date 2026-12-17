using UnityEngine;
using System.Collections.Generic;

public sealed partial class BattleSession
{
    public int Fruit { get; private set; }
    public int Chests { get; private set; }
    public string RegionName { get; private set; }
    public bool CanRevive => Chests>0 && !revived;
    public bool Protected => Time.time<safeUntil;
    public Sprite FruitIcon => catalog.fruit;
    bool revived, choosing, nextUnlocked;
    float lastKill=-10, frozenUntil;
    int chain;
    public string Condition => frozenUntil>Time.time?"ĐÓNG BĂNG":Protected?"MIỄN SÁT THƯƠNG":
        chain>1 && Time.time-lastKill<3 ? $"COMBO  ×{chain}" : "";
    void CountKill(string code)
    {
        kills.TryGetValue(code,out int n);
        kills[code]=n+1;
        Kills++;
        chain=Time.time-lastKill<3 ? chain+1 : 1;
        lastKill=Time.time;
    }
    float safeUntil;
    Vector2 checkpoint;
    AudioSource music;
    Sprite chestArt;
    readonly Dictionary<string,AudioClip> sounds=new();
    static readonly string[] themes={"forest","dunes","snow"};

    AudioClip Clip(string id)
    {
        if(!sounds.TryGetValue(id,out var clip))sounds[id]=clip=Resources.Load<AudioClip>("BattleAudio/"+id);
        return clip;
    }
    void Theme(string id)
    {
        if(!music){
            music=gameObject.AddComponent<AudioSource>();
            music.playOnAwake=false;
            music.loop=true;
            music.volume=.17f;
            AudioListener.volume=PlayerPrefs.GetInt("mw.audioEnabled",1);
        }
        music.clip=Clip(id);
        music.Play();
    }
    public void Cue(string id)
    {
        var clip=Clip(id);
        if(clip)sound.PlayOneShot(clip,id=="hit"?.18f:.36f);
    }
    public void PauseMusic(bool paused)
    {
        if(paused)music.Pause(); else music.UnPause();
        Cue("tap");
    }

    // A tiny brass-bound chest rendered once per scene.
    SpriteRenderer Chest(float x)
    {
        if(!chestArt){
            string[] rows={
                "    ##########    ",
                "  ##ggyyyyyygg##  ",
                " #ygobbbbbbbbogy# ",
                "#gggowwwwwwwwoggg#",
                "#yggobbbbbbbboggy#",
                "#yggooooooooooggy#",
                "#ggggggyyyygggggg#",
                "#oooooygCCgyooooo#",
                "#ygwwwoCccCowwwgy#",
                "#ygbbbogCCgobbbgy#",
                "#ygwwwwoggowwwwgy#",
                "#ogbbbbbbbbbbbbgo#",
                "#gyggggggggggggyg#",
                " ################ "};
            var tex=new Texture2D(18,14,TextureFormat.RGBA32,false);
            tex.filterMode=FilterMode.Point;
            string palette=" #ogybwcC";
            string[] hex={"00000000","1B1337","8E4420","EDA333","FFF79F","662238","B93C28","0272D4","65FFFF"};
            Color[] colors=new Color[hex.Length];
            for(int i=0;i<hex.Length;i++)ColorUtility.TryParseHtmlString("#"+hex[i],out colors[i]);
            for(int j=0;j<14;j++)for(int i=0;i<18;i++)tex.SetPixel(i,13-j,colors[palette.IndexOf(rows[j][i])]);
            tex.Apply(false,true);
            chestArt=Sprite.Create(tex,new Rect(0,0,18,14),Vector2.one*.5f,13,0,SpriteMeshType.FullRect);
        }
        var chest=Mark(x,Ground-.1f,1,1,Color.white);
        chest.sprite=chestArt;
        return chest;
    }

    void Collect(float x)
    {
        checkpoint=new Vector2(x,Ground);
        Chests++;
        Fruit++;
        int restored=Mathf.Min(40,mana.Max-mana.Current);
        mana.Restore(restored);
        if(hp.Current<hp.Max)hp.Heal(Mathf.Min(hp.Max-hp.Current,hp.Max/4));
        Cue("chest");
        hud.Notify("Đã lưu điểm hồi sinh   •   +1 trái hồi máu");
    }

    public void UseFruit()
    {
        if(!Ready||Ended||Time.timeScale==0)return;
        if(Arena || Mine){hud.ToggleBag();return;}
        if(Fruit==0){hud.Notify("Mở rương để nhận trái hồi máu");return;}
        if(hp.Current==hp.Max){hud.Notify("Máu đã đầy");return;}
        Fruit--;
        hp.Heal(Mathf.Min(hp.Max-hp.Current,Mathf.CeilToInt(hp.Max*.35f)));
        Cue("fruit");
    }

    void Knockout()
    {
        if(!CanRevive){End(false);return;}
        choosing=true;
        Time.timeScale=0;
        music.Pause();
        hud.Refresh(hp,mana,Wave,Kills,total);
        hud.Revive(Revive,()=>End(false));
    }

    void Revive()
    {
        if(!choosing||Ended)return;
        choosing=false;
        revived=true;
        body.linearVelocity=Vector2.zero;
        body.position=new Vector2(Mathf.Clamp(checkpoint.x,Left+1,Right-1),Ground);
        hp.ResetForBattle(Data.pet.maxHp);
        mana.ResetForBattle(Data.pet.maxMana,Data.pet.regen);
        System.Array.Clear(next,0,next.Length);
        frozenUntil=0;
        motor.Freeze(0);
        safeUntil=Time.time+3;
        Time.timeScale=1;
        music.UnPause();
        Cue("revive");
        hud.Notify("Đã hồi sinh   •   Miễn sát thương 3 giây");
    }

    void NextMap()
    {
        Time.timeScale=1;
        int number=region+2;
        SceneLoader.Load("GamePlayMap"+number,"LoadingMap"+number+"Scene");
    }
}
