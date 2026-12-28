# make_rain.py <Assets/RPG/Resources> : draws the drop and the three pictures of a splash (Fx/rain.png) and makes the sound of steady rain (Audio/Music/bed_rain.ogg) from nothing but numbers.
import sys, numpy as np, soundfile as sf
from PIL import Image
from scipy import signal
out = sys.argv[1]
pics = [["11111111"]*8,
 ["........","........","........","...11...","..1111..","...11...","........","........"],
 ["........","........","..1..1..","........","...11...","..2222..","........","........"],
 ["........","........","........","..2222..",".2....2.","..2222..","........","........"]]
a = np.zeros((8, 32, 4), np.uint8)
for i, p in enumerate(pics):
    for y in range(8):
        for x in range(8):
            c = p[y][x]
            if c != '.': a[y, i*8+x] = (255, 255, 255, 255 if c == '1' else 170)
            else: a[y, i*8+x] = (255, 255, 255, 0)
Image.fromarray(a).save(f'{out}/Fx/rain.png')
r, T = 32000, 24; n = r*T; g = np.random.default_rng(7)
f = np.fft.rfftfreq(n, 1/r); N = np.fft.rfft(g.standard_normal(n))   # shaped in one piece, so the end runs into the start
shape = np.where(f > 0, 1/np.maximum(f, 60)**.42, 0)*(1/(1+(260/np.maximum(f, 1))**4))*(1/(1+(f/9500)**6)); hiss = np.fft.irfft(N*shape, n); hiss /= hiss.std()
t = np.arange(n)/T/r; hiss *= 1+.12*np.sin(2*np.pi*t*2+1)+.08*np.sin(2*np.pi*t*5)
drops = np.zeros(n)
for _ in range(T*170):   # single drops on leaves, stones and roofs
    k = int(r*g.uniform(.004, .022)); fr = g.uniform(700, 5200); q = np.arange(k); d = np.sin(2*np.pi*fr*q/r*(1+.15*q/k))*np.exp(-q/(k*.22))*g.lognormal(-1.1, .75); at = g.integers(n); np.add.at(drops, (at+q) % n, d)
drops /= drops.std(); x = hiss*.8+drops*.42; x *= .044/x.std(); k = .5; x = np.where(np.abs(x) > k, np.sign(x)*(k+.3*np.tanh((np.abs(x)-k)/.3)), x)
with sf.SoundFile(f'{out}/Audio/Music/bed_rain.ogg', 'w', r, 1, format='OGG', subtype='VORBIS') as h:
    for i in range(0, n, 4096): h.write(x[i:i+4096])
for b in ('fountain', 'fire', 'moor'):
    y, _ = sf.read(f'{out}/Audio/Music/bed_{b}.ogg'); print(b, 'rms', round(float(20*np.log10(y.std())), 1))
print('rain rms', round(float(20*np.log10(x.std())), 1), 'peak', round(float(np.abs(x).max()), 2))
