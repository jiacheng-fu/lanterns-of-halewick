"""style_audit.py OUT_FOLDER : measures every sprite as it stands in the world and lines them all up beside a person.
Needs OUT_FOLDER/monsters.txt from StyleAudit.Dump. Run from Assets/RPG.
px: size of one pixel in the world against a person's (1 = the same). sat, lum: colour and light. dark: how much of the edge is dark outline. cols: number of colours. soft: how much of the edge is half see-through."""
import sys,glob,os,numpy as np
from PIL import Image,ImageDraw
O=sys.argv[1]; PPU=20; R=sys.argv[2] if len(sys.argv)>2 else 'Resources'; TO=sys.argv[3] if len(sys.argv)>3 else O; os.makedirs(TO,exist_ok=True); NEW={l.split()[0]:float(l.split()[4]) for l in open(R+'/done.txt')} if os.path.exists(R+'/done.txt') else {}
def cut(a): ys,xs=np.nonzero(a[...,3]>127); return a[ys.min():ys.max()+1,xs.min():xs.max()+1] if len(ys) else a
def measure(a):
    a=cut(a); m=a[...,3]>127; c=a[m][:,:3].astype(float)/255; mx,mn=c.max(1),c.min(1); lum=c@[.3,.59,.11]; p=np.pad(m,1); inner=p[:-2,1:-1]&p[2:,1:-1]&p[1:-1,:-2]&p[1:-1,2:]; e=m&~inner; el=(a[e][:,:3]/255.)@[.3,.59,.11]
    return dict(sat=((mx-mn)/np.maximum(mx,.01)).mean(),lum=lum.mean(),con=lum.std(),dark=(el<.25).mean(),cols=len(np.unique((a[m][:,:3]>>2).view([('',np.uint8)]*3))),soft=((a[...,3]>8)&(a[...,3]<248)).sum()/max(1,e.sum()))
def frame(p,cols,rows,c,r): im=np.array(Image.open(p).convert('RGBA')); h,w=im.shape[0]//rows,im.shape[1]//cols; return im[r*h:(r+1)*h,c*w:(c+1)*w]
def tinted(a,hexa): t=np.array([int(hexa[i:i+2],16) for i in (0,2,4)])/255; a=a.copy(); a[...,:3]=(a[...,:3]*t).astype(np.uint8); return a
L=[] # kind, name, picture, ppu
ref=[]
for p in sorted(glob.glob('Resources/Characters/*.png')):
    im=Image.open(p)
    if im.width%3 or im.height%4: continue
    ref.append((os.path.basename(p)[:-4],frame(p,3,4,1,2)))
for n,a in ref[::max(1,len(ref)//60)]: L.append(('person',n,a,PPU))
A=dict(cow=35,sheep=40,pig=41,dog=36,cat=48,camel=27,chicken=58)
for p in sorted(glob.glob(R+'/Animals/*.png')):
    n=os.path.basename(p)[:-4]; im=np.array(Image.open(p).convert('RGBA')); h,w=im.shape[0]//4,im.shape[1]//4; r=max(range(4),key=lambda r:cut(im[r*h:r*h+h,:w]).shape[1]); L.append(('animal',n,im[r*h:r*h+h,:w],20/NEW[n] if n in NEW else A[n.split('_')[0]]))
for p in sorted(glob.glob(R+'/Critters/*.png')): n,k=os.path.basename(p)[:-4].rsplit('_',1); L.append(('critter',n,frame(p,int(k),1,0,0),22))
for l in open(O+'/monsters.txt',encoding='utf-8'):
    id,name,spr,h,fill,foot,walk,tint,boss,rh,place=l.rstrip('\n').split('\t'); q=f'{R}/Monsters/{spr}.png'
    if spr[0]=='@': a=frame(f'Resources/Characters/{spr[1:]}.png',3,4,1,2)
    elif os.path.exists(q): a=np.array(Image.open(q).convert('RGBA'))
    else: print('no picture',id,spr); continue
    L.append(('boss' if boss=='boss' else 'monster',id,tinted(a,tint),a.shape[0]*float(fill)/float(h)))
rows=[]
for k,n,a,ppu in L:
    m=measure(a); c=cut(a); m.update(kind=k,name=n,px=PPU/ppu,high=c.shape[0]/ppu); rows.append(m)
with open(TO+'/sprites.txt','w') as f:
    for m in rows: f.write(f"{m['kind']:8}{m['name']:18} px {m['px']:.2f} high {m['high']:.2f} sat {m['sat']:.2f} lum {m['lum']:.2f} con {m['con']:.2f} dark {m['dark']:.2f} cols {m['cols']:4d} soft {m['soft']:.2f}\n")
for k in ('person','animal','critter','monster','boss'):
    q=[m for m in rows if m['kind']==k]; print(k,len(q),*(f"{x} {np.percentile([m[x] for m in q],10):.2f}/{np.median([m[x] for m in q]):.2f}/{np.percentile([m[x] for m in q],90):.2f}" for x in ('px','sat','lum','con','dark','cols','soft')))
Z=48 # points of the picture for each metre
def line(kind,out,per=1900):
    q=[l for l in L if l[0] in kind]; q.sort(key=lambda l:cut(l[2]).shape[0]/l[3]); me=ref[0]; X,rows_,cur=8,[],[]
    for l in q:
        c=cut(l[2]); w=max(int(c.shape[1]/l[3]*Z),62)
        if X+w>per and cur: rows_.append(cur); cur=[]; X=8
        if not cur: cur.append((8,('person','',me[1],PPU))); X=56
        cur.append((X,l)); X+=w+14
    rows_.append(cur); H=[max(int(cut(l[2]).shape[0]/l[3]*Z) for _,l in r)+30 for r in rows_]; s=Image.new('RGB',(per+20,sum(H)),(112,124,96)); d=ImageDraw.Draw(s); y=0
    for r,h in zip(rows_,H):
        for x,l in r: c=cut(l[2]); i=Image.fromarray(c).resize((max(1,round(c.shape[1]/l[3]*Z)),max(1,round(c.shape[0]/l[3]*Z))),0); s.paste(i,(x,y+h-16-i.height),i); d.text((x,y+h-14),f'{l[1][:11]} {PPU/l[3]:.2f}' if l[1] else 'person',fill=(255,255,170))
        y+=h
    s.save(f'{TO}/{out}.png'); print(out,s.size)
line(('person',),'people'); line(('animal','critter'),'animals'); line(('monster',),'monsters'); line(('boss',),'bosses')
