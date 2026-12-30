Shader "Room/Mist" {
Properties {_Brittle("Brittle",Float)=0 _Wear("Wear",Float)=0}
SubShader {
Tags {"RenderType"="Opaque" "Queue"="Geometry+20"}
AlphaToMask On
Pass {
Tags {"LightMode"="Always"}
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
#include "Dream.cginc"
float _Brittle,_Wear;float4 _Hunter;
struct v2f{float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float3 q:TEXCOORD2;float low:TEXCOORD3;};
v2f vert(appdata_base v){
 v2f o;float3 w=mul(unity_ObjectToWorld,v.vertex).xyz,n=UnityObjectToWorldNormal(v.normal);
 float3 q=w-unity_ObjectToWorld._m03_m13_m23;
 float t=_Time.y*.13;
 float puff=noise3(q*2.6+t)*.6+noise3(q*6.1-t*1.7)*.4;
 w+=n*(puff-.42)*.20*(q.y>-.09?.35:1);
 w+=(hash33(floor(q*3))-.5)*.05*_Wear*sin(_Time.y*46);
 o.w=w;o.n=n;o.q=q;o.low=q.y;o.pos=mul(UNITY_MATRIX_VP,float4(w,1));return o;
}
float4 frag(v2f i):SV_Target{
 float3 n=normalize(i.n),view=normalize(_WorldSpaceCameraPos-i.w);
 float a=fbm3(i.q*3.1+_Time.y*.05),b=noise3(i.q*13);
 n=normalize(n+(float3(a,noise3(i.q*3.1+9),b)-.5)*.75);
 float rim=1-saturate(dot(normalize(i.n),view));
 float sun=saturate(dot(n,normalize(float3(-.5,.78,.34)))*.62+.38);
 float3 dark=float3(.20,.19,.47),lightC=float3(1.0,.95,1.06);
 float3 c=lerp(dark,lightC,sun*(.72+.4*a))*(.80+.25*b);
 c=lerp(c,float3(.50,.27,.66),smoothstep(-.05,-.75,i.low)*.72);
 c+=float3(.42,.36,.75)*pow(rim,3)*.55;
 if(_Brittle>.5){
  c=lerp(c*float3(.40,.33,.46),float3(.85,.24,.10),smoothstep(-.1,-.62,i.low)*(.45+.4*_Wear));
  float2 g=i.q.xz*1.9+(a-.5)*1.3;
  float crack=abs(noise2(g*.95+3)-.5)+.09*smoothstep(.62,.36,noise2(g*.6+20))*(1-_Wear);
  float beat=.75+.25*sin(_Time.y*5);
  float line_=smoothstep(.016+.05*_Wear,.002,crack);
  c+=float3(2.0,.32,.10)*line_*(.8+1.8*_Wear)*beat+float3(.5,.06,.03)*_Wear;
 }
 float3 to=_Hunter.xyz-i.w;float near=_Hunter.w/(1+dot(to,to)*.16);
 c+=float3(1.25,.42,.10)*near*saturate(dot(n,normalize(to))*.7+.3);
 c=lerp(float3(.13,.10,.33),c,exp(-max(0,length(_WorldSpaceCameraPos-i.w)-9)*.022));
 float soft=saturate((1-rim)*3.4+(b-.5)*.9);
 return float4(c,soft);
}
ENDCG
}
Pass {
Tags {"LightMode"="ShadowCaster"}
CGPROGRAM
#pragma vertex v
#pragma fragment f
#pragma multi_compile_shadowcaster
#include "UnityCG.cginc"
struct s{V2F_SHADOW_CASTER;};
s v(appdata_base v){s o;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)return o;}
float4 f(s i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
ENDCG
}
}}
