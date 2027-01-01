using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.EventSystems;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using UnityEditor.Build;
public static class RoomInfinitySetup {
 const string PathRoot="Assets/RoomInfinity/";
 static string[] pages={"Main","Help","Info","Level","Basement","Game","Result"};
 [MenuItem("Room Infinity/Generate missing scenes")]
 public static void Generate(){
  for(int i=0;i<3;i++)Directory.CreateDirectory(PathRoot+new[]{"Scenes","Prefabs","Art"}[i]);
  AssetDatabase.Refresh();
  var graphics=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);
  var shaders=graphics.FindProperty("m_AlwaysIncludedShaders");
  foreach(string name in new[]{"UI/Default","UI/Default Font","Sprites/Default","Unlit/Texture"}){
   var shader=Shader.Find(name);
   if(!shader)continue;
   if(Enumerable.Range(0,shaders.arraySize).Any(j=>shaders.GetArrayElementAtIndex(j).objectReferenceValue==shader))continue;
   int idx=shaders.arraySize++;shaders.GetArrayElementAtIndex(idx).objectReferenceValue=shader;
   Debug.Log("Include "+name);
  }
  graphics.ApplyModifiedPropertiesWithoutUndo();
  AssetDatabase.SaveAssets();
  // Computers and browsers show every page as one 1280 x 960 picture. Phones are upright, see Phone().
  PlayerSettings.defaultScreenWidth=PlayerSettings.defaultWebScreenWidth=1280;PlayerSettings.defaultScreenHeight=PlayerSettings.defaultWebScreenHeight=960;
  PlayerSettings.SplashScreen.backgroundColor=new Color(.09f,.055f,.19f);
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;Phone();
  PlayerSettings.productName=EditorUserBuildSettings.activeBuildTarget==BuildTarget.StandaloneWindows64?"Room Infinity PC":"無限夢境";
  string rp=PathRoot+"Prefabs/Room.prefab",bp=PathRoot+"Prefabs/Action.prefab";
  if(!File.Exists(rp)){
   var v=new GameObject("RoomRoot").AddComponent<RoomStateView>();v.Create();
   int i=0;
   foreach(var g in v.GetComponentsInChildren<Renderer>()){
    var mat=g.sharedMaterial;string path=PathRoot+"Art/M"+(i++)+".mat";
    if(!File.Exists(path))AssetDatabase.CreateAsset(mat,path);else g.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(path);
   }
   PrefabUtility.SaveAsPrefabAsset(v.gameObject,rp);Object.DestroyImmediate(v.gameObject);
  }
  if(!File.Exists(bp)){
   var b=new GameObject("Action",typeof(RectTransform),typeof(Image),typeof(Button)).GetComponent<Button>();
   b.targetGraphic=b.image;var colors=b.colors;colors.pressedColor=Color.gray;b.colors=colors;
   PrefabUtility.SaveAsPrefabAsset(b.gameObject,bp);Object.DestroyImmediate(b.gameObject);
  }
  var paths=pages.Select(x=>PathRoot+"Scenes/"+x+".unity").ToArray();
  foreach(string path in paths){
   if(File.Exists(path))continue;
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   var canvas=new GameObject("Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
   canvas.renderMode=RenderMode.ScreenSpaceOverlay;
   var scale=canvas.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(960,1280);scale.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
   new GameObject("Events",typeof(EventSystem),typeof(StandaloneInputModule));
   var ui=canvas.gameObject.AddComponent<DreamUI>();
   ui.root=new GameObject("SafeArea",typeof(RectTransform)).GetComponent<RectTransform>();ui.root.SetParent(canvas.transform,false);ui.root.sizeDelta=scale.referenceResolution;
   ui.room=((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(rp))).GetComponent<RoomStateView>();
   ui.template=AssetDatabase.LoadAssetAtPath<GameObject>(bp).GetComponent<Button>();
   ui.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
   EditorSceneManager.SaveScene(scene,path);
  }
  EditorBuildSettings.scenes=paths.Select(x=>new EditorBuildSettingsScene(x,true)).Concat(EditorBuildSettings.scenes.Where(s=>!paths.Contains(s.path))).ToArray();
  AssetDatabase.SaveAssets();
  foreach(var p in paths){
   var scene=EditorSceneManager.OpenScene(p);
   var u=Object.FindAnyObjectByType<DreamUI>();
   if(!u||!u.room||!u.root||!u.template||!u.font||scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Any(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0))throw new System.Exception(p);
   Debug.Log("Verified "+p);
  }
  EditorSceneManager.OpenScene(paths[0]);
 }
 // Settings a phone needs. They have no effect on the other versions.
 [MenuItem("Room Infinity/Prepare Android settings")]
 public static void Phone(){
  var android=NamedBuildTarget.Android;
  PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
  PlayerSettings.SetApplicationIdentifier(android,"com.roominfinity.dream");
  PlayerSettings.SetScriptingBackend(android,ScriptingImplementation.IL2CPP);
  PlayerSettings.SetIl2CppCodeGeneration(android,Il2CppCodeGeneration.OptimizeSize);
  PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
  PlayerSettings.Android.minSdkVersion=(AndroidSdkVersions)26;PlayerSettings.Android.targetSdkVersion=(AndroidSdkVersions)36;
  PlayerSettings.Android.applicationEntry=AndroidApplicationEntry.Activity;
  PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
  PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3,UnityEngine.Rendering.GraphicsDeviceType.Vulkan});
  Texture2D Picture(string name)=>AssetDatabase.LoadAssetAtPath<Texture2D>(PathRoot+"Art/"+name+".png");
  var full=Picture("Icon");
  if(full)PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{full},IconKind.Any);
  // Back, front, and the single-colour layer Android 13 tints to match the wallpaper.
  var layers=new[]{Picture("IconBack"),Picture("IconFront"),Picture("IconMono")};
  foreach(var kind in PlayerSettings.GetSupportedIconKinds(android)){
   var icons=PlayerSettings.GetPlatformIcons(android,kind);
   foreach(var icon in icons)icon.SetTextures(icon.maxLayerCount>1?layers.Take(icon.maxLayerCount).ToArray():new[]{full});
   PlayerSettings.SetPlatformIcons(android,kind,icons);
  }
 }
 public static void Build(){Make("../Win-upgrade/Room.exe");}
 public static void BuildTest(){Make("../TestWin-upgrade/Room.exe",BuildTarget.StandaloneWindows64,"ROOM_TEST");}
 [MenuItem("Room Infinity/Build Android APK")]
 public static void BuildAndroid(){
#if UNITY_ANDROID
  // Another computer can point these at its own tools. Without them Unity uses the ones it was installed with.
  string sdk=System.Environment.GetEnvironmentVariable("ROOM_SDK"),ndk=System.Environment.GetEnvironmentVariable("ROOM_NDK"),jdk=System.Environment.GetEnvironmentVariable("ROOM_JDK");
  if(!string.IsNullOrEmpty(sdk))UnityEditor.Android.AndroidExternalToolsSettings.sdkRootPath=sdk;
  if(!string.IsNullOrEmpty(ndk))UnityEditor.Android.AndroidExternalToolsSettings.ndkRootPath=ndk;
  if(!string.IsNullOrEmpty(jdk))UnityEditor.Android.AndroidExternalToolsSettings.jdkRootPath=jdk;
#endif
  EditorUserBuildSettings.buildAppBundle=false;
  Directory.CreateDirectory("../deliverables/android");
  Make("../deliverables/android/RoomInfinity.apk",BuildTarget.Android);
 }
 [MenuItem("Room Infinity/Build web version")]
 public static void BuildWeb(){
  var web=NamedBuildTarget.WebGL;
  PlayerSettings.WebGL.template="PROJECT:Dream";
  PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;PlayerSettings.WebGL.decompressionFallback=false;
  PlayerSettings.WebGL.dataCaching=false;PlayerSettings.WebGL.initialMemorySize=64;
  PlayerSettings.SetIl2CppCodeGeneration(web,Il2CppCodeGeneration.OptimizeSize);
  Make("../WebBuild",BuildTarget.WebGL);
  Pack("../WebBuild","../deliverables/web");
 }
 // Stores the web build in plain script files, so the page opens with a double click as well as from a server.
 static void Pack(string from,string to){
  Directory.CreateDirectory(to+"/game");
  foreach(var old in Directory.GetFiles(to+"/game"))File.Delete(old);
  foreach(var f in Directory.GetFiles(from))File.Copy(f,to+"/"+Path.GetFileName(f),true);
  string Part(string end)=>Directory.GetFiles(from+"/Build").First(f=>f.EndsWith(end));
  File.Copy(Part(".loader.js"),to+"/game/loader.js",true);
  var list=new List<string>();const int size=6<<20;
  foreach(var name in new[]{"framework","wasm","data"}){
   byte[] raw=File.ReadAllBytes(Part(name=="framework"?".framework.js":"."+name)),zipped;
   using(var m=new MemoryStream()){using(var z=new GZipStream(m,System.IO.Compression.CompressionLevel.Optimal))z.Write(raw,0,raw.Length);zipped=m.ToArray();}
   int n=(zipped.Length+size-1)/size;list.Add("\""+name+"\":"+n);
   for(int i=0;i<n;i++)File.WriteAllText(to+"/game/"+name+i+".js","piece(\""+name+"\","+i+",\""+System.Convert.ToBase64String(zipped,i*size,Mathf.Min(size,zipped.Length-i*size))+"\")");
   Debug.Log("Packed "+name+" "+raw.Length+" to "+zipped.Length);
  }
  File.WriteAllText(to+"/game/list.js","pieces({"+string.Join(",",list)+"})");
 }
 static void Make(string path,BuildTarget target=BuildTarget.StandaloneWindows64,params string[] defines){
  Generate();
  var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Select(x=>x.path).ToArray(),locationPathName=path,target=target,extraScriptingDefines=defines});
  if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}
