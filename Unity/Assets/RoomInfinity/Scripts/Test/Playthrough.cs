#if ROOM_TEST
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using static GameSession;

// -roomPlay LEVEL quick|long : plays from the title to the ending with simulated keys, mouse and clicks only.
// -roomShots : sets up single situations for screenshots and edge cases.
// -roomFps   : measures frame rate without the cap.
// -roomTouch : phone layout. Every key becomes a finger on the stick, the swipe area or a button.
// In a browser the same words go in the address, for example index.html?-roomPlay&0&quick
public sealed class Playthrough:MonoBehaviour {
 static string[] args;
 string folder;bool uncapped,failed;
 DreamUI UI=>FindAnyObjectByType<DreamUI>();
 Hunt H=>FindAnyObjectByType<Hunt>();
 StudyView S=>FindAnyObjectByType<StudyView>();
 [RuntimeInitializeOnLoadMethod] static void Boot(){
  args=Environment.GetCommandLineArgs();
  if(Application.platform==RuntimePlatform.WebGLPlayer){var url=Application.absoluteURL;int q=url.IndexOf('?');args=q<0?new string[0]:url.Substring(q+1).Split('&');}
  if(!args.Any(a=>a.StartsWith("-room")))return;
  Keys.Simulated=true;Application.runInBackground=true;AudioListener.volume=0;
  var g=new GameObject("Playthrough");DontDestroyOnLoad(g);var bot=g.AddComponent<Playthrough>();
  if(args.Contains("-roomTouch")){Keys.ForceTouch=true;Keys.Finger=bot.Finger;}
 }
 string After(string key,int skip=1){int i=Array.IndexOf(args,key);return i<0||i+skip>=args.Length?"":args[i+skip];}
 void Fail(string why){
  if(failed)return;failed=true;Debug.LogError("PLAY FAILED "+why);StartCoroutine(Quit(why));
 }
 IEnumerator Quit(string why){yield return Shot("FAILED");Application.Quit(1);}
 IEnumerator Shot(string name){
  yield return new WaitForEndOfFrame();
  if(Application.platform==RuntimePlatform.WebGLPlayer){Debug.Log("SHOT "+name);yield return new WaitForSecondsRealtime(.25f);yield break;}
  System.IO.Directory.CreateDirectory(folder);
  void Save(string file,int big=1){var t=ScreenCapture.CaptureScreenshotAsTexture(big);System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,file+".png"),t.EncodeToPNG());Destroy(t);}
  Save(name);
  if(!args.Contains("-roomClean"))yield break;
  var all=FindObjectsByType<Canvas>();foreach(var c in all)c.enabled=false;
  yield return new WaitForEndOfFrame();Save(name+"_clean",2);foreach(var c in all)if(c)c.enabled=true;
  yield return null;yield return new WaitForEndOfFrame();yield return null;
 }
 IEnumerator Until(Func<bool> ready,string what,float limit=8){
  float end=Time.unscaledTime+limit;
  while(!ready()){if(Time.unscaledTime>end){Fail("timeout: "+what);yield break;}if(failed)yield break;yield return null;}
 }
 IEnumerator Key(KeyCode k,float wait=.12f){Keys.Press(k);yield return null;yield return null;yield return new WaitForSecondsRealtime(wait);}
 // -------- Fingers
 PointerEventData thumb,sweep;
 GameObject Touched(Vector2 at){
  var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=at},hits);
  return hits.Count==0?null:hits[0].gameObject;
 }
 PointerEventData Land(GameObject pad,int id,Vector2 at){
  if(Touched(at)!=pad){return null;}
  var d=new PointerEventData(EventSystem.current){pointerId=id,position=at};
  ExecuteEvents.Execute(pad,d,ExecuteEvents.pointerDownHandler);return d;
 }
 void Hands(){
  var stick=GameObject.Find("Stick");var look=GameObject.Find("Look");
  var way=Vector2.zero;
  if(Keys.Holding.Contains(KeyCode.W))way.y++;if(Keys.Holding.Contains(KeyCode.S))way.y--;
  if(!stick)thumb=null;
  else if(way!=Vector2.zero){
   var at=(Vector2)stick.transform.position;
   if(thumb==null)thumb=Land(stick,1,at);
   if(thumb!=null){thumb.position=at+way*110*stick.transform.lossyScale.x;ExecuteEvents.Execute(stick,thumb,ExecuteEvents.dragHandler);}
  }else if(thumb!=null){ExecuteEvents.Execute(stick,thumb,ExecuteEvents.pointerUpHandler);thumb=null;}
  if(!look)sweep=null;
  else {
   if(sweep==null&&Keys.Turn!=Vector2.zero)sweep=Land(look,2,new Vector2(Screen.width*.62f,Screen.height*.60f));
   if(sweep!=null){sweep.delta=Keys.Turn/ThumbPad.Degrees;ExecuteEvents.Execute(look,sweep,ExecuteEvents.dragHandler);}
  }
 }
 void Finger(KeyCode k){
  var round=FindObjectsByType<TouchKey>().FirstOrDefault(x=>x.key==k);
  if(round){
   var hit=Touched(round.transform.position);
   if(hit!=round.gameObject){Fail("finger blocked on "+k);return;}
   ExecuteEvents.Execute(hit,new PointerEventData(EventSystem.current),ExecuteEvents.pointerDownHandler);return;
  }
  int n=k-KeyCode.Alpha1;
  string b=k==KeyCode.F?"F    停下":k==KeyCode.N?(FindObjectsByType<Button>().Any(x=>x.name=="合上筆記")?"合上筆記":"筆記"):k==KeyCode.H?"提示":k==KeyCode.Q?"退後":
   k==KeyCode.Return?(H&&H.mode==Hunt.Mode.Caught?"從雲路":"確認"):Run.Phase==DreamPhase.Arrangement?(n+1)+"  ":"＞";
  StartCoroutine(Click(b,0,b=="＞"?n:0));
 }
 IEnumerator Click(string start,float wait=.4f,int nth=0){
  if(!Keys.ForceTouch||wait>0)yield return null;
  while(Curtain.Busy)yield return null;
  var b=FindObjectsByType<Button>().Where(x=>x.name.StartsWith(start)).OrderBy(x=>x.transform.position.x).Skip(nth).FirstOrDefault();
  if(!b){Fail("no button "+start);yield break;}
  while(b&&b.GetComponentInParent<Arrive>())yield return null;
  var data=new PointerEventData(EventSystem.current){position=b.transform.position,button=PointerEventData.InputButton.Left};
  var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);
  var top=hits.Count==0?null:ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
  if(top!=b.gameObject){Fail("button covered "+start);yield break;}
  data.pointerCurrentRaycast=hits[0];
  ExecuteEvents.Execute(top,data,ExecuteEvents.pointerDownHandler);ExecuteEvents.Execute(top,data,ExecuteEvents.pointerUpHandler);ExecuteEvents.Execute(top,data,ExecuteEvents.pointerClickHandler);
  yield return new WaitForSecondsRealtime(wait);
 }
 void Update(){
  // Another window took the focus and the game freed the mouse. Press Esc to go on, as a player would.
  if(UI&&UI.PeekFree&&Keys.PressedFrame<Time.frameCount)Keys.Press(KeyCode.Escape);
  if(Keys.ForceTouch)Hands();
  if(uncapped){QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;}}
 void Release(){Keys.Holding.Clear();Keys.Turn=Vector2.zero;}
 // Turns the simulated mouse toward a point. True when it is close to the centre of view.
 bool Aim(Vector3 eye,float yaw,float pitch,Vector3 at,bool vertical=true){
  var d=at-eye;float dy=Mathf.DeltaAngle(yaw,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg);
  float dp=vertical?-Mathf.Atan2(d.y,new Vector2(d.x,d.z).magnitude)*Mathf.Rad2Deg-pitch:-pitch;
  Keys.Turn=new Vector2(Mathf.Clamp(dy,-9,9),-Mathf.Clamp(dp,-7,7));
  return Mathf.Abs(dy)<4&&Mathf.Abs(dp)<5;
 }
 static bool Crosses(Vector2 a,Vector2 b){
  for(int i=0;i<=40;i++){var p=Vector2.Lerp(a,b,i/40f);if(p.x>-1.95f&&p.x<1.6f&&p.y>-.12f&&p.y<2.14f)return true;}return false;
 }
 static readonly Vector2[] Corners={new Vector2(-2.5f,-.7f),new Vector2(2.2f,-.7f),new Vector2(2.2f,2.4f),new Vector2(-2.4f,2.4f)};
 Vector2 Via(Vector2 from,Vector2 to){
  if(!Crosses(from,to))return to;
  Vector2 best=to;float cost=99;
  for(int i=0;i<4;i++)if(!Crosses(from,Corners[i]))for(int turn=-1;turn<=1;turn+=2){
   float sum=Vector2.Distance(from,Corners[i]);int j=i,n=0;
   while(Crosses(Corners[j],to)&&n++<4){int k=(j+turn+4)%4;sum+=Vector2.Distance(Corners[j],Corners[k]);j=k;}
   sum+=Vector2.Distance(Corners[j],to);if(sum<cost){cost=sum;best=Corners[i];}
  }
  // Starting pressed against the desk: step out to the nearest corner first.
  return cost<99?best:Corners.OrderBy(c=>Vector2.Distance(from,c)).First();
 }
 IEnumerator Walk(Vector2 to,float close=.16f){
  float end=Time.unscaledTime+12;Vector2? leg=null;
  while(true){
   var h=H;if(!h||failed)yield break;
   if(Time.unscaledTime>end){Release();Fail("walk to "+to+" stuck at "+h.pos);yield break;}
   var here=new Vector2(h.pos.x,h.pos.z);
   if(h.mode!=Hunt.Mode.Room){Release();yield return null;continue;}
   if(Vector2.Distance(here,to)<close)break;
   if(leg==null||Vector2.Distance(here,leg.Value)<.2f)leg=Via(here,to);
   var d=leg.Value-here;Aim(h.pos,h.yaw,h.pitch,new Vector3(leg.Value.x,h.pos.y,leg.Value.y));
   float off=Mathf.Abs(Mathf.DeltaAngle(h.yaw,Mathf.Atan2(d.x,d.y)*Mathf.Rad2Deg));
   if(off<12)Keys.Holding.Add(KeyCode.W);else Keys.Holding.Remove(KeyCode.W);
   yield return null;
  }
  Release();
 }
 IEnumerator LookAt(Func<Vector3> at){
  float end=Time.unscaledTime+3;
  while(Time.unscaledTime<end&&H&&!Aim(H.pos,H.yaw,H.pitch,at()))yield return null;
  Release();yield return new WaitForSecondsRealtime(.1f);
 }
 IEnumerator Title(int level){
  yield return new WaitForSecondsRealtime(1.2f);yield return Shot("01-title");
  yield return Click("操作說明",1.5f);yield return Shot("02-help");yield return Click("回首頁",.6f);
  yield return Click("開始夢境",1.4f);yield return Shot("02-name");var f=FindAnyObjectByType<InputField>();if(!f){Fail("name field");yield break;}
  f.text="Dreamer01";yield return Click("確認",1.5f);yield return Shot("03-level");
  yield return Click(new[]{"簡易","中等","困難"}[level],1);
 }
 IEnumerator Cellar(){
  yield return Until(()=>UI&&UI.PeekStage=="Cage","cage");yield return new WaitForSecondsRealtime(.4f);yield return Shot("04-cage");
  yield return March(new Vector2(-.23f,-2.5f),.35f);yield return Peer(new Vector3(-.23f,1.4f,-1.79f));yield return Key(KeyCode.F,1.1f);yield return Shot("05-unlock");
  yield return Until(()=>UI.PeekStage=="Cellar","cage open");
  foreach(var p in new[]{new Vector2(.05f,-.7f),new Vector2(0,.95f),new Vector2(-1.0f,1.1f)})yield return March(p,.2f);
  yield return Peer(new Vector3(-1.92f,1.05f,1.54f));yield return Shot("06-tool");yield return Key(KeyCode.F);
  if(!UI.PeekDriver){Fail("driver");yield break;}
  yield return March(new Vector2(-.15f,.95f),.2f);yield return Peer(new Vector3(1.08f,.8f,.89f));yield return Key(KeyCode.F);
  yield return March(new Vector2(2.35f,2.42f),.12f,true);yield return Peer(new Vector3(3.15f,1.7f,3.2f));yield return Shot("07-chair");yield return Key(KeyCode.F);
  if(!UI.PeekPlaced){Fail("chair not placed");yield break;}
  yield return Key(KeyCode.F);yield return Until(()=>UI.PeekStage=="Duct","duct");
  Keys.Holding.Add(KeyCode.W);yield return new WaitForSecondsRealtime(2.5f);yield return Shot("08-duct");
  yield return Until(()=>UI.PeekStage=="Hatch","hatch",12);Release();yield return new WaitForSecondsRealtime(.3f);
  yield return Key(KeyCode.F,.5f);yield return Shot("09-screw");yield return Until(()=>UI.PeekStage=="Hatch","second screw");yield return new WaitForSecondsRealtime(.2f);yield return Key(KeyCode.F);
  yield return Until(()=>H,"study",9);yield return new WaitForSecondsRealtime(.6f);
 }
 IEnumerator March(Vector2 to,float close,bool drag=false){
  float end=Time.unscaledTime+16;
  while(true){
   var u=UI;if(!u||failed)yield break;var h=u.PeekHere;
   if(Time.unscaledTime>end){Release();Fail("cellar walk to "+to+" stuck at "+h);yield break;}
   if(Vector2.Distance(new Vector2(h.x,h.z),to)<close)break;
   Aim(h,u.PeekHeading,u.PeekTilt,new Vector3(to.x,h.y,to.y));
   float off=Mathf.Abs(Mathf.DeltaAngle(u.PeekHeading,Mathf.Atan2(to.x-h.x,to.y-h.z)*Mathf.Rad2Deg));
   if(off<15)Keys.Holding.Add(KeyCode.W);else Keys.Holding.Remove(KeyCode.W);
   yield return null;
  }
  Release();
 }
 IEnumerator Peer(Vector3 at){
  float end=Time.unscaledTime+3;
  while(Time.unscaledTime<end&&!Aim(UI.PeekHere,UI.PeekHeading,UI.PeekTilt,at))yield return null;
  Release();yield return new WaitForSecondsRealtime(.12f);
 }
 IEnumerator Night(int p,bool shots){
  string tag="n"+p;
  yield return Until(()=>Run!=null&&(int)Run.Phase==p&&!Run.Busy&&H.mode==Hunt.Mode.Room,"night "+p,10);
  yield return new WaitForSecondsRealtime(.4f);if(shots)yield return Shot("1"+p+"-room");
  while(!Run.HasClue&&!failed){
   H.Locate();var at=H.target;var here=new Vector2(H.pos.x,H.pos.z);var goal=new Vector2(at.x,at.z);
   int before=Run.Pages;
   float end=Time.unscaledTime+20;
   while(H.action<1&&Time.unscaledTime<end){
    here=new Vector2(H.pos.x,H.pos.z);var leg=Via(here,goal);Aim(H.pos,H.yaw,H.pitch,new Vector3(leg.x,H.pos.y,leg.y));
    float off=Mathf.Abs(Mathf.DeltaAngle(H.yaw,Mathf.Atan2(leg.x-here.x,leg.y-here.y)*Mathf.Rad2Deg));
    if(off<12)Keys.Holding.Add(KeyCode.W);else Keys.Holding.Remove(KeyCode.W);
    yield return null;
   }
   Release();yield return LookAt(()=>H.target);
   if(shots&&p==1&&before==0)yield return Shot("10-scrap");
   yield return Key(KeyCode.F,.5f);
   if(Run.Pages==before){Fail("scrap "+H.target+" from "+H.pos);yield break;}
  }
  yield return new WaitForSecondsRealtime(.4f);if(shots)yield return Shot("2"+p+"-notes");yield return Key(KeyCode.N,.3f);
  if(p==1){
   yield return Walk(new Vector2(1.35f,2.45f));yield return LookAt(()=>new Vector3(1.55f,2.96f,3.66f));if(shots)yield return Shot("15-photo");
   yield return Walk(new Vector2(.5f,2.42f));yield return LookAt(()=>H.target);
  }else if(p==2)yield return Walk(new Vector2(-.2f,-.45f));
  else {
   if(shots)for(int a=0;a<2;a++){
    var sign=StudyView.SignPosition(Run.SpotOf(a));
    var stand=new[]{new Vector2(.35f,2.4f),new Vector2(-3f,-1.6f),new Vector2(-1.05f,-.6f),new Vector2(2.2f,1.8f),new Vector2(-1.6f,-2.9f),new Vector2(2.2f,1.5f)}[Run.SpotOf(a)];
    yield return Walk(stand);yield return LookAt(()=>sign);yield return Shot("16-sign"+a);
   }
   yield return Walk(new Vector2(2.35f,2.55f));
  }
  yield return LookAt(()=>H.target);if(H.action<3){Fail("cannot reach mechanism, action "+H.action+" at "+H.pos);yield break;}
  yield return Key(KeyCode.F);yield return Until(()=>S.Ready,"close-up");yield return new WaitForSecondsRealtime(.35f);
  if(shots)yield return Shot("3"+p+"-puzzle");
  if(p==1){
   for(int hand=0;hand<2;hand++){
    yield return Until(()=>{
     double at=hand==0?Run.HourPosition:Run.MinutePosition;int want=hand==0?Run.Target:Run.MinuteTarget;
     double off=((at-want+18)%12)-6;return Run.Hold<=0&&off>-.32&&off<.12;
    },"hand "+hand,14);
    Keys.Press(KeyCode.F);yield return null;yield return null;yield return new WaitForSecondsRealtime(.55f);
    if(hand==0&&!Run.HourSet){hand--;Debug.Log("PLAY missed hour");}
    else if(hand==1&&!Run.Open){hand--;Debug.Log("PLAY missed minute");}
   }
  }else if(p==2){
   for(int i=0;i<Run.Config.N;i++){int j=Array.IndexOf(Run.Order,Run.Goal[i]);if(i!=j){yield return Key(KeyCode.Alpha1+i);yield return Key(KeyCode.Alpha1+j,.25f);}}
   yield return Key(KeyCode.Return);
  }else{
   for(int i=0;i<2;i++)while(Run.Dial[i]!=Run.Anchors[i]&&!failed)yield return Key(KeyCode.Alpha1+i);
   yield return Key(KeyCode.Return);
  }
  if(!Run.Open){Fail("night "+p+" not solved");yield break;}
  Debug.Log($"PLAY night {p} solved, haunt {Run.Haunt:0.00}, tries {Run.Attempts}");
  yield return Until(()=>S.AtRest,"step back");yield return new WaitForSecondsRealtime(.2f);
  yield return Walk(new Vector2(2.3f,2.55f));yield return LookAt(()=>H.target);if(shots)yield return Shot("4"+p+"-open");yield return Key(KeyCode.F);
  if(!Run.Busy&&(int)Run.Phase==p)Fail("door "+p);
 }
 IEnumerator Clouds(bool quick,bool shots){
  yield return Until(()=>H.mode==Hunt.Mode.Stairs,"clouds",10);
  var road=H.Road;var way=Enumerable.Range(0,road.Puffs.Length).Where(i=>road.Puffs[i].Shared||road.Puffs[i].Brittle==quick).OrderBy(i=>road.Puffs[i].Z).ToList();
  yield return Shot("51-clouds");int at=0;float next=Time.unscaledTime+2.4f;int shot=0;
  while(H&&H.mode==Hunt.Mode.Stairs&&!failed){
   if(road.Grounded)at=Mathf.Max(0,way.IndexOf(road.Standing));
   int go=Mathf.Min(at+1,way.Count-1);var a=road.Puffs[way[at]];var b=road.Puffs[way[go]];var f=road.Puffs[way[Mathf.Min(go+1,way.Count-1)]];
   var lead=new Vector2(f.X-b.X,f.Z-b.Z).normalized*.45f;var d=new Vector2(b.X+lead.x-road.X,b.Z+lead.y-road.Z);
   float off=Mathf.DeltaAngle(H.yaw,Mathf.Atan2(d.x,d.y)*Mathf.Rad2Deg);
   if(d.y<-.05f&&!road.Grounded){off=0;Keys.Holding.Remove(KeyCode.W);}
   else if(Mathf.Abs(off)<40)Keys.Holding.Add(KeyCode.W);else Keys.Holding.Remove(KeyCode.W);
   Keys.Turn=new Vector2(Mathf.Clamp(off,-16,16),0);
   if(road.Grounded&&at!=go&&(Mathf.Abs(road.X-a.X)>.8f||Mathf.Abs(road.Z-a.Z)>.72f))Keys.Press(KeyCode.Space);
   if(shots&&Time.unscaledTime>next&&shot<3){next=Time.unscaledTime+3.2f;yield return Shot("52-run"+shot++);}
   yield return null;
  }
  Release();
  if(H&&H.mode==Hunt.Mode.Caught)Fail("caught on clouds at "+road.Z);
 }
 IEnumerator Play(int level,bool quick){
  yield return Title(level);yield return Cellar();
  for(int p=1;p<=3&&!failed;p++)yield return Night(p,true);
  if(failed)yield break;
  yield return Clouds(quick,true);if(failed)yield break;
  yield return Until(()=>Result.HasValue&&FindObjectsByType<Text>().Any(x=>x.text=="恭 喜 通 關"),"ending",9);
  yield return new WaitForSecondsRealtime(.8f);yield return new WaitForSecondsRealtime(1.6f);yield return Shot("60-ending");if(failed)yield break;
  Debug.Log($"PLAY PASS level {level} {(quick?"short":"long")} tries {Result.Value.attempts} seconds {Result.Value.seconds}");Application.Quit(0);
 }
 IEnumerator Open(Difficulty d,int phase,int seed=21){
  Identify("Dreamer01");Begin(d,seed);
  for(int p=1;p<phase;p++){Run.Phase=(DreamPhase)(p+1);Run.Layers++;}
  UnityEngine.SceneManagement.SceneManager.LoadScene("Game");yield return null;yield return Until(()=>H,"study");yield return new WaitForSecondsRealtime(1);
 }
 IEnumerator Shots(){
  yield return new WaitForSecondsRealtime(1);string part=After("-roomShots");
  if(part=="A")yield return Threat();else if(part=="B")yield return Places();else yield return Retry();
  if(!failed){Debug.Log("SHOTS PASS "+part);Application.Quit(0);}
 }
 IEnumerator Threat(){
  int tries;yield return Open(Difficulty.Normal,1);Run.Haunt=.72;yield return new WaitForSecondsRealtime(1.8f);yield return Shot("70-haunt66");
  Run.Haunt=.965;yield return new WaitForSecondsRealtime(1.2f);yield return Shot("71-haunt95");
  yield return Walk(new Vector2(-.2f,-.45f));yield return Shot("72-lamp");double before=Run.Haunt;yield return Key(KeyCode.E,.2f);yield return Shot("73-relit");
  if(Run.Haunt>before-.5||Run.Oil!=1)Fail("relight");
  // Reading and pausing must stop the approach.
  yield return Key(KeyCode.N,.3f);double paused=Run.Haunt;yield return new WaitForSecondsRealtime(1);if(Run.Haunt!=paused)Fail("notes do not pause");yield return Key(KeyCode.N,.3f);
  yield return new WaitForSecondsRealtime(.5f);if(Run.Haunt<=paused)Fail("approach does not resume");
  // Seized inside a close-up.
  Run.Clues=3;yield return Walk(new Vector2(.5f,2.42f));yield return LookAt(()=>H.target);yield return Key(KeyCode.F);yield return Until(()=>S.Ready,"clock");
  Run.HourSet=true;Run.Haunt=.9999;tries=Run.Attempts;
  yield return Until(()=>H.mode==Hunt.Mode.Return,"seized from close-up",4);yield return new WaitForSecondsRealtime(.62f);yield return Shot("74-seized");
  yield return Until(()=>H.mode==Hunt.Mode.Room,"back in room",4);
  if(!Run.HasClue||Run.HourSet||Run.Attempts!=tries+1||Run.Haunt>.05||Run.Oil!=2)Fail("state after seizure");
  yield return Walk(new Vector2(0,-1.5f));Debug.Log("SEIZE PASS");
  // Leaving the room keeps everything.
  Run.Haunt=.4;tries=Run.Attempts;Keys.Holding.Add(KeyCode.S);yield return Until(()=>H.mode==Hunt.Mode.Return,"edge",6);Release();yield return Until(()=>H.mode==Hunt.Mode.Room,"edge back",4);
  if(Run.Attempts!=tries||Run.Haunt<.4||!Run.HasClue)Fail("edge return state");Debug.Log("EDGE PASS");
 }
 IEnumerator Places(){
  yield return Open(Difficulty.Hard,3);yield return Shot("75-night3");
  Vector2[] stand={new Vector2(.35f,2.4f),new Vector2(-3f,-1.6f),new Vector2(-1.05f,-.6f),new Vector2(2.2f,1.8f),new Vector2(-1.6f,-2.9f),new Vector2(2.2f,1.5f)};
  for(int i=0;i<6;i++){yield return Walk(stand[i]);var sign=StudyView.SignPosition(i);yield return LookAt(()=>sign);yield return Shot("76-place"+i);}
  yield return Open(Difficulty.Hard,1);Run.Clues=3;yield return Walk(new Vector2(1.35f,2.45f));yield return LookAt(()=>new Vector3(1.55f,2.96f,3.66f));yield return Shot("77-photo-hard");
  yield return Open(Difficulty.Hard,2);yield return Click("放棄",.8f);yield return Shot("83-leave");yield return Click("繼續遊戲",.4f);Run.Clues=63;yield return Key(KeyCode.N,.6f);yield return Shot("78-notes-hard");yield return Key(KeyCode.N);
  yield return Key(KeyCode.H);yield return Shot("79-hint");
 }
 IEnumerator Retry(){
  int tries;
  // Caught on the clouds: retry from the first cloud, not the cellar.
  yield return Open(Difficulty.Hard,3);Run.Clues=63;Run.Dial=Run.Anchors.ToArray();Run.Submit();yield return new WaitForSecondsRealtime(.3f);yield return Walk(new Vector2(2.3f,2.55f));yield return LookAt(()=>H.target);yield return Key(KeyCode.F);
  yield return Until(()=>H.mode==Hunt.Mode.Stairs,"clouds",9);yield return new WaitForSecondsRealtime(1.2f);yield return Key(KeyCode.R,.3f);yield return Shot("80-rear");yield return Key(KeyCode.R);
  tries=Run.Attempts;yield return Until(()=>H.mode==Hunt.Mode.Caught,"standing still is caught",9);yield return new WaitForSecondsRealtime(.3f);yield return Shot("81-caught");
  yield return Key(KeyCode.Return,.4f);if(H.mode!=Hunt.Mode.Stairs||Run.Attempts!=tries+1||H.Road.Z>.5f)Fail("cloud retry");
  // A second catch must show the face again.
  yield return Until(()=>H.mode==Hunt.Mode.Caught,"second catch",9);yield return new WaitForSecondsRealtime(.3f);yield return Shot("82-caught-again");yield return Key(KeyCode.Return,.2f);yield return Clouds(true,false);
 }
 IEnumerator Fps(){
  yield return new WaitForSecondsRealtime(1);uncapped=true;
  Debug.Log("GPU "+SystemInfo.graphicsDeviceName+" "+Screen.width+"x"+Screen.height);
  IEnumerator Measure(string what){
   yield return new WaitForSecondsRealtime(1.2f);int frames=0;float start=Time.unscaledTime,worst=0;
   while(Time.unscaledTime-start<4){yield return null;frames++;worst=Mathf.Max(worst,Time.unscaledDeltaTime);}
   Debug.Log($"FPS {what} average {frames/(Time.unscaledTime-start):0} worst {1/worst:0}");
  }
  yield return Measure("title");
  Identify("Dreamer01");Begin(Difficulty.Normal,21);UnityEngine.SceneManagement.SceneManager.LoadScene("Basement");yield return Measure("basement");
  yield return Open(Difficulty.Hard,1);Run.Haunt=.8;yield return Measure("night1");
  yield return Open(Difficulty.Hard,3);yield return Measure("night3");
  Run.Clues=63;Run.Dial=Run.Anchors.ToArray();Run.Submit();yield return new WaitForSecondsRealtime(.3f);yield return Walk(new Vector2(2.3f,2.55f));yield return LookAt(()=>H.target);yield return Key(KeyCode.F);
  yield return Until(()=>H.mode==Hunt.Mode.Stairs,"clouds",9);yield return Measure("clouds");
  if(!failed){Debug.Log("FPS PASS");Application.Quit(0);}
 }
 IEnumerator Start(){
  folder=After("-out");if(folder=="")folder=Application.dataPath+"/../shots";
  if(args.Contains("-roomFps"))yield return Fps();
  else if(args.Contains("-roomShots"))yield return Shots();
  else yield return Play(int.Parse(After("-roomPlay")),After("-roomPlay",2)!="long");
 }
}
public partial class DreamUI {
 public string PeekStage=>scene=="Basement"&&cellar.Count>0?stage.ToString():"";
 public Vector3 PeekHere=>here;public float PeekHeading=>heading;public float PeekTilt=>tilt;
 public bool PeekFree=>freeMouse;public bool PeekDriver=>hasDriver;public bool PeekPlaced=>placed;
}
#endif
