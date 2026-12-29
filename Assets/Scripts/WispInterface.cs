using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;

namespace WispGame
{
    public sealed class WispInterface : MonoBehaviour
    {
        WispBootstrap game;
        Font font;
        RectTransform frame;
        GameObject home,hud,pause,over,collection,utility;
        Text hudScore,hudStars,overScore,overBest,overStars,collectionBalance,homeBest,utilityTitle,utilityBody;
        Text[] itemNames=new Text[3],itemStates=new Text[3];
        Image[] itemCards=new Image[3],tabCards=new Image[3];
        WispPortrait[] items=new WispPortrait[3];
        WispPortrait hero,sleepy,result;
        RawImage homeArt;
        bool atelierLive;
        Image sleepArt,resultArt;
        int lastHudScore=-1,lastHudStars=-1;
        float scorePulse,starPulse;
        string activeTab="CHARACTERS";
        string[] categories={"CHARACTERS","TRAILS","WORLDS"};
        string[] labels={"Characters","Trails","Themes"};
        Color cream=new Color(1,.95f,.86f),navy=new Color(.075f,.17f,.23f),gold=new Color(1,.73f,.25f),blue=new Color(.10f,.36f,.52f),lavender=new Color(.73f,.86f,.86f);
        readonly Dictionary<string,Sprite> sprites=new Dictionary<string,Sprite>();
        Coroutine fade;
        Rect lastArea; int lastW,lastH;
        bool music=true;

        public void Initialize(WispBootstrap owner)
        {
            game=owner; font=Resources.Load<Font>("WispRounded"); if(!font)font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if(!FindObjectOfType<EventSystem>()) new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            var root=new GameObject("WISP Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            root.transform.SetParent(transform,false);
            var canvas=root.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=root.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(900,1600); scaler.matchWidthOrHeight=1;
            frame=RectAt(root.transform,"Safe portrait composition",0,0,1,1);
            FitSafe();
            home=Panel("Home");hud=Panel("Gameplay");pause=Panel("Pause");over=Panel("Game Over");collection=Panel("Collection");utility=Panel("Utility");
            BuildHome();BuildHud();BuildPause();BuildOver();BuildCollection();BuildUtility();
        }
        void Update()
        {
            if(Screen.safeArea!=lastArea||Screen.width!=lastW||Screen.height!=lastH) FitSafe();
            scorePulse=Mathf.MoveTowards(scorePulse,0,Time.unscaledDeltaTime*3.5f);
            starPulse=Mathf.MoveTowards(starPulse,0,Time.unscaledDeltaTime*3.5f);
            if(hudScore)hudScore.transform.localScale=Vector3.one*(1+.18f*Mathf.Sin(scorePulse*Mathf.PI));
            if(hudStars)hudStars.transform.localScale=Vector3.one*(1+.22f*Mathf.Sin(starPulse*Mathf.PI));
            float breath=1+.018f*Mathf.Sin(Time.unscaledTime*2.1f);
            if(sleepArt&&sleepArt.gameObject.activeInHierarchy)sleepArt.transform.localScale=new Vector3(1,breath,1);
            if(resultArt&&resultArt.gameObject.activeInHierarchy)resultArt.transform.localScale=new Vector3(1,breath,1);
        }
        void FitSafe()
        {
            lastArea=Screen.safeArea;lastW=Screen.width;lastH=Screen.height;
            if(lastW<=0||lastH<=0)return;
            float w=Mathf.Min(lastArea.width,lastArea.height*.56f),cx=lastArea.center.x;
            frame.anchorMin=new Vector2((cx-w/2)/lastW,lastArea.yMin/lastH);
            frame.anchorMax=new Vector2((cx+w/2)/lastW,lastArea.yMax/lastH);
            frame.offsetMin=frame.offsetMax=Vector2.zero;
        }
        RectTransform RectAt(Transform p,string n,float x,float y,float w,float h)
        {
            var go=new GameObject(n,typeof(RectTransform));go.transform.SetParent(p,false);
            var r=go.GetComponent<RectTransform>();r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);r.offsetMin=r.offsetMax=Vector2.zero;return r;
        }
        GameObject Panel(string n)
        {
            var r=RectAt(frame,n,0,0,1,1);r.gameObject.AddComponent<CanvasGroup>();r.gameObject.SetActive(false);return r.gameObject;
        }
        Text Label(Transform p,string value,int size,Color color,float x,float y,float w,float h,bool shadow=false)
        {
            var r=RectAt(p,value,x,y,w,h);var t=r.gameObject.AddComponent<Text>();t.font=font;t.text=value;t.fontSize=size;t.fontStyle=FontStyle.Normal;t.alignment=TextAnchor.MiddleCenter;t.color=color;
            t.resizeTextForBestFit=true;t.resizeTextMinSize=15;t.resizeTextMaxSize=size;t.raycastTarget=false;
            if(shadow){var sh=t.gameObject.AddComponent<Shadow>();sh.effectColor=new Color(.12f,.10f,.33f,.55f);sh.effectDistance=new Vector2(0,-3);}
            return t;
        }
        Sprite Surface(string style)
        {
            if(sprites.TryGetValue(style,out var s))return s;
            const int n=128;var tex=new Texture2D(n,n,TextureFormat.RGBA32,false);tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Bilinear;
            Color top=Color.white,bottom=new Color(.75f,.73f,.87f);
            float radius=30;
            if(style=="gold"){top=new Color(1,.91f,.40f);bottom=new Color(1,.51f,.08f);}
            if(style=="blue"){top=new Color(.46f,.72f,1);bottom=new Color(.12f,.29f,.88f);}
            if(style=="glass"){top=new Color(.19f,.22f,.49f,.82f);bottom=new Color(.14f,.12f,.32f,.88f);}
            if(style=="card"){top=new Color(1,.97f,1);bottom=new Color(.70f,.66f,.91f);}
            if(style=="selected"){top=new Color(1,.95f,.66f);bottom=new Color(.95f,.69f,.30f);}
            for(int y=0;y<n;y++)for(int x=0;x<n;x++)
            {
                float dx=Mathf.Max(Mathf.Abs(x-63.5f)-(63.5f-radius),0),dy=Mathf.Max(Mathf.Abs(y-63.5f)-(63.5f-radius),0);
                float d=radius-Mathf.Sqrt(dx*dx+dy*dy);
                Color c=Color.Lerp(bottom,top,y/127f);
                if(d<2.5f&&d>0)c=Color.Lerp(c,Color.white,.26f);
                if(y<8)c=Color.Lerp(c,new Color(.31f,.17f,.24f,c.a),.21f);
                c.a*=Mathf.Clamp01(d+.5f);tex.SetPixel(x,y,c);
            }
            tex.Apply();s=Sprite.Create(tex,new Rect(0,0,n,n),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(34,34,34,34));sprites[style]=s;return s;
        }
        Image Plate(Transform p,string name,string style,float x,float y,float w,float h,bool shadow=true)
        {
            var r=RectAt(p,name,x,y,w,h);var im=r.gameObject.AddComponent<Image>();im.sprite=Surface(style);im.type=Image.Type.Sliced;im.pixelsPerUnitMultiplier=.65f;im.raycastTarget=false;
            if(shadow){var sh=im.gameObject.AddComponent<Shadow>();sh.effectColor=new Color(.13f,.10f,.27f,.33f);sh.effectDistance=new Vector2(0,-8);}
            return im;
        }
        Button Action(Transform p,string title,string style,float x,float y,float w,float h,UnityAction action,int size=42,string icon=null)
        {
            var im=Plate(p,title,style,x,y,w,h);im.raycastTarget=true;
            Skin(im,style=="gold"?"PlayPill":style=="blue"?"BluePill":style=="card"?"CreamPill":"HudChip",style);
            var b=im.gameObject.AddComponent<Button>();b.targetGraphic=im;b.transition=Selectable.Transition.None;b.onClick.AddListener(action);
            im.gameObject.AddComponent<WispPress>();
            Color ink=style=="gold"||style=="selected"?new Color(.35f,.17f,.055f):style=="blue"||style=="glass"?cream:navy;
            if(icon!=null) Icon(im.transform,icon,ink,.09f,.20f,.20f,.60f);
            if(!string.IsNullOrEmpty(title))Label(im.transform,title,size,ink,icon==null?.04f:.25f,.08f,icon==null?.92f:.70f,.84f);
            return b;
        }
        void Icon(Transform p,string kind,Color col,float x,float y,float w,float h)
        {
            var r=RectAt(p,kind,x,y,w,h);var im=r.gameObject.AddComponent<Image>();im.sprite=IconSprite(kind);im.color=col;im.preserveAspect=true;im.raycastTarget=false;
        }
        Sprite IconSprite(string kind)
        {
            string key="icon-"+kind;if(sprites.TryGetValue(key,out var s))return s;
            const int n=96;var t=new Texture2D(n,n,TextureFormat.RGBA32,false);t.filterMode=FilterMode.Bilinear;t.wrapMode=TextureWrapMode.Clamp;
            for(int y=0;y<n;y++)for(int x=0;x<n;x++)
            {
                float u=(x+.5f)/n*2-1,v=(y+.5f)/n*2-1,r=Mathf.Sqrt(u*u+v*v);bool on=false;
                switch(kind)
                {
                    case "star": float a=Mathf.Atan2(v,u)-Mathf.PI/2;float f=Mathf.Abs(Mathf.Repeat(a+Mathf.PI/5,2*Mathf.PI/5)-Mathf.PI/5);on=r<Mathf.Lerp(.91f,.43f,f/(Mathf.PI/5));break;
                    case "play": on=u>-.57f&&u<.65f&&Mathf.Abs(v)<(.65f-u)*.68f;break;
                    case "pause":on=Mathf.Abs(v)<.66f&&Mathf.Abs(u)>.13f&&Mathf.Abs(u)<.42f;break;
                    case "home":on=(Mathf.Abs(u)<.49f&&v<.15f&&v>-.63f&&!(Mathf.Abs(u)<.15f&&v<-.22f))||(v>.02f&&v<.72f-Mathf.Abs(u));break;
                    case "back":on=Mathf.Abs(Mathf.Abs(v)+u-.14f)<.15f&&Mathf.Abs(v)<.65f&&u<.35f;break;
                    case "retry":on=(r>.46f&&r<.72f&&!(u>.25f&&v>.35f))||(u>.12f&&u<.76f&&v>.35f&&v<.85f-Mathf.Abs(u-.43f));break;
                    case "chart":on=v>-.65f&&((u>-.65f&&u<-.30f&&v<.12f)||(u>-.17f&&u<.17f&&v<.66f)||(u>.30f&&u<.65f&&v<.35f));break;
                    case "gift":on=(Mathf.Abs(u)<.64f&&v>-.62f&&v<.25f&&Mathf.Abs(u)>.07f)||(Mathf.Abs(u)<.75f&&v>.31f&&v<.51f)||(Mathf.Abs(v-.64f)<.10f&&Mathf.Abs(u)<.48f);break;
                    case "gear":on=r>.30f&&r<.65f+.13f*Mathf.Cos(Mathf.Atan2(v,u)*8);break;
                    case "lock":on=(Mathf.Abs(u)<.56f&&v>-.67f&&v<.13f)||(r>.34f&&r<.55f&&v>=0);break;
                    case "check":on=(u<.03f&&Mathf.Abs(v+u+.33f)<.14f)||(u>-.12f&&Mathf.Abs(v-u+.22f)<.14f&&u<.67f);break;
                    default:on=(Mathf.Abs(u)<.56f&&v>-.60f&&v<.15f)||(v>.02f&&v<.64f&&Mathf.Abs(u)<.72f*(1-v));break;
                }
                t.SetPixel(x,y,new Color(1,1,1,on?1:0));
            }
            t.Apply();s=Sprite.Create(t,new Rect(0,0,n,n),new Vector2(.5f,.5f));sprites[key]=s;return s;
        }
        void RoundAction(Transform p,string title,string icon,float x,float y,float w,float h,UnityAction callback)
        {
            var b=Action(p,"","glass",x,y,w,h,callback);Skin(b.GetComponent<Image>(),"NavMedallion","glass");Icon(b.transform,icon,cream,.23f,.22f,.54f,.56f);
            if(title!="")Label(p,title,28,cream,x-.035f,y-.046f,w+.07f,.04f,true);
        }
        WispPortrait Portrait(Transform p,string label,float x,float y,float w,float h,int id,bool sleep,bool island,bool heroOnly=false)
        {
            var rect=RectAt(p,label,x,y,w,h);var im=rect.gameObject.AddComponent<RawImage>();im.raycastTarget=false;
            var preview=rect.gameObject.AddComponent<WispPortrait>();preview.Configure(im,id,sleep,island,heroOnly);return preview;
        }
        Sprite AuthoredSprite(string asset)
        {
            if(sprites.TryGetValue(asset,out var sprite))return sprite;
            var texture=Resources.Load<Texture2D>("Art/"+asset);
            if(!texture)return null;
            sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f));
            sprites[asset]=sprite;return sprite;
        }
        void Skin(Image im,string asset,string fallback)
        {
            string newAsset=asset=="PlayPill"?"AtelierPlay":asset=="BluePill"?"AtelierBlue":asset=="CreamPill"?"AtelierCream":asset=="NavMedallion"?"AtelierNav":asset=="HudChip"?"AtelierChip":asset=="PausePanel"?"AtelierCard":asset=="CollectionTile"?"AtelierTile":asset=="SelectedTile"?"AtelierSelected":asset;
            var art=AuthoredSprite(newAsset);if(!art)art=AuthoredSprite(asset);
            im.sprite=art?art:Surface(fallback);im.type=art?Image.Type.Simple:Image.Type.Sliced;
        }
        Image Artwork(Transform p,string asset,float x,float y,float w,float h)
        {
            var im=RectAt(p,asset,x,y,w,h).gameObject.AddComponent<Image>();
            im.sprite=AuthoredSprite(asset);im.preserveAspect=true;im.raycastTarget=false;return im;
        }
        void Matte(Transform p,Color c)
        {
            var im=RectAt(p,"Stage matte",-3,-.4f,7,1.8f).gameObject.AddComponent<Image>();
            im.color=c;im.raycastTarget=false;
        }
        void Star(Transform p,float x,float y,float w,float h)
        {
            if(AuthoredSprite("GoldStarIcon"))Artwork(p,"GoldStarIcon",x,y,w,h);
            else Icon(p,"star",gold,x,y,w,h);
        }
        void Evening(Transform p)
        {
            Matte(p,new Color(.10f,.075f,.25f));
            var texture=Resources.Load<Texture2D>("Art/AtelierEvening") ?? Resources.Load<Texture2D>("Art/SunsetGarden");
            if(texture)
            {
                var im=RectAt(p,"Evening garden",-.025f,-.04f,1.05f,1.08f).gameObject.AddComponent<RawImage>();
                im.texture=texture;im.raycastTarget=false;
            }
            var shade=RectAt(p,"Evening contrast",0,0,1,1).gameObject.AddComponent<Image>();
            shade.color=new Color(.095f,.06f,.22f,.42f);shade.raycastTarget=false;
        }
        void CollectionBackdrop(Transform p)
        {
            Matte(p,new Color(.035f,.10f,.17f));
            var t=new Texture2D(96,144,TextureFormat.RGBA32,false);t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;
            for(int y=0;y<t.height;y++)for(int x=0;x<t.width;x++)
            {
                float u=x/95f,v=y/143f;float glow=Mathf.Exp(-5*(u-.5f)*(u-.5f)-10*(v-.62f)*(v-.62f));
                t.SetPixel(x,y,Color.Lerp(new Color(.035f,.10f,.17f),new Color(.19f,.39f,.46f),glow));
            }
            t.Apply();var im=RectAt(p,"Collector cabinet backdrop",0,0,1,1).gameObject.AddComponent<RawImage>();im.texture=t;im.raycastTarget=false;
        }
        string SleepAsset => WispProgression.SelectedCharacter==1?"AtelierSleepMint":WispProgression.SelectedCharacter==2?"AtelierSleepPip":"AtelierSleepWisp";
        void HomeMedallion(Transform p,string title,string icon,float x,float y,float w,float h,UnityAction action)
        {
            var b=Action(p,"","glass",x,y,w,h,action);
            var im=b.GetComponent<Image>();Skin(im,"NavMedallion","glass");im.preserveAspect=true;
            Icon(b.transform,icon,cream,.28f,.28f,.44f,.44f);
            if(title!="")Label(p,title,36,cream,x-.055f,y-.041f,w+.11f,.042f,true);
        }
        void BuildHome()
        {
            var p=home.transform;
            var matte=RectAt(p,"Portrait stage matte",-3,-.4f,7,1.8f).gameObject.AddComponent<Image>();
            matte.color=new Color(.075f,.18f,.38f);matte.raycastTarget=false;
            var texture=Resources.Load<Texture2D>("Art/AtelierGarden");
            atelierLive=texture&&Resources.Load<GameObject>("Art/WispV3");
            if(!atelierLive)texture=Resources.Load<Texture2D>("Art/AtelierHome") ?? Resources.Load<Texture2D>("Art/HomeGarden");
            if(texture)
            {
                homeArt=RectAt(p,"Original rendered Toy Universe",-0.025f,-.04f,1.05f,1.08f).gameObject.AddComponent<RawImage>();
                homeArt.texture=texture;homeArt.raycastTarget=false;
                if(atelierLive)hero=Portrait(p,"Live Atelier mascot",.23f,.405f,.54f,.275f,WispProgression.SelectedCharacter,false,false,true);
            }
            else hero=Portrait(p,"Fallback hero bird",-.045f,.24f,1.09f,.45f,WispProgression.SelectedCharacter,false,true);
            // Soft foreground fade keeps navigation readable on every home skin.
            if(homeArt)
            {
                var fadeTexture=new Texture2D(2,64,TextureFormat.RGBA32,false);
                fadeTexture.wrapMode=TextureWrapMode.Clamp;fadeTexture.filterMode=FilterMode.Bilinear;
                for(int y=0;y<64;y++)for(int x=0;x<2;x++)fadeTexture.SetPixel(x,y,new Color(.025f,.078f,.13f,.89f*Mathf.Pow(1-y/63f,1.55f)));
                fadeTexture.Apply();
                var fadeImage=RectAt(p,"Footer contrast fade",-0.025f,-.04f,1.05f,.32f).gameObject.AddComponent<RawImage>();
                fadeImage.texture=fadeTexture;fadeImage.raycastTarget=false;
            }
            HomeMedallion(p,"","gear",.825f,.899f,.15f,.078f,()=>OpenUtility("Settings"));
            var logo=AuthoredSprite("AtelierLogo") ?? AuthoredSprite("WispLogo");
            if(logo)
            {
                var im=RectAt(p,"Beveled WISP wordmark",.075f,.753f,.85f,.213f).gameObject.AddComponent<Image>();
                im.sprite=logo;im.preserveAspect=true;im.raycastTarget=false;
                var shadow=im.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(.08f,.10f,.30f,.38f);shadow.effectDistance=new Vector2(0,-5);
            }
            else Label(p,"WISP",154,cream,.08f,.73f,.84f,.14f,true);
            Label(p,"Fly · Collect · Explore",40,cream,.10f,.718f,.80f,.049f,true);
            var play=Action(p,"Play","gold",.19f,.182f,.62f,.112f,game.StartRun,70,"play");
            Skin(play.GetComponent<Image>(),"PlayPill","gold");
            HomeMedallion(p,"Collection","star",.10f,.081f,.19f,.095f,game.OpenCollection);
            HomeMedallion(p,"High Score","chart",.405f,.081f,.19f,.095f,()=>OpenUtility("High Score"));
            HomeMedallion(p,"Rewards","gift",.71f,.081f,.19f,.095f,()=>OpenUtility("Rewards"));
            homeBest=Label(p,"",27,cream,.27f,.005f,.46f,.034f,true);
        }
        void BuildHud()
        {
            var p=hud.transform;var chip=Plate(p,"Star counter","glass",.025f,.91f,.30f,.074f,false);
            Skin(chip,"HudChip","glass");Star(chip.transform,.06f,.10f,.32f,.80f);
            hudStars=Label(chip.transform,"0",53,cream,.37f,.06f,.61f,.88f,true);
            hudScore=Label(p,"0",82,cream,.37f,.905f,.26f,.085f,true);
            RoundAction(p,"","pause",.84f,.91f,.13f,.074f,game.Pause);
        }
        void BuildPause()
        {
            var p=pause.transform;var shade=RectAt(p,"Dim scrim",-1.5f,-.25f,4,1.5f).gameObject.AddComponent<Image>();shade.color=new Color(.06f,.08f,.24f,.70f);
            var card=Plate(p,"Molded pause card","card",.07f,.245f,.86f,.49f);Skin(card,"PausePanel","card");
            if(AuthoredSprite("AtelierSleepWisp"))sleepArt=Artwork(p,"AtelierSleepWisp",.25f,.60f,.50f,.25f);
            else sleepy=Portrait(p,"Sleeping Wisp",.27f,.60f,.46f,.23f,WispProgression.SelectedCharacter,true,false);
            Label(p,"Paused",76,navy,.12f,.548f,.76f,.095f);
            Action(p,"Resume","gold",.16f,.445f,.68f,.095f,game.Resume,48,"play");
            Action(p,"Restart","blue",.16f,.35f,.68f,.085f,game.Retry,43,"retry");
            Action(p,"Home","card",.23f,.275f,.54f,.073f,game.Home,38,"home");
        }
        void BuildOver()
        {
            var p=over.transform;Evening(p);
            Label(p,"Game Over",77,cream,.075f,.845f,.85f,.095f,true);
            var card=Plate(p,"Flight result","glass",.085f,.36f,.83f,.42f);
            Skin(card,"CollectionTile","glass");
            if(AuthoredSprite("AtelierSleepWisp"))resultArt=Artwork(p,"AtelierSleepWisp",.14f,.52f,.48f,.25f);
            else result=Portrait(p,"Wisp resting",.12f,.52f,.50f,.25f,WispProgression.SelectedCharacter,true,false);
            Label(p,"Score",37,cream,.55f,.665f,.33f,.045f,true);
            overScore=Label(p,"0",108,cream,.51f,.56f,.40f,.11f,true);
            overBest=Label(p,"",34,gold,.51f,.507f,.40f,.06f,true);
            var reward=Plate(p,"Stars collected","glass",.23f,.392f,.54f,.102f,false);Skin(reward,"HudChip","glass");
            Star(reward.transform,.07f,.13f,.25f,.74f);
            Label(reward.transform,"Stars collected",33,cream,.30f,.46f,.65f,.40f);
            overStars=Label(reward.transform,"0",51,cream,.30f,.04f,.65f,.45f);
            Action(p,"Try Again","gold",.14f,.235f,.72f,.105f,game.Retry,53,"retry");
            Action(p,"Home","card",.25f,.125f,.50f,.083f,game.Home,42,"home");
        }
        void BuildCollection()
        {
            var p=collection.transform;CollectionBackdrop(p);
            RoundAction(p,"","back",.025f,.91f,.13f,.073f,game.Home);
            Label(p,"Collection",64,cream,.20f,.91f,.57f,.075f,true);
            var bank=Plate(p,"Star balance","glass",.77f,.92f,.22f,.062f,false);Skin(bank,"HudChip","glass");
            Star(bank.transform,.06f,.12f,.32f,.76f);collectionBalance=Label(bank.transform,"0",35,cream,.39f,.06f,.58f,.88f,true);
            for(int i=0;i<3;i++)
            {
                int id=i;float x=.025f+i*.325f;
                itemCards[i]=Plate(p,"Cosmetic card","glass",x,.31f,.30f,.40f);
                Skin(itemCards[i],"CollectionTile","glass");
                items[i]=Portrait(itemCards[i].transform,"Live 3D preview",.04f,.29f,.92f,.65f,i,false,false);
                itemNames[i]=Label(itemCards[i].transform,"",35,cream,.06f,.18f,.88f,.145f);
                itemStates[i]=Label(itemCards[i].transform,"",27,gold,.06f,.04f,.88f,.13f);
                var button=itemCards[i].gameObject.AddComponent<Button>();itemCards[i].raycastTarget=true;button.targetGraphic=itemCards[i];button.transition=Selectable.Transition.None;button.onClick.AddListener(()=>CollectionItem(id));itemCards[i].gameObject.AddComponent<WispPress>();
                var tab=Action(p,labels[i],"glass",x,.75f,.30f,.075f,()=>CollectionTab(categories[id]),32);
                tabCards[i]=tab.GetComponent<Image>();
            }
            Label(p,"Tap to unlock or equip",34,cream,.04f,.22f,.92f,.06f,true);
            Label(p,"Lifetime stars unlock collectibles.",27,lavender,.06f,.16f,.88f,.06f);
        }
        void BuildUtility()
        {
            var p=utility.transform;var shade=RectAt(p,"Dim scrim",-1.5f,-.25f,4,1.5f).gameObject.AddComponent<Image>();shade.color=new Color(.05f,.08f,.24f,.72f);
            Skin(Plate(p,"Utility card","card",.09f,.28f,.82f,.44f),"PausePanel","card");
            utilityTitle=Label(p,"",63,navy,.12f,.60f,.76f,.10f);
            utilityBody=Label(p,"",36,navy,.15f,.495f,.70f,.10f);
            Action(p,"Done","gold",.22f,.315f,.56f,.09f,()=>utility.SetActive(false),40);
            var toggle=Action(p,"Toggle music","blue",.22f,.405f,.56f,.075f,()=>{music=!music;if(WispFeedback.Instance)WispFeedback.Instance.SetMusic(music);utilityBody.text=music?"Music: On":"Music: Off";},34);
            settingsToggle=toggle.gameObject;
        }
        GameObject settingsToggle;
        void OpenUtility(string title)
        {
            utility.SetActive(true);utility.transform.SetAsLastSibling();utilityTitle.text=title;settingsToggle.SetActive(title=="Settings");
            utilityBody.text=title=="Settings"?(music?"Music: On":"Music: Off"):title=="High Score"?game.Best.ToString():"Lifetime stars: "+game.TotalStars+"\nUnlock cosmetics in Collection.";
        }
        void CollectionItem(int i)
        {
            if(WispProgression.Owned(activeTab,i)||game.UnlockCosmetic(activeTab,i)) game.SelectCosmetic(activeTab,i);
            Refresh();
        }
        void CollectionTab(string tab)
        {
            activeTab=tab;
            for(int i=0;i<3;i++)items[i].SetContent(tab,i,false,false);
            Refresh();
        }
        public void Show(WispBootstrap.Mode mode)
        {
            if(fade!=null)StopCoroutine(fade);
            foreach(var p in new[]{home,hud,pause,over,collection,utility})p.SetActive(false);
            GameObject target=mode==WispBootstrap.Mode.Home?home:mode==WispBootstrap.Mode.Playing?hud:mode==WispBootstrap.Mode.Paused?pause:mode==WispBootstrap.Mode.GameOver?over:collection;
            target.SetActive(true);fade=StartCoroutine(Fade(target.GetComponent<CanvasGroup>()));
            if(mode==WispBootstrap.Mode.Home)
            {
                if(hero)hero.SetContent("CHARACTERS",WispProgression.SelectedCharacter,false,!atelierLive);
                if(homeArt&&!atelierLive&&!Resources.Load<Texture2D>("Art/AtelierHome"))
                {
                    var art=Resources.Load<Texture2D>("Art/"+(WispProgression.SelectedCharacter==1?"HomeGardenMint":WispProgression.SelectedCharacter==2?"HomeGardenPip":"HomeGarden"));
                    if(art)homeArt.texture=art;
                }
            }
            if(mode==WispBootstrap.Mode.Paused)
            {if(sleepy)sleepy.SetContent("CHARACTERS",WispProgression.SelectedCharacter,true,false);if(sleepArt)sleepArt.sprite=AuthoredSprite(SleepAsset);}
            if(mode==WispBootstrap.Mode.GameOver)
            {if(result)result.SetContent("CHARACTERS",WispProgression.SelectedCharacter,true,true);if(resultArt)resultArt.sprite=AuthoredSprite(SleepAsset);overScore.text=game.Score.ToString();overBest.text=game.NewBest?"New Best!":"Best "+game.Best;overStars.text=game.RunStars.ToString();}
            Refresh();
        }
        IEnumerator Fade(CanvasGroup group)
        {
            group.alpha=0;float t=0;while(t<.19f){t+=Time.unscaledDeltaTime;group.alpha=Mathf.SmoothStep(0,1,t/.19f);yield return null;}group.alpha=1;
        }
        public void Refresh()
        {
            if(hudScore){if(lastHudScore>=0&&lastHudScore<game.Score)scorePulse=1;lastHudScore=game.Score;hudScore.text=game.Score.ToString();}
            if(hudStars){if(lastHudStars>=0&&lastHudStars<game.RunStars)starPulse=1;lastHudStars=game.RunStars;hudStars.text=game.RunStars.ToString();}
            if(homeBest)homeBest.text="Best "+game.Best;
            if(collectionBalance)collectionBalance.text=game.TotalStars.ToString();
            int selected=activeTab=="CHARACTERS"?WispProgression.SelectedCharacter:activeTab=="TRAILS"?WispProgression.SelectedTrail:WispProgression.SelectedWorld;
            for(int i=0;i<3;i++)
            {
                if(!itemStates[i])continue;
                bool owned=WispProgression.Owned(activeTab,i);int cost=WispProgression.Cost(activeTab,i);
                itemNames[i].text=WispProgression.ItemName(activeTab,i);
                itemStates[i].text=i==selected?"Equipped":owned?"Equip":game.TotalStars>=cost?"Unlock":"Need "+cost+" stars";
                Skin(itemCards[i],i==selected?"SelectedTile":"CollectionTile",i==selected?"selected":"glass");
                itemNames[i].color=i==selected?navy:cream;itemStates[i].color=i==selected?navy:gold;
                Skin(tabCards[i],categories[i]==activeTab?"BluePill":"HudChip",categories[i]==activeTab?"blue":"glass");
            }
        }
    }
    public sealed class WispPress:MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IPointerExitHandler
    {
        Vector3 target=Vector3.one;
        public void OnPointerDown(PointerEventData e){target=Vector3.one*.94f;}
        public void OnPointerUp(PointerEventData e){target=Vector3.one;}
        public void OnPointerExit(PointerEventData e){target=Vector3.one;}
        void OnDisable(){target=Vector3.one;transform.localScale=Vector3.one;}
        void Update(){transform.localScale=Vector3.Lerp(transform.localScale,target,1-Mathf.Exp(-Time.unscaledDeltaTime*24));}
    }
}
