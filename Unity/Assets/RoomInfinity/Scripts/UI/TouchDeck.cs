using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Presses a key as soon as the finger lands, so jumps are not delayed until it lifts.
public sealed class TouchKey:MonoBehaviour,IPointerDownHandler {
 public KeyCode key;
 public void OnPointerDown(PointerEventData p){Keys.Tap(key);}
}

// Phone controls for one upright screen: a stick at the lower left, two buttons at the lower right, swipe anywhere else to look.
// It sits on its own canvas below the menus, so menus and pop-ups always take the finger first.
public sealed class TouchDeck:MonoBehaviour {
 static Sprite disc,ring;
 RectTransform area;
 ThumbPad stick,look;
 TouchKey main,second;
 Text mainText,secondText;
 Image mainArt,secondArt;
 static Sprite Circle(float inner){
  const int n=128;var t=new Texture2D(n,n,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
  for(int x=0;x<n;x++)for(int y=0;y<n;y++){
   float r=new Vector2(x-63.5f,y-63.5f).magnitude/63;
   float a=Mathf.Clamp01((1-r)*32)*Mathf.Lerp(1,.42f,Mathf.Clamp01((inner-r)*32));
   t.SetPixel(x,y,new Color(1,1,1,a));
  }
  t.Apply();return Sprite.Create(t,new Rect(0,0,n,n),Vector2.one*.5f);
 }
 static RectTransform Box(string name,Transform parent,Vector2 anchor,Vector2 at,Vector2 size){
  var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);
  r.anchorMin=r.anchorMax=anchor;r.pivot=Vector2.one*.5f;r.anchoredPosition=at;r.sizeDelta=size;return r;
 }
 public static TouchDeck Create(Font font){
  if(!disc){disc=Circle(2);ring=Circle(.93f);}
  var g=new GameObject("Touch controls",typeof(Canvas),typeof(GraphicRaycaster));
  var canvas=g.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=-1;
  var d=g.AddComponent<TouchDeck>();
  d.area=Box("Safe area",g.transform,Vector2.one*.5f,Vector2.zero,Vector2.zero);
  var wide=Box("Look",d.area,Vector2.one*.5f,Vector2.zero,new Vector2(3000,3000));
  var clear=wide.gameObject.AddComponent<Image>();clear.color=Color.clear;d.look=wide.gameObject.AddComponent<ThumbPad>();
  var pad=Box("Stick",d.area,Vector2.zero,new Vector2(205,215),Vector2.one*290);
  var rim=pad.gameObject.AddComponent<Image>();rim.sprite=ring;rim.color=new Color(1,.88f,.62f,.42f);d.stick=pad.gameObject.AddComponent<ThumbPad>();
  var cap=Box("Cap",pad,Vector2.one*.5f,Vector2.zero,Vector2.one*128).gameObject.AddComponent<Image>();
  cap.sprite=disc;cap.color=new Color(1,.90f,.70f,.66f);cap.raycastTarget=false;d.stick.cap=cap.rectTransform;
  // Clock marks round the stick, like the rest of the interface.
  for(int i=0;i<4;i++){var g0=Box("Mark",pad,Vector2.one*.5f,Quaternion.Euler(0,0,i*90)*new Vector2(0,122),Vector2.one*24).gameObject.AddComponent<Image>();Kit.Dress(g0,"Gem");g0.raycastTarget=false;}
  d.main=d.Round("Main","DiscMain",new Vector2(-172,205),214,font,out d.mainText,out d.mainArt);
  d.second=d.Round("Second","Disc",new Vector2(-150,432),160,font,out d.secondText,out d.secondArt);
  d.Show(false,KeyCode.None,"",KeyCode.None,"");
  return d;
 }
 TouchKey Round(string name,string art,Vector2 at,float size,Font font,out Text label,out Image icon){
  var b=Box(name,area,new Vector2(1,0),at,Vector2.one*size*1.16f);
  Kit.Dress(b.gameObject.AddComponent<Image>(),art);
  icon=Box("Icon",b,Vector2.one*.5f,new Vector2(0,size*.13f),Vector2.one*size*.40f).gameObject.AddComponent<Image>();icon.raycastTarget=false;
  label=Box("Text",b,Vector2.one*.5f,new Vector2(0,-size*.22f),new Vector2(size,size*.4f)).gameObject.AddComponent<Text>();
  label.font=font;label.fontSize=size>180?40:33;label.alignment=TextAnchor.MiddleCenter;label.color=new Color(1,.95f,.82f);label.raycastTarget=false;label.verticalOverflow=VerticalWrapMode.Overflow;
  b.gameObject.AddComponent<Feel>();
  return b.gameObject.AddComponent<TouchKey>();
 }
 public void Show(bool moving,KeyCode a,string first,KeyCode b,string other){
  stick.gameObject.SetActive(moving);look.gameObject.SetActive(moving);
  Set(main,mainText,mainArt,a,first);Set(second,secondText,secondArt,b,other);
  if(!moving){Keys.Pad=Keys.Drag=Vector2.zero;}
 }
 static void Set(TouchKey k,Text t,Image art,KeyCode key,string text){
  k.key=key;k.gameObject.SetActive(text!="");if(text==""||t.text==text)return;
  t.text=text;Kit.Dress(art,key==KeyCode.F?"IconHand":key==KeyCode.E?"IconLamp":key==KeyCode.Space?"IconJump":"IconRear");
 }
 void Update(){
  var safe=Stage.Area;float k=Stage.Unit;
  area.localScale=Vector3.one*k;area.sizeDelta=safe.size/k;
  area.anchoredPosition=safe.center-new Vector2(Screen.width,Screen.height)*.5f;
  Keys.Pad=stick.isActiveAndEnabled?stick.value:Vector2.zero;
  Keys.Drag+=look.turn;look.turn=Vector2.zero;
 }
 void OnDestroy(){Keys.Pad=Keys.Drag=Vector2.zero;}
}
