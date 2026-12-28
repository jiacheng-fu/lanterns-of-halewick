"""Pictures, move effects and sounds of the weapon families (Scripts/Arms.cs).
Run from the project folder: python Tools/make_arms_art.py <folder with the icons of 7Soul1's CC0 pack>
Swords, spears, axes, knives and books come from that pack. Crossbows, bells, censers, wands, every effect and every sound are made here."""
import numpy as np, math, os, sys, wave
from PIL import Image, ImageDraw
R='Assets/RPG/Resources/'; P=sys.argv[1]; os.makedirs(R+'Icons/hold',exist_ok=True)
OUT=(24,18,26,255)
def pack(n): return Image.open(f'{P}/{n}.png').convert('RGBA')
def put(n,im): im.save(R+f'Icons/{n}.png')
def rim(im,c=OUT):
    """a dark line round a shape, as on every other icon"""
    a=np.array(im); m=a[...,3]>0; g=np.zeros_like(m)
    for dy,dx in ((1,0),(-1,0),(0,1),(0,-1)): s=np.roll(m,(dy,dx),(0,1)); s[0 if dy>0 else -1 if dy<0 else slice(None), 0 if dx>0 else -1 if dx<0 else slice(None)]=False; g|=s
    a[g&~m]=c; return Image.fromarray(a)
def small(big,n,m=None):
    """a large flat drawing made small, each pixel taking the colour it has most of, so edges stay hard"""
    a=np.array(big); h,w=a.shape[:2]; k=w//n; m=h//k; o=np.zeros((m,n,4),np.uint8)
    for y in range(m):
        for x in range(n):
            c=a[y*k:y*k+k,x*k:x*k+k].reshape(-1,4); s=c[c[:,3]>0]
            if len(s)*2>=len(c): v,q=np.unique(s,axis=0,return_counts=True); o[y,x]=v[q.argmax()]
    return Image.fromarray(o)
def tint(im,f):
    a=np.array(im).astype(float); m=a[...,3]>0; dark=a[...,:3].sum(2)<110; b=f(a[...,:3].copy()); a[...,:3]=np.where((m&~dark)[...,None],np.clip(b,0,255),a[...,:3]); return Image.fromarray(a.astype(np.uint8))
def grey(a): return a.mean(2,keepdims=True)

# ------------------------------------------------------------------ from the pack
COPY={'great1':'W_Sword007','greatbar':'W_Sword022','great3':'W_Sword015','great4':'W_Sword018','spear1':'W_Spear008','spear2':'W_Spear004','spearfork':'W_Spear007','spear4':'W_Spear011',
 'tome2':'W_Book06','tome3':'W_Book07','tomebuild':'W_Book02','tome4':'W_Book04'}
for n,s in COPY.items(): im=pack(s); put(n,im)
put('greatbar',tint(pack('W_Sword022'),lambda a:grey(a)*np.array([1.12,.92,.82])))
put('spearfork',tint(pack('W_Spear007'),lambda a:np.where(grey(a)>135,grey(a)*np.array([.62,.98,.92]),a)))
def shift(im,dx,dy,w=34): o=Image.new('RGBA',(w,w)); o.alpha_composite(im.crop((max(0,-dx),max(0,-dy),im.width,im.height)),(max(0,dx),max(0,dy))); return o
AXES={'axes1':('W_Axe001',None),'axescrow':('W_Axe007',lambda a:grey(a)*np.array([.62,.6,.86])),'axes3':('W_Axe006',None),'axes4':('W_Axe013',lambda a:np.where((a[...,2:]>a[...,:1])|(np.ptp(a,axis=2,keepdims=True)<34),grey(a)*np.array([.72,1.0,1.18]),a))}
for n,(s,f) in AXES.items():
    im=pack(s); im=tint(im,f) if f else im; k=im.resize((26,26),0) if False else im.crop(im.getbbox()); put('hold/'+n,im)
    two=Image.new('RGBA',(34,34)); b=im.transpose(Image.FLIP_LEFT_RIGHT); two.alpha_composite(shift(b,2,2)); two.alpha_composite(shift(im,-2,2)); put(n,two)
KN={'knives2':('W_Dagger005',None),'knives3':('W_Dagger007',lambda a:np.where(a[...,2:]>a[...,:1],grey(a)*np.array([.7,1.15,.62]),a)),'knivesfive':('W_Dagger021',None),'knives4':('W_Dagger017',None)}
for n,(s,f) in KN.items():
    im=pack(s); im=tint(im,f) if f else im; put('hold/'+n,im); im=im.crop(im.getbbox()); s0=min(1,23/max(im.size)); im=im.resize((max(1,round(im.width*s0)),max(1,round(im.height*s0))),0) if s0<1 else im; three=Image.new('RGBA',(34,34)); w,h=im.size
    for dx,dy in ((11,0),(0,11),(5,5)): three.alpha_composite(im,(min(34-w,dx),min(34-h,dy)))
    put(n,three)

# ------------------------------------------------------------------ drawn here: everything points up and to the left, like the pack
K=8
def canvas(w=34,h=34): im=Image.new('RGBA',(w*K,h*K)); return im,ImageDraw.Draw(im)
def along(u,v,cx=17,cy=17,ang=135):   # u along the weapon towards its head, v across it
    a=math.radians(ang); return ((cx+u*math.cos(a)-v*math.sin(a))*K,(cy-u*math.sin(a)-v*math.cos(a))*K)
def poly(d,pts,c,**k): d.polygon([along(u,v,**k) for u,v in pts],fill=c+(255,))
def disc(d,u,v,r,c,**k): x,y=along(u,v,**k); d.ellipse((x-r*K,y-r*K,x+r*K,y+r*K),fill=c+(255,))
WOODS=((92,58,38),(146,98,58),(190,138,84)); IRON=((78,80,98),(136,142,164),(206,214,230))
def stick(d,a,b,t,c,**k): poly(d,[(a,-t),(b,-t),(b,t),(a,t)],c[1],**k); poly(d,[(a,0.2*t),(b,.2*t),(b,t),(a,t)],c[2],**k); poly(d,[(a,-t),(b,-t),(b,-.45*t),(a,-.45*t)],c[0],**k)
def wand(n,shaft,gem,kind):
    im,d=canvas(); stick(d,-19,9,1.35,shaft); poly(d,[(-19,-2),(-16,-2),(-16,2),(-19,2)],shaft[0])
    if kind=='leaf':
        disc(d,11,0,3.3,gem[1]); disc(d,12,.8,1.7,gem[2]); poly(d,[(5,1),(10,7),(12,5.5),(8,1)],(82,146,70)); poly(d,[(3,-1),(5,-7),(8,-6.5),(6,-1)],(58,112,58))
    elif kind=='ice': poly(d,[(6,-3.4),(12,-3),(19,0),(12,3),(6,3.4)],gem[1]); poly(d,[(6,.4),(12,.2),(19,0),(12,3),(6,3.4)],gem[2]); poly(d,[(4,-5),(8,-3),(7,3),(4,5)],gem[0])
    elif kind=='glass': disc(d,12,0,5,gem[0]); disc(d,12,0,3.9,gem[1]); disc(d,13.4,1.4,1.6,gem[2]); poly(d,[(6,-3.4),(8.4,-3.4),(8.4,3.4),(6,3.4)],(214,168,82))
    else:
        for i in range(5): a=i*72; x,y=11,0; poly(d,[(x+7.6*math.cos(math.radians(a)),7.6*math.sin(math.radians(a))),(x+3*math.cos(math.radians(a+40)),3*math.sin(math.radians(a+40))),(x+3*math.cos(math.radians(a-40)),3*math.sin(math.radians(a-40)))],gem[1])
        disc(d,11,0,3.6,gem[1]); disc(d,11.6,.7,2,gem[2]); poly(d,[(-4,1),(6,1),(2,5.5)],gem[0])
    put(n,rim(small(im,34)))
wand('wand2',WOODS,((70,120,60),(214,176,86),(255,232,160)),'leaf'); wand('wandicicle',((72,84,120),(120,140,184),(178,200,232)),((84,140,214),(150,212,248),(232,250,255)),'ice')
wand('wand3',((74,56,92),(124,96,150),(172,144,196)),((66,96,120),(140,196,206),(240,255,255)),'glass'); wand('wand4',((60,52,98),(98,88,156),(150,140,210)),((250,150,70),(255,206,84),(255,248,196)),'star')
def bow(d,arm,steel,glow=None,**k):
    stick(d,-15,9,1.9,arm,**k); poly(d,[(-15,-3.6),(-8,-2),(-8,2),(-15,1)],arm[0],**k); poly(d,[(-6,-1.5),(-4,-1.5),(-5.6,-5.4),(-7,-5)],steel[0],**k)
    n=14; o=[]; i_=[]
    for q in range(n+1): v=-12+24*q/n; u=10-(v/12)**2*7; o.append((u+1.3,v)); i_.append((u-1.4,v))
    poly(d,o+i_[::-1],steel[1],**k); poly(d,o+[(u-1.1,v) for u,v in o[::-1]],steel[2],**k)
    for s in (-1,1): poly(d,[(3.4,s*12),(3.9,s*12.3),(-3.6,s*.6),(-4.4,0)],(226,220,206),**k)
    poly(d,[(-4,-.6),(13,-.6),(13,.6),(-4,.6)],(226,206,150),**k); poly(d,[(12,-2),(17,0),(12,2)],glow or steel[2],**k)
CB={'cross2':(WOODS,IRON,None),'cross3':(((104,64,34),(170,112,54),(222,168,92)),((132,84,38),(206,146,62),(250,214,128)),None),'crosstooth':(((44,54,70),(74,92,112),(120,146,160)),((120,116,104),(196,190,168),(246,242,222)),(246,242,222)),'cross4':(((66,34,40),(118,52,52),(176,86,74)),((60,62,80),(110,116,142),(196,206,226)),(255,150,70))}
for n,(a,s,g) in CB.items():
    im,d=canvas(); bow(d,a,s,g,ang=135); put(n,rim(small(im,34))); im,d=canvas(36,28); bow(d,a,s,g,ang=0,cx=17,cy=14); put('hold/'+n,rim(small(im,36)))
def bell(n,metal,grip,extra=None):
    im,d=canvas(); along.__defaults__=(19,19,135); stick(d,-17,-3,1.9,grip); disc(d,-17,0,2.4,grip[0]); poly(d,[(-5,-2.6),(-3,-2.6),(-3,2.6),(-5,2.6)],metal[0])
    q=[(-3.6,2.6),(-2.4,5),(.4,6.6),(5,7.2),(8.4,7.8),(10.6,9),(12,10.8),(13.4,10.8)]; body=[(u,-v) for u,v in q]+q[::-1]; poly(d,body,metal[1]); poly(d,[(u,v*.28) for u,v in q]+q[::-1],metal[2]); poly(d,[(u,-v) for u,v in q]+[(u,-v*.62) for u,v in q[::-1]],metal[0])
    poly(d,[(8,-7.6),(9.2,-8.2),(9.2,8.2),(8,7.6)],metal[0]); disc(d,14.6,0,2.4,extra or metal[0]); along.__defaults__=(17,17,135); put(n,rim(small(im,34)))
bell('bell2',((132,82,34),(204,140,56),(250,206,112)),WOODS); bell('bellmire',((52,84,70),(92,140,104),(160,206,146)),((58,44,40),(92,72,60),(130,106,84)),(226,190,96)); bell('bell4',((88,112,150),(154,186,216),(236,248,255)),((56,64,100),(94,108,156),(142,160,206))); bell('bellsnuff',((34,28,44),(66,56,80),(118,104,136)),((98,34,40),(158,56,52),(214,100,74)),(255,150,60))
def censer(d,metal,glow,cx,cy,k=1):
    q=dict(cx=cx,cy=cy,ang=90); poly(d,[(6*k,-2*k),(9*k,-1*k),(9*k,1*k),(6*k,2*k)],metal[1],**q); poly(d,[(3*k,-6*k),(6*k,-2.6*k),(6*k,2.6*k),(3*k,6*k)],metal[2],**q); poly(d,[(-4*k,-5.6*k),(3*k,-6*k),(3*k,6*k),(-4*k,5.6*k)],glow[1],**q); disc(d,-.6*k,0,3.2*k,glow[2],**q)
    for v in (-5.6,-1.9,1.9,5.6): poly(d,[(-4*k,(v-.75)*k),(3*k,(v-.75)*k),(3*k,(v+.75)*k),(-4*k,(v+.75)*k)],metal[0],**q)
    poly(d,[(-4*k,-6.4*k),(-4*k,6.4*k),(-7*k,3.6*k),(-7*k,-3.6*k)],metal[1],**q); poly(d,[(-7*k,-3*k),(-7*k,3*k),(-9*k,1.4*k),(-9*k,-1.4*k)],metal[0],**q)
CE={'censer2':(((118,72,32),(188,128,56),(244,200,110)),((250,150,60),(255,198,96),(255,246,200))),'censer3':(((70,72,92),(126,132,156),(204,212,230)),((230,120,50),(255,176,84),(255,240,190))),'censerthirst':(((126,58,34),(196,98,48),(244,168,92)),((60,160,170),(110,214,206),(226,255,240))),'censer4':(((52,72,110),(98,136,182),(196,226,246)),((90,200,150),(150,244,190),(240,255,236)))}
for n,(m,g) in CE.items():
    im,d=canvas(); stick(d,-15,-1,1.5,WOODS,cx=20,cy=12,ang=-32)
    for i in range(7): x=6+i*1.05; y=4.6+i*1.7; 
    for i in range(8): t=i/7; x,y=(7.4+t*5.6)*K,(5+t*8.4)*K; d.ellipse((x-1.1*K,y-1.1*K,x+1.1*K,y+1.1*K),fill=(m[2] if i%2 else m[0])+(255,))
    censer(d,m,g,14,22,1.12); put(n,rim(small(im,34)))
    im,d=canvas(20,24); censer(d,m,g,10,12,1); put('hold/'+n,rim(small(im,20)))
c=Image.new('RGBA',(3,24)); px=c.load()
for y in range(24):
    if y%4<3: px[1,y]=(236,206,138,255); px[0,y]=px[2,y]=(96,62,40,255) if y%4==1 else (0,0,0,0)
put('hold/chain',c)
BK={'tome2':((176,60,48),(120,34,40)),'tome3':((74,118,190),(44,72,132)),'tomebuild':((206,164,72),(140,98,44)),'tome4':((92,74,104),(54,44,66))}
for n,(c1,c2) in BK.items():   # lying open in the air
    im,d=canvas(28,20); k=dict(cx=14,cy=10,ang=90)
    for s in (-1,1):
        poly(d,[(-6,0),(-3,s*12),(6,s*12),(3,0)],c2,**k); poly(d,[(-4.6,0),(-1.6,s*11),(7.4,s*11),(4.6,0)],(238,224,190) if s<0 else (216,196,156),**k)
        for q in range(3): poly(d,[(2.6-q*2.3,s*2.4),(4.4-q*2.3,s*9),(3.6-q*2.3,s*9),(1.8-q*2.3,s*2.4)],(150,118,92),**k)
    poly(d,[(-6,-.8),(4.6,-.8),(4.6,.8),(-6,.8)],c1,**k); put('hold/'+n,rim(small(im,28)))

# ------------------------------------------------------------------ effects
def grid(w,h): y,x=np.mgrid[0:h,0:w]; return x-w/2+.5,h/2-.5-y
def ramp(v,cols):
    v=np.asarray(v); out=np.zeros(v.shape+(4,),np.uint8); n=len(cols)
    for i,c in enumerate(cols): out[(v>i/n)&(v<=(i+1)/n+(1 if i==n-1 else 0))]=c+(255,)
    return Image.fromarray(out)
def save(name,frames): w,h=frames[0].size; im=Image.new('RGBA',(w*len(frames),h)); [im.paste(f,(i*w,0)) for i,f in enumerate(frames)]; im.save(R+f'Fx/{name}_{len(frames)}.png')
def noise(w,h,s,seed):
    r=np.random.RandomState(seed).rand(h//s+3,w//s+3); y,x=np.mgrid[0:h,0:w]/s; xi=x.astype(int); yi=y.astype(int); fx=x-xi; fy=y-yi; fx=fx*fx*(3-2*fx); fy=fy*fy*(3-2*fy)
    return (r[yi,xi]*(1-fx)+r[yi,xi+1]*fx)*(1-fy)+(r[yi+1,xi]*(1-fx)+r[yi+1,xi+1]*fx)*fy
WHITE=[(120,120,150),(190,190,215),(235,235,250),(255,255,255)]; STEEL=[(58,60,92),(116,128,164),(196,210,236),(255,255,255)]; EMBER=[(150,44,34),(228,96,44),(255,186,92),(255,246,206)]; VIO=[(94,52,160),(150,96,226),(206,160,255),(250,236,255)]; BRONZE=[(150,92,40),(222,160,70),(255,216,130),(255,250,220)]; GOLD=[(196,122,48),(246,186,84),(255,226,144),(255,250,222)]
def arc(w,r0,thick,a0,a1,fade,cols=WHITE,squash=1,rag=0,seed=1):
    x,y=grid(w,w); y=y/squash; r=np.hypot(x,y); a=np.degrees(np.arctan2(y,x)); span=a1-a0; t=((a-a0)*np.sign(span))%360/abs(span); t=np.where(t<=1,t,-1); th=thick*np.sin(np.clip(t,0,1)*np.pi*.55)**1.3; d=np.abs(r-(r0-th*.5)); v=np.where((t>=0)&(d<th/2+.01),(1-d/(th/2+.01))*.55+t*.6-fade,-1)
    if rag: v=np.where(noise(w,w,4,seed)<rag*(1.15-t),-1,v)
    return ramp(v,cols)
save('cleave',[arc(104,46,21,165,165-s,f,STEEL,1,g,3) for s,f,g in ((80,0,0),(190,0,0),(255,.02,.1),(270,.2,.3),(275,.4,.5),(278,.6,.75))])   # a broad, heavy sweep
save('chop',[arc(60,25,8,120,120-s,f,EMBER) for s,f in ((90,0),(170,0),(200,.18),(205,.42),(206,.7))])   # small and quick
def pierce(i,w=136,h=36):   # long and thin, with a ring where the point goes through
    x,y=grid(w,h); L=(30,66,66,66,60)[i]; t=(-66,-66,-30,6,34)[i]; u=(x-t)/(L-t+.01); th=np.clip(6*np.sqrt(np.clip(u,0,1))*(1-np.clip(u,0,1)**7),0,9)*(1,1,.75,.5,.3)[i]; v=np.where((x>t)&(x<L)&(np.abs(y)<th),1.05-np.abs(y)/(th+.01)*.85-(0,0,.12,.3,.5)[i],-1.)
    for s in (-1,1): v=np.where((x>t+8)&(x<L-22-6*i)&(np.abs(y-s*(8+i*1.2))<.9)&(i<4),.45-.08*i,v)
    if 0<i<5: rx,ry=3+i*1.6,6+i*2.4; e=np.hypot((x-44)/rx,y/ry); v=np.where((e<1)&(e>.74),np.maximum(v,.8-.16*i),v)
    return ramp(v,WHITE)
save('pierce',[pierce(i) for i in range(5)])
def crack(i,w=128):   # the ground gives way: lies flat
    x,y=grid(w,w); r=np.hypot(x,y); a=np.arctan2(y,x); k=(.45,.85,1,1,1,1,1)[i]; v=np.full((w,w),-1.); rs=np.random.RandomState(9)
    for q in range(11):
        b=q*2*math.pi/11+rs.uniform(-.2,.2); L=rs.uniform(38,60)*k; bend=rs.uniform(-.25,.25)+np.sin(r*.22+q)*.07; d=np.abs((a-b-bend*r/60+np.pi)%(2*np.pi)-np.pi)*r; th=5.6*(1-r/L); v=np.where((r<L)&(d<th),np.clip(1-d/(th+.01)*.6-i*.09,.05,1),v)
    v=np.where(r<9*k,1-i*.12,v); n=noise(w,w,4,5); v=np.where(n<max(0,i-3)*.3,-1,v); return ramp(v,[(70,46,40),(128,82,60),(226,160,96),(255,236,190)])
save('crack',[crack(i) for i in range(7)])
def zip(i,w=30,h=16):   # one quick bolt of a wand
    x,y=grid(w,h); r=np.hypot(x-7,y); s=np.maximum(0,1-(np.abs(x-7)*np.abs(y)+.4*r)/(5+i%2*2)); t=np.where((x<8)&(x>-14+i*2),(1-np.abs(y-np.sin(x*.7+i*2)*1.2)/(2.6*(x+15)/22+.01))*.75,-1); return ramp(np.where(np.maximum(s,t)>.05,np.maximum(s,t),-1),VIO)
save('zip',[zip(i) for i in range(3)])
def pages(i,w=72,h=72):   # loose leaves going round
    px=Image.new('RGBA',(w*4,h*4)); d=ImageDraw.Draw(px); k=i/7
    for q in range(7):
        a=q*2*math.pi/7+i*.62; r=(10+17*min(1,k*1.6))*4; cx=w*2+math.cos(a)*r; cy=h*2+math.sin(a)*r*.42-(k*30+q%3*7-6)*4; b=a*1.7+i*.5; W,H=5.5*4,4*4*abs(math.cos(b*.9))+4
        if i>5 and q%2: continue
        c=[(cx+W*math.cos(b)-H*math.sin(b)*s1*s2,cy+W*math.sin(b)*.6*s1+H*math.cos(b)*s2) for s1,s2 in ((1,1),(1,-1))]+[(cx-W*math.cos(b),cy-W*math.sin(b)*.6-H*math.cos(b)),(cx-W*math.cos(b),cy-W*math.sin(b)*.6+H*math.cos(b))]; d.polygon(c,fill=((250,240,212,255) if math.sin(a)>0 else (206,186,150,255)))
    return rim(small(px,w),(110,80,66,255))
save('pages',[pages(i) for i in range(8)])
def quarrel():
    im,d=canvas(44,11); k=dict(cx=22,cy=5.5,ang=0); stick(d,-16,12,1.5,WOODS,**k); poly(d,[(11,-3.4),(21,0),(11,3.4),(13,0)],(214,222,236),**k); poly(d,[(11,-3.4),(21,0),(13,0)],(140,150,176),**k)
    for s in (-1,1): poly(d,[(-19,s*4),(-14,s*4),(-10,s*1),(-16,s*1)],(196,66,54),**k)
    return rim(small(im,44))
save('quarrel',[quarrel()])
def knife(i):
    im,d=canvas(24,24); k=dict(cx=12,cy=12,ang=-i*90+20); poly(d,[(-1,-2.2),(6,-2.2),(11,0),(6,1.6),(-1,1.6)],(214,224,240),**k); poly(d,[(-1,-2.2),(6,-2.2),(11,0),(-1,-.4)],(142,154,184),**k); poly(d,[(-2,-3.4),(-.6,-3.4),(-.6,3.4),(-2,3.4)],(214,164,78),**k); poly(d,[(-9,-1.4),(-2,-1.4),(-2,1.4),(-9,1.4)],(112,70,48),**k); return rim(small(im,24))
save('knife',[knife(i) for i in range(4)])
def toll(i,w=136,h=136):   # what a bell does to the air
    x,y=grid(w,h); r=np.hypot(x,y); v=np.full((h,w),-1.)
    for q in range(3):
        R0=(i+1.4)*9.5-q*9; th=(3.6,2.6,1.8)[q]*(1-i*.09)
        if R0>4: d=np.abs(r-R0-np.sin(np.arctan2(y,x)*10+i)*.8); v=np.where(d<th,np.maximum(v,1-d/th*.5-q*.2-i*.09),v)
    return ramp(v,BRONZE)
save('toll',[toll(i) for i in range(6)])
def incense(i,w=64,h=64):   # a warm breath of smoke
    x,y=grid(w,h); n=noise(w,h*2,9,61)[i*5:i*5+h]*.6+noise(w,h*2,4,62)[i*8:i*8+h]*.4; R0=12+i*3.4; r=np.hypot(x,(y-i*1.5)*1.1); v=1.1-r/R0+(n-.5)*1.1-i*.09; v=np.where(n<i*.11,-1,v); return ramp(np.where(v>.08,v,-1),GOLD)
save('incense',[incense(i) for i in range(7)])
def halo(i,w=160):   # the light round a censer, lying on the ground
    x,y=grid(w,w); r=np.hypot(x,y); a=np.degrees(np.arctan2(y,x)); v=np.where((np.abs(r-75)<2),.6,-1.); v=np.where((np.abs(r-69)<1.2)&((a+i*7.5)%30<17),.4,v)
    for q in range(12): b=math.radians(q*30+i*7.5); d=np.hypot(x-math.cos(b)*75,y-math.sin(b)*75); v=np.where(d<3.6,.95,v)
    return ramp(v,GOLD)
save('halo',[halo(i) for i in range(4)])

# ------------------------------------------------------------------ sounds
SR=44100
def sound(n,s,peak=.8): s=s/np.abs(s).max()*peak; f=min(400,len(s)//8); s[-f:]*=np.linspace(1,0,f); w=wave.open(R+f'Audio/Sfx/{n}.wav','wb'); w.setparams((1,2,SR,0,'NONE','')); w.writeframes((s*32000).astype('<i2').tobytes()); w.close()
def T(d): return np.arange(int(SR*d))/SR
rs=np.random.RandomState(4)
def low(x,k): return np.convolve(x,np.ones(k)/k,'same')
def ding(f,d,parts): t=T(d); return sum(g*np.sin(2*np.pi*f*m*t+p)*np.exp(-t*q) for m,g,q,p in parts)
B=((1,1,3.2,0),(2.0,.7,4.4,.4),(2.41,.55,5.5,1),(3.01,.4,7,.2),(4.17,.3,10,.7),(5.43,.22,15,0),(.5,.5,2.2,.1))
t=T(.9); sound('bell_small',ding(620,.9,B)+.25*rs.randn(len(t))*np.exp(-t*160)); t=T(2.2); sound('bell_great',ding(196,2.2,[(m,g,q*.55,p) for m,g,q,p in B])+.3*low(rs.randn(len(t)),6)*np.exp(-t*60),.9)
t=T(.34); sound('chain',sum(np.where(t>o,np.sin(2*np.pi*f*(t-o))*np.exp(-(t-o)*70)*g,0) for o,f,g in ((0,3100,1),(.05,3900,.7),(.095,2700,.8),(.15,4300,.5),(.2,3300,.4)))+.3*low(rs.randn(len(t)),9)*np.sin(np.pi*np.minimum(1,t/.3)),.55)
t=T(.3); sound('clack',(low(rs.randn(len(t)),4)*np.exp(-t*90)+.9*np.sin(2*np.pi*170*t*np.exp(-t*4))*np.exp(-t*26)+np.where(t>.035,np.sin(2*np.pi*900*t)*np.exp(-(t-.035)*110),0)*.5),.8)
t=T(.7); sound('slam',np.sin(2*np.pi*(38*t+34*(1-np.exp(-t*16))/16*4))*np.exp(-t*6.5)+.8*low(rs.randn(len(t)),22)*np.exp(-t*11)*3+.35*rs.randn(len(t))*np.exp(-t*70),.95)
t=T(.42); f=np.interp(t,(0,.12,.42),(.16,.5,.1)); n=rs.randn(len(t)); y=np.zeros(len(t)); s=0
for i in range(len(t)): s+=(n[i]-s)*f[i]*.55; y[i]=s
sound('swoosh',(y-low(y,120))*np.sin(np.pi*np.minimum(1,t/.4))**1.5,.7)
t=T(.5); sound('ready',ding(1040,.5,((1,1,8,0),(1.5,.7,9,0),(2,.5,12,0),(3,.25,16,0)))*np.minimum(1,t*60),.5)
t=T(.8); sound('gather',np.sin(2*np.pi*(150*t+170*t*t))*t/.8*.5+low(rs.randn(len(t)),30)*t*2.2,.45)
