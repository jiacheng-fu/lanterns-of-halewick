# air.png: leaf, petal, seed, grain, 12 px each
import numpy as np; from PIL import Image
A=["............",".........oo.",".......oaao.","......oabao.",".....oababo.","....oabbao..","...oababo...","...oabao....","...oaoo.....","..oo........",".o..........","............"]
B=["............","............","....ooo.....","...oaaao....","..oaaaaao...","..oaaabao...","..oaabaao...","...oabao....","....oao.....",".....o......","............","............"]
D=["............",".....a......","..a..a..a...","...a.a.a....","....aaa.....",".aaaabaaaa..","....aba.....","...a.b.a....","..a..b..a...",".....b......",".....o......","............"]
E_=["............","............","............","............","....aaaa....","....aaaa....","....aaaa....","....aaaa....","............","............","............","............"]
o=np.zeros((12,48,4),np.uint8); v={'a':(255,255,255,255),'b':(205,205,205,255),'o':(140,132,140,255)}
for k,p in enumerate([A,B,D,E_]):
    for y,r in enumerate(p):
        for x,c in enumerate(r):
            if c!='.': o[y,k*12+x]=v[c] if not(k==2 and c=='a') else (255,255,255,210)
Image.fromarray(o).save('Assets/RPG/Resources/Fx/air.png'); open('Tools/make_air.py','w').write(open('bw/air.py').read().replace("",""))
