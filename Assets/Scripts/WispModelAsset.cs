using UnityEngine;
using System.Collections.Generic;

namespace WispGame
{
    // Imported Blender-authored rig with separate wing pivots and painted continuous body.
    public static class WispModelAsset
    {
        static GameObject prefab;
        static bool atelier;
        static readonly Dictionary<string,Material> paints=new Dictionary<string,Material>();
        static readonly string[] mapNames={"WispBody","MintBody","PipBody"};
        public static Transform Find(Transform parent,string name)
        {
            if(!parent)return null;
            foreach(Transform t in parent.GetComponentsInChildren<Transform>(true))
                if(t.name==name||t.name.Replace('_',' ')==name)return t;
            return null;
        }
        static Material Paint(string key,Color color,float gloss,Texture2D texture=null)
        {
            if(paints.TryGetValue(key,out var existing)&&existing)return existing;
            var shader=Resources.Load<Shader>("Art/WispPaintedToy");
            if(!shader)shader=Shader.Find("Standard");
            var mat=new Material(shader){name=key,color=color};
            if(texture)mat.mainTexture=texture;
            if(mat.HasProperty("_Glossiness"))mat.SetFloat("_Glossiness",gloss);
            paints[key]=mat;return mat;
        }
        public static Transform Create(Transform parent,int index,bool sleepy)
        {
            if(!prefab){prefab=Resources.Load<GameObject>("Art/WispV3");atelier=prefab!=null;if(!prefab)prefab=Resources.Load<GameObject>("Art/WispBird");}
            if(!prefab)return null;
            index=Mathf.Clamp(index,0,2);
            var root=new GameObject("Wisp authored character").transform;root.SetParent(parent,false);
            var obj=Object.Instantiate(prefab,root,false);obj.name="Blender Wisp mesh";
            // Blender front is -Y; Unity's imported FBX forward is +Z. Face the game camera at -Z.
            obj.transform.localRotation=Quaternion.Euler(0,180,0);
            var tex=Resources.Load<Texture2D>("Art/"+(atelier?mapNames[index].Replace("Body","V3Body"):mapNames[index]));
            var color=index==1?new Color(.12f,.60f,.39f):index==2?new Color(.83f,.28f,.43f):new Color(.055f,.38f,.73f);
            foreach(var r in obj.GetComponentsInChildren<Renderer>(true))
            {
                string n=r.gameObject.name.ToLowerInvariant();
                Color c=color;float g=.38f;Texture2D t=null;string key;
                if(n.StartsWith("body")){c=tex?Color.white:color;t=tex;key="Painted body "+index;}
                else if(n.Contains("catchlight")){c=Color.white;g=.75f;key="Catchlight";}
                else if(n.StartsWith("eyewhite")){c=new Color(1,.96f,.89f);g=.54f;key="Eye white";}
                else if(n.StartsWith("socket")){c=new Color(1,.87f,.73f);g=.35f;key="Eye socket";}
                else if(n.StartsWith("irisrim")){c=new Color(.07f,.035f,.025f);g=.70f;key="Iris rim";}
                else if(n.StartsWith("iris")){c=new Color(.34f,.14f,.065f);g=.66f;key="Amber iris";}
                else if(n.StartsWith("charm")){c=new Color(1,.62f,.16f);g=.56f;key="Charm enamel";}
                else if(n.StartsWith("pupil")){c=new Color(.012f,.016f,.03f);g=.85f;key="Pupil";}
                else if(n.Contains("beak")||n.StartsWith("toe")){c=n.Contains("lower")?new Color(.78f,.24f,.04f):new Color(1,.62f,.16f);g=.45f;key=n.Contains("lower")?"Beak shade":"Beak gold";}
                else {if(n.Contains("tail")||n.Contains("wing"))c=Color.Lerp(color,new Color(.08f,.10f,.28f),.2f);key="Feather "+index+" "+(n.Contains("wing")||n.Contains("tail")?"dark":"light");}
                var m=Paint(key,c,g,t);
                var old=r.sharedMaterials;for(int i=0;i<old.Length;i++)old[i]=m;r.sharedMaterials=old;
                if(sleepy&&(n.StartsWith("eyewhite")||n.StartsWith("iris")||n.StartsWith("pupil")||n.Contains("catchlight")))r.gameObject.SetActive(false);
            }
            // Normalize from the imported mesh bounds instead of assuming FBX import units.
            Bounds b=new Bounds();bool first=true;
            foreach(var f in obj.GetComponentsInChildren<MeshFilter>(true))
            {
                if(!f.sharedMesh)continue;var bb=f.sharedMesh.bounds;
                for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2)
                {
                    Vector3 p=root.InverseTransformPoint(f.transform.TransformPoint(bb.center+Vector3.Scale(bb.extents,new Vector3(x,y,z))));
                    if(first){b=new Bounds(p,Vector3.zero);first=false;}else b.Encapsulate(p);
                }
            }
            if(!first&&b.size.y>.001f)
            {
                float scale=1.68f/b.size.y;obj.transform.localScale*=scale;obj.transform.localPosition=-b.center*scale;
            }
            if(sleepy)
            {
                for(int i=-1;i<=1;i+=2)
                    WispToyArt.Blob(root,"Closed eyelid",new Vector3(i*.26f,.18f,-.46f),new Vector3(.30f,.043f,.07f),new Color(.11f,.08f,.15f)).localRotation=Quaternion.Euler(0,0,i*12);
            }
            root.localRotation=Quaternion.Euler(0,-22,0);
            return root;
        }
    }
}
