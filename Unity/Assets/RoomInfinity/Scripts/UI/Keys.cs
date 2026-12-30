using UnityEngine;

// Every key and mouse read goes through here. The automated playthrough can press keys the same way.
public static class Keys {
 // Phone mode. Desktop builds only switch it on for tests.
#if ROOM_TEST
 public static bool ForceTouch;
 public static bool Touch=>ForceTouch||Application.isMobilePlatform;
#else
 public static bool Touch=>Application.isMobilePlatform;
#endif
 public static Vector2 Pad,Drag;
 static KeyCode tapped;static int tapFrame=-1;
 public static void Tap(KeyCode k){tapped=k;tapFrame=Time.frameCount+1;}
 static bool Tapped(KeyCode k)=>tapFrame==Time.frameCount&&tapped==k;
 static Vector2 Swipe(){var d=Drag;Drag=Vector2.zero;return d;}
#if ROOM_TEST
 public static bool Simulated;
 public static readonly System.Collections.Generic.HashSet<KeyCode> Holding=new System.Collections.Generic.HashSet<KeyCode>();
 public static KeyCode Pressed;public static int PressedFrame=-1;public static Vector2 Turn;
 public static System.Action<KeyCode> Finger;
 public static void Press(KeyCode k){if(Finger!=null){Finger(k);return;}Pressed=k;PressedFrame=Time.frameCount+1;}
 public static bool Down(KeyCode k)=>Tapped(k)||(Finger!=null?false:Simulated?PressedFrame==Time.frameCount&&Pressed==k:Input.GetKeyDown(k));
 public static bool Held(KeyCode k)=>Finger!=null?false:Simulated?Holding.Contains(k):Input.GetKey(k);
 public static Vector2 Look=>Touch?Swipe():Simulated?Turn:Raw;
 public static bool Focused=>Simulated||Application.isFocused;
 public static void Capture(bool on){if(!Simulated&&!Touch)Lock(on);}
#else
 public static bool Down(KeyCode k)=>Tapped(k)||Input.GetKeyDown(k);
 public static bool Held(KeyCode k)=>Input.GetKey(k);
 public static Vector2 Look=>Touch?Swipe():Raw;
 public static bool Focused=>Application.isFocused;
 public static void Capture(bool on){if(!Touch)Lock(on);}
#endif
 static Vector2 Raw=>new Vector2(Input.GetAxisRaw("Mouse X"),Input.GetAxisRaw("Mouse Y"))*2.1f;
 static void Lock(bool on){Cursor.lockState=on?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!on;}
 public static Vector2 Stick(){
  var v=Pad;
  if(Held(KeyCode.W)||Held(KeyCode.UpArrow))v.y++;
  if(Held(KeyCode.S)||Held(KeyCode.DownArrow))v.y--;
  if(Held(KeyCode.A)||Held(KeyCode.LeftArrow))v.x--;
  if(Held(KeyCode.D)||Held(KeyCode.RightArrow))v.x++;
  return Vector2.ClampMagnitude(v,1);
 }
}
