using UnityEngine;

// Lowers picture quality step by step when a phone or browser cannot keep up. It never raises it again, so it cannot flicker.
public sealed class Pace:MonoBehaviour {
 static int step;
 float clock,slow;
 int frames;
 // Browsers run smoothest at their own pace.
 public static void Rate(){Application.targetFrameRate=Application.platform==RuntimePlatform.WebGLPlayer?-1:60;}
 public static void Begin(){
  if(Keys.Touch)Screen.sleepTimeout=SleepTimeout.NeverSleep;
  if(!Keys.Touch&&Application.platform!=RuntimePlatform.WebGLPlayer)return;
  if(FindAnyObjectByType<Pace>()){Apply();return;}
  var g=new GameObject("Pace");DontDestroyOnLoad(g);g.AddComponent<Pace>();
  if(Application.platform==RuntimePlatform.Android)Resize(810);
  Apply();
 }
 // Limits the short side of the phone's picture to this many pixels.
 static void Resize(int side){
  int now=Mathf.Min(Screen.width,Screen.height);
  if(Application.platform!=RuntimePlatform.Android||now<=side)return;
  float k=(float)side/now;Screen.SetResolution(Mathf.RoundToInt(Screen.width*k),Mathf.RoundToInt(Screen.height*k),true);
 }
 static void Apply(){
  bool lite=Keys.Touch||step>0;
  if(lite)Shader.EnableKeyword("ROOM_LITE");else Shader.DisableKeyword("ROOM_LITE");
  if(Keys.Touch){
   QualitySettings.antiAliasing=2;QualitySettings.pixelLightCount=4;QualitySettings.shadowCascades=1;
   QualitySettings.shadowResolution=ShadowResolution.Medium;QualitySettings.shadowDistance=15;
  }
  PostFx.Contact=!Keys.Touch&&step<(Browser.On?1:2);
  if(step>0){Resize(660);Browser.Pixels(step>1?600000:930000);}
  if(step>1){QualitySettings.shadowResolution=ShadowResolution.Medium;QualitySettings.antiAliasing=step>2?0:2;}
  if(step>2)QualitySettings.shadows=ShadowQuality.Disable;
 }
 void Update(){
  float dt=Time.unscaledDeltaTime;
  if(!Keys.Focused||Time.timeSinceLevelLoad<2.5f||dt>.5f){clock=0;frames=0;return;}
  clock+=dt;frames++;
  // A browser on a small graphics chip gets help sooner.
  if(clock<(Browser.On?1:2))return;
  slow=frames/clock<(Browser.On?40:32)?slow+1:0;clock=0;frames=0;
  if(slow<2||step>=3)return;
  slow=0;step++;Apply();Debug.Log("Picture quality step "+step);
 }
}
