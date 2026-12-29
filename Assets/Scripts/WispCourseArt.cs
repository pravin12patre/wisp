using UnityEngine;
using System.Collections.Generic;

namespace WispGame
{
    // Original Blender-authored props. Geometry is visual-only: physics remains on course roots.
    public sealed class WispCourseArt : MonoBehaviour
    {
        static readonly Dictionary<string,GameObject> assets=new Dictionary<string,GameObject>();
        static readonly Dictionary<string,Material> materials=new Dictionary<string,Material>();
        readonly List<Renderer> renderers=new List<Renderer>();
        readonly List<string[]> slots=new List<string[]>();
        public static Transform Create(Transform parent,string asset,Vector3 position,Vector3 size,int world,bool flip=false)
        {
            if(!assets.TryGetValue(asset,out var prefab))
            { prefab=Resources.Load<GameObject>("Art/"+asset);assets[asset]=prefab; }
            if(!prefab)return null;
            var root=new GameObject(asset).transform;root.SetParent(parent,false);root.localPosition=position;
            var child=Instantiate(prefab,root,false).transform;
            child.localRotation=Quaternion.Euler(0,180,0);
            Bounds b=new Bounds();bool first=true;
            foreach(var f in child.GetComponentsInChildren<MeshFilter>(true))
            {
                if(!f.sharedMesh)continue;
                var bb=f.sharedMesh.bounds;
                for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2)
                {
                    var p=root.InverseTransformPoint(f.transform.TransformPoint(bb.center+Vector3.Scale(bb.extents,new Vector3(x,y,z))));
                    if(first){b=new Bounds(p,Vector3.zero);first=false;}else b.Encapsulate(p);
                }
            }
            if(first||Mathf.Min(b.size.x,b.size.y,b.size.z)<.0001f)
            { Destroy(root.gameObject);return null; }
            // Scale the wrapper, not individual imported pieces: the named windmill pivot stays intact.
            var normalized=new GameObject("Bounds normalization").transform;normalized.SetParent(root,false);
            child.SetParent(normalized,false);
            normalized.localScale=new Vector3(size.x/b.size.x,size.y/b.size.y,size.z/b.size.z);
            normalized.localPosition=-Vector3.Scale(b.center,normalized.localScale);
            if(flip)root.localRotation=Quaternion.Euler(0,0,180);
            foreach(var c in root.GetComponentsInChildren<Collider>(true)){c.enabled=false;Destroy(c);}
            var skin=root.gameObject.AddComponent<WispCourseArt>();
            foreach(var r in child.GetComponentsInChildren<Renderer>(true))
            {
                var names=new string[r.sharedMaterials.Length];
                for(int i=0;i<names.Length;i++)names[i]=r.sharedMaterials[i]?r.sharedMaterials[i].name:"Unknown";
                skin.renderers.Add(r);skin.slots.Add(names);
            }
            skin.Apply(world);
            var rotor=WispModelAsset.Find(child,"WindmillRotor");
            if(rotor)rotor.gameObject.AddComponent<WispRotor>();
            return root;
        }
        public void Apply(int world)
        {
            for(int j=0;j<renderers.Count;j++)
            {
                if(!renderers[j])continue;
                var m=new Material[slots[j].Length];
                for(int i=0;i<m.Length;i++)m[i]=Paint(slots[j][i],world);
                renderers[j].sharedMaterials=m;
            }
        }
        static Material Paint(string name,int world)
        {
            string n=name.ToLowerInvariant(),key=n+":"+world;
            if(materials.TryGetValue(key,out var cached)&&cached)return cached;
            Color c=new Color(.73f,.55f,.40f);float gloss=.24f;
            if(n.Contains("rock"))
            {
                c=world==1?new Color(.39f,.39f,.63f):world==2?new Color(.73f,.41f,.59f):new Color(.55f,.32f,.22f);
                if(n.Contains("light"))c=Color.Lerp(c,Color.white,.08f);if(n.Contains("dark"))c=Color.Lerp(c,new Color(.20f,.13f,.22f),.13f);
            }
            else if(n.Contains("grass"))
            {
                c=world==1?new Color(.30f,.62f,.63f):world==2?new Color(.92f,.47f,.68f):new Color(.36f,.59f,.18f);
                if(n.Contains("light"))c=Color.Lerp(c,new Color(1,.95f,.65f),.25f);if(n.Contains("dark"))c*=.73f;
            }
            else if(n.Contains("leaf"))c=new Color(.19f,.47f,.24f);
            else if(n.Contains("pebble"))c=new Color(.80f,.68f,.51f);
            else if(n.Contains("gold")||n.Contains("honey enamel")){c=new Color(1,.68f,.13f);gloss=.57f;}
            else if(n.Contains("stucco"))c=new Color(1,.84f,.60f);
            else if(n.Contains("roof"))c=new Color(.92f,.39f,.24f);
            else if(n.Contains("wood"))c=new Color(.61f,.36f,.18f);
            else if(n.Contains("window")){c=new Color(.15f,.38f,.56f);gloss=.53f;}
            else if(n.Contains("cloud"))c=world==1?new Color(.72f,.76f,1):world==2?new Color(1,.82f,.91f):new Color(.93f,.94f,1);
            else if(n.Contains("flower")&&n.Contains("cream"))c=new Color(1,.76f,.24f);
            else if(n.Contains("coral")||n.Contains("flower"))c=new Color(1,.47f,.45f);
            else if(n.Contains("honey"))c=new Color(1,.79f,.29f);
            c.a=1;
            var shader=Resources.Load<Shader>("WispClay") ?? Shader.Find("Standard");
            var m=new Material(shader){name="WISP "+name,color=c};
            if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",gloss);
            materials[key]=m;return m;
        }
    }
    public sealed class WispRotor:MonoBehaviour
    {
        void Update()
        {
            if(WispBootstrap.Instance&&WispBootstrap.Instance.State==WispBootstrap.Mode.Playing)
                transform.Rotate(Vector3.forward,22f*Time.deltaTime,Space.World);
        }
    }
}
