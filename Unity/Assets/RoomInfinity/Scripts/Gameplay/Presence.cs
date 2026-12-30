using UnityEngine;
using static UnityEngine.Mathf;

// Shows how close the nightmare is through light, shadow and sound. There is no meter on screen.
public sealed class Presence:MonoBehaviour {
 Light lamp;
 Transform stand;
 Material glow;
 PostFx post;
 RenderTexture shadow;
 float shown,flare,nextBeat,basis;
 public bool Muted;
 public void Setup(Transform desk,Material lampSurface,PostFx fx){
  stand=desk;glow=lampSurface;post=fx;basis=fx.exposure;
  lamp=Look.Lamp(transform,Vector3.zero,new Color(1,.70f,.38f),1.6f,6.6f,true,.31f);
  Trace();
 }
 // Draws the nightmare once as a flat mask. The room shader projects it on the wall.
 void Trace(){
  shadow=new RenderTexture(512,512,16,RenderTextureFormat.ARGB32){useMipMap=true,autoGenerateMips=false,wrapMode=TextureWrapMode.Clamp};
  shadow.Create();
  var mat=Look.Make("Mask");var old=RenderTexture.active;
  RenderTexture.active=shadow;GL.Clear(true,true,Color.clear);
  GL.PushMatrix();
  GL.LoadIdentity();GL.LoadProjectionMatrix(Matrix4x4.Ortho(-1.25f,1.25f,-1.03f,1.47f,-6,6));
  mat.SetPass(0);Graphics.DrawMeshNow(Resources.Load<Mesh>("FxCloud"),Matrix4x4.Scale(new Vector3(1,1,-1)));
  GL.PopMatrix();RenderTexture.active=old;shadow.GenerateMips();
  Destroy(mat);Shader.SetGlobalTexture("_Shade",shadow);
 }
 public void Flare(){flare=1;}
 void LateUpdate(){
  var r=GameSession.Run;
  float want=!Muted&&r!=null&&r.Editable?(float)r.Haunt:0,dt=Time.unscaledDeltaTime,t=Time.unscaledTime;
  shown=MoveTowards(shown,want,dt*(want<shown?1.1f:.6f));
  flare=MoveTowards(flare,0,dt*.8f);
  // Signs start at one third, two thirds and nine tenths of the way.
  float weak=Clamp01((shown-.33f)/.67f);
  float shiver=shown<.33f?1:1-weak*.55f*Pow(PerlinNoise(t*9,3),1.4f)-(PerlinNoise(t*3.1f,8)>.74f?weak*.4f:0);
  float flame=Lerp(1,.34f,weak)*shiver*(.985f+.03f*PerlinNoise(t*5,1))+flare*1.1f;
  lamp.transform.position=stand.position+Vector3.up*.5f;
  lamp.intensity=1.75f*flame;
  glow.SetFloat("_Glow",Clamp(flame,.12f,2));
  float shade=SmoothStep(0,1,(shown-.66f)/.05f);
  Shader.SetGlobalVector("_ShadeAt",new Vector4(-1.55f+.13f*Sin(t*.8f),2.15f+.35f*shown+.05f*Sin(t*1.3f),Lerp(.9f,2.15f,Clamp01((shown-.66f)/.34f)),shade*(.78f+.2f*shiver)));
  float cold=SmoothStep(0,1,(shown-.90f)/.05f);
  Shader.SetGlobalFloat("_Gloom",cold);
  Shader.SetGlobalFloat("_Reach",SmoothStep(0,1,(shown-.90f)/.08f));
  if(post){post.threat=cold;post.exposure=basis*(1+.3f*cold);}
  if(shown>.66f&&t>nextBeat){Foley.Play("heart",Lerp(.42f,1,(shown-.66f)*2.9f));nextBeat=t+Lerp(1.25f,.58f,(shown-.66f)/.34f);}
 }
 void OnDestroy(){if(shadow){shadow.Release();Destroy(shadow);}}
}
