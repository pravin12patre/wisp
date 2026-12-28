using UnityEngine;

namespace WispGame
{
    public sealed class WispSparkle:MonoBehaviour
    {
        Vector3 velocity;
        float remaining;
        public static void Burst(Vector3 center,Color color,int count)
        {
            for(int i=0;i<count;i++)
            {
                float a=i*Mathf.PI*2/count;
                var p=WispToyArt.MeshPart(null,"Wisp sparkle",WispToyArt.Star,center,Vector3.one*.16f,WispToyArt.Clay(color));
                var s=p.AddComponent<WispSparkle>();
                s.velocity=new Vector3(Mathf.Cos(a),Mathf.Sin(a),-.2f)*2.4f;
                s.remaining=.43f;
            }
        }
        void Update()
        {
            remaining-=Time.unscaledDeltaTime;
            if(remaining<=0){Destroy(gameObject);return;}
            transform.position+=velocity*Time.unscaledDeltaTime;
            velocity*=Mathf.Exp(-Time.unscaledDeltaTime*3);
            transform.Rotate(0,0,Time.unscaledDeltaTime*160);
            transform.localScale=Vector3.one*.16f*Mathf.Clamp01(remaining/.20f);
        }
    }
}
