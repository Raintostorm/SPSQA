#!/usr/bin/env python3
"""Native layered UI artwork. No baked text. New resource namespace, existing GUIDs untouched."""
from PIL import Image,ImageDraw,ImageFilter,ImageFont
from pathlib import Path
import numpy as np,json,uuid,re
ROOT=Path(__file__).resolve().parents[1];OUT=ROOT/'artsrc/ui/relic-066';OUT.mkdir(parents=True,exist_ok=True)
PALETTES={'common':('#8290A4','#343F52','#B8C2CD'),'rare':('#3A8EF0','#17355D','#9BD7FF'),'epic':('#9A4DFF','#3A205D','#D9ACFF'),'legendary':('#FFC233','#63471B','#FFF0AD')}
BORDERS={}
def canvas(size):return Image.new('RGBA',(size[0]*3,size[1]*3))
def save(im,name,border=(0,0,0,0)):
 p=OUT/(name+'.png');p.parent.mkdir(parents=True,exist_ok=True);im=im.resize((im.width//3,im.height//3),Image.Resampling.LANCZOS);im.save(p);BORDERS[name]=border;return im
def rounded(size,fill,stroke='#080F1C',width=4,radius=16):
 im=canvas(size);d=ImageDraw.Draw(im);d.rounded_rectangle((2*3,2*3,(size[0]-2)*3,(size[1]-2)*3),radius=radius*3,fill=fill,outline=stroke,width=width*3);return im
for tier,(c,dark,light) in PALETTES.items():
 im=rounded((300,340),c,width=6,radius=25);d=ImageDraw.Draw(im)
 d.rounded_rectangle((14*3,14*3,286*3,326*3),radius=16*3,outline=light,width=3*3)
 # Transparent middle: frame only. Background supplied separately; center is stretch-safe.
 d.rounded_rectangle((23*3,23*3,277*3,317*3),radius=9*3,fill=(0,0,0,0))
 if tier=='rare':
  for x,y in [(15,17),(285,17),(15,323),(285,323)]:d.ellipse(((x-3)*3,(y-3)*3,(x+3)*3,(y+3)*3),fill=light,outline='#0D1827',width=3)
 save(im,tier+'/frame',(26,26,26,26))
 im=canvas((264,194));a=np.zeros((194*3,264*3,4),dtype='uint8');from PIL import ImageColor
 top=np.array(ImageColor.getrgb(dark));bottom=np.array([15,22,35])
 for y in range(a.shape[0]):a[y,:,:3]=(top*(1-y/a.shape[0])+bottom*(y/a.shape[0])).astype('uint8');a[y,:,3]=255
 im=Image.fromarray(a);mask=Image.new('L',im.size);ImageDraw.Draw(mask).rounded_rectangle((0,0,im.width-1,im.height-1),radius=12*3,fill=255);im.putalpha(mask);save(im,tier+'/inner-bg',(14,14,14,14))
 save(rounded((268,58),dark,light,2,8),tier+'/name-plate',(12,12,12,12))
 save(rounded((264,36),'#0A121F',c,3,14),tier+'/shard-bar-bg',(16,16,16,16))
 im=rounded((256,28),c,light,2,10);save(im,tier+'/shard-bar-fill',(12,12,12,12))
 save(rounded((86,38),dark,light,2,9),tier+'/level-tag',(12,12,12,12))
 # Small ornament separate so 9-slice cannot deform it.
 im=canvas((96,52));dd=ImageDraw.Draw(im)
 if tier=='epic':
  dd.polygon([(48*3,4*3),(66*3,20*3),(48*3,44*3),(30*3,20*3)],fill=light,outline='#171023',width=4*3);dd.line([(48*3,7*3),(48*3,37*3)],fill=c,width=4*3)
 if tier=='legendary':
  pts=[(20,12),(35,23),(48,5),(61,23),(76,12),(69,42),(27,42)]
  dd.polygon([(x*3,y*3) for x,y in pts],fill=c,outline='#291C0B',width=4*3);dd.line((29*3,34*3,67*3,34*3),fill=light,width=3*3)
 save(im,tier+'/ornament')
# Neutral white ribbon, code tint; folded ends and shadow remain in texture grayscale.
im=canvas((600,100));d=ImageDraw.Draw(im)
for pts in [[(8,30),(90,24),(90,88),(8,90),(23,61)],[(592,30),(510,24),(510,88),(592,90),(577,61)]]:d.polygon([(x*3,y*3) for x,y in pts],fill='#888888',outline='#121720',width=4*3)
d.rounded_rectangle((55*3,8*3,545*3,78*3),radius=12*3,fill='#E2E2E2',outline='#10151E',width=5*3);d.line((70*3,17*3,530*3,17*3),fill='white',width=3*3)
save(im,'ribbon',(90,20,90,20))
save(rounded((970,1260),'#202B40','#080E19',7,32),'panel-frame',(40,40,40,40))
save(rounded((840,156),'#101A2A','#49617C',3,20),'stat-box',(24,24,24,24))
save(rounded((840,88),'#172338','#31445F',2,16),'flavor-box',(20,20,20,20))
save(rounded((840,80),'#0B1323','#8294B5',4,22),'shard-bar',(24,24,24,24))
save(rounded((824,64),'#FFFFFF','#C4C4C4',2,18),'shard-fill',(22,22,22,22))
for name,c in [('ready','#28BD78'),('poor','#647183'),('max','#E6AB2F')]:
 im=rounded((720,150),c,'#080F1D',6,25);d=ImageDraw.Draw(im);d.rounded_rectangle((15*3,12*3,705*3,42*3),radius=14*3,fill={'ready':'#7DE9AE','poor':'#97A4B2','max':'#FFE391'}[name]);d.line((24*3,133*3,696*3,133*3),fill={'ready':'#166846','poor':'#3D475B','max':'#91641B'}[name],width=7*3);save(im,'btn-upgrade-'+name,(32,40,32,40))
# Analytic soft pedestal ellipse, white RGB with meaningful alpha only.
w,h=600,230;y,x=np.mgrid[:h,:w];r=((x-299.5)/250)**2+((y-114.5)/58)**2;a=np.exp(-r*2)*.42+np.exp(-((np.sqrt(r)-.8)/.06)**2)*.7
rgba=np.full((h,w,4),255,dtype='uint8');rgba[:,:,3]=(np.clip(a,0,1)*255).astype('uint8');Image.fromarray(rgba).save(OUT/'pedestal-glow.png');BORDERS['pedestal-glow']=(0,0,0,0)
# Flat pedestal below portrait.
save(rounded((420,60),'#3D4D65','#0A1323',4,22),'pedestal',(26,24,26,24))
(OUT/'manifest.json').write_text(json.dumps({'rarities':list(PALETTES),'border_lbrt':BORDERS,'mythic':'not present in relic catalog; no invented tier','reference':'existing HomeChrome/SmallButtons language','generated_by':'native PIL vector construction for stretch-safe UI; no baked text'},indent=2))

def install():
 dest=ROOT/'Assets/_Project/Resources/RelicChrome066';template=(ROOT/'Assets/_Project/Resources/SmallButtons/navy.png.meta').read_text()
 for name,border in BORDERS.items():
  target=dest/(name+'.png');target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes((OUT/(name+'.png')).read_bytes());meta=Path(str(target)+'.meta')
  if not meta.exists():
   t=re.sub(r'^guid: .*$', 'guid: '+uuid.uuid4().hex,template,flags=re.M);t=re.sub(r'spriteBorder: \{[^}]+\}',f'spriteBorder: {{x: {border[0]}, y: {border[1]}, z: {border[2]}, w: {border[3]}}}',t);meta.write_text(t)
 for folder in [dest,*[p for p in dest.rglob('*') if p.is_dir()]]:
  meta=Path(str(folder)+'.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
if __name__=='__main__':install();print('Relic066 layered art built and installed; existing assets/GUID untouched.')
