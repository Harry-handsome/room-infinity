using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using static GameSession;
public partial class DreamUI {
 Hunt hunt;
 bool freeMouse;
 Text controlHint;
 void ReleaseMouse()=>Keys.Capture(false);
 void OnDisable(){ReleaseMouse();}
 void OnApplicationFocus(bool active){if(Keys.Touch)return;if(!active){freeMouse=true;ReleaseMouse();}else if(chase)freeMouse=false;}
 static string Resume=>Browser.On?"點一下畫面，繼續轉頭":"Esc 或 Tab  繼續轉頭";
 // Esc and Tab free the mouse. A browser frees it by itself on Esc, and only a click can take it back.
 void Pointer(){
  if(Browser.Lost())freeMouse=true;
  else if(Browser.On&&Keys.Down(KeyCode.Escape))freeMouse=true;
  else if(Keys.Down(KeyCode.Escape)||Keys.Down(KeyCode.Tab))freeMouse=!freeMouse;
  else if(freeMouse&&Browser.On&&Input.GetMouseButtonDown(0)&&!OverButton())freeMouse=false;
 }
 static bool OverButton(){
  var hits=new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();var all=UnityEngine.EventSystems.EventSystem.current;
  all.RaycastAll(new UnityEngine.EventSystems.PointerEventData(all){position=Input.mousePosition},hits);
  return hits.Exists(h=>h.gameObject.GetComponentInParent<Button>());
 }
 bool MouseView(){
  bool explore=hunt&&!ending&&!moving&&!leaving&&!notes&&!study.detail&&
   (chase?hunt.mode==Hunt.Mode.Stairs:study.AtRest&&!Run.Busy);
  if(!explore||!Keys.Focused){ReleaseMouse();return false;}
  if(Keys.Touch){if(controlHint)controlHint.text="";return true;}
  Pointer();
  if(controlHint)controlHint.text=freeMouse?Resume:"";if(keyRow)keyRow.SetActive(!freeMouse);
  if(freeMouse){ReleaseMouse();return false;}
  Keys.Capture(true);
  return true;
 }
 Text hintLine,lampLine,verb,distanceLine;
 Button use;
 int shown=-2;
 bool chase,ending;
 static readonly string[] verbs={"拾取鑰匙","拾起殘頁","拾起殘頁","查看掛鐘","檢查書桌","檢查門鎖","開門"};
 GameObject keyRow;
 // Height of the line of keys, and of the track on the cloud road.
 float KeysY=>By(-596,-428);
 float RailY=>By(574,430);
 // One line of keyboard keys and what they do. Phones have buttons instead.
 void KeyRow(float y,params string[] pairs){
  if(Keys.Touch)return;
  float Cap(string s)=>Mathf.Max(44,s.Length*(s[0]<128?15:24)+22);
  float width=-26;for(int i=0;i<pairs.Length;i+=2)width+=Cap(pairs[i])+8+pairs[i+1].Length*25+26;
  var row=Pic("Plate",0,y,Mathf.Min(By(944,1240),width+64),70);keyRow=row.gameObject;float x=-width/2;
  for(int i=0;i<pairs.Length;i+=2){
   float w=Cap(pairs[i]);var cap=Pic("KeyCap",x+w/2,0,w,44,row.transform);var t=Ink(Label(pairs[i],2,22,0,w,40,cap.transform));t.fontStyle=FontStyle.Bold;x+=w+8;
   float n=pairs[i+1].Length*25;Label(pairs[i+1],0,24,x+n/2,n+20,40,row.transform).color=Cream;x+=n+26;
  }
 }
 void Controls(bool running){
  if(running){KeyRow(KeysY,"WASD","移動","空白鍵","跳躍","R","回頭看");controlHint=Label("",KeysY,29);return;}
  KeyRow(KeysY,"WASD","移動","F","互動","E","點燈","N","筆記","H","提示","Esc","游標");
  controlHint=Label("",KeysY,29);
  var dot=Pic("Gem",0,0,14,14);dot.color=new Color(1,1,1,.8f);
  float hintY=By(402,-340);Veil(0,hintY,By(760,900),84,.72f);hintLine=Label("",hintY,37,0,900);hintLine.font=titleFont;
  // A phone shows a button for the lamp, so there the line only sits under the hint.
  float lampY=Keys.Touch?232:-270;lampLine=Label("",lampY,33);lampLine.color=new Color(1,.84f,.5f);
  use=Btn("靠近",-281,Interact,0,380,true);verb=use.GetComponentInChildren<Text>();shown=-2;
  RefreshPrompt();
 }
 void RefreshPrompt(){
  if(!use||!hintLine)return;
  bool taken=hunt.mode==Hunt.Mode.Return;
  hintLine.text=taken?(shaken?"夢魘抓住了你。線索還在，機關卻被打亂了…":"夢魘抓住了你。記憶還在…"):hunt.hint;
  bool lamp=!taken&&hunt.AtLamp&&Run.Editable&&Run.Haunt>.05;
  lampLine.text=!lamp?"":Run.Oil>0?Plain("[ E ]  點亮檯燈，逼退夢魘"):"燈油用完了…";
  int id=hunt.mode==Hunt.Mode.Return?-1:hunt.action;
  if(id>=0){
   var point=room.eye.WorldToScreenPoint(hunt.target+Vector3.up*(id==1||id==2?.28f:.16f));
   var at=Stage.Spot(point);
   if(point.z<.04f||Mathf.Abs(at.x)>Stage.Wide/2||Mathf.Abs(at.y)>Tall/2)id=-1;
   else {
    // The clock face has to stay readable, so its button sits below it.
    if(id==3)at=Stage.Spot(room.eye.WorldToScreenPoint(hunt.target+Vector3.down*.98f));
    ((RectTransform)use.transform).anchoredPosition=new Vector2(Mathf.Clamp(at.x,-By(262,425),By(262,425)),Mathf.Clamp(at.y,id==3?By(-330,-210):By(-262,-190),190));
   }
  }
  if(id==shown)return;
  shown=id;use.gameObject.SetActive(id>=0);
  if(id>=0){verb.text=Plain("[ F ]   "+verbs[id]);verb.color=new Color(.99f,.95f,.84f,.94f);use.name=verbs[id];}
 }
 void Interact(){
  if(notes||moving||leaving||Run.Busy||!study.AtRest||hunt.mode==Hunt.Mode.Return)return;
  hunt.Locate();
  if(shown!=hunt.action||shown<0)return;
  if(shown<=2){
   Run.Discover(shown-1);study.Sync(Run,false);hunt.Locate();Foley.Play("paper");
   if(Run.HasClue)Notebook();else Say("撿到一張殘頁。還少另一半。");
  }else if(shown==6)Exit();else Focus(true);
 }
 void Relight(){
  if(!hunt.AtLamp||!Run.Editable)return;
  if(Run.Relight()){study.Haunting.Flare();Foley.Play("light",.85f);Say("燈亮了，牆上的影子退了回去。");}
  else if(Run.Oil<1)Say("燈油用完了。只能快一點。");
 }
 void Travel(){
  bool locked=MouseView();
  if(!hunt||ending||!Keys.Focused)return;
  if(study.Ready&&!notes&&!moving&&!leaving&&Run.Editable&&!Run.Seized){
   if(Run.Phase==DreamPhase.Clock&&Keys.Down(KeyCode.F)){Stop();return;}
   else if(Run.Phase!=DreamPhase.Clock){
    for(int i=0;i<(Run.Phase==DreamPhase.Arrangement?Run.Order.Length:2);i++)
     if(Keys.Down((KeyCode)((int)KeyCode.Alpha1+i))){if(Run.Phase==DreamPhase.Arrangement)Pick(i);else Spin(i,1);}
    if(Keys.Down(KeyCode.Return)){Submit();return;}
   }
   if(Keys.Down(KeyCode.Q)||Keys.Down(KeyCode.Backspace)){Focus(false);return;}
  }
  if(!chase&&!moving&&!leaving&&!Run.Busy&&Keys.Down(KeyCode.N)){
   if(notes){Foley.Play("paper");notes=false;ClosePopup();Draw();}else Notebook();return;
  }
  if(!chase&&!moving&&!leaving&&!notes&&!Run.Busy&&Keys.Down(KeyCode.H)){info=!info;feedback="";Draw();}
  if(!chase&&(!study.AtRest||Run.Busy||moving||leaving||notes))return;
  if(hunt.mode==Hunt.Mode.Caught){if(Keys.Down(KeyCode.Return)||Keys.Down(KeyCode.R))RetryClouds();return;}
  var turn=locked?Keys.Look:Vector2.zero;
  if(chase&&Keys.Down(KeyCode.R)){Foley.Play("ui");hunt.rear=!hunt.rear;}
  hunt.Step(Keys.Stick(),turn,Time.unscaledDeltaTime,chase&&Keys.Down(KeyCode.Space));
  if(!chase){
   RefreshPrompt();
   if(Keys.Down(KeyCode.F))Interact();
   else if(Keys.Down(KeyCode.E))Relight();
   return;
  }
  if(hunt.mode==Hunt.Mode.Caught){
   hunt.CameraPose();Draw();Foley.Play("grab");return;
  }
  if(hunt.mode==Hunt.Mode.Escape){
   ending=true;Run.Escape();Finish(Seconds);StartCoroutine(Dawn());return;
  }
  if(distanceLine){
   var road=hunt.Road;float end=road.End;
   distanceLine.text=$"出口  {Mathf.Max(0,end-hunt.progress):0} m";
   youPip.anchoredPosition=new Vector2(-360+720*Mathf.Clamp01(hunt.progress/end),Edge(RailY)+5*Mathf.Abs(Mathf.Sin(Time.unscaledTime*6)));
   foePip.anchoredPosition=new Vector2(-360+720*Mathf.Clamp((hunt.progress-hunt.gap)/end,-.09f,1),Edge(RailY));foePip.localScale=Vector3.one*(1+.12f*Mathf.Sin(Time.unscaledTime*9));
  }
 }
 IEnumerator Dawn(){
  foreach(Transform t in root)t.gameObject.SetActive(false);
  born=Time.unscaledTime;Shade(new Color(.13f,.07f,.24f));
  var rays=Pic("Rays",0,120,1700,1700);rays.color=new Color(1,.82f,.5f,.34f);rays.gameObject.AddComponent<Drift>().spin=8;
  Come(Pic("HeroDawn",0,150,860,410),0,0,140);Come(Title("天亮了。",-130,70),.25f,0,-40);Come(Title("原來留下記憶，\n不代表必須永遠留在過去。",-260,40),.5f,0,-40).lineSpacing=1.2f;
  yield return new WaitForSecondsRealtime(2.4f);Go("Result");
 }
 RectTransform youPip,foePip;
 void RetryClouds(){Run.RetryChase();hunt.RestartChase();Draw();}
 void StairsUI(){
  if(hunt.mode==Hunt.Mode.Caught){
   var bar=Pic("Plate",0,By(505,372),760,170);Pic("PipFoe",-278,0,104,104,bar.transform).gameObject.AddComponent<Drift>().pulse=.10f;Pic("PipFoe",278,0,104,104,bar.transform).gameObject.AddComponent<Drift>().pulse=.10f;
   Title("被夢魘抓住了",0,64,0,460,bar.transform).color=new Color(1,.80f,.42f);
   Btn("從雲路起點重來    [ Enter ]",By(-436,-400),RetryClouds,By(0,-190),By(760,660),true,"IconRetry");
   Btn("回首頁",By(-556,-400),Home,By(0,350),By(416,360),false,"IconHome");return;
  }
  Pic("Plate",0,RailY-8,By(934,1000),By(130,122));Pic("Track",0,RailY,820,40);
  Pic("PipGate",396,RailY+6,84,84);foePip=Pic("PipFoe",-425,RailY,70,70).rectTransform;youPip=Pic("PipYou",-360,RailY,62,62).rectTransform;
  distanceLine=Label("",RailY-By(46,42),28,0,500,50);
  float adviceY=Keys.Touch?440:-322;Veil(0,adviceY,1000,130,.74f);Label("裂開的雲是捷徑，但撐不了多久。\n繞遠路比較穩，也比較慢。",adviceY,32).color=new Color(1,.90f,.66f);
  Controls(true);
 }
}
