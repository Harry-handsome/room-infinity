"""Bake short, non-musical game effects for Web Audio and Unity."""
import random,wave,array
from math import *
from pathlib import Path
random.seed(714)
out=Path(__file__).resolve().parents[1]/'Assets/RoomInfinity/Resources/Foley'
out.mkdir(exist_ok=True)
rate=22050
def make(name,events):
 samples=[0.0]*int((max(t+d for t,d,*_ in events)+.02)*rate)
 for start,d,f,gain,sweep,kind in events:
  y=0
  for j in range(int(rate*d)):
   t=j/rate;u=t/d
   a=tau*t*(f+sweep*u*.5)
   y+=min(.96,f/rate*4)*(random.uniform(-1,1)-y)
   if kind=='metal': v=sin(a)+.5*sin(2.71*a)+.29*sin(4.13*a)+y*2
   elif kind=='creak':v=sin(a+1.9*sin(32*t))*(.6+.45*sin(87*t))+y*5
   elif kind=='wind':v=8*y*(.8+.2*cos(63*t))
   elif kind=='thud':v=sin(a)+y*6
   else:v=sin(a)+.48*sin(2*a)
   env=sin(pi*u)**1.4 if kind in ('wind','creak') else min(1,t*700)*exp(-6*u)
   samples[int(rate*start)+j]+=gain*v*env
 with wave.open(str(out/(name+'.wav')),'wb') as w:
  w.setparams((1,2,rate,0,'NONE','NONE'))
  w.writeframes(array.array('h',[round(16800*tanh(x)) for x in samples]).tobytes())
def hit(t,f=1120,g=.53,d=.17):return(t,d,f,g,-.08*f,'metal')
def sw(t,d,f,g):return(t,d,f,g,0,'wind')
def th(t,f=130,g=.85):return(t,.26,f,g,-f*.73,'thud')
make('ui',[hit(0,740,.28,.09)])
make('key',[hit(0,1700),hit(.044,2360,.36),hit(.092,3100,.24)])
make('insert',[sw(0,.17,3400,.13),hit(.13,580),th(.15,260,.52)])
make('unlock',[hit(j*.047,830+86*j,.34,.1) for j in range(5)]+[th(.262,162),hit(.27,481,.79,.38),hit(.32,1170,.42)])
make('door',[(0,.94,188,.4,-93,'creak'),sw(.13,.66,311,.3),th(.88)])
make('tool',[hit(0,687),hit(.067,2100,.39,.36),sw(.06,.28,1530,.07)])
make('screw',[hit(0,1239)]+[(.06+.32*i,.27,519,.28,-207,'creak') for i in range(2)]+[hit(.72,1843),hit(.79,1160,.33)])
make('scrape',[(0,.43,91,.41,63,'creak'),sw(.012,.33,927,.14)])
make('place',[th(0,157),th(.064,93),hit(.07,450,.18)])
make('grate',[sw(0,.61,970,.21)]+[hit(.041*i,512-10*i,.25) for i in range(12)]+[th(.59),hit(.6,342,.38,.42)])
make('crawl',[sw(0,.39,1469,.11),hit(.29,345,.28)])
make('step',[th(0,97,.5),sw(.006,.19,1069,.07)])
make('paper',[sw(0,.16,3556,.17),sw(.11,.28,2120,.13),sw(.31,.12,4371,.078)])
make('tick',[hit(0,2052,.31,.071),hit(.055,934,.34,.089)])
make('dial',[sw(0,.11,422,.25),hit(.096,577,.63),hit(.13,1300,.2)])
make('swap',[sw(0,.26,750,.21),th(.21,191,.65)])
make('wrong',[(0,.42,226,.52,-146,'tone'),th(.062,104,.37)])
make('pass',[hit(0,1267,.42,.55),hit(.092,1849,.36,.62),sw(0,.55,550,.14)])
make('jump',[sw(0,.31,680,.31)])
make('land',[th(0,86,.67),sw(.012,.29,610,.25)])
make('grab',[sw(0,.57,438,.44),(.15,.9,145,.54,-99,'creak'),th(.39,106,1.17),sw(.27,.74,1810,.12)])

make('heart',[(0,.20,62,1.25,-24,'thud'),(.21,.24,52,.95,-20,'thud')])
make('light',[sw(0,.42,1900,.34),hit(.02,1480,.30,.20),sw(.16,.55,620,.22)])
make('crumble',[sw(0,.62,520,.46),th(.03,118,.9),th(.17,84,.8),hit(.10,390,.24,.2),hit(.24,300,.2,.22)])
