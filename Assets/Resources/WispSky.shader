Shader "WISP/SkyGradient" {
 Properties { _Top ("Top", Color) = (0.12,0.4,0.96,1) _Bottom ("Bottom", Color) = (0.88,0.82,0.98,1) }
 SubShader { Tags { "Queue"="Background" "RenderType"="Opaque" } Cull Off ZWrite Off
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 fixed4 _Top, _Bottom;
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
 v2f vert(appdata_base v) { v2f o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord.xy; return o; }
 fixed4 frag(v2f i):SV_Target { return lerp(_Bottom,_Top,smoothstep(0,1,i.uv.y)); }
 ENDCG }
 }
}
