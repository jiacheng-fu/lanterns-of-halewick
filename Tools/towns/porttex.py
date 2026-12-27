"""Textures for Port Halewick, recoloured from the ones the villages use: roof tiles and plaster in light grey so each house can be tinted, and red brick."""
import sys,os; from PIL import Image; import numpy as np
V=sys.argv[1]; L=lambda n:np.asarray(Image.open(f'{V}/{n}.png').convert('RGB')).astype(float)/255
def W(n,a): Image.fromarray((np.clip(a,0,1)*255).astype('uint8')).save(f'{V}/Port{n}.png')
g=L('FarmTiles')@[.5,.3,.2]; g=.74*(g/g.mean())**.9; W('Tiles',np.stack([g]*3,-1))
p=L('CoastPlaster'); W('Plaster',p*1.02); W('Wood',L('FarmWood')*[.86,.8,.78]); W('Uneven',L('CoastUneven')*[1,.96,.9]); W('Rock',L('CoastRock')*[1,.97,.92])
b=L('CoastBrick'); k=b.mean(-1); m=np.clip((k-np.percentile(k,72))/.12,0,1)[...,None]; red=(k/k.mean())[...,None]*np.array([.62,.29,.21]); W('Brick',red*(1-m*.75)+np.array([.78,.66,.55])*m*.75)
c=L('PeakPave'); W('Pave',(c.mean(-1)/c.mean())[...,None]*np.array([.56,.49,.40]))
