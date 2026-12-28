"""unify_sprites.py ORIGINALS OUT MONSTERS_TXT [names] : draws every monster, animal and small beast again to sit beside the people: pixels of about the same size, colours no louder or darker than the rest, a dark line round each.
ORIGINALS holds Monsters, Animals and Critters as they were drawn (kept in Tools/originals). MONSTERS_TXT comes from StyleAudit.Dump."""
import sys,os,glob,shutil
from math import ceil
from match_pixels import *
from concurrent.futures import ProcessPoolExecutor as Pool
A,O,T=sys.argv[1:4]; ONLY=set(sys.argv[4:]); ppu=dict(cow=35,sheep=40,pig=41,dog=36,cat=48,camel=27,chicken=58)
WANT=dict(cat=.58,chicken=.52,dog=.66,cow=.68,pig=.66,sheep=.66,camel=.74)
STONE=dict(golem=.85,icegolem=.6,gharial=.6) # so many small stones and bones that the sun turns them to confetti
KEEP=set('gloom shade wisp douter'.split()) # meant to be as dark or as pale as they are
def rd(p): a=np.array(Image.open(p).convert('RGBA')); a[a[...,3]<128]=0; return a
def ratio(px): return .66/px if px<.575 else .95/px if px>1.12 else 1
def cells(a,c,r): h,w=a.shape[0]//r,a.shape[1]//c; return [a[y*h:y*h+h,x*w:x*w+w] for y in range(r) for x in range(c)]
def sheet(fs,c): h,w=fs[0].shape[:2]; r=-(-len(fs)//c); s=np.zeros((h*r,w*c,4),np.uint8); [s.__setitem__((slice(i//c*h,i//c*h+h),slice(i%c*w,i%c*w+w)),f) for i,f in enumerate(fs)]; return s
def put(p,a): os.makedirs(os.path.dirname(p),exist_ok=True); Image.fromarray(a).save(p,optimize=True)
OWN=dict(drowned=('skeleton',2.7),rusk=('knight',2.5)) # great ones that were an ordinary one blown up: drawn finer, in a picture of their own
def monster(job):
    n,px=job; to,n=n,OWN.get(n,(n,))[0]; a=rd(f'{A}/Monsters/{n}.png'); f=ratio(px); g0,g1=((lambda x:x),)*2 if n in KEEP else (grade(a),soften(a)); g2=(lambda x:x) if n in KEEP else calm(a,least=STONE.get(n,0)); g=lambda x:g1(g0(g2(x))); g.said=' '.join(getattr(q,'said','') for q in (g0,g1,g2))
    if hasattr(g2,'said'): g3=g; snap=flat(g3(a),13 if n in STONE else 22); g=lambda x:snap(g3(x)); g.said=g3.said
    ln=lined(a); pal=palette(a); big=f<1; k=2 if big else 1; pre=(lambda x:grow(x)) if big else (lambda x:x)
    H=max(4,round(a.shape[0]/f)); f=a.shape[0]/H; W=ceil(a.shape[1]/f)
    one=lambda x,ax,ay,w,h: x if f==1 else shrink(pre(x),f*k,ax*k,ay*k,w,h,line=ln,pal=pal)
    put(f'{O}/Monsters/{to}.png',g(one(a,a.shape[1]/2,a.shape[0],W,H))); q=f'{A}/Monsters/Moves/{n}.png'
    if os.path.exists(q):
        fs=cells(rd(q),8,5); h,w=fs[0].shape[:2]; h2=ceil((h-6)/f)+6; w2=ceil(w/f); w2+=w2%2
        put(f'{O}/Monsters/Moves/{to}.png',g(sheet([one(x,w/2,h-6+6*f,w2,h2) for x in fs],8)))
    return to,px,px*f,f,getattr(g,'said','')
def animal(p):
    n=os.path.basename(p)[:-4]; kind=n.split('_')[0]; px=20/ppu[kind]; f=max(1,WANT[kind]/px); a=rd(p); g=grade(a,lum=(.2,.74)); ln=lined(a)
    for q,c,r in ((p,4,4),(f'{A}/Animals/Moves/{n}.png',8,12)):
        fs=cells(rd(q),c,r); h,w=fs[0].shape[:2]; w2=ceil(w/f); w2+=w2%2; h2=ceil(h/f); put(q.replace(A,O,1),g(sheet([x if f==1 else shrink(x,f,w/2,h,w2,h2,line=ln) for x in fs],c)))
    return n,px,px*f,f,getattr(g,'said','')
def critter(p):
    n=os.path.basename(p)[:-4]; k=int(n.rsplit('_',1)[1]); a=rd(p); g=grade(a,lum=(.2,.8)); out=[rim(np.pad(x,((1,1),(1,1),(0,0)))) if lined(a)<.45 else x for x in cells(a,k,1)]; out=[x[:-1] if lined(a)<.45 else x for x in out]
    put(p.replace(A,O,1),g(sheet(out,k))); return n,.91,.91,1,getattr(g,'said','')
if __name__=='__main__':
    M={}
    for l in open(T,encoding='utf-8'):
        id,name,spr,h,fill,*_=l.split('\t')
        if spr[0]!='@' and os.path.exists(f'{A}/Monsters/{spr}.png'): hh=Image.open(f'{A}/Monsters/{spr}.png').height; M.setdefault(spr,[]).append(20/(hh*float(fill)/float(h)))
    for n,(of,h) in OWN.items(): M[n]=[20*h/Image.open(f'{A}/Monsters/{of}.png').height]
    jobs=[(n,sorted(v)[0]) for n,v in M.items() if not ONLY or n in ONLY]; an=[p.replace('\\','/') for p in sorted(glob.glob(A+'/Animals/*.png'))]; cr=[p.replace('\\','/') for p in sorted(glob.glob(A+'/Critters/*.png'))]; pick=lambda q:[p for p in q if not ONLY or os.path.basename(p)[:-4] in ONLY]
    with Pool(6) as pool: mo=list(pool.map(monster,jobs)); res=mo+list(pool.map(animal,pick(an)))+list(pool.map(critter,pick(cr)))
    fs={r[0]:r[3] for r in mo}; out=[]
    L=open(f'{A}/Monsters/Moves/margins.txt').read().splitlines(); L+=[' '.join([n]+l.split()[1:]) for n,(of,_) in OWN.items() for l in L if l.split()[:1]==[of]]
    for l in L:
        q=l.split(); f=fs.get(q[0],1) if q else 1
        if f!=1: q[1]=str(round(int(q[1])/f)); q[3]=f'{float(q[3])/f:.1f}'
        out.append(' '.join(q))
    if not ONLY: open(f'{O}/Monsters/Moves/margins.txt','w',newline='\n').write('\n'.join(out)+'\n')
    with open(O+'/done.txt','w') as w: [w.write(f'{n} px {a:.2f} -> {b:.2f} x{f:.3f} {s}\n') for n,a,b,f,s in res]
    print(len(res),'done')
