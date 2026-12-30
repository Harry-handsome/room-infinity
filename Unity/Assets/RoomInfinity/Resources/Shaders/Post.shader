Shader "Room/Post" {
Properties {_MainTex("",2D)="white" {}}
CGINCLUDE
#include "UnityCG.cginc"
#include "Dream.cginc"
sampler2D _MainTex,_Bloom,_Occlusion;sampler2D_float _CameraDepthTexture;
float4 _MainTex_TexelSize,_Lens,_Grade,_Lift;float _Threat,_Exposure,_BloomGain,_Depths;
float3 place(float2 uv){
 float z=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture,float4(uv,0,0)));
 return float3((uv*2-1)*_Lens.xy*z,z);
}
float4 ao(v2f_img i):SV_Target{
 float3 p=place(i.uv);
 if(p.z>28)return 1;
 float2 px=_Lens.zw;
 float3 l=place(i.uv-float2(px.x,0)),r=place(i.uv+float2(px.x,0)),d=place(i.uv-float2(0,px.y)),u=place(i.uv+float2(0,px.y));
 float3 dx=abs(l.z-p.z)<abs(r.z-p.z)?p-l:r-p,dy=abs(d.z-p.z)<abs(u.z-p.z)?p-d:u-p;
 float3 n=normalize(cross(dy,dx));
 float spin=6.283*frac(52.9829*frac(dot(floor(i.uv/(px*2)),float2(.06711,.00584))));
 float sum=0;
 [loop]for(int k=0;k<12;k++){
  float a=spin+k*2.39996,rad=.40*sqrt((k+.6)/12);
  float2 o=float2(cos(a),sin(a))*rad/(_Lens.xy*max(.45,p.z))*.5;
  float3 v=place(i.uv+o)-p;
  float len=length(v)+1e-4;
  sum+=max(0,dot(v,n)/len-.12)*saturate(1.35-len/.55);
 }
 return saturate(1-sum*.21);
}
float4 blur(v2f_img i):SV_Target{
 float z=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,i.uv));
 float sum=0,w=0;
 for(int x=-2;x<=2;x++)for(int y=-2;y<=2;y++){
  float2 uv=i.uv+float2(x,y)*_MainTex_TexelSize.xy;
  float k=saturate(1-abs(LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture,float4(uv,0,0)))-z)*4)+.001;
  sum+=tex2Dlod(_MainTex,float4(uv,0,0)).r*k;w+=k;
 }
 return sum/w;
}
float4 box(float2 uv,float s){
 float4 o=_MainTex_TexelSize.xyxy*float4(-s,-s,s,s);
 return (tex2D(_MainTex,uv+o.xy)+tex2D(_MainTex,uv+o.zy)+tex2D(_MainTex,uv+o.xw)+tex2D(_MainTex,uv+o.zw))*.25;
}
float4 bright(v2f_img i):SV_Target{
 float3 c=min(box(i.uv,1).rgb,5);float m=max(c.r,max(c.g,c.b));
 return float4(c*smoothstep(.78,1.35,m),1);
}
float4 down(v2f_img i):SV_Target{return box(i.uv,1);}
float4 up(v2f_img i):SV_Target{return box(i.uv,.5);}
float4 grade(v2f_img i):SV_Target{
 float2 uv=i.uv,q=uv-.5;
 float3 c=tex2D(_MainTex,uv).rgb;
 float o=lerp(1,tex2D(_Occlusion,uv).r,_Depths);
 c*=lerp(o,1,saturate(dot(c,float3(.3,.59,.11))-.55));
 c+=tex2D(_Bloom,uv).rgb*_BloomGain;
 c*=_Exposure;
 c=c*(1+c*.055)/(1+c*.30);
 c=saturate(c);
 c=lerp(c,c*c*(3-2*c),_Grade.w);
 float g=dot(c,float3(.299,.587,.114));
 c=lerp(g.xxx,c,1.10-.42*_Threat);
 c*=_Grade.rgb;c+=_Lift.rgb*(1-g)*(1-g);
 c=lerp(c,c*float3(.74,.86,1.12),_Threat*.75);
 float beat=.5+.5*sin(_Time.y*7);
 float v=dot(q*float2(1.05,1.15),q*float2(1.05,1.15));
 c*=1-saturate(v*(.62+_Threat*(.80+.25*beat)));
 c+=(hash21(uv*_ScreenParams.xy+frac(_Time.y)*61)-.5)*(.011+.018*_Threat);
 return float4(c,1);
}
ENDCG
SubShader {Cull Off ZWrite Off ZTest Always
Pass{CGPROGRAM
#pragma vertex vert_img
#pragma fragment ao
#pragma target 3.0
ENDCG}
Pass{CGPROGRAM
#pragma vertex vert_img
#pragma fragment blur
#pragma target 3.0
ENDCG}
Pass{CGPROGRAM
#pragma vertex vert_img
#pragma fragment bright
ENDCG}
Pass{CGPROGRAM
#pragma vertex vert_img
#pragma fragment down
ENDCG}
Pass{Blend One One CGPROGRAM
#pragma vertex vert_img
#pragma fragment up
ENDCG}
Pass{CGPROGRAM
#pragma vertex vert_img
#pragma fragment grade
#pragma target 3.0
ENDCG}
}}
