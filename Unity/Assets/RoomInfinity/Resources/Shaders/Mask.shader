Shader "Room/Mask" {
SubShader {Cull Off ZWrite On ZTest LEqual Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct v2f{float4 pos:SV_POSITION;float4 color:COLOR;};
v2f vert(appdata_full v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.color=v.color;return o;}
// Eyes and teeth stay lit so the grin reads inside the shadow.
float4 frag(v2f i):SV_Target{
 float light=dot(i.color.rgb,float3(.3,.59,.11));
 return i.color.a>=.85&&light>.7?float4(.12,0,0,1):float4(1,0,0,1);
}
ENDCG
}}
}
