using UnityEngine;
using UnityEngine.UI;

namespace WispGame
{
    // A self-contained 3D preview; cameras render only when their UI is visible.
    public sealed class WispPortrait:MonoBehaviour
    {
        static int next;
        RawImage image;
        Camera cam;
        RenderTexture texture;
        Transform stage,model;
        string category;
        int index=-1;
        bool sleep,island,homeHero;
        float nextFrame;
        int slot;
        public void Configure(RawImage target,int id,bool sleepy,bool onIsland,bool heroOnly=false)
        {
            image=target;homeHero=heroOnly;slot=++next;
            var g=new GameObject("WISP preview stage "+slot);
            stage=g.transform;stage.position=new Vector3(100+slot*12,0,0);
            var c=new GameObject("Preview camera");c.transform.SetParent(stage,false);c.transform.localPosition=new Vector3(0,0,-8);
            cam=c.AddComponent<Camera>();cam.enabled=false;cam.orthographic=true;cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=Color.clear;cam.nearClipPlane=.1f;cam.farClipPlane=15;cam.cullingMask=1<<30;cam.allowHDR=false;cam.allowMSAA=false;
            SetContent("CHARACTERS",id,sleepy,onIsland);
        }
        public void SetContent(string type,int id,bool sleepy,bool onIsland)
        {
            if(!stage)return;
            if(type==category&&id==index&&sleep==sleepy&&island==onIsland)return;
            category=type;index=id;sleep=sleepy;island=onIsland;
            if(model){model.gameObject.SetActive(false);Destroy(model.gameObject);}
            model=new GameObject("Preview model").transform;model.SetParent(stage,false);
            if(type=="CHARACTERS")
            {
                var bird=WispToyArt.Bird(model,id,sleepy);
                bird.localPosition=new Vector3(0,onIsland?.36f:0,0);
                if(onIsland)
                {
                    WispToyArt.Island(model,new Vector3(0,-.45f,.15f),new Vector3(2.75f,1.25f,1.5f),WispToyArt.Clay(new Color(.66f,.38f,.29f)),WispToyArt.Clay(new Color(.47f,.73f,.21f)));
                }
                else if(!sleepy&&!homeHero)
                {
                    if(!WispCourseArt.Create(model,"CollectionPlinth",new Vector3(0,-.84f,.08f),new Vector3(1.62f,.23f,1.15f),0))
                        WispToyArt.Blob(model,"Display plinth",new Vector3(0,-.78f,.08f),new Vector3(1.55f,.19f,1.1f),WispToyArt.Gold);
                }
            }
            else if(type=="TRAILS")
            {
                Color tint=id==0?new Color(.28f,.81f,1):id==1?WispToyArt.Gold:new Color(1,.39f,.72f);
                for(int i=0;i<12;i++)
                {
                    float t=i/11f;var p=new Vector3(-.82f+t*1.55f,-.58f+t*t*1.3f,0);float size=.08f+t*.21f;
                    WispToyArt.Blob(model,"Trail bead",p,new Vector3(size,size,size),Color.Lerp(tint,Color.white,t*.45f));
                }
                WispToyArt.MeshPart(model,"Trail star",WispToyArt.Star,new Vector3(.69f,.65f,-.08f),Vector3.one*.65f,WispToyArt.Clay(tint));
            }
            else
            {
                Color g=id==0?new Color(.49f,.76f,.27f):id==1?new Color(.32f,.48f,.76f):new Color(.93f,.42f,.68f);
                var garden=WispCourseArt.Create(model,"CourseWindmill",new Vector3(0,0,0),new Vector3(1.78f,1.95f,1.2f),id);
                if(!garden){garden=WispToyArt.Island(model,new Vector3(0,.25f,0),new Vector3(1.8f,1.2f,1.4f),WispToyArt.Clay(Color.Lerp(g,new Color(.57f,.35f,.30f),.5f)),WispToyArt.Clay(g));WispToyArt.Windmill(garden);}
            }
            foreach(var tr in model.GetComponentsInChildren<Transform>(true))tr.gameObject.layer=30;
            nextFrame=0;
        }
        void LateUpdate()
        {
            if(!cam||!image||!model)return;
            var rt=image.rectTransform.rect;
            if(rt.width<1||rt.height<1)return;
            float aspect=Mathf.Clamp(rt.width/rt.height,.35f,3f);
            int h=homeHero?768:384;int w=Mathf.Clamp(Mathf.RoundToInt(h*aspect),128,1024);
            if(!texture||texture.width!=w)
            {
                if(texture){cam.targetTexture=null;texture.Release();Destroy(texture);}
                texture=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32){name="WISP live cosmetic portrait",antiAliasing=1};
                texture.Create();cam.targetTexture=texture;image.texture=texture;cam.aspect=aspect;nextFrame=0;
            }
            if(Time.unscaledTime<nextFrame)return;
            nextFrame=Time.unscaledTime+(homeHero?.033f:.05f);
            cam.orthographicSize=Mathf.Max(homeHero?.95f:island?1.65f:1.10f,(island?1.56f:.88f)/aspect);
            cam.transform.localPosition=new Vector3(0,island?-.13f:.04f,-8);
            model.localRotation=Quaternion.Euler(0,Mathf.Sin(Time.unscaledTime*1.05f+slot)*(homeHero?4:7),0);
            if(homeHero)model.localScale=new Vector3(1,1+.012f*Mathf.Sin(Time.unscaledTime*2.2f),1);
            cam.Render();
        }
        void OnDestroy()
        {
            if(cam)cam.targetTexture=null;
            if(texture){texture.Release();Destroy(texture);}
            if(stage)Destroy(stage.gameObject);
        }
    }
}
