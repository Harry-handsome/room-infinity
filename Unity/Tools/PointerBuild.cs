using UnityEditor;
public static class PointerBuild {
 public static void Build(){
  StudyImport.Bake();RoomInfinitySetup.Generate();
  var report=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,"../../work/TestWin/Room.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}
