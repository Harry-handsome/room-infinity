using UnityEngine;
using UnityEditor;
using System.IO;
public static class StudyImport {
 const string Folder="Assets/RoomInfinity/Art/";
 [MenuItem("Room Infinity/Import Study")]
 public static void Bake(){
  var root=new GameObject("Study");
  var mat=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Study.mat");
  if(!mat){mat=new Material(Shader.Find("Room/Study"));AssetDatabase.CreateAsset(mat,Folder+"Study.mat");}
  using(var f=new BinaryReader(File.OpenRead("Tools/Blender/Study.bin"))){
   while(f.BaseStream.Position<f.BaseStream.Length){
    var name=f.ReadString();int n=f.ReadInt32(),count=f.ReadInt32();
    var pos=new Vector3[n];var norm=new Vector3[n];var col=new Color32[n];var tri=new int[count];
    for(int i=0;i<n;i++){
     pos[i]=new Vector3(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
     norm[i]=new Vector3(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
     col[i]=new Color32(f.ReadByte(),f.ReadByte(),f.ReadByte(),f.ReadByte());
    }
    for(int j=0;j<count;j++)tri[j]=f.ReadInt32();
    var path=name.StartsWith("Fx")?"Assets/RoomInfinity/Resources/"+name+".asset":Folder+"Study"+name+".asset";
    var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
    if(!mesh){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,path);}
    mesh.Clear();mesh.vertices=pos;mesh.normals=norm;mesh.colors32=col;mesh.triangles=tri;mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
    if(name.StartsWith("Fx"))continue;
    var g=new GameObject(name);g.transform.SetParent(root.transform,false);
    g.AddComponent<MeshFilter>().sharedMesh=mesh;
    g.AddComponent<MeshRenderer>().sharedMaterial=mat;
    if(name!="Shell"&&name!="Pad")g.AddComponent<BoxCollider>();
   }
  }
  PrefabUtility.SaveAsPrefabAsset(root,"Assets/RoomInfinity/Resources/Study.prefab");
  Object.DestroyImmediate(root);AssetDatabase.SaveAssets();Preview();
 }
 static void Preview(){
  const string path="Assets/RoomInfinity/Prefabs/Room.prefab";
  var root=PrefabUtility.LoadPrefabContents(path);
  try{
   var room=root.GetComponent<RoomStateView>();
   var old=root.transform.Find("Study");
   if(old)Object.DestroyImmediate(old.gameObject);
   foreach(Transform child in root.transform)
    if(child!=room.eye.transform&&child!=room.sun.transform)child.gameObject.SetActive(false);
   var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RoomInfinity/Resources/Study.prefab");
   var s=((GameObject)PrefabUtility.InstantiatePrefab(source,root.transform)).transform;
   s.Find("Door").localPosition=new Vector3(2.07f,0,3.84f);
   s.Find("Lamp").localPosition=new Vector3(.85f,1.21f,1.43f);
   s.Find("Pad").localPosition=new Vector3(-.18f,1.21f,.78f);
   int j=-1;
   foreach(string name in new[]{"Book","Key","Cup"})
    s.Find(name).localPosition=new Vector3(-.18f+j++*.68f,1.22f,.78f);
   room.eye.orthographic=false;room.eye.fieldOfView=67;
   room.eye.transform.localPosition=new Vector3(0,2.47f,-5.8f);
   room.eye.transform.localRotation=Quaternion.Euler(7,0,0);
   PrefabUtility.SaveAsPrefabAsset(root,path);
  }finally{PrefabUtility.UnloadPrefabContents(root);}
 }

 public static void TestBuild(){Bake();RoomInfinitySetup.Build();}
}

