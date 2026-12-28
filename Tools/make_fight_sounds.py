"""Makes the sounds of the weapons and the voices of the newer monsters.
Every one is put together from public domain (CC0) recordings and a few sounds worked out here (whooshes, strings, bells, wings).
usage: make_fight_sounds.py SOURCES OUT [ids...]     SOURCES holds the unpacked packs that CREDITS.txt names."""
import sys,os,glob,zlib
import numpy as np, soundfile as sf
from scipy.signal import butter,sosfilt,resample
R=44100; SRC,OUT=sys.argv[1:3]; ONLY=set(sys.argv[3:])
lib={}
for p in glob.glob(SRC+'/*/*'):
    if p.endswith('.mp3'): continue
    n=os.path.basename(p).rsplit('.',1)[0].replace('sfx100v2_','x_').replace('bfh1_','b_').replace('qubodup-',''); d=os.path.basename(os.path.dirname(p))
    if 'RPG' in d: n='r_'+n
    if d.startswith('water'): n='w_'+n
    if d.startswith('monster_sounds'): n='v2_'+n.lower().replace('monster-','')
    lib[n]=p
cache={}
def rec(n):
    if n in cache: return cache[n]
    x,r=sf.read(lib[n],always_2d=True); x=x.mean(1); a=np.abs(x); on=np.where(a>a.max()*.02)[0]; x=x[max(0,on[0]-40):on[-1]+1]
    if r!=R: x=resample(x,int(len(x)*R/r))
    cache[n]=x/np.abs(x).max(); return cache[n]
def filt(x,lo=0,hi=0):
    if lo: x=sosfilt(butter(2,lo,'hp',fs=R,output='sos'),x)
    if hi and hi<R/2: x=sosfilt(butter(2,hi,'lp',fs=R,output='sos'),x)
    return x
def S(n,p=1,g=1,at=0,lo=0,hi=0,cut=0,bend=0,start=0):
    """a recording: p pitch, g loudness, at when, bend: how far the pitch slides by the end, cut: seconds kept"""
    x=rec(n)[int(start*R):]; L=int(len(x)/p); t=np.linspace(0,1,L); path=np.cumsum(p*(1+bend*t)); path=path[path<len(x)-1]; x=np.interp(path,np.arange(len(x)),x)
    if cut: x=x[:int(cut*R)]
    k=min(len(x)//4,int((.14 if cut else .03)*R)); x=x.copy(); x[-k:]*=np.linspace(1,0,k)**1.5; return filt(x,lo,hi)*g,at
rng=np.random.default_rng(1)
def whoosh(f0,f1,d,g=1,at=0,peak=.55,q=.45):
    """air torn by something fast: noise through a band that slides"""
    n=int(d*R); N=512; h=128; x=rng.standard_normal(n+N*2); y=np.zeros(len(x)); w=np.hanning(N); f=np.fft.rfftfreq(N,1/R)+1
    for i in range(0,len(x)-N,h):
        u=min(1,i/n); c=f0*(f1/f0)**(np.sin(u*np.pi*.5) if f1>f0 else u); y[i:i+N]+=np.fft.irfft(np.fft.rfft(x[i:i+N]*w)*np.exp(-.5*(np.log(f/c)/q)**2))*w
    y=y[:n]; u=np.linspace(0,1,n); e=np.where(u<peak,(u/peak)**2.2,(1-(u-peak)/(1-peak))**1.6); y*=e; return y/np.abs(y).max()*g,at
def string(f,d,g=1,at=0,damp=.992,hi=5000):
    """a plucked string (Karplus and Strong)"""
    n=int(R/f); b=rng.uniform(-1,1,n); o=np.zeros(int(d*R)); 
    for i in range(len(o)): v=b[i%n]; o[i]=v; b[i%n]=damp*.5*(v+b[(i+1)%n])
    o=filt(o,60,hi); return o/np.abs(o).max()*g*np.linspace(1,0,len(o))**.7,at
def bell(f,d,g=1,at=0,parts=((.5,.35,1),(1,1,.8),(1.19,.5,.6),(1.56,.35,.45),(2,.5,.4),(2.66,.25,.25),(3.76,.15,.16))):
    t=np.arange(int(d*R))/R; o=sum(a*np.sin(2*np.pi*f*m*t)*np.exp(-t/(d*l*.32)) for m,a,l in parts); o*=np.minimum(1,t/.003); return o/np.abs(o).max()*g,at
def tone(f0,f1,d,g=1,at=0,h=(1,.4,.2),vib=0,rate=6,a=.02):
    t=np.arange(int(d*R))/R; f=f0*(f1/f0)**(t/d)*(1+vib*np.sin(2*np.pi*rate*t)); ph=2*np.pi*np.cumsum(f)/R; o=sum(k*np.sin(ph*(i+1)) for i,k in enumerate(h)); o*=np.minimum(1,t/a)*(1-t/d)**1.3; return o/np.abs(o).max()*g,at
def wings(f0,f1,d,g=1,at=0,hi=3800,wob=11):
    """the buzz of wings"""
    t=np.arange(int(d*R))/R; f=f0*(f1/f0)**(t/d)*(1+.05*np.sin(2*np.pi*wob*t)+.02*np.sin(2*np.pi*wob*2.7*t)); ph=np.cumsum(f)/R; o=(2*(ph%1)-1)+.6*(2*(ph*1.013%1)-1); o=filt(o*(.7+.3*np.sin(2*np.pi*wob*1.7*t)),120,hi)*np.minimum(1,t/.03)*np.minimum(1,(d-t)/.07); return o/np.abs(o).max()*g,at
def flutter(rate,d,g=1,at=0,f=900):
    n=int(d*R); t=np.arange(n)/R; o=filt(rng.standard_normal(n),f*.5,f*2)*np.maximum(0,np.sin(2*np.pi*rate*t))**3*np.minimum(1,(d-t)/.08); return o/np.abs(o).max()*g,at
def room(x,wet,size=1):
    """a little of the place round it, for the big ones"""
    n=int(.5*size*R); ir=filt(rng.standard_normal(n),200,3200)*np.exp(-np.arange(n)/(.11*size*R)); ir/=np.sqrt((ir**2).sum()); L=len(x)+n; y=np.fft.irfft(np.fft.rfft(x,L)*np.fft.rfft(ir,L),L); o=np.zeros(L); o[:len(x)]=x; return o+y*wet
def loud(x):
    y=filt(x,250); k=int(.06*R); return np.sqrt(np.convolve(y**2+.25*x**2,np.ones(k)/k,'same').max())
def save(n,level,layers,wet=0,size=1):
    L=max(int(at*R)+len(x) for x,at in layers); o=np.zeros(L+200)
    for x,at in layers: i=int(at*R); o[i:i+len(x)]+=x
    if wet: o=room(o,wet,size)
    o=filt(o,45); a=np.abs(o); end=np.where(a>a.max()*.006)[0][-1]; on=max(0,np.argmax(a>a.max()*.09)-int(.006*R)); o=o[on:end+1]; o[:60]*=np.linspace(0,1,60); k=min(len(o)//5,int(.02*R)); o[-k:]*=np.linspace(1,0,k); o*=level/loud(o); o=np.where(np.abs(o)>.7,np.sign(o)*(.7+.28*np.tanh((np.abs(o)-.7)/.28)),o)
    sf.write(f'{OUT}/{n}.ogg',o.astype(np.float32),R,format='OGG',subtype='VORBIS'); made.append((n,len(o)/R,np.abs(o).max()))
made=[]; SW,HV,HT,GA=.12,.2,.17,.075
W={}
def arm(k): 
    def d(f): W[k]=f; return f
    return d
def three(k,f):
    for i in range(3): save(f'w_{k}_swing{i+1}',SW,f(i))
@arm('sword')
def _():
    three('sword',lambda i:[whoosh(700+90*i,2900+300*i,.19),S(f'sword.{[2,3,6][i]}',1,.22,.05,1800)])
    save('w_sword_heavy',HV,[whoosh(420,2600,.3),S('sword.9',.85,.4,.02,900),S('sword_clash.9',.8,.14,.13,1500)]); save('w_sword_dash',.16,[whoosh(1300,4200,.16),S('sword.7',1.1,.35,.03,1500)])
    for i in range(2): save(f'w_sword_hit{i+1}',HT,[S(f'r_blade_0{i+1}',.95,.7),S('b_hit_06',1+.1*i,.8),S('b_hit_08',.8,.5)])
    save('w_sword_gather',GA,[S('sword.10',.62,.7,0,700),whoosh(300,900,.5,.4)])
@arm('great')
def _():
    three('great',lambda i:[whoosh(190+20*i,980+130*i,.36,1,0,.6),whoosh(500,1900,.24,.3,.1),S('sword.8',.55,.12,.12,500)])
    save('w_great_heavy',.24,[S('b_rock_breaking_01',.62,1),S('stomp_01',.9,1),S('b_hit_02',.7,.8),S('b_rock_falling_03',.75,.45,.1),S('sword_clash.10',.5,.2)],.12); save('w_great_dash',.17,[whoosh(240,1700,.3),S('sword.5',.6,.25,.06,500)])
    for i in range(2): save(f'w_great_hit{i+1}',.2,[S('sword_clash.%d'%(1+i*8),.52,.4),S('b_hit_02',1.1,1),S('b_wood_hit_02',.8+.1*i,.8),S('b_hit_12',.6,.4)])
    save('w_great_gather',GA,[S('b_metal_falling_01',.5,.5,0,200),whoosh(120,500,.7,.6)])
@arm('spear')
def _():
    three('spear',lambda i:[whoosh(1500+200*i,5200,.12,1,0,.7,.3),S('x_wood_04',.9+.1*i,.45,.0),S('sword.4',1.25,.12,.05,2500)])
    save('w_spear_heavy',HV,[whoosh(500,4600,.46,1,0,.7,.35),S('sword.1',1,.4,.2,1500),S('b_wood_hit_03',.8,.35)]); save('w_spear_dash',.16,[whoosh(900,5600,.2,1,0,.7,.32),S('sword.1',1.3,.25,.06,2000)])
    for i in range(2): save(f'w_spear_hit{i+1}',HT,[S(f'r_blade_0{3-i}',1.25,.6),S('b_hit_08',1.05,.9),S('b_wood_hit_01',1.2,.5)])
    save('w_spear_gather',GA,[S('r_wood_05',.5,.5),S('x_wood_03',.6,.35,.05),whoosh(500,1600,.4,.3)])
@arm('axes')
def _():
    three('axes',lambda i:[whoosh(300+60*i,1050+140*i,.18,1,0,.5,.7),S('b_wood_hit_03',.6+.05*i,.35,.03),S('r_metal_03',.8+.12*i,.12,.03,1500)])
    save('w_axes_heavy',.19,[whoosh(260,1500,.24,1,0,.5,.7),whoosh(420,1900,.16,.5,.05),S('r_metal_02',.75,.2,.04,900)]); save('w_axes_dash',.16,[whoosh(500,2400,.15),whoosh(700,2600,.13,.8,.07)])
    for i in range(2): save(f'w_axes_hit{i+1}',HT,[S('b_wood_breaking_0%d'%(3+i),.75,.55),S('r_blade_01',.7,.6),S('b_wood_hit_03',.9+.12*i,1)])
    save('w_axes_gather',GA,[S('r_metal_02',.7,.6),S('r_metal_01',.65,.4,.16)])
@arm('staff')
def _():
    three('staff',lambda i:[tone(230+25*i,520+50*i,.26,.7,0,(1,.5,.15),.03,14),whoosh(400,1800,.22,.6),S('r_spell_01',1+.07*i,.5)])
    save('w_staff_heavy',HV,[tone(90,310,.6,.8,0,(1,.6,.3),.03,9),S('r_spell_fire_05',.8,.6),S('b_hit_02',.8,.6,.02),whoosh(200,1500,.4,.5)],.1); save('w_staff_dash',.16,[tone(400,170,.24,.7),whoosh(1500,350,.24,.7),S('b_wood_hit_02',1,.6)])
    for i in range(2): save(f'w_staff_hit{i+1}',.16,[S('r_spell_fire_07',1.1+.1*i,.8),S('r_spell_02',.8,.35),S('b_hit_07',1.1,.6)])
    save('w_staff_gather',GA,[tone(110,330,.75,1,0,(1,.5,.25),.02,8,.3),whoosh(300,1200,.7,.35)])
@arm('wand')
def _():
    three('wand',lambda i:[tone([1250,1480,1750][i],[2300,2700,3300][i],.1,.6,0,(1,.25),0,6,.004),S('x_glass_01',1.5+.15*i,.35),whoosh(3000,7000,.09,.3)])
    save('w_wand_heavy',.15,[tone(980,2500,.13,.7,0,(1,.35),0,6,.004),tone(1470,3700,.1,.35,.02,(1,.2),0,6,.004),S('x_glass_05',1.6,.3,.01)]); save('w_wand_dash',.14,[tone(1700,900,.12,.6,0,(1,.3),0,6,.004),tone(2100,1200,.12,.5,.04,(1,.3),0,6,.004),S('x_glass_03',1.5,.3)])
    for i in range(2): save(f'w_wand_hit{i+1}',.13,[S('b_glass_hit_0%d'%(1+i),1.1,.5),S('x_hit_03',1.2,.6),tone(1900,700,.08,.3,0,(1,.4),0,6,.003)])
    save('w_wand_gather',GA,[tone(700,2100,.5,.7,0,(1,.2),.02,17,.2)]+[S('x_glass_04',1.6+.2*k,.2,.1*k) for k in range(5)])
@arm('tome')
def _():
    three('tome',lambda i:[S(['r_book_01','r_book_02','r_book_04'][i],1.15,.8,0,300,0,.42),tone(170+30*i,240+40*i,.4,.3,.05,(1,.5,.35,.2),.01,5,.12)])
    save('w_tome_heavy',.18,[S('r_book_03',1.2,.8,0,300,0,.75),tone(95,190,.8,.5,0,(1,.7,.5,.3),.01,5,.3),S('r_book_02',1.3,.5,.22,400)],.12); save('w_tome_dash',.15,[S('r_book_01',1.5,.8,0,300),tone(260,150,.3,.4,0,(1,.5,.3))])
    for i in range(2): save(f'w_tome_hit{i+1}',.19,[S('r_spell_fire_07',.75+.1*i,.9),S('b_hit_02',.95,.9),S('r_spell_fire_06',1.1,.35,.02,600)],.06)
    save('w_tome_gather',GA,[S('r_book_04',.8,.5,0,300),tone(120,175,.8,.6,0,(1,.7,.5,.3),.01,4,.35)])
@arm('bow')
def _():
    three('bow',lambda i:[string(128+9*i,.3,.9,0,.975),S('b_wood_hit_03',1.3,.45),whoosh(2600,1200,.2,.4,.02,.2,.3)])
    save('w_bow_heavy',HV,[string(86,.5,1,0,.985),S('b_wood_hit_02',1.1,.7),whoosh(3600,900,.42,.7,.02,.15,.28)]); save('w_bow_dash',.15,[string(165,.22,.8,0,.97),string(172,.22,.7,.05,.97),whoosh(3000,1600,.16,.4,.02,.2,.3)])
    for i in range(2): save(f'w_bow_hit{i+1}',.15,[S('r_wood_02',.95+.15*i,.9),S('b_hit_04',.9,.6),S('b_wood_hit_01',1.1,.8)])
    save('w_bow_gather',GA,[S('x_wood_03',.45,.6,0,200),S('r_item_wood_03',.5,.35,.3,200)])
@arm('cross')
def _():
    three('cross',lambda i:[S('b_metal_hit_02',1.05+.06*i,.8),S('x_wood_hit_03',.9,.9),string(74+5*i,.2,.7,0,.96),whoosh(3400,1500,.16,.35,.02,.15,.3)])
    save('w_cross_heavy',.22,[S('b_metal_hit_04',.75,.8),S('x_wood_hit_02',1,1),string(52,.36,.9,0,.975),S('b_metal_falling_02',.9,.18,.12),whoosh(3200,700,.38,.6,.02,.12,.3)]); save('w_cross_dash',.18,[S('b_metal_hit_04',1.1,.8),S('x_wood_hit_03',1.1,.8),string(92,.2,.6,0,.96)])
    for i in range(2): save(f'w_cross_hit{i+1}',.18,[S('r_wood_02',.7+.08*i,1),S('b_hit_02',1.25,1),S('b_wood_breaking_01',1,.5,.02)])
    save('w_cross_gather',GA,[S('r_lock_03',.8,.5),S('r_lock_01',.8,.6,.14),S('r_lock_02',.9,.6,.32),S('x_wood_03',.6,.3)])
@arm('knives')
def _():
    three('knives',lambda i:[whoosh(3200+500*i,7800,.085,1,0,.45,.3),S('sword.2',1.55+.12*i,.3,.01,3000)])
    save('w_knives_heavy',.16,[whoosh(2800+350*k,7500,.09,.8,.03*k,.45,.3) for k in range(5)]+[S('sword.3',1.4,.35,.04,2500),whoosh(500,1600,.22,.4)]); save('w_knives_dash',.14,[whoosh(3000+500*k,8000,.08,.9,.035*k,.45,.3) for k in range(3)]+[S('sword.6',1.6,.25,.02,3000)])
    for i in range(2): save(f'w_knives_hit{i+1}',.14,[S('r_blade_0%d'%(1+i),1.5,.8),S('b_hit_03',1,.6),S('b_hit_08',1.3,.5)])
    save('w_knives_gather',GA,[S('r_metal_03',1.4,.4,.05*k*2) for k in range(3)]+[S('sword.4',1.3,.4,.1,2000)])
@arm('rod')
def _():
    three('rod',lambda i:[bell([660,742,880][i],.5,.6),whoosh(900,2800,.2,.35)])
    save('w_rod_heavy',.17,[bell(440,1.1,.7),bell(660,1,.5,.05),bell(880,.9,.4,.1),whoosh(1200,4000,.6,.3,0,.3)],.15); save('w_rod_dash',.15,[bell(990,.35,.6),bell(1320,.3,.4,.05),whoosh(2200,700,.2,.5)])
    for i in range(2): save(f'w_rod_hit{i+1}',.15,[bell(560+70*i,.35,.5),S('b_hit_07',1.2,.8),S('x_glass_05',1.2,.2)])
    save('w_rod_gather',GA,[tone(330,440,.8,.6,0,(1,.2,.3),.006,5,.4),tone(495,660,.8,.4,0,(1,.2),.006,5.5,.4)])
@arm('bell')
def _():
    three('bell',lambda i:[bell([392,440,494][i],.55,.8),whoosh(350,1300,.24,.6),S('b_metal_hit_03',.9,.2,.02)])
    save('w_bell_heavy',.2,[bell(147,1.7,1),bell(196,1.3,.5,.01),S('b_metal_hit_05',.8,.6),whoosh(200,900,.2,.4)],.15); save('w_bell_dash',.16,[bell(523,.4,.8),bell(588,.35,.5,.06),whoosh(400,1800,.22,.6)])
    for i in range(2): save(f'w_bell_hit{i+1}',.18,[S('b_metal_hit_05',1+.15*i,1),bell(294+40*i,.4,.5),S('b_hit_07',.9,.8)])
    save('w_bell_gather',GA,[bell(147,.8,.3),tone(147,196,.8,.6,0,(1,.4,.2),.004,5,.4)])
@arm('censer')
def _():
    three('censer',lambda i:[S(f'r_chain_0{i+1}',.85,.6,0,500,0,.4),whoosh(280+40*i,1300,.3,.8),S('r_spell_fire_06',.9,.18,.08,900)])
    save('w_censer_heavy',.19,[S('r_chain_03',.75,.5,0,500),S('r_spell_fire_01',.85,.7,.06),whoosh(220,1100,.4,.8),S('b_hit_02',1,.5,.08)],.08); save('w_censer_dash',.16,[S('r_chain_02',1.05,.6,0,600),whoosh(400,1900,.26,.9)])
    for i in range(2): save(f'w_censer_hit{i+1}',.17,[S('x_metal_hit_01',.9+.12*i,.8),S('b_hit_07',1,.7),S('r_spell_fire_07',1.4,.35)])
    save('w_censer_gather',GA,[S('r_chain_01',.7,.4,0,400),S('r_chain_02',.65,.4,.3,400),whoosh(200,700,.6,.6)])
# ---- voices: call (it has seen you), bite (it strikes), hurt, die
V={}
def voice(k,call,bite,hurt,die,wet=0,size=1,lift=1): V[k]=lambda:[save(f'v_{k}_{n}',l*lift,x(),wet,size) for n,l,x in (('call',.15,call),('bite',.15,bite),('hurt',.12,hurt),('die',.16,die))]
voice('ramson',lambda:[S('cute_04',1.25)],lambda:[S('cute_05',1.4,1,0,0,0,0,.3),S('spit_03',1.2,.4,.12)],lambda:[S('hurt_03',1.35)],lambda:[S('cute_02',1.3,1,0,0,0,0,-.45),S('w_slime_12',1.1,.4,.3)])
voice('mossboar',lambda:[S('grunt_05',.75),S('nose',.8,.7,.3),S('snore',.8,.4,.1)],lambda:[S('grunt_04',.7,1,0,0,0,0,.35)],lambda:[S('hurt_02',.62,.8,0,0,3500),S('grunt_03',1,.5)],lambda:[S('hurt_02',.52,.8,0,0,3000,0,-.4),S('die_03',.85,1,.1),S('r_item_stone_01',.6,.3,.45)])
voice('crosscap',lambda:[S('burble_02',.72),S('breath',.7,.3,.1)],lambda:[S('attack_02',.9,.9,0,400),S('w_bubble_02',.8,.6)],lambda:[S('w_slime_16',.9),S('slime_07',.8,.4)],lambda:[S('burble_01',.6,1,0,0,0,0,-.4),S('attack_02',.6,.6,.3,300)])
voice('robberbee',lambda:[wings(170,235,.5),S('bug_02',1.3,.3,.1)],lambda:[wings(200,330,.28),S('bug_12',1.3,.4,.12)],lambda:[wings(260,190,.16),S('bug_05',1.3,.5)],lambda:[wings(230,75,.6,1,0,2600,19),S('bug_08',.9,.4,.45)])
voice('robberqueen',lambda:[wings(98,138,1,1,0,2600,7),wings(147,207,.9,.5,.08),S('monster_17',.8,.5,.15)],lambda:[wings(120,210,.4),S('bug_04',.7,.7,.12),S('alien_02',.8,.4,.1)],lambda:[wings(150,110,.24),S('alien_03',.85,.6)],lambda:[wings(140,38,1.3,1,0,2200,15),S('monster_19',.7,.8,.1,0,0,0,-.3)],.12,1.2,1.15)
voice('owl',lambda:[S('GhostMoan05',3.4,.7,0,200,1800,.3),tone(420,350,.3,.8,.36,(1,.15,.08),.02,9,.05),flutter(11,.4,.3)],lambda:[S('scream_02',1.55,.7,0,700,0,.4),flutter(15,.3,.6)],lambda:[S('scream_02',1.9,.6,0,900,0,.2),flutter(19,.24,.5)],lambda:[S('scream_02',1.35,.8,0,600,0,0,-.35),flutter(17,.6,.6,.2)])
voice('sister',lambda:[S('GhostMoan05',2.1,1,0,150,2600),S('human_03',.8,.25,.1,500)],lambda:[S('human_04',.95,.6,0,400,0,0,.2),whoosh(500,2300,.35,.5)],lambda:[S('human_07',1.05,.7,0,300)],lambda:[S('GhostMoan01',2.3,1,0,150,2600,1,-.3),S('human_03',.7,.4,.05,400,0,0,-.3)],.35,1.6)
voice('crabtree',lambda:[S('b_wood_falling_01',.42,.7),S('troll_01',.6,1,.1),S('b_wood_breaking_03',.4,.6)],lambda:[S('troll_02',.6,.9),S('b_wood_breaking_04',.5,.7,.1),whoosh(170,700,.35,.5)],lambda:[S('b_wood_breaking_03',.55,.8),S('troll_03',.62,.6)],lambda:[S('b_wood_falling_01',.33,.9,.35),S('monster_12',.55,1,0,0,0,0,-.35),S('b_wood_breaking_04',.4,.8,.2),S('b_hit_02',.6,1,1.3)],.15,1.3,1.15)
voice('weedback',lambda:[S('bug_08',.75),S('bug_08',.85,.7,.16),S('w_slime_15',.8,.5)],lambda:[S('bug_12',.7),S('b_wood_hit_03',1.2,.7,.1),S('w_slime_05',.9,.4)],lambda:[S('r_item_wood_02',1.1,.8),S('bug_07',.8,.5)],lambda:[S('bug_02',.6,1,0,0,0,0,-.3),S('b_wood_breaking_03',.8,.6,.25),S('w_slime_09',.8,.6,.2)])
voice('hopper',lambda:[S('bug_03',1.35),S('bug_03',1.5,.7,.15)],lambda:[S('bug_10',1.4),whoosh(900,3000,.14,.5)],lambda:[S('bug_06',1.5)],lambda:[S('bug_09',1.2,1,0,0,0,0,-.4),S('b_wood_breaking_01',1.2,.5,.12)])
voice('blackback',lambda:[S('gull',.8,1,0,300,0,1.2)] if 'gull' in lib else [S('scream_02',1.1,.8,0,700)],lambda:[S('barking_02',1.25,.8,0,400),flutter(9,.3,.7)],lambda:[S('hurt_02',1.15,.8),flutter(13,.2,.4)],lambda:[S('hurt_02',.95,.8,0,0,0,0,-.35),S('barking_02',1,.5,.2),flutter(12,.5,.6,.2)])
voice('glassbell',lambda:[S('x_glass_05',.7,.7),bell(830,.7,.5,.05),S('w_bubble_01',1.2,.4)],lambda:[S('r_spell_02',1.4,.6),bell(1240,.3,.5),S('w_bubble_02',1.4,.4)],lambda:[S('b_glass_hit_02',.9,.7),bell(980,.25,.4)],lambda:[S('b_glass_breaking_04',.85,.7),bell(620,.9,.5),S('w_splash_02',1,.5,.15)],.18,1.2)
voice('wrackman',lambda:[S('w_slime_10',.6,.8),S('monster_12',.7,1,.05,0,1800)],lambda:[S('grunt_08',.65,1,0,0,0,0,0,.2),S('w_splash_12',.8,.5,.1)],lambda:[S('w_slime_13',.65,.9),S('monster_09',.8,.5)],lambda:[S('monster_12',.6,1,0,0,1700,0,-.4),S('w_splash_11',.75,.7,.35),S('w_slime_09',.6,.6,.1)],.08,1.2,1.1)
voice('drownedhand',lambda:[S('burble_01',.7,.8),S('grunt_02',.75,.7)],lambda:[S('grunt_07',1,.8,0,0,0,.5,0,.35),S('b_wood_hit_03',1.4,.5,.2),S('w_bubble_03',1,.4)],lambda:[S('r_item_wood_02',1.35,.8),S('misc_04',.9,.5)],lambda:[S('grunt_02',.65,.7,0,0,0,0,-.3),S('b_wood_falling_02',1.2,.8,.3),S('r_item_wood_01',1.3,.6,.45),S('w_bubble_01',.8,.4,.2)])
voice('weedwife',lambda:[S('human_03',.68,.8,0,200,2600,0,.12),S('burble_02',.9,.5),S('GhostMoan05',1.9,.5,0,200,2200,.7)],lambda:[S('human_04',.75,.8,0,250),S('w_splash_14',.9,.4,.1)],lambda:[S('human_07',.75,.8,0,200),S('w_slime_06',.9,.3)],lambda:[S('human_03',.6,.9,0,200,2400,0,-.35),S('w_splash_11',.9,.6,.4),S('burble_01',.7,.4,.1)],.2,1.3)
voice('wrecker',lambda:[S('human_01',.82,1)],lambda:[S('human_05',.88,1,0,0,0,.36,.15)],lambda:[S('human_06',.95,1,0,0,0,.25)],lambda:[S('human_06',.8,1,0,0,0,0,-.25),S('r_metal_01',.9,.25,.45),S('b_wood_hit_02',.8,.7,.55)])
voice('lodger',lambda:[S('monster_20',.62,1),S('b_wood_falling_01',.55,.5,.1),S('bug_08',.4,.5,.3),S('bug_08',.45,.5,.6)],lambda:[S('bug_12',.4,.9),S('monster_06',.6,.8),S('b_wood_hit_02',.7,.9,.2)],lambda:[S('bug_12',.5,.7),S('b_wood_breaking_04',.8,.7),S('monster_15',.7,.8)],lambda:[S('monster_20',.5,1,0,0,0,0,-.35),S('b_wood_falling_01',.4,.8,.7),S('b_breaking_01',.6,.5,1),S('stomp_01',.8,1,1.2)],.15,1.4,1.2)
voice('basker',lambda:[S('alien_02',1.1,.8,0,900),S('breath',.9,.5)],lambda:[S('monster_18',1.1,.9),S('spit_01',.8,.4,.1)],lambda:[S('monster_10',1.3)],lambda:[S('monster_01',.9,.9,0,300,0,0,-.35),S('breath',.6,.5,.2)])
voice('gilt',lambda:[S('bug_09',1.1,.8),S('x_metal_06',1.2,.35,.05),S('x_metal_06',1.35,.35,.13),S('x_metal_06',1.1,.35,.2)],lambda:[S('bug_05',1.05,.8),S('r_metal_03',1.3,.35,.02)],lambda:[S('b_metal_falling_03',1.2,.5),S('bug_07',1.2,.6)],lambda:[S('bug_09',.8,.8,0,0,0,0,-.4),S('b_metal_falling_02',1.3,.5,.15),S('b_metal_falling_05',1.2,.4,.4)])
voice('oldguard',lambda:[S('grunt_09',.95,.8),S('r_item_wood_01',1.2,.5,.1),S('x_metal_02',.9,.35,.2)],lambda:[S('grunt_06',1.1,1,0,0,0,.35),whoosh(600,2200,.2,.5,.05),S('sword.6',1,.15,.1)],lambda:[S('r_item_wood_02',1.6,.7),S('x_metal_hit_01',1.2,.4),S('misc_10',1.1,.4)],lambda:[S('grunt_06',.8,.8,0,0,0,0,-.3),S('b_wood_falling_01',1.5,.7,.25),S('b_metal_falling_01',1.1,.5,.4)],.2,1.4)
voice('sentinel',lambda:[S('b_rock_falling_01',.55,.7),S('roar_04',.6,1,.1,0,1500)],lambda:[S('grunt_08',.6,.9,0,0,1800,0,0,.2),S('b_metal_hit_03',.7,.6,.1),whoosh(200,1000,.3,.5)],lambda:[S('b_rock_hit_01',.7,.6),S('x_metal_hit_01',.7,.8),S('b_rock_falling_08',.8,.4)],lambda:[S('roar_04',.5,.8,0,0,1400,0,-.35),S('b_rock_breaking_02',.6,.9,.2),S('b_metal_falling_01',.7,.6,.7),S('stomp_01',.8,1,.95)],.15,1.3,1.1)
voice('reader',lambda:[S('breath_02',.7,.7),S('human_02',.85,.35,.05,900),S('r_book_04',1.2,.5,.1,500)],lambda:[S('human_08',.95,.5,0,700),S('r_spell_01',1.1,.7)],lambda:[S('cough_01',1.05,.8),S('breath',1.1,.3)],lambda:[S('cough_03',.85,.8,0,0,0,0,-.2),S('r_book_02',.9,.6,.3,400),S('b_rock_falling_09',.8,.4,.55)],.25,1.4)
voice('gloom',lambda:[S('GhostMoan02',1.7,1,0,60,1500,1),tone(95,70,1,.6,0,(1,.7,.4),.03,5,.3)],lambda:[S('GhostMoan05',1.5,1,0,60,1800,.6,.4),whoosh(1200,220,.4,.6)],lambda:[S('GhostMoan05',2.6,.9,0,100,2000,.3),whoosh(900,300,.2,.5)],lambda:[S('GhostMoan01',1.5,1,0,60,1500,1.3,-.5),whoosh(1600,120,1,.7)],.35,1.8)
voice('nightclaw',lambda:[S('alien_12',.95,.8),S('bug_13',.85,.6,.12),S('bug_13',.95,.6,.24)],lambda:[S('alien_01',1,.8,0,400,0,.3),S('r_metal_03',.8,.3,.08)],lambda:[S('bug_11',1,.9),S('r_item_wood_02',1.2,.4)],lambda:[S('alien_08',.8,.9,0,0,0,0,-.35),S('bug_13',.6,.5,.35),S('b_breaking_03',.9,.4,.4)])
voice('porter',lambda:[S('roar_05',.6,1),S('r_metal_02',.55,.35,.1),S('monster_08',.6,.5,.2)],lambda:[S('grunt_01',.7,1,0,0,0,.6,.2),S('x_metal_02',.6,.3,.15),whoosh(180,900,.35,.5)],lambda:[S('grunt_03',.65,1),S('b_metal_hit_03',.8,.3)],lambda:[S('roar_05',.48,1,0,0,0,0,-.3),S('b_metal_falling_01',.65,.6,1),S('stomp_01',.7,1,1.3)],.35,1.8,1.2)
voice('shuck',lambda:[S('barking_01',.62),S('barking_01',.58,.9,.36),S('roar_03',.6,.3)],lambda:[S('barking_02',.6,.9),S('roar_03',.85,.5,.05)],lambda:[S('hurt_03',.8,.8,0,0,0,0,.25)],lambda:[S('hurt_03',.7,.8,0,0,0,0,-.3),S('howl',.7,.8,.2,0,0,0,-.35)])
voice('boar',lambda:[S('grunt_01',.8,.9),S('nose',.95,.8,.15),S('nose',.85,.7,.42)],lambda:[S('v2_3',.7,1),S('grunt_03',.8,.6)],lambda:[S('misc_17',.62,.7,0,0,3200),S('grunt_05',.9,.6)],lambda:[S('misc_17',.5,.8,0,0,2800,0,-.4),S('grunt_01',.62,1,.15),S('b_hit_02',.8,.8,.6)],0,1,1.1)
voice('howler',lambda:[S('howl',.78,1,0,0,0,0,.25),S('howl',.58,.7,.35,0,0,0,-.2)],lambda:[S('monster_11',.8,.8),S('barking_01',.85,.8,.05),flutter(8,.35,.5)],lambda:[S('hurt_05',.9,.9)],lambda:[S('howl',.62,1,0,0,0,0,-.4),flutter(10,.7,.5,.2),S('b_hit_07',.7,.8,.8)],.25,1.7)
voice('reaper',lambda:[S('GhostMoan05',1.75,1,0,80,2000,.9),S('sword.10',.6,.25,.2,900)],lambda:[whoosh(260,2100,.34,.9),S('sword.7',.75,.35,.08,900),S('monster_16',.8,.4)],lambda:[S('monster_05',.8,.7),S('GhostMoan05',2.9,.6,0,150,2400,.25)],lambda:[S('GhostMoan04',1.9,1,0,80,2000,1.1,-.4),S('sword_clash.10',.6,.25,.7)],.35,1.7)
voice('drownwreck',lambda:[S('human_06',.7,.9,0,0,1900),S('w_bubble_01',.8,.6,.1)],lambda:[S('human_05',.7,1,0,0,2000,.5),S('w_splash_10',.8,.5,.15)],lambda:[S('human_01',.72,.9,0,0,1900,.3),S('w_bubble_02',.9,.5)],lambda:[S('human_06',.6,1,0,0,1700,0,-.3),S('w_bubble_01',.65,.8,.35),S('w_splash_04',.8,.7,.5)],.2,1.3)
voice('candlemoth',lambda:[flutter(24,.5,1,0,1300),S('misc_15',2,.3,.1)],lambda:[flutter(32,.28,1,0,1700),S('bug_10',1.7,.4,.08)],lambda:[flutter(38,.14,.8,0,2000),S('misc_12',1.9,.4)],lambda:[flutter(20,.6,1,0,900),S('misc_12',1.6,.4,.05,0,0,0,-.5),S('b_misc_06',1.2,.25,.3)])
voice('douter',lambda:[S('roar_06',.42,1),S('barking_01',.4,.8,.1),S('x_thunder_01',1.3,.4,0,0,0,1.3)],lambda:[S('roar_05',.7,1,0,0,0,.7),S('barking_01',.45,.9,.05)],lambda:[S('monster_08',.6,.9),S('hurt_04',.6,.6)],lambda:[S('monster_20',.42,1,0,0,0,0,-.35),S('howl',.42,.8,.5,0,0,0,-.3),S('r_spell_fire_01',.5,.6,1.1)],.35,1.9,1.25)
# ---- the older monsters, land by land
voice('goblin',lambda:[S('cute_08',.8,.8),S('misc_05',1.35,.6,.12)],lambda:[S('attack_03',1.3,1),S('troll_03',1.5,.4)],lambda:[S('hurt_01',1.15,.9)],lambda:[S('die_01',1.15,1,0,0,0,0,-.3),S('hurt_04',1,.4,.12)])
voice('shaman',lambda:[S('weird_05',1.05,.9),S('r_item_wood_01',1.7,.4,.1),S('r_item_wood_01',1.9,.4,.2)],lambda:[S('human_08',1.45,.6,0,300),S('r_spell_01',1.2,.6)],lambda:[S('hurt_04',1.3,.9)],lambda:[S('weird_01',.95,1,0,0,0,0,-.45),S('r_item_wood_01',1.5,.5,.3)])
voice('twinblade',lambda:[S('misc_09',1.4,.8),S('sword.4',1.5,.2,.1,2500)],lambda:[S('attack_02',1.45,.9),S('sword.2',1.4,.3,.03,2500),S('sword.3',1.5,.3,.11,2500)],lambda:[S('grunt_09',1.75,.9)],lambda:[S('die_03',1.35,1,0,0,0,0,-.35),S('r_metal_02',1.2,.3,.35)])
voice('warlord',lambda:[S('roar_02',.62,1),S('grunt_01',.6,.6,.1)],lambda:[S('grunt_07',.7,1,0,0,0,.65,.2),whoosh(170,900,.35,.5)],lambda:[S('grunt_03',.72,1),S('b_hit_02',.9,.3)],lambda:[S('roar_05',.55,1,0,0,0,0,-.35),S('stomp_01',.75,1,1.05),S('b_wood_falling_01',.8,.5,1.1)],.15,1.3,1.2)
voice('brigand',lambda:[S('human_02',.92,1)],lambda:[S('human_01',1,1,0,0,0,.34,.15),whoosh(700,2400,.18,.3,.05)],lambda:[S('human_07',.92,.9,0,0,0,.25)],lambda:[S('human_02',.85,1,0,0,0,0,-.3),S('r_metal_02',.9,.25,.4),S('b_hit_07',.8,.6,.5)])
voice('robber',lambda:[S('human_08',.95,.9,0,0,2600)],lambda:[S('human_04',.88,.9,0,0,2800,.32,.15),S('sword.4',1.2,.2,.05,2000)],lambda:[S('human_05',1.05,.8,0,0,2800,.22)],lambda:[S('human_08',.82,1,0,0,2400,0,-.3),S('b_hit_07',.85,.6,.5)])
voice('corsair',lambda:[S('human_05',.8,1),S('r_metal_01',1.1,.2,.2)],lambda:[S('human_07',.82,1,0,0,0,.36,.2),S('sword.5',1,.3,.06,1200)],lambda:[S('human_02',1.05,.9,0,0,0,.22)],lambda:[S('human_01',.78,1,0,0,0,0,-.3),S('w_splash_12',1,.4,.45),S('r_metal_02',.85,.25,.4)])
voice('knight',lambda:[S('human_06',.72,.8,0,150,1900),S('b_metal_hit_03',.8,.3,.15)],lambda:[S('human_01',.72,.9,0,150,2000,.36),S('x_metal_02',.8,.3,.08),whoosh(350,1600,.26,.5)],lambda:[S('x_metal_hit_01',.9,.8),S('human_07',.72,.5,0,150,1900,.25)],lambda:[S('human_02',.68,.9,0,150,1800,0,-.3),S('b_metal_falling_01',.85,.8,.4),S('b_metal_falling_03',.8,.5,.7)],.1,1.2)
voice('rusk',lambda:[S('grunt_02',.62,1),S('human_03',.6,.6,.05)],lambda:[S('human_05',.62,1,0,0,0,.6,.2),S('grunt_08',.75,.6),whoosh(200,1000,.32,.5)],lambda:[S('human_06',.66,1,0,0,0,.32),S('x_metal_hit_01',.75,.3)],lambda:[S('human_04',.55,1,0,0,0,0,-.3),S('grunt_02',.52,.7,.1),S('b_metal_falling_01',.7,.6,.8),S('stomp_01',.8,1,1)],.15,1.3,1.2)
voice('bat',lambda:[S('cute_07',2,.7,0,900),flutter(16,.3,.8,.05,1200)],lambda:[S('alien_06',2,.7,0,900),flutter(22,.2,.6,0,1400)],lambda:[S('misc_03',2.2,.8,0,900)],lambda:[S('cute_08',1.8,.8,0,700,0,0,-.4),flutter(14,.4,.7,.1,1000)])
voice('bilgerat',lambda:[S('misc_16',1.7,.9)],lambda:[S('misc_12',1.75,.9),S('w_splash_14',1.4,.25)],lambda:[S('misc_03',1.6,1)],lambda:[S('misc_16',1.35,.9,0,0,0,0,-.4),S('w_bubble_01',1.3,.4,.15)])
voice('wharfrat',lambda:[S('misc_18',1.4,.9),S('nose',1.6,.4,.15)],lambda:[S('misc_14',1.4,1)],lambda:[S('misc_07',1.35,1)],lambda:[S('misc_18',1.1,1,0,0,0,0,-.4),S('b_hit_07',1.2,.4,.25)])
voice('ratarcher',lambda:[S('misc_02',1.5,.9),S('x_wood_03',.9,.25,.1)],lambda:[S('misc_20',1.5,.8),string(150,.2,.4,.02,.97)],lambda:[S('misc_19',1.5,1)],lambda:[S('misc_02',1.2,1,0,0,0,0,-.4),S('r_item_wood_03',1.1,.5,.25)])
voice('thief',lambda:[S('cute_10',1.45,.8),S('nose',1.4,.5,.2)],lambda:[S('misc_21',1.45,1),whoosh(1800,5200,.11,.4)],lambda:[S('misc_22',1.55,.9)],lambda:[S('cute_10',1.15,.9,0,0,0,0,-.4),S('b_metal_falling_05',1.4,.4,.2)])
voice('slime',lambda:[S('w_slime_10',1.2,.9),S('w_bubble_02',1.3,.4,.1)],lambda:[S('slime_03',1.05,1),S('w_slime_05',1.2,.5,.05)],lambda:[S('slime_07',1.15,1)],lambda:[S('slime_05',.9,1,0,0,0,0,-.3),S('w_slime_15',1,.6,.12)])
voice('mushroom',lambda:[S('cute_06',.8,.8),S('slime_01',.7,.4)],lambda:[S('attack_02',1.2,.6,0,500),S('slime_02',.8,.8)],lambda:[S('slime_04',1.05,.9)],lambda:[S('cute_06',.62,.8,0,0,0,0,-.4),S('attack_02',.75,.8,.2,300)])
voice('sporeling',lambda:[S('cute_09',1.15,.8),S('breath',1.3,.3)],lambda:[S('spit_02',1.15,.8),S('attack_02',1.4,.5,.05,500)],lambda:[S('cute_07',1.15,.9)],lambda:[S('cute_09',.85,.8,0,0,0,0,-.45),S('attack_02',1,.7,.2,400)])
voice('sprout',lambda:[S('cute_01',1.3,.8),S('r_book_02',1.7,.3,.05,900,0,.25)],lambda:[S('cute_07',1.5,.7),whoosh(1200,3600,.14,.6)],lambda:[S('cute_08',1.5,.8)],lambda:[S('cute_01',1,.8,0,0,0,0,-.45),S('r_book_01',1.6,.5,.12,700,0,.35)])
voice('puff',lambda:[S('cute_08',2,.8,0,500)],lambda:[S('cute_07',2.1,.7,0,500),S('spit_03',1.6,.4)],lambda:[S('ooh',2,.9)],lambda:[S('cute_08',1.6,.8,0,400,0,0,-.4),S('breath',1.6,.6,.1)])
voice('bogling',lambda:[S('burble_01',1.2,.9),S('cute_10',.75,.4,.1)],lambda:[S('spit_01',.95,.9),S('w_slime_12',1,.5)],lambda:[S('slime_08',1.05,.8)],lambda:[S('burp_01',.95,.9,0,0,0,0,-.3),S('w_bubble_01',1,.7,.2)])
voice('leech',lambda:[S('w_slime_06',.8,.9),S('snore',1.4,.3)],lambda:[S('eat_02',.95,1),S('w_slime_16',1.1,.5)],lambda:[S('slime_06',1.3,.9)],lambda:[S('w_slime_13',.8,1,0,0,0,0,-.35),S('spit_01',.7,.5,.1)])
voice('octo',lambda:[S('burble_02',1.15,.9),S('w_bubble_03',1.1,.5,.15)],lambda:[S('spit_02',.9,.9),S('w_splash_12',1.3,.4,.05)],lambda:[S('slime_02',1.2,.9)],lambda:[S('burble_02',.8,.9,0,0,0,0,-.4),S('w_slime_10',.8,.6,.2)])
voice('squid',lambda:[S('burble_01',.62,.9),S('b_metal_hit_03',.6,.3,.1)],lambda:[S('spit_02',.65,.9),S('x_metal_02',.7,.3,.05),S('w_splash_11',.9,.4,.05)],lambda:[S('b_metal_hit_05',.8,.6),S('slime_04',.8,.7)],lambda:[S('burble_01',.5,1,0,0,0,0,-.35),S('b_metal_falling_01',.7,.5,.5),S('w_splash_04',.85,.6,.4)],.12,1.2)
voice('starfish',lambda:[bell(1180,.35,.4),S('w_slime_15',1.4,.6)],lambda:[S('b_metal_hit_02',1.3,.6),S('w_splash_14',1.3,.4)],lambda:[S('b_metal_hit_03',1.5,.7)],lambda:[S('b_metal_falling_03',1.35,.7),S('w_slime_09',1.1,.6,.1)])
voice('spider',lambda:[S('bug_01',1.2,.8),S('bug_01',1.4,.7,.09),S('bug_01',1.3,.7,.18),S('breath',1.5,.3)],lambda:[S('bug_04',1.15,1)],lambda:[S('bug_07',1.35,.9)],lambda:[S('bug_04',.8,1,0,0,0,0,-.4),S('r_item_wood_02',1.6,.4,.25)])
voice('wasp',lambda:[wings(210,300,.45)],lambda:[wings(240,430,.22),S('bug_10',1.8,.5,.1)],lambda:[wings(330,230,.13),S('bug_06',1.8,.4)],lambda:[wings(280,85,.5,1,0,3200,21),S('bug_11',1.3,.4,.38)])
voice('scorpion',lambda:[S('bug_13',1.15,.9),S('bug_13',1.3,.8,.13),S('x_stones_01' if 'x_stones_01' in lib else 'r_stones_04',1.6,.3)],lambda:[S('bug_05',.9,.8),whoosh(900,3400,.14,.6,.02)],lambda:[S('bug_11',1.2,1)],lambda:[S('bug_03',.85,1,0,0,0,0,-.35),S('r_item_wood_02',1.3,.5,.2)])
voice('lobster',lambda:[S('bug_08',1.1,.8),S('b_metal_hit_03',1.2,.25,.1)],lambda:[S('bug_12',1,.9),S('b_wood_hit_03',1.5,.7,.05)],lambda:[S('r_item_wood_01',1.4,.7),S('b_metal_hit_03',1.3,.35)],lambda:[S('bug_02',.85,.9,0,0,0,0,-.3),S('b_metal_falling_03',1.1,.4,.25),S('w_splash_12',1.1,.4,.2)])
voice('trilobite',lambda:[S('r_stones_04',1.1,.8),S('bug_12',1.4,.5,.08)],lambda:[S('bug_10',1.05,.8),S('b_rock_hit_01',1.5,.6)],lambda:[S('b_rock_hit_01',1.7,.8)],lambda:[S('bug_09',1,.7,0,0,0,0,-.4),S('b_rock_falling_08',1.2,.8,.12)])
voice('shade',lambda:[S('GhostMoan05',2.35,1,0,180,2400,.7)],lambda:[S('GhostMoan05',2.7,.7,0,250,3000,.3,.4),whoosh(600,2600,.25,.6)],lambda:[S('GhostMoan05',3.1,.9,0,250,3000,.22)],lambda:[S('GhostMoan02',2.5,1,0,180,2400,.9,-.45)],.3,1.5)
voice('skeleton',lambda:[S('r_item_wood_01',1.5,.8),S('r_item_wood_02',1.7,.7,.1),S('b_wood_hit_03',1.8,.6,.2)],lambda:[S('misc_10',.95,.6),S('r_item_wood_02',1.4,.7,.04),whoosh(700,2600,.18,.4)],lambda:[S('b_wood_hit_01',1.6,.9),S('r_item_wood_01',1.8,.5,.05)],lambda:[S('b_wood_falling_02',1.45,1),S('r_item_wood_01',1.3,.7,.15),S('r_item_wood_02',1.2,.7,.32)],.15,1.2)
voice('eye',lambda:[tone(330,520,.35,.7,0,(1,.5,.3),.05,13),S('slime_01',1.2,.4)],lambda:[tone(700,280,.26,.7,0,(1,.5,.3),.04,17),S('r_spell_02',1.3,.5)],lambda:[S('slime_07',1.4,.8),tone(620,400,.12,.4,0,(1,.4),.05,19)],lambda:[tone(500,110,.5,.7,0,(1,.5,.3),.07,14),S('slime_05',1.15,.8,.2)],.15,1.2)
voice('cultist',lambda:[S('human_03',.95,.6,0,250,2400),S('human_03',.8,.5,.07,250,2000)],lambda:[S('human_08',1.05,.7,0,300,0,.36),S('r_spell_01',.85,.6)],lambda:[S('human_07',1.12,.8,0,200,2800,.24)],lambda:[S('human_04',.8,.8,0,200,2400,0,-.3),S('r_book_01',.9,.5,.35,300)],.25,1.4)
voice('jack',lambda:[S('ooh',.8,.7),S('misc_15',1,.6,.18),S('misc_15',.9,.6,.32)],lambda:[S('monster_05',1.25,.8),S('r_spell_fire_06',1.2,.5,.03,500)],lambda:[S('b_wood_hit_02',1.5,.6),S('misc_12',1,.6)],lambda:[S('monster_05',.85,.8,0,0,0,0,-.35),S('b_wood_breaking_03',1.1,.6,.2),S('r_spell_fire_07',1,.4,.25)],.15,1.2)
voice('drowned',lambda:[S('GhostMoan05',1.6,.8,0,90,1600,.9),S('w_bubble_01',.6,.8,.1)],lambda:[S('monster_12',.62,.9,0,0,1700),S('w_splash_10',.75,.7,.1)],lambda:[S('monster_09',.65,.9,0,0,1800),S('w_slime_13',.7,.5)],lambda:[S('GhostMoan04',1.5,.9,0,80,1600,1.2,-.4),S('w_splash_04',.65,.9,.6),S('w_bubble_01',.5,.7,.3)],.3,1.6,1.15)
voice('imp',lambda:[S('misc_13',1.5,.9),S('misc_15',1.5,.5,.25)],lambda:[S('alien_05',1.35,.8),S('r_spell_fire_07',1.4,.4)],lambda:[S('alien_11',1.45,.9)],lambda:[S('alien_04',1.25,.9,0,0,0,0,-.45),S('r_spell_fire_06',1.3,.4,.2,500)])
voice('witch',lambda:[S('human_08',1.35,.6,0,350),S('scream_01',1.05,.4,.05,500,0,.6)],lambda:[S('human_04',1.4,.7,0,350,0,.4,.25),S('r_spell_fire_05',1,.7)],lambda:[S('human_07',1.45,.8,0,350)],lambda:[S('scream_01',.95,.9,0,300,0,0,-.35),S('r_spell_fire_01',.8,.5,.4),S('GhostMoan05',2,.4,.4,200,2600,.9)],.3,1.6,1.15)
voice('wisp',lambda:[tone(880,1320,.4,.6,0,(1,.15),.02,7,.08),tone(1320,1760,.35,.35,.1,(1,.1),.02,8,.08)],lambda:[tone(1100,2000,.18,.7,0,(1,.2),.03,15),S('r_spell_02',1.6,.4)],lambda:[tone(1700,1200,.12,.8,0,(1,.2),.03,18)],lambda:[tone(1300,330,.6,.7,0,(1,.15),.03,9),S('r_spell_fire_07',1.6,.3,.35)],.25,1.4)
voice('bogman',lambda:[S('grunt_05',.68,.8,0,0,2000),S('w_slime_10',.7,.7)],lambda:[S('grunt_09',.7,.9,0,0,2200,0,.2),S('w_slime_12',.75,.6,.05)],lambda:[S('w_slime_16',.75,.8),S('grunt_04',.7,.6,0,0,2000)],lambda:[S('grunt_05',.55,.9,0,0,1800,0,-.3),S('w_slime_09',.65,.8,.2),S('w_bubble_01',.7,.5,.4)],.08,1.2)
voice('gorgon',lambda:[S('breath_02',.95,.7,0,700),S('spit_01',1.2,.4,.12,900),S('human_03',1.35,.3,.05,400)],lambda:[S('human_08',1.3,.5,0,400,0,.35),S('spit_02',1.35,.7,.03,700)],lambda:[S('human_07',1.3,.7,0,300,0,.25),S('breath',1.3,.3)],lambda:[S('scream_01',1.15,.8,0,400,0,0,-.35),S('spit_01',.8,.5,.35,600)],.2,1.3)
voice('hood',lambda:[S('human_02',.7,.7,0,200,1500),S('breath_02',.6,.5,.1)],lambda:[S('r_spell_fire_05',1.1,.8),S('human_05',.75,.5,0,200,1600,.3)],lambda:[S('human_06',.78,.8,0,200,1700,.25)],lambda:[S('human_02',.6,.9,0,150,1500,0,-.3),S('r_spell_fire_06',.8,.5,.3,300)],.3,1.6)
voice('golem',lambda:[S('b_rock_falling_01',.5,.9),S('monster_19',.48,.7,.05,0,1200)],lambda:[S('b_rock_hit_01',.5,.9),S('stomp_01',.75,1,.04),S('b_rock_falling_03',.8,.4,.1)],lambda:[S('b_rock_hit_01',.75,1),S('b_rock_falling_08',.9,.4,.04)],lambda:[S('b_rock_breaking_01',.5,1),S('b_rock_falling_01',.6,.8,.35),S('b_rock_breaking_02',.55,.8,.7),S('stomp_01',.65,1,.9)],.2,1.4,1.15)
voice('icegolem',lambda:[S('b_rock_falling_01',.75,.7),S('b_glass_hit_01',.55,.5,.08),S('monster_17',.6,.5,0,0,1600)],lambda:[S('b_rock_hit_01',.7,.8),S('b_glass_breaking_04',.7,.5,.03),S('stomp_01',.9,.8)],lambda:[S('b_glass_hit_02',.65,.8),S('b_rock_hit_01',1,.6)],lambda:[S('b_glass_breaking_04',.55,.9),S('b_rock_breaking_02',.75,.8,.15),S('b_glass_hit_01',.7,.6,.6),S('stomp_01',.8,.8,.55)],.25,1.5,1.1)
voice('idol',lambda:[tone(82,98,.7,.9,0,(1,.8,.5,.4),.01,5,.12),S('b_rock_falling_08',.7,.5)],lambda:[S('b_rock_hit_01',.65,.9),tone(150,75,.35,.6,0,(1,.7,.5),.01,6)],lambda:[S('b_rock_hit_01',.95,.9),tone(120,95,.18,.4,0,(1,.6,.4))],lambda:[tone(110,42,1,.8,0,(1,.8,.5,.4),.02,5),S('b_rock_breaking_01',.7,.9,.35),S('b_rock_falling_01',.8,.6,.7)],.3,1.5)
voice('horror',lambda:[S('monster_04',.68,1),S('GhostMoan05',1.5,.4,.1,60,1500,.7)],lambda:[S('monster_07',.7,1),S('attack_04',.9,.5)],lambda:[S('monster_03',.72,1)],lambda:[S('monster_04',.52,1,0,0,0,0,-.35),S('scream_02',.7,.3,.1,300),S('stomp_01',.8,.6,.95)],.3,1.6,1.1)
voice('kraken',lambda:[S('monster_19',.5,1),S('w_bubble_01',.45,.8,.1)],lambda:[S('monster_16',.58,1),S('w_splash_04',.65,.9,.1),whoosh(160,900,.35,.5)],lambda:[S('monster_13',.6,1),S('w_slime_09',.6,.5)],lambda:[S('monster_19',.4,1,0,0,0,0,-.35),S('w_splash_04',.5,1,.8),S('w_bubble_01',.4,.8,.5),S('w_splash_10',.6,.8,1.3)],.3,1.7,1.25)
voice('mirelord',lambda:[S('burp_02',.5,1),S('monster_20',.52,.7,.05),S('w_slime_10',.5,.6,.1)],lambda:[S('troll_01',.55,1),S('w_slime_12',.55,.8,.1),S('w_splash_11',.7,.6,.15)],lambda:[S('troll_02',.58,1),S('w_slime_16',.6,.6)],lambda:[S('monster_20',.42,1,0,0,0,0,-.35),S('burble_01',.42,.8,.4),S('w_splash_04',.6,.9,1.1)],.2,1.5,1.2)
voice('mudling',lambda:[S('troll_03',.85,.8),S('w_slime_15',.8,.6,.05)],lambda:[S('troll_02',.95,.9),S('w_slime_05',.8,.6,.05)],lambda:[S('w_slime_16',.9,.9),S('troll_03',1.05,.4)],lambda:[S('troll_01',.85,.9,0,0,0,0,-.35),S('w_slime_09',.8,.9,.2)])
voice('stump',lambda:[S('b_wood_breaking_03',.7,.6),S('misc_11',.8,.7)],lambda:[S('b_wood_hit_02',.9,1),S('misc_01',.75,.5)],lambda:[S('b_wood_hit_03',1,1),S('b_wood_breaking_04',1,.35)],lambda:[S('b_wood_breaking_04',.7,1),S('b_wood_falling_01',.9,.7,.12),S('misc_11',.6,.5,0,0,0,0,-.35)])
voice('troll',lambda:[S('troll_01',.6,1),S('r_creature_roar_02',.65,.5,.05)],lambda:[S('troll_02',.68,1),S('grunt_06',.7,.6),whoosh(190,1000,.32,.4)],lambda:[S('troll_03',.7,1)],lambda:[S('troll_01',.48,1,0,0,0,0,-.35),S('r_creature_die_01',.6,.6,.2),S('stomp_01',.75,1,.95)],.12,1.3,1.1)
voice('turtle',lambda:[S('snore_02',.75,.9),S('b_rock_falling_08',.9,.3,.15)],lambda:[S('eat_01',.7,1),S('b_wood_hit_03',.9,.6,.08)],lambda:[S('b_rock_hit_01',1.2,.6),S('b_wood_hit_02',1.1,.6)],lambda:[S('snore_02',.6,1,0,0,0,0,-.35),S('b_wood_hit_02',.7,.8,.6),S('w_splash_12',.9,.4,.6)])
voice('angler',lambda:[S('monster_06',.8,.9),S('w_bubble_02',.8,.6,.12)],lambda:[S('eat_04',.65,.9),S('monster_02',.85,.7),S('w_splash_12',.9,.4)],lambda:[S('monster_05',1,.8),S('w_slime_06',.9,.4)],lambda:[S('monster_06',.6,1,0,0,0,0,-.4),S('w_splash_11',.8,.7,.45)],.08)
voice('cockatrice',lambda:[S('alien_10',1.25,.7,0,400),S('cute_03',1.3,.7,.1)],lambda:[S('alien_09',1.35,.8,0,400),flutter(12,.25,.5)],lambda:[S('alien_12',1.5,.9),flutter(16,.18,.4)],lambda:[S('alien_08',1.2,.9,0,300,0,0,-.4),flutter(13,.5,.6,.15)])
voice('crow',lambda:[S('r_creature_monster_03',1.35,.8,0,500),S('r_creature_monster_03',1.25,.7,.34,500),flutter(8,.4,.5,.1)],lambda:[S('alien_03',1.1,.7,0,400),flutter(9,.35,.8,0,700)],lambda:[S('r_creature_monster_03',1.6,.9,0,600,0,.25)],lambda:[S('r_creature_monster_03',1,1,0,350,0,0,-.4),flutter(10,.7,.7,.25,700)],.2,1.5,1.1)
voice('demon',lambda:[S('roar_06',.48,1),S('monster.11',.6,.6,.1),S('r_spell_fire_01',.5,.4,.2)],lambda:[S('roar_04',.55,1,0,0,0,.9),S('r_spell_fire_05',.6,.6,.08)],lambda:[S('monster.13',.6,1),S('b_hit_02',.7,.4)],lambda:[S('roar_06',.36,1,0,0,0,0,-.3),S('monster.11',.45,.8,.4),S('r_spell_fire_01',.45,.8,1.3),S('stomp_01',.6,1,1.7)],.35,2,1.3)
voice('dragon',lambda:[S('monster.9',.52,1),S('roar_05',.45,.8,.1)],lambda:[S('monster.2',.6,1),S('r_spell_fire_05',.55,.6,.12),S('roar_01',.6,.6)],lambda:[S('monster.12',.58,1),S('grunt_03',.5,.4)],lambda:[S('monster.9',.38,1,0,0,0,0,-.3),S('roar_05',.35,.8,.6),S('stomp_01',.55,1,2),S('b_rock_falling_01',.5,.6,2.1)],.35,2,1.3)
voice('drake',lambda:[S('monster.4',.95,1),S('breath',.8,.4,.2)],lambda:[S('monster.7',.95,1),S('attack_02',.8,.4,.1)],lambda:[S('monster.14',1.05,.9)],lambda:[S('monster.4',.7,1,0,0,0,0,-.35),S('stomp_01',1,.7,.65)],.12,1.3)
voice('eel',lambda:[S('w_bubble_03',.9,.7),tone(120,190,.3,.5,.05,(1,.8,.7,.6),.12,31)],lambda:[tone(260,120,.22,.6,0,(1,.9,.8,.7),.15,37),S('w_splash_12',1.2,.7)],lambda:[S('w_slime_06',1.2,.9),tone(240,170,.1,.3,0,(1,.8,.7),.15,37)],lambda:[S('spit_01',.8,.7,0,0,0,0,-.3),tone(210,60,.45,.5,.05,(1,.8,.7,.6),.15,29),S('w_splash_11',1.1,.6,.3)])
voice('gharial',lambda:[S('r_item_wood_02',.9,.7),S('monster_14',.8,.8,.05)],lambda:[S('b_wood_hit_01',1.1,1),S('b_wood_hit_01',1.25,.6,.09),S('monster_02',.9,.5)],lambda:[S('r_item_wood_01',1.05,.9),S('monster_11',1,.4)],lambda:[S('monster_14',.62,.8,0,0,0,0,-.35),S('b_wood_falling_02',1.05,.9,.2)])
voice('harpy',lambda:[S('scream_02',1.6,.8,0,500,0,.45),flutter(9,.4,.5)],lambda:[S('human_04',1.7,.5,0,500),S('alien_01',1.35,.6,0,500),flutter(12,.25,.6)],lambda:[S('human_07',1.75,.8,0,500,0,.22),flutter(15,.18,.4)],lambda:[S('scream_01',1.4,.8,0,500,0,0,-.35),flutter(11,.6,.6,.2)],.12,1.3)
voice('hedgewolf',lambda:[S('barking_01',1.05,.8),S('roar_03',1.15,.6,.1)],lambda:[S('barking_02',1,.9),S('r_book_02',1.5,.25,0,700,0,.2)],lambda:[S('hurt_05',1.35,.9)],lambda:[S('howl',1.15,.8,0,0,0,0,-.35),S('r_book_01',1.2,.5,.25,500,0,.35)])
voice('naga',lambda:[S('spit_01',.7,.7,0,500),S('human_06',.95,.4,.05,200,2400)],lambda:[S('attack_03',.85,.8),S('spit_02',.95,.6,.04,600)],lambda:[S('hurt_02',.95,.8),S('breath',1.1,.4)],lambda:[S('die_02',.8,1,0,0,0,0,-.3),S('spit_01',.6,.6,.3,400)],.08)
voice('pterosaur',lambda:[S('alien_04',1.05,.8,0,500),flutter(6,.5,.5,.1,700)],lambda:[S('alien_07',1.15,.9,0,400),whoosh(500,2200,.28,.6)],lambda:[S('alien_02',1.4,.8,0,400),S('r_item_wood_01',1.6,.3)],lambda:[S('alien_04',.8,.9,0,300,0,0,-.4),S('b_wood_falling_02',1.3,.7,.35)],.12,1.3)
voice('reddrake',lambda:[S('monster.5',.6,1),S('roar_04',.6,.6,.05),S('r_spell_fire_01',.7,.3,.2)],lambda:[S('monster.6',.65,1),S('r_spell_fire_05',.75,.7,.08)],lambda:[S('monster.12',.75,1)],lambda:[S('monster.8',.52,1,0,0,0,0,-.35),S('r_spell_fire_01',.6,.5,.7),S('stomp_01',.65,1,1.5)],.25,1.7,1.2)
voice('serpent',lambda:[S('breath_02',.7,.8,0,500),S('monster_16',.8,.6,.05)],lambda:[S('monster_14',.75,.9),S('spit_02',.75,.7,.03,400)],lambda:[S('monster_10',.85,.9),S('breath',1,.4)],lambda:[S('monster_16',.55,.9,0,0,0,0,-.35),S('spit_01',.5,.7,.3,300)],.15,1.3)
voice('snapper',lambda:[S('misc_09',.75,.8),S('r_book_01',1,.4,.05,400,0,.4)],lambda:[S('eat_03',.7,1),S('b_wood_hit_01',1.3,.6,.05),S('monster_02',1,.5)],lambda:[S('slime_02',.95,.7),S('misc_08',.95,.6)],lambda:[S('misc_09',.55,.9,0,0,0,0,-.35),S('b_wood_breaking_03',1.2,.4,.2),S('slime_05',.8,.5,.3)])
voice('stalker',lambda:[S('monster_08',.85,.9),S('breath_02',1.1,.5,.1)],lambda:[S('monster_11',1.05,.9),S('alien_01',.8,.4,0,0,0,.3)],lambda:[S('monster_05',1.35,.9)],lambda:[S('monster_13',.8,1,0,0,0,0,-.4),S('b_hit_07',.75,.6,.4)],.15,1.3)
voice('sunwyrm',lambda:[S('monster.3',.55,1),bell(196,1,.35,.05),S('roar_02',.5,.5,.1)],lambda:[S('monster.15',.6,1),S('r_spell_fire_05',.85,.6,.06),bell(294,.4,.25)],lambda:[S('monster.14',.65,1),bell(392,.3,.2)],lambda:[S('monster.3',.42,1,0,0,0,0,-.3),S('roar_02',.4,.7,.4),bell(147,1.6,.5,.5),S('stomp_01',.6,1,1.4)],.35,1.9,1.2)
voice('thornback',lambda:[S('snore',.95,.8),S('grunt_04',1,.6,.12)],lambda:[S('grunt_05',1.15,.9),S('b_wood_hit_03',1.4,.4,.05)],lambda:[S('misc_17',1,.8),S('r_item_wood_02',1.5,.3)],lambda:[S('grunt_04',.75,.9,0,0,0,0,-.35),S('b_hit_07',1,.5,.3)])
voice('tiger',lambda:[S('roar_03',.75,.9),S('breath_02',.8,.5,.1)],lambda:[S('roar_01',.95,1),whoosh(700,2600,.16,.3,.03)],lambda:[S('hurt_03',.95,.7),S('roar_01',1.35,.4)],lambda:[S('roar_03',.55,.9,0,0,0,0,-.35),S('hurt_05',.7,.5),S('b_hit_07',.8,.6,.45)])
voice('viper',lambda:[S('spit_01',1.35,.8,0,900),S('bug_02',1.6,.3,.05)],lambda:[S('spit_03',1.1,1,0,600),whoosh(1500,5000,.12,.5)],lambda:[S('spit_03',1.5,1,0,700)],lambda:[S('spit_01',.95,.9,0,600,0,0,-.45)])
voice('wyrm',lambda:[S('monster.10',.68,1),S('x_thunder_01',1.5,.5,.05,0,0,1)],lambda:[S('monster.1',.75,1),S('x_thunder_01',2,.5,0,300,0,.5)],lambda:[S('monster.13',.85,1)],lambda:[S('monster.10',.5,1,0,0,0,0,-.35),S('x_thunder_01',1.2,.6,.4,0,0,1.6),S('stomp_01',.75,.9,1)],.25,1.6,1.15)
if __name__=='__main__':
    os.makedirs(OUT,exist_ok=True); g=os.environ.get('GULL'); 
    if g: lib['gull']=g
    for k,f in {**W,**V}.items():
        if ONLY and k not in ONLY: continue
        rng=np.random.default_rng(zlib.crc32(k.encode()))
        try: f() if k in V else W[k]()
        except KeyError as e: print('MISSING',k,e)
    print(len(made),'made; longest',max(made,key=lambda m:m[1]),'over .97:',sum(m[2]>.97 for m in made)); 
