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
        Material grass, coral, soil, gold, cloud, mint;
        float timer, interval = 1.55f;
        bool running;
        int gatesPassed;
        const float BaseSpeed = 4.6f;
        const float GateGap = 3.4f;
        const float GateHeight = 5.2f;

        Material Mat(Color c)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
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

        GameObject Make(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat, bool collider = true)
        {
            var g = GameObject.CreatePrimitive(type);
            g.name = name;
            g.transform.position = pos;
            g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider) Destroy(g.GetComponent<Collider>());
            return g;
        }

        void BuildBackdrop()
        {
            // Two parallax layers give the playfield motion without adding physics work.
            for (int i=0;i<8;i++)
            {
                float x = -8 + i * 2.35f;
                var c = Make("Puffy Cloud", PrimitiveType.Sphere,
                    new Vector3(x, Random.Range(2.8f,6.2f), 7),
                    new Vector3(Random.Range(1.5f,2.2f),.48f,.22f), cloud, false);
                scenery.Add(c.transform);
            }
            for (int i=0;i<6;i++)
            {
                float x = Random.Range(-8f,8f), y = Random.Range(-5f,5f);
                var island = Make("Floating Toy Island", PrimitiveType.Cylinder,
                    new Vector3(x,y,5), new Vector3(Random.Range(1.2f,2.2f),.38f,.7f), soil, false);
                scenery.Add(island.transform);
                Make("Soft Grass Top", PrimitiveType.Cylinder,
                    new Vector3(x,y+.32f,4.98f), new Vector3(1.7f,.10f,.7f), grass, false);
            }
        }

        public void ApplyWorld(int index,Camera camera)
        {
            Color sky=index==1?new Color(.10f,.14f,.34f):index==2?new Color(.98f,.68f,.76f):new Color(.40f,.73f,.98f);
            if(camera) camera.backgroundColor=sky;
            if(index==1) { grass.color=new Color(.25f,.48f,.55f); soil.color=new Color(.30f,.34f,.55f); cloud.color=new Color(.68f,.75f,1f); coral.color=new Color(.52f,.48f,.88f); }
            else if(index==2) { grass.color=new Color(.92f,.48f,.68f); soil.color=new Color(.68f,.38f,.60f); cloud.color=new Color(1f,.85f,.91f); coral.color=new Color(1f,.54f,.48f); }
            else { grass.color=new Color(.42f,.79f,.32f); soil.color=new Color(.70f,.47f,.34f); cloud.color=new Color(1f,.97f,.91f); coral.color=new Color(1f,.43f,.38f); }
        }
        public void SetRunning(bool value) { running = value; }

        public void ResetCourse()
        {
            foreach (var g in moving) if (g) Destroy(g);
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

            var star = Make("Wisp Star", PrimitiveType.Sphere, new Vector3(11,center,.8f),
                new Vector3(.42f,.42f,.42f), gold);
            star.GetComponent<Collider>().isTrigger = true;
            moving.Add(star);

            // A small mint cap makes each obstacle read as a soft toy gate.
            var capTop = Make("Mint Gate Cap", PrimitiveType.Sphere,
                new Vector3(11, center + halfGap + .12f, -.05f),
                new Vector3(1.12f,.25f,1.55f), mint, false);
            var capBottom = Make("Mint Gate Cap", PrimitiveType.Sphere,
                new Vector3(11, center - halfGap - .12f, -.05f),
                new Vector3(1.12f,.25f,1.55f), mint, false);
            moving.Add(capTop);
            moving.Add(capBottom);
        }

        void AddHazard(string name, Vector3 pos, Vector3 scale)
        {
            var h = Make(name, PrimitiveType.Cube, pos, scale, coral);
            h.GetComponent<Collider>().isTrigger = false;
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