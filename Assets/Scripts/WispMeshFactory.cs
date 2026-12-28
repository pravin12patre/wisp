using UnityEngine;

namespace WispGame
{
    /// <summary>Reusable smooth, high-resolution procedural toy mesh primitives.</summary>
    public static class WispMeshFactory
    {
        static Mesh sphere;
        public static Mesh SmoothSphere
        {
            get { if (!sphere) sphere=BuildSphere(20,28); return sphere; }
        }
        static Mesh BuildSphere(int rings,int segments)
        {
            var vertices=new Vector3[(rings+1)*(segments+1)];
            var normals=new Vector3[vertices.Length];
            var uv=new Vector2[vertices.Length];
            for(int y=0;y<=rings;y++)
            {
                float v=y/(float)rings;
                float phi=v*Mathf.PI;
                for(int x=0;x<=segments;x++)
                {
                    float u=x/(float)segments;
                    float theta=u*Mathf.PI*2f;
                    Vector3 n=new Vector3(Mathf.Sin(phi)*Mathf.Cos(theta),Mathf.Cos(phi),Mathf.Sin(phi)*Mathf.Sin(theta));
                    int index=y*(segments+1)+x;
                    vertices[index]=n*.5f; normals[index]=n; uv[index]=new Vector2(u,v);
                }
            }
            var triangles=new int[rings*segments*6];
            int ti=0;
            for(int y=0;y<rings;y++) for(int x=0;x<segments;x++)
            {
                int a=y*(segments+1)+x, b=a+segments+1;
                triangles[ti++]=a; triangles[ti++]=a+1; triangles[ti++]=b;
                triangles[ti++]=a+1; triangles[ti++]=b+1; triangles[ti++]=b;
            }
            var mesh=new Mesh { name="WISP Smooth Toy Sphere" };
            mesh.vertices=vertices; mesh.normals=normals; mesh.uv=uv; mesh.triangles=triangles;
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
