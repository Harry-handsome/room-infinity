using System;
using System.Collections.Generic;
using System.Linq;

public enum Rel { LeftOf, NextTo, RightAfter, NotEdge, Middle }

// One sentence about the desk. A and B are item ids, slots count from the left.
public struct Relation {
 public Rel Kind;
 public int A,B;
 public Relation(Rel kind,int a,int b=-1){Kind=kind;A=a;B=b;}
 public bool Holds(int[] order){
  int a=Array.IndexOf(order,A),b=B<0?-1:Array.IndexOf(order,B),n=order.Length;
  switch(Kind){
   case Rel.LeftOf:return a<b;
   case Rel.NextTo:return Math.Abs(a-b)==1;
   case Rel.RightAfter:return b==a+1;
   case Rel.NotEdge:return a>0&&a<n-1;
   default:return a*2==n-1;
  }
 }
 public string Say(string[] names){
  string a=names[A],b=B<0?"":names[B];
  switch(Kind){
   case Rel.LeftOf:return b+"在"+a+"的右邊";
   case Rel.NextTo:return a+"緊鄰著"+b;
   case Rel.RightAfter:return a+"的右手邊就是"+b;
   case Rel.NotEdge:return a+"不在最旁邊";
   default:return a+"在正中央";
  }
 }
}

public static class Riddles {
 public static readonly string[] Items={"書","鑰匙","杯","燈","相框"};
 public static readonly string[] Places={"掛鐘下方","左邊書櫃的側面","收音機上","右側的櫃門上","地毯的邊緣","門框上方"};
 public static readonly string[] Veiled={"時間的腳底下","書脊沉睡的那一側","會說謊的聲音身上","從不打開的櫃門","腳下花紋的盡頭","離開之前，抬頭"};
 static readonly Dictionary<int,int[][]> cache=new Dictionary<int,int[][]>();
 static int[][] Orders(int n){
  if(cache.TryGetValue(n,out var all))return all;
  IEnumerable<int[]> Grow(int[] head)=>head.Length==n?new[]{head}:Enumerable.Range(0,n).Where(x=>!head.Contains(x)).SelectMany(x=>Grow(head.Concat(new[]{x}).ToArray()));
  return cache[n]=Grow(new int[0]).ToArray();
 }
 public static int Solutions(int n,IEnumerable<Relation> rules){
  var list=rules.ToArray();
  return Orders(n).Count(o=>list.All(r=>r.Holds(o)));
 }
 // Returns two pages. Together they allow only the goal, and no sentence is redundant,
 // so either page alone always leaves more than one possible desk.
 public static Relation[][] Make(Random rng,int[] goal){
  int n=goal.Length;
  var pool=new List<Relation>();
  for(int a=0;a<n;a++){
   pool.Add(new Relation(Rel.NotEdge,a));pool.Add(new Relation(Rel.Middle,a));
   for(int b=0;b<n;b++)if(a!=b){
    pool.Add(new Relation(Rel.LeftOf,a,b));pool.Add(new Relation(Rel.RightAfter,a,b));
    if(a<b)pool.Add(new Relation(Rel.NextTo,a,b));
   }
  }
  pool=pool.Where(r=>r.Holds(goal)).ToList();
  List<Relation> best=null;
  int limit=n==3?3:n==4?4:5;
  for(int attempt=0;attempt<60;attempt++){
   var mix=pool.OrderBy(_=>rng.Next()).ToList();
   var kept=new List<Relation>();int left=Solutions(n,kept);
   foreach(var r in mix){
    int now=Solutions(n,kept.Append(r));
    if(now<left){kept.Add(r);left=now;}
    if(left==1)break;
   }
   for(int i=kept.Count-1;i>=0;i--){
    var fewer=kept.Where((_,j)=>j!=i).ToList();
    if(Solutions(n,fewer)==1)kept=fewer;
   }
   if(best==null||kept.Count<best.Count)best=kept;
   if(kept.Count<=limit){best=kept;break;}
  }
  int half=(best.Count+1)/2;
  return new[]{best.Take(half).ToArray(),best.Skip(half).ToArray()};
 }
}
