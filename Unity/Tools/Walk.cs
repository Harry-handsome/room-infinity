using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using static GameSession;
public class Walk:MonoBehaviour {
 [RuntimeInitializeOnLoadMethod] static void Boot(){
  if(!System.Environment.GetCommandLineArgs().Contains("-roomTest"))return;
  Application.targetFrameRate=50;Application.runInBackground=true;var g=new GameObject("Walk");DontDestroyOnLoad(g);g.AddComponent<Walk>();
 }
 void Tap(GameObject target,Vector2 pos){
  var es=EventSystem.current;
  var pointer=new PointerEventData(es){position=pos,button=PointerEventData.InputButton.Left};
  var hits=new List<RaycastResult>();
  es.RaycastAll(pointer,hits);
  var top=hits.Count==0?null:hits[0].gameObject;
  if(!top||ExecuteEvents.GetEventHandler<IPointerClickHandler>(top)!=target){
   Debug.LogError("Blocked "+target.name+" by "+(top?top.name:"nothing"));
   Application.Quit(1);throw new System.Exception("Pointer blocked");
  }
  pointer.pointerCurrentRaycast=hits[0];
  ExecuteEvents.Execute(target,pointer,ExecuteEvents.pointerDownHandler);
  ExecuteEvents.Execute(target,pointer,ExecuteEvents.pointerUpHandler);
  ExecuteEvents.Execute(target,pointer,ExecuteEvents.pointerClickHandler);
 }
 void TapButton(Button b){Tap(b.gameObject,b.transform.position);}
 IEnumerator Click(string name,float wait=.22f){
  Debug.Log("Click "+name);
  TapButton(FindObjectsByType<Button>().First(x=>x.name==name));
  yield return new WaitForSecondsRealtime(wait);
 }
 IEnumerator Shot(int i){
  yield return new WaitForEndOfFrame();
  var u=FindAnyObjectByType<DreamUI>();
  var cam=u.room.eye;var canvas=u.GetComponent<Canvas>();
  var rt=RenderTexture.GetTemporary(Screen.width,Screen.height,24);
  cam.targetTexture=rt;canvas.worldCamera=cam;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.planeDistance=1;
  yield return null;yield return new WaitForEndOfFrame();
  Canvas.ForceUpdateCanvases();cam.Render();
  RenderTexture.active=rt;
  var t=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
  t.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);t.Apply();
  RenderTexture.active=null;cam.targetTexture=null;canvas.renderMode=RenderMode.ScreenSpaceOverlay;RenderTexture.ReleaseTemporary(rt);
  System.IO.File.WriteAllBytes(Application.dataPath+"/../../../work/Guide"+i+".png",t.EncodeToPNG());Destroy(t);
 }
 IEnumerator Touch(Transform t,float delay=.2f){
  var c=t.GetComponent<Collider>();
  Debug.Log("World "+t.name);
  Tap(t.gameObject,FindAnyObjectByType<RoomStateView>().eye.WorldToScreenPoint(c.bounds.center));
  yield return new WaitForSecondsRealtime(delay);
 }
 IEnumerator TimeTap(RunState r,bool hour,bool hit,Transform clock){
  double limit=Time.realtimeSinceStartupAsDouble+15;
  while(true){
   double d=System.Math.Abs((hour?r.HourPosition:r.MinutePosition)-(hour?r.Target:r.MinuteTarget));
   d=System.Math.Min(d,12-d);
   if(r.Hold<=0&&(hit?d<.29:d>2))break;
   if(Time.realtimeSinceStartupAsDouble>limit)throw new System.Exception("Stopped clock");
   yield return null;
  }
  yield return Touch(clock,.62f);
  if((hour?r.HourSet:r.MinuteSet)!=hit)throw new System.Exception("Wrong stop");
 }
 ThumbPad Pad()=>FindObjectsByType<ThumbPad>().First(b=>b.cap);
 IEnumerator Go(float x,float z){
  var h=FindAnyObjectByType<Hunt>();var pad=Pad();float start=Time.unscaledTime;
  while(Vector2.Distance(new Vector2(h.pos.x,h.pos.z),new Vector2(x,z))>.15f){
   if(Time.unscaledTime-start>6){Debug.LogError("Stuck "+h.pos);Application.Quit(3);yield break;}
   pad=Pad();pad.value=Vector2.ClampMagnitude(new Vector2(x-h.pos.x,z-h.pos.z)*3,1);yield return null;
  }
  pad.value=Vector2.zero;yield return new WaitForSecondsRealtime(.15f);
 }
 void LateUpdate(){
  var h=FindAnyObjectByType<Hunt>();
  if(!h)return;
  bool permitted=h.mode==Hunt.Mode.Return||h.mode==Hunt.Mode.Stairs||h.mode==Hunt.Mode.Caught;
  if(h.Visible!=permitted){Debug.LogError("Cloud visibility mismatch "+h.mode);Application.Quit(4);}
 }
 IEnumerator Start(){
  yield return new WaitForSecondsRealtime(1);
  yield return Shot(0);yield return Click("開始夢境");
  FindAnyObjectByType<InputField>().text="Dreamer01";yield return Shot(1);yield return Click("確認");yield return Shot(2);
  foreach(string d in new[]{"簡易","中等","困難"}){
   yield return Click(FindObjectsByType<Button>().First(b=>b.name.StartsWith(d)).name,.75f);
   var r=Run;var v=FindAnyObjectByType<RoomStateView>();var s=v.transform.Find("Study");
   var clock=s.Find("Clock");var h=FindAnyObjectByType<Hunt>();
   if(d=="簡易")yield return Shot(24);
   yield return Go(-.6f,-2.62f);yield return Click("拾取鑰匙");
   if(d=="簡易"){Pad().value=Vector2.down;yield return new WaitForSecondsRealtime(.7f);if(!h.Visible)throw new System.Exception("Missing cloud");yield return Shot(25);Pad().value=Vector2.zero;yield return new WaitForSecondsRealtime(1.5f);yield return Shot(3);}
   for(int p=1;p<=3;p++){
    yield return Go(-2.24f,-1.1f);yield return Go(-2.24f,p==1?.22f:p==2?.05f:2.31f);
    yield return Click("拾起殘頁");
    if(p==1){yield return Go(-2.23f,2.4f);yield return Go(1.45f,2.4f);}
    else {yield return Go(-2.24f,-.8f);yield return Go(2.48f,-.8f);if(p==2)yield return Go(2.48f,1.05f);}
    yield return Click("拾起殘頁",.55f);if(p==2)yield return Shot(4);yield return Click("合上筆記");
    if(p==1){
     yield return Go(.3f,2.4f);yield return Click("查看掛鐘",1.3f);
     if(d=="簡易")yield return Shot(8);
     yield return TimeTap(r,true,true,clock);yield return TimeTap(r,false,true,clock);yield return new WaitForSecondsRealtime(1.45f);
    }else if(p==2){
     yield return Go(2.45f,-.5f);yield return Go(-.16f,-.5f);yield return Click("檢查書桌",1.2f);
     if(d=="簡易")yield return Shot(6);
     for(int j=0;j<r.Order.Length;j++)if(r.Order[j]!=r.Goal[j]){
      int k=System.Array.IndexOf(r.Order,r.Goal[j]);
      foreach(int i in new[]{j,k})yield return Click(FindObjectsByType<Button>().First(b=>b.name.StartsWith((i+1)+" ")).name);
     }
     yield return Click("確認校準",2);yield return Go(2.45f,-.51f);
    }else{
     yield return Go(2.55f,2.58f);yield return Click("檢查門鎖",1.25f);
     if(d=="簡易")yield return Shot(7);
     for(int n=0;n<6&&r.Dial[1]!=r.Anchors[1];n++)yield return Touch(v.door.Find("Dial1"));
     yield return Click("確認校準",2);
    }
    yield return Go(2.78f,2.5f);yield return Click("開門",2.6f);
   }
   if(d=="簡易"){yield return Shot(26);yield return Click("回頭看");yield return Shot(27);yield return Click("回頭看");}
   if(d=="困難"){
    yield return new WaitForSecondsRealtime(5);
    if(Result.HasValue||h.mode!=Hunt.Mode.Caught)throw new System.Exception("Loss");
    yield return Shot(28);yield return Click("從牢籠重來",.7f);
    if(Run.Id==r.Id||FindAnyObjectByType<Hunt>().mode!=Hunt.Mode.Cage)throw new System.Exception("Retry");
    Debug.Log("Passed 困難 caught and retry");break;
   }
   Pad().value=Vector2.up;yield return new WaitForSecondsRealtime(8.6f);
   if(Result.Value.attempts!=3)throw new System.Exception("Attempts");
   yield return Shot(5);Debug.Log("Passed "+d);yield return Click("重新選關");
  }
  Debug.Log("WALK PASS");Application.Quit();
 }
}







