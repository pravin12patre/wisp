using UnityEngine;
using System.Collections.Generic;

namespace WispGame
{
    // Original, mesh-based toy silhouettes. Art children never carry colliders.
    public static class WispToyArt
    {
        static readonly Dictionary<Color,Material> materials = new Dictionary<Color,Material>();
        static Mesh star, rock, turf, pillar;
        public static Color Cream = new Color(1,.94f,.82f);
        public static Color Gold = new Color(1,.65f,.08f);
        public static Color Blue = new Color(.12f,.38f,.94f);
        public static Material Clay(Color c)
        {
            if(materials.TryGetValue(c,out var m) && m) return m;
            m = new Material(Resources.Load<Shader>("WispClay") ?? Shader.Find("Standard"));
            m.color=c; if(m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness",.35f);
            materials[c]=m; return m;
        }
        public static GameObject MeshPart(Transform parent,string name,Mesh mesh,Vector3 pos,Vector3 size,Material mat)
        {
            var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            go.transform.SetParent(parent,false); go.transform.localPosition=pos; go.transform.localScale=size;
            go.GetComponent<MeshFilter>().sharedMesh=mesh; go.GetComponent<MeshRenderer>().sharedMaterial=mat;
            return go;
        }
        public static Transform Blob(Transform p,string n,Vector3 at,Vector3 size,Color c)
            => Blob(p,n,at,size,Clay(c));
        public static Transform Blob(Transform p,string n,Vector3 at,Vector3 size,Material m)
            => MeshPart(p,n,WispMeshFactory.SmoothSphere,at,size,m).transform;
        static Vector3 V(float x,float y,float z=0)=>new Vector3(x,y,z);
        public static Color BirdColor(int i) => i==1?new Color(.26f,.72f,.38f):i==2?new Color(.96f,.37f,.58f):Blue;
        public static Transform Bird(Transform parent,int index,bool sleepy=false)
        {
            var imported=WispModelAsset.Create(parent,index,sleepy);
            if(imported)return imported;
            var root=new GameObject("Sculpted Wisp").transform; root.SetParent(parent,false);
            Color c=BirdColor(index), dark=Color.Lerp(c,new Color(.08f,.12f,.40f),.24f);
            // Pear-shaped body, oversized cheek mask, glossy eyes, layered wings and crest.
            Blob(root,"Body",V(0,-.16f),V(1.02f,1.18f,.91f),c);
            Blob(root,"Head",V(.06f,.34f),V(1.30f,1.14f,1.06f),c);
            Blob(root,"Belly",V(.10f,-.20f,-.35f),V(.79f,.84f,.44f),Cream);
            Blob(root,"Face mask",V(.11f,.25f,-.42f),V(1.02f,.84f,.43f),Cream);
            for(int side=-1;side<=1;side+=2)
            {
                float x=.11f+side*.28f;
                Blob(root,"Cheek",V(x,.08f,-.61f),V(.22f,.13f,.055f),new Color(1,.65f,.64f));
                if(sleepy)
                    Blob(root,"Closed eye",V(x,.32f,-.63f),V(.26f,.045f,.055f),new Color(.13f,.12f,.25f)).localRotation=Quaternion.Euler(0,0,side*12);
                else
                {
                    Blob(root,"Eye rim",V(x,.34f,-.59f),V(.33f,.39f,.13f),new Color(.28f,.19f,.25f));
                    Blob(root,"Eye white",V(x,.34f,-.65f),V(.295f,.35f,.13f),Color.white);
                    Blob(root,"Iris",V(x+.035f,.34f,-.718f),V(.235f,.29f,.09f),new Color(.26f,.18f,.39f));
                    Blob(root,"Pupil",V(x+.052f,.35f,-.757f),V(.16f,.21f,.06f),new Color(.035f,.045f,.10f));
                    Blob(root,"Eye glint",V(x+.005f,.42f,-.786f),V(.068f,.085f,.023f),Color.white);
                }
                var wing=new GameObject(side<0?"Wing Left":"Wing Right").transform; wing.SetParent(root,false); wing.localPosition=V(side*.45f,-.16f,-.03f);
                for(int feather=0;feather<3;feather++)
                    Blob(wing,"Feather",V(side*(.17f-feather*.055f),-.045f-feather*.095f,.04f),V(.51f-feather*.07f,.22f,.27f),feather==0?c:dark).localRotation=Quaternion.Euler(0,0,side*(22+feather*10));
                for(int toe=0;toe<2;toe++)
                    Blob(root,"Toe",V(side*.22f+(toe-.5f)*.105f,-.73f,-.12f),V(.20f,.12f,.30f),Gold);
            }
            Blob(root,"Upper beak",V(.20f,.14f,-.69f),V(.28f,.16f,.25f),Gold);
            Blob(root,"Lower beak",V(.20f,.065f,-.68f),V(.20f,.085f,.19f),new Color(.85f,.33f,.06f));
            Blob(root,"Crest sweep",V(-.12f,.91f,.04f),V(.19f,.42f,.20f),c).localRotation=Quaternion.Euler(0,0,48);
            Blob(root,"Crest tip",V(-.31f,.82f,.07f),V(.17f,.30f,.17f),dark).localRotation=Quaternion.Euler(0,0,65);
            Blob(root,"Tail",V(-.47f,-.35f,.31f),V(.48f,.23f,.34f),dark).localRotation=Quaternion.Euler(0,0,28);
            if(index==2) MeshPart(root,"Crown jewel",Star,V(.09f,.99f,-.04f),V(.38f,.38f,.38f),Clay(Gold));
            root.localRotation=Quaternion.Euler(0,-24,0);
            return root;
        }
        public static Mesh Star => star ? star : (star=BuildStar());
        static Mesh BuildStar()
        {
            // Beveled five-point silhouette: front/back caps and three transition rings.
            var verts=new List<Vector3>(); var tris=new List<int>();
            float[] radii={.68f,1,1,.68f}; float[] depths={-.18f,-.07f,.07f,.18f};
            for(int r=0;r<4;r++) for(int i=0;i<10;i++)
            {
                float a=Mathf.PI*.5f+i*Mathf.PI/5; float f=(i%2==0?.5f:.26f)*radii[r];
                verts.Add(V(Mathf.Cos(a)*f,Mathf.Sin(a)*f,depths[r]));
            }
            for(int r=0;r<3;r++) for(int i=0;i<10;i++)
            {
                int a=r*10+i,b=r*10+(i+1)%10,c=a+10,d=b+10;
                tris.AddRange(new[]{a,b,c,b,d,c});
            }
            verts.Add(V(0,0,-.18f)); verts.Add(V(0,0,.18f));
            for(int i=0;i<10;i++){int n=(i+1)%10; tris.AddRange(new[]{40,n,i,41,30+i,30+n});}
            var m=new Mesh{name="Bevel-cut collectible star"};m.SetVertices(verts);m.SetTriangles(tris,0);m.RecalculateNormals();m.RecalculateBounds();return m;
        }
        public static Mesh Pillar => pillar ? pillar : (pillar=BuildPillar());
        static Mesh BuildPillar()
        {
            // Rounded rectangular cross-section with chamfered end rings, within the box collider.
            var v=new List<Vector3>();var t=new List<int>();int n=16;
            float[] ys={-.5f,-.46f,.46f,.5f};float[] rs={.95f,1,1,.95f};
            for(int j=0;j<4;j++)for(int i=0;i<n;i++)
            {
                float a=(i+.5f)*2*Mathf.PI/n;
                float x=Mathf.Cos(a),z=Mathf.Sin(a);
                v.Add(V(Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.28f)*.5f*rs[j],ys[j],Mathf.Sign(z)*Mathf.Pow(Mathf.Abs(z),.28f)*.5f*rs[j]));
            }
            for(int j=0;j<3;j++)for(int i=0;i<n;i++){int a=j*n+i,b=j*n+(i+1)%n;t.AddRange(new[]{a,a+n,b,b,a+n,b+n});}
            v.Add(V(0,.5f,0));v.Add(V(0,-.5f,0));
            for(int i=0;i<n;i++){int k=(i+1)%n;t.AddRange(new[]{64,48+k,48+i,65,i,k});}
            var m=new Mesh{name="Chamfered toy pillar"};m.SetVertices(v);m.SetTriangles(t,0);m.RecalculateNormals();m.RecalculateBounds();return m;
        }
        static Mesh IslandMesh(bool green)
        {
            int n=14; var v=new List<Vector3>();var t=new List<int>();
            float[] ys=green?new[]{-.10f,-.01f,.095f,.12f}:new[]{-1f,-.76f,-.35f,-.06f,0f};
            float[] rs=green?new[]{.39f,.53f,.54f,.43f}:new[]{.10f,.27f,.43f,.49f,.47f};
            for(int j=0;j<ys.Length;j++) for(int i=0;i<n;i++)
            {
                float a=i*2*Mathf.PI/n; float wobble=1+.08f*Mathf.Sin(i*2.7f+j*.8f);
                v.Add(V(Mathf.Cos(a)*rs[j]*wobble,ys[j],Mathf.Sin(a)*rs[j]*wobble));
            }
            for(int j=0;j<ys.Length-1;j++)for(int i=0;i<n;i++)
            {int a=j*n+i,b=j*n+(i+1)%n; t.AddRange(new[]{a,a+n,b,b,a+n,b+n});}
            int last=(ys.Length-1)*n;v.Add(V(0,ys[ys.Length-1],0));v.Add(V(0,ys[0],0));
            for(int i=0;i<n;i++){int k=(i+1)%n;t.AddRange(new[]{v.Count-2,last+k,last+i,v.Count-1,i,k});}
            var m=new Mesh{name=green?"Scalloped grass cap":"Tapered floating rock"};m.SetVertices(v);m.SetTriangles(t,0);m.RecalculateNormals();return m;
        }
        public static Transform Island(Transform parent,Vector3 pos,Vector3 scale,Material soil,Material grass,bool detail=true)
        {
            if(!rock)rock=IslandMesh(false);if(!turf)turf=IslandMesh(true);
            var g=new GameObject("Floating garden").transform;g.SetParent(parent,false);g.localPosition=pos;g.localScale=scale;
            MeshPart(g,"Carved rock",rock,Vector3.zero,Vector3.one,soil);
            MeshPart(g,"Grass overhang",turf,Vector3.zero,Vector3.one,grass);
            if(detail)
            {
                for(int i=0;i<4;i++)
                {
                    float x=-.35f+i*.23f;
                    Blob(g,"Grass tuft",V(x,.065f,-.21f),V(.22f,.13f,.25f),grass);
                    if(i%2==0) { Blob(g,"Flower",V(x,.16f,-.18f),V(.10f,.09f,.09f),new Color(1,.48f,.19f));Blob(g,"Flower heart",V(x,.17f,-.23f),V(.045f,.045f,.03f),Gold); }
                }
            }
            return g;
        }
        public static Transform Cloud(Transform parent,Vector3 pos,float size,Material mat)
        {
            var root=new GameObject("Cloud cluster").transform;root.SetParent(parent,false);root.localPosition=pos;root.localScale=Vector3.one*size;
            for(int i=0;i<5;i++) Blob(root,"Cloud puff",V((i-2)*.37f,Mathf.Sin(i*.9f)*.24f,Mathf.Cos(i)*.15f),V(.85f,.65f+(i%2)*.28f,.65f),mat);
            return root;
        }
        public static void Windmill(Transform parent)
        {
            var g=new GameObject("Toy windmill").transform;g.SetParent(parent,false);g.localPosition=V(.10f,.30f,0);
            Blob(g,"Stucco tower",V(0,.20f),V(.35f,.50f,.34f),new Color(1,.78f,.55f));
            Blob(g,"Rounded roof",V(0,.43f),V(.47f,.23f,.42f),new Color(.91f,.37f,.20f));
            var rotor=new GameObject("Windmill rotor").transform;rotor.SetParent(g,false);rotor.localPosition=V(0,.34f,-.23f);
            for(int i=0;i<4;i++){var blade=new GameObject("Sail").transform;blade.SetParent(rotor,false);blade.localRotation=Quaternion.Euler(0,0,45+90*i);Blob(blade,"Wooden sail",V(0,.32f),V(.15f,.49f,.06f),new Color(.78f,.46f,.25f));}
            Blob(rotor,"Hub",V(0,0,-.04f),V(.14f,.14f,.10f),Gold);rotor.gameObject.AddComponent<WispToySpin>().speed=20;
        }
    }
    public sealed class WispToySpin:MonoBehaviour
    { public float speed=25;void Update(){transform.Rotate(0,0,speed*Time.deltaTime,Space.Self);} }
}
