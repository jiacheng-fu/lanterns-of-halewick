"""Draws moving pictures of the farm animals from their walk sheets (4 x 4: away, right, towards, left). Legs step, heads nod, graze and peck, tails flick, dogs and cats sit down.
Run from the project folder:  python Tools/make_animal_moves.py
Each sheet has 8 columns and 12 rows. Three rows for each direction: walking (8), running (8), at rest (8): stand, breathe, tail out, tail further, head going down (or sitting down), head down (or sitting), the same chewing (or wagging), looking up."""
import os, sys, math
import numpy as np
from PIL import Image
SRC, OUT = 'Assets/RPG/Resources/Animals', os.environ.get('ANIMALS_OUT', 'Assets/RPG/Resources/Animals/Moves'); PAD = 5; COLS = ('cat', 'dog', 'camel')
# legs seen from the right: near hind, near fore, far hind, far fore as (x0, y0, x1, y1); a number: the near leg again, so far along; clear: where the far legs were. head: polygon and joint. tail: box and joint. reach: pixels a foot goes to each side of its place. graze: how the head goes down (degrees, right, down). belly: where the legs begin seen from the front and from behind. ppu: pixels to a metre, as in Animal.cs
KIND = {
 'cow': dict(ppu=35, mane=.3, legs=[(4,52,15,71), (37,52,46,72), 5, -3], clear=[(12,57,17,71), (46,56,52,71)], head=([(50,24),(73,24),(73,54),(55,54),(49,44)], (51,37)), tail=((0,33,5,59), (5,34)), reach=8, down=.62, graze=(58, 1, 15), belly=(58, 58), face=(25, 32, 48, 58, 7)),
 'sheep': dict(ppu=40, legs=[(8,39,17,50), (28,39,33,49), 3, 5], clear=[(33,39,39,49)], head=([(28,8),(51,8),(51,26),(38,26),(29,18)], (35,21)), tail=None, reach=6, down=.6, graze=(58, 2, 12), belly=(39, 39), face=(16, 8, 36, 28, 8)),
 'pig': dict(ppu=41, legs=[(9,36,18,48), (31,34,38,47), 4, 5], clear=[(7,37,10,46), (38,37,43,46)], head=([(41,19),(57,19),(57,36),(41,36)], (43,27)), tail=((0,22,5,31), (5,27)), reach=6, down=.6, graze=(34, 0, 6), belly=(37, 37), face=(19, 19, 38, 36, 4)),
 'camel': dict(ppu=27, legs=[(7,46,15,62), (33,46,44,61), 5, -5], clear=[(14,47,23,58), (30,51,34,59)], head=([(27,4),(52,4),(52,19),(45,34),(33,31),(29,18)], (40,31)), tail=((0,27,7,39), (7,29)), reach=8, down=.62, graze=(30, 2, 3), belly=(48, 48), face=(9, 7, 36, 21, 3)),
 'dog': dict(ppu=36, legs=[(5,20,9,27), (17,20,21,27), 3, 3], clear=[(9,21,11,26), (21,21,23,26)], head=([(17,3),(29,3),(29,18),(20,18),(17,14)], (19,14)), tail=((0,11,6,18), (6,15)), reach=5, down=.5, graze=(12, 0, 1), belly=(21, 21), face=(8, 10, 21, 21, 1), sits=True),
 'cat': dict(ppu=48, legs=[(5,20,9,27), (14,20,18,27), 3, 3], clear=[(9,21,11,26), (18,21,20,26)], head=([(15,6),(26,6),(26,19),(18,19),(15,16)], (17,16)), tail=((0,13,6,20), (6,18)), reach=4, down=.5, graze=(12, 0, 1), belly=(21, 21), face=(5, 11, 19, 21, 1), sits=True),
 'chicken': dict(ppu=58, legs=[(17,24,26,30), (11,24,17,30)], head=([(19,3),(33,3),(33,15),(26,17),(20,13)], (22,15)), tail=((0,9,8,21), (9,17)), reach=4, down=.5, graze=(68, -1, 7), belly=(25, 25), face=(9, 7, 25, 19, 6), bird=True)}
rnd = lambda v: int(math.floor(v + .5))
def over(a, b): m = b[..., 3] > 127; a[m] = b[m]
def turned(im, deg, pv, dx=0, dy=0):
    h, w = im.shape[:2]; a = math.radians(deg); y, x = np.mgrid[0:h, 0:w].astype(float); px, py = x - pv[0] - dx, y - pv[1] - dy; sx = np.rint(px * math.cos(a) + py * math.sin(a) + pv[0]).astype(int); sy = np.rint(-px * math.sin(a) + py * math.cos(a) + pv[1]).astype(int); ok = (sx >= 0) & (sx < w) & (sy >= 0) & (sy < h); o = np.zeros_like(im); o[ok] = im[sy[ok], sx[ok]]; return o
def inside(poly, W, H):
    from PIL import ImageDraw
    m = Image.new('L', (W, H), 0); ImageDraw.Draw(m).polygon([tuple(p) for p in poly], fill=255); return np.array(m) > 0
def way(u, down, reach, lift):
    """One foot: straight back while it is down, up and forward in the air."""
    if u < down: return reach * (1 - 2 * u / down), 0
    q = (u - down) / (1 - down); return -reach + 2 * reach * q * q * (3 - 2 * q), lift * math.sin(math.pi * q ** .8)
def leg(out, im, box, push, lift, up, dark=1, along=0):
    """The rows of a leg pushed along towards the foot; a lifted foot folds it. up: how much higher the body is."""
    x0, y0, x1, y1 = box; ys = np.nonzero((im[y0:y1, x0:x1, 3] > 127).any(1))[0]
    if not len(ys): return
    foot = y0 + ys[-1]; top = y0 - up; end = foot - rnd(lift); n = max(2, end - top)
    for j in range(n + 1):
        back = n - j; t = min(1, j / max(1, n - 1)); y = foot - back if back < 2 else y0 + rnd(j * (foot - y0 - 2) / max(1, n - 2)); s = rnd(push * t + lift * .5 * math.sin(math.pi * t)); row = im[min(y, foot), x0:x1].copy()
        if dark < 1: row[:, :3] = (row[:, :3] * dark).astype(np.uint8)
        yy = top + j; m = row[:, 3] > 127; xs = np.arange(x0, x1) + s + along; ok = m & (xs >= 0) & (xs < out.shape[1])
        if 0 <= yy < out.shape[0]: out[yy, xs[ok]] = row[ok]
def sheet(name, kind):
    k = KIND[kind]; a = np.array(Image.open(f'{SRC}/{name}.png').convert('RGBA')); h0, w0 = a.shape[0] // 4, a.shape[1] // 4; W, H = w0 + PAD * 2, h0 + PAD; bird = k.get('bird'); rows = {}
    def cell(r, c): o = np.zeros((H, W, 4), np.uint8); f = a[r * h0:r * h0 + h0, c * w0:c * w0 + w0]; o[PAD:PAD + h0, PAD:PAD + w0] = f; o[o[..., 3] < 128] = 0; return o
    P = PAD; S = cell(1, 1); boxes = [b if isinstance(b, int) else (b[0] + P, b[1] + P, b[2] + P, b[3] + P) for b in k['legs']]; hp = [(x + P, y + P) for x, y in k['head'][0]]; hj = (k['head'][1][0] + P, k['head'][1][1] + P); hm = inside(hp, W, H) & (S[..., 3] > 0); head = S.copy(); head[~hm] = 0; gy_, gx_ = np.mgrid[0:H, 0:W]; coat = S[((gx_ - hj[0]) ** 2 + (gy_ - hj[1]) ** 2 < 64) & (S[..., 3] > 0)][:, :3]; coat = coat[np.argsort(coat.sum(-1))]; coat = [tuple(int(v) for v in coat[int(len(coat) * q)]) for q in (k.get('mane', .8), .5, .03)]; coat[1] = tuple(int(v * .86) for v in coat[0])
    tail = None
    if k['tail']: (x0, y0, x1, y1), tj = k['tail']; tm = np.zeros((H, W), bool); tm[y0 + P:y1 + P, x0 + P:x1 + P] = True; tm &= S[..., 3] > 0; tail = S.copy(); tail[~tm] = 0; tj = (tj[0] + P, tj[1] + P)
    body = S.copy()
    for b in boxes:
        if not isinstance(b, int): body[b[1] + 1:b[3], b[0]:b[2]] = 0
    for x0, y0, x1, y1 in k.get('clear', []): body[y0 + P + 1:y1 + P + 1, x0 + P:x1 + P] = 0
    yy, xx = np.mgrid[0:H, 0:W]; near = (xx - hj[0]) ** 2 + (yy - hj[1]) ** 2 <= (4 if bird or w0 < 32 else 8) ** 2; body[hm & ~near] = 0
    if tail is not None: body[tm & ((xx - tj[0]) ** 2 + (yy - tj[1]) ** 2 > 2)] = 0
    def side(feet, up=0, pitch=0, nod=(0, 0, 0), wag=0, sit=0):
        out = np.zeros_like(S); mid = (W / 2, hj[1] + 4)
        far = [2, 3] if not bird else [1]; near_ = [0, 1] if not bird else [0]
        for i in far:
            b = boxes[i]; sat = sit and i == 2
            if not sat: leg(out, S, boxes[i - 2] if isinstance(b, int) else b, *feet[i], up, .74, b if isinstance(b, int) else 0)
        up_ = np.zeros_like(S)
        if tail is not None: over(up_, turned(tail, wag, tj))
        over(up_, body)
        if sit:   # the hind end goes down, column by column, and the haunch rests on the ground
            for x in range(W): d = rnd(min(1, max(0, (boxes[1][0] - x) / 12)) * sit); up_[:, x] = np.roll(up_[:, x], d, 0); up_[:d, x] = 0
            up_[boxes[0][3]:] = 0
        if nod[2] > 5:   # a long neck between the shoulders and the lowered head
            ex, ey = hj[0] + nod[1] + 3, hj[1] + nod[2] + 3; q = np.clip(((xx - hj[0]) * (ex - hj[0]) + (yy - hj[1]) * (ey - hj[1])) / ((ex - hj[0]) ** 2 + (ey - hj[1]) ** 2), 0, 1); far_ = np.hypot(xx - hj[0] - q * (ex - hj[0]), yy - hj[1] - q * (ey - hj[1])) + q * 1.5
            up_[(far_ <= 7.5) & (up_[..., 3] == 0)] = (*coat[2], 255); up_[(far_ <= 6.5) & (xx > hj[0] - 4)] = (*coat[1], 255); up_[(far_ <= 5) & (xx > hj[0] - 3 + q * 2)] = (*coat[0], 255)
        over(up_, turned(head, nod[0], hj, nod[1], nod[2]))
        if pitch and not sit: up_ = turned(up_, pitch, mid)
        if up: up_ = np.roll(up_, -up, 0); 
        over(out, up_)
        for i in near_:
            if sit and i == 0: continue
            leg(out, S, boxes[i], *feet[i], up)
        return out
    order = (0, .25, .5, .75) if not bird else (0, .5); R = k['reach']; n4 = len(order); fr = []
    for i in range(8):   # walking: hind foot, then the fore foot of the same side
        t = i / 8; feet = [way((t + p) % 1, k['down'], R, 3 if not bird else 3.5) for p in order]; thrust = rnd(2 - 4 * ((t * 2) % 1)) if bird else 0; fr.append(side(feet, 1 if i % 4 in (2, 3) else 0, 0, ((0, thrust, 0) if bird else (3 * math.sin((t * 2 + .1) * 2 * math.pi), 0, 1 if i % 4 in (0, 1) else 0)), 10 * math.sin(t * 2 * math.pi)))
    leap = (0, .55, .12, .67) if not bird else (0, .5)
    for i in range(8):   # running: both hind feet, then both fore feet
        t = i / 8; feet = [way((t + p) % 1, .28, R * 1.35, 4) for p in leap]; air = 2 if i in (3, 4, 7) else 1 if i in (2, 0) else 0; feet = [(x, l + air) for x, l in feet]; fr.append(side(feet, air, 0 if bird else rnd(6 * math.sin((t + .1) * 2 * math.pi)), (10 if bird else 4, 1, 0), 24 + 10 * math.sin(t * 4 * math.pi)))
    still = [(0, 0)] * 4; g, gx, gy = k['graze']; st = lambda **q: side(still, **q); chew = 1
    fr += [st(), st(nod=(0, 0, 1)), st(wag=22), st(wag=44)]
    if k.get('sits'): fr += [st(sit=4), st(sit=8), st(sit=8, wag=30), st(nod=(-9, 0, -1))]
    else: fr += [st(nod=(g * .5, gx * .5, rnd(gy * .5))), st(nod=(g, gx, gy)), st(nod=(g + 5, gx, gy - 1)), st(nod=(-9, 0, -1))]
    rows[1] = fr; rows[3] = [f[:, ::-1] for f in fr]
    for r, by in ((0, k['belly'][1]), (2, k['belly'][0])):
        T = cell(r, 0 if bird else 1); by += P; xs = np.nonzero(T[by:, :, 3].any(0))[0]; cx = (xs[0] + xs[-1] + 1) // 2; fx = [v + P for v in k['face'][:4]] if r == 2 else None; drop = k['face'][4]
        foot = max(np.nonzero(T[..., 3].any(1))[0])
        def front(la, lb, up=0, sway=0, nod=0, low=0):
            out = np.zeros_like(T)
            for lift, x0, x1 in ((la, 0, cx), (lb, cx, W)): leg(out, T, (x0, by, x1, H), 0, lift, up - low)
            top = T.copy(); top[by + 1:] = 0; f = None
            if fx and nod: f = np.zeros_like(T); f[fx[1]:fx[3], fx[0]:fx[2]] = T[fx[1]:fx[3], fx[0]:fx[2]]
            if f is not None:
                if nod > 1: top[fx[1]:fx[1] + nod, fx[0] + 2:fx[2] - 2] = T[fx[1] - 1:fx[1], fx[0] + 2:fx[2] - 2]   # the back shows where the head was
                over(top, np.roll(f, nod, 0))
            top = np.roll(top, low - up, 0); 
            if sway: top = np.roll(top, sway, 1)
            over(out, top); return out
        fr = []
        for i in range(8): t = i / 8; la, lb = way(t, .5, 1.5, 3), way((t + .5) % 1, .5, 1.5, 3); s = 1 if r == 0 else -1; fr.append(front(max(0, la[1] + s * la[0] + .5), max(0, lb[1] + s * lb[0] + .5), 1 if i % 4 in (2, 3) else 0, (0, 1, 1, 0, 0, -1, -1, 0)[i] if w0 > 32 and not bird else 0))
        for i in range(8): t = i / 8; air = (0, 0, 1, 2, 2, 1, 0, 0)[i]; la, lb = way(t, .3, 2, 4), way((t + .3) % 1, .3, 2, 4); fr.append(front(la[1] + air, lb[1] + air, air))
        fr += [front(0, 0), front(0, 0, nod=1), front(0, 0, sway=1), front(0, 0, sway=-1), front(0, 0, nod=rnd(drop * .5), low=2 if k.get('sits') else 0), front(0, 0, nod=drop, low=4 if k.get('sits') else 0), front(0, 0, nod=drop - 1, low=4 if k.get('sits') else 0), front(0, 0, nod=-1)]
        rows[r] = fr
    page = Image.new('RGBA', (W * 8, H * 12)); [page.paste(Image.fromarray(f), (i % 8 * W, (r * 3 + i // 8) * H)) for r in range(4) for i, f in enumerate(rows[r])]; os.makedirs(OUT, exist_ok=True); page.save(f'{OUT}/{name}.png', optimize=True)
    return f"{kind} {2 * R / k['down'] / k['ppu']:.3f} {2 * R * 1.35 / .28 / k['ppu']:.3f}"
if __name__ == '__main__':
    info = sorted({sheet(f[:-4], f[:-4].split('_')[0]) for f in sorted(os.listdir(SRC)) if f.endswith('.png')}); open(f'{OUT}/strides.txt', 'w', newline='\n').write('\n'.join(info) + '\n'); print('\n'.join(info))
