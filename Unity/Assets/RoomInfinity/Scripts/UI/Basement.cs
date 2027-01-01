using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;

// Basement.unity owns all prologue state. Only the current run and start time survive the exit.
public partial class DreamUI {
 enum Prologue { Cage,Unlock,Cellar,Climb,Duct,Hatch,Unscrew,Light }
 Prologue stage;
 static double departure;
 readonly Dictionary<string,Transform> cellar=new Dictionary<string,Transform>();
 readonly List<Mesh> cellarMeshes=new List<Mesh>();
 Material stone;
 Text caption,objective,controls;
 RectTransform marker;
 Vector3 here=new Vector3(0,1.61f,-3.53f),from;
 Vector2 chair=new Vector2(1.08f,.89f);
 readonly Vector2 grate=new Vector2(3.15f,3.2f);
 bool dragging,placed,hasDriver;
 int removed;
 readonly Vector3 driverLocation=new Vector3(-1.92f,.982f,1.54f);
 Transform second;
 readonly Light[] flames=new Light[4];
 void ToolPose(Quaternion view){
  var hand=cellar["Grip"];var tool=cellar["Driver"];
  hand.gameObject.SetActive(hasDriver&&stage!=Prologue.Light);
  tool.gameObject.SetActive(stage!=Prologue.Light);
  if(!hasDriver){tool.SetPositionAndRotation(driverLocation,Quaternion.Euler(0,80,0));return;}
  float slide=stage==Prologue.Light?Smooth(0,.76f):0;
  cellar["Hatch"].position=new Vector3(3.15f,3.94f+1.15f*slide,12.32f);
  bool twisting=stage==Prologue.Unscrew;
  float r=twisting?Smooth(.17f,.61f):0;
  for(int i=0;i<2;i++){
   var screw=i==0?cellar["Fastener"]:second;
   screw.gameObject.SetActive(i>=removed);
   float u=i==removed?r:0;
   screw.SetPositionAndRotation(new Vector3(2.87f+i*.56f,3.94f-.69f*SmoothStep(0,1,(u-.91f)/.09f),12.206f-.12f*u),Quaternion.Euler(0,0,573*u));
  }
  float reach=twisting?Smooth(0,.17f)*(1-Smooth(.78f,.24f)):0;
  var p=Vector3.Lerp(new Vector3(.23f,-.18f,.49f),new Vector3(removed==0?-.094f:.094f,-.096f,.62f-.12f*r),reach);
  var rot=view*Quaternion.Euler(Lerp(-33,-14,reach),Lerp(-27,removed==0?-29:29,reach),0)*Quaternion.Euler(0,0,573*r);
  tool.SetPositionAndRotation(here+view*p,rot);
  hand.SetPositionAndRotation(tool.position,rot*Quaternion.Euler(0,0,30*Sin(4*PI*r)-573*r));
 }
 float heading,tilt,age,crawl;
 Quaternion firstView;
 Camera lens=>room.eye;
 Vector3 Seat=>new Vector3(chair.x,0,chair.y);
 float Smooth(float a,float length)=>SmoothStep(0,1,(age-a)/length);
 Transform Install(string id,Mesh mesh){
  var g=new GameObject(id);
  g.AddComponent<MeshFilter>().sharedMesh=mesh;
  g.AddComponent<MeshRenderer>().sharedMaterial=stone;
  cellar.Add(id,g.transform);return g.transform;
 }
 void LoadVault(){
  foreach(Transform child in room.transform)if(child!=lens.transform)child.gameObject.SetActive(false);
  lens.orthographic=false;lens.nearClipPlane=.036f;lens.fieldOfView=Stage.Fov(72);
  lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=new Color(.03f,.025f,.043f);
  var fx=Look.Prepare(lens);fx.exposure=1.2f;fx.tone=new Color(1.02f,1,1.03f);fx.bloom=.5f;
  Vector3[] lanterns={new Vector3(-1.94f,2.34f,3.98f),new Vector3(1.43f,2.55f,-.68f),new Vector3(-3.93f,2.16f,-.56f),new Vector3(.1f,2.63f,-3.84f)};
  for(int i=0;i<4;i++)flames[i]=Look.Lamp(null,lanterns[i],new Color(1,.55f,.25f),1.7f,6.4f,i==1||i==3&&!Keys.Touch,.3f);
  Look.Lamp(null,new Vector3(3.05f,3.02f,3.05f),new Color(.32f,.72f,1),1.7f,5.2f,true,.12f);
  Look.Lamp(null,new Vector3(3.15f,4.05f,7.6f),new Color(.45f,.60f,.95f),.75f,5,false);
  Look.Lamp(null,new Vector3(3.15f,4.1f,11.5f),new Color(1,.74f,.42f),1.25f,5.4f,false);
  Look.Motes(null,new Vector3(0,1.8f,0),130,new Vector3(8,3.2f,8),new Vector4(.02f,.03f,0,.12f),.008f,new Color(.95f,.68f,.42f,.9f));
  stone=new Material(Shader.Find("Room/Study"));stone.SetFloat("_Cellar",1);
  stone.SetTexture("_Writing",Resources.Load<Texture2D>("Writing"));
  using(var stream=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Cellar").bytes))){
   while(stream.BaseStream.Position<stream.BaseStream.Length){
    string id=stream.ReadString();int count=stream.ReadInt32(),m=stream.ReadInt32();
    var p=new Vector3[count];var n=new Vector3[count];var c=new Color32[count];var tri=new int[m];
    for(int j=0;j<count;j++){
     p[j]=new Vector3(stream.ReadSingle(),stream.ReadSingle(),stream.ReadSingle());
     n[j]=new Vector3(stream.ReadSingle(),stream.ReadSingle(),stream.ReadSingle());
     c[j]=new Color32(stream.ReadByte(),stream.ReadByte(),stream.ReadByte(),stream.ReadByte());
    }
    for(int j=0;j<m;j++)tri[j]=stream.ReadInt32();
    var mesh=new Mesh{name=id,vertices=p,normals=n,colors32=c,triangles=tri};
    cellarMeshes.Add(mesh);Install(id,mesh);
   }
  }
  second=Install("RightScrew",cellar["Fastener"].GetComponent<MeshFilter>().sharedMesh);
  cellar["Cylinder"].SetParent(cellar["Latch"],false);cellar["Cylinder"].localPosition=Vector3.back*.096f;
  cellar["Hatch"].position=new Vector3(3.15f,3.94f,12.32f);
  cellar["Fastener"].position=new Vector3(2.87f,3.94f,12.206f);second.position=new Vector3(3.43f,3.94f,12.206f);
  Install("Key",Resources.Load<Mesh>("FxCageKey"));
  cellar["Latch"].SetParent(cellar["CellDoor"],false);
  cellar["CellDoor"].position=new Vector3(-.85f,0,-1.42f);
  stone.SetVector("_Seat",new Vector4(chair.x,chair.y,0,0));
  float barY=By(574,420),aimY=By(462,322);
  Pic("Plate",0,barY,By(934,1252),By(116,104));caption=Title("",barY,42,By(-110,-250),640);caption.alignment=TextAnchor.MiddleLeft;
  Round("放棄","IconLeave",By(398,560),barY,By(82,76),Home);
  Veil(0,aimY,By(1000,1200),By(112,92),.74f);objective=Label("",aimY,36,0,By(880,1100),100);objective.font=titleFont;
  KeyRow(KeysY,"WASD","移動","滑鼠","轉頭","F","互動","Esc","游標");
  float helpY=Keys.Touch?378:KeysY;Veil(0,helpY,900,74,.6f);controls=Label("",helpY,30);controls.color=new Color(1,.96f,.87f,.86f);if(keyRow)keyRow.transform.SetAsLastSibling();
  var dot=Pic("Gem",0,0,14,14);dot.color=new Color(1,1,1,.8f);
  marker=Pic("Plate",0,79,420,92).rectTransform;
  verb=Label("",0,34,0,400,75,marker);verb.font=titleFont;verb.color=new Color(1,.93f,.74f);
  Pace.Rate();departure=Time.realtimeSinceStartupAsDouble;
  VaultFrame(0,Vector2.zero,Vector2.zero,false);
 }
 void OnDestroy(){
  if(stone)Destroy(stone);
  foreach(var m in cellarMeshes)Destroy(m);
 }
 void Next(Prologue next){stage=next;age=0;from=here;firstView=Quaternion.Euler(tilt,heading,0);}
 bool ClearFloor(float x,float z){
  float ax=Abs(x);
  return ax<3.89f&&Abs(z)<3.89f&&!(z< -1.21f&&ax>.64f&&ax<1.55f)
    &&!(x> -1.16f&&x<-.61f&&z<.47f&&z> -1.51f)&&!(ax<1.55f&&z< -3.86f)
    &&Vector2.Distance(new Vector2(x,z),new Vector2(-1.92f,1.54f))>.68f&&(dragging||Vector2.Distance(new Vector2(x,z),chair)>.57f);
 }
 void WalkCellar(Vector3 delta){
  float x=here.x,z=here.z;
  if(ClearFloor(x+delta.x,z))x+=delta.x;
  if(ClearFloor(x,z+delta.z))z+=delta.z;
  if(dragging){
   var ahead=Quaternion.Euler(0,heading,0)*Vector3.forward*1.05f;
   float dx=Clamp(x+ahead.x,-3.66f,3.66f);
   var next=new Vector2(dx,Clamp(z+ahead.z,Abs(dx)<1.66f?.79f:-.8f,3.66f));
   float reach=Vector2.Distance(next,new Vector2(x,z));
   if(reach<.54f||reach>1.62f)return;
   chair=next;
  }
  here=new Vector3(x,1.61f,z);
 }
 string Inscription(){
  if(here.z>3.06f)return "「第十七次醒來。兩根針都停了，門才記起我。」";
  if(here.x< -3.04f)return "「她把相片放回書桌。每醒一次，位置就變一次。」";
  if(here.x>3.04f)return "「那團火，也曾經是我。它追著我跑了十六次。」";
  if(here.z< -3.05f)return "「收音機用我的聲音說話，可我從來沒錄過那段話。」";
  return "頭頂有風。牆上這些字，為什麼像我的筆跡？";
 }
 void VaultInput(){
  if(!Keys.Focused)return;
  if(!Keys.Touch)Pointer();
  Keys.Capture(!freeMouse);
  VaultFrame(Min(.09f,Time.unscaledDeltaTime),Keys.Stick(),freeMouse?Vector2.zero:Keys.Look,Keys.Down(KeyCode.F));
 }
 void VaultFrame(float dt,Vector2 stick,Vector2 turn,bool press){
  age+=dt;
  for(int i=0;i<4;i++)flames[i].intensity=1.7f*(.86f+.26f*PerlinNoise(Time.unscaledTime*4.3f,i*9.1f));
  void Cue(float at,string id){if(age>=at&&age-dt<at)Foley.Play(id);}
  var previous=here;
  caption.text="序幕　地下室";controls.text=freeMouse?Resume:"WASD  移動      滑鼠  轉頭      F  互動      Esc  游標";
  string prompt="";Vector3 target=Vector3.zero;
  if(stage==Prologue.Cage||stage==Prologue.Cellar||stage==Prologue.Duct){
   heading+=turn.x;tilt=Clamp(tilt-turn.y,-81,81);
  }
  Quaternion view=Quaternion.Euler(tilt,heading,0);
  var delta=Quaternion.Euler(0,heading,0)*new Vector3(stick.x,0,stick.y)*dt*(dragging?1.64f:2.94f);
  if(stage==Prologue.Cage){
   here+=delta;here.x=Clamp(here.x,-1.13f,1.13f);here.z=Clamp(here.z,-3.88f,-2.16f);
   target=new Vector3(-.23f,1.53f,-1.79f);
   float distance=Vector2.Distance(new Vector2(here.x,here.z),new Vector2(-.23f,-1.79f));
   objective.text="鐵欄前有一點金光。    "+distance.ToString("0.0")+" m";
   if(distance<=1.28f){prompt="拾取鑰匙";if(press){Next(Prologue.Unlock);Foley.Play("key");}}
  }else if(stage==Prologue.Unlock){
   Cue(.88f,"insert");Cue(1.23f,"unlock");Cue(1.77f,"door");
   here=Vector3.Lerp(from,new Vector3(0,1.61f,-3.21f),Smooth(0,.44f));
   view=Quaternion.Slerp(firstView,Quaternion.identity,Smooth(0,.44f));
   objective.text="鑰匙轉動，門閂正滑開…";
   if(age>=2.86f){Next(Prologue.Cellar);heading=tilt=0;}
  }else if(stage==Prologue.Cellar){
   WalkCellar(delta);target=Seat+Vector3.up*1.12f;
   float distance=Vector2.Distance(new Vector2(here.x,here.z),chair);
   bool ready=Vector2.Distance(chair,grate)<.87f;
   objective.text=placed?"站到椅子旁，攀上通風口。":dragging?(ready?"對準了，現在放下椅子。":"把椅子拖到角落冷光下。"):Inscription();
   float toTool=Vector2.Distance(new Vector2(here.x,here.z),new Vector2(-1.92f,1.54f));
   if(!hasDriver&&!dragging){
    objective.text="出牢門後往左前方工具桌找螺絲起子。    "+toTool.ToString("0.0")+" m";
    if(Abs(here.x)>3.04f||Abs(here.z)>3.06f)objective.text=Inscription();
   }
   if(!hasDriver&&!dragging&&toTool<=1.45f){
    target=driverLocation+Vector3.up*.17f;prompt="拾取螺絲起子";
    if(press){hasDriver=true;Foley.Play("tool");}
   }else if(placed&&!hasDriver){controls.text="需要螺絲起子才能打開管道出口。";}
   else if(dragging||distance<=(placed?2.06f:1.58f)){
    prompt=dragging?"放下椅子":placed?"踩上椅子，進入通風口":"拖動椅子";
    if(press){
     if(placed)Next(Prologue.Climb);
     else{if(dragging&&ready){chair=grate;placed=true;}dragging=!dragging;Foley.Play(dragging?"scrape":"place");}
    }
   }
  }else if(stage==Prologue.Climb){
   Cue(.48f,"grate");float a=Smooth(0,.91f),b=Smooth(.88f,1.08f),c=Smooth(1.97f,.68f);
   here=new Vector3(Lerp(from.x,3.15f,a),1.61f+.66f*a+1.65f*b,Lerp(from.z,3.2f,a)+.95f*c);
   view=Quaternion.Slerp(Quaternion.Slerp(firstView,Quaternion.Euler(-65,0,0),a),Quaternion.identity,b);
   objective.text="踩上椅子，推開格柵…";
   if(age>=2.65f){heading=tilt=0;Next(Prologue.Duct);}
  }else{
   caption.text="序幕　通風管";
   if(stage==Prologue.Duct){
    float before=crawl;
    crawl=Clamp(crawl+stick.y*1.19f*dt,0,7.08f);tilt=Clamp(tilt,-39,39);heading=Clamp(heading,-68,68);
    if(before!=crawl)Foley.Stride("crawl",.57f);
    if(crawl>=7.08f){heading=tilt=0;Next(Prologue.Hatch);}
   }else if(stage==Prologue.Hatch&&press){
    Next(Prologue.Unscrew);Foley.Play("screw");
   }else if(stage==Prologue.Unscrew&&age>=1.02f){
    removed++;Next(removed==2?Prologue.Light:Prologue.Hatch);
    if(removed==2)Foley.Play("grate");
   }
   float drift=Clamp01((7.08f-crawl)*2);
   view=Quaternion.Euler(tilt*drift,heading*drift,0);
   objective.text=stage==Prologue.Duct?"距離出口蓋板    "+(7.08f-crawl).ToString("0.0")+" m":stage==Prologue.Light?"光的另一頭，是熟悉的書房。":"出口蓋板    已拆除 "+removed+" / 2";
   controls.text=stage==Prologue.Duct?"按住 W，慢慢爬向光源":stage==Prologue.Hatch?"按 F 旋下第 "+(removed+1)+" 顆螺絲":stage==Prologue.Light?"推開蓋板…":"正在旋鬆螺絲…";
   here=new Vector3(3.15f+drift*.045f*Sin(6*crawl),3.94f+drift*.033f*Sin(12*crawl),4.15f+crawl+(stage==Prologue.Light?Smooth(.67f,.98f)*1.14f:0));
   if(stage==Prologue.Light&&age>1.65f){Go("Game");return;}
  }
  if((stage==Prologue.Cage||stage==Prologue.Cellar)&&here!=previous)Foley.Stride(dragging?"scrape":"step",.42f);
  ToolPose(view);
  float u=stage==Prologue.Cage?0:stage==Prologue.Unlock?age:3;
  float insert=SmoothStep(0,1,(u-.42f)/.62f);
  cellar["CellDoor"].rotation=Quaternion.Euler(0,-94.5f*SmoothStep(0,1,(u-1.76f)/1.1f),0);
  cellar["Latch"].localPosition=new Vector3(1.49f-.33f*SmoothStep(0,1,(u-1.5f)/.26f),1.4f,-.113f);
  cellar["Key"].gameObject.SetActive(u<1.04f);
  cellar["Cylinder"].localRotation=Quaternion.Euler(0,0,94*SmoothStep(0,1,(u-1.04f)/.45f));
  cellar["Key"].position=Vector3.Lerp(new Vector3(-.23f,1.36f,-1.79f),new Vector3(.64f,1.4f,-2.05f),insert)+Vector3.forward*.43f*SmoothStep(0,1,(u-.83f)/.21f);
  cellar["Key"].rotation=Quaternion.Euler(0,0,18*(1-insert)+97*SmoothStep(0,1,(u-1.04f)/.45f))*Quaternion.Euler(-90*insert,0,0);
  cellar["Chair"].position=Seat;
  stone.SetVector("_Seat",new Vector4(chair.x,chair.y,0,0));
  float slide=stage==Prologue.Climb?Smooth(.48f,.78f):(int)stage>=(int)Prologue.Duct?1:0;
  cellar["Grate"].position=new Vector3(3.15f-1.18f*slide,3.26f,2.62f);
  if(Keys.Touch)controls.text=controls.text.StartsWith("WASD")?"左側搖桿移動，右側滑動轉頭":controls.text.Replace("按住 W","搖桿往上推").Replace("按 F","按「互動」");
  else if(keyRow){bool keys=controls.text.StartsWith("WASD");keyRow.SetActive(keys);if(keys)controls.text="";}
  lens.fieldOfView=Stage.Fov(72);
  lens.transform.SetPositionAndRotation(here,view);
  var pt=lens.WorldToScreenPoint(target);
  marker.gameObject.SetActive(prompt!=""&&(pt.z>.04f||dragging));
  if(marker.gameObject.activeSelf){
   verb.text=Plain("[ F ]   "+prompt);
   var at=Stage.Spot(pt);marker.anchoredPosition=new Vector2(Clamp(at.x,-By(255,410),By(255,410)),Clamp(at.y,-By(250,300),By(250,210)));
  }
 }
}

