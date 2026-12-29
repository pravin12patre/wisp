Shader "WISP/PaintedToy" {
 Properties { _MainTex ("Paint", 2D) = "white" {} _Color ("Tint", Color) = (1,1,1,1) _Glossiness ("Smoothness", Range(0,1)) = 0.4 }
 SubShader { Tags { "RenderType"="Opaque" } LOD 200
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows
 #pragma target 3.0
 sampler2D _MainTex; fixed4 _Color; half _Glossiness;
 struct Input { float2 uv_MainTex; };
 void surf(Input IN, inout SurfaceOutputStandard o) { fixed4 c=tex2D(_MainTex,IN.uv_MainTex)*_Color; o.Albedo=c.rgb; o.Metallic=0; o.Smoothness=_Glossiness; o.Alpha=1; }
 ENDCG
 } FallBack "Diffuse"
}
