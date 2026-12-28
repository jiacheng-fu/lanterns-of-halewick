"""Rock faces for the cliffs (World/Rock), from ambientCG materials (CC0): the light of the bumps is painted in, small grain is wiped away, and the colours are brought to those the lands had.
Run from the project folder: python Tools/make_rock.py folder   (with r026, r058 and r061 unpacked in it)"""
import sys,os,numpy as np
from PIL import Image,ImageFilter
from scipy.ndimage import gaussian_filter
D=sys.argv[1]; OUT='Assets/RPG/World/Rock/'; os.makedirs(OUT,exist_ok=True); W=dict(mode='wrap')
def rock(name,n,old,contrast=1.,bump=1.):
    r=lambda k,m='RGB':np.asarray(Image.open(f'{D}/r{n}/Rock{n}_1K-JPG_{k}.jpg').convert(m).resize((512,512),Image.LANCZOS)).astype(float)/255
    c=r('Color'); nor=r('NormalGL')*2-1; h=r('Displacement','L'); ao=r('AmbientOcclusion','L') if os.path.exists(f'{D}/r{n}/Rock{n}_1K-JPG_AmbientOcclusion.jpg') else 1
    wide=h-gaussian_filter(h,18,**W); lit=1+bump*(.55*nor[...,1]-.35*nor[...,0])+wide*1.1; g=c.mean(-1); g=g/g.mean(); v=(.35+.65*g)*lit*(.45+.55*ao)
    im=Image.fromarray((np.clip(v/v.mean()*110,0,255)).astype(np.uint8)); a=np.asarray(Image.fromarray(np.tile(np.asarray(im),(3,3))).filter(ImageFilter.MedianFilter(5)))[512:1024,512:1024]/110.   # brushed, not photographed
    v=.4*v/v.mean()+.6*a; v=1+(v-v.mean())*contrast/v.std()*.26; v=np.round(v*16)/16*.7+v*.3
    q=np.asarray(Image.open(f'Assets/RPG/World/Tex/{old}.png').convert('RGB')).astype(float).reshape(-1,3).mean(0); warm=c/np.maximum(c.mean(-1,keepdims=True),.02); warm=warm/warm.reshape(-1,3).mean(0); warm=1+(gaussian_filter(warm,(3,3,0),**W)-1)*.5
    o=q*np.clip(v,.32,1.7)[...,None]*warm; dark=np.clip(1-v,0,1)[...,None]; o=o*(1-dark*.25)+dark*.25*np.array([34,26,52]); Image.fromarray(np.clip(o,0,255).astype(np.uint8)).save(OUT+name+'.png')
rock('cliff','026','cliff'); rock('bluerock','058','bluerock',.95); rock('redrock','061','redrock',1.05)
