using UnityEngine;
using System.Collections.Generic;

namespace WispGame
{
    /// <summary>Owns the scrolling obstacle course and its lightweight toy-world dressing.</summary>
    public sealed class WispCourse : MonoBehaviour
    {
        public System.Action HitPlayer, CollectedStar, PassedGate;
        readonly List<GameObject> moving = new List<GameObject>();
        readonly List<Transform> scenery = new List<Transform>();
        Transform player;
        Material grass, coral, soil, gold, cloud, mint, skyMaterial;
        GameObject sky;
        int selectedWorld;
        float timer, interval = 1.55f;
        bool running;
        int gatesPassed;
        const float BaseSpeed = 4.6f;
        const float GateGap = 3.4f;
        const float GateHeight = 5.2f;

        Material Mat(Color c)
        {
            var shader = Resources.Load<Shader>("WispClay") ?? Shader.Find("Standard");
            var m = new Material(shader);
            m.color = c;
            return m;
        }

        public void Initialize(Transform p)
        {
            player = p;
            grass = Mat(new Color(.42f,.79f,.32f));
            soil = Mat(new Color(.70f,.47f,.34f));
            coral = Mat(new Color(1f,.43f,.38f));
            gold = Mat(new Color(1f,.73f,.13f));
            cloud = Mat(new Color(1f,.97f,.91f));
            mint = Mat(new Color(.48f,.88f,.78f));
            BuildBackdrop();
        }

        void BuildBackdrop()
        {
            var mesh=new Mesh {name="Gradient sky quad"};
            mesh.vertices=new[]{new Vector3(-1,-1,0),new Vector3(-1,1,0),new Vector3(1,1,0),new Vector3(1,-1,0)};
            mesh.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};
            mesh.triangles=new[]{0,1,2,0,2,3};
            var shader=Resources.Load<Shader>("WispSky");
            if(shader) { skyMaterial=new Material(shader); sky=WispToyArt.MeshPart(transform,"Sky gradient",mesh,new Vector3(0,0,14),new Vector3(30,20,1),skyMaterial); }
            // Distant props move as intact groups. All imported art is non-colliding.
            for(int i=0;i<9;i++)
            {
                var size=new Vector3(2.1f+(i%3)*.7f,1.05f+(i%3)*.22f,1.0f);
                var pos=new Vector3(-12+i*3.15f,-4.4f+(i%4)*2.6f,9);
                var c=WispCourseArt.Create(transform,"CourseCloud",pos,size,selectedWorld);
                if(!c)c=WispToyArt.Cloud(transform,pos,1.55f,cloud);
                scenery.Add(c);
            }
            for(int i=0;i<7;i++)
            {
                float y=i%2==0?-3.5f+(i%3)*.45f:4.65f-(i%3)*.55f;
                var pos=new Vector3(-11+i*3.8f,y,5.6f);
                var island=WispCourseArt.Create(transform,i%3==0?"CourseWindmill":i%3==1?"MeadowV3Mobile":"CourseVillage",pos,new Vector3(2.8f,3.9f,2.0f),selectedWorld);
                if(!island)island=WispToyArt.Island(transform,pos,new Vector3(2.7f,2.9f,2),soil,grass);
                scenery.Add(island);
            }
            for(int i=0;i<3;i++)
            {
                var pos=new Vector3(-7+i*6.5f,4.8f-i*.7f,8);
                var balloon=WispCourseArt.Create(transform,"CourseBalloon",pos,new Vector3(.78f,1.55f,.75f),selectedWorld);
                if(balloon)scenery.Add(balloon);
            }
            WispCourseArt.Create(transform,"MeadowV3Mobile",new Vector3(-5.3f,-6.6f,3),new Vector3(4.1f,4.2f,2.5f),selectedWorld);
            WispCourseArt.Create(transform,"CourseWindmill",new Vector3(5.9f,-6.8f,3),new Vector3(3.8f,4.6f,2.3f),selectedWorld);
        }

        public void SetPresentation(WispBootstrap.Mode mode)
        {
            bool gameplay=mode==WispBootstrap.Mode.Playing||mode==WispBootstrap.Mode.Paused;
            foreach(var g in moving) if(g) g.SetActive(gameplay);
            SetSky(mode==WispBootstrap.Mode.GameOver?2:mode==WispBootstrap.Mode.Collection?1:selectedWorld);
        }
        void SetSky(int index)
        {
            if(!skyMaterial) return;
            skyMaterial.SetColor("_Top",index==1?new Color(.15f,.19f,.58f):index==2?new Color(.34f,.22f,.62f):new Color(.045f,.23f,.56f));
            skyMaterial.SetColor("_Bottom",index==1?new Color(.70f,.67f,.95f):index==2?new Color(1,.62f,.46f):new Color(.61f,.83f,.87f));
        }
        public void ApplyWorld(int index,Camera camera)
        {
            selectedWorld=index; SetSky(index);
            foreach(var skin in GetComponentsInChildren<WispCourseArt>(true))skin.Apply(index);
            Color sky=index==1?new Color(.10f,.14f,.34f):index==2?new Color(.98f,.68f,.76f):new Color(.40f,.73f,.98f);
            if(camera) camera.backgroundColor=sky;
            if(index==1) { grass.color=new Color(.25f,.48f,.55f); soil.color=new Color(.30f,.34f,.55f); cloud.color=new Color(.68f,.75f,1f); coral.color=new Color(.52f,.48f,.88f); }
            else if(index==2) { grass.color=new Color(.92f,.48f,.68f); soil.color=new Color(.68f,.38f,.60f); cloud.color=new Color(1f,.85f,.91f); coral.color=new Color(1f,.54f,.48f); }
            else { grass.color=new Color(.42f,.79f,.32f); soil.color=new Color(.70f,.47f,.34f); cloud.color=new Color(1f,.97f,.91f); coral.color=new Color(1f,.43f,.38f); }
        }
        public void SetRunning(bool value) { running = value; }

        public void ResetCourse()
        {
            foreach (var g in moving) if (g) { g.SetActive(false); Destroy(g); }
            moving.Clear();
            timer = 0;
            interval = 1.55f;
            gatesPassed = 0;
        }

        void Update()
        {
            if (!running) return;
            timer += Time.deltaTime;
            if (timer >= interval)
            {
                timer = 0;
                SpawnGate();
                interval = Mathf.Max(1.55f, Random.Range(2.05f,2.42f) - gatesPassed * .012f);
            }

            float speed = CurrentSpeed;
            for (int i=moving.Count-1;i>=0;i--)
            {
                var g = moving[i];
                if (!g) { moving.RemoveAt(i); continue; }
                float previousX = g.transform.position.x;
                g.transform.position += Vector3.left * speed * Time.deltaTime;

                // Award score exactly as the player clears the gate, not when it leaves the screen.
                if (g.name == "Pass Marker" && previousX > player.position.x &&
                    g.transform.position.x <= player.position.x)
                {
                    PassedGate?.Invoke();
                    gatesPassed++;
                    Destroy(g);
                    moving.RemoveAt(i);
                    continue;
                }

                if (g.transform.position.x < -13)
                {
                    Destroy(g);
                    moving.RemoveAt(i);
                }
            }

            for (int i=0;i<scenery.Count;i++)
            {
                var t = scenery[i];
                if (!t) continue;
                float layerSpeed = t.position.z > 6 ? speed * .12f : speed * .22f;
                t.position += Vector3.left * layerSpeed * Time.deltaTime;
                if (t.position.x < -12) t.position = new Vector3(12, t.position.y, t.position.z);
            }
        }

        float CurrentSpeed => BaseSpeed + Mathf.Min(gatesPassed * .10f, 1.8f);

        void SpawnGate()
        {
            float center = Random.Range(-.65f,1.05f);
            float halfGate = GateHeight * .5f;
            float halfGap = GateGap * .5f;
            // The inner faces are exactly GateGap apart. Outer ends extend beyond the play area.
            AddHazard("Top Toy Gate", new Vector3(11, center + halfGap + halfGate, 0),
                new Vector3(.95f,GateHeight,1.5f));
            AddHazard("Bottom Toy Gate", new Vector3(11, center - halfGap - halfGate, 0),
                new Vector3(.95f,GateHeight,1.5f));

            var marker = new GameObject("Pass Marker");
            marker.transform.position = new Vector3(11, center, 2);
            moving.Add(marker);

            var star = new GameObject("Wisp Star");
            star.transform.position=new Vector3(11,center,0f);
            var pickup=star.AddComponent<SphereCollider>(); pickup.radius=.21f; pickup.isTrigger=true;
            var token=WispCourseArt.Create(star.transform,"CourseStar",Vector3.zero,new Vector3(.68f,.68f,.20f),selectedWorld);
            if(!token)token=WispToyArt.MeshPart(star.transform,"Golden star",WispToyArt.Star,Vector3.zero,Vector3.one*.68f,gold).transform;
            token.gameObject.AddComponent<WispToySpin>().speed=35;
            moving.Add(star);

        }

        void AddHazard(string name, Vector3 pos, Vector3 scale)
        {
            var h=new GameObject(name); h.transform.position=pos;
            var collider=h.AddComponent<BoxCollider>(); collider.size=scale;
            bool top=name.StartsWith("Top");
            // Visual geometry is normalized to the exact legacy hitbox. No FBX collider is used.
            var visual=WispCourseArt.Create(h.transform,"CourseGateV3",Vector3.zero,scale,selectedWorld,top);
            if(!visual)visual=WispCourseArt.Create(h.transform,"CourseGate",Vector3.zero,scale,selectedWorld,top);
            if(!visual)WispToyArt.MeshPart(h.transform,"Collision-aligned fallback",WispToyArt.Pillar,Vector3.zero,scale,soil);
            moving.Add(h);
        }

        public void PlayerHit()
        {
            if (!running) return;
            running = false;
            HitPlayer?.Invoke();
        }

        public void PlayerOutOfBounds() => PlayerHit();
        public void CollectStar() => CollectedStar?.Invoke();
    }
}
