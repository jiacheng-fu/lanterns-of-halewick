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
    sheet=Image.open(R+f'Characters/{name}.png').convert('RGBA'); out=Image.new('RGBA',(W*10,H*4)); hands=[]
    for row in range(4):
        F=[sheet.crop((c*24,row*32,c*24+24,row*32+32)) for c in range(3)]
        if row in (1,3):
            s=1 if row==1 else -1
            P=[(0,-2*s,1,-2*s,[(-1*s,-9*s,20)]),(2,3*s,1,2*s,[(1*s,13*s,14)]),(2,3*s,2,3*s,[(1*s,11*s,6)]),(1,0,-1,-1*s,[(1*s,9*s,30)]),(0,0,0,0,[(1*s,11*s,15),(-1*s,-4*s,15)]),(0,-3*s,1,-3*s,[(0,5*s,18)]),(1,0,1,1*s,[(1*s,9*s,17)]),(2,2*s,5,3*s,[(1*s,8*s,5),(-1*s,5*s,4)]),(0,0,-2,-1*s,[(1*s,6*s,33),(-1*s,-5*s,33)]),(2,1*s,-3,1*s,[(1*s,12*s,24),(-1*s,-12*s,22)])]
        else:
            f=1 if row==2 else -1
            P=[(0,-1,0,-1,[(5,11,24),(-5,-8,12)]),(2,0,2 if f>0 else -1,0,[(4,2 if f>0 else 6,4 if f>0 else 24),(-5,-9,12)]),(2,-1,3 if f>0 else 0,-2,[(3,-8,5 if f>0 else 20),(-5,-8,10)]),(1,0,-1,0,[(5,14,28),(-6,-15,28)]),(0,0,0,0,[(4,4,9 if f>0 else 22),(-5,-6,14)]),(0,0,-1 if f>0 else 1,2,[(5,11,16),(-6,-11,16)]),(1,0,1,0,[(5,8,14),(-5,-3,14)]),(2,0,5,0,[(4,3,4 if f>0 else 10),(-5,-4,4 if f>0 else 10)]),(0,0,-2,0,[(5,9,34),(-6,-10,34)]),(2,0,-3,0,[(5,15,24),(-6,-16,24)])]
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

# ------------------------------------------------------------------ the twelve arts at the ends of the talent paths
STEEL=[(64,72,110),(130,146,190),(206,220,246),(255,255,255)]; GOLD=[(120,66,24),(206,132,44),(250,200,92),(255,244,190)]; BOLT=[(84,52,170),(150,116,250),(206,196,255),(255,255,255)]; THORN=[(26,58,34),(48,104,48),(98,160,66),(190,226,120)]; SMOKE=[(44,36,66),(78,66,108),(124,110,154),(180,168,204)]; RAIN=[(52,96,150),(98,164,210),(170,224,236),(240,255,250)]; STONE=[(46,30,38),(86,56,56),(128,86,72)]
def crescent(i,w=72):   # a flying moon of steel, opening to the left
    x,y=grid(w,w); r=np.hypot(x+4,y); q=np.hypot(x+15+i%2,y*.94); n=noise(w*2,w,4,40)[:,i*7:i*7+w]; v=np.where((r<31)&(q>30),np.clip((q-30)/11,0,1)*.9+.12,-1); wake=np.where((r<31)&(q<=30)&(q>19)&(n>.62)&(np.abs(y)<24),.2,-1); return ramp(np.maximum(v,wake),STEEL)
save('crescent',[crescent(i) for i in range(4)])
def bulwark(i,w=72,h=80):   # a kite shield of light rising out of the ground
    y,x=np.mgrid[0:h,0:w]; x=x-w/2+.5; y=h-1-y; k=(.35,.8,1,1,1,1,1,1)[i]; y0=y+(1-k)*66; half=np.where(y0>34,27,27*np.sqrt(np.clip(y0/34,0,1))); top=70+4*np.cos(x/9); m=(np.abs(x)<half)&(y0<top)&(y0>0); rim=m&((np.abs(x)>half-4)|(y0>top-4)|(y0<7)); cross=m&~rim&((np.abs(x)<2.6)|(np.abs(y0-46)<2.6)); lamp=m&~rim&(np.hypot(x,y0-46)<9); shine=np.abs((x+y0-i*17)%130-20)<6
    v=np.where(m,.30,-1.); v=np.where(m&((x+y0).astype(int)%6<3),.22,v); v=np.where(cross,.55,v); v=np.where(lamp,.8,v); v=np.where(rim,.72,v); v=np.where(m&shine,np.minimum(v+.3,1),v); n=noise(w,h,4,44); v=np.where(n<max(0,i-5)*.42,-1,v); return ramp(v,GOLD)
save('bulwark',[bulwark(i) for i in range(8)])
def banner(i,w=56,h=96):   # the harbour's flag, planted
    px=np.zeros((h,w,4),np.uint8); up=(40,0,0,0,0,0,0,0)[i]; X=14
    for y in range(6,h):
        if y+up<h: px[y+up-0 if up else y,X:X+3]=[(66,40,30,255),(150,98,58,255),(98,60,40,255)]
    if i>0:
        for x in range(X+3,w-4):
            u=(x-X-3)/(w-X-7); s=math.sin(u*5-i*1.05)*3.4*u; top=int(10+s); bot=int(48+s-(8*abs(((u*1.0)%1)-.5) if u>.8 else 0)-(10 if u>.92 else 0)); lit=math.cos(u*5-i*1.05)
            for y in range(top,bot):
                c=(196,58,48) if lit>-.2 else (142,34,42); c=(236,92,66) if lit>.75 else c
                if y in(top,bot-1) or x==w-5: c=(74,20,32)
                if abs(y-top-3)<1 or abs(bot-4-y)<1: c=(246,200,96)
                d=math.hypot((x-X-19),(y-top-19)); 
                if d<8: c=(255,236,160) if d<4.5 else (238,178,70)
                if 8<=d<11 and int(math.degrees(math.atan2(y-top-19,x-X-19))+360)%45<18: c=(238,178,70)
                if 0<=y<h: px[y,x]=c+(255,)
    if i>5: n=noise(w,h,4,45); px[n<(i-5)*.42]=0
    return Image.fromarray(px)
save('banner',[banner(i) for i in range(8)])
def meteor(i,w=88):   # falls along +x, burning
    x,y=grid(w,w); n=noise(w*3,w,6,50)[:,i*14:i*14+w]*.6+noise(w*3,w,3,51)[:,i*9:i*9+w]*.4; r=np.hypot(x-22,y); t=np.clip((22-x)/62,0,1); tl=np.where(x<24,1.15-np.abs(y+np.sin(i*1.7+x*.15)*2.5*t)/(20*(1-t*.8)+.01)-t*.45,-1); halo=1.25-r/21; v=np.maximum(tl,halo)+(n-.5)*.9; im=np.array(ramp(np.where(v>.06,v,-1),FIRE)); rock=r<12.5+(noise(w,w,5,52)-.5)*5; cr=noise(w,w,4,53+i%2); im[rock]=STONE[1]+(255,); im[rock&(y>x*.3-4)]=STONE[2]+(255,); im[rock&(y<-5)]=STONE[0]+(255,); im[rock&(np.abs(cr-.5)<.05)]=FIRE[3]+(255,); return Image.fromarray(im)
save('meteor',[meteor(i) for i in range(4)])
def crater(i,w=128,h=112):   # a dome of fire with rocks thrown out
    y,x=np.mgrid[0:h,0:w]; x=x-w/2+.5; y=h-1-y; k=(i+1)/8; R0=58*(1-(1-k)**2.8); r=np.hypot(x,(y-4)*1.05); n=noise(w,h,9,55)*.6+noise(w,h,4,56)*.4; v=1.2-r/(R0*(.75+.45*noise(w,h,12,57))+.1)*.9+(n-.5)*.7-k*.38; v=np.where(n<max(0,k-.4)*1.55,-1,v); st=np.where((i<5)&(np.abs(x)<13-i*2.6-y*.05)&(y<(40,80,100,96,80,0,0,0)[i]),.95-np.abs(x)/16-k*.55,-1); v=np.maximum(v,st); im=np.array(ramp(np.where(v>.03,v,-1),FIRE)); rr=np.random.RandomState(58)
    for q in range(11):
        a=math.radians(rr.randint(25,155)); s=rr.uniform(46,96); X=int(w/2+math.cos(a)*s*k); Y=int(h-6-(math.sin(a)*s*k*1.5-70*k*k)); z=rr.randint(2,5)
        if 0<Y<h-z and 0<X<w-z and i<7: im[Y:Y+z,X:X+z]=STONE[2]+(255,); im[Y+z-1:Y+z,X:X+z]=STONE[0]+(255,)
    return Image.fromarray(im)
save('crater',[crater(i) for i in range(8)])
def cage(i,w=64,h=80):   # a foe locked in one great crystal, then the crystal breaks
    px=np.zeros((h,w,4),np.uint8); k=(.45,1,1,1,1,1,1,1)[i]; S=[(-17,-.2,46,8),(17,.2,44,8),(-8,-.08,66,10),(9,.1,60,10),(0,0,74,11)]
    for bx,t,L,wd in S: l=L*k; shard(px,w/2+bx,h-1,w/2+bx+l*t,h-1-l,wd,ICE)
    a=px[...,3]>0; px[a,3]=205; y,x=np.mgrid[0:h,0:w]; g=a&(np.abs((x+y*.6-i*22)%110-12)<4); px[g]=ICE[4]+(255,)
    if i==5: n=noise(w,h,5,60); px[a&(np.abs(n-.5)<.045)]=ICE[1]+(255,)
    if i>5:
        out=np.zeros_like(px); s=(i-5)*5; q=noise(w,h,9,61)
        for sx,sy,m in ((-1,-1,(x<w/2)&(y<h/2)),(1,-1,(x>=w/2)&(y<h/2)),(-1,0,(x<w/2)&(y>=h/2)),(1,0,(x>=w/2)&(y>=h/2))):
            z=np.where((m&(q>.34+(i-6)*.2))[...,None],px,0).astype(np.uint8); z=np.roll(z,(sy*s,sx*s),(0,1)); out=np.where(z[...,3:]>0,z,out)
        px=out.astype(np.uint8)
    return Image.fromarray(px)
save('cage',[cage(i) for i in range(8)])
def bolt(i,w=128,h=40):   # stretched between two foes
    y,x=np.mgrid[0:h,0:w]; y=h/2-.5-y; r=np.random.RandomState(70+i); K=[0]+[r.uniform(-11,11) for _ in range(7)]+[0]; c=np.interp(np.arange(w),np.linspace(0,w-1,9),K); th=(3.2,4.4,3.2,2.2,1.2)[i]; d=np.abs(y-c[None,:]); v=np.where(d<th,1-d/(th+.01)*.55,-1); v=np.where((d<th+2.5)&(v<0),.22,v)
    for q in range(3):
        a=r.randint(14,w-34); L=r.randint(12,22); s=r.choice((-1,1)); cc=c[a]+s*np.abs(x-a)*.8+np.sin(x*1.3)*1.5; m=(x>=a)&(x<a+L)&(np.abs(y-cc)<(1.4 if i<4 else .8)); v=np.where(m&(v<.4),.62,v)
    return ramp(v,BOLT)
save('bolt',[bolt(i) for i in range(5)])
def smoke(i,w=64,h=64): return boom(i,SMOKE,64,71)
save('smoke',[smoke(i) for i in range(7)])
def cross(i,w=80):   # two cuts at once
    x,y=grid(w,w); v=np.full((w,w),-1.)
    for s,late in ((1,0),(-1,1)):
        u=(x+s*y)/1.414; p=(x-s*y)/1.414; j=i-late*.7; L=36; head=-L+2*L*min(1,(j+1)/1.8); tail=-L+2*L*max(0,(j-2)/3.2); th=4.6*np.sqrt(np.clip(1-(u/L)**2,0,1))*(1-max(0,j-2)*.2); v=np.maximum(v,np.where((u<head)&(u>tail)&(np.abs(p)<th),1-np.abs(p)/(th+.01)*.8,-1))
    return ramp(v,VIO)
save('cross',[cross(i) for i in range(6)])
def bramble(i,w=80,h=64):   # vines curl up out of the ground and hold on
    px=np.zeros((h,w,4),np.uint8); k=(.3,.7,1,1,1,1,.8,.45)[i]; V=[(-30,1.1,34,1),(-18,.5,50,-1),(-4,-.4,56,1),(8,.5,52,-1),(20,-.5,46,1),(31,-1.1,36,-1)]
    for q,(bx,lean,L,c) in enumerate(V):
        n=int(L*k*1.6); a=math.pi/2; X=w/2+bx; Y=0.
        for t in range(n):
            u=t/(L*1.6); a=math.pi/2-lean*(1-u)*.5+c*math.sin(u*7+i*.25+q)*.55+c*max(0,u-.62)*6; X+=math.cos(a)*.75; Y+=math.sin(a)*.75; r=max(1,round(3.2*(1-u)))
            x0,y0=int(X),h-2-int(Y)
            for dy in range(-r,r+1):
                for dx in range(-r,r+1):
                    if dx*dx+dy*dy<=r*r+.5 and 0<=y0+dy<h and 0<=x0+dx<w and (px[y0+dy,x0+dx,3]==0 or dx*dx+dy*dy<r*r-.4): px[y0+dy,x0+dx]=(THORN[0] if dx*dx+dy*dy>=r*r-.6 else THORN[2] if dx+dy<0 else THORN[1])+(255,)
            if t%11==6 and r>1:
                s=1 if (t//11)%2 else -1
                for z in range(4):
                    xx,yy=x0+s*(r+z),y0-z//2
                    if 0<=xx<w and 0<=yy<h: px[yy,xx]=THORN[3]+(255,)
            if t%19==14 and k>.9:
                for (dx,dy,cc) in ((0,0,2),(1,0,3),(2,-1,3),(1,-1,2),(2,0,1),(3,-1,1)):
                    xx,yy=x0+r+dx,y0+dy
                    if 0<=xx<w and 0<=yy<h: px[yy,xx]=THORN[cc]+(255,)
    return Image.fromarray(px)
save('bramble',[bramble(i) for i in range(8)])
def cloud(i,w=128,h=52):   # hangs over the party
    x,y=grid(w,h); v=np.full((h,w),-1.)
    for q,(cx,cy,r) in enumerate(((-38,-4,15),(-20,4,19),(2,8,20),(22,3,18),(40,-5,14),(0,-6,22),(-28,-8,14),(28,-8,14))): d=np.hypot(x-cx-math.sin(i*1.57+q)*1.2,(y-cy)*1.12); v=np.where(d<r,np.maximum(v,.5+(y-cy+(x-cx)*-.06)/r*.42),v)
    v=np.where((v>-1)&(y<-14),.2,v); v=np.where(v>-1,np.clip(v,.02,1),v); return ramp(v,[(104,132,166),(158,190,212),(212,234,240),(255,255,255)])
save('cloud',[cloud(i) for i in range(4)])
def rain(i,w=128,h=96):   # falls through its frame and comes round again; splashes on the ground
    px=np.zeros((h,w,4),np.uint8); r=np.random.RandomState(80)
    for q in range(34):
        x=r.randint(3,w-4); y=(r.randint(0,h)+i*24)%h; L=r.randint(5,10); c=RAIN[r.randint(1,4)]+(255,)
        for t in range(L):
            if y+t<h-3: px[y+t,x]=c
        if (q+i)%4==0: s=r.randint(4,w-6); z=h-3-r.randint(0,12); px[z,s-2]=px[z,s+2]=RAIN[2]+(255,); px[z-1,s]=RAIN[3]+(255,)
    return Image.fromarray(px)
save('rain',[rain(i) for i in range(4)])
def dawn(i,w=112,h=136):   # a sunrise standing on the ground
    y,x=np.mgrid[0:h,0:w]; x=x-w/2+.5; y=h-1-y; k=(i+1)/8; b=(.25,.7,1,1,.9,.7,.45,.2)[i]; r=np.hypot(x,y-10); a=np.degrees(np.arctan2(y-10,x)); ray=((a+i*4)%22<9)&(r<28+24*b)&(y>10); wd=17*b*(1-.35*y/h); v=np.where(np.abs(x)<wd,1.05-np.abs(x)/(wd+.01)*.8,-1); v=np.where(ray&(v<.35),.36+.2*b,v); v=np.where((r<17*b)&(y>=8),1,v); e=np.hypot(x/(33*min(1,k*2.2)),(y-8)/9); v=np.where((e<1)&(e>.78),.75,v); n=noise(w,h,4,82); v=np.where(n<max(0,i-4)*.27,-1,v); return ramp(v,HOLY)
save('dawn',[dawn(i) for i in range(8)])
def lantern(i,w=64,h=88):   # the harbour's own lantern, very large
    px=np.zeros((h,w,4),np.uint8); y,x=np.mgrid[0:h,0:w]; X=x-w/2+.5; IR=(44,34,44,255); IM=(92,74,78,255); IL=(164,138,120,255); BR=(222,164,74,255)
    ring=np.hypot(X,y-9); px[(ring<8.5)&(ring>5)]=BR; cap=(y>=16)&(y<30)&(np.abs(X)<6+(y-16)*1.15); px[cap]=IM; px[cap&(X<-2)&(X>-8)]=IL; px[cap&(np.abs(X)>4+(y-16)*1.15)]=IR; px[(y>=29)&(y<33)&(np.abs(X)<25)]=BR; px[(y>=32)&(y<33)&(np.abs(X)<25)]=IR
    glass=(y>=33)&(y<72)&(np.abs(X)<20); n=noise(w,h*2,5,84)[i*11:i*11+h]; f=1.25-np.hypot(X*1.5+np.sin(y*.25+i*1.6)*2,(y-57)*(.62 if True else 1))/17+(n-.5)*.5; g=np.array(ramp(np.clip(np.where(f>0,f,0.01),.01,1),[(250,178,80),(255,210,112),(255,236,160),(255,252,226)])); px[glass]=g[glass]
    for bx in (-20,-7,7,20): px[(y>=33)&(y<72)&(np.abs(X-bx)<1.2)]=IR
    px[(y>=51)&(y<53)&(np.abs(X)<21)]=IR; base=(y>=72)&(y<82)&(np.abs(X)<25-(y-72)*.7); px[base]=IM; px[base&(y<74)]=BR; px[base&(y>79)]=IR; return Image.fromarray(px)
save('lantern',[lantern(i) for i in range(4)])
def wave(i,w=224,h=224):   # a ring that runs outwards over the ground
    x,y=grid(w,h); r=np.hypot(x,y); k=(i+1)/7; R0=109*(1-(1-k)**2); th=13*(1-k)+2; v=np.where((r<R0)&(r>R0-th),(r-R0+th)/th*(1-k*.5)+.1,-1); return ramp(v,WHITE)
save('wave',[wave(i) for i in range(7)])
