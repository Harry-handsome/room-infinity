using System;
using System.Collections.Generic;

// The whole final chase without any rendering, so route, jumps and pursuit can be tested headless.
public sealed class CloudRun {
 public struct Puff {
  public float X,Y,Z;
  public bool Brittle;
  public int Part; // 0 to 2, which third of the road it belongs to
  public bool Shared; // on both routes
 }
 public const float Pace=4.9f,Lift=6.45f,Fall=18,HalfZ=1.27f,HalfX=1.46f,CrumbleAfter=.7f,Head=6.5f,Wait=2,Grab=.88f;
 const float Third=17,Bridge=3.4f;
 public readonly Puff[] Puffs;
 public readonly int[] ShortSide=new int[3]; // -1 left, 1 right
 public readonly float[] Worn; // seconds since a brittle cloud was stepped on, below zero while whole
 public readonly int Level;
 public float X,Y,Z,Vy,Gap,Age;
 public int Landed,Standing;
 public bool Grounded,Caught,Escaped;
 public bool Jumped,Touched,Broke,Slipped; // events of the last Step
 float sinceGround,wish;
 public float End=>Puffs[Puffs.Length-1].Z;
 public static float Height(float z)=>z*.088f+.09f*(float)Math.Sin(z*.62f);
 public CloudRun(int seed,int level){
  Level=level;
  var rng=new Random(seed);var list=new List<Puff>();
  void Add(float x,float z,int part,bool brittle,bool shared)=>list.Add(new Puff{X=x,Y=Height(z),Z=z,Brittle=brittle,Part=part,Shared=shared});
  float[] sx={1.35f,1.6f,1.35f},sz={4.25f,8.5f,12.75f};
  float[] lx={2.7f,5.1f,5.1f,2.7f},lz={2.75f,6.6f,10.4f,14.25f};
  for(int p=0;p<3;p++){
   float at=p*(Third+Bridge);
   int side=ShortSide[p]=rng.Next(2)*2-1;
   Add(0,at,p,false,true);
   for(int i=0;i<lx.Length;i++)Add(-side*lx[i],at+lz[i],p,false,false);
   for(int i=0;i<3;i++)Add(side*sx[i],at+sz[i],p,true,false);
   Add(0,at+Third,p,false,true);
  }
  Add(0,3*(Third+Bridge),2,false,true);
  Puffs=list.ToArray();Worn=new float[Puffs.Length];
  Restart();
 }
 public void Restart(){
  X=Z=Vy=Age=0;Y=Puffs[0].Y;Gap=Head;Landed=Standing=0;Grounded=true;Caught=Escaped=false;sinceGround=0;wish=-1;Mend();
 }
 void Mend(){for(int i=0;i<Worn.Length;i++)Worn[i]=-1;}
 public bool Gone(int i)=>Worn[i]>=CrumbleAfter;
 public int Part=>Math.Min(2,(int)(Math.Max(0,Z)/(Third+Bridge)));
 // Faster on every third of the road, but never as fast as a clean run.
 public float Hunter=>3.2f+.4f*Level+.3f*Part;
 public void Step(float dt,float vx,float vz,bool jump){
  Jumped=Touched=Broke=Slipped=false;
  if(jump)wish=.12f;
  float speed=(float)Math.Sqrt(vx*vx+vz*vz);
  if(speed>Pace){vx*=Pace/speed;vz*=Pace/speed;}
  int slices=Math.Max(1,(int)Math.Ceiling(dt*120-.001f));
  for(int i=0;i<slices&&!Caught&&!Escaped;i++)Slice(dt/slices,vx,vz);
 }
 void Slice(float dt,float vx,float vz){
  Age+=dt;wish-=dt;
  for(int i=0;i<Worn.Length;i++)if(Worn[i]>=0){
   bool whole=!Gone(i);Worn[i]+=dt;
   if(whole&&Gone(i))Broke=true;
  }
  sinceGround=Grounded?0:sinceGround+dt;
  if(wish>0&&Vy<=0&&sinceGround<.09f){Vy=Lift;Grounded=false;sinceGround=1;wish=-1;Jumped=true;}
  float oldZ=Z,before=Y;bool airborne=!Grounded;
  X+=vx*dt;Z=Math.Max(-1.1f,Z+vz*dt);
  Vy-=Fall*dt;Y+=Vy*dt;Grounded=false;
  for(int i=0;i<Puffs.Length;i++){
   var p=Puffs[i];
   if(Gone(i)||Vy>0||before<p.Y-.001f||Y>p.Y||Math.Abs(Z-p.Z)>=HalfZ||Math.Abs(X-p.X)>=HalfX)continue;
   Y=p.Y;Vy=0;Grounded=true;Standing=i;
   if(p.Brittle){if(Worn[i]<0)Worn[i]=0;}else Landed=i;
   break;
  }
  if(Grounded&&airborne)Touched=true;
  if(Y<Puffs[Landed].Y-2.1f){
   var p=Puffs[Landed];X=p.X;Y=p.Y;Z=p.Z;Vy=0;Grounded=true;Standing=Landed;Slipped=true;Mend();
  }
  Gap+=Z-oldZ-(Age>Wait?Hunter:0)*dt;
  if(Gap<Grab)Caught=true;
  else if(Grounded&&Standing==Puffs.Length-1&&Z>=End-.35f)Escaped=true;
 }
}
