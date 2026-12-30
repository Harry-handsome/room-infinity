using System;
using System.Collections.Generic;
using System.Linq;
class Checks {
 static int count;
 static void Assert(bool x,string what){count++;if(!x)throw new Exception("FAILED "+what);}
 static RunState At(Difficulty d,int seed,DreamPhase p){var r=PuzzleGenerator.Generate(d,seed);r.Phase=p;return r;}
 static void Seeds(){
  int most=0;
  for(int d=0;d<3;d++)for(int i=0;i<1000;i++){
   var x=PuzzleGenerator.Generate((Difficulty)d,i);int n=3+d,k=4+d;string id=d+"/"+i;
   Assert(x.Config.N==n&&x.Config.K==k&&x.Phase==DreamPhase.Clock,"config "+id);
   Assert(x.Hour!=x.Target&&x.Minute!=x.MinuteTarget&&x.Lead>0&&(x.Target+x.Lead)%12==x.MinuteTarget,"clock "+id);
   var all=x.Rules[0].Concat(x.Rules[1]).ToArray();most=Math.Max(most,all.Length);
   Assert(all.All(r=>r.Holds(x.Goal))&&Riddles.Solutions(n,all)==1,"one desk "+id);
   Assert(x.Rules.All(p=>p.Length>0&&Riddles.Solutions(n,p)>1),"single page "+id);
   Assert(x.Wrong>0&&x.Order.Distinct().Count()==n,"order "+id);
   Assert(x.Spots.Distinct().Count()==k&&x.Spots.All(v=>v>=0&&v<k)&&x.Spots[x.SpotOf(0)]==x.Anchors[0]&&x.Spots[x.SpotOf(1)]==x.Anchors[1]&&x.SpotOf(0)!=x.SpotOf(1),"symbols "+id);
   Assert(x.Dial[0]!=x.Anchors[0]&&x.Dial[1]!=x.Anchors[1],"dials start wrong "+id);
   var y=PuzzleGenerator.Generate((Difficulty)d,i);
   Assert(y.Order.SequenceEqual(x.Order)&&y.Spots.SequenceEqual(x.Spots)&&y.Rules[0].SequenceEqual(x.Rules[0])&&y.HourPosition==x.HourPosition,"same seed "+id);
  }
  Assert(most<=6,"sentences fit the page, most "+most);
  Console.WriteLine("SEEDS PASS 3000, longest riddle "+most);
 }
 static void Haunting(){
  foreach(var (d,span) in new[]{(Difficulty.Normal,150.0),(Difficulty.Hard,100.0)}){
   var r=PuzzleGenerator.Generate(d,5);double t=0;while(!r.Seized){r.Creep(.05);t+=.05;Assert(t<200,"haunt ends");}
   Assert(Math.Abs(t-span)<.2,"span "+t);
  }
  var e=PuzzleGenerator.Generate(Difficulty.Easy,5);e.Creep(9999);Assert(e.Haunt==0&&e.Oil==3,"easy has no clock");
  e.HourPosition=e.Target+3;e.StopHand();Assert(Math.Abs(e.Haunt-.1)<1e-9,"missed hand");
  var a=At(Difficulty.Hard,8,DreamPhase.Arrangement);a.Submit();Assert(Math.Abs(a.Haunt-.25)<1e-9&&a.Attempts==1,"wrong desk");
  a.Haunt=.9;Assert(a.Relight()&&Math.Abs(a.Haunt-.3)<1e-9&&a.Oil==1&&a.Relight()&&a.Haunt==0,"oil");
  Assert(!a.Relight()&&a.Oil==0,"nothing to relight");a.Haunt=.5;Assert(!a.Relight(),"no oil");
  a.Clues=63;var goal=a.Goal.ToArray();a.Submit();a.Submit();Assert(a.Seized&&!a.Submit(),"seized blocks input");
  int tries=a.Attempts;a.Shaken();
  Assert(!a.Seized&&a.Haunt==0&&a.Oil==2&&a.Attempts==tries+1&&a.HasClue&&a.Goal.SequenceEqual(goal)&&a.Wrong>0,"caught keeps clues");
  a.Shaken();Assert(a.Attempts==tries+1,"caught once");
  a.Haunt=.999;a.Order=a.Goal.ToArray();Assert(a.Submit()&&a.Open,"solved first");a.Creep(99);Assert(!a.Seized,"open door is safe");
  Assert(!a.Relight()&&a.Leave()&&a.Haunt==0&&a.Oil==2,"next night is fresh");
  var c=At(Difficulty.Normal,9,DreamPhase.Clock);c.HourPosition=c.Target;c.StopHand();Assert(c.HourSet,"hour");c.Haunt=1;c.Shaken();
  Assert(!c.HourSet&&!c.MinuteSet&&(int)c.HourPosition!=c.Target,"both hands reset");
  var l=At(Difficulty.Hard,9,DreamPhase.ExitCode);l.Dial=l.Anchors.ToArray();l.Haunt=1;l.Shaken();Assert(l.Dial[0]!=l.Anchors[0]&&l.Dial[1]!=l.Anchors[1],"dials reset");
  Console.WriteLine("HAUNT PASS");
 }
 static void Flow(){
  Assert(!GameSession.Identify(" ")&&!GameSession.Identify(new string('a',21))&&GameSession.Identify(" Dreamer01 "),"name");
  GameSession.Begin(Difficulty.Normal,42);var r=GameSession.Run;
  Assert(!r.Leave(),"locked");r.HourPosition=r.Target+.12;Assert(r.StopHand()&&r.HourSet&&!r.Open&&r.Attempts==0,"hour");
  r.Tick(.6);r.MinutePosition=r.MinuteTarget;Assert(r.StopHand()&&r.Open&&!r.Submit()&&r.Leave()&&!r.Leave(),"clock");r.Busy=false;
  r.Select(0);r.Select(0);Assert(r.Selected==-1,"unselect");
  for(int i=0;i<r.Config.N;i++){int j=Array.IndexOf(r.Order,r.Goal[i]);if(i!=j){r.Select(i);r.Select(j);}}
  Assert(r.Submit()&&r.Leave(),"desk");r.Busy=false;Assert(!r.Submit(),"wrong dial");
  for(int i=0;i<2;i++)while(r.Dial[i]!=r.Anchors[i])r.Spin(i,i==0?1:-1);
  Assert(r.Submit()&&r.Leave(),"door");int tries=r.Attempts;r.RetryChase();Assert(r.Attempts==tries+1,"cloud retry counts");
  GameSession.Finish(1);Assert(!GameSession.Result.HasValue,"not yet");r.Escape();GameSession.Finish(62);GameSession.Finish(80);
  Assert(GameSession.Result.Value.seconds==62&&r.Layers==3&&GameSession.Result.Value.attempts==r.Attempts,"result");
  GameSession.Begin(Difficulty.Hard);Assert(GameSession.Run.Attempts==0&&GameSession.Run.Name=="Dreamer01"&&!GameSession.Result.HasValue,"restart");
  Console.WriteLine("FLOW PASS");
 }
 static List<int> Route(CloudRun c,bool quick){
  var way=new List<int>();
  for(int i=0;i<c.Puffs.Length;i++)if(c.Puffs[i].Shared||c.Puffs[i].Brittle==quick)way.Add(i);
  return way.OrderBy(i=>c.Puffs[i].Z).ToList();
 }
 // Runs to each next cloud and jumps near the edge, like a competent player. Returns arrival times.
 static float[] Runner(int seed,int level,bool quick,int fps,out CloudRun c,float idle=0,params int[] trips){
  c=new CloudRun(seed,level);var way=Route(c,quick);var marks=new List<float>();
  float dt=1f/fps;int at=0;var trip=new HashSet<int>(trips);falls=0;
  while(!c.Caught&&!c.Escaped&&c.Age<60){
   if(c.Age<idle){c.Step(dt,0,0,false);continue;}
   if(c.Grounded){at=way.IndexOf(c.Standing);if(at<0)at=0;}
   int go=Math.Min(at+1,way.Count-1);var a=c.Puffs[way[at]];var b=c.Puffs[way[go]];
   var f=c.Puffs[way[Math.Min(go+1,way.Count-1)]];float ox=f.X-b.X,oz=f.Z-b.Z,ol=Math.Max(.01f,(float)Math.Sqrt(ox*ox+oz*oz));
   float dx=b.X+ox/ol*.55f-c.X,dz=b.Z+oz/ol*.55f-c.Z,len=(float)Math.Sqrt(dx*dx+dz*dz);
   float v=len<.12f?0:CloudRun.Pace;
   bool edge=c.Grounded&&at!=go&&(Math.Abs(c.X-a.X)>.8f||Math.Abs(c.Z-a.Z)>.72f);
   if(edge&&trip.Contains(at))edge=false;
   c.Step(dt,len>0?dx/len*v:0,len>0?dz/len*v:0,edge);
   if(c.Slipped){falls++;trip.Remove(at);}
   if(c.Grounded&&c.Puffs[c.Standing].Shared&&(marks.Count==0||c.Standing!=last)){marks.Add(c.Age);last=c.Standing;}
  }
  return marks.ToArray();
 }
 static int last,falls;
 static void Clouds(){
  foreach(int fps in new[]{15,30,60,144})for(int d=0;d<3;d++)for(int seed=0;seed<8;seed++)foreach(bool quick in new[]{true,false}){
   var m=Runner(seed,d,quick,fps,out var c);
   Assert(c.Escaped,$"escape level {d} quick {quick} fps {fps} seed {seed} z {c.Z:0.0} gap {c.Gap:0.0}");
   if(fps==60&&seed==0)Console.WriteLine($"  level {d} {(quick?"short":"long ")} {c.Age:0.0}s gap at gate {c.Gap:0.0}m");
  }
  for(int seed=0;seed<8;seed++){
   var s=Runner(seed,0,true,60,out _);var l=Runner(seed,0,false,60,out _);
   for(int p=0;p<3;p++){float extra=(l[p*2+1]-l[p*2])-(s[p*2+1]-s[p*2]);Assert(extra>=.7f&&extra<=1.5f,"detour cost "+extra);if(seed==0)Console.WriteLine($"  part {p} detour +{extra:0.00}s");}
  }
  for(int d=0;d<3;d++){var c=new CloudRun(1,d);while(!c.Caught&&c.Age<30)c.Step(1/60f,0,0,false);Assert(c.Caught&&c.Age<6,"standing still "+c.Age);Console.WriteLine($"  still level {d} caught {c.Age:0.0}s");}
  Runner(3,0,false,60,out var late,2.5f);Assert(late.Escaped,"easy survives hesitation");
  Runner(3,0,false,60,out var clumsy,0,4,12);Assert(clumsy.Escaped&&falls==2,"easy survives two falls, had "+falls+" z "+clumsy.Z);Console.WriteLine($"  easy with two falls escapes, gap {clumsy.Gap:0.0}m");
  Runner(3,2,false,60,out var harsh,0,3,4,8,9);Assert(harsh.Caught,"hard punishes repeated falls");
  var b=new CloudRun(4,0);int first=Array.FindIndex(b.Puffs,p=>p.Brittle);b.X=b.Puffs[first].X;b.Z=b.Puffs[first].Z;b.Y=b.Puffs[first].Y+.05f;b.Gap=50;b.Grounded=false;
  float stood=0;while(!b.Gone(first)&&stood<3){b.Step(1/60f,0,0,false);stood+=1/60f;}
  Assert(stood>.7f&&stood<.85f,"crumbles after "+stood);
  bool slipped=false;for(int i=0;i<120&&!slipped;i++){b.Step(1/60f,0,0,false);slipped=b.Slipped;}
  Assert(slipped&&b.Landed==0&&b.Standing==0&&!b.Gone(first)&&b.Worn[first]<0,"falls back and mends");
  b.Restart();Assert(b.Gap==CloudRun.Head&&b.Age==0&&b.Worn.All(w=>w<0),"clean restart");
  Console.WriteLine("CLOUDS PASS");
 }
 static void Main(){Seeds();Haunting();Flow();Clouds();Console.WriteLine("ALL PASS "+count+" assertions");}
}
