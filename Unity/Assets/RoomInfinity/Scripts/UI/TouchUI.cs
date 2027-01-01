using UnityEngine;
using System.Text.RegularExpressions;
using static GameSession;

// Everything the interface does differently on a phone.
public partial class DreamUI {
 TouchDeck deck;
 // Height of the page in layout units. Menus are always one page of the standard size. The title and the rooms use all of a taller phone.
 float Tall=>scene=="Main"||scene=="Game"||scene=="Basement"?Stage.Area.height/Stage.Unit:Stage.High;
 float Unit=>Stage.Unit;
 // Picks the place or size for the upright phone page or for the wide computer page.
 static float By(float upright,float wide)=>Stage.Upright?upright:wide;
 static int By(int upright,int wide)=>Stage.Upright?upright:wide;
 // Keeps the distance to the nearest screen edge on taller screens.
 float Edge(float y){float more=(Tall-Stage.High)/2;return y>300?y+more:y<-300?y-more:y;}
 // Removes key names from texts.
 static string Plain(string s)=>!Keys.Touch?s:Regex.Replace(s,@"\[ (?:F|E|1|2|Enter) \]\s*|\s{2}[NHQ]$|^F\s{2,}","").TrimEnd();
 static readonly string[] TouchTips={
  "左側搖桿移動，右側滑動轉頭。拿鑰匙和螺絲起子，把椅子拖到風口下。",
  "照片只剩短針。殘頁會告訴你長針多走了幾格。看準時機停針。",
  "殘頁只寫物品之間的關係。推出順序，點兩件物品交換。",
  "符號藏在房間各處。依殘頁找到兩個，左放時間，右放位置。",
  "兩張殘頁合起來只有一個答案。按「筆記」翻閱。",
  "燈光變暗，代表它靠近了。走近書桌按「點燈」，燈油有限。",
  "裂開的雲是捷徑，踩上去很快就會崩落。遠路較慢但安全。",
  "難度、嘗試次數和時間都會記錄。"};
 void Deck(){
  if(!Keys.Touch||scene!="Game"&&scene!="Basement")return;
  if(!deck)deck=TouchDeck.Create(titleFont);
  if(loading||modal||Curtain.Busy){deck.Show(false,KeyCode.None,"",KeyCode.None,"");return;}
  if(scene=="Basement"){
   bool act=marker.gameObject.activeSelf||stage==Prologue.Hatch;
   deck.Show(stage==Prologue.Cage||stage==Prologue.Cellar||stage==Prologue.Duct,KeyCode.F,act?"互動":"",KeyCode.None,"");return;
  }
  if(chase){
   bool run=hunt.mode==Hunt.Mode.Stairs&&!ending;
   deck.Show(run,KeyCode.Space,run?"跳":"",KeyCode.R,run?"回頭":"");return;
  }
  bool explore=hunt&&!ending&&!moving&&!leaving&&!notes&&!study.detail&&study.AtRest&&!Run.Busy&&hunt.mode==Hunt.Mode.Room;
  bool lamp=explore&&hunt.AtLamp&&Run.Editable&&Run.Haunt>.05&&Run.Oil>0;
  deck.Show(explore,KeyCode.F,explore&&shown>=0?"互動":"",KeyCode.E,lamp?"點燈":"");
 }
 // The Android back button.
 void Back(){
  if(!Keys.Touch||loading||!Input.GetKeyDown(KeyCode.Escape))return;
  if(scene=="Main"){Application.Quit();return;}
  if(scene=="Basement"||chase)return;
  if(scene!="Game"){if(modal)ClosePopup();else Home();return;}
  if(notes){notes=false;ClosePopup();Draw();}
  else if(leaving){leaving=false;Draw();}
  else if(!moving&&!Run.Busy){leaving=true;Draw();}
 }
}
