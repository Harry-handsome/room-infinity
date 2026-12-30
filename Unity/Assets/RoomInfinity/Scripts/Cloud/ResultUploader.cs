using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
[System.Serializable] public class GoogleFormConfig {
 public string formResponseUrl="",entryPlayerName="",entryDifficulty="",entryAttemptCount="",entryElapsedSeconds="";
 public string[] Keys=>new[]{entryPlayerName,entryDifficulty,entryAttemptCount,entryElapsedSeconds};
 public bool Valid=>Regex.IsMatch(formResponseUrl??"","^https://docs[.]google[.]com/forms/d/(e/)?[A-Za-z0-9_-]+/formResponse$")&&Keys.Distinct().Count()==4&&Keys.All(x=>Regex.IsMatch(x??"","^entry[.][0-9]+$"));
}
public class ResultUploader:MonoBehaviour {
 [System.Serializable] public class Record {public RunResult result; public string status;}
 [System.Serializable] class History {public List<Record> list=new List<Record>();}
 History history;
 GoogleFormConfig cfg;
 const string Key="room.history.v1";
 public List<Record> Pending=>history.list.Where(x=>x.status!="已送出，請核對回覆表").ToList();
 public Record StartResult(RunResult r,GoogleFormConfig c){
  cfg=c; history=JsonUtility.FromJson<History>(PlayerPrefs.GetString(Key,"{}"))??new History();
  foreach(var old in history.list)if(old.status=="傳送中")old.status="提交狀態未確認";
  var item=history.list.Find(x=>x.result.id==r.id);
  if(item!=null)return item;
  item=new Record{result=r,status="雲端尚未配置"};history.list.Add(item);Save();
  if(cfg.Valid)Retry(item);return item;
 }
 void Save(){PlayerPrefs.SetString(Key,JsonUtility.ToJson(history));PlayerPrefs.Save();}
 public void Retry(Record x){
  if(!cfg.Valid||!Pending.Contains(x)||x.status=="傳送中")return;
  StartCoroutine(Send(x));
 }
 IEnumerator Send(Record x){
  x.status="傳送中";Save();
  var r=x.result;var values=new[]{r.player,r.difficulty,r.attempts.ToString(),r.seconds.ToString()};
  var form=new WWWForm();
  for(int i=0;i<4;i++)form.AddField(cfg.Keys[i],values[i],System.Text.Encoding.UTF8);
  using(var req=UnityWebRequest.Post(cfg.formResponseUrl,form)){
   req.timeout=12;req.redirectLimit=0;
   yield return req.SendWebRequest();
   x.status=req.result==UnityWebRequest.Result.Success&&req.responseCode==200?"已送出，請核對回覆表":"提交狀態未確認，請先核對回覆表";Save();
  }
 }
}
