using UnityEngine;
using System.Collections.Generic;
using static GameSession;

public class Hunt:MonoBehaviour{
 public static Vector3 Point(int p,int n){
  if(n==0)return new Vector3(p==2?-1.24f:-2.4f,.105f,p==1?.6f:p==2?-.48f:2.3f);
  return new Vector3(p==1?1.67f:2.69f,.105f,p==1?2.88f:p==2?1.12f:-.65f);
 }
 public Vector3 target;
 CloudRun road;
 public CloudRun Road=>road;
 public enum Mode{Room,Return,Stairs,Caught,Escape}
 public Mode mode;
 public Vector3 pos=new Vector3(0,1.61f,-3.53f);
 public float yaw,pitch,progress,gap,elapsed;
 public int action=-1;
 public string hint;
 public bool rear;
 Transform beast,world,trail;
 Camera eye;
 readonly Dictionary<string,Material> paints=new Dictionary<string,Material>();
 Transform Group(string name,Transform parent,Vector3 at){
  var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=at;return t;
 }
 Transform Part(Transform t,Vector3 at,Vector3 size,string hex,bool ball=false,float roll=0){
  var g=GameObject.CreatePrimitive(ball?PrimitiveType.Sphere:PrimitiveType.Cube);
  g.GetComponent<Collider>().enabled=false;
  var tr=g.transform;tr.SetParent(t,false);tr.localPosition=at;tr.localScale=size;tr.localRotation=Quaternion.Euler(0,0,roll);
  if(!paints.TryGetValue(hex,out var m)){
   ColorUtility.TryParseHtmlString("#"+hex,out var c);
   if(ball){m=Look.Make("Nightmare");m.SetFloat("_Hand",1);m.SetColor("_Tint",c);}
   else {m=new Material(metal);m.SetFloat("_Brick",hex[0]=='6'?1.7f:3.2f);}
   paints.Add(hex,m);
  }
  g.GetComponent<Renderer>().sharedMaterial=m;return tr;
 }
 Material metal,flame;
 Transform Model(string id,Transform parent,Vector3 position,Material surface){
  var t=Group(id,parent,position);
  t.gameObject.AddComponent<MeshFilter>().sharedMesh=Resources.Load<Mesh>(id);
  t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=surface;
  return t;
 }
 public bool Visible=>beast && beast.gameObject.activeInHierarchy;
 Light fire;
 void Summon(){
  if(!beast){
   flame=Look.Make("Nightmare");
   beast=Model("FxCloud",transform,Vector3.zero,flame);
   beast.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   fire=Look.Lamp(beast,new Vector3(0,.1f,-.8f),new Color(1,.42f,.13f),2.1f,7.5f,false);
   Look.Motes(beast,new Vector3(0,.55f,.1f),44,new Vector3(2.5f,2.7f,1.5f),new Vector4(0,.8f,0,.16f),.026f,new Color(2.4f,.8f,.18f,1));
   Look.Motes(beast,new Vector3(0,1.05f,.55f),16,new Vector3(1.9f,2.3f,.7f),new Vector4(0,.42f,0,.1f),.46f,new Color(.10f,.035f,.07f,.42f),true);
  }
  beast.gameObject.SetActive(true);
 }
 Transform[] claws;
 void ReturnPose(){
  var rotation=Quaternion.Euler(pitch,yaw,0);
  float rush=Mathf.SmoothStep(0,1,(elapsed-.07f)/.43f);
  float close=Mathf.SmoothStep(0,1,(elapsed-.28f)/.32f);
  beast.position=pos+rotation*new Vector3(.026f*Mathf.Sin(59*elapsed)*(1-close),-.056f,3.25f-1.87f*rush);
  beast.rotation=rotation;
  if(claws==null){
   claws=new Transform[2];
   for(int i=0;i<2;i++){
    int d=i*2-1;
    var h=claws[i]=Group("Clutch",beast,Vector3.zero);
    Part(h,Vector3.zero,new Vector3(.34f,.47f,.21f),"D64726",true,-d*19);
    for(int j=0;j<4;j++){
     float x=-d*(.035f+.018f*j),y=.18f-j*.092f;
     float length=.285f-.041f*Mathf.Abs(j-1);
     Part(h,new Vector3(x-d*length*.34f,y,-.066f),new Vector3(length,.096f,.14f),"ED6826",true,d*(j-1)*8);
     Part(h,new Vector3(x-d*length*.76f,y-.012f,-.105f),new Vector3(.066f,.072f,.088f),"FFBD49",true);
    }
    Part(h,new Vector3(-d*.1f,-.154f,-.09f),new Vector3(.15f,.23f,.15f),"FF8B2A",true,-d*49);
   }
  }
  for(int i=0;i<2;i++){
   claws[i].gameObject.SetActive(true);
   claws[i].position=pos+rotation*new Vector3((i*2-1)*.65f*Mathf.Tan(eye.fieldOfView*.5f*Mathf.Deg2Rad)*eye.aspect*(1.95f-1.03f*close),-.14f+.09f*close,.65f);
  }
 }
 public void Setup(RoomStateView room){
  world=room.transform;eye=room.eye;
  var st=world.Find("Study");
  metal=new Material(st.Find("Clock").GetComponent<Renderer>().sharedMaterial);
  Part(world,new Vector3(0,-.11f,-2.56f),new Vector3(8.15f,.16f,3.45f),"603A40");
  for(int i=-4;i<=4;i++)Part(world,new Vector3(i*.88f,-.022f,-2.6f),new Vector3(.019f,.015f,3.3f),"AD744E");
  ResetRoom();
 }
 public void ResetRoom(){
  mode=Mode.Room;pos=new Vector3(0,1.61f,-3.25f);yaw=pitch=0;elapsed=0;if(beast)beast.gameObject.SetActive(false);if(claws!=null)foreach(var c in claws)c.gameObject.SetActive(false);
 }
 public void Step(Vector2 stick,Vector2 turn,float dt,bool leap=false){
  dt=Mathf.Min(dt,.09f);elapsed+=dt;

  if(mode==Mode.Stairs){yaw+=turn.x;pitch=Mathf.Clamp(pitch-turn.y,-60,60);RunSteps(stick,leap,dt);return;}
  if(mode==Mode.Return){
   var d=Vector3.Lerp(pos,new Vector3(0,1.61f,-3.25f),Mathf.SmoothStep(0,1,elapsed/1.45f));
   pos=d;ReturnPose();
   if(elapsed>1.5f)ResetRoom();return;
  }
  if(mode!=Mode.Room)return;
  yaw+=turn.x;pitch=Mathf.Clamp(pitch-turn.y,-66,82);
  Vector3 velocity=Quaternion.Euler(0,yaw,0)*new Vector3(stick.x,0,stick.y)*3.1f*dt;
  var next=pos+velocity;
  {
   if(Mathf.Abs(next.x)>4.01f||next.z< -4.1f||next.z>3.75f){
    Seize();return;
   }
   if(next.z>-.01f&&next.z<2.02f&&next.x> -1.82f&&next.x<1.46f){
    if(pos.z<=-.01f||pos.z>=2.02f)next.z=pos.z;else next.x=pos.x;
   }
   if(next.z>2.7f&&next.x<-.44f)next.z=2.7f;
   if(next.z>-.26f&&next.x>3.23f)next.x=3.23f;
  }
  if(pos!=next)Foley.Stride("step",.4f);pos=next;
  Locate();
 }
 public void Seize(){mode=Mode.Return;Foley.Play("grab",.63f);elapsed=0;yaw=pitch=0;action=-1;Summon();ReturnPose();}
 // Close enough to any side of the desk to reach the lamp.
 public bool AtLamp=>mode==Mode.Room&&new Vector2(Mathf.Max(0,Mathf.Abs(pos.x+.18f)-1.64f),Mathf.Max(0,Mathf.Abs(pos.z-1f)-1.02f)).magnitude<.78f;
 public void Locate(){
  int p=(int)Run.Phase;
  Vector3 dest;
  action=-1;
  int id;
  if(!Run.HasClue){
   int j=Run.Pages==1?1:Run.Pages==2?0:(Flat(Point(p,0))<Flat(Point(p,1))?0:1);
   dest=Point(p,j);id=1+j;
  }else if(Run.Open||p==3){dest=new Vector3(2.91f,1.65f,3.52f);id=Run.Open?6:5;}
  else if(p==1){dest=new Vector3(.35f,2.52f,3.38f);id=3;}
  else{dest=new Vector3(-.18f,1.3f,.78f);id=4;}
  target=dest;float dist=Flat(dest);var local=Quaternion.Euler(0,-yaw,0)*(dest-pos);
  string dir=Mathf.Abs(local.x)>Mathf.Abs(local.z)?(local.x>0?"右方":"左方"):(local.z>0?"前方":"後方");
  if(dist<=(id==0?1.28f:id==3?1.8f:1.52f))action=id;
  string item=id==0?"金色鑰匙":id<=2?"殘頁 "+(Run.Pages==0?"0":"1")+" / 2":id==3?"掛鐘":id==4?"書桌":id==5?"符號盤":"出口";
  hint=item+"    "+(action>=0?"已靠近":dir+"  "+dist.ToString("0.0")+" m");
 }
 float Flat(Vector3 t)=>Vector2.Distance(new Vector2(pos.x,pos.z),new Vector2(t.x,t.z));
 // -------- The road of clouds
 Transform[] puffs;
 Material[] skins;
 float[] drop;
 readonly System.Collections.Generic.List<Vector3> steps=new System.Collections.Generic.List<Vector3>();
 float dip,shake;
 static Mesh Fluff(int seed){
  var source=GameObject.CreatePrimitive(PrimitiveType.Sphere);var ball=source.GetComponent<MeshFilter>().sharedMesh;Destroy(source);
  var parts=new CombineInstance[13];
  for(int j=0;j<13;j++){
   float a=j*2.4f+seed;
   var at=j==0?new Vector3(0,-.40f,0):new Vector3(Mathf.Sin(a)*(1.02f+.1f*Mathf.Sin(seed*3+j)),-.35f+.09f*Mathf.Sin(j*4+seed),Mathf.Cos(a)*.76f);
   var size=j==0?new Vector3(3.0f,.80f,2.40f):new Vector3(.93f,.70f,.89f)*(.9f+.28f*Mathf.Abs(Mathf.Sin(seed*1.7f+j*2.1f)));
   parts[j]=new CombineInstance{mesh=ball,transform=Matrix4x4.TRS(at,Quaternion.identity,size)};
  }
  var m=new Mesh{name="Cloud",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};m.CombineMeshes(parts);return m;
 }
 public void BeginChase(){
  yaw=pitch=0;mode=Mode.Stairs;elapsed=0;
  road=new CloudRun(Run.Seed,(int)Run.Level);
  foreach(Transform t in world)if(t!=eye.transform&&t.name!="Light")t.gameObject.SetActive(false);
  trail=Group("Last flight",transform,Vector3.zero);
  int n=road.Puffs.Length;puffs=new Transform[n];skins=new Material[n];drop=new float[n];
  for(int i=0;i<n;i++){
   var p=road.Puffs[i];
   var t=puffs[i]=Group(p.Brittle?"Cracked cloud":"Cloud",trail,new Vector3(p.X,p.Y,p.Z));
   var mesh=Fluff(i);var mat=skins[i]=Look.Make("Mist");mat.SetFloat("_Brittle",p.Brittle?1:0);
   t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
   t.gameObject.AddComponent<Disposable>().Own(mesh,mat);
   if(p.Brittle)Look.Motes(t,new Vector3(0,.45f,0),12,new Vector3(2.4f,1.3f,1.9f),new Vector4(0,.33f,0,.08f),.02f,new Color(2.2f,.5f,.16f,1));
  }
  var end=road.Puffs[n-1];
  Model("FxGate",trail,new Vector3(end.X,end.Y,end.Z+.32f),metal);
  Look.Lamp(trail,new Vector3(end.X,end.Y+2,end.Z-.6f),new Color(1,.80f,.45f),1.9f,9,false);
  Look.Motes(trail,new Vector3(end.X,end.Y+2.1f,end.Z),40,new Vector3(3.4f,4,2),new Vector4(0,.2f,0,.1f),.03f,new Color(1.6f,1.1f,.5f,1));
  Look.Motes(trail,new Vector3(0,3,30),220,new Vector3(17,11,66),new Vector4(0,.08f,-.1f,.3f),.028f,new Color(.62f,.7f,1.35f,1));
  RestartChase();
 }
 public void RestartChase(){
  road.Restart();mode=Mode.Stairs;elapsed=yaw=pitch=dip=0;rear=false;steps.Clear();
  for(int i=0;i<puffs.Length;i++)drop[i]=0;
  Summon();RunSteps(Vector2.zero,false,0);
 }
 void RunSteps(Vector2 stick,bool leap,float dt){
  var way=Quaternion.Euler(0,yaw,0)*new Vector3(stick.x*4.4f,0,stick.y*CloudRun.Pace);
  road.Step(dt,way.x,way.z,leap);
  if(road.Jumped)Foley.Play("jump");
  if(road.Touched){Foley.Play("land");dip=.11f;}
  if(road.Broke)Foley.Play("crumble",.8f);
  if(road.Slipped)Foley.Play("wrong",.4f);
  dip=Mathf.MoveTowards(dip,0,dt*.5f);progress=road.Z;gap=road.Gap;
  for(int i=0;i<puffs.Length;i++){
   if(!road.Puffs[i].Brittle)continue;
   bool gone=road.Gone(i);drop[i]=gone?drop[i]+dt:0;
   puffs[i].gameObject.SetActive(drop[i]<1.4f);
   puffs[i].localPosition=new Vector3(road.Puffs[i].X,road.Puffs[i].Y-6*drop[i]*drop[i],road.Puffs[i].Z);
   puffs[i].localScale=Vector3.one*(1-.45f*Mathf.Clamp01(drop[i]));
   skins[i].SetFloat("_Wear",road.Worn[i]<0?0:Mathf.Clamp01(.25f+road.Worn[i]/CloudRun.CrumbleAfter));
  }
  shake=Mathf.Clamp01((4.2f-gap)/3.4f);
  pos=new Vector3(road.X,1.56f+road.Y,road.Z);
  if(steps.Count==0||pos.z>steps[steps.Count-1].z+.2f)steps.Add(pos);
  Stalk();
  if(road.Caught){mode=Mode.Caught;beast.rotation=Quaternion.LookRotation(Vector3.back);beast.position=pos+new Vector3(0,-.12f,-Mathf.Max(1.78f,1.30f/(eye.aspect*Mathf.Tan(Stage.Fov(76)*.5f*Mathf.Deg2Rad))));}
  else if(road.Escaped){mode=Mode.Escape;beast.gameObject.SetActive(false);Shader.SetGlobalVector("_Hunter",Vector4.zero);}
 }
 // The nightmare follows the route the player actually took.
 void Stalk(){
  float z=road.Z-gap;var at=new Vector3(0,1.56f+CloudRun.Height(0),z);
  for(int i=steps.Count-1;i>=0;i--)if(steps[i].z<=z){
   at=steps[i];if(i+1<steps.Count)at=Vector3.Lerp(at,steps[i+1],Mathf.InverseLerp(at.z,steps[i+1].z,z));break;
  }
  at.z=z;at.x=Mathf.Lerp(pos.x,at.x,Mathf.Clamp01((gap-1)/2.5f));
  at.y=Mathf.Lerp(pos.y,at.y,Mathf.Clamp01((gap-1)/2.5f))+.12f*Mathf.Sin(elapsed*5);
  beast.position=at;// It always comes from behind, so the face keeps pointing at the player even at arm's length.
  beast.rotation=Quaternion.LookRotation(new Vector3(at.x-pos.x,0,Mathf.Min(-.8f,at.z-pos.z)));
  Shader.SetGlobalVector("_Hunter",new Vector4(at.x,at.y,at.z+.6f,1));
 }
 public void CameraPose(){
  float t=Time.unscaledTime,j=mode==Mode.Stairs?shake*.022f:0;
  eye.fieldOfView=Stage.Fov(Mathf.Lerp(76,82,shake));
  eye.transform.position=pos+new Vector3(j*Mathf.Sin(t*41),j*Mathf.Sin(t*53)-dip,0);
  eye.transform.rotation=rear||mode==Mode.Caught?Quaternion.Euler(3,180+(mode==Mode.Caught?0:yaw),0):Quaternion.Euler(13+pitch,yaw,j*28*Mathf.Sin(t*23));
 }
 void OnDestroy(){Destroy(metal);Destroy(flame);foreach(var m in paints.Values)Destroy(m);}
}
