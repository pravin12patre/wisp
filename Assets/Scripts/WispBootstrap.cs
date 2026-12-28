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
            cam.orthographicSize = 7.5f;
            cam.transform.position = new Vector3(0, 0, -20);
            cam.backgroundColor = new Color(.40f, .73f, .98f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            go.AddComponent<AudioListener>();
        }

        void BuildLighting()
        {
            var light = new GameObject("Soft Toy Lighting").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.transform.rotation = Quaternion.Euler(35, -25, 0);
        }

        public void SetMode(Mode mode)
        {
            State = mode;
            bool active = mode == Mode.Playing;
            player.SetActiveFlight(active);
            course.SetRunning(active);
            ui.Show(mode);
        }

        public void StartRun()
        {
            Score = 0;
            RunStars = 0;
            player.ResetFlight(new Vector3(-3.0f, .2f, 0));
            course.ResetCourse();
            SetMode(Mode.Playing);
        }

        void PassGate() { if (State == Mode.Playing) { Score++; if (WispFeedback.Instance) WispFeedback.Instance.Gate(); ui.Refresh(); } }
        void OnCourseStarCollected() { CollectStarInternal(); if (WispFeedback.Instance) WispFeedback.Instance.Star(); }

        void EndRun()
        {
            if (State != Mode.Playing) return;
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
        void CollectStarInternal() { if (State == Mode.Playing) { RunStars++; PlayerPrefs.SetInt(StarsKey, TotalStars + 1); PlayerPrefs.Save(); ui.Refresh(); } }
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

        Material Material(Color c)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            m.color = c;
            return m;
        }

        void Part(string name, Vector3 pos, Vector3 scale, Color color)
        {
            var p = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            p.transform.SetParent(art, false);
            p.transform.localPosition = pos; p.transform.localScale = scale;
            p.GetComponent<MeshFilter>().sharedMesh = WispMeshFactory.SmoothSphere;
            var renderer = p.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = Material(color);
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            renderer.receiveShadows = true;
        }

        void BuildArt()
        {
            art = new GameObject("Wisp Character Art").transform;
            art.SetParent(transform, false);
            Color blue = CharacterColor(WispProgression.SelectedCharacter), cream = new Color(1f,.96f,.87f);
            Part("Body", Vector3.zero, new Vector3(.88f,1.02f,.65f), blue);
            Part("Face", new Vector3(0,.34f,-.22f), new Vector3(.78f,.72f,.62f), blue);
            Part("Belly", new Vector3(0,-.22f,-.36f), new Vector3(.62f,.58f,.22f), cream);
            Part("Beak", new Vector3(0,.16f,-.59f), new Vector3(.30f,.17f,.18f), new Color(1f,.57f,.12f));
            Part("Eye Left", new Vector3(-.20f,.40f,-.54f), new Vector3(.17f,.22f,.09f), Color.white);
            Part("Eye Right", new Vector3(.20f,.40f,-.54f), new Vector3(.17f,.22f,.09f), Color.white);
            Part("Pupil Left", new Vector3(-.17f,.39f,-.62f), new Vector3(.075f,.12f,.05f), new Color(.08f,.12f,.2f));
            Part("Pupil Right", new Vector3(.23f,.39f,-.62f), new Vector3(.075f,.12f,.05f), new Color(.08f,.12f,.2f));
            Part("Wing Left", new Vector3(-.49f,-.02f,-.02f), new Vector3(.42f,.20f,.30f), new Color(.10f,.32f,.82f));
            Part("Wing Right", new Vector3(.49f,-.02f,-.02f), new Vector3(.42f,.20f,.30f), new Color(.10f,.32f,.82f));
            Part("Foot Left", new Vector3(-.20f,-.68f,-.05f), new Vector3(.16f,.09f,.16f), new Color(1f,.48f,.10f));
            Part("Foot Right", new Vector3(.20f,-.68f,-.05f), new Vector3(.16f,.09f,.16f), new Color(1f,.48f,.10f));
            var trailObject=new GameObject("Wisp Flight Trail");
            trailObject.transform.SetParent(transform,false);
            flightTrail=trailObject.AddComponent<TrailRenderer>();
            flightTrail.time=.45f; flightTrail.startWidth=.28f; flightTrail.endWidth=.015f;
            flightTrail.numCapVertices=5; flightTrail.numCornerVertices=4;
            flightTrail.material=new Material(Shader.Find("Sprites/Default"));
            flightTrail.emitting=false;
            ApplyTrail(WispProgression.SelectedTrail);
        }

        Color CharacterColor(int index)
        {
            if(index==1) return new Color(.20f,.72f,.62f);
            if(index==2) return new Color(.48f,.36f,.78f);
            return new Color(.17f,.43f,.96f);
        }
        public void ApplyCharacter(int index)
        {
            Color tint=CharacterColor(index);
            foreach(var r in art.GetComponentsInChildren<Renderer>())
                if(r.gameObject.name=="Body"||r.gameObject.name=="Face") r.material.color=tint;
            foreach(var r in art.GetComponentsInChildren<Renderer>())
                if(r.gameObject.name=="Wing Left"||r.gameObject.name=="Wing Right") r.material.color=Color.Lerp(tint,Color.black,.18f);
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
            if (body && !value) body.velocity = Vector3.zero;
        }

        public void ResetFlight(Vector3 p)
        {
            transform.position = p;
            if (body) body.velocity = Vector3.zero;
            holding = false;
            burstRemaining = 0;
            lastTap = -10;
        }

        void Update()
        {
            if (!activeFlight)
            {
                if(art) { art.localPosition=Vector3.up*Mathf.Sin(Time.unscaledTime*2.1f)*.075f; art.localRotation=Quaternion.Euler(0,0,Mathf.Sin(Time.unscaledTime*1.4f)*3f); }
                return;
            }
            art.localPosition=Vector3.zero;
            bool began = Input.GetMouseButtonDown(0);
            bool held = Input.GetMouseButton(0);
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                began = began || t.phase == TouchPhase.Began;
                held = t.phase == TouchPhase.Began || t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary;
            }
            if (began)
            {
                if (WispFeedback.Instance) WispFeedback.Instance.Flap();
                if (Time.unscaledTime - lastTap < .28f) burstRemaining = .18f;
                lastTap = Time.unscaledTime;
            }
            holding = held;
            wingClock += Time.deltaTime * (holding ? 20 : 11);
            var wing = art.Find("Wing Left");
            var otherWing = art.Find("Wing Right");
            float flap = Mathf.Sin(wingClock) * (holding ? 35 : 16);
            if (wing) wing.localRotation = Quaternion.Euler(0, 0, flap);
            if (otherWing) otherWing.localRotation = Quaternion.Euler(0, 0, -flap);
            art.localRotation = Quaternion.Lerp(art.localRotation, Quaternion.Euler(0,0,-Mathf.Clamp(body.velocity.y * 5,-25,25)), Time.deltaTime * 8);
        }

        void FixedUpdate()
        {
            if (!activeFlight) return;
            var v = body.velocity;
            if (burstRemaining > 0)
            {
                burstRemaining -= Time.fixedDeltaTime;
                v.y = Mathf.Max(v.y, RiseSpeed + Burst);
            }
            else v.y = Mathf.Lerp(v.y, holding ? RiseSpeed : FallSpeed, Time.fixedDeltaTime * 9f);
            body.velocity = v;
            if (transform.position.y < -5.2f || transform.position.y > 6.3f) WispBootstrap.Instance.SendMessage("PlayerOutOfBounds");
        }

        void OnCollisionEnter(Collision c) { WispBootstrap.Instance.SendMessage("PlayerHit"); }
        void OnTriggerEnter(Collider c)
        {
            if (c.gameObject.name == "Wisp Star") { WispBootstrap.Instance.CollectStar(); Destroy(c.gameObject); }
        }
    }
}
