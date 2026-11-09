#!/usr/bin/env python3
"""Demo only. Deterministic white/alpha VFX and 9-slice wave layers; no runtime imports."""
from pathlib import Path
import math,json,shutil
import numpy as np
from PIL import Image,ImageDraw,ImageFont,ImageFilter
ROOT=Path(__file__).resolve().parents[1];OUT=ROOT/'artsrc/ui/batch-065';CHECK=ROOT/'chat/check';OUT.mkdir(parents=True,exist_ok=True)
FONT=ImageFont.truetype('/System/Library/Fonts/Supplemental/Arial Bold.ttf',20)
def white(a,name):
 a=np.clip(a*255,0,255).astype('uint8');v=np.full((*a.shape,4),255,dtype='uint8');v[:,:,3]=a;im=Image.fromarray(v);im.save(OUT/name);return im
# Rounded plus, analytic signed distance; edge coverage with a soft 1.4px falloff.
n=128;y,x=np.mgrid[:n,:n];x=x-63.5;y=y-63.5
def box(x,y,wx,wy,r):
 qx=np.abs(x)-(wx-r);qy=np.abs(y)-(wy-r)
 return np.sqrt(np.maximum(qx,0)**2+np.maximum(qy,0)**2)+np.minimum(np.maximum(qx,qy),0)-r
d=np.minimum(box(x,y,12,39,7),box(x,y,39,12,7));white(1/(1+np.exp(np.clip(d/0.7,-80,80))),'heal-plus.png')
# Soft edged radial stars grow then break up. All frames centered at (127.5,127.5).
y,x=np.mgrid[:256,:256];x=x-127.5;y=y-127.5;rad=np.hypot(x,y);theta=np.arctan2(y,x)
for i,(radius,opacity) in enumerate([(20,0.9),(58,1),(88,.75),(108,.25)]):
 boundary=radius*(.27+.73*np.abs(np.cos(theta*2))**10)
 a=opacity/(1+np.exp(np.clip((rad-boundary)/1.2,-80,80)))
 if i>=2:a*=1/(1+np.exp(np.clip((radius*.2-rad)/1.5,-80,80)))
 white(a,f'hit-spark-{i}.png')
boundary=97*(.37+.63*np.abs(np.cos(theta*4))**12);white(1/(1+np.exp(np.clip((rad-boundary)/1.2,-80,80))),'crit-burst.png')
# Background stretched alone; ticks are separate fixed sprites laid out in ten equal cells.
S=3
im=Image.new('RGBA',(900*S,80*S));d=ImageDraw.Draw(im);d.rounded_rectangle((3*S,3*S,897*S,77*S),radius=25*S,fill='#13233e',outline='#080f20',width=6*S);d.rounded_rectangle((10*S,10*S,890*S,70*S),radius=18*S,outline='#3e698f',width=3*S)
im=im.resize((900,80),Image.Resampling.LANCZOS);im.save(OUT/'wave-track.png')
im=Image.new('RGBA',(70*S,50*S));d=ImageDraw.Draw(im);d.rounded_rectangle((2*S,2*S,68*S,48*S),radius=9*S,fill='#efb12a',outline='#7b5017',width=3*S);d.rounded_rectangle((7*S,6*S,63*S,17*S),radius=5*S,fill='#ffe68b');im.resize((70,50),Image.Resampling.LANCZOS).save(OUT/'wave-tick.png')
for src,name in [('Badges/new.png','badge-new-base.png'),('Badges/dot.png','badge-dot.png')]:
 a=Image.open(ROOT/'Assets/_Project/Resources'/src).convert('RGBA');a=a.crop(a.getbbox());a.thumbnail((90,90),Image.Resampling.LANCZOS);b=Image.new('RGBA',(96,96));b.alpha_composite(a,((96-a.width)//2,(96-a.height)//2));b.save(OUT/name)
meta={'integration':'DEMO ONLY - user review required','wave-track':{'size':[900,80],'border':[30,24,30,24]},'wave-tick':{'size':[70,50],'layout':'ten separate children; never bake ticks into 9-slice stretch region'},'vfx':{'RGB':'255,255,255 everywhere','hit-spark':[55,65,70,90],'durations':'ms per frame; code may interpolate opacity/scale'},'reuse':['Badges/new','Badges/dot'],'chapter':'Existing SharedUI/home valid; generated alternative for review only.'}
(OUT/'manifest.json').write_text(json.dumps(meta,indent=2))
def sheet(name,items):
 im=Image.new('RGB',(1200,510));d=ImageDraw.Draw(im)
 for row,bg in enumerate(['#1B2440','#75B92E']):
  d.rectangle((0,row*255,1200,row*255+254),fill=bg)
  for col,(label,p) in enumerate(items):
   a=Image.open(p).convert('RGBA');a.thumbnail((min(1120//len(items),220),190));xx=col*1200//len(items)+(1200//len(items)-a.width)//2;yy=row*255+25+(190-a.height)//2;im.paste(a,(xx,yy),a);d.text((col*1200//len(items)+12,row*255+220),label,font=FONT,fill='white')
 im.save(CHECK/name)
sheet('065-vfx-compare.png',[(f'Hit {i+1}',OUT/f'hit-spark-{i}.png') for i in range(4)]+[('Critical',OUT/'crit-burst.png'),('Heal +',OUT/'heal-plus.png')])
sheet('065-badges-compare.png',[('NEW base (live text)',OUT/'badge-new-base.png'),('Notification dot',OUT/'badge-dot.png')])
# 10 discrete ticks visible in preview; empty and partially filled.
im=Image.new('RGB',(1100,410),'#1B2440');d=ImageDraw.Draw(im)
for row,bg in enumerate(['#1B2440','#75B92E']):
 d.rectangle((0,row*205,1100,row*205+204),fill=bg);a=Image.open(OUT/'wave-track.png');im.paste(a,(100,row*205+70),a);tick=Image.open(OUT/'wave-tick.png')
 for j in range(10):
  t=tick.copy()
  if j>=6:t.putalpha(t.getchannel('A').point(lambda a:int(a*.14)))
  im.paste(t,(113+j*86,row*205+85),t)
 d.text((100,row*205+20),'WAVE 6 / 10 - ticks separate from 9-slice background',font=FONT,fill='white')
im.save(CHECK/'065-wave-compare.png')
# Simple motion proof: fade/scale rather than extra hand-painted character frames.
frames=[]
for f in range(24):
 canvas=Image.new('RGBA',(360,260),'#1B2440');idx=min(3,f//3)
 if f<12:
  a=Image.open(OUT/f'hit-spark-{idx}.png');canvas.alpha_composite(a,(52,2))
 if 7<=f<23:
  a=Image.open(OUT/'heal-plus.png');alpha=a.getchannel('A').point(lambda v:int(v*min(1,(23-f)/6)));a.putalpha(alpha);canvas.alpha_composite(a,(116,int(120-(f-7)*5)))
 frames.append(canvas.convert('RGB'))
frames[0].save(CHECK/'065-vfx-motion.gif',save_all=True,append_images=frames[1:],duration=45,loop=0)
print('Saved demo assets and comparison boards to',OUT)
# Normalize generated source (kept untouched) and reproduce current/proposed comparison.
a=Image.open(OUT/'chapters-source.png').convert('RGBA');a=a.crop(a.getbbox());a.thumbnail((236,236),Image.Resampling.LANCZOS);b=Image.new('RGBA',(256,256));b.alpha_composite(a,((256-a.width)//2,(256-a.height)//2));b.save(OUT/'chapters.png')
sheet('065-chapters-compare.png',[('Current tent',ROOT/'Assets/_Project/Resources/SharedUI/home.png'),('Proposed tent + map',OUT/'chapters.png'),('Reference shop',ROOT/'Assets/_Project/Resources/HomeChrome/shop.png')])
# Numerical QA accompanies visual inspection, without treating it as game/device QA.
checks=[]
for p in sorted(OUT.glob('*.png')):
 im=Image.open(p).convert('RGBA');arr=np.array(im);alpha=arr[:,:,3];ys,xs=np.where(alpha>8)
 white_layer=p.name.startswith(('hit-spark','crit-burst','heal-plus'))
 if white_layer:assert np.all(arr[:,:,:3]==255),p
 assert alpha.min()==0 and alpha.max()>0,p
 checks.append({'file':p.name,'size':list(im.size),'alpha_extrema':[int(alpha.min()),int(alpha.max())],'bbox':list(im.getbbox()),'alpha_centroid':[round(float((alpha*np.indices(alpha.shape)[1]).sum()/alpha.sum()),2),round(float((alpha*np.indices(alpha.shape)[0]).sum()/alpha.sum()),2)],'white_RGB_only':white_layer})
(OUT/'alpha-checks.json').write_text(json.dumps(checks,indent=2))
