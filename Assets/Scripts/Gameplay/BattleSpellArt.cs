using UnityEngine;
using System.Collections;

public sealed partial class BattleSession
{
    Sprite spell, glow;
    // Build one reusable silhouette for the current biome, with a soft edge.
    Sprite CreateSpell(bool orb)
    {
        const int width=96, height=192;
        var tex=new Texture2D(width,height,TextureFormat.RGBA32,false);
        tex.wrapMode=TextureWrapMode.Clamp;
        var pixels=new Color32[width*height];
        for(int j=0;j<height;j++)
        for(int i=0;i<width;i++){
            float x=(i+.5f)/width*2-1, t=(j+.5f)/height;
            Color c;
            if(orb){
                float r=Mathf.Sqrt(x*x+Mathf.Pow(2*t-1,2));
                c=Color.white;
                c.a=Mathf.SmoothStep(1,0,r)*.6f+Mathf.Clamp01((.54f-r)*12)*.4f;
            }else if(region==1){
                // Sand ribbons widen towards the crown of the vortex.
                float u=x+.1f*Mathf.Sin(t*7);
                float radius=.18f+.68f*t;
                float phase=t*32+u*1.7f+u*u*1.1f;
                float band=Mathf.Pow(Mathf.Max(0,Mathf.Sin(phase)),3);
                c=Color.Lerp(new Color(.76f,.28f,.04f),new Color(1,.94f,.55f),band);
                c.a=Mathf.Clamp01((radius-Mathf.Abs(u))*14)*(.42f+.57f*band)*Mathf.Clamp01((1-t)*9);
            }else if(region==0){
                float u=x+.24f*Mathf.Sin(t*6);
                float radius=.69f*(1-t)+.18f*Mathf.Max(0,Mathf.Sin(t*18))*(1-t);
                float ridge=Mathf.Cos(19*u+9*t)*.1f;
                c=Color.Lerp(new Color(.23f,.09f,.07f),new Color(.83f,1,.18f),.22f+t*.5f-u*.6f+ridge);
                c.a=Mathf.Clamp01((radius-Mathf.Abs(u))*34);
            }else{
                float radius=Mathf.Min(.82f,.55f+t*1.3f)*(1-t*t);
                float u=x-.2f*t;
                float facet=u<-.24f*(1-t)?.94f:u<.14f*(1-t)?.65f:.19f;
                c=Color.Lerp(new Color(.05f,.25f,.84f),new Color(.68f,1,1),facet+t*.32f);
                if(radius-Mathf.Abs(u)<.06f)c=Color.white;
                c.a=Mathf.Clamp01((radius-Mathf.Abs(u))*28);
            }
            pixels[j*width+i]=c;
        }
        tex.SetPixels32(pixels);
        tex.Apply(false,true);
        return Sprite.Create(tex,new Rect(0,0,width,height),orb?Vector2.one*.5f:new Vector2(.5f,0),width,0,SpriteMeshType.FullRect);
    }

    public SpriteRenderer Orb(float x,float y,float width,float height,Color color)
    {
        if(!glow)glow=CreateSpell(true);
        var light=Mark(x,y,width,height*.5f,color);
        light.sprite=glow;
        return light;
    }

    public void Erupt(float x,float range,float height)
    {
        if(!spell)spell=CreateSpell(false);
        hud.Shake();
        bool wind=region==1;
        int count=wind?1:3;
        for(int i=-count;i<=count;i++){
            float u=(float)i/count;
            var shard=Mark(x+u*range*(wind?.55f:.74f),Ground-.56f,1,1,Color.white,-u*(wind?6:18));
            shard.sprite=spell;
            StartCoroutine(Rise(shard,range*(wind?1.12f:.32f),height*(1-.36f*Mathf.Abs(u)),u));
        }
    }

    IEnumerator Rise(SpriteRenderer shard,float w,float h,float offset)
    {
        for(float t=0;t<1;t+=Time.deltaTime/.49f){
            float size=Mathf.SmoothStep(0,1,t*5);
            float sway=region==1?Mathf.Sin(t*16+offset)*.14f:0;
            shard.transform.localScale=new Vector3(w*(1+sway),h*.5f*size,1);
            shard.color=new Color(1,1,1,Mathf.Clamp01((1-t)*2));
            yield return null;
        }
        Destroy(shard.gameObject);
    }
    void ReleaseArt()
    {
        if(spell){Destroy(spell.texture);Destroy(spell);}
        if(glow){Destroy(glow.texture);Destroy(glow);}
    }
}
