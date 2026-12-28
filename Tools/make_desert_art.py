"""Art for the Suncleft desert, all made from pictures the game already uses: mudbrick, sandstone and glazed-tile textures for Amberwell,
pack camels (from Daniel Eddeland's llama) and desert colours for some of the monsters.
Usage: make_desert_art.py <World/Village> <Resources/Monsters> <llama_walk.png> <out dir with v, animals, monsters>"""
import sys, colorsys
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter
V, M, LLAMA, OUT = sys.argv[1:5]
L = lambda p: np.asarray(Image.open(p).convert('RGB')).astype(float) / 255
W = lambda n, a: Image.fromarray((np.clip(a, 0, 1) * 255).astype('uint8')).save(f'{OUT}/v/Dune{n}.png')
lum = lambda a: a.mean(-1, keepdims=True)
def noise(n, s, seed, stretch=1):
    a = gaussian_filter(np.random.default_rng(seed).standard_normal((n, n)), (s, s * stretch), mode='wrap'); return a / a.std()
def ramp(g, cols):
    c = np.array(cols, float); return np.stack([np.interp(g, np.linspace(0, 1, len(c)), c[:, i]) for i in range(3)], -1)
def rank(g): r = np.argsort(np.argsort(g.ravel())).reshape(g.shape) / (g.size - 1); return r

# ---- textures. Mudbrick: courses of hand-made bricks under a skin of mud plaster that has come away in places
n = 512; y, x = np.mgrid[0:n, 0:n]; row = y // 32; off = (row % 2) * 32 + (noise(n, 14, 3) * 2.2); u = (x + off) % 64; v = (y + noise(n, 18, 4) * 1.8) % 32
tone = np.random.default_rng(5).normal(0, .05, (16, 9))[row % 16, ((x + (row % 2) * 32) // 64) % 8]
joint = np.clip(np.minimum(np.minimum(u, 64 - u), np.minimum(v, 32 - v)) / 3.2 - .3, 0, 1); lit = np.exp(-((v - 26) / 3.) ** 2) * .07
g = .56 + tone + lit * joint - (1 - joint) * .2 + noise(n, 1.1, 6) * .012 + noise(n, 24, 7) * .03
mud = [(.36, .2, .12), (.55, .33, .2), (.72, .46, .29), (.86, .62, .42)]; brick = ramp(np.clip((g - .25) / .5, 0, 1), mud)
p = L(f'{V}/FarmPlaster.png'); k = lum(p)[..., 0]; k = (k - k.mean()) / k.std()
straw = (noise(n, .8, 8, 6) > 2.35) * .07 - (noise(n, .8, 9, 5) > 2.5) * .07; skin = np.clip(.62 + k * .07 + noise(n, 30, 10) * .035 + straw + noise(n, 1, 11) * .008, 0, 1)
skin = np.round(skin * 40) / 40; plaster = ramp(skin, [(.4, .23, .14), (.66, .43, .28), (.86, .63, .44), (.97, .8, .62)])
hole = noise(n, 22, 12) + noise(n, 5, 13) * .32; bare = np.clip((hole - 1.75) / .08, 0, 1)[..., None]; rim = np.exp(-((hole - 1.7) / .07) ** 2)[..., None] * .12
# the bricks only show through faintly: the sheet comes round every two metres, and open holes made polka dots of a whole town
bare = bare * .2; W('Plaster', plaster * (1 - bare) + brick * .93 * bare + rim * .15); W('Brick', brick)
sand = [(.33, .19, .12), (.58, .37, .23), (.79, .57, .37), (.93, .78, .58)]
for a, b in (('Uneven', 'FarmUneven'), ('Rock', 'CoastRock')): t = gaussian_filter(L(f'{V}/{b}.png').mean(-1), .4); W(a, ramp(np.clip((t - np.percentile(t, 1)) / (np.percentile(t, 99) - np.percentile(t, 1)), 0, 1) * .9 + .05, sand))
W('Wood', L(f'{V}/FarmWood.png') * [.95, .82, .72])
# glazed fish-scale tiles
s = 64; r = y // 32; cx = (x + (r % 2) * 32) % 64 - 32; cy = y % 32
def scale(cx, cy): return np.sqrt((cx / 31.) ** 2 + (cy / 38.) ** 2)
inside = scale(cx, cy) < 1; d = np.where(inside, scale(cx, cy), scale(np.where(cx > 0, cx - 32, cx + 32), cy + 32) * .86); hue = np.random.default_rng(15).normal(0, 1, (17, 9))
who = np.where(inside, hue[r % 16, ((x + (r % 2) * 32) // 64) % 8], hue[(r - 1) % 16, ((x + (r % 2) * 32 + 32) // 64) % 8]); g = np.clip(.62 + who * .07 - np.clip(d - .8, 0, 1) * 1.8 + np.exp(-((d - .72) / .06) ** 2) * .13 * (cx < 8) + noise(n, 2, 16) * .015, 0, 1)
W('Tiles', ramp(g, [(.03, .13, .17), (.07, .36, .42), (.16, .6, .64), (.55, .87, .84)]))
c = L(f'{V}/CoastPave.png'); W('Pave', ramp(np.clip(rank(c.mean(-1)) * .8 + (c.mean(-1) - c.mean()) * .5 + .1, 0, 1), [(.35, .22, .14), (.6, .42, .28), (.74, .55, .38), (.88, .71, .52)]))

# ---- camels: longer neck held forward, a hump, tan wool, a woven saddle cloth with a tassel, and loaded baskets on some
a = np.asarray(Image.open(LLAMA).convert('RGBA')).astype(int)
def camel(name, cloth, pack):
    C = 128; frames = np.zeros((C * 4, C * 4, 4), 'uint8'); tan = [(62, 38, 26), (126, 82, 50), (181, 126, 78), (214, 164, 108), (236, 197, 146)]
    for r in range(4):
        for f in range(4):
            q = a[r * C:(r + 1) * C, f * C:(f + 1) * C].copy(); t0 = np.nonzero((q[..., 3] > 40).any(1))[0].min(); q[:t0 + 9, :, 3] = 0; al = q[..., 3] > 40; l = q[..., :3].mean(-1) / 255.; t = ramp(np.clip((l - .1) / .85, 0, 1) ** 1.15, tan); o = np.zeros((C, C, 4)); o[..., :3] = t; o[..., 3] = al * 255
            ys, xs = np.nonzero(al); o[(l < .3) & al, :3] = tan[0]; o[t0 + 9, al[t0 + 9], :3] = tan[0]; e = np.nonzero(al[t0 + 11])[0]; ears = [e.min() - 1, e.max() + 1] if r in (0, 2) else [e.min() + 2 if r == 1 else e.max() - 2]
            for ex in ears: o[t0 + 10:t0 + 13, ex - 1:ex + 1] = [*tan[0], 255]
            Y, X = np.mgrid[0:C, 0:C]; dark = np.array([52, 31, 22, 255.])
            side = r in (1, 3); face = 1 if r == 1 else -1; body = [i for i in range(ys.min(), ys.max()) if al[i].sum() > 26] if side else None
            if side:
                top = body[0] if body else ys.min() + 30; mid = int(np.median(xs[(ys > top) & (ys < top + 12)])) - face * 3
                h = ((X - mid) / 11.5) ** 2 + ((Y - top - 4) / 13.) ** 2; hump = (h < 1) & (Y < top + 5); shade = np.clip(.72 - (h ** .5) * .35 + (top - Y) * .012, 0, 1); hc = np.concatenate([ramp(shade, tan), np.full((C, C, 1), 255)], -1); line = (h < 1.22) & (Y < top + 3) & ~hump & ~al
                o[line] = dark; o[hump] = hc[hump]
                cl = (np.abs(X - mid) < 12 - (Y < top - 4) * 3) & (Y > top - 5) & (Y < top + 11) & (al | hump); band = (Y - top) % 5
                cc = np.array(cloth); o[cl, :3] = np.where((band[cl] == 0)[:, None], cc[1], np.where((band[cl] == 2)[:, None] & ((X[cl] // 2) % 2 == 0)[:, None], cc[2], cc[0])); fr = (np.abs(X - mid) < 12) & (Y >= top + 11) & (Y < top + 14) & (X % 2 == 0); o[fr] = [*cc[1], 255]
                if pack:
                    b = (np.abs(X - mid) < 8) & (Y > top - 1) & (Y < top + 11); e = b & ((np.abs(X - mid) == 7) | (Y == top) | (Y == top + 10)); o[b, :3] = np.where((((X + Y) // 2) % 2 == 0)[b][:, None], (176, 122, 66), (142, 94, 50)); o[e, :3] = (84, 52, 30)
            else:
                cx = int(np.median(xs)); top = ys.min() + (19 if r == 2 else 19); w = 9
                h = ((X - cx) / 9.) ** 2 + ((Y - top + 4) / 10.) ** 2
                if r == 0:                                                         # from behind the hump stands in front of the neck
                    hump = (h < 1) & (Y < top + 5); o[(h < 1.3) & (Y < top + 4) & ~hump & ~al] = dark; o[hump] = np.concatenate([ramp(np.clip(.8 - h ** .5 * .4, 0, 1), tan), np.full((C, C, 1), 255)], -1)[hump]
                cc = np.array(cloth); lo, hi = (top + 2, top + 13) if r == 0 else (top + 10, top + 22)
                for sg in (-1, 1): cl = (np.abs(X - cx - sg * 11) < 4) & (Y > lo) & (Y < hi); o[cl & al, :3] = np.where(((Y[cl & al] - lo) % 5 == 0)[:, None], cc[1], cc[0])
                if pack:
                    for sg in (-1, 1): b = (np.abs(X - cx - sg * 16) < 5) & (Y > lo + 1) & (Y < hi + 1); e = b & ((np.abs(X - cx - sg * 16) == 4) | (Y == lo + 2) | (Y == hi)); o[b] = [160, 110, 60, 255]; o[b & (((X + Y) // 2) % 2 == 0), :3] = (184, 130, 74); o[e, :3] = (84, 52, 30)
            frames[r * C:(r + 1) * C, f * C:(f + 1) * C] = o.clip(0, 255).astype('uint8')
    # crop every frame to the same box so the feet stand on the lower edge
    z = frames.reshape(4, C, 4, C, 4)[..., 3].max((0, 2)); ys, xs = np.nonzero(z); half = max(C // 2 - xs.min(), xs.max() + 1 - C // 2) + 1; y0, y1 = ys.min() - 1, ys.max() + 1; out = np.zeros(((y1 - y0) * 4, half * 8, 4), 'uint8')
    for r in range(4):
        low = max(np.nonzero(frames[r * C:(r + 1) * C, f * C:(f + 1) * C, 3].any(1))[0].max() for f in range(4)) + 1; up = y1 - low
        for f in range(4): t = frames[r * C + y0:r * C + y1, f * C + C // 2 - half:f * C + C // 2 + half]; out[r * (y1 - y0):(r + 1) * (y1 - y0), f * half * 2:(f + 1) * half * 2] = np.roll(t, up, 0)
    Image.fromarray(out).save(f'{OUT}/animals/{name}.png'); print(name, out.shape)
camel('camel_red', [(168, 44, 40), (232, 182, 74), (240, 226, 190)], False); camel('camel_blue', [(36, 92, 132), (236, 214, 160), (214, 110, 54)], True)

# ---- monsters: a new colour ramp by brightness, keeping bright saturated details such as eyes
def dye(src, out, cols, keep=None, mix=1.):
    m = np.asarray(Image.open(f'{M}/{src}.png').convert('RGBA')).astype(float) / 255; l = m[..., :3] @ [.3, .59, .11]; op = m[..., 3] > .1; lo, hi = np.percentile(l[op], [1, 99]); c = ramp(np.clip((l - lo) / (hi - lo), 0, 1), np.array(cols) / 255.)
    if keep is not None: k = keep(m)[..., None]; c = np.where(k, m[..., :3], c)
    m[..., :3] = c * mix + m[..., :3] * (1 - mix); Image.fromarray((m * 255).clip(0, 255).astype('uint8')).save(f'{OUT}/monsters/{out}.png'); return (m * 255).astype('uint8')
red = lambda m: (m[..., 0] > .55) & (m[..., 1] < .3)
dye('golem', 'idol', [(48, 26, 20), (124, 76, 46), (186, 130, 80), (230, 188, 128), (255, 232, 182)], red)
dye('wyrm', 'sunwyrm', [(44, 18, 22), (124, 48, 30), (206, 112, 42), (244, 184, 82), (255, 238, 178)])
dye('eel', 'viper', [(46, 28, 20), (120, 84, 44), (190, 146, 78), (232, 200, 130), (150, 60, 44)])
dye('horror', 'stalker', [(40, 26, 26), (106, 66, 54), (170, 122, 88), (218, 180, 132), (246, 226, 184)])
dye('dwarf', 'brigand', [(30, 22, 34), (92, 46, 40), (166, 84, 52), (214, 156, 104), (246, 220, 176)], None, .72)
# the scorpion: the spider's body and legs, with claws in front and a tail curling over
s = np.asarray(Image.open(f'{M}/spider.png').convert('RGBA')).astype(float) / 255; h, w = s.shape[:2]; K = np.zeros((h + 20, w + 24, 4)); K[20:, 6:6 + w] = s; l = K[..., :3].mean(-1); op = K[..., 3] > .1; cols = np.array([(40, 16, 16), (112, 46, 28), (182, 88, 40), (232, 150, 70), (255, 214, 140)]) / 255.
K[..., :3] = np.where(op[..., None], ramp(np.clip(l / .8, 0, 1), cols), 0)
def ball(cx, cy, r, b):
    Y, X = np.mgrid[0:K.shape[0], 0:K.shape[1]]; e = np.sqrt((X - cx) ** 2 + (Y - cy) ** 2); K[(e <= r + .9) & (e > r - .1) & (K[..., 3] < .1)] = [*cols[0], 1]; i = e <= r; t = ramp(np.clip(b - ((X - cx) + (Y - cy)) / (r * 5), 0, 1), cols); K[i] = np.concatenate([t, np.ones(t.shape[:2] + (1,))], -1)[i]
for i in range(9): t = i / 8; ang = np.radians(200 - 205 * t); ball(20 + 13 * np.cos(ang) + 3 * t, 21 - 15 * np.sin(ang), 3.6 - 1.5 * t, .55 + .1 * (i % 2))
for i in range(4): ball(36.5 + i * .5, 24 + i * 1.6, 1.5 - i * .35, .9)
edge = [np.nonzero(K[y0, :, 3] > .1)[0].max() for y0 in (h + 6, h + 10)]
for y0, e in zip((h + 6, h + 10), edge):
    for i in range(3): ball(e - 1 + i * 2, y0 - i, 1.4, .6)
    ball(e + 6.5, y0 - 3.4, 2.9, .72); ball(e + 9.4, y0 - 5.6, 1.4, .82); ball(e + 10, y0 - 2.4, 1.3, .6)
Image.fromarray((K * 255).clip(0, 255).astype('uint8')).save(f'{OUT}/monsters/scorpion.png')
