"""Draws the battle poses (from each hero's walk sheet) and the pixel-art move effects.
Run from the project folder: python Tools/make_battle_art.py"""
import numpy as np, math, os, random
from PIL import Image
R='Assets/RPG/Resources/'; os.makedirs(R+'Acts',exist_ok=True); os.makedirs(R+'Fx',exist_ok=True)
W,H=44,44   # one pose; feet stand on the bottom edge, in the middle
OUT=(38,26,40,255)
HEROES={'Fighter-M-01':((232,168,128),(170,96,72),(150,152,176),(104,104,136)),   # skin, skin shade, sleeve, sleeve shade
 'Mage-F-01':((240,190,150),(190,120,90),(160,112,72),(110,70,50)),
 'Ranger-M-01':((236,180,140),(180,110,84),(96,128,72),(60,86,52)),
 'Healer-F-01':((240,190,160),(190,120,100),(64,80,168),(40,48,112))}
HANDS={}
def limb(im,a,b,skin,shade,sleeve,sshade):
    px=im.load(); n=int(max(abs(b[0]-a[0]),abs(b[1]-a[1]))*2)+1; pts=[(a[0]+(b[0]-a[0])*i/n,a[1]+(b[1]-a[1])*i/n,i/n) for i in range(n+1)]; cells={}
    for x,y,t in pts:
        for dx in (0,1):
            for dy in (0,1): cells[(int(round(x))+dx,int(round(y))+dy)]=(sleeve if t<.5 else skin) if dy==0 else (sshade if t<.5 else shade)
    for (x,y) in list(cells):
        for d in ((1,0),(-1,0),(0,1),(0,-1)):
            q=(x+d[0],y+d[1])
            if q not in cells and 0<=q[0]<W and 0<=q[1]<H: px[q]=OUT
    for (x,y),c in cells.items():
        if 0<=x<W and 0<=y<H: px[x,y]=tuple(c)+(255,)
def pose(cell,dx,dy,lean,arms,cols,behind):
    """cell: 24x32 frame. The legs stay, the upper body moves and leans, new arms are drawn on top (or behind)."""
    a=np.array(cell); ys=np.where(a[...,3].any(1))[0]; waist=ys[-1]-8; ox=(W-24)//2; oy=H-1-ys[-1]
    im=Image.new('RGBA',(W,H)); legs=cell.crop((0,waist,24,32)); im.alpha_composite(legs,(ox,oy+waist))
    up=Image.new('RGBA',(W,H))
    for y in range(ys[0],waist+2):
        k=(waist-y)/max(1,waist-ys[0]); s=int(round(dx+lean*k)); row=cell.crop((0,y,24,y+1)); up.alpha_composite(row,(max(0,ox+s),max(0,oy+y+dy)))
    layer=Image.new('RGBA',(W,H)); sh=(W//2+dx,oy+waist-6+dy); hand=None
    for (sx,hx,hy) in arms:
        a0=(sh[0]+sx,sh[1]); b=(W//2+hx,H-1-hy); L=math.hypot(b[0]-a0[0],b[1]-a0[1]); m=min(1,7.2/L); b=(round(a0[0]+(b[0]-a0[0])*m),round(a0[1]+(b[1]-a0[1])*m)); limb(layer,a0,b,*cols); hand=hand or b
    if behind: im.alpha_composite(layer); im.alpha_composite(up)
    else: im.alpha_composite(up); im.alpha_composite(layer)
    return im,hand
for name,cols in HEROES.items():
    sheet=Image.open(R+f'Characters/{name}.png').convert('RGBA'); out=Image.new('RGBA',(W*7,H*4)); hands=[]
    for row in range(4):
        F=[sheet.crop((c*24,row*32,c*24+24,row*32+32)) for c in range(3)]
        if row in (1,3):
            s=1 if row==1 else -1
            P=[(0,-2*s,1,-2*s,[(-1*s,-9*s,20)]),(2,3*s,1,2*s,[(1*s,13*s,14)]),(2,3*s,2,3*s,[(1*s,11*s,6)]),(1,0,-1,-1*s,[(1*s,9*s,30)]),(0,0,0,0,[(1*s,11*s,15),(-1*s,-4*s,15)]),(0,-3*s,1,-3*s,[(0,5*s,18)]),(1,0,1,1*s,[(1*s,9*s,17)])]
        else:
            f=1 if row==2 else -1
            P=[(0,-1,0,-1,[(5,11,24),(-5,-8,12)]),(2,0,2 if f>0 else -1,0,[(4,2 if f>0 else 6,4 if f>0 else 24),(-5,-9,12)]),(2,-1,3 if f>0 else 0,-2,[(3,-8,5 if f>0 else 20),(-5,-8,10)]),(1,0,-1,0,[(5,14,28),(-6,-15,28)]),(0,0,0,0,[(4,4,9 if f>0 else 22),(-5,-6,14)]),(0,0,-1 if f>0 else 1,2,[(5,11,16),(-6,-11,16)]),(1,0,1,0,[(5,8,14),(-5,-3,14)])]
        for i,(b,dx,dy,lean,arms) in enumerate(P):
            im,h=pose(F[b],dx,dy,lean,arms,cols,row==0); out.paste(im,(i*W,row*H)); hands.append((h[0]-W//2,H-1-h[1]))
    out.save(R+f'Acts/{name}.png'); HANDS[name]=hands
open(R+'Acts/hands.txt','w',newline='\n').write('\n'.join(n+' '+' '.join(f'{x},{y}' for x,y in h) for n,h in HANDS.items()))

# ------------------------------------------------------------------ effects
def grid(w,h): y,x=np.mgrid[0:h,0:w]; return x-w/2+.5,h/2-.5-y
def ramp(v,cols):
    """v 0..1 becomes flat bands of colour; below 0 is empty."""
    v=np.asarray(v); out=np.zeros(v.shape+(4,),np.uint8); n=len(cols)
    for i,c in enumerate(cols): out[(v>i/n)&(v<=(i+1)/n+(1 if i==n-1 else 0))]=c+(255,)
    return Image.fromarray(out)
def save(name,frames): w,h=frames[0].size; im=Image.new('RGBA',(w*len(frames),h)); [im.paste(f,(i*w,0)) for i,f in enumerate(frames)]; im.save(R+f'Fx/{name}_{len(frames)}.png')
WHITE=[(120,120,150),(190,190,215),(235,235,250),(255,255,255)]
FIRE=[(120,24,30),(206,54,28),(246,120,28),(255,196,64),(255,248,190)]; ICE=[(38,64,140),(66,130,214),(120,196,246),(190,236,255),(255,255,255)]; HOLY=[(190,130,50),(244,190,80),(255,232,140),(255,252,226)]
VIO=[(74,38,130),(132,76,206),(186,134,250),(238,214,255)]; GREEN=[(30,110,70),(70,190,100),(150,240,140),(236,255,214)]; DUST=[(150,130,110),(196,178,150),(226,214,192)]
rng=np.random.RandomState(7)
def noise(w,h,s,seed):
    r=np.random.RandomState(seed).rand(h//s+3,w//s+3); y,x=np.mgrid[0:h,0:w]/s; xi=x.astype(int); yi=y.astype(int); fx=x-xi; fy=y-yi; fx=fx*fx*(3-2*fx); fy=fy*fy*(3-2*fy)
    return (r[yi,xi]*(1-fx)+r[yi,xi+1]*fx)*(1-fy)+(r[yi+1,xi]*(1-fx)+r[yi+1,xi+1]*fx)*fy
def arc(w,r0,thick,a0,a1,fade,cols=WHITE,squash=1):
    """crescent from angle a0 to its bright head at a1, in degrees"""
    x,y=grid(w,w); y=y/squash; r=np.hypot(x,y); a=np.degrees(np.arctan2(y,x)); span=a1-a0; t=((a-a0)*np.sign(span))%360/abs(span); t=np.where(t<=1,t,-1); th=thick*np.sin(np.clip(t,0,1)*np.pi*.55)**1.3; d=np.abs(r-(r0-th*.5)); v=np.where((t>=0)&(d<th/2+.01),(1-d/(th/2+.01))*.55+t*.6-fade,-1); return ramp(v,cols)
save('slash',[arc(72,30,9,140,140-s,f) for s,f in ((70,0),(150,0),(215,.05),(235,.3),(240,.55),(242,.8))])
save('spin',[arc(112,50,12,200,200-s,f,squash=.62) for s,f in ((110,0),(210,0),(310,0),(355,.12),(358,.4),(358,.7))])
def claw(i):
    w=56; x,y=grid(w,w); v=np.full((w,w),-1.)
    for k in (-1,0,1):
        u=(x+y)/1.414; p=(x-y)/1.414-k*9-np.abs(u)*.06*k; L=22-abs(k)*4; head=-L+2*L*min(1,(i+1)/2.5); tail=-L+2*L*max(0,(i-2)/3); m=(u<head)&(u>tail); th=3.4*np.sqrt(np.clip(1-(u/L)**2,0,1)); v=np.maximum(v,np.where(m&(np.abs(p)<th),1-np.abs(p)/(th+.01)*.8-(i>3)*.3,-1))
    return ramp(v,WHITE)
save('claw',[claw(i) for i in range(5)])
def star(i,cols=WHITE,w=56,n=8):
    x,y=grid(w,w); r=np.hypot(x,y); a=np.arctan2(y,x); R0=(8,18,25,27,28)[i]; inner=(0,0,8,16,22)[i]; s=np.abs(np.cos(a*n/2+.3))**(5+i*3); lim=5+(R0-5)*s; v=np.where((r<lim)&(r>inner*(.6+.4*s)),1-r/(lim+.01)*.9-(.12*i),-1); v=np.where((i<2)&(r<6+i*2),1,v); return ramp(v,cols)
save('hit',[star(i) for i in range(5)])
def ball(i,cols,w=36,seed=0,tail=True):
    """flies to the right"""
    x,y=grid(w,w); n=noise(w*2,w,4,seed+3)[:,i*6:i*6+w]; r=np.hypot(x-6,y); body=1.25-r/8.5; t=np.clip((6-x)/22,0,1); tl=np.where(x<6,(1-t)*1.1-np.abs(y+np.sin(i*1.6+x*.4)*1.6*t)/(8*(1-t*.75)),-1) if tail else -1; v=np.maximum(body,tl+(n-.5)*.7); return ramp(np.where(v>.05,v,-1),cols)
save('fireball',[ball(i,FIRE) for i in range(4)]); save('orb',[ball(i,VIO,30,9) for i in range(4)]); save('light',[ball(i,HOLY,30,5) for i in range(4)]); save('shade',[ball(i,[(40,10,40),(120,24,70),(214,60,80),(255,190,170)],34,12) for i in range(4)])
def boom(i,cols,w=80,seed=1):
    x,y=grid(w,w); k=(i+1)/8; r=np.hypot(x,y*1.08+3*k); R0=36*w/80*(1-(1-k)**2.6); n=noise(w,w,7,seed)*.6+noise(w,w,3,seed+1)*.4; a=np.arctan2(y,x); edge=R0*(.72+.5*noise(w,w,9,seed+2)); v=1.15-r/(edge+.1)*.85; hole=np.clip((k-.35)*1.5,0,1.1); v=np.where(r<edge,v+ (n-.5)*.7-k*.35,-1); v=np.where(n<hole*.95,-1,v); return ramp(np.where(v>.0,v,-1),cols)
save('fireburst',[boom(i,FIRE) for i in range(8)]); save('darkburst',[boom(i,VIO,64,5) for i in range(7)]); save('dust',[boom(i,DUST,40,9) for i in range(6)])
def flame(i,w=48,h=72):
    y,x=np.mgrid[0:h,0:w]; x=x-w/2+.5; y=h-1-y; k=(i+.6)/8; top=66*min(1,k*2.4); n=noise(w,h*3,6,21)[(i*9):(i*9)+h]; wd=15*(1-(y/(top+.1))**1.6*.95); v=1-np.abs(x+np.sin(y*.2+i)*2)/(np.clip(wd,.1,99))+(n-.5)*.9; v=np.where((y<top)&(wd>0),v-max(0,k-.6)*2.2+ (1-y/70)*.25,-1); return ramp(np.where(v>0.02,v,-1),FIRE)
save('flame',[flame(i) for i in range(8)])
def shard(px,x0,y0,x1,y1,wd,cols):
    """a pointed crystal from its base to its tip, light on one side"""
    h,w=px.shape[:2]; y,x=np.mgrid[0:h,0:w]; dx,dy=x1-x0,y1-y0; L=math.hypot(dx,dy)+.01; u=((x-x0)*dx+(y-y0)*dy)/L/L; p=((x-x0)*dy-(y-y0)*dx)/L; lim=np.where(u<.25,wd*(.6+u*1.6),wd*(1-(u-.25)/.75)); m=(u>=0)&(u<=1)&(np.abs(p)<=lim+.35); e=m&(np.abs(p)>lim-.8); px[m&(p<0)]=cols[2]+(255,); px[m&(p>=0)]=cols[3]+(255,); px[m&(np.abs(p)<.6)&(u<.8)]=cols[4]+(255,); px[e]=cols[1]+(255,)
def ice(i,w=80,h=64):
    px=np.zeros((h,w,4),np.uint8); r=np.random.RandomState(4); k=min(1,(i+1)/3); S=[(-26,.3,20),(26,-.3,22),(-15,.18,34),(16,-.16,36),(-5,.05,50),(6,-.05,44),(0,0,30)]
    for (bx,tilt,L) in S: l=L*k; shard(px,w/2+bx*.72,h-1,w/2+bx*.72+np.sign(bx)*l*abs(tilt)*1.4,h-1-l,5.2,ICE)
    if i>3: n=noise(w,h,4,8); px[n<(i-3)*.27]=0
    if i in (2,3,4): 
        for q in range(12): a,b=r.randint(4,w-4),r.randint(4,h-10); px[b:b+2,a:a+2]=ICE[4]+(255,)
    return Image.fromarray(px)
save('icespike',[ice(i) for i in range(7)])
def icicle(i): px=np.zeros((24,40,4),np.uint8); shard(px,5,12,38,12,5.5,ICE); [px.__setitem__((slice(q,q+2),slice(a,a+2)),ICE[3]+(255,)) for a,q in (((2+i*2)%8,5+i*3),((6-i)%7,18-i*2))]; return Image.fromarray(px)
save('icicle',[icicle(i) for i in range(3)])
def pillar(i,w=56,h=104):
    y,x=np.mgrid[0:h,0:w]; x=x-w/2+.5; y=h-1-y; k=(i+1)/8; wd=(3,9,14,15,13,9,5,2)[i]; v=1.05-np.abs(x)/(wd+.01)*.95; v=np.where(np.abs(x)<wd,v,-1); st=noise(w,h*2,5,31)[i*8:i*8+h]; v=np.where(v>0,v-(st>.72)*.3,v); rx,ry=(6,14,20,24,26,27,27,27)[i],(2,4,6,7,8,8,8,8)[i]; e=np.hypot(x/rx,(y-7)/ry); ring=np.where((e<1.05)&(e>.8),.8-k*.4,-1); v=np.maximum(v,ring); im=np.array(ramp(np.where(v>.02,v,-1),HOLY)); r=np.random.RandomState(6)
    for q in range(10): a=r.randint(6,w-6); b=(r.randint(0,h)+i*6)%h; im[h-1-b:h+1-b,a:a+2]=HOLY[3]+(255,)
    return Image.fromarray(im)
save('pillar',[pillar(i) for i in range(8)])
def rune(i,w=96):
    x,y=grid(w,w); r=np.hypot(x,y); a=np.degrees(np.arctan2(y,x)); k=min(1,(i+1)/3); R0=44*k; v=np.full((w,w),-1.)
    for rr,t in ((1,1.3),(.82,.8),(.4,.8)): v=np.where(np.abs(r-R0*rr)<t+.2,1,v)
    for q in range(2):
        for s in range(3):
            b=math.radians(s*120+q*60+i*7); n=(math.cos(b),math.sin(b)); d=x*n[0]+y*n[1]; v=np.where((np.abs(d-R0*.41)<.8)&(r<R0*.82),.7,v)
    v=np.where((np.abs(r-R0*.91)<2.2)&((a+i*7)%30<11),.75,v); f=max(0,i-4)*.3; n=noise(w,w,3,3); v=np.where(n<f*1.1,-1,v); return ramp(v,WHITE)
save('rune',[rune(i) for i in range(8)])
def sparkle(i,cols,w=56,h=72,plus=True):
    px=np.zeros((h,w,4),np.uint8); r=np.random.RandomState(11)
    for q in range(13):
        a=r.randint(6,w-8); s=r.randint(0,4); L=r.randint(1,4); y=h-8-int((i-s)*9*(.7+r.rand()*.5))-r.randint(0,16)
        if i<s or i>s+4 or y<5: continue
        c=cols[3 if i-s<3 else 1]+(255,); d=cols[2]+(255,)
        if plus: px[y-L:y+L+1,a:a+2]=d; px[y:y+2,a-L:a+L+2]=d; px[y:y+2,a:a+2]=c
        else:
            for z in range(L+2): px[y+z:y+z+2,max(0,a-z)]=d; px[y+z:y+z+2,min(w-1,a+z)]=c
    return Image.fromarray(px)
save('heal',[sparkle(i,GREEN) for i in range(8)]); save('rally',[sparkle(i,FIRE[1:],plus=False) for i in range(8)]); save('ward',[sparkle(i,HOLY,plus=False) for i in range(8)])
def dome(i,w=72,h=64):
    y,x=np.mgrid[0:h,0:w]; x=x-w/2+.5; y=h-1-y; k=min(1,(i+1)/3); R0=32*k; r=np.hypot(x,y*.62); v=np.where((r<R0)&(r>R0-2.6),1,-1.); hexa=((np.round((x+y*.5)/7)+np.round(y/6))%3==0)&(r<R0-2.6)&(np.abs((x*.7+y+i*9)%46-23)<8); v=np.where(hexa,.35,v); n=noise(w,h,4,2); v=np.where(n<max(0,i-4)*.3,-1,v); return ramp(v,HOLY)
save('dome',[dome(i) for i in range(8)])
def thrust(i,w=72,h=28):
    x,y=grid(w,h); L=(14,34,34,32)[i]; t=(-34,-34,-8,14)[i]; u=(x-t)/(L-t+.01); th=np.clip(5.5*np.sqrt(np.clip(u,0,1))*(1-np.clip(u,0,1)**5),0,9)*(1,1,.7,.4)[i]; v=np.where((x>t)&(x<L)&(np.abs(y)<th),1-np.abs(y)/(th+.01)*.8-(0,0,.15,.4)[i],-1); return ramp(v,WHITE)
save('thrust',[thrust(i) for i in range(4)])
def arrow(i):
    im=Image.new('RGBA',(34,11)); p=im.load()
    for x in range(5,27): p[x,5]=(150,104,64,255); p[x,6]=(96,62,44,255); p[x,4]=OUT if x>8 else (0,0,0,0); p[x,7]=OUT
    for z in range(5): 
        for y in range(5-(4-z)+1,6+(4-z)): p[26+z,y]=(214,222,236,255) if y<6 else (150,160,184,255)
    for z in range(4):
        for s in (-1,1): p[3+z,5+s*(3-z//2)+(s>0)]=(236,236,240,255); p[4+z,5+s*(2-z//2)+(s>0)]=(200,70,60,255)
    return im
save('arrow',[arrow(0)])
def gust(i,w=64):
    x,y=grid(w,w); v=np.full((w,w),-1.); n=noise(w,w,3,14)
    for q in range(3): r=np.hypot(x,y); a=np.degrees(np.arctan2(y,x)); rr=8+q*8+i*1.5; t=(a-q*120-i*50)%360/200; th=2.6*np.sin(np.clip(t,0,1)*np.pi); v=np.where((t<1)&(np.abs(r-rr-t*4)<th),t,v)
    v=np.where(n<max(0,i-4)*.3,-1,v); return ramp(v,ICE)
save('gust',[gust(i) for i in range(8)])
