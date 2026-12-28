# make_sounds.py <folder with the freesound previews, <id>.mp3> <Assets/RPG/Resources/Audio>
# Cuts, cleans and levels the beds of the lands, the calls of animals and the sounds of spells. All sources are CC0, see CREDITS.txt.
import sys, os, numpy as np, soundfile as sf
from scipy import signal
src, out = sys.argv[1:3]; only = sys.argv[3:]
def load(i, rate):
    x, r = sf.read(f'{src}/{i}.mp3', always_2d=True); x = x.mean(1); return signal.resample_poly(x, rate, r) if r != rate else x
def save(p, y, r):   # in small pieces: the ogg writer falls over on long ones
    with sf.SoundFile(p, 'w', r, 1, format='OGG', subtype='VORBIS') as f:
        for i in range(0, len(y), 4096): f.write(y[i:i+4096])
def hp(x, r, f, n=4): return signal.sosfilt(signal.butter(n, f, 'hp', fs=r, output='sos'), x)
def lp(x, r, f, n=2): return signal.sosfilt(signal.butter(n, f, 'lp', fs=r, output='sos'), x)
def aw(x, r):   # how loud an ear finds it (A weighting), dB
    f, p = signal.welch(x, r, nperseg=8192); f2 = f**2; a = (12194**2*f2**2)/((f2+20.6**2)*np.sqrt((f2+107.7**2)*(f2+737.9**2))*(f2+12194**2)+1e-9)*1.2589; return 10*np.log10((p*a*a).sum()*(f[1]-f[0])+1e-14)
def top(x, r, s=.3):   # the loudest stretch, dB
    w = min(int(r*s), len(x)-1); q = np.concatenate([[0], np.cumsum(x**2)]); e = (q[w:]-q[:-w])/w; return 10*np.log10(e.max()+1e-14)
def cap(x, c=.95):   # rounds off peaks instead of clipping
    k = c*.7; a = np.abs(x); return np.where(a > k, np.sign(x)*(k+(c-k)*np.tanh((a-k)/(c-k))), x)
def bed(name, parts, db, rate=32000):
    if only and name not in only: return
    n = None; tot = 0
    for i, a, b, lo, hi, gain in parts:
        x = load(i, rate)[int(a*rate):int(b*rate)]; x = hp(x, rate, lo)
        if hi: x = lp(x, rate, hi)
        slow = np.sqrt(signal.sosfiltfilt(signal.butter(1, .15, 'lp', fs=rate, output='sos'), x**2).clip(1e-12)); x = x*(np.median(slow)/slow)**.5   # evens out the swells a little
        f = int(3*rate); t = np.linspace(0, np.pi/2, f); y = x[:-f].copy(); y[:f] = x[:f]*np.sin(t)+x[-f:]*np.cos(t); y *= 10**((gain-aw(y, rate))/20)   # the end runs into the start
        if n is None: n = len(y); tot = y
        else: tot = tot+np.resize(y, n) if len(y) == n else tot+np.concatenate([y]*(n//len(y)+1))[:n]
    tot = cap(tot*10**((db-aw(tot, rate))/20)); save(f'{out}/Music/bed_{name}.ogg', tot, rate); print(f'bed_{name:14} {len(tot)/rate:5.1f}s  A {aw(tot,rate):6.1f}  rms {10*np.log10(np.mean(tot**2)):6.1f}  peak {np.abs(tot).max():.2f}  join {abs(tot[0]-tot[-1]):.4f}')
def shot(name, parts, db, fade=.15, rate=44100, trim=-42):
    if only and name not in only: return
    ys = []
    for i, a, b, lo, hi, gain, at, pitch in parts:
        x = load(i, rate)[int(a*rate):int(b*rate) if b else None]; x = hp(x, rate, lo, 2)
        if hi: x = lp(x, rate, hi)
        if pitch != 1: x = signal.resample_poly(x, 1000, int(1000*pitch))
        x = x*10**((gain-top(x, rate))/20); ys.append((int(at*rate), x))
    y = np.zeros(max(a+len(x) for a, x in ys)); [y.__setitem__(slice(a, a+len(x)), y[a:a+len(x)]+x) for a, x in ys]
    y *= 10**((db-top(y, rate))/20); e = np.sqrt(np.convolve(y**2, np.ones(441)/441, 'same')); on = np.nonzero(e > 10**(trim/20))[0]; y = y[max(0, on[0]-200):on[-1]+1]
    n = min(int(fade*rate), len(y)//2); y[-n:] *= np.cos(np.linspace(0, np.pi/2, n)); y[:120] *= np.linspace(0, 1, 120); y = cap(y); save(f'{out}/Sfx/{name}.ogg', y, rate); print(f'{name:14} {len(y)/rate:5.2f}s  loudest {top(y,rate):6.1f}  peak {np.abs(y).max():.2f}')
# beds: (sound, from, to, low cut, high cut, share)
W, I = -31, -36   # wind and water, insects (which cut through more)
bed('wood', [(523372, 8, 84, 180, 0, 0)], -32)
bed('wood_night', [(425425, 5, 80, 250, 7000, 0)], I)
bed('farm', [(639459, 8, 84, 200, 9000, 0), (529573, 2, 76, 700, 0, -5)], -33)
bed('farm_night', [(668654, 5, 80, 350, 0, 0)], -35)
bed('port_night', [(574869, 1, 44, 160, 0, 0)], -34)
bed('coast_night', [(352356, 60, 135, 160, 9000, 0)], -32)
bed('snow', [(473815, 5, 80, 130, 0, 0)], W)
bed('snow_night', [(819582, 5, 80, 110, 0, 0)], W-1)
bed('desert', [(718973, 25, 105, 150, 0, 0)], W-1)
bed('desert_night', [(720439, 5, 80, 300, 9000, -4), (450142, 40, 113, 150, 5000, 0)], -36)
bed('fen_night', [(826445, 10, 85, 200, 9000, 0)], I+1)
bed('moor', [(795323, 25, 110, 180, 0, 0)], W)
bed('stair', [(450142, 60, 135, 140, 6000, 0)], W-1)
bed('fire', [(508110, 0, 27, 250, 0, 0)], -30)
bed('fountain', [(169254, 2, 40, 300, 9000, 0)], -30)
# calls: (sound, from, to, low cut, high cut, share, at, slower than 1 is deeper)
C = -20
for n, i, a, b, lo in [('owl1', 655380, 0, 7, 250), ('owl2', 864872, 1, 9, 250), ('owl3', 735744, 0, 6.2, 500), ('crow', 813115, 0, None, 250), ('raven', 716962, .7, 4.2, 500), ('woodpecker', 338824, .5, None, 900), ('wolf1', 398430, .8, None, 220), ('wolf2', 753896, 0, None, 280), ('blackbird', 189552, .4, None, 1100), ('robin', 434024, 1, 6.5, 1200), ('cuckoo', 841810, 0, None, 420), ('nightjar', 86343, 0, 6, 700), ('frog1', 536759, 0, None, 200), ('frog2', 700367, 0, 2, 200), ('hawk', 548118, 0, 4, 700), ('sheep1', 677221, 0, 3, 200), ('sheep2', 171151, 0, 3, 200), ('rooster1', 719773, 0, 4, 300), ('rooster2', 435508, 0, 4, 300), ('dog1', 483698, 0, 5, 250), ('dog2', 792440, 0, 5, 250)]:
    shot('c_'+n, [(i, a, b, lo, 0, 0, 0, 1)], C, .3)
# spells
P = -15
shot('fx_fire1', [(442872, 0, None, 60, 0, 0, 0, 1)], P, .3); shot('fx_fire2', [(539972, 0, None, 60, 0, 0, 0, 1)], P, .3)
shot('fx_burst1', [(431174, 0, None, 50, 0, 0, 0, 1)], P, .3); shot('fx_burst2', [(267887, 0, None, 60, 0, 0, 0, .9)], P, .3)
shot('fx_boom', [(251759, 0, 2.2, 45, 6000, 0, 0, 1), (232137, 0, 1.6, 120, 0, -11, .12, 1)], P, .8)
shot('fx_ice1', [(719973, 0, None, 200, 0, 0, 0, 1), (709888, .2, None, 400, 0, -7, 0, 1)], P-3, .3); shot('fx_ice2', [(422633, .2, None, 250, 0, 0, 0, 1)], P-3, .3)
shot('fx_light', [(444491, .05, 2.0, 200, 0, 0, 0, 1), (789598, 0, 2.2, 500, 0, -5, 0, 1)], P-4, .7); shot('fx_chime', [(789598, 0, 2.2, 400, 0, 0, 0, 1)], P-5, .7)
shot('fx_dark', [(442825, .2, 1.2, 60, 5000, 0, 0, .85), (643876, 0, .9, 80, 3000, -4, 0, .7)], P-2, .6); shot('fx_smoke', [(643876, 0, None, 80, 0, 0, 0, 1)], P-3, .3)
shot('fx_zap1', [(512471, 0, 1.2, 150, 9000, 0, 0, 1)], P-3, .3); shot('fx_zap2', [(853286, 0, 1.2, 150, 9000, 0, 0, 1)], P-3, .3)
shot('fx_gust', [(347550, 0, None, 100, 0, 0, 0, .9), (738085, 0, 1.5, 150, 5000, -6, 0, 1)], P-4, .4)
shot('fx_ward', [(452379, 0, 1.6, 200, 7000, 0, 0, .62), (171255, 0, .7, 80, 3000, -6, 0, .8)], P-4, .7)
shot('fx_branch', [(471155, 0, 1.4, 120, 0, 0, 0, 1), (525276, 0, None, 150, 0, -7, 0, 1)], P-3, .3); shot('fx_splash', [(398039, 0, 1.6, 120, 0, 0, 0, 1)], P-3, .5)
