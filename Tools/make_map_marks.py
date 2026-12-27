# Draws the map marks (Resources/UI/m_*.png). Usage: make_map_marks.py folder-of-game-icons-svgs output-folder preview.jpg, run from Assets/RPG.
import sys,io; import numpy as np, resvg_py; from PIL import Image,ImageDraw,ImageFont,ImageFilter
G=sys.argv[1]; OUT=sys.argv[2]; F='Resources/Fonts/Almendra-Bold.ttf'; N=512
def glyph(name,size):
    s=open(f'{G}/{name}.svg').read().replace('<path d="M0 0h512v512H0z"/>','')
    im=Image.open(io.BytesIO(bytes(resvg_py.svg_to_bytes(svg_string=s,width=size,height=size)))).convert('RGBA'); return im.split()[3]
def paint(mask,top,bot):
    h=mask.height; a=np.linspace(0,1,h)[:,None,None]; c=np.array(top)*(1-a)+np.array(bot)*a; return Image.merge('RGBA',[*Image.fromarray(np.broadcast_to(c,(h,mask.width,3)).astype('uint8')).split(),mask])
def grow(m,r): return m.filter(ImageFilter.GaussianBlur(r)).point(lambda v:min(255,max(0,(v-18)*9)))
def disc(r,c=(256,256)):
    m=Image.new('L',(N,N)); ImageDraw.Draw(m).ellipse((c[0]-r,c[1]-r,c[0]+r,c[1]+r),fill=255); return m
def shift(m,x,y): return m.transform(m.size,Image.AFFINE,(1,0,-x,0,1,-y))
INK=(44,26,18); GOLD=((255,232,150),(196,130,42)); 
def sub(a,b): return Image.fromarray(np.clip(a.astype(int)-b,0,255).astype('uint8'))
def bevel(im,m,w=9,hi=150,lo=110):
    a=np.array(m); L=sub(a,np.array(shift(m,w,w)).astype(int)); D=sub(a,np.array(shift(m,-w,-w)).astype(int))
    im.alpha_composite(Image.merge('RGBA',[Image.new('L',m.size,255)]*3+[L.filter(ImageFilter.GaussianBlur(3)).point(lambda v:v*hi//255)])); im.alpha_composite(Image.merge('RGBA',[Image.new('L',m.size,v) for v in (60,20,10)]+[D.filter(ImageFilter.GaussianBlur(3)).point(lambda v:v*lo//255)]))
def save(im,n): im.resize((128,128),Image.LANCZOS).save(f'{OUT}/{n}.png')
def sign(ch,top,bot):   # a free-standing ! or ?
    im=Image.new('RGBA',(N,N)); m=Image.new('L',(N,N)); f=ImageFont.truetype(F,560); d=ImageDraw.Draw(m); b=d.textbbox((0,0),ch,font=f); s=min(420/(b[3]-b[1]),330/(b[2]-b[0])); f=ImageFont.truetype(F,int(560*s)); b=d.textbbox((0,0),ch,font=f); d.text((256-(b[0]+b[2])/2,256-(b[1]+b[3])/2),ch,font=f,fill=255,stroke_width=12,stroke_fill=255)
    im.alpha_composite(paint(grow(m,17),INK,INK)); im.alpha_composite(paint(m,top,bot)); bevel(im,m,11); return im
def badge(top,bot,g=None,name=None,size=270,pin=False):
    im=Image.new('RGBA',(N,N)); c=(256,205) if pin else (256,256); R=190 if pin else 236
    def shape(r):
        m=disc(r,c)
        if pin: k=r/190; ImageDraw.Draw(m).polygon([(256-168*k,205+88*k),(256+168*k,205+88*k),(256,205+296*k)],fill=255)
        return m
    im.alpha_composite(paint(shape(R),INK,INK)); m=shape(R-14); im.alpha_composite(paint(m,*GOLD)); bevel(im,m,9); im.alpha_composite(paint(disc(R-46,c),INK,INK)); m=disc(R-54,c); im.alpha_composite(paint(m,top,bot)); bevel(im,m,10,70,120)
    if name: g=glyph(name,size)
    if g is not None:
        full=Image.new('L',(N,N)); full.paste(g,(c[0]-g.width//2,c[1]-g.height//2)); im.alpha_composite(paint(grow(full,5),INK,INK)); im.alpha_composite(paint(full,(255,248,224),(236,212,164)))
    return im
def letter(ch,h):
    f=ImageFont.truetype(F,h); m=Image.new('L',(300,300)); d=ImageDraw.Draw(m); b=d.textbbox((0,0),ch,font=f); d.text((150-(b[0]+b[2])/2,150-(b[1]+b[3])/2),ch,font=f,fill=255,stroke_width=8,stroke_fill=255); return m
RED=((214,72,50),(134,26,24)); BLUE=((96,166,214),(34,84,142)); GREEN=((112,160,84),(48,92,48)); WOOD=((176,122,74),(104,62,34)); SEA=((92,176,176),(28,98,112)); GREY=((150,140,134),(82,74,74))
save(sign('!',(255,236,130),(240,150,30)),'m_main'); save(sign('!',(190,236,255),(62,140,214)),'m_side'); save(sign('?',(255,236,130),(240,150,30)),'m_turn')
save(badge(*WOOD,name='delapouite_door',size=250),'m_door'); save(badge(*GREEN,name='delapouite_direction-sign',size=280),'m_road'); save(badge(*SEA,name='delapouite_canoe',size=290),'m_boat'); save(badge(*RED,name='lorc_padlock',size=250),'m_lock')
save(badge(*RED,g=letter('!',230),pin=True),'m_goal'); save(badge(*RED,g=letter('?',230),pin=True),'m_goal_talk'); save(badge(*RED,name='lorc_crossed-swords',size=210,pin=True),'m_goal_fight'); save(badge(*RED,name='lorc_swap-bag',size=210,pin=True),'m_goal_item'); save(badge(*RED,name='delapouite_door',size=190,pin=True),'m_goal_door'); save(badge(*RED,name='delapouite_direction-sign',size=210,pin=True),'m_goal_road'); save(badge(*RED,name='delapouite_canoe',size=210,pin=True),'m_goal_boat')
def poly(p):
    m=Image.new('L',(N,N)); ImageDraw.Draw(m).polygon(p,fill=255); return m.filter(ImageFilter.GaussianBlur(7)).point(lambda v:min(255,max(0,(v-100)*5)))
def dart(top,bot):
    im=Image.new('RGBA',(N,N)); m=poly([(256,40),(440,452),(256,356),(72,452)]); im.alpha_composite(paint(grow(m,15),INK,INK)); im.alpha_composite(paint(m,top,bot)); half=poly([(256,40),(440,452),(256,356)]); h=Image.merge('RGBA',[Image.new('L',(N,N),v) for v in (150,110,80)]+[half.point(lambda v:v*60//255)]); im.alpha_composite(h); bevel(im,m,8); return im
save(dart((255,255,255),(255,248,232)),'m_you'); save(dart((255,228,120),(232,146,34)),'m_way')
def chev():
    im=Image.new('RGBA',(N,N)); m=poly([(256,70),(462,300),(462,420),(256,206),(50,420),(50,300)]); im.alpha_composite(paint(grow(m,15),INK,INK)); im.alpha_composite(paint(m,(255,246,196),(255,196,84))); bevel(im,m,10); return im
save(chev(),'m_arrow')
im=Image.new('RGBA',(N,N)); g=glyph('lorc_boot-prints',470); full=Image.new('L',(N,N)); full.paste(g,(21,21)); im.alpha_composite(paint(grow(full,11),(255,240,205),(255,240,205))); im.alpha_composite(paint(full,(150,34,24),(150,34,24))); save(im,'m_step')
im=Image.new('RGBA',(N,N)); m=disc(170); im.alpha_composite(paint(disc(220),INK,INK)); im.alpha_composite(paint(m,(255,240,170),(240,170,60))); bevel(im,m,16); save(im,'m_bead')
# things to do
PLUM=((158,112,176),(86,48,108)); SAND=((226,176,92),(150,96,36))
for n,c,g,z in [('camp',RED,'delapouite_camping-tent',270),('nest',RED,'lorc_spider-web',280),('trial',PLUM,'delapouite_dolmen',280),('rescue',RED,'lorc_crossed-swords',260),('shrine',BLUE,'lorc_prayer',280),('fire',SAND,'lorc_campfire',280),('fish',SEA,'delapouite_fishing-pole',290),('board',WOOD,'lorc_scroll-unfurled',270),('dice',GREEN,'delapouite_dice-six-faces-five',240),('range',GREEN,'lorc_archery-target',280),('music',PLUM,'delapouite_musical-score',270)]: save(badge(*c,name=g,size=z),'m_'+n)
im=Image.new('RGBA',(N,N)); m=Image.new('L',(N,N)); d=ImageDraw.Draw(m); d.line((96,104,416,420),fill=255,width=78); d.line((410,92,102,414),fill=255,width=70); m=m.filter(ImageFilter.GaussianBlur(9)).point(lambda v:min(255,max(0,(v-110)*6))); im.alpha_composite(paint(grow(m,15),(255,240,205),(255,240,205))); im.alpha_composite(paint(m,(198,40,28),(150,22,18))); save(im,'m_dig')
import glob; bg=Image.open('Resources/Maps/game.jpg').crop((500,600,1500,1000)).convert('RGBA')
for i,f in enumerate(sorted(glob.glob(OUT+'/m_*.png'))):
    q=Image.open(f); x,y=(i%9)*108+8,(i//9)*190+8; bg.alpha_composite(q.resize((96,96),1),(x,y)); bg.alpha_composite(q.resize((28,28),1),(x+20,y+110)); bg.alpha_composite(q.resize((20,20),1),(x+60,y+114))
bg.convert('RGB').save(sys.argv[3],quality=93)
