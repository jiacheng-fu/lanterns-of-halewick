"""match_pixels.py : draws a sprite again with larger (or smaller) pixels, so that everything in the world has pixels of about the same size as the people.
Keeps the colours of the picture, crisp shapes and the dark line round it."""
import numpy as np
from PIL import Image
LUM=np.array([.3,.59,.11])
def weights(n,f,at,m):
    """how much of each of n old pixels falls into each of m new ones; 'at' is the old place where new pixel 0 begins"""
    a=at+np.arange(m)[:,None]*f; o=np.arange(n)[None]; return np.clip(np.minimum(a+f,o+1)-np.maximum(a,o),0,None)/f
def lined(a):
    """how much of the edge is a dark line"""
    m=a[...,3]>127; p=np.pad(m,1); e=m&~(p[:-2,1:-1]&p[2:,1:-1]&p[1:-1,:-2]&p[1:-1,2:]); return ((a[e][:,:3]/255.)@LUM<.25).mean() if e.any() else 0
def shrink(a,f,ax,ay,W,H,line=None,cover=.46,ink=.42,pal=None):
    """a: old picture; f: old pixels in a new one; (ax,ay): the old point that lands on the middle of the bottom edge; W,H: new size"""
    m=a[...,3]>127; ys,xs=np.nonzero(m); out=np.zeros((H,W,4),np.uint8)
    if not len(ys): return out
    line=lined(a) if line is None else line; wx=weights(a.shape[1],f,ax-W/2*f,W); wy=weights(a.shape[0],f,ay-H*f,H)
    cols,ix=np.unique(a[m][:,:3].reshape(-1,3),axis=0,return_inverse=True); ix=ix.ravel()
    if pal is not None and len(cols)>96: d=((cols[:,None].astype(int)-pal[None].astype(int))**2).sum(2).argmin(1); ix=d[ix]; cols=pal
    elif len(cols)>96: # painted ones: fewer colours first
        q=Image.fromarray(a[m][:,:3].reshape(1,-1,3)).quantize(64,method=0,dither=0); cols=np.array(q.getpalette()[:192]).reshape(-1,3)[:64]; ix=np.array(q).ravel()
    K=len(cols); lum=cols@LUM/255; idx=np.full(m.shape,-1); idx[m]=ix; share=np.zeros((K,H,W))
    # what stands out from all that is round it, an eye or a tooth, counts for more, or it would be lost
    L=np.zeros(m.shape); L[m]=lum[ix]; pm=np.pad(m,2).astype(float); pl=np.pad(L,2)*pm; box=lambda v:sum(v[2+dy:2+dy+m.shape[0],2+dx:2+dx+m.shape[1]] for dy in range(-2,3) for dx in range(-2,3)); mean=box(pl)/np.maximum(box(pm),1); say=1+3.2*np.clip(L-mean-.13,0,.4)*m
    for k in range(K): share[k]=wy@((idx==k)*say)@wx.T
    cov=wy@m@wx.T; on=cov>=cover
    lab=cols/255.*np.array([1.1,1.5,.9]); D=((lab[:,None]-lab[None])**2).sum(2)
    cost=np.tensordot(D,share,1)-.02*share*(1+0*cov); cost[share<.12*np.maximum(cov,1e-6)]=9; pick=cost.argmin(0)
    dark=lum<.16; dk=share[dark].sum(0)/np.maximum(cov,1e-6); 
    if dark.any(): best=np.where(dark[:,None,None],share,-1).argmax(0); pick=np.where(dk>ink,best,pick)
    p=np.pad(on,1); edge=on&~(p[:-2,1:-1]&p[2:,1:-1]&p[1:-1,:-2]&p[1:-1,2:]); rgb=cols[pick].astype(float)
    if line>.55: # its own dark line, one new pixel thick
        for y,x in zip(*np.nonzero(edge)):
            sh=share[:,y,x]; d=np.where(lum<.27,sh,0)
            if d.max()>.08: rgb[y,x]=cols[d.argmax()]
            else: t=rgb[y,x]*.45; rgb[y,x]=cols[((cols-t)**2).sum(1).argmin()] if ((cols-t)**2).sum(1).min()<1800 else t
    out[on,:3]=rgb[on].astype(np.uint8); out[on,3]=255
    q=np.pad(on,1).astype(int); near=sum(q[1+dy:H+1+dy,1+dx:W+1+dx] for dy in (-1,0,1) for dx in (-1,0,1))-on; out[on&(near==0)]=0
    return out
def grow(a,near=0):
    """twice as many pixels each way, corners rounded (Scale2x). near: how far apart two shades may be and still count as one"""
    p=np.pad(a,((1,1),(1,1),(0,0)),'edge'); e=p[1:-1,1:-1]; b,h,d,f=p[:-2,1:-1],p[2:,1:-1],p[1:-1,:-2],p[1:-1,2:]; eq=(lambda x,y:(np.abs(x.astype(int)-y).sum(2)<=near)&(x[...,3]==y[...,3])) if near else lambda x,y:(x==y).all(2); o=np.repeat(np.repeat(e,2,0),2,1); go=~eq(b,h)&~eq(d,f)
    for (y,x),(u,v) in {(0,0):(d,b),(0,1):(b,f),(1,0):(d,h),(1,1):(h,f)}.items(): t=go&eq(u,v); q=o[y::2,x::2]; q[t]=u[t]
    return o
def palette(a,n=64):
    """at most n colours that say it all, the same for every picture of one sheet"""
    c=np.unique(a[a[...,3]>127][:,:3],axis=0)
    if len(c)<=96: return None
    q=Image.fromarray(a[a[...,3]>127][:,:3].reshape(1,-1,3)).quantize(n,method=0,dither=0); return np.unique(np.array(q.getpalette()[:3*n],np.uint8).reshape(-1,3),axis=0)
def grade(a,sat=(0,.62),lum=(.2,.56),pull=.75):
    """brings a picture that is far too bright, too dark or too loud most of the way back among the others; the dark line stays dark"""
    m=a[...,3]>127
    if not m.any(): return lambda x:x
    c=a[m][:,:3]/255.; mx,mn=c.max(1),c.min(1); s=((mx-mn)/np.maximum(mx,.01)).mean(); l=(c@LUM).mean(); ks=1; g=1
    if s>sat[1]: ks=1+(sat[1]/s-1)*pull
    body=c[(c@LUM)>.06]; bl=(body@LUM).mean() if len(body) else l
    want=lum[0]*bl/max(l,.01) if l<lum[0] else lum[1]*bl/l if l>lum[1] else None
    if want:
        lo,hi=.4,2.2
        for _ in range(24): g=(lo+hi)/2; v=(np.maximum(body@LUM,1e-4)**g).mean(); lo,hi=(g,hi) if v>want else (lo,g)
        g=1+(g-1)*pull
    if abs(g-1)<.02 and ks==1: return lambda x:x
    def go(x):
        y=x.copy(); c=x[...,:3]/255.; L=(c@LUM)[...,None]; k=np.clip((L-.05)/.08,0,1); n=np.maximum(L,1e-4)**g; c2=c*(1+(n/np.maximum(L,1e-4)-1)*k); G=(c2@LUM)[...,None]; c2=G+(c2-G)*(1+(ks-1)*k); y[...,:3]=np.clip(c2*255+.5,0,255).astype(np.uint8); return y
    go.said=f'sat {s:.2f} x{ks:.2f} lum {l:.2f} gamma {g:.2f}'; return go
def soften(a,least=.03,most=.115):
    """The people have hardly any black: their darkest parts are deep brown or blue. A picture with much black in it has that turned into dark shades of its own colours."""
    m=a[...,3]>127; c=a[m][:,:3]/255.; l=c@LUM; black=(l<.09).mean() if len(l) else 0; t=most*np.clip((black-least)/.14,0,1)
    if t<.02: return lambda x:x
    mid=c[(l>.12)&(l<.6)]; tint=mid.mean(0) if len(mid) else np.ones(3); tint=tint/max(tint@LUM,.01)*.6+.4; tint/=tint@LUM
    def go(x): y=x.copy(); q=x[...,:3]/255.; L=(q@LUM)[...,None]; y[...,:3]=np.clip((q+(np.sqrt(L*L+t*t)-L)*tint)*255+.5,0,255).astype(np.uint8); return y
    go.said=f'black {black:.2f} lift {t:.2f}'; return go
def speckle(a):
    """how far brightness jumps from one dot to the next, inside the picture"""
    m=a[...,3]>127; l=(a[...,:3]/255.)@LUM; v=[np.abs(np.diff(l,axis=x))[(m[:,1:]&m[:,:-1]) if x else (m[1:]&m[:-1])] for x in (0,1)]; v=np.concatenate(v); return v.mean() if len(v) else 0
def calm(a,usual=.115,most=.48,least=0):
    """The people are shaded in flat patches. A picture that glitters has each dot drawn towards those neighbours that are nearly its own shade: patches come together, while eyes, blades and outlines, which stand far apart from what is beside them, stay."""
    s=speckle(a); k=max(least,most*np.clip((s-usual)/.055,0,1))
    if k<.08: return lambda x:x
    def go(x):
        for turn in range(2):
            y=x[...,:3]/255.; m=x[...,3]>127; L=y@LUM; P=lambda q,f=0:np.pad(q,((1,1),(1,1))+((0,0),)*(q.ndim-2),constant_values=f); Y,M,Q=P(y),P(m,False),P(L); n=np.zeros_like(y); w=np.zeros_like(L); h,b=L.shape
            for j,i,g in ((0,1,1),(0,-1,1),(1,0,1),(-1,0,1),(1,1,.5),(1,-1,.5),(-1,1,.5),(-1,-1,.5)):
                q=Q[1+j:1+j+h,1+i:1+i+b]; z=M[1+j:1+j+h,1+i:1+i+b]*g*np.clip(1-np.abs(Y[1+j:1+j+h,1+i:1+i+b]-y).max(-1)/.3,0,1); n+=Y[1+j:1+j+h,1+i:1+i+b]*z[...,None]; w+=z
            t=(k*np.clip(w/1.5,0,1))[...,None]; y=np.where(w[...,None]>.05,y*(1-t)+n/np.maximum(w,.05)[...,None]*t,y); x=x.copy(); x[...,:3]=np.where(m[...,None],np.clip(y*255+.5,0,255),x[...,:3]).astype(np.uint8)
        return x
    go.said=f'speckle {s:.2f} calm {k:.2f}'; return go
def flat(a,n=13):
    """back to a small box of paints: every dot takes the nearest of n colours found in a, so softened patches have edges again. The rarest strong colours (eyes) are kept as they are."""
    from scipy.cluster.vq import kmeans2
    px=a[a[...,3]>127][:,:3].astype(float); box,_=kmeans2(px,n,iter=30,minit='++',seed=7); hot=lambda x:(x.max(-1)-x.min(-1))>120
    def go(x):
        m=(x[...,3]>127)&~hot(x[...,:3].astype(int)); q=x[m][:,:3].astype(float); x=x.copy()
        if len(q): x[m,:3]=box[((q[:,None]-box[None])**2).sum(-1).argmin(1)].astype(np.uint8)
        return x
    return go
def rim(a,k=.42):
    """a dark line, one pixel, round a picture that has none: each bit takes the darkened colour of what it touches"""
    h,w=a.shape[:2]; m=a[...,3]>127; o=a.copy()
    for y in range(h):
        for x in range(w):
            if m[y,x]: continue
            c=[a[y+j,x+i,:3] for j,i in ((0,1),(0,-1),(1,0),(-1,0)) if 0<=y+j<h and 0<=x+i<w and m[y+j,x+i]]
            if c: o[y,x,:3]=(np.mean(c,0)*k).astype(np.uint8); o[y,x,3]=255
    return o
