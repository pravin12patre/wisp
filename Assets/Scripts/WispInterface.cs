using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace WispGame
{
    public sealed class WispInterface : MonoBehaviour
    {
        WispBootstrap game;
        Canvas canvas;
        Font font;
        GameObject home, hud, pause, over, collection;
        Text hudScore, hudStars, overScore, overBest, overStars, collectionBalance, collectionDetails, homeBest;
        string activeCollectionTab = "CHARACTERS";
        Color cream = new Color(1f,.96f,.88f), navy = new Color(.13f,.17f,.39f), yellow = new Color(1f,.72f,.15f), blue = new Color(.19f,.43f,.96f);

        public void Initialize(WispBootstrap owner)
        {
            game = owner;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (FindObjectOfType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            var root = new GameObject("WISP Canvas");
            root.transform.SetParent(transform, false);
            canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(900,1600);
            scaler.matchWidthOrHeight = .5f;
            root.AddComponent<GraphicRaycaster>();
            home = MakePanel("Home", new Color(.34f,.66f,.98f));
            hud = MakePanel("Gameplay HUD", new Color(0,0,0,0));
            pause = MakePanel("Pause", new Color(.06f,.10f,.30f,.78f));
            over = MakePanel("Game Over", new Color(.19f,.15f,.42f,.92f));
            collection = MakePanel("Collection", new Color(.28f,.48f,.94f));
            BuildHome(); BuildHud(); BuildPause(); BuildOver(); BuildCollection();
        }

        GameObject MakePanel(string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(canvas.transform, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = color;
            go.AddComponent<CanvasGroup>();
            return go;
        }

        Text TextAt(Transform parent, string value, int size, Color color, Vector2 min, Vector2 max, FontStyle style = FontStyle.Bold)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>(); rt.anchorMin=min; rt.anchorMax=max; rt.offsetMin=Vector2.zero; rt.offsetMax=Vector2.zero;
            var t=go.GetComponent<Text>(); t.font=font; t.text=value; t.fontSize=size; t.color=color;
            t.alignment=TextAnchor.MiddleCenter; t.fontStyle=style; t.resizeTextForBestFit=true; t.resizeTextMinSize=12; t.resizeTextMaxSize=size;
            return t;
        }

        void ButtonAt(Transform parent, string title, Color fill, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action, int size=36)
        {
            var go = new GameObject(title, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent,false);
            var rt=go.GetComponent<RectTransform>(); rt.anchorMin=min; rt.anchorMax=max; rt.offsetMin=Vector2.zero; rt.offsetMax=Vector2.zero;
            var image=go.GetComponent<Image>(); image.color=fill;
            var b=go.GetComponent<Button>(); b.targetGraphic=image; b.onClick.AddListener(action);
            TextAt(go.transform,title,size,navy,new Vector2(.04f,.04f),new Vector2(.96f,.96f));
        }

        void BuildHome()
        {
            TextAt(home.transform,"✦",72,yellow,new Vector2(.4f,.82f),new Vector2(.6f,.94f));
            TextAt(home.transform,"WISP",112,cream,new Vector2(.08f,.68f),new Vector2(.92f,.83f));
            TextAt(home.transform,"A little light. A big adventure.",29,Color.white,new Vector2(.08f,.62f),new Vector2(.92f,.69f),FontStyle.Normal);
            TextAt(home.transform,"🐤",180,Color.white,new Vector2(.25f,.32f),new Vector2(.75f,.60f));
            ButtonAt(home.transform,"PLAY",yellow,new Vector2(.20f,.19f),new Vector2(.80f,.28f),game.StartRun,48);
            ButtonAt(home.transform,"COLLECTION",new Color(.91f,.88f,.98f),new Vector2(.08f,.06f),new Vector2(.43f,.14f),game.OpenCollection,24);
            homeBest=TextAt(home.transform,"BEST  "+game.Best,24,Color.white,new Vector2(.45f,.06f),new Vector2(.72f,.14f));
        }

        void BuildHud()
        {
            hudStars=TextAt(hud.transform,"★ 0",34,cream,new Vector2(.04f,.91f),new Vector2(.32f,.98f));
            hudScore=TextAt(hud.transform,"0",68,cream,new Vector2(.38f,.89f),new Vector2(.62f,.98f));
            ButtonAt(hud.transform,"Ⅱ",new Color(.90f,.91f,1f),new Vector2(.85f,.91f),new Vector2(.96f,.98f),game.Pause,34);
        }

        void BuildPause()
        {
            Card(pause.transform);
            TextAt(pause.transform,"PAUSED",64,navy,new Vector2(.16f,.57f),new Vector2(.84f,.68f));
            TextAt(pause.transform,"Take a tiny break.",26,navy,new Vector2(.16f,.51f),new Vector2(.84f,.58f),FontStyle.Normal);
            ButtonAt(pause.transform,"RESUME",yellow,new Vector2(.20f,.43f),new Vector2(.80f,.51f),game.Resume,34);
            ButtonAt(pause.transform,"RESTART",blue,new Vector2(.20f,.34f),new Vector2(.80f,.42f),game.Retry,32);
            ButtonAt(pause.transform,"HOME",new Color(.87f,.85f,.96f),new Vector2(.20f,.25f),new Vector2(.80f,.33f),game.Home,32);
        }

        void BuildOver()
        {
            TextAt(over.transform,"Aww, Wisp!",58,cream,new Vector2(.12f,.80f),new Vector2(.88f,.91f));
            TextAt(over.transform,"🐤",145,cream,new Vector2(.28f,.59f),new Vector2(.72f,.78f));
            TextAt(over.transform,"YOUR SCORE",24,cream,new Vector2(.20f,.53f),new Vector2(.80f,.59f));
            overScore=TextAt(over.transform,"0",82,cream,new Vector2(.20f,.43f),new Vector2(.80f,.54f));
            overBest=TextAt(over.transform,"BEST 0",24,cream,new Vector2(.20f,.39f),new Vector2(.80f,.44f));
            overStars=TextAt(over.transform,"★ 0",28,yellow,new Vector2(.20f,.31f),new Vector2(.80f,.38f));
            ButtonAt(over.transform,"FLY AGAIN",yellow,new Vector2(.17f,.17f),new Vector2(.83f,.25f),game.Retry,38);
            ButtonAt(over.transform,"HOME",new Color(.89f,.87f,.97f),new Vector2(.27f,.08f),new Vector2(.73f,.15f),game.Home,30);
        }

        void BuildCollection()
        {
            ButtonAt(collection.transform,"‹",new Color(.9f,.9f,1f),new Vector2(.04f,.91f),new Vector2(.16f,.98f),game.Home,40);
            TextAt(collection.transform,"COLLECTION",54,cream,new Vector2(.18f,.90f),new Vector2(.82f,.98f));
            collectionBalance=TextAt(collection.transform,"★ 0",28,yellow,new Vector2(.75f,.83f),new Vector2(.97f,.90f));
            TextAt(collection.transform,"🐤       🐥       🐧",80,cream,new Vector2(.06f,.63f),new Vector2(.94f,.79f));
            TextAt(collection.transform,"WISP       MINT       PIP",22,cream,new Vector2(.06f,.59f),new Vector2(.94f,.65f));
            ButtonAt(collection.transform,"CHARACTERS",cream,new Vector2(.04f,.48f),new Vector2(.34f,.55f),()=>CollectionTab("CHARACTERS"),20);
            ButtonAt(collection.transform,"TRAILS",new Color(.73f,.81f,1f),new Vector2(.35f,.48f),new Vector2(.65f,.55f),()=>CollectionTab("TRAILS"),22);
            ButtonAt(collection.transform,"WORLDS",new Color(.73f,.81f,1f),new Vector2(.66f,.48f),new Vector2(.96f,.55f),()=>CollectionTab("WORLDS"),22);
            collectionDetails=TextAt(collection.transform,"WISP  •  READY\nYour first little companion.\nOwned",25,cream,new Vector2(.08f,.25f),new Vector2(.92f,.43f),FontStyle.Normal);
            ButtonAt(collection.transform,"ITEM 1",yellow,new Vector2(.08f,.15f),new Vector2(.34f,.23f),()=>CollectionItem(0),20);
            ButtonAt(collection.transform,"ITEM 2",new Color(.91f,.88f,.98f),new Vector2(.36f,.15f),new Vector2(.62f,.23f),()=>CollectionItem(1),20);
            ButtonAt(collection.transform,"ITEM 3",new Color(.73f,.81f,1f),new Vector2(.64f,.15f),new Vector2(.92f,.23f),()=>CollectionItem(2),20);
            CollectionTab("CHARACTERS");
        }

        void Card(Transform parent)
        {
            var go=new GameObject("Cream Toy Card",typeof(RectTransform),typeof(Image)); go.transform.SetParent(parent,false);
            var rt=go.GetComponent<RectTransform>(); rt.anchorMin=new Vector2(.10f,.23f);rt.anchorMax=new Vector2(.90f,.75f);rt.offsetMin=Vector2.zero;rt.offsetMax=Vector2.zero;
            go.GetComponent<Image>().color=cream;
        }

        void CollectionItem(int index)
        {
            if (WispProgression.Owned(activeCollectionTab,index))
            {
                game.SelectCosmetic(activeCollectionTab,index);
                collectionDetails.text = WispProgression.ItemName(activeCollectionTab,index) + " selected!";
            }
            else if (game.UnlockCosmetic(activeCollectionTab,index))
            {
                game.SelectCosmetic(activeCollectionTab,index);
                collectionDetails.text = WispProgression.ItemName(activeCollectionTab,index) + " unlocked and selected!";
            }
            else collectionDetails.text = "Collect more stars to unlock " + WispProgression.ItemName(activeCollectionTab,index) + ".";
            Refresh();
        }
        void CollectionTab(string tab)
        {
            activeCollectionTab = tab;
            if (!collectionDetails || !game) return;
            int stars = game.TotalStars;
            if (tab == "CHARACTERS")
                collectionDetails.text = "WISP  •  OWNED\nYour first little companion.\n\nMINT  •  " + (stars >= 30 ? "UNLOCKED" : "30 ★ required") +
                    "\nPIP  •  " + (stars >= 75 ? "UNLOCKED" : "75 ★ required");
            else if (tab == "TRAILS")
                collectionDetails.text = "CLOUD PUFF  •  OWNED" +
                    "\nSTAR DUST  •  " + (stars >= 20 ? "UNLOCKED" : "20 ★ required") +
                    "\nRAINBOW  •  " + (stars >= 50 ? "UNLOCKED" : "50 ★ required");
            else
                collectionDetails.text = "SUNNY MEADOW  •  OWNED\nA soft place to begin.\n\nMOON GARDEN  •  " +
                    (stars >= 40 ? "UNLOCKED" : "40 ★ required") + "\nCANDY CLOUDS  •  " +
                    (stars >= 100 ? "UNLOCKED" : "100 ★ required");
        }

        public void Show(WispBootstrap.Mode mode)
        {
            ShowPanel(home,mode==WispBootstrap.Mode.Home);
            ShowPanel(hud,mode==WispBootstrap.Mode.Playing);
            ShowPanel(pause,mode==WispBootstrap.Mode.Paused);
            ShowPanel(over,mode==WispBootstrap.Mode.GameOver);
            ShowPanel(collection,mode==WispBootstrap.Mode.Collection);
            if(mode==WispBootstrap.Mode.GameOver)
            {
                overScore.text=game.Score.ToString();
                overBest.text="BEST  "+game.Best;
                overStars.text="★  "+game.RunStars;
            }
            Refresh();
        }

        void ShowPanel(GameObject panel,bool visible)
        {
            if(!panel) return;
            var group=panel.GetComponent<CanvasGroup>();
            if(!visible) { panel.SetActive(false); group.alpha=0; return; }
            panel.SetActive(true);
            StopCoroutine("FadePanel");
            StartCoroutine(FadePanel(group));
        }

        System.Collections.IEnumerator FadePanel(CanvasGroup group)
        {
            group.alpha=0;
            float t=0;
            while(t<.22f)
            {
                t+=Time.unscaledDeltaTime;
                group.alpha=Mathf.Clamp01(t/.22f);
                yield return null;
            }
            group.alpha=1;
        }

        public void Refresh()
        {
            if(hudScore) hudScore.text=game.Score.ToString();
            if(hudStars) hudStars.text="★  "+game.RunStars;
            if(collectionBalance) collectionBalance.text="★  "+game.TotalStars;
            if(homeBest) homeBest.text="BEST  "+game.Best;
            if(collectionDetails) CollectionTab(activeCollectionTab);
        }
    }
}
