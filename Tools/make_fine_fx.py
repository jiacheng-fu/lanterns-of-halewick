"""Draws the finer spell and impact effects (Resources/FxFine), 40 pixels to the metre. Fx.cs prefers them to the older ones of the same name in Resources/Fx, which stay as they are.
Run from the project folder: python Tools/make_fine_fx.py"""
import numpy as np, math, os
from PIL import Image
R='Assets/RPG/Resources/FxFine/'; os.makedirs(R,exist_ok=True)
def grid(w,h): y,x=np.mgrid[0:h,0:w]; return x-w/2+.5,h/2-.5-y          # middle of the picture
def floor(w,h): y,x=np.mgrid[0:h,0:w]; return x-w/2+.5,h-1-y.astype(float)  # foot of the picture
class Noise:
    """Smooth noise that can be read anywhere, so it can stream upwards."""
    def __init__(s,seed): s.t=np.random.RandomState(seed).rand(64,64)
    def one(s,x,y): xi=np.floor(x).astype(int); yi=np.floor(y).astype(int); fx=x-xi; fy=y-yi; fx=fx*fx*(3-2*fx); fy=fy*fy*(3-2*fy); g=lambda a,b:s.t[(yi+b)&63,(xi+a)&63]; return (g(0,0)*(1-fx)+g(1,0)*fx)*(1-fy)+(g(0,1)*(1-fx)+g(1,1)*fx)*fy
    def __call__(s,x,y,scale,oct=3):
        v=0;a=.55;n=0;x=x/scale;y=y/scale
        for i in range(oct): v=v+a*s.one(x+i*17.3,y+i*9.1); n+=a; a*=.5; x=x*2; y=y*2
        return v/n
smooth=lambda a,b,v:np.clip((v-a)/(b-a),0,1)**2*(3-2*np.clip((v-a)/(b-a),0,1))
def paint(v,cols,edge=.10):
    """v 0..1 becomes bands of colour. Each entry is a colour with its alpha; the bands meet in a one-step dither so they do not look like cut paper."""
    h,w=v.shape; y,x=np.mgrid[0:h,0:w]; bayer=np.array([[0,8,2,10],[12,4,14,6],[3,11,1,9],[15,7,13,5]])/16-.47; n=len(cols); q=np.clip(np.floor(v*n+bayer[y%4,x%4]*edge*n*.55),0,n-1).astype(int); out=np.array(cols,np.uint8)[q]; out[v<=0]=0; return out
def halo(px,x,y,r,c,a,sx=1,sy=1):
    """A soft glow behind everything already drawn."""
    d=np.hypot(x/sx,y/sy)/r; g=(np.clip(1-d,0,1)**2*a*255); g=np.where(g<6,0,(g//12)*12); under=np.zeros_like(px); under[...,:3]=c; under[...,3]=g.astype(np.uint8); return over(px,under)
def over(top,low):
    a=top[...,3:]/255.; b=low[...,3:]/255.; o=a+b*(1-a); c=(top[...,:3]*a+low[...,:3]*b*(1-a))/np.maximum(o,1e-4); return np.concatenate([c,o*255],-1).round().astype(np.uint8)
def save(name,frames): h,w=frames[0].shape[:2]; im=np.concatenate(frames,1); Image.fromarray(im).save(R+f'{name}_{len(frames)}.png',optimize=True)
def specks(px,seed,k,n,cx,cy,speed,cols,up=0.,size=2):
    """Sparks thrown out of the middle, on arcs."""
    r=np.random.RandomState(seed); h,w=px.shape[:2]
    for q in range(n):
        a=r.rand()*2*math.pi; s=speed*(.45+.75*r.rand()); born=r.rand()*.25; t=k-born; life=.45+.4*r.rand()
        if t<=0 or t>life: continue
        e=1-(1-t)**2; X=int(cx+math.cos(a)*s*e); Y=int(cy-math.sin(a)*s*e*.9-up*t+34*t*t*(1 if up==0 else 0)); z=size if t<life*.6 else max(1,size-1)
        if 0<=X<w-z and 0<=Y<h-z: px[Y:Y+z,X:X+z]=cols[0] if t<life*.45 else cols[1]
    return px
FIRE=[(96,18,30,90),(150,30,30,190),(204,54,28,235),(238,98,28,255),(252,146,40,255),(255,192,72,255),(255,226,126,255),(255,247,206,255)]
VIO=[(38,20,84,90),(66,34,122,190),(98,54,172,235),(136,82,214,255),(174,122,242,255),(208,168,255,255),(234,212,255,255),(252,244,255,255)]
SMOKE=[(34,28,52,70),(48,40,70,140),(66,56,92,190),(88,76,116,215),(116,104,144,225),(150,138,176,230)]
DUST=[(120,102,84,60),(150,130,108,120),(178,158,134,165),(204,186,160,185),(226,212,188,200)]
HOLY=[(180,110,40,70),(216,148,58,140),(240,186,84,200),(252,216,124,235),(255,236,170,250),(255,250,220,255),(255,255,250,255)]

def flame(i,n=12,seed=3,w=88,h=152,lean=1):
    x,y=floor(w,h); N=Noise(seed); t=i/(n-1); grow=smooth(0,.28,t+.05); die=smooth(.62,1,t); top=(134*grow)*(1-.25*die)+8; run=i*13.
    yy=y-12; bend=(N(x*.0,yy+run*.0-run,30,2)-.5)*26*np.clip(yy/top,0,1)*lean+math.sin(i*.8)*2; a=np.abs(x+bend); u=np.clip(yy/top,0,1.2)
    wide=27*(.55+.45*grow)*np.sqrt(np.clip(1-((u-.16)/.86)**2,0,1))*(1-.42*np.clip(u,0,1)); body=1-a/(wide+.01)                                  # a drop: widest low down, drawn in again at the foot
    lick=N(x*1.35,yy*.62-run*1.0,15,3)-.5; v=body*.95+.12+lick*(.75+1.1*np.clip(u,0,1))-u*.28-die*(.35+N(x,yy-run,11,2)*1.1)
    foot=np.hypot((x+bend*.0)/(24*(.6+.4*grow)),(y-14)/13.); v=np.where(y<14,np.minimum(v+.1,1.0-foot**2+lick*.9),v); v=np.where((wide<1)&(y>=12),-1,v)
    px=paint(np.clip(v,-1,.999),FIRE); r=np.random.RandomState(seed+9)
    for q in range(12):                                              # embers going up
        s=r.rand(); k=(t*1.25-s*.55); 
        if 0<k<.7: X=int(w/2+(r.rand()-.5)*44+math.sin(k*9+q)*5); Y=int(h-14-k*165*(.6+.5*r.rand())); z=2 if k<.4 else 1; px[max(0,Y):max(0,Y+z),X:X+z]=FIRE[6 if k<.3 else 4]
    return halo(px,x,y-46*grow,56,(255,120,40),.34*(1-die)*grow,.78,1.15)
save('flame',[flame(i) for i in range(12)]); save('flameb',[flame(i,seed=12,lean=-1.2) for i in range(12)])

def burst(i,n=12,seed=1,w=168,cols=FIRE,glow=(255,130,50),R0=68,sm=None,speck=True):
    """A ball that swells, rolls over into rags and goes out. The rim cools first."""
    x,y=grid(w,w); N=Noise(seed); t=(i+.7)/n; r=np.hypot(x,y*1.06-4*t); a=np.arctan2(y,x); rad=R0*(1-(1-t)**3.2); lob=N(np.cos(a)*3+7,np.sin(a)*3+7+t*.5,1,2); edge=rad*(.66+.55*lob); roll=N(x*(1.25-.5*t),y*(1.25-.5*t)-t*26,17,3)
    heat=1.16-.98*t; v=(1-(r/(edge+.1))**1.7)*.85+heat*.42-.2+(roll-.5)*(.7+.7*t)-t*.30; v=np.where(r<edge,v,-1); tear=smooth(.38,1.0,t)*1.02; v=np.where(N(x+40,y-t*20,13,3)<tear*.88,-1,v); px=paint(np.clip(v,-1,.999),cols)
    if sm is not None:                                                # smoke left behind the fire
        v2=(1-(r/(edge*1.04+.1))**2)*.8+(N(x-9,y-t*34,19,3)-.5)*1.1-abs(t-.62)*1.5+.1; v2=np.where(N(x,y-t*30,15,3)<max(0,t-.62)*2,-1,v2); s=paint(np.clip(v2,-1,.999),sm); s[...,3]=(s[...,3]*.75).astype(np.uint8); px=over(px,s)
    if speck: px=specks(px,seed+4,t,26,w/2,w/2,82*w/168,(cols[-1],cols[4]))
    return halo(px,x,y,rad*1.25+8,glow,.38*max(0,1-t*1.35))
save('fireburst',[burst(i,sm=SMOKE) for i in range(12)]); save('darkburst',[burst(i,12,5,136,VIO,(130,70,230),54,[(24,16,44,70),(36,24,64,140),(52,36,88,180)]) for i in range(12)])
save('smoke',[burst(i,11,71,128,SMOKE,(40,30,60),50,None,False) for i in range(11)]); save('dust',[burst(i,10,9,84,DUST,(200,180,150),34,None,False) for i in range(10)])

def crystal(px,x,y,x0,y0,x1,y1,wd,tone):
    """A cut crystal with a lit face, a dark face, a ridge between them and a bright tip."""
    C=[(24,52,120),(48,102,186),(84,158,226),(134,204,248),(190,234,255),(240,252,255)]; dx,dy=x1-x0,y1-y0; L=math.hypot(dx,dy)+.01; u=((x-x0)*dx+(y-y0)*dy)/L/L; p=((x-x0)*dy-(y-y0)*dx)/L; tip=.72; lim=np.where(u<tip,wd*(.72+.28*np.clip(u/tip,0,1)),wd*(1-np.clip((u-tip)/(1-tip),0,1))); m=(u>=0)&(u<=1)&(np.abs(p)<=lim)
    ridge=wd*.18; c=np.zeros(px.shape,np.uint8); lit=np.clip(1+np.round(u*2.4)+tone,0,4).astype(int); pal=np.array(C); left=p>ridge; col=np.where(left[...,None],pal[np.clip(lit+1,0,5)],pal[np.clip(lit-1,0,5)]); streak=((u*L*.5+p*1.2).astype(int)%17==0)&left; col=np.where(streak[...,None],pal[5],col); col=np.where((np.abs(p-ridge)<.75)[...,None],pal[5],col); rim=np.abs(p)>lim-1; col=np.where(rim[...,None],pal[0 if tone<0 else 1],col); col=np.where((u>.93)[...,None],pal[5],col); c[...,:3]=col; c[...,3]=235; px[m]=c[m]
def ice(i,n=12,seed=4,w=136,h=128):
    x,y=floor(w,h); px=np.zeros((h,w,4),np.uint8); r=np.random.RandomState(seed); t=i/(n-1); S=[]
    for q in range(9): bx=(q-4)*11.5+r.uniform(-4,4); S.append((bx,(bx/46)*.55+r.uniform(-.08,.08),(100-abs(bx)*1.25)*r.uniform(.72,1.08),r.uniform(6,9.5),r.uniform(0,.12)))
    S.sort(key=lambda s:-s[2]); 
    for q,(bx,tilt,L,wd,late) in enumerate(S):
        k=np.clip((t*4.2-late*4),0,1); k=1-(1-k)**3; k*=1.0+.10*max(0,1-abs(t-.27)*9); l=L*k
        if l>3: crystal(px,x,y,bx*.8,3+abs(bx)*.03,bx*.8+l*tilt,3+l,wd,-1 if q<3 else 0 if q<6 else 1)
    N=Noise(seed+2); f=smooth(.58,1,t); g=N(x,y,9,2); a=px[...,3]>0; crack=a&(np.abs(g-.5)<.03)&(t>.45); px[crack,:3]=(240,252,255); px[a&(N(x+30,y,10,2)<f*.95)]=0
    mist=(1-np.hypot(x/60,(y-5)/9))*.9+(N(x-i*3,y,12,2)-.5)*.9-.1-max(0,t-.6)*1.6; m=paint(np.clip(np.where(mist>0,mist,-1),-1,.999),[(150,210,245,60),(190,232,255,110),(230,248,255,150)]); px=over(m,px)
    px=specks(px,seed,max(0,t-.12),16,w/2,h-34,70,((255,255,255,255),(150,216,250,255)),0,2); return halo(px,x,y-40,64,(110,190,255),.26*(1-f)*min(1,t*5),1,.9)
save('icespike',[ice(i) for i in range(12)]); save('icespikeb',[ice(i,seed=19) for i in range(12)])

def pillar(i,n=12,w=112,h=208):
    x,y=floor(w,h); t=(i+.5)/n; N=Noise(31); wd=26*smooth(0,.22,t)*(1-smooth(.5,1,t))+1.5; a=np.abs(x); fl=N(x*2.4,y*.45-i*22,16,2)-.5; core=1-a/(wd+.01); v=np.where(core>0,.34+core*.72+fl*.34,-1)
    v=v*np.clip((y-4)/8+.55,0,1)*1.; v=np.where((v>0)&(y>h-64),v-(y-h+64)/64*.75+fl*.2,v); px=paint(np.clip(np.where(v>.02,v,-1),-1,.999),HOLY)            # fades out upwards instead of being cut off
    for k,(s,al) in enumerate(((1,1),(.7,.8))):
        q=np.clip(t*1.5-k*.16,0,1); rx=(50*(1-(1-q)**2.4))*s+4; e=np.hypot(x/rx,(y-12)/(rx*.22)); ring=np.where(np.abs(e-1)<.12+.05*(1-q),(1-q)*1.25*al,-1); rp=paint(np.clip(np.where(ring>.05,ring,-1),-1,.999),HOLY); px=over(rp,px) 
    r=np.random.RandomState(6)
    for q in range(26):
        s=r.rand(); X=int(w/2+(r.rand()-.5)*70); k=(t*1.3-s*.5); Y=int(h-14-k*230*(.4+.6*r.rand()))
        if 0<k<.75 and 0<=Y<h-2: z=2 if k<.45 else 1; px[Y:Y+z,X:X+z]=HOLY[5]
    return halo(px,x,y-70,84,(255,214,120),.36*(1-smooth(.5,1,t))*smooth(0,.2,t),.62,1.25)
save('pillar',[pillar(i) for i in range(12)])

def heal(i,n=12,w=112,h=144):
    """Green light turning up round the healed one, with leaves of light and a few crosses."""
    x,y=floor(w,h); t=i/(n-1); px=np.zeros((h,w,4),np.uint8); G=[(30,110,70,120),(58,170,96,200),(110,222,130,240),(180,250,178,255),(240,255,228,255)]
    for k in range(3):
        for q in range(46):                                           # ribbons winding upwards
            u=q/45; ph=t*1.55-u*.5-k*.10
            if not 0<ph<1: continue
            a=u*3.4+k*2.094+t*5; rad=34*(1-.35*ph); X=w/2+math.cos(a)*rad; Y=h-14-ph*104-math.sin(a)*rad*.24; z=max(1,int(4.2*(1-u)*(1-ph*.6))); c=G[4] if u<.16 else G[3] if u<.4 else G[2] if u<.7 else G[1]
            if math.sin(a)>0.2: c=c[:3]+(int(c[3]*.6),)
            X=int(X);Y=int(Y); px[max(0,Y-z//2):Y+(z+1)//2+0,max(0,X-z//2):X+(z+1)//2]=c
    r=np.random.RandomState(11)
    for q in range(11):
        s=r.rand()*.5; X=int(r.uniform(16,w-18)); k=t*1.2-s; L=r.randint(2,5); Y=int(h-20-k*84-r.randint(0,26))
        if 0<k<.62 and Y>8:
            c=G[4] if k<.3 else G[3]; L=L if k<.45 else L-1; px[Y-L:Y+L+2,X:X+2]=c; px[Y:Y+2,X-L:X+L+2]=c
    e=np.hypot(x/(44*min(1,t*3)+2),(y-11)/(10*min(1,t*3)+1)); v=np.where(np.abs(e-1)<.07,(.62+.3*np.sin(np.arctan2(y-11,x)*3+t*9))*(1-smooth(.4,.95,t)),-1); px=over(px,paint(np.clip(np.where(v>.06,v,-1),-1,.999),G)); return halo(px,x,y-44,60,(110,240,140),.30*math.sin(min(1,t*1.1)*math.pi)**.7,.8,1.15)
save('heal',[heal(i) for i in range(12)])

def hit(i,n=8,w=120):
    """Struck: a white flash, uneven needles of light, chips flying. White so it can be tinted."""
    x,y=grid(w,w); t=(i+.4)/n; r=np.hypot(x,y); a=np.arctan2(y,x); rs=np.random.RandomState(5); v=np.full((w,w),-1.); out=1-(1-t)**3
    for q in range(11):
        b=q*2*math.pi/11+rs.uniform(-.2,.2); L=rs.uniform(30,58)*(1.15 if q%3==0 else .8); d=x*math.cos(b)+y*math.sin(b); p=np.abs(-x*math.sin(b)+y*math.cos(b)); head=L*out; tail=L*max(0,t*1.35-.28); u=(d-tail)/(head-tail+.01); th=np.sqrt(np.clip(u*(1-u),0,1))*7.4*(1-t)**.8; v=np.maximum(v,np.where((u>0)&(u<1)&(p<th),1-p/(th+.01)*.55-t*.35,-1))
    core=15*(1-t*1.9); v=np.where(r<core,1,v); C=[(150,150,190,150),(196,196,226,220),(228,228,246,250),(246,246,255,255),(255,255,255,255)]; px=paint(np.clip(np.where(v>0,v,-1),-1,.999),C)
    q=14+34*out; ring=np.where((np.abs(r-q)<1.9*(1-t))&(np.sin(a*3+1)>-.2),.55*(1-t),-1); px=over(px,paint(np.clip(np.where(ring>.1,ring,-1),-1,.999),C)); px=specks(px,8,t,14,w/2,w/2,60,((255,255,255,255),(210,210,235,255)),0,3); return halo(px,x,y,44,(255,255,255),.42*(1-t)**2)
save('hit',[hit(i) for i in range(8)])

def ball(i,cols,glow,n=6,w=84,h=48,seed=2,core=9.5):
    """Flies to the right with a rolling tail behind it."""
    x,y=grid(w,h); N=Noise(seed); X=x-22; r=np.hypot(X,y); t=np.clip(-X/58,0,1); f=N(x*.8+i*64/n*1.,y*1.2,10,3)-.5; wag=np.sin(i*2*math.pi/n+x*.13)*2.4*t; tail=np.where(X<3,1.05-np.abs(y+wag)/(12.5*(1-t)**.75+.01)*.85-t*.62+f*.95,-1); v=np.maximum(1.3-r/core*.72,np.where(r<core,-1,tail)); v=np.where(X>0,1.3-r/core*.72,v); v=np.where(v>.03,v,-1); px=paint(np.clip(v,-1,.999),cols); return halo(px,X,y,22,glow,.42)
save('fireball',[ball(i,FIRE,(255,130,50)) for i in range(6)]); save('orb',[ball(i,VIO,(140,80,240),w=72,h=40,seed=9,core=8.5) for i in range(6)]); save('light',[ball(i,HOLY,(255,220,130),w=72,h=40,seed=5,core=8.5) for i in range(6)])
SHADE=[(30,8,34,90),(66,14,52,190),(118,24,70,240),(170,40,80,255),(216,70,92,255),(246,120,116,255),(255,196,176,255)]; save('shade',[ball(i,SHADE,(220,60,90),w=76,h=44,seed=12,core=9) for i in range(6)])

def crater(i,n=12,w=256,h=224):
    """The ground thrown up: a dome of fire, a ring running out, stones on arcs, smoke at the end."""
    x,y=floor(w,h); N=Noise(55); t=(i+.6)/n; R0=116*(1-(1-t)**3); r=np.hypot(x,(y-8)*1.08); a=np.arctan2(y-8,x); lob=N(np.cos(a)*3+3,np.sin(a)*3+9,1,2); edge=R0*(.62+.6*lob); roll=N(x*.9,y*.9-t*44,22,3)-.5; v=(1-(r/(edge+.1))**1.5)*.95+.52-t*.95+roll*(.75+.6*t); v=np.where(r<edge,v,-1); v=np.where(N(x+9,y-t*40,17,3)<smooth(.36,.95,t)*.95,-1,v); v=np.where(y<5,np.minimum(v,1-np.hypot(x/(edge.max()+1),(y-5)/5)),v); px=paint(np.clip(v,-1,.999),FIRE)
    v2=(1-(r/(edge*1.12+.1))**2)*.85+(N(x,y-t*52,24,3)-.5)*1.1-abs(t-.66)*1.4; v2=np.where(N(x+70,y-t*46,19,3)<max(0,t-.6)*2.1,-1,v2); s=paint(np.clip(v2,-1,.999),SMOKE); px=over(px,s); q=1-(1-min(1,t*1.5))**2; e=np.hypot(x/(108*q+4),(y-15)/(13*q+2)); ring=np.where(np.abs(e-1)<.07+.05*(1-q),(.62-t*.9)*(.6+N(x,y,9,2)*.8),-1); px=over(px,paint(np.clip(np.where(ring>.06,ring,-1),-1,.999),FIRE)); rr=np.random.RandomState(58)
    for z in range(20):
        b=math.radians(rr.randint(22,158)); s=rr.uniform(90,190); X=int(w/2+math.cos(b)*s*t); Y=int(h-12-(math.sin(b)*s*t*1.7-190*t*t)); g=rr.randint(3,8)
        if 0<Y<h-g-1 and 0<X<w-g: px[Y:Y+g,X:X+g]=(98,84,84,255); px[Y:Y+max(1,g//3),X:X+g]=(156,138,130,255); px[Y+g-1:Y+g,X:X+g]=(52,42,50,255)
    return halo(px,x,y-20,110,(255,130,50),.42*max(0,1-t*1.4),1.1,.8)
save('crater',[crater(i) for i in range(12)])
