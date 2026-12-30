"""Bake shared cellar meshes. Same layout, units and colour channels as Study.bin."""
from pathlib import Path
from math import *
import struct, random
root=Path(__file__).resolve().parent
models={}
# Use the existing bevel, lathe and sphere routines without loading the study.
source=(root/'detail.py').read_text(encoding='utf-8-sig')
exec(source[source.index('def group('):source.index('# Front faces')])
random.seed(179)
oak=0x905139;iron=0x464858;brass=0xb48654;rust=0x87442c
def tint(n):return n*0x010101+0x000308
def slab(x,y,z,w,h,d,c,a=0,r=0):
 # Flat quads for the smaller pipes, joints and wall tiles
 for k in range(3):
  for sign in [-1,1]:
   def pt(u,t):
    p=[0]*3;n=[0]*3
    n[k]=sign;p[k]=.5*sign;p[(k+1)%3]=u-.5;p[(k+2)%3]=t-.5
    xx,yy=rot(w*p[0],h*p[1],r);nx,ny=rot(*n[:2],r)
    vert((x+xx,y+yy,z+d*p[2]),(nx,ny,n[2]),c,a)
   grid(1,1,pt)
def tube(x,y,z,r,length,c,axis=1):
 def pt(u,t):
  p=[0]*3;n=[0]*3
  n[(axis+1)%3]=cos(tau*u);n[(axis+2)%3]=sin(tau*u)
  p=[r*i for i in n];p[axis]=length*(t-.5)
  vert((x+p[0],y+p[1],z+p[2]),n,c)
 grid(12,1,pt)
group('Vault')
for d in [-1,1]:
 slab(0,1.6,4.43*d,9,3.6,.16,0x363743)
 slab(4.43*d,1.6,0,.16,3.6,9,0x363743)
 for j in range(9):
  for i in range(-6,7):
   x=i*.78+.39*(j%2)
   c=tint(random.randint(89,129))
   slab(x,.19+j*.38,4.32*d,.767,.366,.095,c)
   slab(4.32*d,.19+j*.38,x,.095,.366,.767,c)
 for i in [-4,-2,2,4]:
  box(i,1.67,d*4.22,.23,3.34,.23,0x635c5c)
  box(d*4.22,1.67,i,.23,3.34,.23,0x635c5c)
 for y in [.14,3.11]:
  slab(0,y,4.16*d,8.4,.13,.12,0x51474a)
  slab(4.16*d,y,0,.12,.13,8.4,0x51474a)
slab(0,-.125,0,9,.17,9,0x252330)
for i in range(-5,6):
 for j in range(-5,6):
  slab(i*.82,-.045,j*.82,.81,.09,.81,tint(random.randint(74,107)))
# Ceiling aperture centred at (3.15, 3.2)
slab(-.93,3.43,0,6.74,.2,8.66,0x535360)
slab(4.065,3.43,0,.47,.2,8.66,0x535360)
slab(3.135,3.43,-.91,1.39,.2,6.84,0x535360)
slab(3.135,3.43,4.09,1.39,.2,.5,0x535360)
for z in [-3,-1,1,2.38]:
 box(0,3.18,z,8.56,.24,.2,0x574038)
for x,r in [(-3.47,.124),(-3.08,.077),(1.94,.062)]:
 tube(x,2.99,0,r,8.65,rust,2)
 for z in range(-4,5):
  tube(x,2.99,z,r+.023,.072,brass,2)
  slab(x,3.14,z,.048,.36,.056,iron)
for d in [-1,1]:
 for x in [-3.81,-3.53,1.89]:
  tube(x,1.68,4*d,.062,3.34,rust)
  for y in [.23,1.94,2.86]:tube(x,y,4*d,.093,.066,brass)
# Caged amber bulbs
for x,y,z in [(-1.94,2.34,3.98),(1.43,2.55,-.68),(-3.93,2.16,-.56),(.1,2.63,-3.84)]:
 tube(x,(y+3.34)/2,z,.015,3.34-y,iron)
 for dy in [-.17,.17]:tube(x,y+dy,z,.152,.049,brass)
 for i in range(8):tube(x+.115*sin(i*pi/4),y,z+.115*cos(i*pi/4),.009,.35,iron)
 ball(x,y,z,.079,.158,.079,0xffc983,255)
 ball(x,y+.2,z,.161,.091,.161,iron)
# Scratched clock, little infinity diagrams and tallies behind the inscriptions
for r in [.74,.655,.082]:torus(-.13,1.67,4.252,r,.012,0xd4be98,62)
for i in range(12):
 a=tau*i/12;slab(-.13+.6*sin(a),1.67+.6*cos(a),4.229,.02,.099,.018,0xc8b6a7,75,-a)
for a,l in [(.72,.48),(-1.31,.35)]:slab(-.13+l*sin(a)/2,1.67+l*cos(a)/2,4.218,.036,l,.015,0xc9613b,70,-a)
for i in range(116):
 a=i*tau/116
 slab(-2.99+.66*cos(a),1.91+.31*sin(2*a),4.247,.024,.053,.012,0xe5c399,68,-a)
for x in [-3.52,-.64,.97,2.32]:
 for i in range(9):
  slab(x+i*.066,.69+random.random()*.043,4.24,.016,.23,.011,0xd0bc9f,61,-.17+random.random()*.22)
 for i in range(2):slab(x+.12+i*.28,.72,4.236,.36,.014,.018,0xc9af8b,57,.42)
for i in range(34):
 x=random.choice([-1,1])*random.uniform(2.35,3.95)
 box(x,.025,random.uniform(-3.7,3.94),random.uniform(.06,.25),.06,.13,tint(random.randint(67,98)),0,.16)
# Fixed cage. The single door swings from its left hinge.
group('Ironwork')
for d in [-1,1]:
 for i in range(10):
  tube(d*1.35,1.6,-4.12+.30*i,.037,3.2,iron)
 for x in [.85,1.1,1.35]:
  tube(d*x,1.6,-1.42,.043,3.2,iron)
 for y in [.12,.85,2.72,3.13]:
  slab(d*1.35,y,-2.77,.098,.09,2.78,brass)
  slab(d*1.1,y,-1.42,.59,.09,.1,brass)
for i in range(10):tube(i*.30-1.35,1.6,-4.12,.042,3.2,iron)
for y in [2.8,3.1]:box(0,y,-1.42,1.74,.15,.134,iron)
for i in range(7):tube(-.72+.24*i,3,-1.42,.04,.6,iron)
group('CellDoor')
for x in [.04,.31,.58,.85,1.12,1.39,1.66]:
 tube(x,1.39,0,.041,2.69,iron)
 for y in [.25,2.52]:
  tube(x,y,0,.057,.1,brass)
for y in [.114,.835,2.35,2.67]:
 box(.85,y,0,1.705,.094,.12,0x8e6e56)
 for i in range(7):ball(.04+i*.27,y,-.061,.019,.019,.013,0xd69c65)
for y in [.27,1.39,2.48]:tube(0,y,0,.094,.26,brass)
group('Latch')
box(0,0,0,.43,.302,.134,brass)
box(0,0,-.069,.34,.235,.016,0x946135)
torus(0,0,-.084,.082,.014,0xe6b569)
for i in [-1,1]:
 for j in [-1,1]:ball(.18*i,.113*j,-.079,.017,.017,.016,0xffce86)
group('Cylinder')
ball(0,0,0,.075,.075,.019,0xdf9d45,100)
ball(0,.016,-.019,.026,.026,.005,0x16111a)
box(0,-.012,-.02,.022,.056,.005,0x21181d)
group('Chair')
for x in [-.264,.264]:
 for z in [-.239,.239]:
  box(x,.303,z,.081,.61,.081,0x79422b,0,.065*(1 if x>0 else -1))
  for y in [.065,.47]:tube(x,y,z,.058,.039,brass)
 box(x,.222,0,.046,.05,.5,oak)
 box(x,.931,.245,.08,.76,.085,oak)
 ball(x,1.333,.245,.059,.071,.059,brass)
for k in range(-2,3):
 box(k*.127,.612,0,.123,.079,.62,0xb66b3e if k%2 else 0x9c542d)
 box(k*.094,.931,.25,.043,.61,.046,oak)
for y in [.741,1.21,1.274]:box(0,y,.245,.58,.066,.083,0xab6736)
for z in [-.24,.24]:box(0,.502,z,.59,.077,.07,oak)
group('Grate')
for i in range(11):slab(0,0,i*.114,.99,.031,.041,iron)
for d in [-1,1]:box(d*.51,0,.572,.062,.07,1.22,brass)
group('Shaft')
for d in [-1,1]:
 box(3.15+d*.595,3.31,3.2,.13,.119,1.41,0x81939c)
 box(3.15,3.31,3.2+.644*d,1.27,.119,.105,0x81939c)
 slab(3.15+.695*d,3.94,7.46,.088,1.29,9.97,0x74818c)
 slab(3.15,3.94+.59*d,8.13,1.4,.081,8.52,0x536578)
 slab(3.15+.59*d,3.29,3.2,.047,.042,1.27,0x98e1ff,241)
slab(3.15,3.94,2.51,1.4,1.19,.085,iron)
slab(3.15,4.53,3.2,1.4,.081,1.4,iron)
for j in range(12):
 z=3.65+j*.75
 for d in [-1,1]:
  slab(3.15+.621*d,3.94,z,.068,1.08,.069,0x374350)
  slab(3.15,3.94+.516*d,z,1.26,.061,.068,0x374350)
  for y in [3.57,4.31]:ball(3.15+.585*d,y,z,.017,.019,.019,brass)
 if j%3==1:slab(3.15,4.4,z,.55,.019,.108,0xd1ecff,225)
slab(3.15,3.94,12.43,1.39,1.2,.066,0xffdc96,255)
# Tool bench and grooved insulated handle. Bit axis points along local +Z.
group('Workbench')
box(-1.92,.85,1.54,.93,.09,.67,oak)
for i in [-1,1]:
 for j in [-1,1]:box(-1.92+i*.36,.42,1.54+j*.25,.068,.85,.07,brass)
box(-1.92,.91,1.54,.79,.03,.44,iron)
group('Driver')
ball(0,0,0,.045,.045,.146,0xbd371c,95,q=20)
for i in range(8):
 a=i*tau/8
 ball(.038*sin(a),.038*cos(a),0,.011,.011,.103,0xffa72a if i%2 else 0x282336,148,q=8)
for z,r in [(-.117,.031),(.111,.044),(.135,.029)]:
 torus(0,0,z,r,.009,brass,120,N=16)
tube(0,0,.25,.012,.245,0xcbd6ea,2)
box(0,0,.377,.027,.007,.045,0xeaf6ff,158)
box(0,0,.377,.007,.027,.045,0xc2c8d4,94)
group('Grip')
# Leather glove, thumb on the inner side, fist wrapped around the handle.
ball(.047,-.024,0,.058,.075,.103,0x542f28,110,-.37)
ball(.083,-.105,-.067,.076,.121,.075,0x29273b,128,.51)
for j in range(4):
 ball(.004,-.044,.069-j*.046,.059,.031,.024,0x89543c,95,.24)
ball(-.042,.002,.057,.029,.057,.032,0xa86a46,93,-.25)
group('Hatch')
box(0,0,0,1.228,1.016,.05,0x253340)
for i in range(-3,4):
 box(0,i*.103,-.035,.79,.06,.04,0x465464)
 slab(0,i*.103-.03,-.05,.79,.012,.009,0x110f1d)
for i in [-1,1]:
 box(i*.52,0,-.027,.043,.962,.035,brass)
 box(0,i*.438,-.027,1.08,.035,.029,brass)
 box(i*.28,0,-.071,.128,.856,.043,0x433628)
 torus(i*.28,0,-.098,.049,.008,0xffb84a,210,N=20)
 ball(i*.28,0,-.096,.025,.025,.006,0x100f16)
group('Fastener')
tube(0,0,.046,.017,.086,brass,2)
for j in range(6):torus(0,0,.014*j,.018,.003,iron,N=10)
ball(0,0,0,.042,.042,.019,0xe1ab5b,85,q=20)
for a in [0,pi/2]:box(0,0,-.019,.058,.012,.004,0x1c1821,0,a)
with (root.parents[1]/'Assets/RoomInfinity/Resources/Cellar.bytes').open('wb') as f:
 for key,(v,i) in models.items():
  print(key,len(v)//28)
  assert len(v)//28<65536
  f.write(struct.pack('<B',len(key))+key.encode()+struct.pack('<II',len(v)//28,len(i)//4)+v+i)

