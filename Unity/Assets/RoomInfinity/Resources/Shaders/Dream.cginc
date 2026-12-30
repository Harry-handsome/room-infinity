#ifndef DREAM_INCLUDED
#define DREAM_INCLUDED
float hash21(float2 p){
 float3 a=frac(p.xyx*float3(.1031,.1030,.0973));
 a+=dot(a,a.yzx+33.33);
 return frac((a.x+a.y)*a.z);
}
float hash31(float3 p){
 p=frac(p*.1031);p+=dot(p,p.zyx+31.32);
 return frac((p.x+p.y)*p.z);
}
float3 hash33(float3 p){
 p=frac(p*float3(.1031,.1030,.0973));p+=dot(p,p.yxz+33.33);
 return frac((p.xxy+p.yxx)*p.zyx);
}
float noise2(float2 p){
 float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
 return lerp(lerp(hash21(i),hash21(i+float2(1,0)),f.x),lerp(hash21(i+float2(0,1)),hash21(i+1),f.x),f.y);
}
float noise3(float3 p){
 float3 i=floor(p),f=frac(p);f=f*f*(3-2*f);
 float4 a=lerp(float4(hash31(i),hash31(i+float3(0,1,0)),hash31(i+float3(0,0,1)),hash31(i+float3(0,1,1))),
  float4(hash31(i+float3(1,0,0)),hash31(i+float3(1,1,0)),hash31(i+float3(1,0,1)),hash31(i+1)),f.x);
 float2 b=lerp(a.xz,a.yw,f.y);
 return lerp(b.x,b.y,f.z);
}
float fbm3(float3 p){
 return noise3(p)*.52+noise3(p*2.03+7.1)*.27+noise3(p*4.1+3.7)*.14+noise3(p*8.3+1.9)*.07;
}
// Flat coordinates on whichever plane the surface faces, so nothing smears along a wall or floor.
float2 facing(float3 p,float3 n){
 float3 a=abs(n);
 return a.y>a.x&&a.y>a.z?p.xz:a.x>a.z?p.zy:p.xy;
}
// Height to normal from screen derivatives. Fades before the detail gets smaller than a pixel.
float3 relief(float3 p,float3 n,float h,float strength){
 float3 dx=ddx(p),dy=ddy(p);
 float3 r1=cross(dy,n),r2=cross(n,dx);
 float det=dot(dx,r1);
 float3 g=sign(det)*(ddx(h)*r1+ddy(h)*r2);
 return normalize(abs(det)*n-strength*g);
}
float far01(float3 p,float scale){return saturate(1.35-length(fwidth(p))*scale);}
#endif
