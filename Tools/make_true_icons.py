"""Icons that show what the thing is called: some from the same CC0 set by Henrique Lazarini as the rest (496 pixel art icons), some recoloured, the others drawn here.
Run from the project folder: python Tools/make_true_icons.py folder-with-the-496-icons"""
import sys,numpy as np,math
from PIL import Image
from scipy.ndimage import distance_transform_edt,binary_dilation
SRC=sys.argv[1]+'/'; OUT='Assets/RPG/Resources/Icons/'; N=34; Y,X=np.mgrid[0:N,0:N].astype(float); OL=(24,16,24,255)
def src(n): im=Image.open(SRC+n+'.png').convert('RGBA'); o=Image.new('RGBA',(N,N)); o.paste(im,(0,0)); return np.array(o)
def old(n): return np.array(Image.open(OUT+n+'.png').convert('RGBA'))
def new(): return np.zeros((N,N,4),np.uint8)
def save(n,a): Image.fromarray(a.astype(np.uint8)).save(OUT+n+'.png')
def ell(cx,cy,rx,ry,deg=0): a=math.radians(deg); x=(X-cx)*math.cos(a)+(Y-cy)*math.sin(a); y=-(X-cx)*math.sin(a)+(Y-cy)*math.cos(a); return (x/rx)**2+(y/ry)**2<=1
def poly(*p):
    m=np.zeros((N,N),bool); n=len(p)
    for i in range(n): (x1,y1),(x2,y2)=p[i],p[(i+1)%n]; c=((y1>Y)!=(y2>Y)); m^=c&(X<(x2-x1)*(Y-y1)/((y2-y1) or 1e-9)+x1)
    return m
def put(a,m,cols,outline=True,round=6.):
    """Fills a shape, lit from the upper left, dark round the edge. cols from dark to light."""
    d=np.minimum(distance_transform_edt(np.pad(m,2))[2:-2,2:-2],round)/round; h=np.sqrt(np.clip(1-(1-d)**2,0,1)); gy,gx=np.gradient(h); l=.5+(-gx-gy)*1.5+(h-.6)*.35; q=np.clip((l*len(cols)).astype(int),0,len(cols)-1); c=np.array(cols)[q]
    if outline: e=binary_dilation(m)&~m; a[e]=OL
    a[m,:3]=c[m]; a[m,3]=255
def turn(a,f): o=a.copy().astype(float); g=o[...,:3].mean(-1); m=a[...,3]>0; c=np.array(f,float); k=np.clip(g/255*(len(c)-1),0,len(c)-1.001); i=k.astype(int); t=(k-i)[...,None]; r=c[i]*(1-t)+c[i+1]*t; o[m,:3]=r[m]; return o
save('ice',src('I_Crystal01')); save('stairglass',src('I_Mirror')); save('charm6',src('Ac_Necklace01')); save('w_berry',src('I_C_Mulberry'))
save('feather',turn(src('I_Feather01'),[(8,5,12),(18,14,28),(34,28,52),(60,54,92),(140,140,196)])); save('charm7',turn(src('I_Sapphire'),[(40,14,8),(170,70,20),(250,160,40),(255,226,120),(255,252,226)]))
save('charm8',turn(src('I_Jade'),[(12,20,30),(20,96,110),(70,190,190),(170,240,220),(250,255,240)])); 
a=turn(src('I_Scroll'),[(20,24,44),(80,116,160),(150,196,226),(206,236,250),(250,255,255)]); 
for x,y in ((8,7),(24,12),(12,25),(26,26),(18,4)): a[y,x-1:x+2]=(255,255,255,255); a[y-1:y+2,x]=(255,255,255,255)
save('letter',a)
a=old('cap') if False else src('I_C_Mushroom'); f=a[...,:3].astype(int); m=(a[...,3]>0)&(Y<17+(X-8)*.35)&(f.sum(-1)>150); t=turn(a,[(40,8,12),(150,24,30),(214,50,44),(246,110,86),(255,190,160)]); a=a.astype(float); a[m]=t[m]
for x,y,r in ((10,9,2.2),(18,8,2),(15,14,1.7),(24,12,1.7)): e=ell(x,y,r,r*.85)&m; a[e]=(255,244,226,255)
save('cap',a)
a=turn(old('charm_bell'),[(18,20,28),(84,96,116),(150,166,186),(214,226,236),(255,255,255)]); 
for m in (poly((17,5),(6,1),(5,9)),poly((17,5),(28,1),(29,9)),poly((15,6),(9,14),(14,14)),poly((19,6),(25,14),(20,14))): put(a,m,[(24,60,150),(48,104,206),(110,166,246)],round=3)
save('bell',a)
def fruit(cx,cy,rx,ry,d,cols): put(a,ell(cx,cy,rx,ry,d),cols)
DATE=[(66,28,16),(110,52,24),(150,80,36),(196,120,60),(236,178,112)]
a=new(); [put(a,poly((17,1),(18.6,1),(x+1,y),(x-1,y)),[(110,84,36),(160,130,60)],round=2) for x,y in ((8,14),(17,12),(26,14),(12,20),(22,20))]
for x,y,d in ((8,16,12),(26,16,-12),(17,15,0),(12,24,8),(23,24,-8)): fruit(x,y,4.2,6.6,d,DATE)
save('w_date',a)
NUT=[(92,48,20),(140,80,32),(186,118,52),(222,164,92),(248,214,150)]; LEAF=[(30,80,30),(62,128,44),(116,180,70),(176,222,116)]
a=new(); put(a,poly((17,14),(4,2),(2,12)),LEAF,round=4); put(a,poly((17,14),(31,3),(31,13)),LEAF,round=4)
for x,y in ((11,21),(23,20),(17,26)): 
    put(a,ell(x,y,6,6.2),NUT); put(a,ell(x,y-4.6,5.4,3)&(Y<y-2.4),LEAF,round=3); a[int(y+5),int(x)]=NUT[4]+(255,)
save('w_nut',a)
OLV=[(44,66,24),(80,110,36),(126,156,54),(178,200,92),(230,240,170)]
a=new(); put(a,poly((3,30),(5,32),(30,5),(28,3)),[(84,60,34),(130,98,56)],round=2)
for x,y,d in ((8,17,60),(15,9,50),(24,16,30),(17,25,30),(28,9,20)): put(a,ell(x,y,2.4,6,d),[(56,96,66),(98,142,98),(160,196,140)],round=3)
for x,y in ((12,18),(21,24)): put(a,ell(x,y,4.6,6,-18),OLV)
save('revive',a)
a=new(); put(a,ell(17,20,11.5,11.8),[(40,20,66),(74,34,110),(112,56,154),(160,100,200),(224,184,244)]); m=(np.abs(X-17-np.sin((Y-8)/7)*3)<.8)&(Y>9)&(Y<29); a[m]=(58,26,88,255); put(a,poly((16,9),(18,9),(19,2),(17,2)),[(90,62,34),(130,96,54)],round=2); put(a,ell(24,6,6,2.8,-16),LEAF,round=3); save('ether',a)
a=new(); put(a,ell(17,19.5,10.5,12.5)|ell(17,14,7.6,10.4),[(158,132,104),(202,178,146),(232,214,186),(250,240,220)]); r=np.random.RandomState(4)
for q in range(17): 
    x,y=17+r.uniform(-8.5,8.5),17+r.uniform(-10,12); z=r.uniform(.6,1.5)
    if ((x-17)/9)**2+((y-19)/11)**2<1: a[ell(x,y,z,z)]=(134,88,62,255)
save('egg',a)
SEED=[(170,120,60),(214,168,96),(242,210,144),(255,240,196)]
a=new(); put(a,ell(17,20,10.5,11)|poly((17,1),(9,14),(25,14)),SEED,round=9)
for m in (poly((10,17),(15,19),(11,21)),poly((24,17),(19,19),(23,21)),poly((9.5,24),(12,25),(14,24),(17,26),(20,24),(22,25),(24.5,24),(21,29),(17,30),(13,29))): a[m]=(80,30,14,255)
save('pumpkinseed',a)
BOWL=[(70,38,24),(110,62,34),(152,92,50),(196,132,76)]
a=new(); put(a,poly((3,16),(31,16),(27,26),(22,30),(12,30),(7,26)),BOWL); put(a,ell(17,16,14,5),[(120,40,24),(170,66,34),(206,98,48)],round=4)
for x,y,c in ((11,15,[(214,110,40),(250,160,70)]),(20,14,[(196,170,96),(240,222,150)]),(15,18,[(60,120,50),(110,176,76)]),(25,16,[(214,110,40),(250,160,70)]),(18,17.5,[(196,170,96),(240,222,150)])): put(a,ell(x,y,2.3,1.5),c,False,2)
for x in (10,17,24):
    for y in range(1,10): a[y,int(x+math.sin(y*.9)*1.5)]=(255,255,255,190 if y>3 else 90)
save('stew',a)
CAKE=[(110,58,28),(154,90,44),(196,126,66),(228,166,96)]
a=new(); put(a,poly((3,15),(24,8),(31,17),(31,27),(10,32),(3,25)),CAKE,round=5); put(a,poly((3,15),(24,7),(31,16),(10,20)),[(226,196,150),(248,228,190),(255,248,226)],round=3); a[(np.abs(Y-(25-(X-10)*.22))<.9)&(X>9)&(X<31)&(a[...,3]>0)]=(250,226,180,255)
for x,y in ((10,15),(17,13),(24,12),(18,17)): put(a,ell(x,y,2.2,1.5),DATE,False,2)
save('c_cake',a)
a=new(); m=ell(17,19,14,12)&(Y>8); w=(np.abs(((X+Y*.8)%6)-3)<.75)|(np.abs(((X-Y*.8)%6)-3)<.75)|(m&~ell(17,19,12.6,10.6)); a[binary_dilation(m&w)&~(m&w)&m&(np.random.RandomState(1).rand(N,N)<.0)]=OL; e=m&w; a[binary_dilation(e)&~e]=(64,44,30,255); a[e]=(212,186,134,255); a[e&(X+Y<30)]=(244,226,182,255)
for q in range(7): x=5+q*4; put(a,ell(x,8+abs(q-3)*.55,2.1,2.1),[(130,66,30),(196,112,52),(242,176,100)],round=2)
save('net',a)
a=new(); m=poly((17,31),(4,18),(5,9),(11,4),(17,2.5),(23,4),(29,9),(30,18)); put(a,m,[(176,96,74),(222,146,112),(246,196,160),(255,236,214)],round=8); ang=np.degrees(np.arctan2(X-17,32-Y)); R=np.hypot(X-17,32-Y); a[m&(np.abs((ang+66)%11-5.5)<1.1)&(R>7)]=(190,104,82,255); a[m&(np.abs(R%8-4)<.9)&(R>8)]=(255,246,232,255); put(a,poly((12,27),(22,27),(24,32),(10,32)),[(190,110,86),(236,176,140)],round=3); save('w_shell',a)
a=new(); m=poly((6,4),(27,2),(30,9),(29,30),(8,32),(4,24)); put(a,m,[(128,72,46),(170,104,68),(200,136,92),(226,172,126)],round=5)
for y in range(8):
    x0=9; yy=9+y*2.5
    if y<4: 
        for k in (0,9): a[int(yy),x0+k:x0+k+6]=(94,48,34,255)
    else: a[int(yy+1),x0+(y%2)*2:x0+15-(y%3)*2]=(94,48,34,255)
save('stairkey',a)
a=new(); m=poly((3,5),(28,2),(31,28),(6,32)); put(a,m,[(196,186,164),(226,218,198),(244,238,222)],round=4); g=poly((7,8),(26,6),(28,26),(9,28)); s=(X*.8+Y*2.1); a[g]=(92,88,94,255); a[g&(np.sin(s*1.3)>.55)]=(116,112,118,255); a[g&(np.sin(s*1.3+X)<-.8)]=(74,70,78,255)
for k in range(3):                                      # people carrying things up a stair, left white in the charcoal
    x,y=11+k*6,24-k*5; a[y+1:y+3,x-2:x+5]=(236,230,214,255); a[y-4:y+1,x:x+2]=(246,242,228,255); a[y-6:y-4,x:x+2]=(246,242,228,255); a[y-9:y-7,x-1:x+3]=(236,230,214,255)
save('rubbing',a)
a=turn(src('I_Map'),[(40,26,16),(140,98,54),(206,164,104),(236,206,150),(252,236,196)]); 
for k in range(-3,4): 
    for z in (0,1): a[17+k,19+k+z]=(196,30,30,255); a[17+k,19-k+z]=(196,30,30,255)
for k in range(5): a[25-k,6+k*2]=(110,60,30,255)
save('oldmap',a)
