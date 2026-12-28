"""The ring of a hammer on an anvil, made from scratch. Run from the project folder: python Tools/make_clang.py"""
import numpy as np, wave, sys
R=44100; n=int(R*.9); t=np.arange(n)/R; rng=np.random.default_rng(7); o=np.zeros(n)
for f,a,d in ((742,.5,7),(1580,.8,9),(2391,.6,11),(3172,.55,13),(4410,.35,18),(5933,.22,26),(7350,.12,34)): o+=a*np.exp(-t*d)*np.sin(2*np.pi*f*t+rng.uniform(0,6))*(1+.12*np.sin(2*np.pi*(5+f/900)*t))
hit=rng.standard_normal(n)*np.exp(-t*160); hit=np.convolve(hit,np.ones(3)/3,'same'); thud=np.sin(2*np.pi*150*t)*np.exp(-t*38)
o=o*.55+hit*1.1+thud*.8; o*=np.minimum(1,t*3000); o*=np.clip((.9-t)/.12,0,1); o=o/np.abs(o).max()*.7
w=wave.open(sys.argv[1] if len(sys.argv)>1 else 'Assets/RPG/Resources/Audio/Sfx/clang.wav','wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(R); w.writeframes((o*32767).astype('<i2').tobytes()); w.close()
