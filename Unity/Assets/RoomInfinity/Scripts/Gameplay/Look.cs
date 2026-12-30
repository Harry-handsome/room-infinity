using UnityEngine;
using UnityEngine.Rendering;

// Shared set-up for lights, drifting particles and camera quality.
public static class Look {
 public static Material Make(string shader){
  var s=Resources.Load<Shader>("Shaders/"+shader);
  if(!s)throw new System.Exception("Missing shader "+shader);
  return new Material(s);
 }
 public static PostFx Prepare(Camera cam){
  QualitySettings.shadows=ShadowQuality.All;
  QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
  QualitySettings.shadowProjection=ShadowProjection.StableFit;
  QualitySettings.shadowDistance=24;QualitySettings.shadowCascades=2;
  QualitySettings.pixelLightCount=8;QualitySettings.antiAliasing=4;
  cam.allowHDR=true;cam.allowMSAA=true;cam.renderingPath=RenderingPath.Forward;
  if(!Keys.Touch)cam.depthTextureMode|=DepthTextureMode.Depth;
  Pace.Begin();
  Shader.SetGlobalFloat("_Gloom",0);Shader.SetGlobalFloat("_Reach",0);
  Shader.SetGlobalVector("_ShadeAt",Vector4.zero);Shader.SetGlobalVector("_Hunter",Vector4.zero);
  var fx=cam.GetComponent<PostFx>();
  return fx?fx:cam.gameObject.AddComponent<PostFx>();
 }
 public static Light Lamp(Transform parent,Vector3 at,Color color,float power,float range,bool shadow,float near=.2f){
  var l=new GameObject("Glow").AddComponent<Light>();
  l.transform.SetParent(parent,false);l.transform.localPosition=at;
  l.type=LightType.Point;l.color=color;l.intensity=power;l.range=range;l.renderMode=LightRenderMode.ForcePixel;
  if(shadow&&!(Keys.Touch&&range>9)){
   l.shadows=LightShadows.Soft;l.shadowNearPlane=near;l.shadowBias=.035f;l.shadowNormalBias=.25f;l.shadowStrength=.86f;
   l.shadowCustomResolution=Keys.Touch?512:1024;if(Keys.Touch)l.shadows=LightShadows.Hard;
  }
  return l;
 }
 static Mesh Quads(int count){
  var p=new Vector3[count*4];var uv=new Vector2[count*4];var seed=new Vector2[count*4];var tri=new int[count*6];
  var rng=new System.Random(11);
  for(int i=0;i<count;i++){
   var c=new Vector3((float)rng.NextDouble(),(float)rng.NextDouble(),(float)rng.NextDouble());
   var s=new Vector2((float)rng.NextDouble(),0);
   for(int j=0;j<4;j++){p[i*4+j]=c;uv[i*4+j]=new Vector2(j%3==0?0:1,j<2?0:1);seed[i*4+j]=s;}
   int[] q={0,1,2,0,2,3};for(int j=0;j<6;j++)tri[i*6+j]=i*4+q[j];
  }
  return new Mesh{name="Motes",vertices=p,uv=uv,uv2=seed,triangles=tri,bounds=new Bounds(Vector3.zero,Vector3.one*12)};
 }
 public static Transform Motes(Transform parent,Vector3 at,int count,Vector3 volume,Vector4 drift,float size,Color tint,bool smoke=false){
  var g=new GameObject(smoke?"Smoke":"Motes");g.transform.SetParent(parent,false);g.transform.localPosition=at;
  var m=Make("Motes");
  m.SetVector("_Volume",volume);m.SetVector("_Drift",drift);m.SetFloat("_Size",size);m.SetColor("_Tint",tint);m.SetFloat("_Smoke",smoke?1:0);
  m.SetFloat("_Src",(float)(smoke?BlendMode.SrcAlpha:BlendMode.One));m.SetFloat("_Dst",(float)(smoke?BlendMode.OneMinusSrcAlpha:BlendMode.One));
  g.AddComponent<MeshFilter>().sharedMesh=Quads(count);
  var r=g.AddComponent<MeshRenderer>();r.sharedMaterial=m;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
  g.AddComponent<Disposable>().Own(m,g.GetComponent<MeshFilter>().sharedMesh);
  return g.transform;
 }
}
