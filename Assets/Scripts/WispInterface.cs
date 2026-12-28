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
        string activeTab="CHARACTERS";
        string[] categories={"CHARACTERS","TRAILS","WORLDS"};
        string[] labels={"Characters","Trails","Themes"};
        Color cream=new Color(1,.95f,.88f),navy=new Color(.17f,.15f,.36f),gold=new Color(1,.70f,.15f),blue=new Color(.20f,.45f,.98f),lavender=new Color(.82f,.80f,.98f);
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
        void Update(){if(Screen.safeArea!=lastArea||Screen.width!=lastW||Screen.height!=lastH) FitSafe();}
        void FitSafe()
        {
            lastArea=Screen.safeArea;lastW=Screen.width;lastH=Screen.height;
            if(lastW<=0||lastH<=0)return;
            float w=Mathf.Min(lastArea.width,lastArea.height*.70f),cx=lastArea.center.x;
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
            var b=Action(p,"","glass",x,y,w,h,callback);Icon(b.transform,icon,cream,.23f,.22f,.54f,.56f);
            if(title!="")Label(p,title,28,cream,x-.035f,y-.046f,w+.07f,.04f,true);
        }
        WispPortrait Portrait(Transform p,string label,float x,float y,float w,float h,int id,bool sleep,bool island)
        {
            var rect=RectAt(p,label,x,y,w,h);var im=rect.gameObject.AddComponent<RawImage>();im.raycastTarget=false;
            var preview=rect.gameObject.AddComponent<WispPortrait>();preview.Configure(im,id,sleep,island);return preview;
        }
        void BuildHome()
        {
            var p=home.transform;
            RoundAction(p,"","gear",.84f,.90f,.13f,.073f,()=>OpenUtility("Settings"));
            Icon(p,"star",gold,.44f,.86f,.12f,.074f);
            Label(p,"WISP",154,cream,.08f,.73f,.84f,.14f,true);
            Label(p,"Fly · Collect · Explore",35,cream,.08f,.69f,.84f,.055f,true);
            hero=Portrait(p,"Hero bird on grassy island",-.045f,.24f,1.09f,.45f,WispProgression.SelectedCharacter,false,true);
            Action(p,"Play","gold",.20f,.19f,.60f,.103f,game.StartRun,60,"play");
            RoundAction(p,"Collection","star",.12f,.085f,.16f,.082f,game.OpenCollection);
            RoundAction(p,"High Score","chart",.42f,.085f,.16f,.082f,()=>OpenUtility("High Score"));
            RoundAction(p,"Rewards","gift",.72f,.085f,.16f,.082f,()=>OpenUtility("Rewards"));
            homeBest=Label(p,"",23,cream,.27f,.001f,.46f,.036f,true);
        }
        void BuildHud()
        {
            var p=hud.transform;var chip=Plate(p,"Star counter","glass",.025f,.91f,.30f,.074f,false);
            Icon(chip.transform,"star",gold,.06f,.10f,.32f,.80f);
            hudStars=Label(chip.transform,"0",53,cream,.37f,.06f,.61f,.88f,true);
            hudScore=Label(p,"0",60,cream,.37f,.91f,.26f,.075f,true);
            RoundAction(p,"","pause",.84f,.91f,.13f,.074f,game.Pause);
        }
        void BuildPause()
        {
            var p=pause.transform;var shade=RectAt(p,"Dim scrim",-1.5f,-.25f,4,1.5f).gameObject.AddComponent<Image>();shade.color=new Color(.06f,.08f,.24f,.72f);
            Plate(p,"Lavender pause card","card",.09f,.26f,.82f,.43f);
            sleepy=Portrait(p,"Sleeping Wisp",.27f,.60f,.46f,.23f,WispProgression.SelectedCharacter,true,false);
            Label(p,"Paused",64,navy,.12f,.57f,.76f,.10f);
            Action(p,"Resume","gold",.17f,.47f,.66f,.085f,game.Resume,41,"play");
            Action(p,"Restart","blue",.17f,.37f,.66f,.085f,game.Retry,41,"retry");
            Action(p,"Home","card",.23f,.285f,.54f,.073f,game.Home,38,"home");
        }
        void BuildOver()
        {
            var p=over.transform;
            Label(p,"Game Over",70,cream,.07f,.86f,.86f,.10f,true);
            result=Portrait(p,"Wisp resting on island",-.05f,.41f,.72f,.40f,WispProgression.SelectedCharacter,true,true);
            Label(p,"Score",35,cream,.57f,.72f,.39f,.055f,true);
            overScore=Label(p,"0",100,cream,.52f,.61f,.44f,.115f,true);
            overBest=Label(p,"",32,gold,.52f,.56f,.44f,.06f,true);
            var reward=Plate(p,"Stars collected","glass",.47f,.40f,.49f,.14f);
            Label(reward.transform,"Stars Collected",32,cream,.06f,.53f,.88f,.36f);
            Icon(reward.transform,"star",gold,.12f,.12f,.24f,.39f);
            overStars=Label(reward.transform,"0",54,cream,.37f,.06f,.56f,.48f);
            Action(p,"Try Again","gold",.15f,.22f,.70f,.10f,game.Retry,48,"retry");
            Action(p,"Home","card",.27f,.115f,.46f,.08f,game.Home,40,"home");
        }
        void BuildCollection()
        {
            var p=collection.transform;
            RoundAction(p,"","back",.025f,.91f,.13f,.073f,game.Home);
            Label(p,"Collection",61,cream,.20f,.91f,.57f,.075f,true);
            var bank=Plate(p,"Star balance","glass",.77f,.92f,.22f,.062f,false);
            Icon(bank.transform,"star",gold,.06f,.12f,.32f,.76f);collectionBalance=Label(bank.transform,"0",35,cream,.39f,.06f,.58f,.88f,true);
            for(int i=0;i<3;i++)
            {
                int id=i;float x=.025f+i*.325f;
                itemCards[i]=Plate(p,"Cosmetic card","glass",x,.34f,.30f,.37f);
                items[i]=Portrait(itemCards[i].transform,"Live 3D preview",.01f,.28f,.98f,.70f,i,false,false);
                itemNames[i]=Label(itemCards[i].transform,"",32,cream,.025f,.19f,.95f,.14f);
                itemStates[i]=Label(itemCards[i].transform,"",25,gold,.025f,.02f,.95f,.16f);
                var button=itemCards[i].gameObject.AddComponent<Button>();itemCards[i].raycastTarget=true;button.targetGraphic=itemCards[i];button.transition=Selectable.Transition.None;button.onClick.AddListener(()=>CollectionItem(id));itemCards[i].gameObject.AddComponent<WispPress>();
                var tab=Action(p,labels[i],"glass",x,.735f,.30f,.067f,()=>CollectionTab(categories[id]),30);
                tabCards[i]=tab.GetComponent<Image>();
            }
            Label(p,"Tap a collectible to unlock or equip",30,cream,.04f,.23f,.92f,.07f,true);
            Label(p,"Stars are lifetime milestones, not spent.",25,cream,.06f,.17f,.88f,.06f,true);
        }
        void BuildUtility()
        {
            var p=utility.transform;var shade=RectAt(p,"Dim scrim",-1.5f,-.25f,4,1.5f).gameObject.AddComponent<Image>();shade.color=new Color(.05f,.08f,.24f,.72f);
            Plate(p,"Utility card","card",.09f,.28f,.82f,.44f);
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
            if(mode==WispBootstrap.Mode.Home) hero.SetContent("CHARACTERS",WispProgression.SelectedCharacter,false,true);
            if(mode==WispBootstrap.Mode.Paused) sleepy.SetContent("CHARACTERS",WispProgression.SelectedCharacter,true,false);
            if(mode==WispBootstrap.Mode.GameOver)
            {result.SetContent("CHARACTERS",WispProgression.SelectedCharacter,true,true);overScore.text=game.Score.ToString();overBest.text=game.NewBest?"New Best!":"Best "+game.Best;overStars.text=game.RunStars.ToString();}
            Refresh();
        }
        IEnumerator Fade(CanvasGroup group)
        {
            group.alpha=0;float t=0;while(t<.19f){t+=Time.unscaledDeltaTime;group.alpha=Mathf.SmoothStep(0,1,t/.19f);yield return null;}group.alpha=1;
        }
        public void Refresh()
        {
            if(hudScore)hudScore.text=game.Score.ToString();
            if(hudStars)hudStars.text=game.RunStars.ToString();
            if(homeBest)homeBest.text="Best "+game.Best;
            if(collectionBalance)collectionBalance.text=game.TotalStars.ToString();
            int selected=activeTab=="CHARACTERS"?WispProgression.SelectedCharacter:activeTab=="TRAILS"?WispProgression.SelectedTrail:WispProgression.SelectedWorld;
            for(int i=0;i<3;i++)
            {
                if(!itemStates[i])continue;
                bool owned=WispProgression.Owned(activeTab,i);int cost=WispProgression.Cost(activeTab,i);
                itemNames[i].text=WispProgression.ItemName(activeTab,i);
                itemStates[i].text=i==selected?"Equipped":owned?"Equip":game.TotalStars>=cost?"Unlock":"Need "+cost+" stars";
                itemCards[i].sprite=Surface(i==selected?"selected":"glass");
                itemNames[i].color=i==selected?navy:cream;itemStates[i].color=i==selected?navy:gold;
                tabCards[i].sprite=Surface(categories[i]==activeTab?"blue":"glass");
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
