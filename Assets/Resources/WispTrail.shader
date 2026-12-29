Shader "WISP/Trail" {
 SubShader { Tags { "Queue"="Transparent" "RenderType"="Transparent" } Blend SrcAlpha One ZWrite Off Cull Off
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct app { float4 vertex:POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; };
 struct v2f { float4 pos:SV_POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; };
 v2f vert(app v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.color=v.color;o.uv=v.uv;return o;}
 fixed4 frag(v2f i):SV_Target { fixed4 c=i.color; c.a*=saturate(1-abs(i.uv.y*2-1));return c; }
 ENDCG }
 }
}
