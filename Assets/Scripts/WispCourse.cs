using UnityEngine;
using System.Collections.Generic;

namespace WispGame
{
    public sealed class WispCourse : MonoBehaviour
    {
        public System.Action HitPlayer, CollectedStar, PassedGate;
        readonly List<GameObject> moving = new List<GameObject>();
        Transform player;
        Material grass, coral, soil, gold, cloud;
        float timer, interval = 2.35f;
        bool running;
        const float Speed = 4.6f;

        Material Mat(Color c)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            m.color = c; return m;
        }

        public void Initialize(Transform p)
        {
            player = p;
            grass = Mat(new Color(.42f,.79f,.32f));
            soil = Mat(new Color(.70f,.47f,.34f));
            coral = Mat(new Color(1f,.43f,.38f));
            gold = Mat(new Color(1f,.73f,.13f));
            cloud = Mat(new Color(1f,.97f,.91f));
            BuildBackdrop();
        }

        GameObject Make(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat, bool collider = true)
        {
            var g = GameObject.CreatePrimitive(type);
            g.name = name; g.transform.position = pos; g.transform.localScale = scale;
            g.GetComponent<Renderer>().material = mat;
            if (!collider) Destroy(g.GetComponent<Collider>());
            return g;
        }

        void BuildBackdrop()
        {
            // Stationary toy scenery: deliberately excluded from the moving obstacle list.
            for (int i=0;i<9;i++)
            {
                float x = -8 + i * 2.1f;
                Make("Puffy Cloud", PrimitiveType.Sphere, new Vector3(x, Random.Range(2.8f,6.4f), 7), new Vector3(2.0f,.55f,.25f), cloud, false);
            }
            for (int i=0;i<6;i++)
            {
                float x = Random.Range(-8f,8f), y = Random.Range(-5f,5f);
                Make("Floating Toy Island", PrimitiveType.Cylinder, new Vector3(x,y,5), new Vector3(Random.Range(1.2f,2.2f),.38f,.7f), soil, false);
                Make("Soft Grass Top", PrimitiveType.Cylinder, new Vector3(x,y+.32f,4.98f), new Vector3(1.7f,.10f,.7f), grass, false);
            }
        }

        public void SetRunning(bool value) { running = value; }

        public void ResetCourse()
        {
            foreach (var g in moving) if (g) Destroy(g);
            moving.Clear(); timer = 0; interval = 2.35f;
        }

        void Update()
        {
            if (!running) return;
            timer += Time.deltaTime;
            if (timer >= interval)
            {
                timer = 0;
                interval = Random.Range(2.05f,2.55f);
                SpawnGate();
            }

            for (int i=moving.Count-1;i>=0;i--)
            {
                var g = moving[i];
                if (!g) { moving.RemoveAt(i); continue; }
                g.transform.position += Vector3.left * Speed * Time.deltaTime;
                if (g.transform.position.x < -13)
                {
                    if (g.name == "Pass Marker") PassedGate?.Invoke();
                    Destroy(g); moving.RemoveAt(i);
                }
            }
        }

        void SpawnGate()
        {
            float center = Random.Range(-.8f,1.6f);
            const float gap = 3.4f;
            AddHazard("Top Toy Gate", new Vector3(11, center + gap/2 + 3.4f, 0), new Vector3(.95f,3.5f,1.5f));
            AddHazard("Bottom Toy Gate", new Vector3(11, center - gap/2 - 3.4f, 0), new Vector3(.95f,3.5f,1.5f));
            var marker = new GameObject("Pass Marker");
            marker.transform.position = new Vector3(11, center, 2);
            moving.Add(marker);
            var star = Make("Wisp Star", PrimitiveType.Sphere, new Vector3(11,center,.8f), new Vector3(.42f,.42f,.42f), gold);
            star.tag = "WispStar";
            star.GetComponent<Collider>().isTrigger = true;
            moving.Add(star);
        }

        void AddHazard(string name, Vector3 pos, Vector3 scale)
        {
            var h = Make(name, PrimitiveType.Cube, pos, scale, coral);
            h.GetComponent<Collider>().isTrigger = false;
            moving.Add(h);
        }

        public void PlayerHit() { if (running) { running = false; HitPlayer?.Invoke(); } }
        public void PlayerOutOfBounds() => PlayerHit();
        public void CollectStar() => CollectedStar?.Invoke();
    }
}
