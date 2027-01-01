using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The hand-made pictures in Resources/UI. None of the interface uses Unity's built-in button or panel art.
public static class Kit {
 static readonly Dictionary<string,Sprite> kept=new Dictionary<string,Sprite>();
 public static Sprite Get(string name){
  if(!kept.TryGetValue(name,out var s)||!s){s=Resources.Load<Sprite>("UI/"+name);if(!s)Debug.LogError("Missing picture "+name);kept[name]=s;}
  return s;
 }
 public static void Dress(Image v,string name){
  v.sprite=Get(name);v.type=v.sprite&&v.sprite.border!=Vector4.zero?Image.Type.Sliced:Image.Type.Simple;v.color=Color.white;
 }
}

// Slides and fades something in when its page opens. Driven by the page's own clock, so a redraw half way carries on smoothly.
public sealed class Arrive:MonoBehaviour {
 public float start,size=1;public Vector2 from;
 Vector2 home;RectTransform t;CanvasGroup g;
 void Start(){t=(RectTransform)transform;home=t.anchoredPosition;g=gameObject.AddComponent<CanvasGroup>();Update();}
 void Update(){
  float u=Mathf.Clamp01((Time.unscaledTime-start)/.55f),v=u-1,k=1+v*v*(2.2f*v+1.2f);
  g.alpha=Mathf.Clamp01(u*2.2f);t.anchoredPosition=home+from*(1-k);
  if(size!=1)t.localScale=Vector3.one*Mathf.LerpUnclamped(size,1,k);
  if(u>=1){Destroy(g);Destroy(this);}
 }
}

// Gentle endless motion: floating, turning, glowing, drifting past.
public sealed class Drift:MonoBehaviour {
 public Vector2 sway;public float speed=1,phase,spin,pulse,dim=1,travel,range=1500;
 Vector2 home;Vector3 scale;RectTransform t;Graphic g;float full;
 void Start(){t=(RectTransform)transform;home=t.anchoredPosition;scale=t.localScale;g=GetComponent<Graphic>();full=g?g.color.a:1;}
 void Update(){
  if(GetComponent<Arrive>())return;
  float now=Time.unscaledTime,a=now*speed+phase;
  var at=home+new Vector2(sway.x*Mathf.Sin(a*.83f),sway.y*Mathf.Sin(a));
  if(travel!=0)at.x=Mathf.Repeat(home.x+range/2+now*travel,range)-range/2;
  if(sway!=Vector2.zero||travel!=0)t.anchoredPosition=at;
  if(spin!=0)t.localRotation=Quaternion.Euler(0,0,now*spin);
  if(pulse!=0)t.localScale=scale*(1+pulse*Mathf.Sin(a));
  if(g&&dim<1){var c=g.color;c.a=full*Mathf.Lerp(dim,1,.5f+.5f*Mathf.Sin(a*1.7f));g.color=c;}
 }
}

// Buttons grow a little and light up under the pointer, and sink when pressed.
public sealed class Feel:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerDownHandler,IPointerUpHandler {
 public Graphic glow;public float lit;
 bool over,down;float size=1;
 public void OnPointerEnter(PointerEventData p){over=!Keys.Touch;}
 public void OnPointerExit(PointerEventData p){over=down=false;}
 public void OnPointerDown(PointerEventData p){down=true;}
 public void OnPointerUp(PointerEventData p){down=false;}
 void OnDisable(){over=down=false;size=1;transform.localScale=Vector3.one;}
 void Update(){
  float k=1-Mathf.Exp(-18*Time.unscaledDeltaTime);
  size=Mathf.Lerp(size,down?.93f:over?1.045f:1,k);transform.localScale=Vector3.one*size;
  if(glow){var c=glow.color;c.a=Mathf.Lerp(c.a,over||down?1:lit*(.6f+.4f*Mathf.Sin(Time.unscaledTime*2.4f)),k);glow.color=c;}
 }
}

// Clouds close over the screen between pages and part again, and carry the title of each night.
public sealed class Curtain:MonoBehaviour {
 static Curtain only;
 RectTransform page,low,high,card;Image shade;Text big,small;CanvasGroup cardFade;
 float shut;bool moving;
 public static bool Busy=>only&&only.moving;
 static Curtain Get(){
  if(only)return only;
  var g=new GameObject("Curtain",typeof(Canvas));DontDestroyOnLoad(g);
  var c=g.GetComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;c.sortingOrder=90;
  only=g.AddComponent<Curtain>();only.Make();return only;
 }
 Image Pic(string name,Transform parent,float x,float y,float w,float h){
  var v=new GameObject(name==""?"Shade":name,typeof(RectTransform)).AddComponent<Image>();v.transform.SetParent(parent,false);v.raycastTarget=false;
  if(name!="")Kit.Dress(v,name);v.rectTransform.anchoredPosition=new Vector2(x,y);v.rectTransform.sizeDelta=new Vector2(w,h);return v;
 }
 Text Line(float y,int size,Color color){
  var v=new GameObject("Line",typeof(RectTransform)).AddComponent<Text>();v.transform.SetParent(card,false);v.raycastTarget=false;
  v.font=Resources.Load<Font>("Fonts/DreamTitle");v.fontSize=size;v.color=color;v.alignment=TextAnchor.MiddleCenter;v.horizontalOverflow=HorizontalWrapMode.Overflow;v.verticalOverflow=VerticalWrapMode.Overflow;
  v.rectTransform.anchoredPosition=new Vector2(0,y);var s=v.gameObject.AddComponent<Shadow>();s.effectColor=new Color(.04f,.02f,.1f,.9f);s.effectDistance=new Vector2(3,-3);return v;
 }
 void Make(){
  page=new GameObject("Page",typeof(RectTransform)).GetComponent<RectTransform>();page.SetParent(transform,false);
  shade=Pic("",page,0,0,6000,6000);
  high=Pic("CloudBank",page,0,0,1500,1100).rectTransform;high.localRotation=Quaternion.Euler(0,0,180);
  low=Pic("CloudBank",page,0,0,1500,1100).rectTransform;
  card=new GameObject("Night",typeof(RectTransform)).GetComponent<RectTransform>();card.SetParent(page,false);card.anchoredPosition=new Vector2(0,150);cardFade=card.gameObject.AddComponent<CanvasGroup>();cardFade.blocksRaycasts=false;
  var rays=Pic("Rays",card,0,0,900,900);rays.color=new Color(1,.86f,.55f,.34f);rays.gameObject.AddComponent<Drift>().spin=9;
  Pic("Ribbon",card,0,-96,560,119);big=Line(44,104,new Color(1,.93f,.72f));small=Line(-103,46,new Color(1,.95f,.82f));
  card.gameObject.SetActive(false);Pose();
 }
 void Pose(){
  float tall=Stage.Area.height/Stage.Unit;page.localScale=Vector3.one*Stage.Unit;page.anchoredPosition=Stage.Area.center-new Vector2(Screen.width,Screen.height)*.5f;
  float k=Mathf.SmoothStep(0,1,shut),far=tall/2+760;
  low.anchoredPosition=new Vector2(0,Mathf.Lerp(-far,-tall/4-60,k));high.anchoredPosition=new Vector2(0,Mathf.Lerp(far,tall/4+60,k));
  shade.color=new Color(.16f,.10f,.32f,k);bool on=shut>0;low.gameObject.SetActive(on);high.gameObject.SetActive(on);shade.gameObject.SetActive(on);
 }
 public static void Cover(Action then){var c=Get();c.StopAllCoroutines();c.card.gameObject.SetActive(false);c.StartCoroutine(c.Pass(then));}
 IEnumerator Pass(Action then){
  moving=true;
  while(shut<1){shut=Mathf.Min(1,shut+Mathf.Min(.05f,Time.unscaledDeltaTime)*3.6f);Pose();yield return null;}
  then();yield return null;yield return null;
  while(shut>0){shut=Mathf.Max(0,shut-Mathf.Min(.05f,Time.unscaledDeltaTime)*2.4f);Pose();if(shut<.35f)moving=false;yield return null;}
  moving=false;
 }
 // Takes the night title away early, when a pop-up or the notebook opens over it.
 public static void Hush(){if(only)only.card.gameObject.SetActive(false);}
 public static void Announce(string night,string name){var c=Get();c.StartCoroutine(c.Show(night,name));}
 IEnumerator Show(string night,string name){
  while(shut>.3f)yield return null;
  big.text=night;small.text=name;card.gameObject.SetActive(true);
  for(float t=0;t<2.5f;t+=Mathf.Min(.05f,Time.unscaledDeltaTime)){
   Pose();cardFade.alpha=Mathf.Clamp01(t*3)*Mathf.Clamp01((2.5f-t)*2);
   card.localScale=Vector3.one*(.86f+.14f*Mathf.SmoothStep(0,1,t*2)+.03f*t);yield return null;
  }
  card.gameObject.SetActive(false);
 }
}
