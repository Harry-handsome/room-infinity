using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

// The few things that only a web page can do for the game.
public static class Browser {
#if UNITY_WEBGL && !UNITY_EDITOR
 [DllImport("__Internal")] static extern int RoomLocked();
 [DllImport("__Internal")] static extern void RoomAskName(string old);
 [DllImport("__Internal")] static extern void RoomPixels(int most);
 public const bool On=true;
 // Draws the page with at most this many pixels.
 public static void Pixels(int most)=>RoomPixels(most);
 static bool held;
 // True once when the browser has taken the mouse back.
 public static bool Lost(){
  bool now=RoomLocked()==1,lost=held&&!now&&Cursor.visible==false;held=now;return lost;
 }
 // The page needs the keyboard while its name box is open.
 public static void AskName(string old){WebGLInput.captureAllKeyboardInput=false;RoomAskName(old);}
 public static void Named(){WebGLInput.captureAllKeyboardInput=true;}
#else
 public const bool On=false;
 public static void Pixels(int most){}
 public static bool Lost()=>false;
 public static void AskName(string old){}
 public static void Named(){}
#endif
}
