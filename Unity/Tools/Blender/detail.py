"""Build shared 28-byte vertex meshes from the original Blender export. Python 3."""
from math import *
from pathlib import Path
import struct
root=Path(__file__).resolve().parent
models={}
with (root/'BaseStudy.bin').open('rb') as f:
 while k:=f.read(1):
  name=f.read(k[0]).decode();n,i=struct.unpack('<II',f.read(8))
  models[name]=(bytearray(f.read(n*28)),bytearray(f.read(i*4)))
def group(key):
 global v,idx
 v,idx=models.setdefault(key,(bytearray(),bytearray()))
def vert(p,n,c,a=0):
 v.extend(struct.pack('<6f4B',*p,*n,c>>16,c>>8&255,c&255,a))
def grid(nx,ny,fn):
 off=len(v)//28
 for i in range(nx+1):
  for j in range(ny+1):
   fn(i/nx,j/ny)
   if i*j:
    k=off+i*(ny+1)+j
    idx.extend(struct.pack('<6I',k-ny-2,k-1,k,k,k-ny-1,k-ny-2))
def rot(x,y,r):return x*cos(r)-y*sin(r),x*sin(r)+y*cos(r)
def ball(x,y,z,w,h,d,c,a=0,r=0,q=12):
 def pt(u,t):
  b=pi*t;phi=tau*u
  l,m,n=cos(phi)*sin(b),cos(b),sin(phi)*sin(b)
  xx,yy=rot(l*w,m*h,r);nx,ny=rot(l/w,m/h,r);nz=n/d
  norm=hypot(nx,ny,nz)
  vert((x+xx,y+yy,z+n*d),(nx/norm,ny/norm,nz/norm),c,a)
 grid(q,q//2,pt)
def torus(x,y,z,R,r,c,a=0,flat=False,N=40):
 def pt(u,t):
  s=sin(t*tau);b=cos(t*tau);l=sin(u*tau);m=cos(u*tau)
  X=(R+r*b)*l;Y=(R+r*b)*m
  if flat:vert((x+X,y+r*s,z+Y),(l*b,s,m*b),c,a)
  else:vert((x+X,y+Y,z+r*s),(l*b,m*b,s),c,a)
 grid(N,8,pt)
def box(x,y,z,w,h,d,c,a=0,roll=0,bevel=.16):
 size=(w/2,h/2,d/2);b=min(size)*bevel
 for i in range(3):
  for sign in [-1,1]:
   def pt(u,t):
    ns=[0,0,0];p=[0,0,0];ns[i]=sign;p[i]=(size[i]-b)*sign
    for j,f in [((i+1)%3,u),((i+2)%3,t)]:
     p[j]=(1 if f>.5 else -1)*(size[j]-b)
     ns[j]=-1 if f==0 else 1 if f==1 else 0
    norm=hypot(*ns)
    for j in range(3):
     ns[j]/=norm;p[j]+=b*ns[j]
    xx,yy=rot(*p[:2],roll);nx,ny=rot(*ns[:2],roll)
    vert((x+xx,y+yy,z+p[2]),(nx,ny,ns[2]),c,a)
   grid(3,3,pt)
# Front faces -Z. Cloud surface illumination and tongue sway use vertex alpha.
group('FxCloud')
fire=0xffc322;hot=0xffed6b;red=0xd63415;dark=0x541329
ball(0,0,0,.652,.572,.434,hot,0,q=48)
for j in range(13):
 a=j*tau/13
 ball(.572*cos(a),.39*sin(a),.04,.237+.045*cos(5*a),.209+.055*sin(3*a),.29,fire,0,q=24)
for side in [-1,1]:
 for j in range(3):
  ball(side*(.48+.11*j),-.23+.108*j,.018,.172,.17,.219,hot,0,q=24)
# Swept taper with a second, lemon-coloured core
for j in range(13):
 x=(j-6)*.119;y=.27-.36*(j/6-1)**2
 h=.32+.45*(1-abs(x))+.185*sin(4*j+1)
 for core in [0,1]:
  def plume(u,t):
   l=cos(tau*u);n=sin(tau*u)
   w=(.198-.058*core)*(1-t)**.85*(.91+.21*sin(t*7))
   dx=x*.26*t+.069*sin(7*t+j*3)*t
   vert((x+dx+w*l,y+t*h*(1-.21*core),.073-.151*core+w*n),(l,.28+.52*t,n),[0xff761a,0xffcf21][core],int(190*t))
  grid(14,16,plume)
for j in range(18):
 x=.96*sin(j*31.7);y=.52+.56*cos(j*13.1)
 ball(x,y,.03,.012+j%3*.006,.036+j%4*.009,.013,0xffaf32,170,.34*sin(j),10)
# Raised brow ridges, almond eyes and cheeks
def depth(x,y):return -.434*sqrt(max(.05,1-(x/.652)**2-(y/.572)**2))
for side in [-1,1]:
 for j in range(2):
  def eye(u,t):
   x=side*(.046+.385*u);y=.038+.156*u+.028*u*u
   y+=sin(pi*u)**.73*((t-.60)*(.193-.045*j))+.005*j
   vert((x,y,depth(x,y)-.017-.014*j),(x,y,-1),[dark,0xfff9ba][j],255)
  grid(27,6,eye)
 x=.186*side;y=.081
 ball(x,y,depth(x,y)-.04,.042,.065,.022,dark,255,q=20)
 ball(x-.009,y+.023,depth(x,y)-.064,.013,.018,.009,0xffffff,255)
 def brow(u,t):
  x=side*(.027+.441*u);y=.165+.19*u+.041*sin(u*pi*2-.96)
  w=(.083-.03*u)*sin(pi*u)**.48
  yy=y+w*cos(t*tau)
  vert((x,yy,depth(x,yy)-.029+w*.46*sin(t*tau)),(0,cos(t*tau),sin(t*tau)),red,240)
 grid(26,12,brow)
 ball(.446*side,-.044,-.326,.076,.039,.029,0xff8932,255,.22*side,20)
ball(0,-.016,-.469,.116,.057,.059,0xff941e,235,q=28)
ball(-.024,.002,-.526,.043,.011,.008,0xffef8a,255)
# Bow-shaped grin, separate upper and lower porcelain teeth
def grin(u,t,c,push):
 x=.409*u
 y=-.111+.051*u*u+.022*u-(.208*(1-u*u))*t
 vert((x,y,depth(x,y)-push),(x,y,-1),c,255)
grid(52,8,lambda u,t:grin(2*u-1,t,dark,.026))
for row in range(2):
 for i in range(10):
  grid(5,4,lambda u,t:grin(-.928+.1856*(i+.034+.932*u),(.079+.523*row)+t*(.47 if not row else .308),0xfff2cb,.032))
# Art deco brass fittings
gold=0xe6ad53;edge=0xffdb87;bronze=0x805137;ink=0x382234
group('FxCageKey')
for y,R,w in [(0,.113,.018),(-.127,.032,.012),(0,.073,.006)]:
 torus(0,y,0,R,w,gold,72)
for j in range(4):
 a=pi*j/2
 ball(.096*cos(a),.096*sin(a),0,.021,.021,.023,edge,95)
box(0,-.278,0,.039,.294,.034,gold,65)
for y in [-.162,-.189,-.306,-.416]:
 box(0,y,0,.066,.018,.052,edge,72)
for y in [-.39,-.339]:
 box(.043,y,0,.096,.028,.038,gold,80)
 box(.088,y,0,.027,.049,.041,edge,64)
box(.006,-.25,-.018,.006,.098,.004,edge,108)
group('FxBar')
for y,r,w,c in [(0,.038,3.08,0x3f354b),(.82,.06,.075,gold),(-.65,.06,.075,gold),(.88,.049,.026,bronze),(-.71,.049,.026,bronze),(.76,.049,.026,bronze),(-.59,.049,.026,bronze)]:
 def rod(u,t):
  a=u*tau
  vert((r*cos(a),y+w*(t-.5),r*sin(a)),(cos(a),0,sin(a)),c)
 grid(12,1,rod)
group('FxStep')
box(0,0,0,3.1,.17,.76,0x695275)
for y,w,c in [(.058,.037,edge),(-.045,.014,bronze)]:
 box(0,y,-.378,3.04,w,.017,c,130)
for side in [-1,1]:
 for x,r in [(1.476,.044),(1.368,.009)]:
  box(side*x,.088,0,r,.01,.727,gold,150)
 box(side*1.474,0,-.39,.087,.087,.019,edge,140,pi/4)
box(0,0,-.391,.094,.094,.017,gold,128,pi/4)
group('FxGate')
box(0,1.9,0,2.8,3.8,.18,0xfff6b2,255)
for side in [-1,1]:
 for x,c,w in [(1.47,bronze,.17),(1.36,edge,.044),(1.61,gold,.07)]:
  box(side*x,1.93,-.094,w,3.88,.175,c,70)
 for y in [.2,3.65]:
  box(side*1.48,y,0,.43,.28,.48,gold)
for y,w,c in [(3.91,3.45,bronze),(4.04,3.63,gold),(3.79,3.31,edge)]:
 box(0,y,0,w,.126,.38,c,96)
for i in range(-5,6):
 box(i*.29,4.14,0,.092,.48-.056*abs(i),.14,edge,135,-i*.12)
torus(0,4.25,0,.292,.049,gold,114)
ball(0,4.25,-.03,.138,.138,.138,edge,220)
group('FxBlock')
box(0,0,0,1,1,1,0xffffff,255)
group('FxSeal')
for j in [-1,1]:
 box(0,-.099,j*.017,.068,.087,.008,0x842131,0,pi/4)
 ball(0,-.073,j*.022,.043,.043,.012,0xbf2929,0,q=18)
 torus(0,-.073,j*.029,.032,.004,0xf27b46)
 box(0,-.073,j*.035,.023,.023,.006,edge,65,pi/4)
 for u in [-1,1]:
  box(u*.117,0,j*.014,.006,.306,.003,bronze)
  box(0,u*.149,j*.014,.234,.005,.003,bronze)
  for k in [-1,1]:box(u*.11,k*.141,j*.016,.017,.017,.004,gold,31,pi/4)
group('FxFrame')
box(0,.22,0,.406,.435,.075,bronze)
box(0,.22,-.039,.343,.368,.012,0x302645)
for j in [-1,1]:
 box(j*.175,.22,-.05,.012,.381,.014,edge)
 box(0,.22+.185*j,-.05,.358,.012,.014,gold)
for i in range(2):
 ball(i*.029,.264+i*.019,-.054-i*.006,.083,.083,.008,[edge,0x302645][i],40,q=24)
for i in range(7):
 box(.132*cos(3*i),.217+.143*sin(3*i),-.063,.018,.018,.009,edge,55,pi/4)
group('Shell')
for j in [-1,1]:
 box(-.18+1.295*j,1.211,1.03,.014,.006,1.188,gold)
 box(-.18,1.211,1.03+j*.592,2.59,.006,.014,gold)
 for k in [-1,1]:
  box(-.18+1.261*j,1.212,1.03+k*.56,.053,.007,.053,gold)
group('Clock')
for R,w,c in [(.555,.006,bronze),(.613,.006,gold),(.436,.003,bronze),(.067,.008,gold),(.167,.003,gold)]:
 torus(.35,2.52,3.347,R,w,c,N=88)
for j in range(12):
 a=j*pi/6
 box(.35+.578*sin(a),2.52+.578*cos(a),3.339,.023,.023,.014,gold,32,pi/4)
group('Door')
for x in [.67,1.1]:
 for R,w,c in [(.193,.009,gold),(.137,.004,bronze)]:
  torus(x,1.66,-.312,R,w,c,N=56)
 for j in range(12):
  a=tau*j/12
  box(x+.19*sin(a),1.66+.19*cos(a),-.323,.014,.014,.011,edge,33,pi/4)
for x in [.152,1.61]:
 for j in [.26,2.81]:
  box(x,j,-.134,.159,.159,.027,gold,0,pi/4)
  box(x,j,-.16,.086,.086,.027,bronze,0,pi/4)
group('Book')
for i in [-1,1]:
 box(i*.185,.155,0,.016,.007,.324,gold)
 box(0,.155,i*.129,.378,.007,.011,gold)
for i in range(5):
 box(0,.043+.015*i,-.157,.43,.003,.006,0xa2744c)
torus(0,.155,0,.086,.008,gold,flat=True)
box(0,.158,0,.075,.007,.075,gold)
group('Cup')
for y,R in [(.248,.151),(.216,.149),(.054,.131)]:
 torus(0,y,0,R,.006,gold,flat=True)
group('Key')
torus(-.095,.067,0,.072,.006,edge,flat=True)
group('Lamp')
for y,R in [(.038,.132),(.145,.036),(.298,.046),(.383,.254),(.661,.142)]:
 torus(0,y,0,R,.008,gold,flat=True)
group('Pad')
for j in [-1,1]:
 box(j*.259,.006,0,.009,.004,.413,edge)
 box(0,.006,j*.205,.519,.004,.009,edge)
group('Photo')
for j in [-1,1]:
 box(1.55+j*.188,2.89,3.708,.014,.521,.024,gold)
 box(1.55,2.89+j*.26,3.708,.389,.014,.024,gold)
group('Radio')
for j in range(9):
 box(-1.146,1.318+j*.024,1.213,.338,.009,.013,gold)
for y in [1.36,1.493]:
 torus(-.834,y,1.204,.045,.006,gold)
with (root/'Study.bin').open('wb') as f:
 for key,(v,i) in models.items():
  assert len(v)//28<65535
  print(key,len(v)//28,len(i)//12)
  f.write(struct.pack('<B',len(key))+key.encode()+struct.pack('<II',len(v)//28,len(i)//4)+v+i)
