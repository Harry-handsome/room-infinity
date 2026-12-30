Shader "Room/Study" {
Properties { _Writing("Inscription",2D)="black" {} _Phase("Phase",Float)=1 _Glow("Glow",Float)=1 }
SubShader {
Tags {"RenderType"="Opaque" "Queue"="Geometry"}
Cull Off
CGINCLUDE
#include "UnityCG.cginc"
#include "AutoLight.cginc"
#include "Lighting.cginc"
#include "../Resources/Shaders/Dream.cginc"
sampler2D _Writing,_Shade;
float _Cellar,_Phase,_Door,_Unlocked,_Brick,_Ruin,_Glow,_Gloom,_Reach;
float4 _Seat,_ShadeAt;
struct v2f {
 float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float4 color:COLOR;float3 local:TEXCOORD2;
 UNITY_SHADOW_COORDS(3)
};
v2f vert(appdata_full v){
 v2f o;UNITY_INITIALIZE_OUTPUT(v2f,o);
 o.pos=UnityObjectToClipPos(v.vertex);o.w=mul(unity_ObjectToWorld,v.vertex).xyz;
 o.n=UnityObjectToWorldNormal(v.normal);o.color=v.color;o.local=v.vertex.xyz;
 UNITY_TRANSFER_SHADOW(o,v.texcoord1.xy);
 return o;
}
// The first night has broken walls. Returns the distance to the torn edge.
float tear(float3 p){
 if(_Ruin<.5||_Phase>1.5)return 50;
 float edge=50,x=p.x;
 float jag=.21*abs(frac(x*2.5)*2-1)+.34*(hash21(float2(floor(x*2.4),0))-.5);
 float height=3.98-.26*abs(x)+jag+.34*sin(x*3);
 if(x>1.20&&x<3.93)height=max(height,3.24+jag);
 if(abs(x-.34)<.95)height=max(height,3.53+jag);
 if(p.z>2.72||abs(p.x)>3.48){
  edge=height-p.y;clip(edge);
  float crack=abs(x-1.05-.22*(p.y-3.3)-.1*abs(frac(p.y*2.9)*2-1));
  if(p.y>3.13)clip(crack-.23*(p.y-3.13));
 }
 if(abs(p.x)>3.7)clip(p.z-1.72+.38*floor((4-p.y)*1.6)+jag);
 if(p.y<.28)clip(p.z+1.36+jag+.31*sin(4*x));
 return edge;
}
float finger(float2 p,float2 a,float2 b,float r){
 float2 d=b-a;float h=saturate(dot(p-a,d)/dot(d,d));
 return length(p-a-d*h)-r*(1.15-.75*h);
}
// The nightmare's silhouette, projected from the desk lamp onto the far wall.
float menace(float3 p){
 if(_Cellar>.5||_ShadeAt.w<.01||p.z<1.7)return 0;
 float2 q=(p.xy-_ShadeAt.xy)/_ShadeAt.z;
 float2 uv=q*.5+.5;
 float m=0;
 if(all(abs(q)<1))m=tex2Dlod(_Shade,float4(uv,0,1.5)).r;
 if(_Reach>.01){
  float d=9;
  for(int j=0;j<2;j++){
   float s=j*2-1;
   float2 wrist=float2(s*(5.1-2.9*_Reach),2.05+.1*sin(_Time.y*1.7+j));
   d=min(d,finger(p.xy,wrist+float2(s*2.8,-.7),wrist,.3));
   for(int k=0;k<4;k++){
    float2 tip=wrist+float2(-s*(.95-.13*abs(k-1.3)),.62-.41*k+.07*sin(_Time.y*3.1+k*1.7+j*2));
    d=min(d,finger(p.xy,wrist+float2(-s*.12,.24-.16*k),tip,.105));
   }
  }
  m=max(m,(1-smoothstep(-.02,.1,d))*saturate(_Reach*2));
 }
 return m*_ShadeAt.w;
}
struct Skin {float3 color,n;float gloss,shine,emit,cloth;};
// Torn bricks and rubble.
Skin rubble(v2f i,float3 n){
 Skin s=(Skin)0;float3 p=i.local;
 float grit=noise3(p*float3(5,3,4)*3+_Brick)*.6+noise3(p*41)*.4*far01(p,55);
 s.color=lerp(float3(.25,.12,.15),float3(.62,.30,.19),frac(_Brick*.726))*(.68+.55*grit);
 s.n=relief(i.w,n,grit,.012*far01(p,14));s.gloss=9;s.shine=.05;return s;
}
Skin study(v2f i,float3 n){
 Skin s=(Skin)0;s.emit=i.color.a;
 float3 c=i.color.rgb,p=i.local;
 float2 q=facing(p,n);
 float crisp=far01(p,55),mid=far01(p,14);
 float brass=smoothstep(.17,.07,distance(c,float3(.902,.678,.325)))+smoothstep(.12,.05,distance(c,float3(1,.859,.529)));
 float trim=smoothstep(.10,.04,distance(c,float3(.788,.643,.396)));
 float paper=smoothstep(.10,.04,distance(c,float3(.878,.80,.627)));
 float leaf=smoothstep(.02,.07,c.g-max(c.r,c.b))*step(p.y,1.25);
 float red=smoothstep(.11,.17,c.r-c.g)*smoothstep(.10,.05,abs(c.g-c.b));
 float rug=red*step(p.y,.075)*step(.5,n.y);
 float paperwall=red*step(4.2,max(abs(p.x),p.z+.35))*(1-rug);
 float wood=saturate(1-brass-paper-leaf-red);
 float swirl=noise2(q*float2(2.3,17)+3.1),line_=noise2(q*float2(5,74));
 float rings=sin((q.y*31+swirl*7.5)*2.2)*.5+.5;
 float grain=swirl*.46+line_*.17*crisp+rings*.24;
 float fleck=noise2(q*170)*crisp;
 float3 woody=c*(.66+.62*grain);woody=lerp(woody,woody*float3(1.10,.94,.80),swirl);
 float3 plain=c*(.88+.20*swirl+.07*fleck);
 float3 body=lerp(plain,woody,saturate(wood+trim*.6));
 float height=lerp(fleck*.3+swirl*.2,grain,wood);
 s.gloss=lerp(16,38,wood);s.shine=lerp(.07,.17,wood);
 if(rug>.01){
  float2 t=p.xz*92;float weave=(sin(t.x+3.14*floor(t.y*.318))*.5+.5)*(sin(t.y)*.5+.5);
  weave=lerp(.4,weave,far01(p,120));
  float2 m=abs(frac(p.xz*float2(1.52,1.52))-.5);
  float motif=smoothstep(.03,.0,abs(m.x+m.y-.33)-.012)*.16+smoothstep(.02,.0,length(m)-.07)*.13;
  float3 pile=c*(.62+.42*weave+.22*noise2(p.xz*7))*(1+motif);
  body=lerp(body,pile,rug);height=lerp(height,weave*.7+motif*2,rug);s.shine*=1-rug;s.cloth=rug;
 }
 if(paperwall>.01){
  float2 u=q*float2(1.72,1.35);u.x+=.5*fmod(abs(floor(u.y)),2);
  float2 g=frac(u)-.5;float a=atan2(g.x,g.y),r=length(g*float2(1.22,.86));
  float bloom=.235+.07*cos(a*5)+.045*cos(a*10+1.2);
  float damask=smoothstep(.014,-.004,abs(r-bloom)-.017)+smoothstep(.012,-.006,abs(r-.105-.03*cos(a*4))-.014)+smoothstep(.02,0,abs(g.x)-.006)*step(.27,abs(g.y));
  damask=saturate(damask)*mid;
  float age=noise2(q*1.3)*.6+noise2(q*5.1)*.4;
  float3 cover=c*(.74+.35*age)*(.94+.08*fleck);
  cover=lerp(cover,c*float3(1.42,1.02,.84)+float3(.05,.026,.01),damask*(.32+.3*age));
  body=lerp(body,cover,paperwall);height=lerp(height,damask*.35+fleck*.12,paperwall);
  s.shine=lerp(s.shine,.07+.18*damask,paperwall);s.gloss=lerp(s.gloss,20,paperwall);
 }
 if(leaf>.01){body=lerp(body,c*(.7+.55*noise2(q*13)),leaf);s.shine=lerp(s.shine,.22,leaf);s.gloss=lerp(s.gloss,26,leaf);}
 float metal=saturate(brass+trim*.42);
 float worn=noise2(q*21)*.6+noise2(q*77)*.4*crisp;
 body=lerp(body,c*(.55+.42*worn),metal);
 s.shine=lerp(s.shine,.95*(.55+.6*worn),metal);s.gloss=lerp(s.gloss,58,metal);
 // Pale paper and enamel would burn out under the lamps, so numerals stay readable.
 body*=1-.24*smoothstep(.55,.85,dot(c,float3(.3,.59,.11)))*(1-metal);
 s.color=body;
 s.n=relief(i.w,n,height,(.0023*wood+.0046*rug+.003*paperwall+.0012*metal+.0016)*mid);
 return s;
}
Skin cellar(v2f i,float3 n){
 Skin s=(Skin)0;s.emit=i.color.a;
 float3 c=i.color.rgb,p=i.w;
 float3 l=i.local;float2 q=facing(l,n);
 float crisp=far01(l,70),mid=far01(l,16);
 float hi=max(c.r,max(c.g,c.b)),lo=min(c.r,min(c.g,c.b));
 float stony=smoothstep(.13,.05,hi-lo);
 float rust=smoothstep(.12,.26,c.r-c.b);
 float broad=fbm3(l*2.6),chip=noise3(l*19)*.6+noise3(l*53)*.4*crisp;
 float pits=smoothstep(.27,.10,noise3(l*13))*mid;
 float3 rock=c*(.50+.52*broad+.34*chip)*(1-.2*pits);
 rock=lerp(rock,rock*float3(.72,.92,.80),smoothstep(.55,.8,noise3(l*1.4+9))*.6);
 float scale=noise2(q*27)*.6+noise2(q*83)*.4*crisp;
 float3 iron=lerp(c*(.6+.5*scale),c*float3(1.06,.72,.5)*(.55+.65*scale),smoothstep(.45,.75,noise3(l*6.3))*.7);
 float grain=noise2(q*float2(5,64))*.6+noise2(q*float2(2,19))*.4;
 float3 plank=c*(.58+.66*grain);
 float3 other=lerp(iron,plank,rust);
 s.color=lerp(other,rock,stony);
 float h=lerp(lerp(scale*.4,grain*.5,rust),chip*.6+broad*1.5-pits*.3,stony);
 s.n=relief(p,n,h,lerp(.0045,.017,stony)*mid);
 float damp=saturate(.8-p.y*.9)*smoothstep(.42,.62,broad);
 s.gloss=lerp(34,70,damp);s.shine=lerp(lerp(.42,.10,rust),.05+.55*damp,stony);
 s.color*=1-.3*damp*stony;
 if(p.y<3.33&&p.y>0&&p.z<4.37&&max(abs(p.x),abs(p.z))>4.255){
  bool fb=abs(p.z)>abs(p.x);
  float strip=fb?(p.z>0?0:1):(p.x<0?2:3);
  float x=fb?p.x*sign(p.z):-p.z*sign(p.x);
  float2 uv=float2(.5+x*.11475,(strip+1-p.y*.29948)*.25);
  float4 chalk=tex2D(_Writing,float2(uv.x,1-uv.y));
  float dust=saturate(.55+.7*chip-.35*pits);
  s.color=lerp(s.color,chalk.rgb*1.16,chalk.a*dust);
 }
 return s;
}
Skin surface(v2f i,out float3 geo){
 float3 view=normalize(_WorldSpaceCameraPos-i.w);
 geo=normalize(i.n);if(dot(geo,view)<0)geo=-geo;
 Skin s=(Skin)0;
 if(_Cellar>.5)s=cellar(i,geo);
 else if(_Brick>.1)s=rubble(i,geo);
 else s=study(i,geo);
 return s;
}
float3 lit(Skin s,float3 view,float3 dir,float3 light){
 float d=saturate(dot(s.n,dir)*.88+.12);
 float3 h=normalize(dir+view);
 float gloss=pow(saturate(dot(s.n,h)),s.gloss)*s.shine;
 float3 tint=lerp(float3(1,1,1),saturate(s.color*1.9),saturate(s.shine*1.3-.2));
 float fuzz=s.cloth*pow(1-saturate(dot(s.n,view)),3)*.35;
 return light*(s.color*(d+fuzz)+gloss*tint*saturate(dot(s.n,dir)*4));
}
float haze(float3 p){return exp(-max(0,distance(p,_WorldSpaceCameraPos)-2.2)*(_Cellar>.5?.045:.013));}
ENDCG

Pass {
Tags {"LightMode"="ForwardBase"}
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
float4 frag(v2f i):SV_Target{
 float3 p=i.w,geo;
 float edge=tear(p);
 Skin s=surface(i,geo);
 float3 view=normalize(_WorldSpaceCameraPos-p);
 UNITY_LIGHT_ATTENUATION(atten,i,p);
 float gloom=1-.3*_Gloom;
 float3 up,down;
 if(_Cellar>.5){up=float3(.155,.175,.25);down=float3(.10,.085,.085);}
 else if(_Phase<1.5){up=float3(.37,.33,.41);down=float3(.25,.165,.135);}
 else if(_Phase<2.5){up=float3(.27,.36,.50);down=float3(.15,.165,.21);}
 else {up=float3(.36,.27,.47);down=float3(.20,.14,.20);}
 float3 ambient=lerp(down,up,s.n.y*.5+.5)*gloom;
 float3 c=s.color*ambient;
 c+=lit(s,view,normalize(_WorldSpaceLightPos0.xyz),_LightColor0.rgb*atten);
 float fresnel=pow(1-saturate(dot(s.n,view)),4);
 c+=up*fresnel*(.16+.5*s.shine)*gloom;
 float3 r=reflect(-view,s.n);
 c+=s.color*s.shine*lerp(down,up*1.7,smoothstep(-.3,.6,r.y+.25*noise3(r*5)))*.9*gloom;
 if(_Cellar>.5){
  if(p.y<.03)c*=.92-.72*exp(-dot(p.xz-_Seat.xy,p.xz-_Seat.xy)*4.8);
  c+=s.color*float3(.30,.31,.38)*saturate(1.1-distance(p,_WorldSpaceCameraPos)*.42);
 }
 float shade=menace(p);
 c*=1-.86*shade;
 c=lerp(c,(_Cellar>.5?i.color.rgb:lerp(float3(1.5,1.12,.62),float3(1.12,.95,.68),step(2.9,p.z))*max(.75,i.color.rgb))*_Glow*(_Cellar>.5?1.35:1),s.emit*(_Cellar>.5?.95:saturate(_Glow*2)));
 if(_Door>.5){
  float3 local=mul(unity_WorldToObject,float4(p,1)).xyz;
  float2 radial=float2(abs(local.x-.885)-.215,local.y-1.66);
  float d=abs(length(radial)-.169);
  float3 glow=lerp(float3(1.5,.10,.05),float3(.12,1.45,.55),_Unlocked);
  float pulse=.86+.14*sin(_Time.y*2.3);
  c+=glow*.55*exp(-d*21)*pulse;
  c=lerp(c,glow*1.6*pulse+.12,1-smoothstep(.012,.026,d));
 }
 if(edge<.045)c+=float3(.75,.42,.26)*(1-edge/.06);
 float3 air=_Cellar>.5?float3(.055,.055,.085):_Phase<1.5?float3(.17,.12,.22):_Phase<2.5?float3(.07,.13,.24):float3(.15,.07,.22);
 return float4(lerp(air*gloom,c,haze(p)),1);
}
ENDCG
}
Pass {
Tags {"LightMode"="ForwardAdd"}
Blend One One ZWrite Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#pragma multi_compile_fwdadd_fullshadows
#pragma multi_compile __ ROOM_LITE
float4 frag(v2f i):SV_Target{
 float3 p=i.w,geo;
 tear(p);
 float3 view=normalize(_WorldSpaceCameraPos-p);
#ifdef ROOM_LITE
 // The fine grain is already in the first pass. Extra lamps only need the plain colour.
 Skin s=(Skin)0;geo=normalize(i.n);if(dot(geo,view)<0)geo=-geo;
 s.n=geo;s.emit=i.color.a*(1-step(.1,_Brick));s.gloss=22;s.shine=.12;
 s.color=(_Brick>.1?float3(.40,.20,.16):i.color.rgb)*(_Cellar>.5?.74:.92);
#else
 Skin s=surface(i,geo);
#endif
 UNITY_LIGHT_ATTENUATION(atten,i,p);
 float3 dir=normalize(UnityWorldSpaceLightDir(p));
 float3 c=lit(s,view,dir,_LightColor0.rgb*atten);
 return float4(c*(1-s.emit)*(1-.92*menace(p))*haze(p),0);
}
ENDCG
}
Pass {
Tags {"LightMode"="ShadowCaster"}
CGPROGRAM
#pragma vertex vertShadow
#pragma fragment fragShadow
#pragma multi_compile_shadowcaster
struct sh{V2F_SHADOW_CASTER;float3 w:TEXCOORD1;};
sh vertShadow(appdata_base v){sh o;o.w=mul(unity_ObjectToWorld,v.vertex).xyz;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)return o;}
float4 fragShadow(sh i):SV_Target{tear(i.w);SHADOW_CASTER_FRAGMENT(i)}
ENDCG
}
}}
