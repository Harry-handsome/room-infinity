using UnityEngine;

// The whole game is drawn as one upright 960 x 1280 picture, on every page and every platform.
// Phones are taller than that, so there the view runs on above and below while the layout keeps its 960 units.
public static class Stage {
 public const float Wide=960,High=1280;
 static Camera behind;
 // Where the interface goes, in pixels.
 public static Rect Area {
  get {
   var s=Keys.Touch?Screen.safeArea:new Rect(0,0,Screen.width,Screen.height);
   float w=Mathf.Min(s.width,s.height*Wide/High),h=Keys.Touch?s.height:w*High/Wide;
   return new Rect(s.center.x-w/2,s.center.y-h/2,w,h);
  }
 }
 // Where the 3D view goes, in pixels.
 public static Rect View {
  get {
   var a=Area;if(!Keys.Touch)return a;
   return a.width>=Screen.safeArea.width-1?new Rect(0,0,Screen.width,Screen.height):new Rect(a.x,0,a.width,Screen.height);
  }
 }
 // Pixels in one layout unit.
 public static float Unit=>Area.width/Wide;
 // Turns a point on the screen into layout units from the middle of the page.
 public static Vector2 Spot(Vector3 screen)=>((Vector2)screen-Area.center)/Unit;
 // Vertical angle that shows this many degrees from side to side.
 public static float Fov(float across){
  var v=View;return Mathf.Min(100,2*Mathf.Atan(Mathf.Tan(across*.5f*Mathf.Deg2Rad)*v.height/v.width)*Mathf.Rad2Deg);
 }
 // Keeps the picture upright inside a window or screen of any other shape.
 public static void Fit(Camera eye){
  var v=View;var r=new Rect(v.x/Screen.width,v.y/Screen.height,v.width/Screen.width,v.height/Screen.height);
  bool whole=r.width>.997f&&r.height>.997f;if(whole)r=new Rect(0,0,1,1);
  if(eye.rect!=r)eye.rect=r;
  if(whole){if(behind)behind.enabled=false;return;}
  if(!behind){
   behind=new GameObject("Around the picture").AddComponent<Camera>();
   behind.cullingMask=0;behind.clearFlags=CameraClearFlags.SolidColor;behind.backgroundColor=new Color(.035f,.024f,.08f);behind.depth=eye.depth-10;behind.allowHDR=behind.allowMSAA=false;
  }
  behind.enabled=true;
 }
#if UNITY_STANDALONE && !UNITY_EDITOR
 // Opens an upright window that fits this monitor.
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
 static void Open(){
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-screen-width")>=0)return;
  int h=Mathf.Min((int)High,Mathf.RoundToInt(Display.main.systemHeight*.88f));
  Screen.SetResolution(h*3/4,h,FullScreenMode.Windowed);
 }
#endif
}
