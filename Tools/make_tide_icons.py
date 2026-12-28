"""make_tide_icons.py : high and low water on a marked post, outlined and shaded like the other icons (Resources/Icons)."""
import math
import numpy as np
from PIL import Image
D=(30,24,36)
def icon(name,top,sand):
    a=np.zeros((34,34,4),np.uint8); put=lambda x,y,c:a.__setitem__((y,x),(*c,255)) if 1<=x<33 and 1<=y<33 else None
    inside=lambda x,y:((x-16.5)/14.6)**2+((y-17)/14.6)**2<1   # a round window on the shore
    for y in range(34):
        for x in range(34):
            if not inside(x,y): continue
            s=top+1.6*math.sin(x*.55+(1 if sand else 0)); d=y-s
            if d<0: c=(196,224,232) if y<9 else (224,236,226) if y<15 else (240,232,204)
            elif d<1.3: c=(248,255,250)
            elif d<3: c=(134,218,220)
            elif d<7: c=(56,160,190) if (x+y*2)%9 else (110,206,214)
            else: c=(34,108,158) if (x*2+y*3)%13 else (56,150,186)
            if sand and y>27-2.2*math.sin(x*.2): c=(222,190,124) if (x*5+y*3)%7 else (188,150,92)
            put(x,y,c)
    for y in range(4,30 if not sand else 29):
        wet=y>top+1.5
        for x in range(13,20):
            c=D if x in(13,19) or y==4 else (206,150,92) if x<16 else (164,108,62) if x<18 else (122,76,48)
            if 13<x<19 and y in(9,10,17,18): c=(214,66,52) if x<17 else (160,40,44)
            if wet and x not in(13,19): c=tuple(int(.45*q+.55*w) for q,w in zip(c,(40,130,172)))
            elif wet and not sand: c=(24,70,112)
            put(x,y,c)
    for x in range(10,23):
        y=round(top+1.6*math.sin(x*.55+(1 if sand else 0))); put(x,y+(1 if 12<x<20 else 0),(248,255,250))
    m=a[...,3]>0; e=np.pad(m,1); o=(e[:-2,1:-1]|e[2:,1:-1]|e[1:-1,:-2]|e[1:-1,2:])&~m; a[o]=(*D,255); Image.fromarray(a).save(f'Assets/RPG/Resources/Icons/{name}.png')
icon('tide_in',12,False); icon('tide_out',24,True)
