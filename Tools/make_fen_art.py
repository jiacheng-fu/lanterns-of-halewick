"""Art for the Fenmere marsh, all made in code or from pictures the game already uses: thatch, boards, reed mats and mossy stone for Heronwade,
marsh colours for some of the monsters, and the marsh light (drawn here).
Usage: make_fen_art.py <World/Village> <Resources/Monsters> <out dir with v, monsters>"""
import sys
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter
V, M, OUT = sys.argv[1:4]
L = lambda p: np.asarray(Image.open(p).convert('RGB')).astype(float) / 255
W = lambda n, a: Image.fromarray((np.clip(a, 0, 1) * 255).astype('uint8')).save(f'{OUT}/v/Fen{n}.png')
n = 512; y, x = np.mgrid[0:n, 0:n]
def noise(sy, sx, seed):
    a = gaussian_filter(np.random.default_rng(seed).standard_normal((n, n)), (sy, sx), mode='wrap'); return a / a.std()
def ramp(g, cols):
    c = np.array(cols, float); g = np.clip(g, 0, 1); return np.stack([np.interp(g, np.linspace(0, 1, len(c)), c[:, i]) for i in range(3)], -1)

# thatch: long straws that run down the slope, in overlapping courses with a ragged, shaded lower edge
STRAW = [(.17, .14, .11), (.35, .3, .23), (.52, .455, .35), (.68, .61, .48), (.83, .78, .64)]
straw = noise(16, .8, 1) * .1 + noise(26, 2, 2) * .055 + noise(8, .7, 3) * .05; edge = noise(1, 3, 4)[0] * 7; row = (y + edge) % 128      # 0 is the top of a course
g = .56 + straw - np.exp(-row / 9.) * .3 + np.exp(-((row - 118) / 8.) ** 2) * .1 + noise(40, 60, 5) * .035
moss = np.clip((noise(20, 26, 6) + noise(4, 5, 7) * .35 - 1.35) / .5, 0, 1)[..., None]; t = ramp(np.round(g * 26) / 26, STRAW); W('Tiles', t * (1 - moss * .6) + ramp(g, [(.12, .16, .08), (.3, .38, .17), (.5, .58, .28)]) * moss * .6)

# boards that stand upright, silvered by the weather, with a gap and nails between them
B = 64; k = x // B; off = np.random.default_rng(9).normal(0, 1, (8, 3))[k % 8]; u = x % B; grain = noise(30, 1.3, 11) * .045 + noise(60, 4, 12) * .04
knot = np.zeros((n, n))
for i, (cx, cy) in enumerate(np.random.default_rng(13).uniform(0, n, (9, 2))): d = np.hypot((np.abs(x - cx) - 0) * 1.6, np.minimum(np.abs(y - cy), n - np.abs(y - cy)) * .7); knot += np.where(d < 11, np.cos(d * 1.3) * .08 - .05, 0)
g = .55 + off[..., 0] * .06 + grain + knot - (np.minimum(u, B - 1 - u) < 2) * .34 - (np.minimum(u, B - 1 - u) == 2) * .1 + (u == 4) * .07
nail = ((np.abs(u - 14) < 2) | (np.abs(u - 50) < 2)) & ((np.abs(y % 256 - 24) < 2)); g -= nail * .3; WOOD = [(.13, .11, .1), (.31, .26, .22), (.49, .42, .35), (.66, .59, .5), (.82, .77, .68)]
W('Uneven', ramp(np.round(g * 24) / 24, WOOD))
# plain grain along x, for posts, beams and planks
g = .5 + noise(1.3, 40, 21) * .055 + noise(4, 70, 22) * .05 + noise(12, 20, 23) * .02 - (noise(1, 50, 24) > 2.1) * .14; W('Brick', ramp(np.round(g * 24) / 24, WOOD))

# reed mat: bundles woven over and under
c = 32; a, b = x // c, y // c; over = (a + b) % 2 == 0; s1 = noise(1, 9, 31) * .05; s2 = noise(9, 1, 32) * .05; round1 = np.sin((y % c + .5) / c * np.pi); round2 = np.sin((x % c + .5) / c * np.pi); g = np.where(over, .36 + .3 * round1 ** .6 + s1, .28 + .3 * round2 ** .6 + s2); strands = np.where(over, (y % 8 == 0), (x % 8 == 0)) * .12; ends = np.where(over, np.minimum(x % c, c - 1 - x % c), np.minimum(y % c, c - 1 - y % c)); g -= strands + np.exp(-ends / 2.2) * .13
W('Plaster', ramp(np.round((g + noise(40, 40, 33) * .03 + .1) * 24) / 24, [(.21, .16, .11), (.43, .35, .24), (.62, .53, .38), (.77, .69, .52), (.88, .82, .67)]))

# stone gone green at the foot; painted trim wood a little greyer than the coast's
r = L(f'{V}/CoastRock.png'); l = r.mean(-1); g = np.clip((l - np.percentile(l, 1)) / np.ptp(np.percentile(l, [1, 99])), 0, 1); m = np.clip((noise(12, 16, 41) + noise(3, 3, 42) * .4 - .3) / .8, 0, 1)[..., None]
W('Rock', ramp(g, [(.13, .16, .16), (.3, .35, .34), (.5, .55, .52), (.72, .76, .7)]) * (1 - m * .55) + ramp(g, [(.1, .15, .07), (.28, .38, .16), (.5, .6, .3)]) * m * .55)
w = L(f'{V}/CoastWood.png'); W('Wood', w * [.8, .76, .7])

# ---- monsters
def dye(src, out, cols, keep=None, mix=1.):
    m = np.asarray(Image.open(f'{M}/{src}.png').convert('RGBA')).astype(float) / 255; l = m[..., :3] @ [.3, .59, .11]; op = m[..., 3] > .1; lo, hi = np.percentile(l[op], [1, 99]); c = ramp((l - lo) / (hi - lo), np.array(cols) / 255.)
    if keep is not None: k = keep(m)[..., None]; c = np.where(k, m[..., :3], c)
    m[..., :3] = c * mix + m[..., :3] * (1 - mix); Image.fromarray((m * 255).clip(0, 255).astype('uint8')).save(f'{OUT}/monsters/{out}.png')
dye('goblin', 'bogling', [(18, 26, 34), (38, 74, 82), (74, 128, 118), (150, 190, 150), (232, 240, 200)], None, .82)
dye('eel', 'leech', [(24, 10, 20), (78, 22, 34), (140, 44, 48), (196, 98, 82), (238, 190, 150)])
dye('skeleton', 'bogman', [(22, 14, 10), (66, 42, 24), (112, 76, 42), (156, 116, 66), (206, 176, 112)])
dye('octo', 'mudling', [(20, 24, 16), (52, 62, 34), (96, 104, 56), (152, 152, 88), (222, 214, 150)])
dye('horror', 'mirelord', [(8, 16, 20), (24, 54, 54), (56, 102, 84), (120, 158, 104), (214, 232, 160)], lambda m: (m[..., 0] > .55) & (m[..., 1] < .35))
# the marsh light: a pale flame with a face that is almost not there
h, w = 34, 24; Y, X = np.mgrid[0:h, 0:w]; u = X - 11.5; v = 22 - Y; wide = np.where(v < 0, np.sqrt(np.clip(81 - v * v * 1.1, 0, None)), 9 * np.clip(1 - v / 21., 0, 1) ** .8); sway = np.where(v > 0, np.sin(v * .33) * v * .16, 0); d = np.abs(u - sway) / np.maximum(wide, .01); on = (d < 1) & (wide > .8)
core = np.clip(1.15 - d * .75 - np.clip(v, 0, None) * .025 - np.clip(-v - 3, 0, None) * .03, 0, 1); c = ramp(np.round(core * 5) / 5, np.array([(10, 62, 74), (22, 134, 134), (72, 206, 178), (170, 246, 210), (244, 255, 238)]) / 255.); o = np.zeros((h, w, 4)); o[on, :3] = c[on]; o[on, 3] = 1
for ex in (8, 15): o[20:24, ex:ex + 2] = [.03, .2, .25, 1]
o[27:28, 10:14] = [.03, .2, .25, 1]
for px, py in ((3, 6), (19, 3), (20, 11), (4, 13)): o[py:py + 2, px:px + 2] = [.45, .93, .8, 1]
Image.fromarray((o * 255).astype('uint8')).save(f'{OUT}/monsters/wisp.png')
