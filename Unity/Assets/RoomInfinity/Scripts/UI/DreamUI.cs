using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System;
using System.Linq;
using System.Collections;
using static GameSession;
public partial class DreamUI:MonoBehaviour {
 public RoomStateView room;
 public RectTransform root;
 public Button template;
 public GoogleFormConfig form=new GoogleFormConfig();
 public Font font;
 string scene;
 static string warning;
 bool loading;
 int wide,tall;
 int page,index;
 double start;
 Text timer,status;
 GameObject modal;
 Transform CurrentLayer => modal ? modal.transform : root;
 ResultUploader cloud;
 ResultUploader.Record record;
 string[] names={"書","鑰匙","杯","燈","相框"};
 string Symbol(int i)=>"月星日山水葉"[i].ToString();
 string Stamp(int s)=>$"{s/60:00}:{s%60:00}";
 int Seconds=>(int)(Time.realtimeSinceStartupAsDouble-start);
 Color Navy=new Color32(24,35,49,250),Cream=new Color32(241,232,214,255),Gold=new Color32(217,183,121,255),Teal=new Color32(114,200,202,255);
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
 static void ResetData(){Clear();Name="";warning=null;}
 void Go(string to){
  if(loading)return;loading=true;ReleaseMouse();Curtain.Cover(()=>{if(to=="Main"||to=="Level")Clear();SceneManager.LoadScene(to);});
 }
 void Home()=>Go("Main");
 // The page calls this when the name box is closed.
 string typed="";
 public void NameTyped(string value){Browser.Named();typed=value.Trim();if(scene=="Info"){Draw();if(Identify(typed))Go("Level");}}
 StudyView study;
 void Start(){
  scene=gameObject.scene.name;
  if((scene=="Level"&&Name=="")||((scene=="Game"||scene=="Basement")&&(Run==null||Result.HasValue))||(scene=="Result"&&!Result.HasValue)){
   warning="缺少本局資料，請重新開始夢境。";Home();return;
  }
  // The game carries its own fonts, so every page looks the same on every platform.
  font=Resources.Load<Font>("Fonts/Dream");titleFont=Resources.Load<Font>("Fonts/DreamTitle");
  typed=Name;born=Time.unscaledTime+(Curtain.Busy?.22f:0);Scale();
  if(scene=="Basement"){LoadVault();return;}
  study=gameObject.AddComponent<StudyView>();study.Setup(room);study.aside=scene=="Main"?By(0,235):0;StudyView.Score(scene=="Result");
  if(scene!="Game"){display=PuzzleGenerator.Generate(Difficulty.Easy,17);study.Sync(display,true);}
  

  if(scene=="Game"){
   hunt=new GameObject("Dream path").AddComponent<Hunt>();hunt.Setup(room);hunt.Locate();
   Pace.Rate();
  }
  Layout();
  if(scene=="Game"){
   study.Sync(Run,true);
   foreach(var c in room.GetComponentsInChildren<Collider>(true)){
    var target=c.transform;
    var trigger=c.gameObject.AddComponent<EventTrigger>();
    var ev=new EventTrigger.Entry{eventID=EventTriggerType.PointerClick};
    ev.callback.AddListener(_=>World(target));trigger.triggers.Add(ev);
   }
  }
  if(scene=="Result"){cloud=gameObject.AddComponent<ResultUploader>();record=cloud.StartResult(Result.Value,form);}
  Draw();start=scene=="Game"&&departure>0?departure:Time.realtimeSinceStartupAsDouble;
  if(warning!=null){Popup(warning);warning=null;}
  if(scene=="Game")Night();
 }
 float fitted,born;
 Font titleFont;
 static Texture2D veil;
 // A soft dark band, so text stays readable without boxing in the view.
 RawImage Veil(float x,float y,float w,float h,float strength=.72f){
  if(!veil){
   veil=new Texture2D(64,16,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
   for(int i=0;i<64;i++)for(int j=0;j<16;j++){
    float a=Mathf.SmoothStep(0,1,Mathf.Min(i,63-i)/16f)*Mathf.SmoothStep(0,1,(Mathf.Min(j,15-j)+.5f)/5);
    veil.SetPixel(i,j,new Color(1,1,1,a));
   }
   veil.Apply();
  }
  var v=Node<RawImage>(x,y,w,h);v.texture=veil;v.color=new Color(.035f,.028f,.075f,strength);v.raycastTarget=false;return v;
 }
 bool info, notes, leaving, moving, shaken;
 string feedback="";
 double feedbackEnd;
 RunState display;
 float jolt=-9;
 void Night(){int p=Mathf.Clamp((int)Run.Phase,1,3)-1;Curtain.Announce("第 "+"一二三"[p]+" 夜",new[]{"時 鐘","書 桌","門 鎖"}[p]);}
 void Wrong(string message,float duration=2.3f){jolt=Time.unscaledTime;Say(message,duration);}
 void Say(string message,float duration=2.3f){
  feedback=message;feedbackEnd=Time.unscaledTimeAsDouble+duration;Draw();
 }
 void World(Transform t){
  if(modal||Run.Busy||loading||moving||leaving)return;
  if(chase||!study.Ready)return;
  bool dial=t.name=="Dial0"||t.name=="Dial1";
  bool clock=t.name=="Clock";
  if(t.name=="Radio"){Foley.Play("dial");Say(Story(),4);return;}
  int prop=Array.FindIndex(room.props,x=>t.IsChildOf(x));
  if(prop<0&&t.name=="Photo"){Notebook();return;}
  if(!study.Ready)return;
  if(Run.Phase==DreamPhase.Clock&&clock)Stop();
  if(Run.Phase==DreamPhase.Arrangement&&prop>=0&&prop<Run.Config.N)Pick(Array.IndexOf(Run.Order,prop));
  if(Run.Phase==DreamPhase.ExitCode&&dial)Spin(t.name=="Dial0"?0:1,1);
 }
 void Focus(bool close){
  if(moving||Run.Busy||Run.Open||leaving||!Run.HasClue)return;
  moving=true;notes=info=false;feedback="";Foley.Play(close?new[]{"tick","swap","dial"}[(int)Run.Phase-1]:"ui");study.detail=close;Draw();
 }
 void Pick(int i){Foley.Play(Run.Selected<0?"ui":"swap");Run.Select(i);feedback="";Draw();}
 void Spin(int i,int step){Foley.Play("dial");Run.Spin(i,step);feedback="";Draw();}
 void Stop(){
  if(!study.Ready||Run.Hold>0||!Run.Editable||leaving)return;
  Foley.Play("tick");bool ok=Run.StopHand();
  if(Run.Open){Complete();return;}
  Foley.Play(ok?"dial":"wrong");
  if(ok)Say("時針停住了。接著停下藍色長針。",1.6f);else Wrong("偏了。黑暗又近了一點。",1.6f);
 }
 void Complete(){
  study.Sync(Run,false);Foley.Play("pass");StartCoroutine(ReturnToRoom());
 }
 IEnumerator ReturnToRoom(){
  moving=true;feedback="";notes=info=false;Draw();
  yield return new WaitForSecondsRealtime(.68f);
  study.detail=false;
  yield return new WaitUntil(()=>study.AtRest);
  moving=false;Draw();
 }
 void Scale(){
  var canvas=root.GetComponentInParent<Canvas>();var a=Stage.Area;
  root.localPosition=(Vector3)(a.center-new Vector2(Screen.width,Screen.height)*.5f)/canvas.scaleFactor;root.localScale=Vector3.one*Unit/canvas.scaleFactor;
  if(room)Stage.Fit(room.eye);
 }
 void Layout(){
  Scale();
  if(chase){hunt.CameraPose();return;}
  if(hunt){study.walkPos=hunt.pos;study.walkRot=Quaternion.Euler(hunt.pitch,hunt.yaw,0);}
  study.Frame(scene=="Game");
 }
 void Update(){
  Back();Deck();
  if(loading)return;
  // The canvas learns about a new picture size one frame later, so its scale is watched too.
  float now=root.GetComponentInParent<Canvas>().scaleFactor;if(now!=fitted){fitted=now;Scale();}
  if(wide!=Screen.width||tall!=Screen.height){wide=Screen.width;tall=Screen.height;Scale();if(scene!="Basement"&&!modal&&study)Draw();}
  if(scene=="Basement"){VaultInput();return;}
  Travel();Layout();if(chase)return;
  Haunt();
  if(hunt&&!notes&&!moving&&!leaving&&!study.detail&&study.AtRest)RefreshPrompt();
  FadeTip();Tremble();
  if(scene=="Game" && timer){timer.text=Stamp(Seconds)+"　　嘗試 "+Run.Attempts+" 次";if(Run.Phase!=DreamPhase.Clock&&!Run.Busy)study.Sync(Run,false);}
  if(scene=="Game"&&!Run.Busy&&!notes){
   if(moving&&!Run.Open&&(study.Ready||study.AtRest)){moving=false;Draw();}
   if(feedback!=""&&Time.unscaledTimeAsDouble>feedbackEnd){feedback="";Draw();}
  }
  if(status)status.text=record.status;
 }
 // The nightmare comes closer while the player is thinking or searching, never while reading or in a transition.
 void Haunt(){
  if(scene!="Game"||shaken&&hunt.mode==Hunt.Mode.Return)return;
  shaken=false;
  if(notes||moving||leaving||Run.Busy||Run.Open||!Keys.Focused||hunt.mode!=Hunt.Mode.Room)return;
  Run.Creep(Mathf.Min(.1f,Time.unscaledDeltaTime));
  if(Run.Seized)StartCoroutine(Taken());
 }
 IEnumerator Taken(){
  moving=true;info=notes=false;feedback="";study.detail=false;Draw();
  yield return new WaitUntil(()=>study.AtRest);
  Run.Shaken();study.Sync(Run,true);moving=false;shaken=true;hunt.Seize();Draw();
 }
 void LateUpdate(){
  if(loading||!study)return;
  var r=scene=="Game"?Run:display;
  if(r==null||r.Busy||r.Phase!=DreamPhase.Clock||r.Open)return;
  r.Tick(Time.unscaledDeltaTime);
  study.Sync(r,false);
 }
 RectTransform Place(RectTransform t,float x,float y,float w,float h){
  t.anchorMin=t.anchorMax=t.pivot=new Vector2(.5f,.5f);t.anchoredPosition=new Vector2(x,y);t.sizeDelta=new Vector2(w,h);return t;
 }
 T Node<T>(float x,float y,float w,float h,Transform parent=null) where T:Graphic{
  var g=new GameObject(typeof(T).Name,typeof(RectTransform));g.transform.SetParent(parent?parent:CurrentLayer,false);
  var v=g.AddComponent<T>();Place(v.rectTransform,x,parent||modal?y:Edge(y),w,h);return v;
 }
 // A plain wash of colour over the whole screen, for fades and behind pop-ups.
 Image Shade(Color c){var p=Node<Image>(0,0,6000,6000);p.color=c;return p;}
 Image Pic(string name,float x,float y,float w,float h,Transform parent=null){
  var v=Node<Image>(x,y,w,h,parent);Kit.Dress(v,name);v.raycastTarget=false;return v;
 }
 // Entrance of one piece of a page. Redraws after the page has settled skip it.
 T Come<T>(T c,float delay,float x=0,float y=0,float size=1) where T:Component{
  if(Time.unscaledTime>born+delay+.55f)return c;
  var a=c.gameObject.AddComponent<Arrive>();a.start=born+delay;a.from=new Vector2(x,y);a.size=size;return c;
 }
 Drift Float(Component c,float y,float speed=1,float phase=0){var d=c.gameObject.AddComponent<Drift>();d.sway=new Vector2(0,y);d.speed=speed;d.phase=phase;return d;}
 void Twinkle(float x,float y,float size,int i,Transform parent=null){
  var d=Pic("Sparkle",x,y,size,size,parent).gameObject.AddComponent<Drift>();d.pulse=.32f;d.dim=.12f;d.speed=1.1f+.23f*(i%4);d.phase=i*1.9f;
 }
 Text Label(string s,float y,int size=35,float x=0,float w=900,float h=84,Transform parent=null){
  var v=Node<Text>(x,y,w,h,parent);var edge=v.gameObject.AddComponent<Shadow>();edge.effectColor=new Color(0,0,0,.8f);edge.effectDistance=new Vector2(1.6f,-1.6f);v.font=font;v.supportRichText=false;v.text=Plain(s);
  // Up to 26 is a small caption on purpose. Everything else keeps a readable size.
  v.fontSize=size<=26?size:Mathf.Max(Keys.Touch?32:28,size);v.color=new Color32(255,249,236,255);v.alignment=TextAnchor.MiddleCenter;v.verticalOverflow=VerticalWrapMode.Overflow;v.raycastTarget=false;return v;
 }
 Text Title(string s,float y,int size,float x=0,float w=900,Transform parent=null){
  var v=Label(s,y,size,x,w,size*1.5f,parent);v.font=titleFont;v.color=new Color32(255,232,178,255);return v;
 }
 static readonly Color Brown=new Color32(62,36,18,255);
 Text Ink(Text v){v.color=Brown;Destroy(v.GetComponent<Shadow>());return v;}
 // What happens on a click, shared by every kind of button.
 void Hook(Button b,string s,Action action){
  b.name=s;
  b.onClick.AddListener(()=>{if(!loading && (!hunt||hunt.mode!=Hunt.Mode.Return) && (!modal || b.transform.IsChildOf(modal.transform)) && !(scene=="Game"&&!chase&&Run!=null&&Run.Seized) && (chase||!(scene=="Game" && Run.Busy))){Foley.Play(s=="合上筆記"?"paper":s=="回頭看"?"jump":"ui",.33f);action();}});
 }
 Button Btn(string s,float y,Action action,float x=0,float w=740,bool accent=false,string icon=null){
  var b=Instantiate(template,CurrentLayer);
  // Fingers need taller buttons than a mouse pointer.
  float high=Keys.Touch?104:88;Place((RectTransform)b.transform,x,modal?y:Edge(y),w+18,high+18);
  Kit.Dress(b.image,accent?"ButtonMain":"Button");Hook(b,s,action);
  var feel=b.gameObject.AddComponent<Feel>();feel.glow=Pic("ButtonGlow",0,0,w+30,high+30,b.transform);feel.glow.color=new Color(1,1,1,0);feel.lit=accent&&w>400?.34f:0;
  float room=icon==null?0:58;
  var caption=Label(s,2,high>90?42:38,room/2,w-44-room,80,b.transform);caption.font=titleFont;
  caption.verticalOverflow=VerticalWrapMode.Truncate;caption.resizeTextForBestFit=true;caption.resizeTextMinSize=22;caption.resizeTextMaxSize=high>90?42:38;
  caption.color=accent?Color.white:new Color32(255,236,192,255);
  if(icon!=null)Pic(icon,room/2-(Mathf.Min(w-44-room,caption.preferredWidth)/2+38),1,52,52,b.transform);
  return b;
 }
 // Round button with a picture, and its name underneath.
 Button Round(string s,string icon,float x,float y,float size,Action action,bool accent=false,string below=null,bool flip=false){
  var b=Instantiate(template,CurrentLayer);Place((RectTransform)b.transform,x,modal?y:Edge(y),size*1.16f,size*1.16f);
  Kit.Dress(b.image,accent?"DiscMain":"Disc");Hook(b,s,action);
  var feel=b.gameObject.AddComponent<Feel>();feel.glow=Pic("Glow",0,0,size*1.7f,size*1.7f,b.transform);feel.glow.color=new Color(1,.9f,.6f,0);
  var art=Pic(icon,0,0,size*.56f,size*.56f,b.transform);if(flip)art.rectTransform.localScale=new Vector3(-1,1,1);
  if(below!=null){var t=Label(below,-size*.5f-20,24,0,size+40,40,b.transform);t.color=Cream;}
  return b;
 }
 IEnumerator Stardust(RectTransform p,int j){
  while(p){
   float age=Time.unscaledTime*.23f+j*.618f;
   int across=(int)Stage.Wide-40;p.anchoredPosition=new Vector2(((j*421)%across)-across/2+32*Mathf.Sin(age*5),(Mathf.Repeat(age,1)-.5f)*(Stage.High+70));
   p.localRotation=Quaternion.Euler(0,0,age*270);yield return null;
  }
 }
 void Draw(){
  foreach(Transform t in root){t.gameObject.SetActive(false);Destroy(t.gameObject);}
  modal=null;
  if(scene=="Game"){if(chase)StairsUI();else Game();return;}
  if(scene=="Main"){Front();return;}
  Shade(new Color(.045f,.025f,.12f,.42f));Pic("Border",0,0,Stage.Wide-12,Stage.Area.height/Unit-12);
  for(int i=0;i<6;i++)Twinkle(new[]{-410,415,-385,392,-300,330}[i]*By(1,1.38f),new[]{590,602,-600,-585,505,-505}[i]*By(1,.72f),new[]{30,24,26,34,20,20}[i],i);
  string head=scene=="Help"?"操 作 說 明":scene=="Info"?"留 下 名 字":scene=="Level"?"選 擇 夢 境":"恭 喜 通 關";
  if(scene=="Help")Help();else if(scene=="Info")Info();else if(scene=="Level")Level();else Victory();
  var top=Pic("Ribbon",0,By(562,404),620,132);var name=Title(head,-6,48,0,400,top.transform);Come(top,0,0,120);
  if(name)Come(Btn("回首頁",By(-573,-404),Home,scene=="Level"?By(0,-405):0,By(330,310),false,"IconHome"),.3f,0,-90);
 }
 void Board(){Come(Pic("Panel",0,By(-6,-10),By(920,1190),By(1024,652)),.05f,0,-60);}
 void Front(){
  float low=-Stage.Area.height/Unit/2;
  bool tall=Stage.Upright;float x=By(0,-292);
  Pic("Border",0,0,Stage.Wide-12,Stage.Area.height/Unit-12);
  // Clouds drift past in front of the floating study.
  for(int i=0;i<4;i++){
   var c=Node<Image>(new[]{-420,160,430,-120}[i],0,new[]{420,300,380,260}[i],new[]{188,134,170,116}[i]);Kit.Dress(c,"CloudOne");c.raycastTarget=false;c.color=new Color(1,1,1,new[]{.92f,.62f,.85f,.5f}[i]);
   c.rectTransform.anchoredPosition=new Vector2(c.rectTransform.anchoredPosition.x,(tall?new[]{low+330,-95,low+440,95}:new[]{low+190,-60,low+270,130})[i]);
   var d=c.gameObject.AddComponent<Drift>();d.travel=new[]{13,-8,18,10}[i];d.range=By(1500,1800);d.sway=new Vector2(0,7);d.phase=i*2;
  }
  var bank=Pic("CloudBank",0,0,By(1180,1480),By(498,625));bank.rectTransform.anchoredPosition=new Vector2(0,low+By(6,-90));Float(bank,9,.6f);
  var logo=Pic("Logo",x,By(372,196),By(880,640),By(528,384));Come(logo,0,0,60,.8f);Float(logo,9,.9f);
  for(int i=0;i<7;i++)Twinkle(new[]{-392,402,-330,350,-96,120,8}[i]*By(1,.727f),new[]{150,92,-40,-62,214,206,236}[i]*By(1,.727f),new[]{54,44,30,34,24,28,20}[i],i,logo.transform);
  StartCoroutine(Meteor());
  Come(Btn("開始夢境",By(-372,-88),()=>Go("Info"),x,By(560,480),true,"IconMoon"),.25f,0,-120);Come(Btn("操作說明",By(-488,-196),()=>Go("Help"),x,By(560,480),false,"IconNotes"),.36f,0,-120);
  var strip=Pic("Plate",x,By(-590,-304),By(800,600),78);Label("找齊殘頁，推理三道鎖。別讓檯燈熄滅。",0,30,0,By(760,580),60,strip.transform).color=Cream;Come(strip,.48f,0,-80);
 }
 // A shooting star now and then.
 IEnumerator Meteor(){
  bool tall=Stage.Upright;var m=Pic("Glow",0,0,250,9);var t=m.rectTransform;t.SetSiblingIndex(1);t.localRotation=Quaternion.Euler(0,0,28);m.color=new Color(1,.95f,.8f,0);
  for(int i=0;t;i++){
   yield return new WaitForSecondsRealtime(1.6f+i%3*1.3f);
   var a=tall?new Vector2(420-i%3*170,560-i%2*140):new Vector2(610-i%3*190,440-i%2*110);
   for(float u=0;u<1&&t;u+=Time.unscaledDeltaTime*1.5f){t.anchoredPosition=a+new Vector2(-620,-330)*u;m.color=new Color(1,.95f,.8f,Mathf.Sin(u*Mathf.PI));yield return null;}
   if(m)m.color=Color.clear;
  }
 }
 void Help(){
  string[] titles={"從地下室逃出去","第一夜　時鐘","第二夜　書桌","第三夜　門鎖","記憶筆記","夢魘逼近","最後的雲路","走出夢境"};
  string[] tips={"按 F 拿鑰匙和螺絲起子，把椅子拖到風口下。\n爬進風管後按住 W 前進，按 F 拆螺絲。","照片只剩短針。殘頁會告訴你長針多走了幾格。按 F 停針。","殘頁只寫物品之間的關係。推出順序，用數字鍵交換，Enter 確認。","符號藏在房間各處。依殘頁找到兩個，左放時間，右放位置。","兩張殘頁合起來只有一個答案。按 N 翻閱。","燈光變暗，代表它靠近了。走近書桌按 E 點燈，燈油有限。","裂開的雲是捷徑，踩上去很快就會崩落。遠路較慢但安全。","難度、嘗試次數和時間都會記錄。"};
  // The upright page stacks title, picture and text. The wide page puts the picture on the left and the rest beside it.
  bool tall=Stage.Upright;float x=By(0,352);
  Board();Come(Title(titles[page],By(420,212),By(46,42),x,By(900,430)),.1f,60);
  var tex=Resources.Load<Texture2D>((tall?"Guide":"GuideWide")+new[]{24,1,2,3,4,14,26,5}[page]);
  var frame=Pic("Frame",By(0,-212),By(62,-10),By(512,682),By(664,526));Come(frame,.12f,90);
  if(tex){var shot=Node<RawImage>(0,0,By(454,624),By(606,468),frame.transform);shot.texture=tex;shot.raycastTarget=false;shot.transform.SetAsFirstSibling();}
  Come(Label(tall?(Keys.Touch?TouchTips:tips)[page]:tips[page].Replace(" ",""),By(-338,46),By(32,30),x,By(770,400),By(130,260)),.22f,60);
  for(int i=0;i<8;i++){var g=Pic("Gem",x+(i-3.5f)*By(44,40),By(-436,-116),i==page?36:22,i==page?36:22);if(i!=page)g.color=new Color(1,1,1,.4f);else g.gameObject.AddComponent<Drift>().pulse=.14f;}
  void Turn(int by){page+=by;born=Time.unscaledTime;Foley.Play("paper",.4f);Draw();}
  if(page>0)Round("上一頁","IconNext",By(-355,x-90),By(62,-212),By(112,100),()=>Turn(-1),false,null,true);
  if(page<7)Round("下一頁","IconNext",By(355,x+90),By(62,-212),By(112,100),()=>Turn(1),true);
 }
 void Info(){
  Board();float x=By(0,284);
  var moon=Pic("HeroName",By(0,-280),By(264,0),By(800,590),By(427,315));Come(moon,.1f,0,70,.86f);Float(moon,7,.8f);
  Come(Title("你還記得自己的名字嗎？",By(2,204),By(50,46),x,By(900,580)),.2f,0,-40);
  Come(Label("請使用暱稱，限 1 至 20 個字元",By(-64,138),By(31,28),x,By(900,580)),.25f,0,-40).color=Cream;
  float line=By(560,400);var bg=Pic("Paper",x,By(-170,32),By(770,560),By(150,136));bg.raycastTarget=true;var txt=Ink(Label("",0,By(40,36),26,line,90,bg.transform));InputField f=null;
  var quill=Pic("IconQuill",By(-292,-204),4,58,58,bg.transform);quill.color=Brown;var nib=quill.gameObject.AddComponent<Drift>();nib.sway=new Vector2(5,3);nib.speed=2.6f;
  if(Browser.On){
   // Browsers cannot type Chinese into a Unity text box, so the page shows its own.
   txt.text=typed==""?"點這裡輸入暱稱":typed;if(typed=="")txt.color=new Color32(132,100,66,255);
   var open=bg.gameObject.AddComponent<Button>();open.targetGraphic=bg;open.onClick.AddListener(()=>Browser.AskName(typed));
  }else{
   var hint=Ink(Label("點這裡輸入暱稱",0,36,26,line,90,bg.transform));hint.color=new Color32(132,100,66,255);
   f=bg.gameObject.AddComponent<InputField>();f.targetGraphic=bg;f.textComponent=txt;f.placeholder=hint;f.characterLimit=20;f.customCaretColor=true;f.caretColor=Brown;f.caretWidth=3;f.selectionColor=new Color(.85f,.6f,.25f,.5f);f.text=Name;
  }
  Come(bg,.32f,0,-60);
  Label("完成後將上傳暱稱、難度、嘗試次數與時間",By(-278,-76),By(28,26),x,By(900,580)).color=new Color(.93f,.86f,.98f,.85f);
  Come(Btn("確認",By(-384,-194),()=>{if(Identify(f?f.text:typed))Go("Level");else if(Browser.On)Browser.AskName(typed);else Popup("請填寫有效暱稱（1 至 20 字）。");},x,By(520,460),true,"IconCheck"),.4f,0,-60);
 }
 void Level(){
  float s=By(1,.81f),tx=By(150,122),tw=By(500,420);
  for(int j=0;j<3;j++){
   int i=j;var c=new DifficultyConfig((Difficulty)i);var b=Instantiate(template,CurrentLayer);Place((RectTransform)b.transform,By(0,(j-1)*180),By(338-j*282,222-j*227),By(890,723),By(266,216));
   Kit.Dress(b.image,"Card"+i);string name=new[]{"簡易","中等","困難"}[i];Hook(b,name,()=>{Begin((Difficulty)i);Go("Basement");});
   var feel=b.gameObject.AddComponent<Feel>();feel.glow=Pic("Glow",-292*s,14*s,360*s,360*s,b.transform);feel.glow.color=new Color(1,.88f,.6f,0);feel.lit=.22f;
   var t=Title(name,By(64,58),By(58,50),tx,tw,b.transform);t.color=new[]{new Color(.84f,1,.95f),new Color(1,.91f,.72f),new Color(1,.74f,.5f)}[i];
   Label(c.N+" 件物品　　"+c.K+" 個符號",By(2,6),By(33,29),tx,tw,60,b.transform);
   var d=Label(new[]{"只有答錯才會驚動夢魘\n每夜可點燈 3 次","150 秒後夢魘抵達\n每夜可點燈 2 次","100 秒後夢魘抵達\n線索寫成謎語"}[i],By(-64,-52),By(28,25),tx,tw,80,b.transform);d.color=new Color(1,.97f,.9f,.86f);
   for(int k=0;k<3;k++)Twinkle(new[]{-196,-372,-150}[k]*s,new[]{72,64,8}[k]*s,new[]{34,24,20}[k],k+i*3,b.transform);
   Come(b,.08f+.1f*j,j%2==0?-240:240);
  }
  var strip=Pic("Plate",By(0,190),By(-442,-404),By(800,720),By(92,84));Label("夢境越深，夢魘來得越快。",0,32,0,680,60,strip.transform).color=Cream;Come(strip,.42f,0,-60);
 }
 void Victory(){
  Board();bool tall=Stage.Upright;float s=By(1,.68f),left=By(0,-290),right=By(0,292);
  var v=Result.Value;float since=Mathf.Clamp01((Time.unscaledTime-born-.5f)/1.1f);
  var dawn=Pic("HeroDawn",left,By(288,104),By(848,570),By(404,272));Come(dawn,.1f,0,80);
  var rays=Pic("Rays",0,-96*s,760*s,760*s,dawn.transform);rays.color=new Color(1,.95f,.7f,.20f);rays.gameObject.AddComponent<Drift>().spin=7;
  for(int i=0;i<5;i++)Twinkle(new[]{-330,310,-190,205,20}[i]*s,new[]{96,120,140,60,150}[i]*s,new[]{42,50,28,30,34}[i],i,dawn.transform);
  Come(Title("天亮了，你走出了夢境。",By(46,-88),By(46,44),left,By(900,560)),.25f,0,-30);Come(Label(v.player,By(-18,-156),36,left,By(900,560)),.3f,0,-30).color=Teal;
  for(int i=0;i<3;i++){
   var p=tall?Pic("Plate",(i-1)*280,-128,274,158):Pic("Plate",right,218-i*96,530,90);Pic(new[]{"IconMoon","IconRetry","IconClock"}[i],By(-78,-200),By(36,0),46,46,p.transform);Label(new[]{"難度","嘗試","時間"}[i],By(36,0),28,By(24,-116),By(150,100),50,p.transform).color=Cream;
   var n=Title("",By(-26,0),By(46,42),By(0,86),By(240,300),p.transform);StartCoroutine(Count(n,i,v,since));Come(p,.36f+.08f*i,0,-70);
  }
  status=Label(record.status,By(-242,-52),28,right,By(900,560));status.color=Teal;
  Come(Btn("查看待處理紀錄",By(-330,-132),History,right,By(600,500),false,"IconNotes"),.55f,0,-60);Come(Btn("重新選關",By(-442,-236),()=>Go("Level"),right,By(600,500),true,"IconRetry"),.62f,0,-60);
  for(int i=0;i<40;i++){float size=14+i%4*7;var star=Pic(i%3==0?"Gem":"Sparkle",0,0,size,size);if(i%3!=0)star.color=new Color(1,.88f,.55f,.9f);StartCoroutine(Stardust(star.rectTransform,i));}
 }
 // The numbers run up to the final result.
 IEnumerator Count(Text t,int kind,RunResult v,float from){
  for(float u=from;t;u+=Time.unscaledDeltaTime/1.1f){
   float k=Mathf.SmoothStep(0,1,u);
   t.text=kind==0?v.difficulty=="Easy"?"簡易":v.difficulty=="Normal"?"中等":"困難":kind==1?Mathf.RoundToInt(v.attempts*k)+" 次":Stamp(Mathf.RoundToInt(v.seconds*k));
   if(u>=1)yield break;yield return null;
  }
 }
 void History(){
  var list=cloud.Pending;
  if(list.Count==0){Popup("沒有待處理紀錄");return;}
  index%=list.Count;var item=list[index];var r=item.result;
  Popup($"{index+1} / {list.Count}    {r.player}\n{r.difficulty}   {r.attempts} 次   {Stamp(r.seconds)}\n{item.status}",form.Valid&&item.status!="傳送中"?(Action)(()=>cloud.Retry(item)):null,"已核對未收到，重送");
  if(list.Count>1)Btn("下一筆",-370,()=>{index++;Draw();History();});
 }
 string Story()=>Run.Phase==DreamPhase.Clock?"收音機  /  記憶保存程序已啟動。照片裡少了一根指針。":Run.Phase==DreamPhase.Arrangement?"又回到這裡了。桌上的東西……好像不是原來的位置。":"收音機  /  新規則，請先輸入位置錨點，再輸入時間錨點。";
 void Glyph(int id,float x,float y){
  var arr=StudyView.Paths[id];
  for(int j=2;j<arr.Length;j+=2){
   Vector2 a=new Vector2(arr[j-2],arr[j-1]),b=new Vector2(arr[j],arr[j+1]);
   var bar=Node<Image>(x+(a.x+b.x)/2,y+(a.y+b.y)/2,(b-a).magnitude+2,3);
   bar.color=Gold;bar.raycastTarget=false;bar.transform.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg);
  }
 }
 string Hint(){
  if(!Run.HasClue)return SearchHint();
  if(Run.Open)return "兩道綠光亮起了。走近房門，進入下一段夢境。";
  if(Run.Phase==DreamPhase.Clock)return Run.HourSet?"從短針的位置，順時針數殘頁寫的格數。":"走到大鐘右邊，抬頭看照片裡的短針。"+(Run.PhotoFlipped?"十二點的記號在哪一邊？":"");
  return Run.Phase==DreamPhase.Arrangement?"先放位置最確定的物品，再用其他句子排除。":"房間裡有發光的符號。去殘頁說的地方看看。";
 }
 string SearchHint(){
  int i=(int)Run.Phase-1;

  return Run.Level==Difficulty.Hard?
   new[]{"書海和光陰，各留半頁。","聲音與櫥櫃之間。","循書脊與地毯邊緣。"}[i]:
   new[]{"左側書櫃前與小相框旁，各有一張殘頁。","找找收音機前方和右側櫥櫃。","左邊的書櫃與右邊地毯外，各藏一頁。"}[i];
 }
 void Notebook(){
  if(notes||moving||Run.Busy||leaving||hunt.mode==Hunt.Mode.Return)return;
  Foley.Play("paper");info=false;feedback="";Draw();notes=true;
  Curtain.Hush();modal=Shade(new Color(.035f,.027f,.057f,.80f)).gameObject;
  var glow=Pic("Glow",0,20,1300,1100);glow.color=new Color(1,.72f,.36f,.20f);glow.gameObject.AddComponent<Drift>().dim=.6f;
  var spread=Node<RawImage>(0,By(20,54),By(956,1110),By(760,740));
  spread.texture=Resources.Load<Texture2D>("Diary");
  spread.raycastTarget=false;
  int p=(int)Run.Phase-1;
  var level=Run.Level;
  bool easy=level==Difficulty.Easy, hard=level==Difficulty.Hard;
  string left=easy?new[]{
   "先到大鐘右邊\n看照片裡的短針。\n再順時針數格子，\n找出長針位置。\n依序停下兩根針。",
   "把每句話都排對，\n就只剩一種順序。\n左右以面對書桌\n的方向為準。",
   "收音機說反了。\n左盤放時間符號，\n右盤放位置符號。\n到殘頁寫的地方\n找發光的圖案。"}[p]
   :hard?new[]{
   "短影先落，\n長影隨後。\n倒懸的人，\n看見倒懸的時間。","每句都是真的，\n卻沒有一句完整。","聲音背叛了我。\n初遇的在左，\n重逢的在右。"}[p]
   :new[]{
   "相紙燒去一角，\n只留下一道短影。\n另一道影子，\n得自己算出來。","我記不得全貌，\n只記得它們\n彼此的位置。","別信收音機。\n左邊是時間，\n右邊是位置。\n它們在牆上發光。"}[p];
  string right=PageText(0)+"\n\n"+PageText(1);
  var paper=spread.rectTransform;
  Write(paper,"第 "+new[]{"一","二","三"}[p]+" 夜",-210,239,39,true);
  Write(paper,Run.HasClue?new[]{"照片背面","桌面拓印","舊日暗號"}[p]:"殘頁  "+(Run.Pages==0?0:1)+" / 2",216,239,37,true);
  Write(paper,left,-210,39,32,false);
  Write(paper,right,216,39,32,false);
  Write(paper,Run.Open?"門已開鎖":easy?"夢中手記":hard?"殘　夢":"拾　遺",-210,-173,26,true);
  Write(paper,"—  0"+(p+1)+"  —",216,-173,25,true);
  Btn("合上筆記",By(-440,-398),()=>{notes=false;ClosePopup();Draw();},0,440,true,"IconNotes");
  StartCoroutine(Unfold(paper));
 }
 string PageText(int page){
  if((Run.Pages&(1<<page))==0)return "（還缺一張殘頁）";
  bool hard=Run.Level==Difficulty.Hard;
  if(Run.Phase==DreamPhase.Clock)return page==0?"短影停在\n照片裡的位置。"+(hard?"\n可是照片掛反了。":""):"長影比短影\n多走 "+Run.Lead+" 格。\n（順時針算）";
  if(Run.Phase==DreamPhase.Arrangement)return string.Join("\n",Run.Rules[page].Select(x=>x.Say(names)+"。"));
  int spot=Run.SpotOf(page);
  return (page==0?"時間的符號，在\n":"位置的符號，在\n")+(hard?Riddles.Veiled:Riddles.Places)[spot]+"。";
 }
 void Write(RectTransform page,string value,float x,float y,int size,bool title){
  var v=Label(value,y*By(1,.97f),size,x*By(1,1.16f),By(342,400),title?70:315,page);
  v.font=titleFont;Destroy(v.GetComponent<Shadow>());v.verticalOverflow=VerticalWrapMode.Truncate;v.resizeTextForBestFit=true;v.resizeTextMinSize=24;v.resizeTextMaxSize=size;
  v.lineSpacing=1.12f;v.color=title?new Color32(126,54,30,255):new Color32(55,36,24,255);
  v.transform.localRotation=Quaternion.Euler(0,0,x<0?1.25f:-.7f);
 }
 IEnumerator Unfold(RectTransform paper){
  for(float t=0;t<1&&paper;t+=Time.unscaledDeltaTime*3.6f){
   float k=Mathf.SmoothStep(0,1,t);
   paper.localScale=new Vector3(.18f+.82f*k,.9f+.1f*k,1);
   yield return null;
  }
  if(paper)paper.localScale=Vector3.one;
 }
 int hadPages,hadOil;float gained=-9;
 void Pips(string name,string art,float x,float y,int full,int total,bool fresh){
  var l=Label(name,y,26,x,80,50);l.color=Cream;
  for(int i=0;i<total;i++){
   var m=Pic(art,x+62+i*42,y,42,42);if(i>=full)m.color=new Color(.62f,.58f,.75f,.30f);
   else if(fresh&&i==full-1){var a=m.gameObject.AddComponent<Arrive>();a.start=gained;a.size=3.2f;}
  }
 }
 // A wrong answer makes the message shake.
 RectTransform tipBox;
 void Tremble(){
  if(!tipBox)return;float u=Time.unscaledTime-jolt;
  tipBox.localRotation=Quaternion.Euler(0,0,u<.5f?Mathf.Sin(u*62)*3.4f*(1-u*2):0);tipBox.localScale=Vector3.one*(u<.5f?1+.10f*(1-u*2):1);
 }
 // The opening line of a night leaves the view after eight seconds.
 Graphic[] tipParts;string tipShown;float tipSince;
 void FadeTip(){
  if(tipParts==null)return;
  float a=Mathf.Clamp01(9-(Time.unscaledTime-tipSince));
  foreach(var g in tipParts)if(g)g.canvasRenderer.SetAlpha(a);
 }
 void Game(){
  var r=Run;int p=(int)r.Phase,night=Mathf.Clamp(p,1,3)-1;
  int pages=(r.Pages&1)+(r.Pages>>1);bool morePages=pages>hadPages,lessOil=r.Oil!=hadOil;if(morePages)gained=Time.unscaledTime;hadPages=pages;hadOil=r.Oil;
  Pic("Plate",0,By(533,408),By(934,1252),By(192,134));
  var title=Title("第"+"一二三"[night]+"夜　"+new[]{"時鐘","書桌","門鎖"}[night],By(586,437),By(44,40),By(-170,-330),520);title.alignment=TextAnchor.MiddleLeft;
  var grade=Label(r.Level==Difficulty.Easy?"簡易":r.Level==Difficulty.Normal?"中等":"困難",By(584,435),By(30,28),By(-90,-270),110);grade.color=Teal;
  timer=Label("",By(533,386),By(30,28),By(-170,-330),520);timer.alignment=TextAnchor.MiddleLeft;
  Pips("殘頁","PipScrap",By(-394,-112),By(482,412),pages,2,morePages||Time.unscaledTime-gained<.55f);
  Pips("燈油","PipOil",By(-196,84),By(482,412),r.Oil,r.OilMax,false);
  if(leaving){
   Block(520);Pic("IconLeave",0,150,96,96).color=Brown;Ink(Title("要離開書房嗎？",62,46));Ink(Label("本局進度不會保存。",0,32));
   Btn("確認放棄",-112,Home,-198,360);Btn("繼續遊戲",-112,()=>{leaving=false;Draw();},198,360,true);return;
  }
  bool key=!Keys.Touch;
  if(!moving){
   float ry=By(550,430),rs=By(96,68);
   Round("提示","IconHint",By(176,362),ry,rs,()=>{info=!info;feedback="";Draw();},info,key?"提示 H":"提示");
   Round("筆記","IconNotes",By(292,462),ry,rs,Notebook,false,key?"筆記 N":"筆記");
   Round("放棄","IconLeave",By(408,562),ry,rs,()=>{leaving=true;Draw();},false,"離開");
  }
  string tip=feedback!=""?feedback:info?Hint():r.Open?"門鎖解除了。":!r.HasClue?"房裡散落著兩張殘頁。":Story();
  if(tip!=tipShown){tipShown=tip;tipSince=Time.unscaledTime;}
  tipParts=null;
  if(!Keys.Touch||!study.detail||info||feedback!=""){
   float tipY=study.detail?By(388,306):By(318,306);
   var back=Veil(0,tipY,By(1000,1160),By(112,84),.62f);var line=Label(tip,tipY,33,0,By(860,1080),100);line.color=info||feedback!=""?new Color(.62f,.95f,.93f):Cream;tipBox=line.rectTransform;
   if(!info&&feedback=="")tipParts=new Graphic[]{back,line};
   FadeTip();
  }
  if(!moving&&!study.detail){Controls(false);return;}
  if(r.Open||moving&&!study.detail){
   if(r.Open){var done=Pic("Plate",0,By(-540,-400),640,120);Pic("IconCheck",-220,0,58,58,done.transform);Title(new[]{"時間已保存","位置已保存","真正的出口已解鎖"}[night],0,42,34,460,done.transform);}return;
  }
  if(!study.Ready)return;
  if(!Stage.Upright){Bench(p);return;}
  void Leave(float y)=>Round("退後","IconBack",-372,y,100,()=>Focus(false),false,key?"退後 Q":"退後");
  if(p==1){
   Pic("Plate",0,-500,934,250);
   Label(r.HourSet?"短針已固定。等長針走到推算的刻度。":"先停黑色短針，再停藍色長針。",-432,32,0,860);
   Leave(-516);Btn(r.HourSet?"F    停下長針":"F    停下短針",-530,Stop,66,600,true,"IconHand");
  }else if(p==2){
   Pic("Plate",0,-486,934,280);
   float w=884f/r.Config.N;
   for(int j=0;j<r.Config.N;j++){int i=j;Btn((i+1)+"  "+names[r.Order[i]],-415,()=>Pick(i),w*(i-(r.Config.N-1)*.5f),w-16,r.Selected==i);}
   Leave(-520);Btn("確認順序    [ Enter ]",-540,Submit,66,600,true,"IconCheck");
  }else{
   Pic("Plate",0,-478,934,296);
   for(int j=0;j<2;j++){
    int i=j;float x=i*436-218;
    Label(i==0?"左盤  [ 1 ]":"右盤  [ 2 ]",-366,28,x,400,50).color=Cream;
    Round("＜","IconNext",x-132,-430,84,()=>Spin(i,-1),false,null,true);Glyph(r.Dial[i],x-34,-430);Title(Symbol(r.Dial[i]),-430,48,x+36,90);Round("＞","IconNext",x+132,-430,84,()=>Spin(i,1));
   }
   Leave(-526);Btn("確認符號    [ Enter ]",-546,Submit,66,600,true,"IconCheck");
  }
 }
 // The controls of the three puzzles on the wide page.
 void Bench(int p){
  var r=Run;const float low=-417,up=-313;
  Pic("Plate",0,p==1?-394:-366,1252,p==1?148:224);
  Btn("退後  Q",p==1?-394:low,()=>Focus(false),-482,232,false,"IconBack");
  if(p==1){
   Label(r.HourSet?"短針已固定。等長針走到推算的刻度。":"先停黑色短針，再停藍色長針。",-394,29,-88,520);
   Btn(r.HourSet?"F    停下長針":"F    停下短針",-394,Stop,396,400,true,"IconHand");
  }else if(p==2){
   int n=r.Config.N;float w=Mathf.Min(280,1204f/n);
   for(int j=0;j<n;j++){int i=j;Btn((i+1)+"  "+names[r.Order[i]],up,()=>Pick(i),w*(i-(n-1)*.5f),w-14,r.Selected==i);}
   Btn("確認順序    [ Enter ]",low,Submit,130,660,true,"IconCheck");
  }else{
   for(int j=0;j<2;j++){
    int i=j;float x=i*600-300;
    Label(i==0?"左盤  [ 1 ]":"右盤  [ 2 ]",up,28,x-176,190,50).color=Cream;
    Round("＜","IconNext",x-32,up,72,()=>Spin(i,-1),false,null,true);Glyph(r.Dial[i],x+56,up);Title(Symbol(r.Dial[i]),up,46,x+122,90);Round("＞","IconNext",x+208,up,72,()=>Spin(i,1));
   }
   Btn("確認符號    [ Enter ]",low,Submit,130,660,true,"IconCheck");
  }
 }
 void Submit(){
  if(!study.Ready||moving||!Run.Editable||Run.Seized||leaving)return;
  if(Run.Submit())Complete();
  else { Foley.Play("wrong");Wrong(Run.Phase==DreamPhase.Arrangement?Run.Level==Difficulty.Easy?"還有 "+Run.Wrong+" 格不對。黑暗又近了一點。":"順序不對。黑暗又近了一點。":"符號不對。黑暗又近了一點。");}
 }
 // Pop-ups are written on a sheet of old paper.
 void Block(float high=600){
  Curtain.Hush();modal=Shade(new Color(.03f,.02f,.07f,.76f)).gameObject;var sheet=Pic("Paper",0,20,880,high);
  var a=sheet.gameObject.AddComponent<Arrive>();a.start=Time.unscaledTime;a.size=.7f;
 }
 void Popup(string msg,Action yes=null,string caption="確定"){
  Block(620);Ink(Title(msg,130,38,0,740)).lineSpacing=1.15f;
  if(yes!=null)Btn(caption,-60,()=>{Draw();yes();},0,640,true);
  Btn(yes==null?"知道了":"取消",-180,ClosePopup,0,480,yes==null);
 }
 void ClosePopup(){
  // Draw schedules old children for end-of-frame destruction. Never use sibling indices here.
  if(!modal)return;
  var layer=modal;
  modal=null;
  layer.SetActive(false);
  Destroy(layer);

 }
 void Exit(){
  if(moving||!Run.Open||!study.AtRest||leaving||hunt.mode==Hunt.Mode.Return)return;
  if(Run.Leave())StartCoroutine(Transition());
 }
 IEnumerator Transition(){
  bool end=Run.Phase==DreamPhase.Finished;

  timer=null;Foley.Play("unlock");
  study.walking=true;
  foreach(Transform t in root)t.gameObject.SetActive(false);
  yield return new WaitForSecondsRealtime(1.02f);Foley.Play("door");
  var veil=Shade(Color.clear);
  for(float t=0;t<1;t+=Time.unscaledDeltaTime*1.6f){
   room.door.localRotation=Quaternion.Euler(0,t*88,0);study.through=t*t;veil.color=end?new Color(1,.86f,.57f,t*.66f):new Color(.09f,.13f,.19f,t);yield return null;
  }
  veil.color=Navy;
  if(end){
   chase=true;hunt.BeginChase();Draw();yield break;
  }
  hunt.ResetRoom();
  room.door.localRotation=Quaternion.identity;study.Sync(Run,true);
  for(float t=1;t>0;t-=Time.unscaledDeltaTime*3){veil.color=end?new Color(1,.86f,.57f,t*.66f):new Color(.09f,.13f,.19f,t);yield return null;}
  Run.Busy=false;study.Sync(Run,true);hunt.Locate();info=notes=leaving=false;feedback="";Draw();Night();
 }
}









