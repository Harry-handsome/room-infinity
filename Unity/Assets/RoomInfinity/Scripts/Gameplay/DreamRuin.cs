using System.Collections.Generic;
using UnityEngine;

// Real, moving chunks surround the broken silhouette. All rubble is visual only.
public sealed class DreamRuin : MonoBehaviour {
 struct Shard { public Transform t; public Vector3 center,angle; public float seed; }
 readonly List<Shard> debris=new List<Shard>();
 readonly List<Material> mats=new List<Material>();
 readonly System.Random random=new System.Random(2312);
 GameObject island;
 public Camera eye;
 Transform scrap,other,heaven;
 Vector3 cluePos;
 Material gold,sky,wall;
 float Range(float min,float max)=>Mathf.Lerp(min,max,(float)random.NextDouble());
 Material Make(Material basis,string key,float value){
  var m=new Material(basis);m.SetFloat(key,value);mats.Add(m);return m;
 }
 Transform Block(Transform parent,Vector3 pos,Vector3 size,Material mat){
  var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
  if(mat!=sky)g.GetComponent<MeshFilter>().sharedMesh=Resources.Load<Mesh>("FxBlock");
  g.name="Fragment";g.GetComponent<Collider>().enabled=false;
  var t=g.transform;t.SetParent(parent,false);t.localPosition=pos;t.localScale=size;
  var mesh=g.GetComponent<MeshRenderer>();mesh.sharedMaterial=mat;
  if(mat==sky)mesh.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  return t;
 }
 public void Setup(Transform study,Material basis){
  island=new GameObject("Suspended masonry");island.transform.SetParent(study,false);
  sky=Look.Make("Nebula");mats.Add(sky);
  heaven=Block(null,Vector3.zero,Vector3.one*90,sky);
  Look.Motes(study,new Vector3(0,2,.4f),150,new Vector3(8,4,7.4f),new Vector4(.03f,.045f,0,.1f),.0085f,new Color(1.05f,.78f,.46f,1));
  wall=Make(basis,"_Ruin",1);
  study.Find("Shell").GetComponent<Renderer>().sharedMaterial=wall;
  var clay=new Material[5];for(int i=0;i<5;i++)clay[i]=Make(basis,"_Brick",1+i);
  for(int j=0;j<2;j++){
   float side=j==0?-1:1;
   for(int i=0;i<34;i++){
    float x=Range(.85f,5.1f);
    float y=Range(3.85f,6.48f)-.12f*x;
    float z=Range(2.1f,4.7f);
    float scale=i<11?Range(.78f,1.27f):Range(.18f,.64f);
    if(i>=30){x=Range(2.4f,4.8f);y=Range(-1.55f,-.85f);z=Range(-.65f,.75f);}else if(i>=27){x=Range(3.65f,5.05f);y=Range(-.35f,3.4f);z=Range(1.4f,3.3f);}
    var pos=new Vector3(x*side,y,z);
    var t=Block(island.transform,pos,new Vector3(.54f,i%3==1?.07f:.23f,.29f)*scale,clay[i%5]);
    debris.Add(new Shard{t=t,center=pos,angle=new Vector3(Range(-42,42),Range(-48,48),Range(-55,55)),seed=Range(0,20)});
   }
  }
  for(int i=-8;i<=8;i++){
   float drop=Range(.18f,.87f)*(1-Mathf.Abs(i)*.045f);
   var t=Block(island.transform,new Vector3(i*.51f,-drop/2-.09f,-1.09f+Range(-.12f,.39f)),new Vector3(.53f,drop,.64f),clay[(i+8)%5]);
   t.localRotation=Quaternion.Euler(0,Range(-13,13),Range(-11,11));
  }
  gold=new Material(Shader.Find("UI/Default"));mats.Add(gold);
  var seal=new Material(gold);seal.color=new Color(.46f,.12f,.03f);mats.Add(seal);
  scrap=new GameObject("Clue").transform;scrap.SetParent(study,false);
  scrap.gameObject.AddComponent<BoxCollider>().size=new Vector3(.72f,.75f,.15f);
  Block(scrap,Vector3.zero,new Vector3(.28f,.36f,.025f),gold);
  for(int i=0;i<3;i++)Block(scrap,new Vector3(0,.1f-i*.045f,-.02f),new Vector3(.18f,.012f,.008f),seal);
  scrap.gameObject.AddComponent<MeshFilter>().sharedMesh=Resources.Load<Mesh>("FxSeal");
  scrap.gameObject.AddComponent<MeshRenderer>().sharedMaterial=basis;
 }
 public void Apply(RunState r){
  int p=(int)r.Phase;
  island.SetActive(true);wall.SetFloat("_Phase",p);
  if(!other){other=Instantiate(scrap,scrap.parent);other.name="ClueB";}
  bool active=GameSession.Run==r&&r.Editable;
  scrap.gameObject.SetActive(active&&(r.Pages&1)==0);
  other.gameObject.SetActive(active&&(r.Pages&2)==0);
  cluePos=Hunt.Point(p,0);scrap.localPosition=cluePos;
  other.localPosition=Hunt.Point(p,1);
  scrap.localRotation=Quaternion.Euler(90,32*p,0);other.localRotation=Quaternion.Euler(90,-21*p,0);
  scrap.localScale=other.localScale=Vector3.one*1.34f;
  gold.color=new Color(.93f,.81f,.59f);
 }
 void LateUpdate(){
  float t=Time.unscaledTime;
  if(heaven)heaven.position=eye.transform.position;
  if(!island.activeSelf)return;
  foreach(var x in debris){
   float u=t*(.52f+x.seed*.027f)+x.seed;
   x.t.localPosition=x.center+new Vector3(.08f*Mathf.Cos(u),.16f*Mathf.Sin(u),.04f*Mathf.Cos(u*.7f));
   x.t.localRotation=Quaternion.Euler(x.angle+new Vector3(6*Mathf.Sin(u),9*Mathf.Cos(u),5*Mathf.Sin(u*.66f)));
  }
 }
 void OnDestroy(){foreach(var m in mats)Destroy(m);}
}


