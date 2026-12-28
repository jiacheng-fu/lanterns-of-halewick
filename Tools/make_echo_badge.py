import sys
from PIL import Image,ImageDraw,ImageFilter
import math
ui=sys.argv[1]; a=Image.open(ui+'/m_camp.png').convert('RGBA'); S=4; n=128*S; big=a.resize((n,n),Image.LANCZOS)
cx=cy=64*S; R=49.5*S
d=Image.new('RGBA',(n,n),(0,0,0,0)); px=ImageDraw.Draw(d)
for y in range(int(cy-R),int(cy+R)+1):
    k=(y-(cy-R))/(2*R); w=math.sqrt(max(0,R*R-(y-cy)**2)); c=(int(92-52*k),int(78-50*k),int(140-66*k),255); px.line((cx-w,y,cx+w,y),fill=c)
ink=(34,24,20,255); cream=(248,232,200,255)
def P(l): return [(x*S,y*S) for x,y in l]
# a horned shape with nothing in it but eyes
shape=[(64,34),(74,38),(82,28),(86,42),(84,54),(92,72),(97,96),(86,90),(78,99),(70,91),(64,100),(58,91),(50,99),(42,90),(31,96),(36,72),(44,54),(42,42),(46,28),(54,38)]
px.line(P(shape+[shape[0],shape[1]]),fill=ink,width=7*S,joint='curve'); px.polygon(P(shape),fill=cream)
for s in (-1,1): px.polygon(P([(64+s*5,58),(64+s*17,51),(64+s*15,61),(64+s*8,63)]),fill=ink)
m=Image.new('L',(n,n),0); ImageDraw.Draw(m).ellipse((cx-R,cy-R,cx+R,cy+R),fill=255); big.paste(d,(0,0),m)
ring=ImageDraw.Draw(big); ring.ellipse((cx-R,cy-R,cx+R,cy+R),outline=ink,width=int(1.6*S)); big.resize((128,128),Image.LANCZOS).save(ui+'/m_echo.png')
