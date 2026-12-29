using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

namespace WispGame
{
    public sealed class WispBootstrap : MonoBehaviour
    {
        public enum Mode { Home, Playing, Paused, GameOver, Collection }
        public static WispBootstrap Instance { get; private set; }
        public Mode State { get; private set; }

        const string BestKey = "WISP_BEST_SCORE";
        const string StarsKey = "WISP_TOTAL_STARS";
        public int Score { get; private set; }
        public int RunStars { get; private set; }
        public bool NewBest { get; private set; }
        public int Best => PlayerPrefs.GetInt(BestKey, 0);
        public int TotalStars => PlayerPrefs.GetInt(StarsKey, 0);

        Camera cam;
        WispFlight player;
        WispCourse course;
        WispInterface ui;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void CreateGame()
        {
            if (FindObjectOfType<WispBootstrap>() != null) return;
            new GameObject("WISP Game").AddComponent<WispBootstrap>();
        }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.Portrait;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            BuildCamera();
            BuildLighting();
            new GameObject("WISP Audio and Haptics").AddComponent<WispFeedback>();
            player = WispFlight.Create();
            course = new GameObject("Toy Universe Course").AddComponent<WispCourse>();
            course.Initialize(player.transform);
            course.ApplyWorld(WispProgression.SelectedWorld,cam);
            course.HitPlayer += EndRun;
            course.CollectedStar += OnCourseStarCollected;
            course.PassedGate += PassGate;
            ui = new GameObject("WISP Interface").AddComponent<WispInterface>();
            ui.Initialize(this);
            SetMode(Mode.Home);
        }

        void BuildCamera()
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = Mathf.Max(7.5f, 3.9f / Mathf.Max(.1f, cam.aspect));
            cam.transform.position = new Vector3(0, 0, -20);
            cam.backgroundColor = new Color(.40f, .73f, .98f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.cullingMask &= ~(1 << 30);
            go.AddComponent<AudioListener>();
        }

        void Update()
        {
            if(cam) cam.orthographicSize=Mathf.Max(7.5f,3.9f/Mathf.Max(.1f,cam.aspect));
            if(State==Mode.Playing && Input.GetKeyDown(KeyCode.Escape)) Pause();
        }

        void OnApplicationPause(bool paused) { if(paused && State==Mode.Playing) Pause(); }

        void BuildLighting()
        {
            var light = new GameObject("Soft Toy Lighting").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.04f;
            light.color = new Color(1f,.87f,.70f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.43f,.54f,.72f);
            RenderSettings.ambientEquatorColor = new Color(.36f,.33f,.45f);
            RenderSettings.ambientGroundColor = new Color(.37f,.34f,.48f);
            var fill = new GameObject("Cool rim light").AddComponent<Light>();
            fill.type=LightType.Directional; fill.intensity=.45f; fill.color=new Color(.66f,.80f,1f); fill.transform.rotation=Quaternion.Euler(15,145,0);
            light.transform.rotation = Quaternion.Euler(35, -25, 0);
            var rim = new GameObject("Atelier warm edge").AddComponent<Light>();
            rim.type=LightType.Directional;rim.intensity=.28f;rim.color=new Color(1f,.68f,.38f);rim.transform.rotation=Quaternion.Euler(42,155,0);
        }

        public void SetMode(Mode mode)
        {
            State = mode;
            bool active = mode == Mode.Playing;
            player.SetActiveFlight(active);
            course.SetRunning(active);
            player.gameObject.SetActive(mode == Mode.Playing || mode == Mode.Paused);
            course.SetPresentation(mode);
            ui.Show(mode);
        }

        public void StartRun()
        {
            NewBest = false;
            Score = 0;
            RunStars = 0;
            player.ResetFlight(new Vector3(-3.0f, .2f, 0));
            course.ResetCourse();
            SetMode(Mode.Playing);
        }

        void PassGate() { if (State == Mode.Playing) { Score++; WispSparkle.Burst(player.transform.position+Vector3.right*.45f,Color.white,4); if (WispFeedback.Instance) WispFeedback.Instance.Gate(); ui.Refresh(); } }
        void OnCourseStarCollected() { CollectStarInternal(); if (WispFeedback.Instance) WispFeedback.Instance.Star(); }

        void EndRun()
        {
            if (State != Mode.Playing) return;
            NewBest = Score > Best;
            PlayerPrefs.SetInt(BestKey, Mathf.Max(Best, Score));
            PlayerPrefs.Save();
            if (WispFeedback.Instance) WispFeedback.Instance.Hit();
            SetMode(Mode.GameOver);
        }

        public void Pause() { if (State == Mode.Playing) SetMode(Mode.Paused); }
        public void Resume() { if (State == Mode.Paused) SetMode(Mode.Playing); }
        public void Home() { SetMode(Mode.Home); }
        public void OpenCollection() { SetMode(Mode.Collection); }
        public void Retry() { StartRun(); }
        public void PlayerHit() { course.PlayerHit(); }
        public void PlayerOutOfBounds() { course.PlayerOutOfBounds(); }
        public void CollectStar() { CollectStarInternal(); if (WispFeedback.Instance) WispFeedback.Instance.Star(); }
        public bool UnlockCosmetic(string category,int index)
        {
            bool wasOwned=WispProgression.Owned(category,index);
            bool ok=WispProgression.Unlock(category,index,TotalStars);
            if(ok&&!wasOwned&&WispFeedback.Instance) WispFeedback.Instance.Unlocked();
            ui.Refresh();
            return ok;
        }
        public bool SelectCosmetic(string category,int index)
        {
            bool ok=WispProgression.Select(category,index);
            if(ok&&category=="CHARACTERS") player.ApplyCharacter(index);
            if(ok&&category=="TRAILS") player.ApplyTrail(index);
            if(ok&&category=="WORLDS") course.ApplyWorld(index,cam);
            ui.Refresh();
            return ok;
        }
        void CollectStarInternal() { if (State == Mode.Playing) { RunStars++; WispSparkle.Burst(player.transform.position+Vector3.right*.3f,WispToyArt.Gold,8); PlayerPrefs.SetInt(StarsKey, TotalStars + 1); PlayerPrefs.Save(); ui.Refresh(); } }
    }

    public sealed class WispFlight : MonoBehaviour
    {
        Rigidbody body;
        Transform art;
        TrailRenderer flightTrail;
        bool activeFlight, holding;
        float lastTap = -10, wingClock, burstRemaining;
        const float RiseSpeed = 5.4f, FallSpeed = -4.2f, Burst = 2.1f;

        public static WispFlight Create()
        {
            var go = new GameObject("Wisp — Player");
            go.transform.position = new Vector3(-3, .2f, 0);
            var rb = go.AddComponent<Rigidbody>();
            var hitbox = go.AddComponent<CapsuleCollider>();
            hitbox.direction = 1; hitbox.radius = .43f; hitbox.height = 1.05f;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rb.mass = .65f;
            var flight = go.AddComponent<WispFlight>();
            flight.body = rb;
            flight.BuildArt();
            return flight;
        }

        void BuildArt()
        {
            art = new GameObject("Wisp Character Art").transform;
            art.SetParent(transform,false);
            ApplyCharacter(WispProgression.SelectedCharacter);
            var trailObject=new GameObject("Wisp Flight Trail");
            trailObject.transform.SetParent(transform,false);
            flightTrail=trailObject.AddComponent<TrailRenderer>();
            flightTrail.time=.45f; flightTrail.startWidth=.20f; flightTrail.endWidth=.015f;
            flightTrail.numCapVertices=5; flightTrail.numCornerVertices=4;
            flightTrail.material=new Material(Resources.Load<Shader>("WispTrail") ?? Shader.Find("Sprites/Default"));
            flightTrail.emitting=false;
            ApplyTrail(WispProgression.SelectedTrail);
        }
        Transform bird;
        Transform wingLeft,wingRight;
        Quaternion leftRest,rightRest;
        public void ApplyCharacter(int index)
        {
            if(bird) { bird.gameObject.SetActive(false); Destroy(bird.gameObject); }
            bird=WispToyArt.Bird(art,index);
            bird.localScale=Vector3.one*.79f;
            wingLeft=WispModelAsset.Find(bird,"Wing Left");wingRight=WispModelAsset.Find(bird,"Wing Right");
            leftRest=wingLeft?wingLeft.localRotation:Quaternion.identity;rightRest=wingRight?wingRight.localRotation:Quaternion.identity;
        }
        public void ApplyTrail(int index)
        {
            if(!flightTrail) return;
            Color tint=index==1?new Color(1f,.88f,.24f):index==2?new Color(1f,.35f,.68f):new Color(.82f,.95f,1f);
            var gradient=new Gradient();
            gradient.SetKeys(new[]{new GradientColorKey(tint,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(.72f,0),new GradientAlphaKey(0,1)});
            flightTrail.colorGradient=gradient;
        }
        public void SetActiveFlight(bool value)
        {
            activeFlight = value; holding = false;
            if(flightTrail) flightTrail.emitting=value;
            if (body && !value) body.linearVelocity = Vector3.zero;
        }

        public void ResetFlight(Vector3 p)
        {
            transform.position = p;
            if (body) body.linearVelocity = Vector3.zero;
            holding = false;
            if(flightTrail) flightTrail.Clear();
            burstRemaining = 0;
            lastTap = -10;
        }

        void Update()
        {
            if (!activeFlight)
            {
                if(art) art.localPosition=Vector3.zero;
                return;
            }
            art.localPosition=Vector3.zero;
            bool began = Input.GetMouseButtonDown(0);
            bool pointerOnUI = EventSystem.current != null && (Input.touchCount > 0 ? EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId) : EventSystem.current.IsPointerOverGameObject());
            bool held = Input.GetMouseButton(0);
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                began = began || t.phase == TouchPhase.Began;
                held = t.phase == TouchPhase.Began || t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary;
            }
            if(pointerOnUI) { began=false; held=false; }
            if (began)
            {
                if (WispFeedback.Instance) WispFeedback.Instance.Flap();
                if (Time.unscaledTime - lastTap < .28f) burstRemaining = .18f;
                lastTap = Time.unscaledTime;
            }
            holding = held;
            wingClock += Time.deltaTime * (holding ? 20 : 11);
            var wing = wingLeft;
            var otherWing = wingRight;
            float flap = Mathf.Sin(wingClock) * (holding ? 35 : 16);
            if (wing) wing.localRotation = leftRest * Quaternion.Euler(0, 0, flap);
            if (otherWing) otherWing.localRotation = rightRest * Quaternion.Euler(0, 0, -flap);
            art.localRotation = Quaternion.Lerp(art.localRotation, Quaternion.Euler(0,0,-Mathf.Clamp(body.linearVelocity.y * 5,-25,25)), Time.deltaTime * 8);
        }

        void FixedUpdate()
        {
            if (!activeFlight) return;
            var v = body.linearVelocity;
            if (burstRemaining > 0)
            {
                burstRemaining -= Time.fixedDeltaTime;
                v.y = Mathf.Max(v.y, RiseSpeed + Burst);
            }
            else v.y = Mathf.Lerp(v.y, holding ? RiseSpeed : FallSpeed, Time.fixedDeltaTime * 9f);
            body.linearVelocity = v;
            if (transform.position.y < -5.2f || transform.position.y > 6.3f) WispBootstrap.Instance.SendMessage("PlayerOutOfBounds");
        }

        void OnCollisionEnter(Collision c) { WispBootstrap.Instance.SendMessage("PlayerHit"); }
        void OnTriggerEnter(Collider c)
        {
            if (c.gameObject.name == "Wisp Star") { WispBootstrap.Instance.CollectStar(); Destroy(c.gameObject); }
        }
    }
}

