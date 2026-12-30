Shader "Room/Nebula" {
SubShader {
Tags {"Queue"="Geometry+400" "RenderType"="Background"}
Cull Off ZWrite Off
Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
#include "Dream.cginc"
float _Gloom;
struct v2f{float4 pos:SV_POSITION;float3 w:TEXCOORD0;};
v2f vert(float4 v:POSITION){v2f o;o.pos=UnityObjectToClipPos(v);o.w=mul(unity_ObjectToWorld,v).xyz;return o;}
float3 stars(float3 d,float scale,float rare,float size){
 float3 q=d*scale,cell=floor(q),f=frac(q)-.5;
 float3 h=hash33(cell);
 float pick=smoothstep(rare,1,hash31(cell+17.3));
 float r=length(f-(h-.5)*.55);
 float twinkle=.72+.28*sin(_Time.y*(1+3*h.x)+h.y*40);
 float3 tone=lerp(float3(.62,.74,1.25),float3(1.25,.98,.76),smoothstep(.35,.95,h.z));
 float core=smoothstep(size,0,r);
 return tone*pick*twinkle*(core*core*2.6+.05*smoothstep(size*4,0,r));
}
float4 frag(v2f i):SV_Target{
 float3 d=normalize(i.w-_WorldSpaceCameraPos);
 float a=_Time.y*.0035;float3 e=d;e.xz=mul(float2x2(cos(a),-sin(a),sin(a),cos(a)),d.xz);
 float3 axis=normalize(float3(.74,.55,-.30));
 float warp=fbm3(e*2.1+4);
 float b=dot(e,axis)+(warp-.5)*.42;
 float band=exp(-b*b*13);
 float cloud=fbm3(e*4.3+warp*1.7);
 float fine=fbm3(e*11+cloud*2);
 float lane=smoothstep(.46,.66,fbm3(e*6.1+19))*exp(-b*b*46);
 float3 c=lerp(float3(.018,.026,.095),float3(.055,.085,.27),saturate(.55+.6*e.y+.35*(cloud-.5)));
 c+=float3(.12,.15,.50)*smoothstep(.40,.72,cloud)*(.26+.8*band);
 c+=float3(.58,.17,.60)*band*smoothstep(.36,.74,cloud*.65+fine*.42);
 c+=float3(.95,.45,.52)*pow(band,2.4)*smoothstep(.45,.78,fine)*.72;
 c+=float3(1.05,.78,.62)*pow(band,5)*(.10+.42*fine*cloud);
 float side=fbm3(e*2.7+31);
 c+=float3(.06,.36,.46)*smoothstep(.54,.76,side)*.55;
 c*=1-.66*lane;
 float veil=1-.45*lane;
 c+=stars(e,58,.90,.10)*1.5*veil+stars(e,118,.86,.15)*.85*veil+stars(e,205,.72,.24)*(.28+.75*band)*veil;
 c=lerp(c,dot(c,float3(.3,.5,.2))*float3(.75,.42,.62),_Gloom*.72)*(1-.45*_Gloom);
 return float4(c,1);
}
ENDCG
}}
}
