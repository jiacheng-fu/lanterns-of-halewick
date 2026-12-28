"""Monsters of the Long Strand. The crab, the sandhopper, the gull, the jelly, the heap of weed and the Lodger are drawn here, from rounded parts that are lit
from the upper left and set down with dark outlines; the drowned sailor and the weed wife are dyed from pictures the game already uses.
Usage: make_strand_art.py <Resources/Monsters>. Then run make_monster_moves.py with the same names."""
import sys, math
import numpy as np
from PIL import Image
M = sys.argv[1]; rng = np.random.default_rng(5)
INK = (26, 18, 26)
ORANGE = [(74, 24, 22), (132, 44, 28), (190, 78, 38), (226, 124, 58), (250, 184, 108)]; WEED = [(22, 28, 16), (46, 54, 24), (84, 90, 34), (128, 130, 52), (182, 176, 88)]; SANDY = [(84, 58, 44), (140, 102, 72), (190, 150, 106), (224, 192, 146), (248, 228, 190)]
WHITE = [(92, 98, 118), (144, 152, 170), (194, 202, 212), (228, 234, 238), (252, 254, 252)]; SLATE = [(24, 26, 36), (44, 48, 62), (68, 74, 90), (98, 106, 122), (138, 148, 160)]; YELLOW = [(130, 76, 20), (184, 116, 26), (226, 164, 40), (246, 204, 84), (254, 236, 150)]
GLASS = [(70, 58, 128), (112, 98, 176), (158, 148, 214), (204, 200, 240), (244, 244, 254)]; PINK = [(110, 42, 92), (158, 74, 130), (206, 118, 166), (236, 170, 200), (252, 220, 232)]; WOOD = [(42, 26, 22), (74, 48, 34), (112, 76, 50), (150, 108, 72), (188, 146, 102)]; GOLD = [(96, 60, 20), (150, 100, 30), (204, 150, 48), (238, 196, 88), (254, 236, 160)]
class Pic:
    def __init__(s, w, h): s.w, s.h = w, h; s.a = np.zeros((h, w, 4), np.uint8); s.y, s.x = np.mgrid[0:h, 0:w].astype(float); s.x += .5; s.y += .5
    def lay(s, on, light, ramp, line=True, grain=.028, outer=None):
        """light is 0 to 1. The rim of every part is dark, and darkest where it lies on something else"""
        if not on.any(): return
        g = np.clip(light + rng.normal(0, grain, on.shape), 0, .999); c = np.array(ramp)[(g * len(ramp)).astype(int)]; s.a[on, :3] = c[on]; s.a[on, 3] = 255
        if line:
            q = np.pad(on, 1); edge = on & ~(q[:-2, 1:-1] & q[2:, 1:-1] & q[1:-1, :-2] & q[1:-1, 2:]); s.a[edge, :3] = outer or (np.array(ramp[0]) * .55 + np.array(INK) * .25).astype(int)
    def ell(s, cx, cy, rx, ry, ramp, turn=0, line=True, grain=.028, more=None, cut=None):
        t = math.radians(turn); dx, dy = s.x - cx, s.y - cy; u = (dx * math.cos(t) + dy * math.sin(t)) / rx; v = (-dx * math.sin(t) + dy * math.cos(t)) / ry; d = u * u + v * v; on = d < 1
        if cut is not None: on &= cut
        z = np.sqrt(np.clip(1 - d, 0, 1)); nx = u * math.cos(t) - v * math.sin(t); ny = u * math.sin(t) + v * math.cos(t); l = .42 - nx * .24 - ny * .42 + z * .2
        if more is not None: l = l + more(u, v)
        s.lay(on, l, ramp, line, grain)
    def cap(s, p, q, r0, r1, ramp, line=True, grain=.028, more=None):
        """a limb from p to q, r0 thick at one end and r1 at the other"""
        dx, dy = q[0] - p[0], q[1] - p[1]; n = max(.01, math.hypot(dx, dy)); t = np.clip(((s.x - p[0]) * dx + (s.y - p[1]) * dy) / (n * n), 0, 1); cx, cy = p[0] + t * dx, p[1] + t * dy; r = r0 + (r1 - r0) * t; d = np.hypot(s.x - cx, s.y - cy); on = d < r; l = .5 + ((cx - s.x) * .3 + (cy - s.y) * .5) / np.maximum(r, .6)
        if more is not None: l = l + more(t, d / np.maximum(r, .01))
        s.lay(on, l, ramp, line and max(r0, r1) > 1.3, grain)
    def path(s, pts, r0, r1, ramp, **k):
        for i in range(len(pts) - 1): a, b = i / (len(pts) - 1), (i + 1) / (len(pts) - 1); s.cap(pts[i], pts[i + 1], r0 + (r1 - r0) * a, r0 + (r1 - r0) * b, ramp, **k)
    def poly(s, pts, light, ramp, line=True, grain=.04):
        on = np.zeros((s.h, s.w), bool); n = len(pts)
        for i in range(n):
            (x0, y0), (x1, y1) = pts[i], pts[(i + 1) % n]; c = (y0 > s.y) != (y1 > s.y); on ^= c & (s.x < (x1 - x0) * (s.y - y0) / ((y1 - y0) or 1e-9) + x0)
        s.lay(on, light(s.x, s.y) if callable(light) else np.full(on.shape, light), ramp, line, grain); return on
    def dot(s, x, y, c, w=1, h=1): s.a[int(y):int(y) + h, int(x):int(x) + w] = [*c, 255]
    def ribbon(s, x, y, long, sway, ph, r=1.7, ramp=WEED, bladder=True):
        """a strand of wrack, with the little bladders that hold it up in the water"""
        pts = [(x + sway * math.sin(ph + t * 1.1) * t / 3, y + long * t / 6) for t in range(7)]; s.path(pts, r, r * .5, ramp, more=lambda t, d: np.where(d < .3, .16, 0))
        if bladder:
            for i in (2, 4): s.ell(pts[i][0] + (1.6 if i == 2 else -1.6), pts[i][1], 1.9, 1.7, [ramp[1], ramp[2], ramp[3], ramp[4], (222, 214, 130)], line=False)
    def save(s, name):
        ys, xs = np.nonzero(s.a[..., 3]); im = Image.fromarray(s.a[ys.min():ys.max() + 1, xs.min():xs.max() + 1]); im.save(f'{M}/{name}.png', optimize=True); print(name, im.size, xs.min(), ys.min())
def claw(p, x, y, s, ramp, open_=.5, flip=1, notch=True):
    """a pincer that points up and to one side"""
    p.ell(x, y, 8 * s, 6.4 * s, ramp, -28 * flip); a = (x + 4 * s * flip, y - 4 * s)
    p.path([(a[0] - 3 * s * flip, a[1] + 1 * s), (a[0] - 1.5 * s * flip, a[1] - 6 * s), (a[0] + 3.5 * s * flip, a[1] - 11 * s)], 3.6 * s, .9 * s, ramp)
    p.path([(a[0] + 3 * s * flip, a[1] + 2 * s), (a[0] + (7 + open_ * 3) * s * flip, a[1] - 2.5 * s), (a[0] + (7 + open_ * 2) * s * flip, a[1] - 8.5 * s)], 3 * s, .8 * s, ramp)

# ---- the Weedback: a shore crab under a wig of wrack
p = Pic(92, 70)
for i, (x, y) in enumerate(((27, 60), (17, 57), (12, 50))): p.path([(34, 42), (22 - i * 4, 42 - i * 3), (x - 1, y + 4)], 2.6, 1, ORANGE)
for i, (x, y) in enumerate(((61, 60), (71, 57), (76, 50))): p.path([(54, 42), (66 + i * 4, 42 - i * 3), (x + 1, y + 4)], 2.6, 1, ORANGE)
p.path([(30, 42), (20, 40), (15, 34)], 3, 2.6, ORANGE); claw(p, 13, 30, .72, ORANGE, .3, -1); p.path([(58, 42), (68, 42), (73, 36)], 3.4, 3.2, ORANGE); claw(p, 75, 29, 1.12, ORANGE, .6, 1)
p.ell(44, 41, 21, 11.5, ORANGE, more=lambda u, v: np.where(np.sin(u * 9) * np.sin(v * 7 + 2) > .7, .14, 0)); p.ell(44, 46.5, 13, 5, SANDY, line=False)
for i, x in enumerate((25, 30, 35, 41, 47, 53, 58, 62)): p.ribbon(x, 32 - 5 * math.cos((x - 44) / 14) - (i % 2), 13 + (i * 5) % 7, 2.2, i * 1.7, 2.1)
p.ell(43, 28.5, 15, 5.4, WEED, more=lambda u, v: .16 * np.sin(u * 14 + v * 5)); p.ell(31, 28, 2.4, 2.2, SANDY)
for x in (39, 51): p.cap((x, 37), (x + (x - 45) * .3, 26), 1.9, 1.6, ORANGE); p.ell(x + (x - 45) * .34, 24.6, 3, 3, [INK, INK, (60, 50, 60), (60, 50, 60), WHITE[4]])
for x in (40, 46): p.cap((x, 47), (x + (x - 43) * .5, 51), 1.4, .8, SANDY)
p.save('weedback')

# ---- the Strand Hopper: a sand flea as big as a dog, folded ready to jump
p = Pic(80, 70); mid = [(24 + 20 * math.cos(a), 36 + 17 * math.sin(a)) for a in np.linspace(2.75, 5.6, 9)]
for i in range(3): p.path([(28 + i * 6, 36), (22 + i * 7, 46), (30 + i * 6, 55)], 2.2, .9, SANDY)
p.path([(12, 40), (20, 50), (10, 54), (6, 60)], 3.4, 1.1, SANDY); p.path([(16, 40), (25, 51), (15, 57), (12, 61)], 3.4, 1.1, SANDY)   # the hind legs it jumps with
for i, (x, y) in enumerate(mid): p.ell(x + 3, y, 6.4 + 3.6 * math.sin((i + 1) / 10 * math.pi), 9.2 - abs(i - 5) * .6, SANDY, 18 * (i - 4) + 20, more=lambda u, v: np.where(np.abs(u) > .72, -.12, 0) + np.where((v > -.1) & (v < .12), .1, 0))
p.ell(45, 32, 8, 7.4, SANDY, 25); p.ell(47, 30.4, 2.8, 2.8, [INK, INK, (70, 40, 50), (120, 60, 60), WHITE[4]])
for a, b, c in (((50, 28), (60, 20), (70, 22)), ((50, 30), (62, 27), (71, 32)), ((49, 35), (57, 38), (62, 44))): p.path([a, b, c], 1.5, .7, PINK)
for i in range(3): p.path([(42 + i * 2, 38), (45 + i * 4, 46), (41 + i * 4, 52)], 1.9, .8, SANDY)
p.save('hopper')

# ---- the Blackback: a gull that has stopped asking
p = Pic(110, 90)
def wing(root, tip, drop, ramp, n=7, back=False):
    for i in range(n):   # long feathers first, then the arm over them
        t = i / (n - 1); b = (root[0] + (tip[0] - root[0]) * (.25 + .75 * t), root[1] + (tip[1] - root[1]) * (.25 + .75 * t)); e = (b[0] - 6 - 9 * (1 - t), b[1] + drop * (1 - .62 * t)); p.cap(b, e, 3.2, 1.4, ramp if t < .82 else SLATE[:3] + SLATE[1:3]); p.ell(e[0], e[1], 1.6, 1.8, WHITE, line=False)
    p.path([root, ((root[0] + tip[0]) / 2 + 2, (root[1] + tip[1]) / 2 - 4), tip], 5, 1.8, ramp)
wing((52, 46), (30, 8), 20, SLATE); p.poly([(18, 50), (34, 44), (36, 54), (16, 58), (20, 54)], .7, WHITE)   # far wing, tail
p.ell(50, 50, 20, 9.4, WHITE, -8); p.path([(64, 46), (71, 41)], 7, 6, WHITE); p.ell(74, 38, 7.4, 6.6, WHITE)
p.poly([(79, 35), (92, 36), (95, 41), (92, 40), (80, 39)], .62, YELLOW); p.poly([(79, 40), (90, 43), (88, 45), (78, 43)], .4, YELLOW); p.dot(89, 41, (210, 44, 40), 2, 2); p.dot(75, 35, (240, 200, 60), 3, 3); p.dot(76, 36, INK, 2, 1); p.path([(71, 33), (78, 34)], .8, .8, SLATE)
for x in (46, 54): p.path([(x, 57), (x - 5, 64), (x + 1, 68)], 1.6, 1.2, YELLOW); p.path([(x + 1, 68), (x + 6, 67)], 1.2, .7, YELLOW); p.path([(x + 1, 68), (x + 4, 71)], 1.2, .7, YELLOW)
wing((56, 44), (66, 4), 22, SLATE)
p.save('blackback')

# ---- the Glass Bell: a moon jelly that never went home with the tide
p = Pic(70, 90)
for i, x in enumerate(np.linspace(17, 53, 9)): p.path([(x + 3.2 * math.sin(i * 1.9 + t * .9) * t / 5, 32 + t * (6.4 - abs(i - 4) * .55)) for t in range(8)], 1.3, .6, GLASS if i % 2 else PINK, line=False)
for i, x in enumerate((28, 35, 42)): p.path([(x + 3.6 * math.sin(i * 2 + t), 30 + t * 5.4) for t in range(7)], 4.2, 1.3, PINK, more=lambda t, d: .12 * np.sin(t * 9))
p.ell(35, 28, 22, 21, GLASS, cut=p.y < 33, more=lambda u, v: np.where(np.abs(np.sin(np.arctan2(u, -v - .4) * 7)) < .16, .16, 0) - .1 * (v > .1))
for x in np.linspace(16, 54, 9): p.ell(x, 33, 2.9, 2.5, GLASS)
for a in (0, 90, 180, 270): p.ell(35 + 7 * math.cos(math.radians(a + 45)), 22 + 4.6 * math.sin(math.radians(a + 45)), 4.4, 3.2, PINK, line=False)   # the four rings that every moon jelly has
p.ell(26, 15, 5, 2.4, [WHITE[4]] * 5, -34, line=False)
p.save('glassbell')

# ---- the Wrack Man: what the tide leaves, standing up
p = Pic(96, 100)
p.path([(36, 66), (33, 80), (30, 93)], 8, 6, WEED); p.path([(56, 66), (59, 80), (62, 93)], 8, 6, WEED); p.ell(46, 46, 20, 25, WEED, more=lambda u, v: .17 * np.sin(u * 11 + np.sin(v * 7) * 2)); p.ell(49, 24, 13, 13, WEED, more=lambda u, v: .16 * np.sin(u * 12 + v * 3))
p.path([(30, 36), (20, 50), (18, 64)], 7, 4.6, WEED); p.path([(62, 36), (74, 44), (80, 38)], 7, 5, WEED); claw(p, 82, 33, .85, ORANGE, .6, 1)
for i in range(26):
    row = i % 3; x = 27 + (i * 7.3) % 40; p.ribbon(x, (22, 38, 54)[row] - 5 * math.cos((x - 46) / 14), 17 + (i * 5) % 11, 3, i * 1.3, 2.4, bladder=i % 2 == 0)
for i, (x, y) in enumerate(((23, 44), (18, 50), (22, 53), (31, 72), (35, 70), (28, 78), (57, 72), (62, 74), (59, 80), (68, 40), (73, 41))): p.ribbon(x, y, 12 + i % 3 * 2, 2.4, i * 1.9, 2.2, bladder=i % 2 == 1)
for i in range(8): p.ribbon(39 + i * 2.9, 13 + abs(i - 3.6) * 1.3, 14 + (i % 3) * 3 - (4 if 3 < i < 7 else 0), 2.4, i * 2.1, 2, bladder=False)
p.ell(52, 26, 6.6, 4.6, [INK] * 5)   # a face, more or less
for x in (49, 55): p.dot(x, 25, (250, 214, 96), 2, 3); p.dot(x, 26, (255, 248, 190), 1, 1)
for x, y in ((36, 44), (57, 52), (44, 62)): p.ell(x, y, 3.2, 2.7, SANDY, more=lambda u, v: .16 * np.sin(np.arctan2(v, u) * 6)); p.dot(x, y, INK, 1, 1)
p.cap((26, 47), (39, 40), 1.5, 1.2, WOOD); p.save('wrackman')

# ---- the Lodger: a hermit crab that needed more room, and found the captain's cabin
p = Pic(170, 150)
for i, (x, y) in enumerate(((52, 134), (40, 130), (32, 122))): p.path([(74, 106), (52 - i * 6, 100 - i * 4), (x - 6, y + 8)], 5.4, 1.8, ORANGE, more=lambda t, d: np.where(np.sin(t * 16) > .5, -.12, 0))
for i, (x, y) in enumerate(((112, 136), (124, 132))): p.path([(98, 108), (114 + i * 8, 104 - i * 3), (x + 6, y + 8)], 5.4, 1.8, ORANGE, more=lambda t, d: np.where(np.sin(t * 16) > .5, -.12, 0))
T = math.radians(-9); q = lambda x, y: (76 + x * math.cos(T) - y * math.sin(T), 62 + x * math.sin(T) + y * math.cos(T))   # the cabin leans back
box = lambda x0, y0, x1, y1: [q(x0, y0), q(x1, y0), q(x1, y1), q(x0, y1)]
def boards(x, y): b = (x - 76) * math.sin(-T) + (y - 62) * math.cos(T); return .56 - np.where(np.mod(b, 6) < 1, .3, 0) + .06 * np.sin(x * .7 + np.floor(b / 6) * 5) - (x - 76) * .004
p.poly([q(-46, -26), q(40, -26), q(46, 38), q(-38, 40)], boards, WOOD); p.poly([q(-52, -34), q(46, -34), q(42, -25), q(-48, -25)], .62, GOLD); p.poly([q(-44, -50), q(34, -50), q(47, -33), q(-53, -33)], boards, [WOOD[0], (92, 40, 34), (134, 58, 44), (168, 84, 62), (200, 122, 90)]); p.poly(box(-41, 2, 44, 6), .55, GOLD)
for x in (-34, -13, 8): 
    p.poly(box(x, -20, x + 16, 0), lambda X, Y: .8 - np.hypot(X - q(x + 8, -9)[0], Y - q(x + 8, -9)[1]) * .05, [(110, 50, 20), (190, 100, 30), (240, 164, 60), (254, 214, 110), (255, 246, 190)])
    for w in (box(x + 7.4, -20, x + 8.9, 0), box(x, -10.6, x + 16, -9.2)): p.poly(w, .2, WOOD, False)
for x in (-46, 41): p.poly(box(x - 2.5, -26, x + 2.5, 36), .62, GOLD)
for x, y in ((-30, 14), (-22, 20), (-34, 24), (30, 14), (24, 22), (36, 26), (-8, 12), (12, 26), (0, 20), (-40, -30), (22, -44)): a = q(x, y); p.ell(a[0], a[1], 3.6, 3, WHITE, more=lambda u, v: np.where(u * u + v * v < .16, -.7, 0))   # barnacles
a = q(-49, -46); p.cap(q(-49, -33), a, 1.8, 1.8, GOLD); p.ell(a[0], a[1] - 5, 5, 6.4, [(150, 90, 20), (226, 160, 50), (252, 214, 110), (255, 242, 180), (255, 252, 226)]); p.poly([(a[0] - 6, a[1] - 11), (a[0], a[1] - 17), (a[0] + 6, a[1] - 11)], .5, GOLD)   # the stern lantern, still lit
for i in range(9): c = q(-40 + i * 9.6, -34 + (i % 2) * 2); p.ribbon(c[0], c[1], 14 + i * 5 % 13, 3, i * 1.8, 2.3)
p.ell(94, 98, 27, 17, ORANGE, 8, more=lambda u, v: np.where(np.sin(u * 13) * np.sin(v * 9 + 1) > .66, .16, 0)); p.ell(100, 108, 15, 8, SANDY, line=False)
for x, y, e in ((94, 84, (90, 66)), (106, 86, (109, 69))): p.cap((x, y), e, 3, 2.6, ORANGE); p.ell(e[0], e[1] - 3, 5, 5, [INK, INK, (56, 40, 60), (90, 66, 90), WHITE[4]])
for a in (((112, 92), (134, 78), (152, 84)), ((112, 96), (138, 92), (156, 102))): p.path(a, 1.7, .7, ORANGE)
p.path([(80, 108), (66, 114), (58, 110)], 7, 6, ORANGE); claw(p, 54, 106, 1.35, ORANGE, .4, -1); p.path([(108, 106), (124, 116), (134, 110)], 8.4, 8, ORANGE); claw(p, 140, 103, 2.15, ORANGE, .7, 1)
for x in (96, 102): p.path([(x, 108), (x + (x - 99) * 1.4, 118)], 2.4, 1.2, SANDY)
p.save('lodger')

# ---- dyed: the drowned hand and the weed wife
def dye(src, out, cols, keep=None):
    m = np.asarray(Image.open(f'{M}/{src}.png').convert('RGBA')).astype(float) / 255; l = m[..., :3] @ [.3, .59, .11]; op = m[..., 3] > .1; lo, hi = np.percentile(l[op], [1, 99]); g = np.clip((l - lo) / (hi - lo), 0, 1); c = np.stack([np.interp(g, np.linspace(0, 1, len(cols)), np.array(cols)[:, i] / 255.) for i in range(3)], -1)
    if keep: c = keep(m, c, g)
    m[..., :3] = c; Image.fromarray((m * 255).clip(0, 255).astype('uint8')).save(f'{M}/{out}.png', optimize=True); print(out, m.shape[1::-1])
def shirt(m, c, g):   # what is left of a striped jersey, and a red neckerchief
    h, w = g.shape; y, x = np.mgrid[0:h, 0:w]; chest = (y > h * .27) & (y < h * .5) & (np.abs(x - w * .5) < w * .24); s = np.where((y // 2 % 2 == 0)[..., None], [.86, .88, .9], [.16, .24, .44]) * (.35 + .75 * g[..., None]); c = np.where(chest[..., None], s, c); neck = (y >= h * .23) & (y <= h * .27) & (np.abs(x - w * .5) < w * .17); return np.where(neck[..., None], np.array([.75, .2, .2]) * (.4 + .8 * g[..., None]), c)
dye('bogman', 'drownedhand', [(12, 20, 30), (34, 62, 74), (72, 112, 114), (126, 164, 150), (214, 232, 206)], shirt)
dye('gorgon', 'weedwife', [(12, 22, 20), (34, 58, 32), (78, 98, 40), (134, 142, 66), (222, 218, 150)], lambda m, c, g: np.where((m[..., 0] > .8)[..., None] & (g > .82)[..., None], [.75, .95, .85], c))
# the wreckers: corsairs with a tarred coat, a yellow oilskin hat and no ship
def tar(m, c, g):
    h, w = g.shape; y, x = np.mgrid[0:h, 0:w]; r, gg, b = m[..., 0], m[..., 1], m[..., 2]; sat = m[..., :3].max(-1) - m[..., :3].min(-1); cloth = (sat > .28) & ~((r > .75) & (gg > .5)); hat = cloth & (y < h * .3); out = m[..., :3].copy(); out[cloth] = c[cloth]; out[hat] = (np.array([1, .8, .3]) * (.25 + .8 * g[..., None]))[hat]; return out
dye('corsair', 'wrecker', [(14, 16, 22), (40, 46, 54), (74, 80, 82), (122, 124, 112), (206, 200, 170)], tar)
