using UnityEngine;
using System.Collections.Generic;
public static class Foley {
 static AudioSource output;
 static float next;
 static readonly Dictionary<string,AudioClip> cache=new Dictionary<string,AudioClip>();
 public static void Play(string id,float gain=.52f){
  if(!output){
   var go=new GameObject("Room effects");Object.DontDestroyOnLoad(go);
   output=go.AddComponent<AudioSource>();output.playOnAwake=false;
  }
  if(!cache.TryGetValue(id,out var clip)||!clip){
   clip=Resources.Load<AudioClip>("Foley/"+id);
   if(!clip){Debug.LogWarning("Missing sound "+id);return;}
   cache[id]=clip;
  }
  output.PlayOneShot(clip,gain);
 }
 public static void Stride(string id,float interval){
  if(Time.unscaledTime<next)return;
  Play(id,.31f);next=Time.unscaledTime+interval;
 }
}

