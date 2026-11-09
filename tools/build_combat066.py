#!/usr/bin/env python3
"""Cut generated sheets with shared geometry; replace noisy fade endpoints by deterministic fades.
Heal is reconstructed from rounded vector plus layers to keep its ground ring stationary.
"""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFilter
import numpy as np,json,uuid,re
ROOT=Path(__file__).resolve().parents[1];OUT=ROOT/'artsrc/vfx/combat-066';CHECK=ROOT/'chat/check';DEST=ROOT/'Assets/_Project/Resources/CombatVfx066';OUT.mkdir(parents=True,exist_ok=True);DEST.mkdir(parents=True,exist_ok=True)
SPECS={'melee':(5,256,4),'impact':(4,256,3),'crit':(6,320,4),'shield':(4,256,3)};clips={};proof={}
def faded(im,opacity,scale=1):
 out=Image.new('RGBA',im.size);a=im.copy()
 if scale!=1:a=a.resize((round(a.width*scale),round(a.height*scale)),Image.Resampling.LANCZOS)
 a.putalpha(a.getchannel('A').point(lambda x:round(x*opacity)));out.alpha_composite(a,((out.width-a.width)//2,(out.height-a.height)//2));return out
for kind,(count,side,clean) in SPECS.items():
 src=Image.open(OUT/(kind+'-source.png')).convert('RGBA');w,h=src.size;cells=[]
 # Equal native cell boundaries, one shared vertical registration for ALL frames.
 bounds=[]
 for i in range(clean):
  cell=src.crop((round(i*w/count),0,round((i+1)*w/count),h));arr=np.array(cell);alpha=Image.fromarray(arr[:,:,3]).filter(ImageFilter.MedianFilter(3));aa=np.array(alpha).astype(float)
  aa=np.clip((aa-50)/155,0,1)*255;arr[:,:,3]=aa.astype('uint8');cell=Image.fromarray(arr)
  if kind=='crit' and i==3:
   # Tiny left-edge island is the previous cell's ray tip, not this frame.
   ImageDraw.Draw(cell).rectangle((0,0,round(cell.width*.045),h),fill=(0,0,0,0))
  cells.append(cell)
  bounds.append(cell.getbbox())
 ymin=min(b[1] for b in bounds);ymax=max(b[3] for b in bounds);native=max(round(w/count),ymax-ymin)+32
 scale=(side-32)/native;frames=[]
 for cell in cells:
  a=cell.crop((0,ymin,cell.width,ymax));a=a.resize((round(a.width*scale),round(a.height*scale)),Image.Resampling.LANCZOS)
  im=Image.new('RGBA',(side,side));im.alpha_composite(a,((side-a.width)//2,(side-a.height)//2));frames.append(im)
 # Deliberately discard generated noisy end frames; inherit clean colors and fade in alpha.
 while len(frames)<count:
  remaining=count-len(frames);opacity=.42 if remaining>1 else .16
  frames.append(faded(frames[clean-1],opacity))
 clips[kind]=frames;proof[kind]={'source':kind+'-source.png','cells':count,'native_y_crop':[ymin,ymax],'common_scale':scale,'clean_frames_used':clean,'replaced_noisy_endpoints':count-clean,'pivot':[.5,.5]}
# Stable rounded plus symbol with three small signs actually rising; ground ring stays put.
def plus(size):
 im=Image.new('RGBA',(size*3,size*3));d=ImageDraw.Draw(im)
 # Draw outer union then inner union (no seams at the intersection).
 for inset,fill in [(0,'#125B37'),(5,'#61E848')]:
  a=(size*.35+inset)*3;b=(size*.65-inset)*3;l=(size*.08+inset)*3;r=(size*.92-inset)*3
  d.rounded_rectangle((a,l,b,r),radius=10*3,fill=fill);d.rounded_rectangle((l,a,r,b),radius=10*3,fill=fill)
 d.rounded_rectangle((size*.4*3,size*.16*3,size*.49*3,size*.36*3),radius=4*3,fill='#C0FF84');return im.resize((size,size),Image.Resampling.LANCZOS)
frames=[]
for f in range(6):
 im=Image.new('RGBA',(256,256));ring=Image.new('RGBA',im.size);d=ImageDraw.Draw(ring);opacity=round(220*(1-f/7))
 d.ellipse((46,192,210,226),outline=(29,126,60,opacity),width=7);d.ellipse((51,194,205,223),outline=(151,255,133,opacity),width=3);im.alpha_composite(ring)
 main=faded(plus(124),1-f*.11);im.alpha_composite(main,(66,82-f*3))
 for j,(x,y) in enumerate([(35,94),(105,60),(185,100)]):
  a=faded(plus(43),max(0,1-f*.15));im.alpha_composite(a,(x,y-f*(5+j)))
 frames.append(im)
clips['heal']=frames;proof['heal']={'vector_rebuild':'rounded colored plus layers, generated sheet is style reference; discard noisy fade art','size':256,'pivot':[.5,.5],'ground_ring':'stationary','small_pluses':3}
# Optional number backing. Not enabled in runtime to keep dense combat numbers uncluttered.
im=Image.new('RGBA',(384,192));ImageDraw.Draw(im).rounded_rectangle((6,6,378,186),radius=50,fill=(181,255,176,210),outline='#24633A',width=8);im.resize((128,64),Image.Resampling.LANCZOS).save(OUT/'heal-number-bg.png')
template=(ROOT/'Assets/_Project/Resources/SmallButtons/navy.png.meta').read_text()
for kind,frames in clips.items():
 for i,im in enumerate(frames):
  p=OUT/f'{kind}-{i}.png';im.save(p);target=DEST/p.name;target.write_bytes(p.read_bytes());meta=Path(str(target)+'.meta')
  if not meta.exists():meta.write_text(re.sub(r'^guid: .*$', 'guid: '+uuid.uuid4().hex,template,flags=re.M))
  assert im.getpixel((0,0))[3]==0 and im.getpixel((im.width-1,im.height-1))[3]==0
 for bg,name in [('#1B2440','navy'),('#607080','stone'),('#75B92E','grass')]:
  gif=[]
  for a in frames:
   c=Image.new('RGB',a.size,bg);c.paste(a,(0,0),a);gif.append(c)
  # Show hit then a brief empty gap; each displayed effect frame is 83ms (~12fps).
  blank=Image.new('RGB',frames[0].size,bg);gif += [blank]*4
  gif[0].save(CHECK/f'066-{kind}-{name}.gif',save_all=True,append_images=gif[1:],duration=83,loop=0)
meta=Path(str(DEST)+'.meta')
if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
(OUT/'manifest.json').write_text(json.dumps(proof,indent=2))
# Individual frame proof on grass; no double crop, no adjacent-frame bleed.
im=Image.new('RGB',(1440,5*268),'#75B92E');d=ImageDraw.Draw(im)
for row,(kind,frames) in enumerate(clips.items()):
 d.text((12,row*268+8),kind.upper(),fill='white')
 for col,a in enumerate(frames):
  a=a.copy();a.thumbnail((218,218));im.paste(a,(col*238+10,row*268+35),a)
im.save(CHECK/'066-vfx-sheet.png')
print('Combat066:',{k:len(v) for k,v in clips.items()})
