#!/usr/bin/env python3
"""Offline layout proof using real game sprites/fonts and new layers; not a Unity screenshot."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageColor
import re,json
ROOT=Path(__file__).resolve().parents[1];ART=ROOT/'artsrc/ui/relic-066';CHECK=ROOT/'chat/check'
FONT=ROOT/'Assets/_Project/Resources/Fonts/LilitaOne-Regular.ttf'
BODY=ROOT/'Assets/_Project/Resources/Fonts/Fredoka-SemiBold.ttf'
PALETTES={'common':'#8290A4','rare':'#3A8EF0','epic':'#9A4DFF','legendary':'#FFC233'}
guid={}
for p in (ROOT/'Assets/_Project').rglob('*.png.meta'):
 m=re.search(r'^guid: (\w+)',p.read_text(),re.M)
 if m:guid[m[1]]=Path(str(p)[:-5])
items=[]
s=(ROOT/'Assets/_Project/Data/TreasureDatabase.asset').read_text()
for block in s.split('  - Id: ')[1:]:
 name=re.search(r'DisplayName: "?([^\n"]+)',block)[1];tier=int(re.search(r'Tier: (\d+)',block)[1]);g=re.search(r'Icon:.*guid: (\w+)',block)[1]
 items.append({'name':name,'tier':tier,'icon':guid.get(g)})
def art(name):return Image.open(ART/(name+'.png')).convert('RGBA')
def paste(canvas,im,xy,size=None,tint=None):
 im=im.copy()
 if size:im=im.resize(size,Image.Resampling.LANCZOS)
 if tint:
  r,g,b=ImageColor.getrgb(tint);import numpy as np
  a=np.array(im);a[:,:,:3]=(a[:,:,:3].astype(float)*[r/255,g/255,b/255]).astype('uint8');im=Image.fromarray(a)
 canvas.alpha_composite(im,xy)
def label(im,txt,xy,size=38,color='white',body=False,anchor='mm'):
 d=ImageDraw.Draw(im);font=ImageFont.truetype(str(BODY if body else FONT),size);d.text(xy,txt,font=font,fill=color,anchor=anchor,stroke_width=1,stroke_fill='#101828')
def icon(im,path,xy,size):
 if not path:return
 a=Image.open(path).convert('RGBA')
 bounds={}
 for line in (ROOT/'Assets/_Project/Resources/UiSpriteBounds.txt').read_text().splitlines():
  parts=line.split()
  if len(parts)==5:bounds[parts[0]]=list(map(float,parts[1:]))
 if Path(path).stem in bounds:
  x0,y0,x1,y1=bounds[Path(path).stem];a=a.crop((round(x0*a.width),round((1-y1)*a.height),round(x1*a.width),round((1-y0)*a.height)))
 else:a=a.crop(a.getbbox())
 a.thumbnail((size,size),Image.Resampling.LANCZOS);paste(im,a,(xy[0]-a.width//2,xy[1]-a.height//2))
def card(tier,item):
 im=Image.new('RGBA',(300,340));paste(im,art(tier+'/inner-bg'),(18,18));paste(im,art(tier+'/name-plate'),(16,214));paste(im,art(tier+'/frame'),(0,0));icon(im,item['icon'],(150,116),160)
 paste(im,art(tier+'/level-tag'),(19,16));label(im,'Lv.4',(62,35),26);label(im,item['name'],(150,242),24)
 paste(im,art(tier+'/shard-bar-bg'),(18,282));paste(im,art(tier+'/shard-bar-fill'),(22,286));label(im,'53 / 5',(150,300),24)
 paste(im,art(tier+'/ornament'),(102,-5));icon(im,ROOT/'Assets/_Project/Resources/Badges/upgrade.png',(264,34),44)
 return im
im=Image.new('RGBA',(1420,1100),'#1B2440')
for row,bg in enumerate(['#1B2440','#607080']):
 ImageDraw.Draw(im).rectangle((0,row*550,1420,row*550+550),fill=bg)
 for i,tier in enumerate(PALETTES):
  x=20+i*350;y=row*550;label(im,tier.upper(),(x+150,y+35),30)
  item=next(e for e in items if e['tier']==i);paste(im,art('ribbon'),(x,y+65),(300,60),PALETTES[tier]);label(im,tier.upper(),(x+150,y+90),26);paste(im,card(tier,item),(x,y+150))
im.convert('RGB').save(CHECK/'066-relic-frames.png')
# Before/after same actual old tile vs layered rarity card, shown on both backgrounds.
im=Image.new('RGBA',(1420,1020),'#1B2440');old=Image.open(ROOT/'Assets/_Project/Resources/RosterTilesV1/tile-common.png').convert('RGBA')
for row,bg in enumerate(['#1B2440','#607080']):
 ImageDraw.Draw(im).rectangle((0,row*510,1420,row*510+510),fill=bg)
 for col,tier in enumerate(PALETTES):
  x=20+col*350;y=row*510;label(im,'OLD    /    '+tier.upper(),(x+150,y+30),22)
  item=next(e for e in items if e['tier']==col);paste(im,old,(x,y+80),(135,151));icon(im,item['icon'],(x+68,y+140),80)
  paste(im,card(tier,item),(x+152,y+80),(150,170));label(im,'Current tile / proposed layers',(x+152,y+290),19,body=True)
im.convert('RGB').save(CHECK/'066-relic-before-after.png')
# Native1125x2436 artboards; dynamic panelheight1210 for one stat, as runtime.
pages=[]
for tier,idx in [('common',0),('epic',2),('legendary',3)]:
 item=next(e for e in items if e['tier']==idx);page=Image.new('RGBA',(1125,2436),'#1B2440');ph=1210;px=77;py=(2436-ph)//2
 paste(page,art('panel-frame'),(px,py),(970,ph));paste(page,art('ribbon'),(px+125,py-20),(720,120),PALETTES[tier]);label(page,tier.upper(),(px+485,py+40),46)
 icon(page,ROOT/'Assets/_Project/Resources/Glyphs/close.png',(px+887,py+78),80)
 paste(page,art('pedestal-glow'),(px+185,py+245),(600,200),PALETTES[tier]);paste(page,art('pedestal'),(px+275,py+335),(420,60))
 icon(page,item['icon'],(px+485,py+235),260)
 icon(page,ROOT/'Assets/_Project/Resources/Glyphs/back.png',(px+95,py+275),70);icon(page,ROOT/'Assets/_Project/Resources/Glyphs/next.png',(px+875,py+275),70)
 label(page,item['name'],(px+485,py+440),52);label(page,'Lv.4',(px+360,py+522),46);icon(page,ROOT/'Assets/_Project/Resources/Glyphs/next.png',(px+485,py+520),40);label(page,'Lv.5',(px+610,py+522),46,'#61EE80')
 paste(page,art('shard-bar'),(px+65,py+580));paste(page,art('shard-fill'),(px+73,py+588),tint=PALETTES[tier]);label(page,'Shards    53 / 5',(px+485,py+620),44)
 icon(page,ROOT/'Assets/_Project/Resources/Anim/Chest/shard.png',(px+125,py+620),48)
 paste(page,art('stat-box'),(px+65,py+690),(840,150));icon(page,ROOT/'Assets/_Project/Resources/StatIcons/atk.png',(px+135,py+765),75)
 label(page,'All allies',(px+310,py+740),30,body=True);label(page,'Attack',(px+310,py+787),32)
 label(page,'+3.9%',(px+550,py+765),40);icon(page,ROOT/'Assets/_Project/Resources/Glyphs/next.png',(px+675,py+765),32);label(page,'+4.2%',(px+785,py+765),40,'#61EE80')
 paste(page,art('flavor-box'),(px+65,py+868));label(page,'Passive bonuses apply to all allies.',(px+485,py+895),28,body=True);label(page,'Collect shards and gold to strengthen this relic.',(px+485,py+930),28,body=True)
 state={'common':'ready','epic':'poor','legendary':'max'}[tier];paste(page,art('btn-upgrade-'+state),(px+125,py+990),(720,150))
 if state=='max':label(page,'MAX',(px+485,py+1065),64)
 else:icon(page,ROOT/'Assets/_Project/Resources/HomeChrome/coin.png',(px+295,py+1065),76);label(page,'4,000',(px+540,py+1065),64,'#FF5C52' if state=='poor' else 'white')
 label(page,'OFFLINE LAYOUT PROOF - not Unity capture',(562,2330),28,body=True)
 page.convert('RGB').save(CHECK/f'066-panel-{tier}-1125.png');pages.append(page)
strip=Image.new('RGB',(3375,2436))
for i,page in enumerate(pages):strip.paste(page,(i*1125,0))
strip.save(CHECK/'066-relic-panel-mock.png')
# Price state proof isolated to make affordability/MAX distinction legible.
im=Image.new('RGBA',(840,650),'#1B2440')
for i,state in enumerate(['ready','poor','max']):
 paste(im,art('btn-upgrade-'+state),(60,25+i*205));label(im,'MAX' if state=='max' else '4,000',(420,100+i*205),64,'#FF5C52' if state=='poor' else 'white')
im.convert('RGB').save(CHECK/'066-upgrade-states.png')
print('Relic066 preview boards generated with real sprites and game fonts.')
