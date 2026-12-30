using UnityEngine;
using UnityEngine.EventSystems;
public class RoomStateView:MonoBehaviour {
 public Transform hand,door;
 public Light sun;
 public Transform[] props=new Transform[5],slots=new Transform[5];
 public Camera eye;
 public Transform Box(string id,Transform parent,float x,float y,float z,float w,float h,float d,string hex,PrimitiveType type=PrimitiveType.Cube){
  var g=GameObject.CreatePrimitive(type);g.name=id;
  var t=g.transform;t.SetParent(parent,false);t.localPosition=new Vector3(x,y,z);t.localScale=new Vector3(w,h,d);
  var m=new Material(Shader.Find("Standard")); ColorUtility.TryParseHtmlString("#"+hex,out var c);m.color=c;m.SetFloat("_Glossiness",.12f);
  g.GetComponent<Renderer>().sharedMaterial=m;return t;
 }
 Transform Root(string id,float x,float y,float z){
  var t=new GameObject(id).transform;t.SetParent(transform,false);t.localPosition=new Vector3(x,y,z);return t;
 }
 public void Create(){
  var t=transform;
  eye=Root("Lens",0,4,-9).gameObject.AddComponent<Camera>();eye.orthographic=true;eye.transform.rotation=Quaternion.Euler(20,0,0);
  eye.clearFlags=CameraClearFlags.SolidColor;eye.backgroundColor=new Color32(24,35,49,255);eye.gameObject.AddComponent<AudioListener>();eye.gameObject.AddComponent<PhysicsRaycaster>();
  sun=Root("Light",0,5,-3).gameObject.AddComponent<Light>();sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(40,-22,0);sun.intensity=1.55f;
  string oak="995736",gold="FFCF76",dark="422F39",ivory="FFEAC2";
  for(int i=0;i<20;i++)Box("Floor",t,0,-.1f,-2.375f+i*.25f,6,.2f,.244f,i%2==0?"AE704A":"BC8057");
  Box("BackWall",t,0,1.5f,2.5f,6,3,.12f,"527078");
  foreach(int s in new[]{-1,1}){
   Box("SideWalls",t,s*3,1.5f,0,.12f,3,5,"415262");
   Box("Trim",t,s*3,3,0,.18f,.09f,5,gold);
   for(int j=0;j<2;j++)Box("Leg",t,-.65f+s*1.75f,.42f,-.6f+j*.8f,.14f,.84f,.14f,dark);
  }
  Box("Cornice",t,0,3,2.5f,6,.12f,.2f,gold);
  Box("Rug",t,0,.01f,-.6f,5,.02f,3.2f,"993D42");
  Box("Rug",t,0,.03f,-.6f,4.8f,.02f,3,gold);
  Box("Rug",t,0,.05f,-.6f,4.72f,.02f,2.92f,"85404A");
  Box("Desk",t,-.65f,.9f,-.2f,4,.16f,1.25f,oak);
  Box("DoorFrame",t,1.85f,1.24f,2.32f,1.62f,2.48f,.15f,gold);
  door=Root("DoorLeaf",1.13f,0,2.19f);
  Box("Door",door,.72f,1.17f,0,1.44f,2.34f,.1f,dark);
  for(int i=0;i<2;i++)Box("Door",door,.72f,.62f+i*1.1f,-.06f,1.15f,.9f,.04f,oak);
  Box("Door",door,1.24f,1,-.18f,.16f,.16f,.16f,gold,PrimitiveType.Sphere);
  Box("PhotoFrame",t,0,1.95f,2.31f,1.12f,1.35f,.13f,oak);
  Box("Photo",t,0,1.95f,2.21f,.98f,1.2f,.1f,"233454");
  Box("Photo",t,0,2,2.11f,.65f,.65f,.1f,gold,PrimitiveType.Sphere);
  Box("ClockFace",t,-1.78f,1.94f,2.26f,1.58f,.06f,1.58f,ivory,PrimitiveType.Cylinder).localRotation=Quaternion.Euler(90,0,0);
  for(int i=0;i<12;i++){
   float a=i*Mathf.PI/6;
   Box("Clock",t,-1.78f+.65f*Mathf.Sin(a),1.94f+.65f*Mathf.Cos(a),2.17f,.05f,.14f,.04f,dark).localRotation=Quaternion.Euler(0,0,-30*i);
  }
  hand=Root("ClockHand",-1.78f,1.94f,2.1f);
  Box("Clock",hand,0,.26f,0,.085f,.6f,.05f,"BA3826");
  Box("Radio",t,2,.46f,-.4f,1,.8f,.55f,oak);
  for(int i=0;i<6;i++)Box("Radio",t,1.64f+i*.08f,.46f,-.7f,.038f,.56f,.05f,dark);
  Box("Radio",t,2.26f,.5f,-.72f,.25f,.25f,.1f,gold,PrimitiveType.Sphere);
  for(int i=0;i<5;i++){
   slots[i]=Root("Slot"+i,0,1,-.23f);
   props[i]=Root(new[]{"Book","Key","Cup","Lamp","Photo"}[i],0,1,-.23f);
  }
  Box("Cover",props[0],0,.08f,0,.5f,.15f,.4f,"B32432");
  Box("Pages",props[0],0,.08f,-.01f,.47f,.09f,.41f,ivory);
  Box("Bow",props[1],-.16f,.12f,0,.23f,.23f,.09f,gold,PrimitiveType.Sphere);
  Box("Key",props[1],.06f,.12f,0,.39f,.065f,.08f,gold);
  Box("Tooth",props[1],.21f,.07f,0,.06f,.13f,.08f,gold);
  Box("Cup",props[2],0,.18f,0,.32f,.18f,.32f,ivory,PrimitiveType.Cylinder);
  Box("Handle",props[2],.18f,.2f,0,.13f,.17f,.08f,ivory);
  Box("Stem",props[3],0,.24f,0,.08f,.48f,.08f,dark);
  Box("Shade",props[3],0,.52f,0,.45f,.13f,.45f,gold,PrimitiveType.Cylinder);
  Box("Frame",props[4],0,.26f,0,.42f,.52f,.1f,dark);
  Box("Print",props[4],0,.26f,-.06f,.34f,.44f,.04f,"76CFC4");
 }
 public void Sync(RunState r,bool snap){
  hand.localRotation=Quaternion.Euler(0,0,-30*r.Hour);
  sun.color=r.Phase==DreamPhase.Clock?new Color(1,.84f,.65f):r.Phase==DreamPhase.Arrangement?new Color(.48f,.76f,1):new Color(.81f,.48f,1);
  for(int i=0;i<5;i++){
   props[i].gameObject.SetActive(i<r.Config.N);
   if(i>=r.Config.N)continue;
   slots[i].localPosition=new Vector3(-.65f+(i-(r.Config.N-1)*.5f)*.75f,r.Selected==i?1.24f:1,-.23f);
   var p=props[r.Order[i]];p.localPosition=Vector3.Lerp(p.localPosition,slots[i].localPosition,snap?1:Time.unscaledDeltaTime*14);
  }
 }
}
