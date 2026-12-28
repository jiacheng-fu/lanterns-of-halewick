"""stuff_audit.py FOLDER : reads the stuff_LAND.txt files of StuffAudit.Run and points at what does not sit with the rest: too coarse or too fine, too loud, too pale, too busy, too shiny."""
import sys,glob,os,colorsys
import numpy as np
rows=[]
for p in glob.glob(sys.argv[1]+'/stuff_*.txt'):
    land=os.path.basename(p)[6:-4]
    for l in open(p,encoding='utf-8'):
        q=l.rstrip('\n').split('\t'); r,g,b=map(float,q[8:11]); h,s,v=colorsys.rgb_to_hsv(min(r,1),min(g,1),min(b,1)); rows.append(dict(land=land,kind=q[0],name=q[1],path=q[2],shader=q[3],area=float(q[4]),fine=float(q[5]),tex=q[6],size=int(q[7]),hue=h*360,sat=s,lum=.3*r+.59*g+.11*b,var=float(q[11]),busy=float(q[12]),gloss=float(q[13]),n=int(q[15]),who=q[16],at=q[17]))
S=[r for r in rows if r['kind'] in('solid','cut','ground') and r['area']>4]
def band(k,lo,hi,ks,inv=False,least=8):
    X=[r for r in S if r['kind'] in ks and r['area']>least and r['size']>32]; w=np.array([r['area']**.5 for r in X]); v=np.array([r[k] for r in X]); o=np.argsort(v); c=np.cumsum(w[o])/w.sum(); q=lambda f:v[o][np.searchsorted(c,f)]
    a,b=q(lo),q(hi); print(f'\n## {k} {"/".join(ks)}: middle {q(.5):.3f}, usual {a:.3f} to {b:.3f}')
    seen={}
    for r in X:
        if r[k]<a or r[k]>b: seen.setdefault((r['name'],r['tex']),[]).append(r)
    for (n,t),l in sorted(seen.items(),key=lambda kv:kv[1][0][k]): r=max(l,key=lambda r:r['area']); print(f'{r[k]:8.3f} {n[:26]:26} tex {t[:20]:20} {r["size"]:5} {r["area"]:8.0f} m2 {",".join(sorted({x["land"][:6] for x in l}))[:44]:44} {r["who"][:22]} @{r["at"]}')
band('fine',.06,.94,('solid','ground')); band('sat',.03,.95,('solid','ground')); band('busy',.04,.95,('solid','ground')); band('sat',.02,.95,('cut',)); band('gloss',0,.95,('solid','cut','ground'))
print('\n## lands: colour of what covers them')
for land in sorted({r['land'] for r in S}):
    X=[r for r in S if r['land']==land and r['kind']!='cut']; w=np.array([r['area'] for r in X]); m=lambda k:float((np.array([r[k] for r in X])*w).sum()/w.sum()); print(f'{land:12} sat {m("sat"):.2f} light {m("lum"):.2f} busy {m("busy"):.3f} fine {m("fine"):.0f}')
