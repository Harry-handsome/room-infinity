Shader "Room/Motes" {
Properties {_Tint("Tint",Color)=(1,1,1,1) _Volume("Volume",Vector)=(6,3,6,0) _Drift("Drift",Vector)=(0,.05,0,0) _Size("Size",Float)=.01 _Smoke("Smoke",Float)=0 _Src("Src",Float)=1 _Dst("Dst",Float)=1}
SubShader {
Tags {"Queue"="Transparent" "RenderType"="Transparent"}
Blend [_Src] [_Dst] ZWrite Off Cull Off
Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#include "UnityCG.cginc"
#include "Dream.cginc"
float4 _Tint,_Volume,_Drift;float _Size,_Smoke;
struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float fade:TEXCOORD1;float seed:TEXCOORD2;};
v2f vert(appdata_full v){
 float seed=v.texcoord1.x,t=_Time.y;
 float3 c=frac(v.vertex.xyz+_Drift.xyz*t*(.6+.8*seed)/_Volume.xyz);
 float edge=saturate(c.y*6)*saturate((1-c.y)*(_Smoke>.5?1.6:4));
 float3 p=(c-.5)*_Volume.xyz;
 p.xz+=float2(sin(t*.7+seed*40),cos(t*.6+seed*61))*_Drift.w;
 float3 w=mul(unity_ObjectToWorld,float4(p,1)).xyz;
 float grow=_Smoke>.5?.55+1.1*c.y:.45+.9*frac(seed*7.3);
 float a=seed*6.28+t*(seed-.5)*(_Smoke>.5?.7:2);
 float2 k=v.texcoord.xy*2-1;k=float2(k.x*cos(a)-k.y*sin(a),k.x*sin(a)+k.y*cos(a));
 float4 eye=mul(UNITY_MATRIX_V,float4(w,1));eye.xy+=k*_Size*grow;
 v2f o;o.pos=mul(UNITY_MATRIX_P,eye);o.uv=v.texcoord.xy*2-1;o.seed=seed;
 o.fade=edge*saturate((-eye.z-.35)*2)*(_Smoke>.5?1:.55+.45*sin(t*(1+seed*2)+seed*50));return o;
}
float4 frag(v2f i):SV_Target{
 float r=length(i.uv);
 float a=_Smoke>.5?smoothstep(1,.15,r+.55*(noise2(i.uv*2.4+i.seed*30+_Time.y*.2)-.5)):pow(saturate(1-r),2.2);
 return float4(_Tint.rgb,_Tint.a*a*i.fade)*(_Smoke>.5?float4(1,1,1,1):float4(_Tint.a*a*i.fade.xxx,1));
}
ENDCG
}}
}
