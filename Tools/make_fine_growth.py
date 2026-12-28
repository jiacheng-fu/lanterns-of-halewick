"""make_fine_growth.py : the tufts, flowers and finds of make_strand_growth.py (kept in Tools/originals/Fx) drawn twice as finely, to stand among the finer grass of every land."""
import os,sys
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from match_pixels import *
a=np.array(Image.open('Tools/originals/Fx/strand_growth.png').convert('RGBA')); a[a[...,3]<128]=0; Image.fromarray(grow(a,90)).save('Assets/RPG/Resources/Fx/strand_growth.png',optimize=True)
