using UnityEngine;
using UnityEngine.EventSystems;
public class ThumbPad:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler{
 public RectTransform cap;
 public Vector2 value,turn;
 int owner=int.MinValue;
 // How far one pixel of swiping turns the view. Based on the long side, so it feels the same held either way.
 public static float Degrees=>190f/Mathf.Max(Screen.width,Screen.height);
 public void OnPointerDown(PointerEventData p){if(owner!=int.MinValue)return;owner=p.pointerId;if(cap)OnDrag(p);}
 public void OnDrag(PointerEventData p){
  if(owner!=p.pointerId)return;
  if(!cap){turn+=p.delta*Degrees;return;}
  RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform,p.position,p.pressEventCamera,out var local);
  float reach=((RectTransform)transform).rect.width*.36f;value=Vector2.ClampMagnitude(local/reach,1);cap.anchoredPosition=value*reach*.92f;
 }
 public void OnPointerUp(PointerEventData p){if(owner==p.pointerId)Release();}
 void OnDisable(){Release();}
 void Release(){owner=int.MinValue;value=turn=Vector2.zero;if(cap)cap.anchoredPosition=Vector2.zero;}
}
