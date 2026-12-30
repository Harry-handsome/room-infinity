Shader "Room/Nightmare" {
Properties {_Tint("Tint",Color)=(1,1,1,1) _Hand("Hand",Float)=0}
SubShader {
Tags {"RenderType"="Opaque" "Queue"="Geometry+50"}
Cull Off
Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
#include "Dream.cginc"
float4 _Tint;float _Hand;
struct v2f{float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float4 color:COLOR;float3 local:TEXCOORD2;};
v2f vert(appdata_full v){
 float4 paint=lerp(v.color,_Tint,_Hand);
 float3 l=v.vertex.xyz;
 if(_Hand<.5&&paint.a<.85){
  float t=_Time.y;
  float rise=saturate((length(l.xy)-.42)*1.6);
  float lick=noise3(float3(l.x*4.1,l.y*3.2-t*2.7,l.z*4+t*.6))-.5;
  l+=v.normal*lick*(.05+.20*rise);
  l.y+=rise*(.05+.10*lick);l.x+=rise*.075*sin(t*3.3+l.y*5);
 }
 v2f o;o.pos=UnityObjectToClipPos(float4(l,1));o.w=mul(unity_ObjectToWorld,float4(l,1)).xyz;
 o.n=UnityObjectToWorldNormal(v.normal);o.color=paint;o.local=lerp(l,l*.31,_Hand);return o;
}
float4 frag(v2f i):SV_Target{
 float3 n=normalize(i.n),view=normalize(_WorldSpaceCameraPos-i.w);
 if(dot(n,view)<0)n=-n;
 float facingEye=saturate(dot(n,view)),rim=1-facingEye;
 float3 l=i.local,c=i.color.rgb;
 float shade=.62+.38*saturate(dot(n,normalize(float3(-.35,.8,.2)))+.35);
 if(_Hand<.5&&i.color.a>=.85){
  float bright=saturate(dot(c,float3(.3,.59,.11))*1.25-.35);
  return float4(c*shade*(.80+.95*bright)+float3(.35,.09,.02)*rim*rim,1);
 }
 float t=_Time.y;
 float flow=fbm3(float3(l.x*3.6,l.y*2.7-t*1.15,l.z*3.6));
 float vein=abs(noise3(float3(l.x*6.3,l.y*5-t*.75,l.z*6.3))-.5)*2;
 float heat=saturate(facingEye*.82+.55*(flow-.42)+(_Hand>.5?.05:0));
 float3 ember=float3(.36,.035,.03),fire=float3(1.35,.36,.05),core=float3(1.75,1.18,.36);
 float3 f=heat<.5?lerp(ember,fire,smoothstep(.10,.5,heat)):lerp(fire,core,smoothstep(.5,1,heat));
 f=lerp(f,c*1.42,.42);
 f*=shade*(.72+.42*flow);
 f=lerp(f*float3(.42,.20,.22),f,smoothstep(.03,.24,vein+.25*facingEye));
 f+=float3(1.3,.30,.04)*pow(rim,2.6)*(.55+.5*flow);
 return float4(f,1);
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
