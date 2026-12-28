"""make_fine_light.py : slashes, bolts, shields and rings drawn twice as finely, so every effect of light has the same pixels as the fire and ice of make_fine_fx.py. Solid things (a barrel, a knife) stay as coarse as the people. Run in the project folder; writes Resources/FxFine."""
import os,sys
import numpy as np
from PIL import Image
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from match_pixels import grow
R='Assets/RPG/Resources/'
LIGHT='bolt_5 bulwark_8 chop_5 claw_5 cleave_6 crack_7 crescent_4 cross_6 dawn_8 dome_8 gust_8 halo_4 pierce_5 rally_8 rune_8 slash_6 spin_6 thrust_4 toll_6 ward_8 zip_3 cage_8 cloud_4 meteor_4 incense_7'.split()
for n in LIGHT:
    k=int(n.rsplit('_',1)[1]); a=np.array(Image.open(f'{R}Fx/{n}.png').convert('RGBA')); w=a.shape[1]//k
    Image.fromarray(np.concatenate([grow(a[:,i*w:i*w+w]) for i in range(k)],1)).save(f'{R}FxFine/{n}.png',optimize=True)
print(' '.join('{ "%s", (%s, %s) },'%(n.rsplit('_',1)[0],n[-1],n[-1]) for n in LIGHT))
