# Draws the icons for fish, wild food and meals, and the small animals of the countryside.
# Usage: make_life_art.py folder-of-7soul1-icons preview.png, run from Assets/RPG.
import sys, os, colorsys; import numpy as np; from PIL import Image
SRC=sys.argv[1]; IC='Resources/Icons/'; CR='Resources/Critters/'; os.makedirs(CR,exist_ok=True); made=[]
def load(n): return Image.open(f'{SRC}/{n}.png').convert('RGBA').resize((34,34),Image.NEAREST)
def tone(im,hue=None,sat=1,val=1,shift=0,mask=None):
    a=np.array(im).astype(float)/255; o=a.copy()
    for y in range(a.shape[0]):
        for x in range(a.shape[1]):
            if a[y,x,3]==0: continue
            h,s,v=colorsys.rgb_to_hsv(*a[y,x,:3]); h=(hue if hue is not None else h)+shift; o[y,x,:3]=colorsys.hsv_to_rgb(h%1,min(1,s*sat+(.25 if hue is not None and s<.15 else 0)),min(1,v*val))
    return Image.fromarray((o*255).round().astype('uint8'))
INK=(28,20,26)
def lined(px,W=34,H=34):   # a dark line round whatever was drawn, like the rest of the icons
    im=Image.new('RGBA',(W,H))
    for (x,y),c in px.items():
        for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)):
            q=(x+dx,y+dy)
            if q not in px and 0<=q[0]<W and 0<=q[1]<H: im.putpixel(q,(*INK,255))
    for (x,y),c in px.items():
        if 0<=x<W and 0<=y<H: im.putpixel((x,y),(*[int(max(0,min(255,v))) for v in c],255))
    return im
def fish(back,side,belly,fin,L=26,D=11,mark=None,glow=None):
    """Swims up to the right. L is its length, D its depth; mark(u,v) darkens the pattern."""
    px={}; import math; ca,sa=math.cos(.52),math.sin(.52)
    for y in range(34):
        for x in range(34):
            X,Y=x-16.5,y-17; u=(X*ca-Y*sa)/(L/2); v=(X*sa+Y*ca)/(D/2)   # u: tail -1 to nose 1, v: back -1 to belly 1
            body=u>-.62 and u<1 and abs(v)<=(1-((u-.12)/.9)**2)**.5*(1 if u<.5 else 1-.25*(u-.5)) if abs((u-.12)/.9)<1 else False
            if body:
                c=back if v<-.35 else belly if v>.42 else side; k=1.12-.2*v
                if mark and v<.5 and mark(u,v): k*=.68
                if .42<u<.5: k*=.72                       # the gill
                if (x+y*2)%5==0 and v>-.3: k*=1.1         # scales catch the light
                px[(x,y)]=tuple(q*k for q in c); continue
            t=(-u-.52)/.48
            if 0<=t<=1 and .1+t*.95>=abs(v)*min(1,D/11)>=(t-.55)*1.1: px[(x,y)]=tuple(q*(.8+.3*((x+y)%3==0)) for q in fin); continue
            if -.25<u<.35 and -1.55<v<-.7: px[(x,y)]=tuple(q*(.85+.25*(x%2)) for q in fin)
            if -.05<u<.22 and .85<v<1.4: px[(x,y)]=tuple(q*.9 for q in fin)
    im=lined(px); ex,ey=.68*L/2,-.22*D/2; e=(round(16.5+ex*ca+ey*sa),round(17-ex*sa+ey*ca)); im.putpixel(e,(16,14,20,255)); im.putpixel((e[0],e[1]-1),(250,250,250,255))
    if glow:
        for dx,dy in ((0,0),(1,0),(0,1),(1,1)): im.putpixel((min(33,e[0]+3+dx),max(0,e[1]-6+dy)),(*glow,255))
        for i in range(3): im.putpixel((e[0]+1+i//2,e[1]-2-i),(60,70,60,255))
    return im
def bowl(rim,wall,soup,bits,steam=True,handle=False):
    px={}
    for y in range(34):
        for x in range(34):
            u=(x-16.5)/13; v=(y-14)/4.2; r=(u*u+v*v)**.5
            if r<=1: px[(x,y)]=rim if r>.82 else tuple(q*(.92+.16*((x*3+y*5)%7==0)) for q in soup)
            elif 14<=y<=27 and abs(u)<=max(0,1-((y-14)/13.5)**2.4*.62): px[(x,y)]=tuple(q*(1.1-.45*(u+.6)/1.6) for q in wall)
            elif handle and 10<=((x-30)**2+(y-19)**2)<=20 and x>28: px[(x,y)]=wall
    for (x,y,c) in bits:
        for dx in range(3):
            for dy in range(2): px[(x+dx,y+dy)]=c
    im=lined(px)
    if steam:
        for i in range(6): im.putpixel((12+(i//2)%2,8-i),(240,240,240,200)); im.putpixel((20-(i//2)%2,8-i),(240,240,240,200))
    return im
def lump(a,b,c,seed):
    import random,math; r=random.Random(seed); px={}
    for cx,cy,R in ((13,20,8),(21,21,7),(17,14,7)):
        t=r.random()*6
        for y in range(34):
            for x in range(34):
                d=math.hypot(x-cx,y-cy); w=math.atan2(y-cy,x-cx); e=R*(.86+.14*math.cos(round((w+t)*1.0)*1.0*3))
                if d<e: k=1.25 if (x-cx)+(y-cy)<-R*.5 else .7 if (x-cx)+(y-cy)>R*.6 else 1; q=c if r.random()<.07 else a if k>.9 else b; px[(x,y)]=tuple(v*k for v in q)
    return lined(px)
def icon(im,n): im.save(IC+n+'.png'); made.append((n,im))
stripes=lambda n,w=.35: (lambda u,v: (u*n)%1<w); spots=lambda u,v: (int(u*9)*7+int(v*4)*5)%4==0; W=(238,236,226)
for n,a in [('f_herring',((86,118,150),(176,196,212),W,(120,146,170),28,9)),('f_mackerel',((38,104,128),(120,190,200),W,(70,130,150),29,9,stripes(5))),('f_moon',((150,160,210),(222,226,250),(250,250,255),(176,170,230),24,17)),('f_perch',((86,112,46),(150,170,80),(232,226,170),(216,96,54),26,12,stripes(3.6))),('f_tench',((150,104,30),(224,172,60),(250,220,130),(180,96,40),26,14)),('f_carp',((190,84,36),(236,138,62),(250,226,180),(200,70,40),28,15,spots)),('f_snapper',((178,40,50),(232,84,84),(250,200,186),(206,50,60),26,15)),('f_ray',((150,120,80),(196,164,112),(238,220,180),(130,100,66),29,8,spots)),('f_catfish',((66,62,84),(110,104,126),(214,206,210),(80,72,96),29,12)),('f_sunscale',((226,140,30),(255,204,70),(255,240,170),(240,110,40),24,17,stripes(3,.25))),('f_eel',((40,60,46),(78,104,70),(190,196,130),(50,72,54),32,6)),('f_pike',((54,96,56),(110,150,80),(226,224,170),(150,96,50),32,9,spots)),('f_lantern',((22,72,84),(40,140,146),(140,240,210),(30,96,110),25,14)),('f_char',((86,116,140),(214,130,140),(250,214,210),(200,90,100),28,11,spots))]: icon(fish(*a,glow=(255,240,140)) if n=='f_lantern' else fish(*a),n)
icon(fish((120,66,30),(178,106,48),(222,164,90),(120,66,34),28,12,stripes(3,.3)),'c_fish')
icon(bowl((196,150,104),(150,96,60),(246,226,180),[(11,12,(232,130,60)),(17,14,(200,90,70)),(20,11,(110,150,70)),(14,15,(250,250,240))]),'c_chowder'); icon(bowl((236,232,220),(196,206,214),(150,190,110),[(15,13,(90,150,80))],handle=True),'c_tea'); icon(lump((128,122,128),(92,86,96),(226,150,90),4),'w_ore')
for src,n,k in [('I_C_Strawberry','w_berry',dict()),('I_C_Nut','w_nut',dict()),('I_C_Carrot','w_carrot',dict()),('I_Crystal03','w_quartz',dict()),('I_SnailShell','w_shell',dict()),('I_C_Mulberry','w_date',dict(hue=.05,sat=.9,val=1.5)),('I_C_Pie','c_pie',dict()),('I_Scroll02','oldmap',dict()),('I_C_Bread','c_cake',dict(hue=.07,sat=1.2,val=.75))]: icon(tone(load(src),**k) if k else load(src),n)
own=lambda n: Image.open(IC+n+'.png').convert('RGBA')
# a skewer: stick, cap, carrot, nut
im=Image.new('RGBA',(34,34)); 
for i in range(28): im.putpixel((3+i,30-i),(120,78,44,255)); im.putpixel((4+i,30-i),(86,52,30,255))
for n,x,y in [('cap',2,16),('w_carrot',10,9),('w_nut',18,1)]: q=own(n); q=q.crop(q.getbbox()).resize((14,14),Image.LANCZOS); q.putalpha(q.getchannel('A').point(lambda v:255 if v>110 else 0)); im.alpha_composite(q,(x,y))
icon(im,'c_skewer')

# ---- small animals. Every frame faces right; letters are colours.
def critter(n,pal,*frames):
    pal=dict(pal); h=max(len(f) for f in frames); w=max(len(r) for f in frames for r in f); im=Image.new('RGBA',(w*len(frames),h))
    for k,f in enumerate(frames):
        for y,r in enumerate(f):
            for x,c in enumerate(r):
                if c in pal: im.putpixel((k*w+x,h-len(f)+y),(*pal[c],255))
    im.save(f'{CR}{n}_{len(frames)}.png'); made.append((n,im))
BIRD=[["...ddd..","..ddkdy.",".bbbll..","bbbbll..","d.bll...","...f.f.."],["........","........",".bbbdd..","bbbbldd.","d.blldk.","...f.fy."],["bb......",".bbb....","..bbbdd.","d.bbbdky","dbbbll..",".....l.."],["........","......dd","d.bbbdky","dbbbbll.",".bbb....","bb......"]]
def bird(n,b,d,l,y): critter(n,{'b':b,'d':d,'l':l,'k':(20,18,24),'y':y,'f':(150,96,60)},*BIRD)
bird('sparrow',(142,98,62),(96,62,42),(222,204,176),(214,160,70)); bird('robin',(118,92,70),(92,70,56),(226,98,52),(70,54,44)); bird('crow',(44,46,60),(30,30,42),(62,66,84),(70,70,76)); bird('pigeon',(134,142,160),(88,98,124),(176,180,192),(206,150,130)); bird('bluetit',(84,136,196),(60,92,150),(246,220,110),(60,56,60)); bird('snowbird',(224,230,240),(170,182,204),(248,250,255),(224,160,70))
GULL=[["....www...","...wwkwyy.",".ggwwwww..","ggggwwww..","kgg.www...",".....o.o.."],["..........","..........",".ggwwwww..","ggggwwwww.","kgg.wwwkw.",".....o.oyy"],["kg........",".ggg......","..gggwwww.","w.wggwwkwy","wwwwwwww..",".........."],["..........","..........","w..wwwwww.","wwwwggwkwy","..ggg.....","kgg......."]]
critter('gull',{'w':(248,248,250),'g':(168,178,194),'k':(40,42,54),'y':(240,178,60),'o':(232,150,60)},*GULL)
RAB=[["......ee.","......eb.",".....bbb.",".bbbbbkbp","bbbbbbbb.","wbbbbbb..",".bbb.bb.."],["......ee.",".....eeb.","....bbbb.","..bbbbkbp",".bbbbbbb.","wbbbbbbb.",".bb..bb.."],[".....ee..","......bbb","..bbbbkbp",".bbbbbbb.","wbbbbbb..","bb....bb.","........."]]
for n,b,e,w in [('rabbit',(156,120,84),(196,150,120),(246,240,230)),('hare',(232,236,244),(206,196,206),(255,255,255)),('sandhare',(214,174,112),(236,190,140),(252,240,214))]: critter(n,{'b':b,'e':e,'w':w,'k':(26,20,24),'p':(216,140,140)},*RAB)
SQ=[["tt.......","ttt..ee..",".tt.bbkb.",".ttbbbbp.","..tbbww..","..bbbwb..","..bb.bb.."],["ttt......",".tt.....","..t...ee.","..tbbbkb.",".tbbbbbbp","..bbbwb..",".bb....b."],["tt.......",".tt......","..tt..ee.","...bbbbkb","..bbbbwbp",".bb...bb.","........."]]
critter('squirrel',{'t':(206,104,48),'b':(172,84,42),'e':(130,60,32),'w':(246,226,200),'k':(24,18,22),'p':(60,36,30)},*SQ)
FR=[["........","....kk..","..gggggg",".ggggggl","ggdglll.","dd.dd.d."],["....kk..","..gggggg",".ggggll.","ggdg....","d.......","dd......"]]
critter('frog',{'g':(98,158,64),'d':(60,108,46),'l':(222,226,150),'k':(30,28,20)},*FR)
CRB=[["c.......c","cc.k.k.cc",".c.rrr.c.","..rrrrr..",".drrrrrd.","d.d...d.d"],[".c.....c.","cc.k.k.cc",".c.rrr.c.","..rrrrr..",".drrrrrd.",".d.d.d.d."]]
critter('crab',{'c':(238,120,74),'r':(222,86,56),'d':(166,56,44),'k':(26,20,26)},*CRB)
LZ=[["...........","......ggg..","tt.ggdgdgkg",".ttgdgdgggl","....f...f.."],["...........","......ggg..",".t.ggdgdgkg","tttgdgdgggl","...f...f..."]]
critter('lizard',{'g':(196,150,78),'d':(150,102,56),'t':(166,120,66),'l':(236,206,150),'f':(150,102,56),'k':(26,20,20)},*LZ)
BF=[["aa...aa","aab.baa",".aabaa.","..bbb..",".cabac.",".cc.cc."],["..a.a..","..aba..","..aba..","..bbb..","..cbc..","..c.c.."]]
for n,a,c in [('butterfly1',(250,190,60),(236,120,40)),('butterfly2',(120,170,250),(70,100,210)),('butterfly3',(250,250,244),(230,200,220))]: critter(n,{'a':a,'c':c,'b':(48,36,36)},*BF)
critter('dragonfly',{'a':(200,236,250),'b':(48,150,170),'k':(30,60,70)},["..aa.aa..","...a.a...","bbbbbbbkk","...a.a...","..aa.aa.."],["...a.a...","..aa.aa..","bbbbbbbkk","..aa.aa..","...a.a..."])
cell=110; cols=12; rows=(len(made)+cols-1)//cols; pv=Image.new('RGB',(cols*cell,rows*cell),(84,120,70))
for i,(n,im) in enumerate(made):
    k=max(1,int(min(100/im.width,100/im.height))); q=im.resize((im.width*k,im.height*k),Image.NEAREST); pv.paste(q,(i%cols*cell+5,i//cols*cell+5),q)
pv.save(sys.argv[2])
