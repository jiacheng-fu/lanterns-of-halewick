"""Gives three monsters a look of their own, after make_monster_moves.py and make_tangle_monsters.py: the heather boar (the moss boar with a ridge of bristles), the wreckers (corsairs in tarred coats) and the night horror (light along its edges, and eyes that burn).
Run from the project folder: make_second_looks.py [folder of the old pictures] [folder to write to]"""
import sys, colorsys
import numpy as np
from PIL import Image
from scipy.ndimage import label
IN = sys.argv[1] if len(sys.argv) > 1 else 'Assets/RPG/Resources/Monsters'; OUT = sys.argv[2] if len(sys.argv) > 2 else 'Assets/RPG/Resources/Monsters'; HERE = 'Assets/RPG/Resources/Monsters'

def load(p): return np.asarray(Image.open(p).convert('RGBA')).astype(int).copy()
def save(a, p): Image.fromarray(a.clip(0, 255).astype('uint8')).save(p, optimize=True)
def hsv(a): r = a[..., :3] / 255; hi, lo = r.max(-1), r.min(-1); d = np.where(hi > lo, hi - lo, 1); h = np.where(hi == r[..., 0], (r[..., 1] - r[..., 2]) / d % 6, np.where(hi == r[..., 1], (r[..., 2] - r[..., 0]) / d + 2, (r[..., 0] - r[..., 1]) / d + 4)) * 60; return h, np.where(hi > 0, (hi - lo) / np.where(hi > 0, hi, 1), 0), hi
def ramp(a, m, stops, lo, hi):
    v = a[..., :3].max(-1)[m]; t = np.clip((v - lo) / (hi - lo), 0, 1) * (len(stops) - 1); s = np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in stops]); a[m, :3] = s[np.round(t).astype(int)]

def boar(a):
    h, s, v = hsv(a); on = a[..., 3] > 0; moss = on & (h > 60) & (h < 160) & (s > .25); hide = on & ~moss & (s < .35) & (v > .16) & (v < .62)
    ramp(a, moss, ['2a1a14', '46291c', '6a4029', '8c5a38'], 80, 185); a[hide, :3] = (a[hide, :3] * np.array([1.16, .97, .84])).astype(int); return a
def wrecker(a):
    h, s, v = hsv(a); on = a[..., 3] > 0; gold = on & (h > 28) & (h < 62) & (s > .55); coat = on & (h > 190) & (h < 250) & (s > .25)
    ramp(a, gold, ['5a241c', '7c3226', 'a04a34', 'b9684a'], 90, 255); ramp(a, coat, ['1c2a2a', '2d4442', '44635a'], 40, 120); return a
def horror(a, w, h):
    for y0 in range(0, a.shape[0], h):
        for x0 in range(0, a.shape[1], w):
            c = a[y0:y0 + h, x0:x0 + w]; on = c[..., 3] > 0
            if on.sum() < 2500: continue
            ys, xs = np.nonzero(on); mid = np.median(xs); top, tall = ys.min(), ys.max() - ys.min(); bright = on & (c[..., 2] > 100)
            above = np.roll(on, 1, 0); left = np.roll(on, 1, 1); right = np.roll(on, -1, 1); rim = on & (~above | bright & ~right)
            c[rim & bright, :3] = (148, 116, 214); c[rim & ~bright, :3] = (92, 66, 158)
            holes, n = label(~on)
            for i in range(1, n + 1):
                q = holes == i; k = q.sum(); yy, xx = np.nonzero(q); u, r = (yy.mean() - top) / tall, abs(xx.mean() - mid)
                if k > 110 or yy.min() == 0 or xx.min() == 0 or xx.max() == w - 1 or r > 13 or not (.1 < u < .24 and k < 13 and xx.max() - xx.min() < 8 or .5 < u < .82): continue
                c[q] = (255, 92, 120, 255); inner = q & np.roll(q, 1, 0) & np.roll(q, -1, 0); c[inner] = (255, 214, 170, 255)
    return a

for part in ('', 'Moves/'):
    save(boar(load(f'{HERE}/{part}mossboar.png')), f'{OUT}/{part}boar.png'); save(wrecker(load(f'{IN}/{part}wrecker.png')), f'{OUT}/{part}wrecker.png'); a = load(f'{IN}/{part}horror.png'); save(horror(a, a.shape[1] // (8 if part else 1), a.shape[0] // (5 if part else 1)), f'{OUT}/{part}horror.png')
