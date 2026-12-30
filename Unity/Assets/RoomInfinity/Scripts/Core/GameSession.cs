using System;
using System.Linq;

public enum Difficulty { Easy, Normal, Hard }
public enum DreamPhase { Clock=1, Arrangement, ExitCode, Finished }
public class DifficultyConfig {
 public int N,K;
 public DifficultyConfig(Difficulty d){ N=3+(int)d; K=N+1; }
}
public class RunState {
 public string Id=Guid.NewGuid().ToString("N"), Name;
 public Difficulty Level;
 public DifficultyConfig Config;
 public DreamPhase Phase=DreamPhase.Clock;
 public int Seed, Attempts, Layers, Hour, Target, Selected=-1;
 public int[] Order, Goal, Anchors, Dial;
 public bool Open, Busy;
 public int Clues;
 public int Pages=>(Clues>>(2*((int)Phase-1)))&3;
 public bool HasClue=>Pages==3;
 public void Discover(int page){if(Editable&&page>=0&&page<2)Clues|=1<<(2*((int)Phase-1)+page);}
 public bool Escaped;
 public void Escape(){if(Phase==DreamPhase.Finished&&Layers==3)Escaped=true;}
 public int Wrong => Order.Where((x,i)=>x!=Goal[i]).Count();
 public bool Editable => !Open && !Busy && Phase!=DreamPhase.Finished;
 // Angles in dial divisions, clockwise from twelve. A click samples the displayed frame.
 public int MinuteTarget, Minute;
 public double HourPosition, MinutePosition;
 public bool HourSet, MinuteSet;
 public double Hold;
 // The desk sentences by page, and which symbol glows at each place in the room.
 public Relation[][] Rules;
 public int[] Spots;
 public int Lead=>(MinuteTarget-Target+12)%12;
 public bool PhotoFlipped=>Level==Difficulty.Hard;
 public int SpotOf(int anchor)=>Array.IndexOf(Spots,Anchors[anchor]);
 // How close the nightmare is, 0 to 1. Easy only advances on mistakes.
 public double Haunt;
 public int Oil;
 public int OilMax=>Level==Difficulty.Easy?3:2;
 public bool Seized=>Haunt>=1&&Editable;
 public void Creep(double seconds){
  if(Editable&&Level!=Difficulty.Easy)Dread(seconds/(Level==Difficulty.Normal?150:100));
 }
 void Dread(double amount){Haunt=Math.Min(1,Haunt+amount);if(Haunt>.99999)Haunt=1;}
 public bool Relight(){
  if(!Editable||Seized||Oil<1||Haunt<=0)return false;
  Oil--;Haunt=Math.Max(0,Haunt-.6);return true;
 }
 void Calm(){Haunt=0;Oil=OilMax;}
 // Caught in the study: clues and answers stay, only the current mechanism is scrambled.
 public void Shaken(){
  if(!Seized)return;
  Attempts++;Calm();Hold=0;Selected=-1;
  PuzzleGenerator.Scramble(this,new Random(unchecked(Seed*31+Attempts*7919)));
 }
 public void RetryChase(){if(Phase==DreamPhase.Finished&&!Escaped)Attempts++;}
 public void Tick(double seconds){
  if(!Editable || Phase!=DreamPhase.Clock)return;
  if(Hold>0){Hold=Math.Max(0,Hold-seconds);return;}
  double speed=1.18+.23*(int)Level;
  if(!HourSet)HourPosition=(HourPosition+seconds*speed)%12;
  if(!MinuteSet)MinutePosition=(MinutePosition+seconds*speed*1.42)%12;
 }
 public bool StopHand(){
  if(!Editable||Seized||Phase!=DreamPhase.Clock||Hold>0)return false;
  bool first=!HourSet;
  int slot=(int)Math.Floor((first?HourPosition:MinutePosition)+.5)%12;
  if(first){Hour=slot;HourPosition=slot;HourSet=slot==Target;}
  else{Minute=slot;MinutePosition=slot;MinuteSet=slot==MinuteTarget;}
  Hold=.46;
  if(first&&HourSet)return true;
  if(!MinuteSet){Attempts++;Dread(.1);return false;}
  return Submit();
 }
 public void Select(int i){
  if(!Editable || Phase!=DreamPhase.Arrangement)return;
  if(Selected<0){Selected=i;return;}
  int x=Order[i]; Order[i]=Order[Selected]; Order[Selected]=x; Selected=-1;
 }
 public void Spin(int i,int n){if(Editable && Phase==DreamPhase.ExitCode) Dial[i]=(Dial[i]+Config.K+n)%Config.K;}
 public bool Submit(){
  if(!Editable || Seized || (Phase==DreamPhase.Clock && !(HourSet&&MinuteSet)))return false;
  Attempts++;
  Open=Phase==DreamPhase.Clock? Hour==Target && Minute==MinuteTarget : Phase==DreamPhase.Arrangement? Wrong==0 : Dial.SequenceEqual(Anchors);
  if(Open){Layers++;Selected=-1;}else Dread(.25);
  return Open;
 }
 public bool Leave(){
  if(!Open || Busy)return false;
  Busy=true; Open=false; Phase++; Calm(); return true;
 }
}
public static class PuzzleGenerator {
 static int[] Shuffle(Random rng,int n){
  var a=Enumerable.Range(0,n).ToArray();
  for(int i=n-1;i>0;i--){int j=rng.Next(i+1),x=a[i];a[i]=a[j];a[j]=x;}
  return a;
 }
 // Starts the current phase away from its answer.
 public static void Scramble(RunState r,Random rng){
  int n=r.Config.N,k=r.Config.K;
  if(r.Phase==DreamPhase.Clock){
   r.HourSet=r.MinuteSet=false;
   r.HourPosition=r.Hour=(r.Target+rng.Next(1,12))%12;
   r.MinutePosition=r.Minute=(r.MinuteTarget+rng.Next(1,12))%12;
  }else if(r.Phase==DreamPhase.Arrangement){
   r.Order=Shuffle(rng,n);
   if(r.Wrong==0){int x=r.Order[0];r.Order[0]=r.Order[1];r.Order[1]=x;}
  }else if(r.Phase==DreamPhase.ExitCode)r.Dial=r.Anchors.Select(a=>(a+rng.Next(1,k))%k).ToArray();
 }
 public static RunState Generate(Difficulty d,int seed){
  var c=new DifficultyConfig(d);
  var rng=new Random(seed);
  int t=rng.Next(12);
  var r=new RunState{Level=d,Config=c,Seed=seed,Anchors=Shuffle(rng,c.K).Take(2).ToArray(),Target=t,Goal=Shuffle(rng,c.N),Spots=Shuffle(rng,c.K)};
  r.MinuteTarget=(t+rng.Next(1,12))%12;
  r.Rules=Riddles.Make(rng,r.Goal);
  for(int p=3;p>0;p--){r.Phase=(DreamPhase)p;Scramble(r,rng);}
  r.Oil=r.OilMax;
  return r;
 }
}
[Serializable] public struct RunResult {
 public string id,player,difficulty;
 public int attempts,seconds;
}
public static class GameSession {
 public static string Name="";
 public static RunState Run;
 public static RunResult? Result {get;private set;}
 public static bool Identify(string s){
  s=(s??"").Trim(); if(s.Length<1||s.Length>20)return false;
  Name=s;return true;
 }
 public static void Clear(){Run=null;Result=null;}
 public static void Begin(Difficulty d,int? seed=null){
  Clear();Run=PuzzleGenerator.Generate(d,seed??Guid.NewGuid().GetHashCode()); Run.Name=Name;
 }
 public static void Finish(int seconds){
  if(Run==null||!Run.Escaped||Run.Phase!=DreamPhase.Finished||Result.HasValue)return;
  Result=new RunResult{id=Run.Id,player=Run.Name,difficulty=Run.Level.ToString(),attempts=Run.Attempts,seconds=Math.Max(0,seconds)};
 }
}
