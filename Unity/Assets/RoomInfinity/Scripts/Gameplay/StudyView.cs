using UnityEngine;
using System.Linq;
public class StudyView:MonoBehaviour {
 RoomStateView room;
 Transform study,lamp,photoHand;
 Transform[] pads=new Transform[5],marks=new Transform[2];
 int[] last={-1,-1};
 Material brass,ink,lighting;
 static AudioSource music;
 public static void Score(bool victory){
  var track=Resources.Load<AudioClip>(victory?"Foley/victory":"Theme");
  if(!music||!track||music.clip==track)return;
  music.Stop();music.loop=!victory;music.volume=victory?.98f:.32f;music.clip=track;music.Play();
 }
 public bool detail, walking; public Vector3 walkPos; public Quaternion walkRot;
 public float through;
 public bool Ready=>zoom>=1 && detail && !walking;
 public bool AtRest=>zoom<=0 && !detail && !walking;
 public Transform MinuteHand;
 Transform photoTop;
 Renderer fog;Texture2D fogShape;float fogged;
 Material blue,lockMat;
 void Hit(Transform parent,string id,Vector3 center,Vector3 size){
  var t=Node(parent,center);t.name=id;t.gameObject.AddComponent<BoxCollider>().size=size;
 }
 BoxCollider[] dialHits=new BoxCollider[2];
 int previous;
 float zoom;
 public Presence Haunting;
 PostFx post;
 Light sun,crown;
 Material lampMat,rune;
 Transform runes;
 // One glowing sign at each place, in the same order as Riddles.Places.
 static readonly Vector3[] signAt={new Vector3(.35f,1.28f,3.74f),new Vector3(-3.72f,1.78f,-.36f),new Vector3(-1.05f,1.86f,1.36f),new Vector3(3.47f,1.95f,1.78f),new Vector3(-2.12f,.085f,-1.95f),new Vector3(2.94f,3.52f,3.70f)};
 static readonly Vector3[] signTurn={Vector3.zero,Vector3.zero,Vector3.zero,new Vector3(0,90,0),new Vector3(90,0,0),Vector3.zero};
 public static Vector3 SignPosition(int place)=>signAt[place];
 void Signs(RunState r){
  bool on=GameSession.Run==r&&r.Phase==DreamPhase.ExitCode;
  if(on&&!runes){
   runes=Node(study,Vector3.zero);
   for(int i=0;i<r.Config.K;i++){
    var t=Node(runes,signAt[i]);t.localRotation=Quaternion.Euler(signTurn[i]);
    var a=Paths[r.Spots[i]];
    for(int k=2;k<a.Length;k+=2)Line(t,new Vector2(a[k-2],a[k-1])*.0098f,new Vector2(a[k],a[k+1])*.0098f,.021f,rune);
   }
  }
  if(runes)runes.gameObject.SetActive(on&&!r.Open);
  if(on)rune.color=new Color(.62f,1.05f,1.5f)*(.92f+.22f*Mathf.Sin(Time.unscaledTime*1.9f));
 }
 // Warm gold, cold blue, violet.
 void Mood(int phase){
  Color[] key={new Color(1,.74f,.45f),new Color(.56f,.77f,1),new Color(.80f,.52f,1)};
  Color[] moon={new Color(.58f,.60f,1),new Color(.50f,.74f,1),new Color(.70f,.52f,1)};
  Color[] tone={new Color(1.04f,1,.95f),new Color(.95f,1,1.06f),new Color(1.02f,.96f,1.06f)};
  int i=Mathf.Clamp(phase,1,3)-1;
  crown.color=key[i];crown.intensity=i==0?1.3f:1.2f;sun.color=moon[i];sun.intensity=i==0?.62f:.72f;post.tone=tone[i];
 }
 Vector3 overview=new Vector3(0,1.85f,-5.8f);
 public void Setup(RoomStateView v){
  room=v;
  foreach(Transform t in v.transform)if(t!=v.eye.transform&&t!=v.sun.transform)t.gameObject.SetActive(false);
  study=v.transform.Find("Study");
  if(!study)study=Instantiate(Resources.Load<GameObject>("Study"),v.transform).transform;
  study.gameObject.SetActive(true);
  lighting=new Material(study.Find("Shell").GetComponent<Renderer>().sharedMaterial);
  foreach(var m in study.GetComponentsInChildren<Renderer>())m.sharedMaterial=lighting;
  var dream=gameObject.AddComponent<DreamRuin>();
  dream.eye=room.eye;dream.Setup(study,lighting);
  post=Look.Prepare(room.eye);
  sun=room.sun;sun.shadows=LightShadows.Soft;sun.shadowStrength=.8f;sun.shadowBias=.03f;sun.shadowNormalBias=.3f;
  sun.transform.rotation=Quaternion.Euler(47,-31,0);
  crown=Look.Lamp(study,new Vector3(0,3.62f,.95f),Color.white,1,9.5f,true,.12f);
  lampMat=new Material(lighting);study.Find("Lamp").GetComponent<Renderer>().sharedMaterial=lampMat;
  Haunting=gameObject.AddComponent<Presence>();Haunting.Setup(study.Find("Lamp"),lampMat,post);
  room.eye.orthographic=false;room.eye.backgroundColor=new Color32(15,18,27,255);
  room.door=study.Find("Door");room.door.localPosition=new Vector3(2.07f,0,3.84f);
  room.hand=Node(study,new Vector3(.35f,2.52f,3.32f));
  rune=new Material(Shader.Find("UI/Default"));
  brass=new Material(Shader.Find("UI/Default"));brass.color=new Color(1,.84f,.48f);
  ink=new Material(brass);ink.color=new Color(.13f,.055f,.028f);
  lockMat=new Material(lighting);lockMat.SetFloat("_Door",1);
  room.door.GetComponent<Renderer>().sharedMaterial=lockMat;
  Hit(study,"Desk",new Vector3(-.18f,.77f,1.06f),new Vector3(2.75f,.86f,1.35f));
  for(int j=0;j<2;j++)Hit(room.door,"Dial"+j,new Vector3(j==0?.67f:1.1f,1.66f,-.31f),new Vector3(.405f,.42f,.045f));
  blue=new Material(brass);blue.color=new Color(.025f,.36f,.62f);
  Line(room.hand,Vector2.zero,new Vector2(0,.39f),.073f,ink);
  MinuteHand=Node(study,new Vector3(.35f,2.52f,3.30f));
  Line(MinuteHand,Vector2.zero,new Vector2(0,.565f),.034f,blue);
  photoHand=Node(study,new Vector3(1.55f,2.96f,3.655f));
  Line(photoHand,Vector2.zero,new Vector2(0,.105f),.021f,ink);
  photoTop=Node(study,new Vector3(1.55f,2.96f,3.66f));
  Line(photoTop,new Vector2(0,.125f),new Vector2(0,.162f),.017f,ink);Line(photoTop,new Vector2(-.022f,.143f),new Vector2(.022f,.143f),.01f,ink);
  Fog();
  for(int j=0;j<2;j++){
   dialHits[j]=room.door.Find("Dial"+j).GetComponent<BoxCollider>();
   dialHits[j].enabled=false;
  }
  for(int i=0;i<2;i++)marks[i]=Node(room.door,new Vector3(i==0?.67f:1.1f,1.66f,-.28f));
  for(int i=0;i<4;i++)room.props[i]=study.Find(new[]{"Book","Key","Cup","Lamp"}[i]);
  lamp=room.props[3];
  room.props[4].gameObject.SetActive(false);
  room.props[4]=Node(study,Vector3.zero);room.props[4].name="Moon frame";
  room.props[4].gameObject.AddComponent<MeshFilter>().sharedMesh=Resources.Load<Mesh>("FxFrame");
  room.props[4].gameObject.AddComponent<MeshRenderer>().sharedMaterial=lighting;
  var frameHit=room.props[4].gameObject.AddComponent<BoxCollider>();frameHit.center=Vector3.up*.22f;frameHit.size=new Vector3(.41f,.44f,.09f);
  for(int i=0;i<5;i++)pads[i]=i==0?study.Find("Pad"):Instantiate(pads[0],study);
  if(!music){
   var g=new GameObject("ROOM Infinity Theme");DontDestroyOnLoad(g);
   music=g.AddComponent<AudioSource>();music.clip=Resources.Load<AudioClip>("Theme");music.loop=true;music.volume=.32f;music.Play();
   Debug.Log("Theme loaded "+music.clip.length);
  }
 }
 // A soft stain over the small photograph.
 void Fog(){
  fogShape=new Texture2D(48,48,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
  for(int x=0;x<48;x++)for(int y=0;y<48;y++){
   float r=new Vector2(x-23.5f,y-23.5f).magnitude/23.5f;
   fogShape.SetPixel(x,y,new Color(1,1,1,Mathf.SmoothStep(0,1,(1-r)*2.6f)));
  }
  fogShape.Apply();
  var g=GameObject.CreatePrimitive(PrimitiveType.Quad);Destroy(g.GetComponent<MeshCollider>());g.name="Stain";
  g.transform.SetParent(study,false);g.transform.localPosition=new Vector3(1.55f,2.965f,3.64f);g.transform.localScale=new Vector3(.43f,.43f,1);
  fog=g.GetComponent<Renderer>();fog.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  fog.material=new Material(Shader.Find("UI/Default")){mainTexture=fogShape};
 }
 Transform Node(Transform parent,Vector3 position){
  var t=new GameObject("Pivot").transform;t.SetParent(parent,false);t.localPosition=position;return t;
 }
 void Line(Transform parent,Vector2 a,Vector2 b,float width,Material mat){
  var g=GameObject.CreatePrimitive(PrimitiveType.Cube);Destroy(g.GetComponent<Collider>());
  var t=g.transform;t.SetParent(parent,false);t.localPosition=(a+b)/2;
  t.localScale=new Vector3(Vector2.Distance(a,b)+width*.45f,width,.006f);
  t.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg);
  g.GetComponent<MeshFilter>().sharedMesh=Resources.Load<Mesh>("FxBlock");
  g.GetComponent<Renderer>().sharedMaterial=mat;
 }
 public static readonly int[][] Paths={
   new[]{6,15,-6,13,-13,4,-11,-8,0,-15,11,-10,1,-8,-4,1,-2,10,6,15},
   new[]{0,16,4,5,16,5,6,-2,10,-14,0,-7,-10,-14,-6,-2,-16,5,-4,5,0,16},
   new[]{0,14,10,10,14,0,10,-10,0,-14,-10,-10,-14,0,-10,10,0,14},
   new[]{-17,-12,-6,12,0,1,6,15,17,-12,-17,-12},
   new[]{-16,7,-8,1,0,7,8,1,16,7,16,-5,8,-11,0,-5,-8,-11,-16,-5},
   new[]{-12,-13,-12,1,-5,10,13,15,11,-1,3,-11,-12,-13,5,7}
 };
 public void Sync(RunState r,bool snap){
  int phase=(int)r.Phase;
  if(previous!=phase){previous=phase;detail=false;walking=false;through=0;zoom=0;}
  lighting.SetFloat("_Phase",phase);
  GetComponent<DreamRuin>().Apply(r);
  lockMat.SetFloat("_Phase",phase);lockMat.SetFloat("_Unlocked",r.Open?1:0);
  room.hand.localRotation=Quaternion.Euler(0,0,-30*(float)r.HourPosition);
  MinuteHand.localRotation=Quaternion.Euler(0,0,-30*(float)r.MinutePosition);
  // The photograph stays blurred until the first scrap is found. On hard it hangs upside down.
  bool clear=phase!=1||GameSession.Run!=r||(r.Pages&1)!=0;
  photoHand.gameObject.SetActive(clear);photoTop.gameObject.SetActive(clear);
  fogged=snap?clear?0:1:Mathf.MoveTowards(fogged,clear?0:1,Time.unscaledDeltaTime*.8f);
  fog.enabled=fogged>0;fog.material.color=new Color(.46f,.34f,.22f,fogged*.97f);
  float hang=r.PhotoFlipped?180:0;
  photoTop.localRotation=Quaternion.Euler(0,0,hang);photoHand.localRotation=Quaternion.Euler(0,0,hang-30*r.Target);
  Mood(phase);lampMat.SetFloat("_Phase",phase);Signs(r);
  for(int j=0;j<2;j++){
   int id=phase==3?r.Dial[j]:j;
   if(last[j]==id)continue;
   last[j]=id;
   foreach(Transform child in marks[j])Destroy(child.gameObject);
   var a=Paths[id];
   for(int k=2;k<a.Length;k+=2)Line(marks[j],new Vector2(a[k-2],a[k-1])*.0058f,new Vector2(a[k],a[k+1])*.0058f,.015f,brass);
  }
  int n=r.Config.N;float step=n==3?.68f:n==4?.585f:.51f;
  for(int i=0;i<5;i++){
   pads[i].gameObject.SetActive(i<n);room.props[i].gameObject.SetActive(i<n||i==3);
   if(i>=n)continue;
   var p=room.props[r.Order[i]];
   var slot=new Vector3(-.18f+(i-(n-1)*.5f)*step,1.214f,.78f);
   pads[i].localPosition=slot;pads[i].localScale=Vector3.one*Mathf.Min(1,step/.59f);
   room.slots[i].localPosition=slot+Vector3.up*(r.Selected==i?.15f:.01f);
   p.localScale=Vector3.one*(r.Order[i]==4?1f:Mathf.Min(1,step/.57f));
   p.localPosition=Vector3.Lerp(p.localPosition,room.slots[i].localPosition,snap?1:Time.unscaledDeltaTime*15);
  }
  if(n<4)lamp.localPosition=new Vector3(.85f,1.21f,1.43f);
 }
 // How far the island stands to the right of the middle on the wide title page, in layout units.
 public float aside;
 public void Frame(bool game){
  bool tall=Stage.Upright;
  var view=Stage.View;var safe=Stage.Area;float k=Stage.Unit;
  var cam=room.eye;
  var r=GameSession.Run;
  int p=game&&r!=null?(int)r.Phase:1;
  if(walking)p=3;
  bool close=walking||(game&&r!=null&&detail&&!r.Busy);
  zoom=Mathf.MoveTowards(zoom,close?1:0,Time.unscaledDeltaTime*1.12f);
  foreach(var hit in dialHits)hit.enabled=Ready&&p==3&&r!=null&&r.Editable;
  float z=Mathf.SmoothStep(0,1,zoom);
  Vector3 target=p==1?new Vector3(tall?.74f:.62f,2.56f,3.38f):p==2?new Vector3(-.18f,1.39f,1.03f):new Vector3(2.95f,1.66f,3.55f);
  Vector3 eye=p==2?new Vector3(-.18f,2.85f,-1.12f):target-Vector3.forward*2;
  float height=Mathf.Lerp(game?3.5f:12.35f,p==2?tall?4.25f:3.7f:p==1?tall?3.45f:2.9f:tall?2.15f:2.05f,z);
  if(walking){height=Mathf.Lerp(3.5f,4.85f,z);eye.z-=.7f;}
  bool island=!game||previous==1;
  if(island&&!game)height=tall?15.2f:12.2f;
  var origin=island?new Vector3(0,3.4f,-9.45f):overview;
  var pos=Vector3.Lerp(game?walkPos:origin,eye,z);
  var center=Vector3.Lerp(new Vector3(0,2.05f,3.5f),target,z);
  float span=height*view.height/(Stage.High*k);
  float shift=(safe.center.y-view.center.y+Mathf.Lerp(game?-46:22,!tall?36:game?p==2?70:58:70,z)*k)/view.height;
  cam.fieldOfView=2*Mathf.Atan(span/(2*Vector3.Distance(center,pos)))*Mathf.Rad2Deg;
  cam.transform.position=pos+Vector3.forward*through*3.1f-Vector3.right*(safe.center.x-view.center.x+aside*k)*span/view.height;
  cam.transform.rotation=Quaternion.LookRotation(center-pos)*Quaternion.Euler(Mathf.Atan(shift*span/Vector3.Distance(center,pos))*Mathf.Rad2Deg,0,0);
  if(game){
   cam.nearClipPlane=.045f;
   cam.transform.rotation=Quaternion.Slerp(walkRot,cam.transform.rotation,z);
   cam.fieldOfView=Mathf.Lerp(Stage.Fov(70),cam.fieldOfView,z);
  }
 }
 void OnDestroy(){if(fog)Destroy(fog.material);Destroy(fogShape);Destroy(blue);Destroy(lockMat);Destroy(brass);Destroy(ink);Destroy(lighting);Destroy(lampMat);Destroy(rune);}
}


