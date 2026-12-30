using UnityEngine;

// Contact shading, bloom and colour grading for the main camera.
[RequireComponent(typeof(Camera))]
public sealed class PostFx:MonoBehaviour {
 public Color tone=Color.white,lift=new Color(.012f,.008f,.026f);
 public float exposure=1.12f,bloom=.62f,depth=1,contrast=.28f,threat;
 // Contact shading needs the depth texture. Phones skip it.
 public static bool Contact=true;
 Material mat;
 Camera eye;
 void Awake(){eye=GetComponent<Camera>();mat=Look.Make("Post");}
 void OnDestroy(){if(mat)Destroy(mat);}
 void OnRenderImage(RenderTexture source,RenderTexture target){
  int w=source.width,h=source.height;
  var hdr=SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf)?RenderTextureFormat.ARGBHalf:RenderTextureFormat.Default;
  var flat=RenderTexture.GetTemporary(w,h,0,hdr);
  Graphics.Blit(source,flat);
  float t=Mathf.Tan(eye.fieldOfView*.5f*Mathf.Deg2Rad);
  mat.SetVector("_Lens",new Vector4(t*eye.aspect,t,1f/w,1f/h));
  int hw=Mathf.Max(1,w/2),hh=Mathf.Max(1,h/2);
  RenderTexture soft=null;
  if(Contact){
   var ao=RenderTexture.GetTemporary(hw,hh,0,RenderTextureFormat.R8);
   soft=RenderTexture.GetTemporary(hw,hh,0,RenderTextureFormat.R8);
   Graphics.Blit(flat,ao,mat,0);Graphics.Blit(ao,soft,mat,1);
   RenderTexture.ReleaseTemporary(ao);
  }
  const int levels=5;
  var chain=new RenderTexture[levels];
  RenderTexture from=flat;
  for(int i=0;i<levels;i++){
   hw=Mathf.Max(2,w>>(i+1));hh=Mathf.Max(2,h>>(i+1));
   chain[i]=RenderTexture.GetTemporary(hw,hh,0,hdr);chain[i].filterMode=FilterMode.Bilinear;
   Graphics.Blit(from,chain[i],mat,i==0?2:3);from=chain[i];
  }
  for(int i=levels-1;i>0;i--)Graphics.Blit(chain[i],chain[i-1],mat,4);
  mat.SetTexture("_Bloom",chain[0]);mat.SetTexture("_Occlusion",soft?(Texture)soft:Texture2D.whiteTexture);
  mat.SetFloat("_BloomGain",bloom*.3f);mat.SetFloat("_Depths",depth);mat.SetFloat("_Exposure",exposure);mat.SetFloat("_Threat",threat);
  mat.SetVector("_Grade",new Vector4(tone.r,tone.g,tone.b,contrast));mat.SetVector("_Lift",lift);
  Graphics.Blit(flat,target,mat,5);
  foreach(var r in chain)RenderTexture.ReleaseTemporary(r);
  if(soft)RenderTexture.ReleaseTemporary(soft);RenderTexture.ReleaseTemporary(flat);
 }
}
