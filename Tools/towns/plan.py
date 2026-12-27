"""A small town planner: streets first, then houses along them, then gardens behind, then whatever fits in the gaps."""
import math, random, sys, json
from shapely.geometry import Polygon, LineString, Point, box, MultiPoint
from shapely.ops import unary_union
from shapely import prepared
K=.92
def obb(x,z,yaw,w,d):
    t=math.radians(yaw); ax=(math.cos(t),-math.sin(t)); az=(math.sin(t),math.cos(t))
    return Polygon([(x+a*w/2*ax[0]+b*d/2*az[0], z+a*w/2*ax[1]+b*d/2*az[1]) for a,b in((-1,-1),(1,-1),(1,1),(-1,1))])
class Town:
    def __init__(s,name,seed,wall,open_edge=None):
        s.name=name; s.r=random.Random(seed); s.wall=wall; s.W=Polygon(wall); s.open=open_edge; s.streets=[]; s.squares=[]; s.greens=[]; s.plats=[]; s.houses=[]; s.crofts=[]; s.res=[]; s.gates=[]; s.fill=[]; s.lamps=[]; s.stalls=[]; s.water=None; s.fronts=[]; s.last=0; s.props=[]; s.people=[]; s.fixed=[]; s.feats=[]; s.spots={}; s.channel=None; s.towers=[]; s.keep=Point(0,0)
    def street(s,w,*p,dirt=False): s.streets.append((w,list(p),dirt))
    def ways(s): return unary_union([LineString(p).buffer(w/2,join_style=1,cap_style=2) for w,p,_ in s.streets]+[Polygon(q) for q in s.squares])
    def ready(s):
        s.way=s.ways(); s.inside=s.W.buffer(-.95); s.block=unary_union([s.way.buffer(-.12)]+[Polygon(g) for g in s.greens]+[Polygon(p['poly']).buffer(.3) for p in s.plats]+([Polygon(s.water)] if s.water else [])+[obb(*f) for f in s.fixed])
    def ok(s,p,gap=.06,inn=None):
        if not (inn or s.inside).contains(p) or p.intersects(s.block): return False
        q=p.buffer(-.02)
        return not any(q.distance(h['p'])<gap for h in s.houses)
    def put(s,x,z,yaw,w,d,fl,side=False,kind='',deck=0,force=False):
        p=obb(x,z,yaw,w*K,d*K)
        if not force and not s.ok(p): return None
        h=dict(x=round(x,2),z=round(z,2),yaw=round(yaw,1),w=w,d=d,fl=fl,side=side,kind=kind,deck=deck,p=p); s.houses.append(h); return h
    def shapes(s,most,deep):
        r=s.r; f=r.randint(1,most)
        if f==s.last: f=max(1,f-1) if f==most else f+1
        L=[]
        for w,d,side in ((4,6,0),(6,6,0),(4,8,1),(6,8,1),(4,6,1),(6,8,0),(6,10,1),(4,8,0)):
            dp=(w if side else d)*K
            if dp<=deep: L.append((w,d,bool(side)))
        r.shuffle(L); L.sort(key=lambda q:0 if q!=(4,6,False) else .5); L.append((4,4,False)); return f,L
    def front(s,line,face,most=2,deep=7.6,gap=.22,back=.35,croft=0,kind=None,deck=0,only=None):
        """houses along a line, all looking to the side where the point face lies"""
        ls=LineString(line); s.fronts.append(line); at=0; row=[]
        while at<ls.length-3.4:
            f,L=s.shapes(most,deep); done=False
            if only: L=[q for q in L if q in only]+[(4,6,False),(4,4,False)]
            for w,d,side in L:
                e=(d if side else w)*K
                if at+e>ls.length+.4: continue
                a=ls.interpolate(at); b=ls.interpolate(min(at+e,ls.length)); m=((a.x+b.x)/2,(a.y+b.y)/2); t=(b.x-a.x,b.y-a.y); l=math.hypot(*t) or 1; n=(-t[1]/l,t[0]/l)
                if s._street is not None: q_=s._street.interpolate(s._street.project(Point(m))); face=(q_.x,q_.y)
                if n[0]*(face[0]-m[0])+n[1]*(face[1]-m[1])<0: n=(-n[0],-n[1])
                dp=(w if side else d)*K; bk=s.r.uniform(0,back); c=(m[0]-n[0]*(dp/2+bk),m[1]-n[1]*(dp/2+bk)); nn=n
                if n[1]<-.55: nn=(-n[0],-n[1])
                yaw=math.degrees(math.atan2(-nn[1],nn[0]) if side else math.atan2(nn[0],nn[1])); h=s.put(c[0],c[1],yaw,w,d,f,side,kind or '',deck)
                if h:
                    s.last=f; row.append((h,n,e,dp)); at+=e+.12+(s.r.uniform(.8,1.5) if s.r.random()<gap else 0); done=True; break
            if not done: at+=.4
        if croft: s.tails.extend((h,n,e,dp,croft) for h,n,e,dp in row)
        return row
    tails=None
    def tofts(s,kinds):
        """behind each house its own long garden, as deep as the ground allows"""
        for h,n,e,dp,most in s.tails:
            cx,cz=h['x']-n[0]*dp/2,h['z']-n[1]*dp/2; yaw=math.degrees(math.atan2(n[0],n[1])); best=None; ts=(-n[1],n[0])
            for cut,sh in [(c_,s_) for c_ in (0,.6,1.2,1.8,2.4,3) for s_ in ((0,) if c_==0 else (0,1,-1))]:
                for L10 in range(20,int(most*10),4):
                    L=L10/10; c=(cx-n[0]*(L/2+.45)+ts[0]*sh*cut/2,cz-n[1]*(L/2+.45)+ts[1]*sh*cut/2); p=obb(c[0],c[1],yaw,e-cut-.15,L)
                    if e-cut<2.6 or not s.ok(p,.2) or any(p.buffer(-.05).intersects(q['p']) for q in s.crofts): break
                    if not best or L*(e-cut)>best[2]*best[1]*1.15: best=(c,e-cut-.15,L,p)
            if best:
                (x,z),w,L,p=best; s.crofts.append(dict(x=round(x,2),z=round(z,2),yaw=round(yaw,1),w=round(w,2),d=round(L,2),kind=s.r.choice(kinds),p=p))
    def croft(s,x,z,yaw,w,d,kind):
        p=obb(x,z,yaw,w,d); s.crofts.append(dict(x=x,z=z,yaw=yaw,w=w,d=d,kind=kind,p=p))
    def infill(s,shapes,n,gap=1.2,most=2,area=None,yaw=(-30,30),kind='',tries=6000):
        x0,z0,x1,z1=(area or s.W).bounds; c=0
        for _ in range(tries):
            if c>=n: break
            w,d,side=s.r.choice(shapes); x,z=s.r.uniform(x0,x1),s.r.uniform(z0,z1); y=s.r.uniform(*yaw)+(-90 if side else 0); p=obb(x,z,y,w*K,d*K)
            if area and not area.contains(p) or not s.ok(p,gap) or p.distance(s.way)>7 or any(p.distance(q['p'])<.3 for q in s.crofts): continue
            s.put(x,z,y,w,d,s.r.randint(1,most),side,kind); c+=1
        return c
    def scatter(s,rad,n,kinds,key='fill'):
        taken=unary_union([h['p'] for h in s.houses]+[c['p'] for c in s.crofts]+[s.block,s.way,s.keep]); inn=s.W.buffer(-1.0-rad*.6); x0,z0,x1,z1=s.W.bounds; c=0; have=[]
        for _ in range(8000):
            if c>=n: break
            q=Point(s.r.uniform(x0,x1),s.r.uniform(z0,z1))
            if not inn.contains(q) or q.distance(taken)<rad or any(q.distance(Point(f[1],f[2]))<rad+f[3] for f in s.fill): continue
            s.fill.append((s.r.choice(kinds),round(q.x,2),round(q.y,2),rad)); c+=1
        return c
    def light(s,every=9):
        hs=[h['p'] for h in s.houses]; got=[]
        for w,p,dirt in s.streets:
            ls=LineString(p); a=4; k=0
            while a<ls.length-2:
                q=ls.interpolate(a); q2=ls.interpolate(a+.1); t=(q2.x-q.x,q2.y-q.y); l=math.hypot(*t); 
                for sd in ((1,-1) if k%2 else (-1,1)):
                    m=Point(q.x-t[1]/l*sd*(w/2-.25),q.y+t[0]/l*sd*(w/2-.25))
                    if s.inside.contains(m) and not s.keep.contains(m) and all(m.distance(h)>.55 for h in hs) and all(m.distance(g)>every*.75 for g in got) and all(m.distance(Point(g))>6 for g in s.gates) and not any(m.distance(LineString(p2))<w2/2-.6 for w2,p2,_ in s.streets if p2 is not p): got.append(m); s.lamps.append((round(m.x,2),round(m.y,2))); k+=1; break
                a+=every if got and got[-1].distance(q)<w else 1.5
    def stats(s):
        A=s.W.area; h=sum(q['p'].area for q in s.houses); c=sum(q['p'].area for q in s.crofts); w=s.way.intersection(s.W).area; left=s.inside.difference(unary_union([q['p'].buffer(.6) for q in s.houses+s.crofts]+[s.way,s.block]))
        print(f"{s.name}: {len(s.houses)} houses {len(s.crofts)} gardens; built {h/A:.0%} gardens {c/A:.0%} streets {w/A:.0%} loose {left.area/A:.0%}")
    def draw(s,ax):
        import matplotlib.patches as mp
        def P(p,fc,ec='none',lw=.6,z=1,al=1):
            for g in getattr(p,'geoms',[p]):
                if g.is_empty: continue
                ax.add_patch(mp.Polygon(list(g.exterior.coords),fc=fc,ec=ec,lw=lw,zorder=z,alpha=al))
                for i in g.interiors: pass
        P(s.W.buffer(5),'#8fae6a'); P(s.W,'#b9a27a','#444',3); 
        for w,p,dirt in s.streets: P(LineString(p).buffer(w/2,cap_style=2),'#a98f63' if dirt else '#d8d0c0',z=2)
        for q in s.squares: P(Polygon(q),'#d8d0c0',z=2)
        for g in s.greens: P(Polygon(g),'#7fb04f',z=3)
        if s.water: P(Polygon(s.water),'#4aa3c8',z=3)
        if getattr(s,'sea',None): P(s.sea,'#4aa3c8',z=3)
        for p in s.plats: P(Polygon(p['poly']),'#9fb77a','#555',1.6,3); [ax.plot(a[0],a[1],'k^',ms=5,zorder=6) for a in [p['step']]]
        col=dict(veg='#7a5a35',orchard='#4f8a3a',paddock='#9cc26a',yard='#a58a5a',nets='#9ab',wood='#8a6a45',palms='#3f7a3a')
        for c in s.crofts: P(c['p'],col.get(c['kind'],'#777'),'#3a2a10',.7,3)
        for h in s.houses:
            h['kind'].startswith('House') and P(h['p'].buffer(.4),'#222',z=4); f={1:'#d98a6a',2:'#c0563c',3:'#8f3322',4:'#601c12'}[min(h['fl'],4)]
            if h['kind'] in('hall','church','tower','inn','mill','barn'): f={'hall':'#5a4a9a','church':'#e8d050','tower':'#c8a020','inn':'#3a7ac0','mill':'#ffffff','barn':'#a07040'}[h['kind']]
            f={'church2':'#e8d050','steeple':'#c8a020','clock':'#7a6ac8','keep':'#777','beacon':'#c8a020','smith':'#3a7ac0','armour':'#3a7ac0','guild':'#3a7ac0','bram':'#3a7ac0','kids':'#3a7ac0','keep2':'#777','shrine':'#e8d050'}.get(h['kind'],f)
            P(h['p'],f,'#222',.7,5); t=math.radians(h['yaw']); n=(math.cos(t),-math.sin(t)) if h['side'] else (math.sin(t),math.cos(t)); ax.plot([h['x'],h['x']+n[0]*2.4],[h['z'],h['z']+n[1]*2.4],'k-',lw=.7,zorder=6)
        for f in s.fixed: P(obb(*f),'#666','#000',1,5)
        for k,x,z,r in s.fill: ax.add_patch(mp.Circle((x,z),r*.8,fc='#2f6a2a' if k in('tree','fruit','pine') else '#886',zorder=4))
        for x,z in s.lamps: ax.plot(x,z,'o',c='#ffcc00',ms=4,mec='k',mew=.4,zorder=7)
        for x,z in s.stalls: P(obb(x,z,0,2.6,1.6),'#ff4d4d','#fff',.8,7)
        for q in s.feats: ax.add_patch(mp.Circle((q[1],q[2]),q[3],fc='#fff',ec='k',lw=.8,zorder=7))
        for q in s.people: ax.plot(q[1],q[2],'o',c='#00f',ms=3,zorder=8)
        x0,z0,x1,z1=s.W.bounds; ax.set_xlim(x1+6,x0-6); ax.set_ylim(z1+6,z0-6); ax.set_aspect('equal'); ax.set_title(s.name)
def _along(s,i,side,a=0,b=999,**kw):
    """houses on the left (L) or right (R) of street i, between a and b metres from its start"""
    from shapely.ops import substring
    w,p,_=s.streets[i]; ls=LineString(p); ls=substring(ls,a,min(b,ls.length)); o=ls.offset_curve((w/2+.16)*(1 if side=='L' else -1),join_style=1,quad_segs=4)
    if o.is_empty: return []
    c=list(o.coords) if o.geom_type=='LineString' else [q for g in o.geoms for q in g.coords]; o=LineString(c)
    most=kw.pop('most',2); ls0=ls; out=[]; at=0; s_front=s.front
    # look towards the street from every house: the middle of the street is always on the other side of the line
    class F(tuple): pass
    old=s._face if hasattr(s,'_face') else None; s._street=ls0
    r=s.front(c,None,most,**kw); s._street=None; return r
Town.along=_along; Town._street=None

def _feat(s,name,x,z,r,yaw=0): s.feats.append((name,x,z,r,yaw)); s.block=s.block.union(Point(x,z).buffer(r))
Town.feat=_feat
def _free(s,x,z,r=.85,used=()):
    solid=unary_union([h['p'] for h in s.houses]+[c['p'] for c in s.crofts]+[obb(a,b,0,2.7,1.5) for a,b in s.stalls]+[Point(a[1],a[2]).buffer(a[3]*.8) for a in s.fill]+[Point(a[1],a[2]).buffer(a[3]) for a in s.feats]+[obb(*f) for f in s.fixed]+([Polygon(s.water).buffer(.5)] if s.water else [])+[Polygon(p['poly']).buffer(.6) for p in s.plats]+[Point(*l).buffer(.3) for l in s.lamps]); ground=s.way.union(unary_union([Polygon(g) for g in s.greens])) if s.greens else s.way
    for k in range(0,900):
        a=k*2.4; d=.16*math.sqrt(k)*1.6; q=Point(x+d*math.cos(a),z+d*math.sin(a))
        if s.inside.contains(q) and ground.contains(q) and q.distance(solid)>r and all(q.distance(Point(u))>1.3 for u in used): return round(q.x,2),round(q.y,2)
    raise Exception(f"{s.name}: no room at {x},{z}")
Town.free=_free
def _folk(s,**who):
    for k,(x,z,w) in who.items():
        a=s.free(x,z,used=[(p[1],p[2]) for p in s.people]); s.people.append((k,a[0],a[1],w))
Town.folk=_folk
def _mark(s,x,z,kind='inn',fl=2):
    """the house that faces the camera nearest to a point becomes the inn"""
    c=[h for h in s.houses if h['kind'] in('','wharf') and h['w']*h['d']>=24 and math.cos(math.radians(h['yaw']+(90 if h['side'] else 0)))>.8]; h=min(c,key=lambda h:(h['x']-x)**2+(h['z']-z)**2); h['kind']=kind; h['fl']=max(fl,h['fl'])
Town.mark=_mark
def _ring(s,space=17):
    g=[Point(q) for q in s.gates]; last=None; P=[Point(q) for q in s.wall]
    for i,q in enumerate(P):
        if any(q.distance(k)<9.5 for k in g): continue
        if s.open is not None and i in(0,len(P)-1) or last is None or q.distance(last)>space:
            s.towers.append(i); last=q
Town.ring=_ring
def code(s,var,look,ways,holes):
    N='\n'; f=lambda v:('%.2f'%v).rstrip('0').rstrip('.')+'f'
    V=lambda L:'P('+', '.join(f(a) for q in L for a in q)+')'
    b=lambda v:'true' if v else 'false'
    def rows(items,per): return (','+N).join('            '+', '.join(items[i:i+per]) for i in range(0,len(items),per))
    def table(head,items,per): return '        '+head+N+'        {'+N+rows(items,per)+N+'        },'
    T=lambda name,L,per: table(f'{name} = new (string, float, float, float)[]',[f'("{a[0]}", {f(a[1])}, {f(a[2])}, {f(a[3])})' for a in L],per)
    o=[f'    static readonly Layout {var} = new Layout', '    {', f'        name = "{s.name}", look = "{look}", open = {s.open if s.open is not None else -1}, wall = {V(s.wall)}, towers = new[] {{ {", ".join(map(str,s.towers))} }},'+(f' opens = new[] {{ {", ".join(map(str,s.opens))} }},' if getattr(s,'opens',None) else '')]
    o.append('        ways = { '+', '.join(f'(new Vector2({f(x)}, {f(z)}), new Vector2({a}, {c}), "{n}")' for x,z,a,c,n in ways)+' }, holes = { '+', '.join(f'new Vector2({f(x)}, {f(z)})' for x,z in holes)+' },')
    o.append(table('streets = new[]',[f'new Street({f(w)}, {b(d)}, {V(p)})' for w,p,d in s.streets],1))
    o.append('        squares = new Vector2[][] { '+', '.join(V(q) for q in s.squares)+' }, greens = new Vector2[][] { '+', '.join(V(q) for q in s.greens)+' },')
    o.append('        yards = new Raised[] { '+', '.join(f'new Raised({f(p["high"])}, new Vector2({f(p["step"][0])}, {f(p["step"][1])}), {V(p["poly"])})' for p in s.plats)+' },')
    if s.water: o.append(f'        basin = {V(s.water)}, channel = {V(s.channel)},')
    o.append('        // x, z, turn, width, depth, floors, door in the long side, what it is'); o.append(table('lots = new[]',[f'new Lot({f(h["x"])}, {f(h["z"])}, {f(h["yaw"])}, {h["w"]}, {h["d"]}, {h["fl"]}, {b(h["side"])}, "{h["kind"]}")' for h in s.houses],4))
    o.append('        // x, z, turn, width, depth, what it is used for'); o.append(table('crofts = new Croft[]',[f'new Croft({f(h["x"])}, {f(h["z"])}, {f(h["yaw"])}, {f(h["w"])}, {f(h["d"])}, "{h["kind"]}")' for h in s.crofts],5))
    o.append(T('fill',s.fill,8)); o.append(T('feats',[(a[0],a[1],a[2],a[4]) for a in s.feats],6)); o.append(T('folk',s.people,6))
    o.append(f'        lamps = {V(s.lamps)}, stalls = {V(s.stalls)}'); o.append('    };'); return N.join(o)
