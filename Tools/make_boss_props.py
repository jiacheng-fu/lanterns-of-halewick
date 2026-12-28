"""Draws the things the great foes throw, drop and swing: an oil barrel, a boulder, an anchor, a red candle, a good and a bad apple.
Run from the project folder: python Tools/make_boss_props.py"""
import numpy as np, math
from PIL import Image
OUT='Assets/RPG/Resources/Fx/'; INK=(38,26,40)
def finish(px,m):
    """a dark line all round, inside the frame"""
    p=np.pad(m,1); e=~m&(p[:-2,1:-1]|p[2:,1:-1]|p[1:-1,:-2]|p[1:-1,2:]); px[e]=INK+(255,); return Image.fromarray(px)
def new(w,h): return np.zeros((h,w,4),np.uint8)
def save(name,fr): w,h=fr[0].size; s=Image.new('RGBA',(w*len(fr),h)); [s.paste(f,(i*w,0)) for i,f in enumerate(fr)]; s.save(OUT+f'{name}_{len(fr)}.png',optimize=True)
def barrel(fuse,w=26,h=32):
    px=new(w,h); y,x=np.mgrid[0:h,0:w]; cx=w/2-.5; t=(y-9)/20; half=7.4+2.6*np.sin(np.clip(t,0,1)*math.pi); m=(y>=8)&(y<h-1)&(np.abs(x-cx)<=half); u=(x-cx)/half
    wood=[(92,54,38),(128,78,48),(164,106,62),(196,138,82),(150,94,56)]; b=np.clip(((1-np.abs(u+.32))*3.6).astype(int),0,3)
    for i in range(4): px[m&(b==i)]=wood[i]+(255,)
    for k in (-.52,0,.5): px[m&(np.abs(u-k)*half<.5)]=wood[0]+(255,)
    for r in (12,13,24,25): s=m&(y==r); px[s]=np.where((np.abs(u+.3)<.25)[s][:,None],(196,200,214,255),(112,112,134,255) if r%2==0 else (78,76,98,255))
    lid=((x-cx)/7)**2+((y-9)/2.4)**2<1; px[lid]=(176,120,72,255); px[lid&(y<9)]=(206,150,94,255); m|=lid; red=(np.abs(x-cx)<3.4)&(y>15)&(y<22)&((x-cx)**2/11+(y-19)**2/13<1); px[red]=(196,44,44,255); px[red&(x<cx-.5)&(y<19)]=(240,110,80,255)
    im=np.array(finish(px,m)); cord=[(cx,8),(cx,7),(cx+1,6),(cx+2,5),(cx+2,4)]
    for a,b_ in cord: im[int(b_),int(a)]=(214,196,150,255)
    f=[(0,0),(1,0),(0,-1),(-1,0),(0,1)] if fuse else [(0,0),(1,-1),(-1,-1),(0,-2),(1,1)]
    for i,(a,b_) in enumerate(f): im[3+b_,int(cx)+2+a]=((255,250,200) if i==0 else (255,176,56) if i<3 else (240,96,40))+(255,)
    return Image.fromarray(im)
save('barrel',[barrel(0),barrel(1)])
def boulder(k,w=38,h=36):
    px=new(w,h); y,x=np.mgrid[0:h,0:w]; cx,cy=w/2-.5,h/2-.5; dx,dy=x-cx,y-cy; a=np.arctan2(dy,dx)-k*math.pi/2; r=np.hypot(dx,dy); R=14.6+1.3*np.sin(a*3+1)+.9*np.sin(a*7+2); m=r<R
    # flat faces that turn with it, lit from the upper left whatever way it lies
    c,s=math.cos(-k*math.pi/2),math.sin(-k*math.pi/2); ox,oy=dx*c-dy*s,dx*s+dy*c; seeds=[(-7,-6),(5,-9),(9,3),(-2,2),(-9,7),(3,11),(-1,-13),(12,-4)]; near=np.argmin([np.hypot(ox-p,oy-q) for p,q in seeds],0); dd=np.sort([np.hypot(ox-p,oy-q) for p,q in seeds],0)
    ton=[(78,74,86),(106,102,112),(138,134,140),(172,168,166)]; lit=np.array([(-(p*math.cos(k*math.pi/2)-q*math.sin(k*math.pi/2))-(p*math.sin(k*math.pi/2)+q*math.cos(k*math.pi/2))) for p,q in seeds]); v=np.clip(((lit[near]-dx*.5-dy*.7)/13+1.6),0,3.99).astype(int)
    for i in range(4): px[m&(v==i)]=ton[i]+(255,)
    px[m&(dd[1]-dd[0]<.9)]=(62,58,72,255); moss=m&np.isin(near,(1,6))&(dd[1]-dd[0]>1.2+1.3*np.sin(ox*.9)*np.sin(oy*1.1+1)); px[moss]=(96,132,66,255); px[moss&(v>1)]=(136,170,84,255)
    return finish(px,m)
save('boulder',[boulder(i) for i in range(4)])
def anchor(w=44,h=52):
    px=new(w,h); y,x=np.mgrid[0:h,0:w]; cx=w/2-.5; r=np.hypot(x-cx,y-6); ring=(r<5.2)&(r>2.6); shank=(np.abs(x-cx)<2.6)&(y>9)&(y<47); bar=(np.abs(y-15)<2.1)&(np.abs(x-cx)<11); R=np.hypot((x-cx)*.98,(y-28)); arc=(R<20.5)&(R>15.6)&(y>31); fl=np.zeros_like(arc)
    for s in (-1,1): a,b=(x-cx)*s-17,y-29; fl|=(b>-5)&(b<7)&(a>-6+b*.15)&(a<4-np.abs(b-3)*.5)&(np.abs(a+1)<(b+6)*.75)
    m=ring|shank|bar|arc|fl; px[m]=(92,104,118,255); px[m&~np.roll(m,1,1)]=(168,190,196,255); px[m&~np.roll(m,1,0)]=(150,174,182,255); px[m&~np.roll(m,-1,1)]=(62,68,86,255); rust=m&(np.sin(x*.7+y*.35)+np.sin(y*.6-x*.4)>1.3); px[rust]=(150,86,54,255); weed=m&(np.sin(x*.9)+np.sin(y*.45+2)>1.5); px[weed]=(70,120,84,255); return finish(px,m)
save('anchor',[anchor()])
def link(w=20,h=12): px=new(w,h); y,x=np.mgrid[0:h,0:w]; e=((x-9.5)/8.6)**2+((y-5.5)/4.4)**2; m=(e<1)&(e>.32); px[m]=(104,114,128,255); px[m&(y<5)]=(164,180,190,255); return finish(px,m)
save('link',[link()])
def candle(i,w=22,h=34):
    px=new(w,h); y,x=np.mgrid[0:h,0:w]; cx=w/2-.5; dish=((x-cx)/8.4)**2+((y-29.5)/2.9)**2<1; wax=(np.abs(x-cx)<4)&(y>13)&(y<30); m=dish|wax; px[dish]=(120,88,52,255); px[dish&(y<29)]=(176,134,72,255); px[wax]=(168,30,42,255); px[wax&(x<cx-1)]=(214,58,58,255); px[wax&(x>cx+2)]=(116,20,38,255); px[wax&(y<16)]=(238,110,92,255); drip=wax&(np.abs(x-cx+2)<1)&(y>16)&(y<22); px[drip]=(238,110,92,255); im=np.array(finish(px,m)); im[12:14,int(cx)]=(40,26,30,255)
    if i<3:
        s=(0,1,-1)[i]; hh=(10,11,9)[i]; t=(12-y)/hh; wd=3.6*np.sin(np.clip(t,0,1)**.62*math.pi); c=cx+s*np.clip(t,0,1)**2*1.6; f=(t>=0)&(t<1)&(np.abs(x-c)<wd); im[f]=(232,52,60,255); im[f&(np.abs(x-c)<wd*.62)&(t<.75)]=(255,140,90,255); im[f&(np.abs(x-c)<wd*.34)&(t<.5)]=(255,236,190,255)
    else: im[8:11,int(cx)+1]=(150,150,160,200); im[4:7,int(cx)]=(150,150,160,130)
    return Image.fromarray(im)
save('candle',[candle(i) for i in range(4)])
def apple(good,w=22,h=24):
    px=new(w,h); y,x=np.mgrid[0:h,0:w]; cx=w/2-.5; l=((x-cx+3.4)/5.7)**2+((y-14.5)/7.2)**2; r=((x-cx-3.4)/5.7)**2+((y-14.5)/7.2)**2; m=(l<1)|(r<1); C=[(196,120,20),(244,184,48),(255,226,110),(255,250,210)] if good else [(92,40,40),(150,46,44),(186,74,52),(220,130,90)]; px[m]=C[1]+(255,); px[m&(x-cx+(y-14)*.7>5)]=C[0]+(255,); px[m&((x-cx+4)**2+(y-12)**2<12)]=C[2]+(255,); px[m&((x-cx+5)**2+(y-11)**2<3)]=C[3]+(255,)
    if not good: hole=((x-cx-3)**2+(y-15)**2<6); px[hole]=(60,34,30,255); px[(x==int(cx)+4)&(np.abs(y-14)<1)]=(170,200,110,255)
    im=np.array(finish(px,m)); im[4:8,int(cx)]=(92,58,40,255); leaf=((x-cx-4)/3.6)**2+((y-5)/1.8)**2<1; im[leaf]=((120,176,72) if good else (110,104,60))+(255,); return Image.fromarray(im)
save('apple',[apple(0)]); save('goldapple',[apple(1)])
def arm(w=30,h=14):
    px=new(w,h); y,x=np.mgrid[0:h,0:w]; rod=(np.abs(y-7+np.sin(x*.18)*.8)<1.7)&(x>4)&(x<20); knob=((x-4.5)**2+(y-5)**2<5.5)|((x-4.5)**2+(y-9)**2<5.5)|((x-20)**2+(y-7)**2<6); f=np.zeros_like(rod)
    for a in (-3,0,3): f|=(np.abs(y-7-a*(x-20)/7)<.8)&(x>19)&(x<28-abs(a)*.5)
    m=rod|knob|f; px[m]=(214,206,184,255); px[m&~np.roll(m,1,0)]=(246,240,220,255); px[m&~np.roll(m,-1,0)]=(160,146,132,255); return finish(px,m)
save('bonearm',[arm()])
