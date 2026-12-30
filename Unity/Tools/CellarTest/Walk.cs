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
  System.IO.File.WriteAllBytes(Application.dataPath+"/../../test"+i+".png",t.EncodeToPNG());Destroy(t);
 }

 IEnumerator Start(){
  yield return new WaitForSecondsRealtime(1);
  yield return Shot(0);yield return Click("開始夢境");
  FindAnyObjectByType<InputField>().text="Dreamer01";yield return Shot(1);yield return Click("確認");yield return Shot(2);
  yield return Click(FindObjectsByType<Button>().First(b=>b.name.StartsWith("簡易")).name,.75f);

  var ui=FindAnyObjectByType<DreamUI>();
  yield return ui.Probe(Shot);
  yield return new WaitForSecondsRealtime(1.8f);
  var h=FindAnyObjectByType<Hunt>();
  if(!h||h.mode!=Hunt.Mode.Room)throw new System.Exception("Study transition");
  yield return Shot(3);
  Debug.Log("BASEMENT PASS");
  Run.Discover(0);Run.HourSet=true;
  h.pos=new Vector3(-4,1.61f,1);h.Step(Vector2.left,Vector2.zero,.05f);
  for(int i=0;i<7;i++)h.Step(Vector2.zero,Vector2.zero,.085f);
  if(!h.Visible||h.mode!=Hunt.Mode.Return)throw new System.Exception("Missing grab");
  yield return Shot(23);
  for(int i=0;i<20;i++)h.Step(Vector2.zero,Vector2.zero,.09f);
  if(h.Visible||h.mode!=Hunt.Mode.Room||Run.Pages!=1||!Run.HourSet||Result.HasValue)throw new System.Exception("Progress lost");
  Debug.Log("RETURN PASS");
  if(Resources.LoadAll<AudioClip>("Foley").Length!=22)throw new System.Exception("Audio count");
  var studyUI=FindAnyObjectByType<DreamUI>();
  studyUI.TestVictory();yield return null;yield return Shot(25);
  if(!FindObjectsByType<Text>().Any(x=>x.text=="恭 喜 通 關"))throw new System.Exception("Result");
  if(!FindObjectsByType<AudioSource>().Any(x=>x.clip&&x.clip.name=="victory"&&!x.loop))throw new System.Exception("Score");
  Debug.Log("AUDIO PASS");Application.Quit();
 }
}
public partial class DreamUI{
 public void TestVictory(){
  Run.Layers=3;Run.Phase=DreamPhase.Finished;Run.Escape();Finish(123);
  // Render the results without uploading or adding a fake attempt to PlayerPrefs.
  scene="Result";record=new ResultUploader.Record{status="本機測試"};
  StudyView.Score(true);Draw();enabled=false;
 }
 public IEnumerator Probe(System.Func<int,IEnumerator> shot){
  void Frames(int count,float x=0,float y=0){for(int i=0;i<count;i++)VaultFrame(.05f,new Vector2(x,y),Vector2.zero,false);}
  void F()=>VaultFrame(0,Vector2.zero,Vector2.zero,true);
  Frames(6,0,1);yield return shot(24);F();Frames(60);yield return shot(15);
  if(stage!=Prologue.Cellar)throw new System.Exception("Unlock");
  here=new Vector3(-1.92f,1.61f,.35f);tilt=23;Frames(1);yield return shot(19);F();yield return shot(20);
  if(!hasDriver)throw new System.Exception("Tool");
  here=new Vector3(0,1.61f,-3.21f);
  Frames(23,0,1);heading=45;tilt=23;yield return shot(16);F();
  heading=40;tilt=-19;Frames(36,0,1);yield return shot(17);F();
  if(!placed)throw new System.Exception("Chair");
  F();Frames(56);yield return shot(18);Frames(131,0,1);yield return shot(21);
  if(stage!=Prologue.Hatch)throw new System.Exception("Hatch");
  F();Frames(7);yield return shot(22);Frames(18);F();Frames(23);
  if(stage!=Prologue.Light||removed!=2)throw new System.Exception("Screws");
  Frames(36);
 }
}
