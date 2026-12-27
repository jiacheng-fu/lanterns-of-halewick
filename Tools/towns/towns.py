"""Draws the five towns to scale and writes Assets/RPG/Editor/Plans.cs.

Needs shapely and matplotlib:  python towns.py ../../docs/town-plans.png ../../Assets/RPG/Editor/Plans.cs
Up is north, one unit is a metre. See docs/towns.md for the thinking behind each plan.
"""
import sys; from plan import *
from port import port
SMALL=[(4,6,False),(4,4,False),(4,6,True)]
def apple(seed=5):
    t=Town('Applewick',seed,[(104,187.5),(120,187.5),(134,191),(147,198),(157,209),(163,223),(164,238),(160,253),(151,267),(138,278),(120,285),(104,285),(88,279),(75,270),(66,257),(61,242),(61,227),(66,215.5),(77,207.5),(84,196),(94,189.5)]); t.tails=[]; t.gates=[(112,187.5),(112,285)]
    t.street(5,(112,292),(112,277),(117,270),(121.6,261),(122.4,250),(119.4,238),(115.8,224),(113,212.5),(112,204),(112,181))        # the valley road
    t.street(4,(112,276.5),(103,273.5),(94.5,268),(90.4,260),(92,249),(98,236),(104.4,222),(112.8,212.8))                             # west side of the green
    t.street(3.4,(113,213.6),(102,213.2),(92,212.4),(83,215.4),(74.6,222),(69.8,232),(69.6,244),(73.8,256),(82.4,265.5),(94,268.6),dirt=True)   # back lanes
    t.street(3.4,(113,212.6),(126,211.4),(138,212),(148,217),(154.6,227),(156.2,240),(152.4,253),(143,264),(130,271.6),(113,276.6),dirt=True)
    t.street(3.6,(97.4,237.6),(84,240),(69.6,238.4)); t.street(3.8,(119.8,240),(131,239),(144,236),(156,234.6)); t.street(3.2,(122.2,255),(135,256.4),(150.6,256),dirt=True)
    t.squares=[[(132.6,231.6),(144.6,229.6),(146,239.8),(134,242)]]
    t.greens=[[(109,217.4),(111.4,217.8),(116.6,238.6),(119.2,250.4),(118.4,260.4),(114,268),(107,271),(97.4,266.4),(93.8,259.6),(95.4,249.6),(101.2,237)]]
    t.plats=[dict(poly=[(94,210.4),(108.6,210.4),(108.6,191),(99,191),(94,194.6)],high=1.8,step=(97.6,210.4))]
    t.ready(); c=t.block; t.block=t.way
    t.put(103,198.6,0,8,10,2,kind='church',force=True); t.put(103,206.4,0,4,4,4,kind='tower',force=True); t.block=c
    t.put(120.6,204,0,8,8,2,kind='inn'); t.put(131,204.6,-90,6,10,2,True,kind='hall'); t.put(151.4,211.4,0,4,4,3,kind='mill')
    for q in (('appletree',107.4,247,2.6),('well',110.8,227.4,1.2),('fountain',139.4,235.6,1.5),('Signboard1',116.6,277.6,.7,180),('Bench',103.4,252,.9,60),('Bench',112,241.6,.9,-70),('Bench',110,233.6,.9,90),('Cart',98.4,260.6,1.6,40),('Trough',113.6,221.4,1,20),('Cargo_group1',134.6,239.6,1,20)): t.feat(*q)
    t.along(1,'R',12,66,deep=7.6,gap=.05,croft=13); t.along(0,'L',22,83,deep=7.6,gap=.06,croft=13); t.along(0,'L',84,99,deep=5.6,gap=0)
    t.along(2,'L',14,40,deep=7.6,gap=.08,croft=6)
    for i in (4,5):
        for sd in 'LR': t.along(i,sd,1,60,deep=6,gap=.08,croft=8)
    t.along(6,'L',2,40,most=1,deep=5.8,gap=.1,croft=7); t.along(6,'R',2,40,deep=5.8,gap=.1,croft=6)
    t.along(3,'R',30,112,most=1,deep=5.8,gap=.12,kind='barn',croft=4); t.along(2,'L',40,92,most=1,deep=5.8,gap=.12,kind='barn',croft=4)
    t.along(3,'L',30,112,most=2,deep=5.8,gap=.3,croft=7); t.along(2,'R',34,90,most=2,deep=5.8,gap=.3,croft=7)
    t.along(3,'R',112,140,most=1,deep=5.7,gap=.05); t.along(1,'L',2,22,most=1,deep=5.7,gap=.05); t.along(2,'L',88,108,most=1,deep=5.7,gap=.05)
    t.tofts(['veg','veg','orchard','orchard','paddock']); t.infill(SMALL,12,1.0,1,yaw=(-12,12))
    t.scatter(1.9,40,['fruit']); t.scatter(1.2,34,['tree','hay','coop','bush']); t.scatter(.75,60,['logs','bush','hay','barrel']); t.light(10)
    t.stalls=[(114,261.6),(110.8,265.6),(105.6,267.2),(101.2,264.6),(115,255.4),(136.6,232.6),(142.6,238.4)]
    t.folk(alder=(108,254,2),miller=(148,219,2),weaver=(95.6,243,1),appleboy=(104.6,259,6),applegirl=(110,257,6),oldapple=(112.4,247.6,0),cartman=(96.6,264,1),gardener=(117,228,1),v1=(103,227,3),v2=(119,264.8,2),v3=(86,215,3),v4=(113.6,274,2),v5=(70.4,246,3),v6=(137.6,239.8,3))
    t.spots=dict(egg1=t.free(70,250),egg2=t.free(134,269),egg3=t.free(80,217.6),egg4=t.free(155.6,232),flock=t.free(103,256),dog=t.free(108,262)); t.ring(20); return t
def cove(seed=8):
    t=Town('Saltcove',seed,[(142,200.6),(142,189),(137,180),(127,175),(116,173.5),(96,173.5),(83,175.5),(72,182),(64,192),(60,205),(60,220),(63,235),(70,247),(81,256.5),(96,262),(118,262),(131,259),(139,251),(142,240),(142,226)],open_edge=19); t.tails=[]; t.gates=[(106,173.5),(106,262)]
    t.street(5,(106,167),(106,181),(103.4,189),(103.6,199),(105.6,210),(106,228),(106,268))        # down the hill to the market and out to the beach
    t.squares=[[(100.8,198.5),(142,198.5),(142,204),(115,204),(115,222),(142,222),(142,228),(115,228),(100.8,228)],[(80.6,219.6),(91.4,218.6),(91.8,226.4),(81,228)]]
    t.street(3.4,(104,188),(115,187),(127,187.6),(137,191),(138.6,199)); t.street(3.4,(103.6,188.6),(92,189.4),(80,193.2),(71.4,201.4),(67,212),(67.2,226),(71.8,239),(81.4,248.4),(93,252.8),(106,253.4))
    t.street(3.2,(101.6,206),(90,205.6),(79,208),(67.6,210.6)); t.street(3.2,(101.6,223),(91,222),(80,224.4),(67.4,227.6)); t.street(3.2,(106,239),(95,238),(84,238.6),(71.8,239))
    t.street(3.4,(106,239.4),(121,240),(136,239.4)); t.street(3.4,(106,253.4),(119,253.4),(129.4,250),(135.4,241.6),(136.4,227))
    t.water=[(115,204),(143,204),(143,222),(115,222)]; t.channel=[(144,206),(196,200),(196,227),(144,220)]
    t.plats=[dict(poly=[(78.4,190.8),(96,186.9),(96,177.6),(84.4,178),(78.4,181.6)],high=2,step=(86.2,189.1))]
    t.ready(); c=t.block; t.block=t.way
    t.put(87.8,182.2,-90,6,10,2,True,kind='church',force=True); t.put(94,182.6,0,4,4,4,kind='tower',force=True); t.block=c
    for q in (('well',107.4,215,1.2),('Crane',120.4,201.7,1.5,180),('Cargo_group2',134.4,200.4,1.4,20),('Cargo_group1',126.6,199.8,1.2,0),('Fishnet1',118.4,226.6,1.2,10),('Fishnet1',128,226.8,1.2,80),('Cargo_group1',137.8,224.6,1.2,90),('Signboard5',109.4,256.4,.6,180),('Barrel1',113.6,202.2,.6),('Barrel2',112.8,203,.6),('fountain',86.2,223.6,1.5)): t.feat(*q)
    t.front([(106.6,198.2),(141,198.2)],(120,210),3,deep=8.4,gap=0,back=.1,kind='wharf',only=[(6,8,False),(4,8,False),(6,6,False)])
    t.along(1,'R',1,48,deep=7.4,gap=.08,croft=7) if False else None
    for i,sd,m in ((1,'L',2),(1,'R',2),(0,'L',2),(0,'R',2)): t.along(i,sd,6 if i==0 else 2,24 if i==0 else 36,most=m,deep=6,gap=.05,croft=6)
    t.front([(112,228.3),(134.4,228.3)],(120,215),2,deep=7.4,gap=.05,back=.1)
    for i in (3,4,5,6):
        for sd in 'LR': t.along(i,sd,1,60,deep=5.9 if i!=6 else 5.6,gap=.06,croft=6)
    for sd in 'LR': t.along(0,sd,64,92,deep=5.8,gap=.05)
    for sd in 'LR': t.along(2,sd,8,105,deep=5.8,gap=.08,croft=5); t.along(7,sd,2,50,deep=5.8,gap=.08,croft=5)
    t.along(2,'R',12,30,deep=5.8,gap=.05); t.infill(SMALL,12,.8,2,yaw=(-14,14))
    t.tofts(['veg','nets','orchard','yard']); t.scatter(1.9,18,['fruit']); t.scatter(1.1,28,['tree','nets','pots']); t.scatter(.75,50,['logs','bush','pots','barrel']); t.light(10)
    t.stalls=[(111.4,207.6),(111.4,212),(111.4,218.6),(103.4,216),(103.4,221.6)]; t.mark(118,194)
    t.folk(nerys=(108.6,219.6,2),netmaker=(121.6,225.6,1),fishwife=(108.8,208.6,0),oldsalt=(113.6,214.8,0),diver=(130.6,202.4,3),saltgirl=(112,224.6,6),painter=(116.6,200.4,1),v2=(90,206.4,3),v3=(123.4,200.2,2),v4=(105,232,2),v5=(84,191.8,3),v6=(122,187.4,3),v7=(67.6,218,2),fisher=(125.6,203,2),trader=(130.6,200.2,0),sailor1=(137.4,202.4,3),sailor2=(124.6,224,3),net=(132,225.4,0),beachkid=(108.6,225.6,5),sunhat=(104,200.8,3))
    t.spots=dict(square=t.free(108.6,212),pier=t.free(131.4,202),start=t.free(125.4,201.6),cat1=t.free(94,206),cat2=t.free(119,202.4),cat3=t.free(110,204),dog=t.free(118,224.6)); t.ring(20); return t
def hearth(seed=3):
    t=Town('Cinderhearth',seed,[(98,300),(114,300),(128,297),(141,289),(151,276),(155,262),(150,247),(150,230),(144,217),(134,207),(122,200.5),(110,197.5),(97,198.5),(84,203),(73,212),(65.5,225),(62,240),(62,256),(66,272),(75,286),(86,295)]); t.tails=[]; t.gates=[(106,300),(150,238.3)]
    t.street(5,(106,306),(106,291),(101.4,282),(103,272),(108.6,263)); t.street(4.4,(108.6,263),(104.8,254),(107.6,246),(111,240)); t.street(5,(111,240),(122,238.8),(134,238.3),(156,238.3))
    t.street(3.4,(103.4,238),(95,233.5),(90,226.5),(93,218.8),(101,214.6),(109,214.4)); t.street(3.4,(117,235),(119.5,227.5),(125,221.5),(121.5,215.5),(112,214.4))
    t.street(3.2,(102.4,261.6),(91,262.4),(80,258.4),(71.8,249.6),(69.8,238),(73.4,226),(82,219),(91.6,221)); t.street(3.2,(105.4,250.4),(93,249.6),(83,244.8),(79.6,235.6),(82,224),(83,219))
    t.street(3.2,(101.6,281),(90,281.4),(79,275.6),(71.4,264),(71.4,250)); t.street(3.4,(105,286.4),(119,285.4),(132,279.4),(141.6,269),(144,257.4),(141,247),(140,239)); t.street(3.2,(119.4,263),(130,262.4),(137.8,256),(141.4,248))
    t.squares=[[(102.5,236),(108,232.8),(116,233.2),(121,236.4),(119.5,243.6),(113,246.4),(105,245.4)],[(100.6,258),(112,256),(120.6,259.4),(119.4,268),(108,270.4),(100.6,266.6)],[(103.6,212.2),(116.6,212.2),(117.4,218.4),(110.5,221),(103.8,218.4)]]
    t.fixed=[(126.2,230.4,0,8,8.6)]
    t.plats=[dict(poly=[(101.4,211.9),(116.6,211.9),(117.4,206),(112.6,200),(105.6,200),(101.2,205)],high=1.8,step=(103.3,211.9))]
    t.ready(); c=t.block; t.block=t.way
    t.put(108,205.4,0,6,8,2,kind='church',force=True); t.put(113.2,207.3,0,4,4,4,kind='tower',force=True); t.block=c
    for q in (('fire',111.6,240.6,2.2),('fountain',110.6,217,1.5),('fountain',111.4,263,1.5),('Trunk_Lumber',121.4,236.9,.8,0),('Barrel1',131.0,236.6,.5),('Signboard3',102.2,287.4,.6,180),('Bench',115.8,235,.9,0),('Bench',107,267.6,.9,0),('Cargo_group1',117,265.6,1.2,0),('Bench',116.8,260,.9,-60)): t.feat(*q)
    t.front([(101.4,235.4),(107.8,232.2),(116.2,232.4)],(110,240),3,gap=0); t.front([(107.6,255.2),(112,255.2),(120.8,258.6)],(111,264),3,gap=0)
    for i,m in ((0,2),(1,2),(2,2),(3,3),(4,3),(5,2),(6,3),(7,2),(8,2),(9,2)):
        for sd in 'LR': t.along(i,sd,1.5,999,most=m,deep=5.8,gap=.06,back=.5)
    t.infill([(4,6,False),(6,6,False),(4,6,True),(6,8,True)],40,.7,2,yaw=(-28,28)); t.infill([(4,4,False)],22,.6,1,yaw=(-35,35),kind='store')
    t.scatter(1.6,30,['pine']); t.scatter(.9,70,['logs','logs','pine','bush','hay']); t.light(9.5)
    t.stalls=[(104.2,261.4),(104.6,265.8),(115.4,267.2),(106.2,243.2)]; t.mark(112,228)
    t.folk(sigrun=(108,237.6,1),chopper=(121.4,239,1),furrier=(107.4,259.4,1),snowkid=(113.6,259.4,5),snowkid2=(107.6,235.4,5),oldfrost=(115.2,239.4,0),lookout=(142,238.6,3),v1=(113,236.6,1),v3=(105.4,252,2),v5=(113.4,215.2,3),v6=(105.8,216,2),v7=(130,239,3),v8=(84,246,2),courier=(117,238,2),climber=(123.4,224,2),trapper=(94,232.6,2))
    t.spots=dict(square=t.free(108.4,240.4),dog=t.free(105,275),start=t.free(106,291)); t.ring(20); return t
def oasis(seed=11):
    t=Town('Amberwell',seed,[(151,214),(151,238),(147,250),(138,259),(124,265),(106,267),(88,264),(74,257),(65,246),(61,232),(61,216),(65,203),(74,191),(86,180),(108,178),(126,178.5),(138,184),(147,196)]); t.tails=[]; t.gates=[(151,226),(97,179)]
    t.street(5,(158,226),(146,226),(134,227.4),(121,228.4)); t.street(4,(104,220),(103,208),(100,198),(97,188),(97,172))                    # in from the caravan road, and out to the dunes
    t.street(2.8,(138,226),(138,214),(133,204.6),(120,199.6),(100,198.6)); t.street(2.8,(94,226),(82.4,222),(76,211),(80,199.4),(89,193.6),(98,192))   # shaded lanes, wide enough for two loaded camels
    t.street(2.6,(119.6,220),(119,210),(118.4,200)); t.street(2.6,(93.6,220),(90.4,210),(79,205.4)); t.street(2.6,(138,214.4),(145,208.6),(143,198.4),(134.4,190.4)); t.street(2.6,(77.4,214.6),(69,216.6),(67.4,228),(76.4,235.4),(92.4,233.6))
    t.street(2.8,(98,238),(97,249.4),(84.6,253.6),(74.6,246.4),(72.8,234),dirt=True); t.street(2.8,(117.6,238),(120,249.6),(132,251.6),(141.4,244),(142.6,227.6),dirt=True); t.street(2.6,(97,249.4),(120,249.6),dirt=True)   # between the gardens
    t.squares=[[(92,219.4),(121.4,219.4),(123,229),(121.6,238.6),(106.4,240.2),(92.6,238.4),(90.6,228)]]
    t.plats=[dict(poly=[(107,197),(130.4,197),(130.4,187),(124,181.4),(107,181)],high=2.4,step=(118.4,197))]
    t.ready(); c=t.block; t.block=t.way
    t.put(121.4,187.4,0,8,8,3,kind='keep',force=True); t.put(112.4,187.6,0,8,8,2,kind='keep2',force=True); t.put(126.8,185.6,0,4,4,5,kind='tower',force=True); t.block=c
    t.put(86.8,230.2,90,8,8,1,kind='shrine',force=True); t.put(110.6,214.2,0,8,8,2,kind='hall')
    for q in (('oasis',106.6,229.2,6.3),('well',138.6,236.4,1.2),('well',79.6,239.2,1.2),('Signboard3',129.6,223.4,.6,180),('Cargo_group1',126.2,232.4,1.2,20),('Trough',133.4,231.4,1.1,0)): t.feat(*q)
    t.stalls=[(96.4,222.9),(101,221.9),(112.4,221.9),(117,222.9),(118.6,235.2),(113,237),(100.2,237),(95,234.6)]
    t.front([(92,219.2),(121.6,219.2)],(106,229),2,deep=7.4,gap=0,back=.1); t.along(0,'L',8,34,most=2,deep=7.4,gap=.05); t.along(0,'R',8,34,most=2,deep=7.4,gap=.05)
    for i in (1,4,5,2,3,6,7):
        for sd in 'LR': t.along(i,sd,1.4,999,most=3 if i in (2,3) else 2,deep=7.4 if i in (1,2,3) else 5.8,gap=.03,back=.7)
    from shapely.geometry import LineString as LS
    lines=[LS(p) for _,p,_ in t.streets]+[LS(q+[q[0]]) for q in t.squares]
    def pack(shapes,gap,tries,z1):                                               # the ground behind the first row: houses turned to the nearest lane, wall to wall
        for _ in range(tries):
            x,z=t.r.uniform(60,152),t.r.uniform(177,z1); q=Point(x,z)
            if not t.inside.contains(q): continue
            l=min(lines,key=lambda l:l.distance(q)); n=l.interpolate(l.project(q)); d=(n.x-x,n.y-z)
            if d[1]<-.55*math.hypot(*d): d=(-d[0],-d[1])
            y=math.degrees(math.atan2(*d)); w,dd,side=t.r.choice(shapes); yy=y-90 if side else y; o=obb(x,z,yy,w*K,dd*K)
            if q.distance(t.way)<11 and t.ok(o,gap): t.put(x,z,yy,w,dd,t.r.randint(1,2),side)
    pack([(6,8,False),(6,8,True),(6,10,True),(8,8,False)],.1,5000,232); pack([(6,6,False),(4,8,True),(4,6,True)],.1,6000,233); pack([(4,6,False),(4,4,False)],.1,9000,234)
    G=t.W.buffer(-1.5).difference(unary_union([t.way.buffer(.3),t.block]+[h['p'].buffer(.45) for h in t.houses]))
    for w,d in ((9.6,7.2),(7.4,5.6),(5.6,5.4),(5.4,4),(3.8,3.6),(3,3)):            # garden plots, largest first, every one near a lane so that its water gate can be opened
        for z in range(232,266):
            for x in range(62,152):
                p=obb(x,z,0,w,d)
                if G.contains(p) and all(p.distance(q['p'])>.3 for q in t.crofts) and p.distance(t.way)<8: t.croft(x,z,0,w,d,t.r.choice(['veg','palms','veg','orchard','palms']))
    t.scatter(1.3,70,['palm']); t.scatter(.75,46,['jars','jars','barrel','rugs','bush']); t.light(10)
    t.folk(dunemayor=(106.6,221.6,1),watermaster=(99.4,226.4,1),dunesmith=(120.2,231.6,0),dunegrocer=(98.6,221.6,0),spicer=(115.4,234.8,1),rugseller=(93.8,231.6,1),storyteller=(103.4,237.6,0),dunekid1=(110.6,237.4,6),dunekid2=(97.6,229.6,6),gardener2=(98.4,247,3),datepicker=(119,246,3),dunewatch=(144,227.6,2),dunewatch2=(97.4,185,2),granary=(118.6,200.2,1),mapmaker=(119.4,214,1),potter=(81.6,221.4,1),w1=(134,206,3),w2=(79.4,201,3),w3=(122,227.6,3),w4=(103.6,211,3),w5=(70,217,3),w6=(140,243,3))
    t.spots=dict(cat1=t.free(95,228),cat2=t.free(134,212),goat=t.free(131,250),camel=t.free(128,227)); t.ring(20); return t
SPEC=dict(apple=('Apple','Farm',[(112,187.5,0,-1,'Valley Road')],[(112,285)]),cove=('Cove','Coast',[(106,173.5,0,-1,'Coast Road'),(106,262,0,1,'South Beach')],[]),hearth=('Hearths','Peak',[(150,238.3,1,0,'Mountain Road')],[(106,300)]),oasis=('Oasis','Dune',[(151,226,1,0,'The Caravan Road'),(97,179,0,-1,'Dune Gate')],[]),port=('Harbourtown','Port',[(296.5,155.3,1,0,'The High Road')],[]))
if __name__=='__main__':
    import matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt
    f,ax=plt.subplots(3,2,figsize=(24,33)); ax=ax.ravel(); [a.axis('off') for a in ax]
    out=[]
    for a,b in zip(ax,(port,apple,cove,hearth,oasis)): t=b(); t.stats(); t.draw(a); out.append(code(t,*SPEC[b.__name__])); print(t.name,t.spots,'towers',len(t.towers))
    head='using System.Collections.Generic; using UnityEngine;\n\n/// The town plans, drawn to scale by tools/towns. How they were worked out is told in docs/towns.md.\npublic static partial class WorldBuilder\n{\n'
    if len(sys.argv)>2: open(sys.argv[2],'w',encoding='utf-8',newline='\n').write(head+'\n\n'.join(out)+'\n}\n')
    plt.tight_layout(); plt.savefig(sys.argv[1],dpi=70)
