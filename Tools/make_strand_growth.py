"""Draws the sheet of beach plants and finds for the Long Strand (Resources/Fx/strand_growth.png) and its seals (Resources/Critters/seal_4.png). Everything is made here."""
import math, os, random
from PIL import Image
root = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'RPG', 'Resources')
W, H, C = 256, 128, 32; im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); px = im.load()
def tone(c, k): return tuple(max(0, min(255, int(v * k))) for v in c) + (255,)
class Cell:
    """A square of the sheet, y upwards, that nothing is drawn outside of."""
    def __init__(s, col, row, size=C): s.x, s.y, s.n = col * C, row * C, size
    def dot(s, x, y, c):
        x, y = int(round(x)), int(round(y))
        if 0 < x < s.n - 1 and 0 <= y < s.n - 1: px[s.x + x, s.y + s.n - 1 - y] = c
    def disc(s, x, y, r, f, sq=1):
        for j in range(int(y - r) - 1, int(y + r) + 2):
            for i in range(int(x - r) - 1, int(x + r) + 2):
                d = math.hypot(i - x, (j - y) / sq)
                if d <= r: s.dot(i, j, f(i - x, j - y, d / max(r, .01)))
def marram(cell, seed, n, heads):
    R = random.Random(seed)
    for i in range(n):
        back = i < n * .45; foot = 16 + R.uniform(-5, 5); lean = (foot - 16) * R.uniform(1, 2.2) + R.uniform(-5, 8); high = R.uniform(15, 29) * (1 if back else .8); droop = R.uniform(0, .35) * abs(lean)
        base = (96, 116, 82) if back else (124, 140, 92); tip = (188, 184, 128) if R.random() < .5 else (152, 166, 112)
        for q in range(64):
            t = q / 63; x = foot + lean * t ** 1.8; y = high * t - droop * t ** 3
            c = [base[k] + (tip[k] - base[k]) * t for k in range(3)]; k = (.62 if back else .86) + .28 * t
            cell.dot(x, y, tone(c, k))
            if not back and t < .55: cell.dot(x + 1, y, tone(c, k * .8))
        if i < heads:
            for q in range(6): cell.dot(foot + lean * 1.02 + (q % 2), high - droop + q - 3, tone((206, 184, 126), .84 + .05 * q))
marram(Cell(0, 0), 3, 17, 2); marram(Cell(1, 0), 8, 14, 0); marram(Cell(2, 0), 14, 19, 4)
def holly():
    c = Cell(3, 0); R = random.Random(5)
    for i in range(11):
        x0 = 16 + R.uniform(-9, 9); y0 = R.uniform(3, 15); a = R.uniform(.2, 2.9)
        for q in range(-4, 5):
            for w in range(-3, 4):
                if abs(w) <= 3.2 - abs(q) * .55 + (1 if q % 2 else 0): c.dot(x0 + q * math.cos(a) - w * math.sin(a), y0 + q * math.sin(a) * .8 + w * math.cos(a), tone((120, 154, 158) if abs(w) != 0 else (190, 210, 204), .72 + .05 * (w + 3) + y0 * .012))
    for x, y in ((9, 18), (16, 22), (23, 17), (13, 13), (20, 12)):
        for q in range(y - 9, y): c.dot(x, q, tone((110, 140, 150), .8))
        c.disc(x, y, 2.6, lambda i, j, d: tone((92, 122, 196), 1.12 - d * .3 + j * .06))
        for a in range(6): c.dot(x + 4 * math.cos(a * 1.05), y - 1 + 2.4 * math.sin(a * 1.05), tone((168, 192, 206), 1))
holly()
def thrift():
    c = Cell(4, 0); R = random.Random(9)
    c.disc(16, 5, 12, lambda i, j, d: tone((86, 122, 74), .66 + .5 * R.random() + j * .03) if j > -5 else (0, 0, 0, 0), .5)
    for i in range(10):
        x = 6 + i * 2.2 + R.uniform(-1, 1); y = R.uniform(14, 24)
        for q in range(8, int(y)): c.dot(x, q, tone((116, 138, 84), .85))
        c.disc(x, y, 2.3, lambda i, j, d: tone((226, 128, 164), 1.1 - d * .3 + j * .07))
        c.dot(x, y + 1, tone((250, 196, 214), 1))
thrift()
def kale():
    c = Cell(5, 0); R = random.Random(12)
    for i in range(12):
        a = math.pi * (i + .5) / 12; L = 13 + 2 * math.sin(i * 2.4)
        for q in range(26):
            t = q / 25; w = 3.6 * math.sin(math.pi * min(1, t * 1.05)) + (1 if q % 4 < 2 else 0)
            for s in range(-5, 6):
                if abs(s) <= w: c.dot(16 + math.cos(a) * L * t - s * math.sin(a), 2 + math.sin(a) * L * t * .95 + s * math.cos(a) * .7, tone((112, 152, 132) if s else (196, 206, 190), .66 + .4 * t + (.1 if s > 0 else 0)))
kale()
def ribbons():
    """Kelp on the sand, seen from above: straps with a wavy rim, all from one root."""
    c = Cell(6, 0); R = random.Random(21)
    for i in range(6):
        a = -.75 + i * .3 + R.uniform(-.1, .1); L = R.uniform(23, 28); ph = R.uniform(0, 6)
        for q in range(70):
            t = q / 69; bend = 2.4 * math.sin(t * 5 + ph); x = 3 + math.cos(a) * L * t - math.sin(a) * bend; y = 15 + math.sin(a) * L * t * .9 + math.cos(a) * bend; w = 1.1 + 2.1 * math.sin(math.pi * t) + .5 * math.sin(q * .9)
            for s in range(-3, 4):
                if abs(s) <= w: k = 1.28 if s == 1 else .68 if abs(s) > w - 1 else .95; c.dot(x - math.sin(a) * s, y + math.cos(a) * s, tone((112, 88, 34) if i % 2 else (92, 94, 36), k))
ribbons()
def wrack():
    c = Cell(7, 0); R = random.Random(33)
    def grow(x, y, a, n):
        if n == 0: return
        for q in range(8):
            for s in (-1, 0, 1): c.dot(x - math.sin(a) * s, y + math.cos(a) * s, tone((96, 76, 30), 1.2 if s == 0 else .74))
            x += math.cos(a); y += math.sin(a)
        c.disc(x, y, 1.7, lambda i, j, d: tone((168, 142, 58), 1.15 - d * .35 + j * .1)); grow(x, y, a + R.uniform(.3, .6), n - 1); grow(x, y, a - R.uniform(.3, .6), n - 1)
    for a, n in ((.1, 2), (.75, 3), (1.35, 2)): grow(6, 7, a, n)
wrack()
def cotton():
    c = Cell(0, 1); R = random.Random(41)
    for i in range(12):
        x = 5 + i * 2; y = R.uniform(13, 25); lean = R.uniform(-3, 4)
        for q in range(int(y)): c.dot(x + lean * (q / y) ** 2, q, tone((128, 140, 88), .62 + q * .014))
        if i % 3 != 2: c.disc(x + lean, y, 2.5, lambda i, j, d: tone((246, 244, 232), 1.02 - d * .18 + j * .02), 1.2)
cotton()
def mussels():
    c = Cell(1, 1); R = random.Random(47)
    for i in range(60):
        a = R.uniform(0, 6.3); r = 12 * math.sqrt(R.random()); x = 16 + math.cos(a) * r; y = 14 + math.sin(a) * r * .75; b = R.uniform(-.7, .7)
        for q in range(-2, 3):
            for s in range(-1, 2):
                if abs(s) <= 1.6 - abs(q) * .5: c.dot(x + q * math.cos(b) - s * math.sin(b), y + q * math.sin(b) + s * math.cos(b), tone((58, 66, 104) if i % 7 else (208, 200, 184), 1.3 if s == 1 else .8))
mussels()
def star():
    c = Cell(2, 1)
    for x, y, r, col, tw in ((11, 20, 9, (226, 112, 66), .3), (22, 9, 7, (206, 92, 110), .9)):
        for j in range(32):
            for i in range(32):
                u, v = i - x, j - y; d = math.hypot(u, v); a = math.atan2(v, u) + tw; e = r * (.36 + .64 * abs(math.cos(a * 2.5)) ** 2.4)
                if d < e: c.dot(i, j, tone(col, .78 if d > e - 1.2 else 1.2 if (i + j) % 3 == 0 and d < e * .7 else 1))
star()
def fill(col, row, f):
    for y in range(C):
        for x in range(C): px[col * C + x, row * C + C - 1 - y] = f(x, y)
def rnd(x, y, s): return random.Random(x * 7919 + y * 104729 + s).random()
fill(3, 1, lambda x, y: tone((222, 214, 190), (.86 + .1 * rnd(x // 6, y, 1) + .06 * rnd(x, y, 2)) * (.62 if rnd(x // 2, y // 2, 3) < .035 else 1)))   # bone
fill(4, 1, lambda x, y: tone((172, 162, 146), .74 + .3 * rnd(x // 9, (y + int(2 * math.sin(x * .3))) % 32, 4) - (.22 if rnd(0, (y + int(2 * math.sin(x * .3))) % 32, 5) < .2 else 0)))   # wood that has been to sea
def paling():
    c = Cell(5, 1)
    for i in range(8):
        x = 2 + i * 4; top = 24 + int(6 * rnd(i, 2, 7)); lean = (rnd(i, 3, 7) - .5) * 3
        for y in range(top):
            for s in (0, 1): c.dot(x + s + lean * y / top, y, tone((150, 130, 104), (.95 if s else .66) + .16 * rnd(i, y // 5, 8)))
    for y in (8, 20):
        for x in range(1, 31): c.dot(x, y + (1 if x % 4 < 2 else 0), tone((92, 88, 84), 1))
paling()
def ball(col, row, c0):
    c = Cell(col, row); c.disc(16, 15, 13, lambda i, j, d: tone(c0, (.62 if d > .86 else 1.05 - d * .3) + (.7 if math.hypot(i + 4, j - 5) < 2.6 else 0) + (.18 if abs(i + j) % 9 == 0 or abs(i - j) % 9 == 0 else 0)))
ball(6, 1, (66, 142, 124)); ball(7, 1, (222, 118, 52))
def pool(col, seed):
    """A tide pool from above: a rim of weed and shells, clear water that gets deep, and who lives there."""
    c = Cell(col, 2, 64); R = random.Random(seed); ph = R.uniform(0, 6)
    for j in range(64):
        for i in range(64):
            u, v = (i - 32) / 29, (j - 32) / 25; a = math.atan2(v, u); e = 1 + .09 * math.sin(a * 3 + ph) + .05 * math.sin(a * 7 + ph * 2); d = math.hypot(u, v) / e
            if d > 1: continue
            if d > .87: c.dot(i, j, tone((104, 92, 60) if rnd(i // 2, j // 2, seed) < .6 else (74, 88, 48), .8 + .4 * rnd(i, j, seed)))
            else:
                k = round((1 - d) * 5) / 5; w = (112 - 78 * k, 184 - 88 * k, 176 - 58 * k); glint = math.sin(i * .32 + 3 * math.sin(j * .2 + ph)) > .96 and d < .8; c.dot(i, j, tone(w, 1.32 if glint else .94 + .08 * rnd(i // 3, j // 3, seed + 1)))
    for q in range(7):
        a = R.uniform(0, 6.3); r = R.uniform(.3, .74); x, y = 32 + 29 * r * math.cos(a), 32 + 25 * r * math.sin(a); kind = q % 3
        if kind == 0:
            col0 = (214, 92, 96) if q else (116, 178, 92)
            for s in range(12): c.disc(x + 4 * math.cos(s * .52), y + 3.4 * math.sin(s * .52), 1.2, lambda i, j, d: tone(col0, 1.15))
            c.disc(x, y, 2.2, lambda i, j, d: tone(col0, .7))
        elif kind == 1: c.disc(x, y, 3.4, lambda i, j, d: tone((92, 58, 104), 1.2 - d * .5 if (i + j) % 2 == 0 else .7))
        else:
            for s in range(5):
                for t in range(6): c.dot(x + t * math.cos(s * 1.256 + q), y + t * math.sin(s * 1.256 + q), tone((236, 138, 74), 1.1 - t * .05)); c.dot(x + 1 + t * .8 * math.cos(s * 1.256 + q), y + t * .8 * math.sin(s * 1.256 + q), tone((236, 138, 74), .9))
pool(0, 51); pool(2, 57)
def slab(seed, col):
    """A flat rock with weed on it, also from above: what lies round a pool."""
    c = Cell(col, 2, 64); R = random.Random(seed); ph = R.uniform(0, 6)
    for j in range(64):
        for i in range(64):
            u, v = (i - 32) / 30, (j - 32) / 28; a = math.atan2(v, u); d = math.hypot(u, v) / (1 + .07 * math.sin(a * 4 + ph) + .08 * math.sin(a * 6 + ph))
            if d < .93: n = rnd(i // 5, j // 4, seed) * .22 + rnd(i, j, seed) * .1; weed = rnd(i // 4, j // 4, seed + 2) < .3; c.dot(i, j, tone((92, 100, 58) if weed else (118, 114, 112), .72 + n + (.12 if (i * 3 + j * 5) % 23 == 0 else 0) - (.2 if d > .86 else 0)))
slab(61, 4)
def net():
    c = Cell(6, 2, 64)
    for x in range(1, 63):
        top = 54 - 7 * math.sin(math.pi * x / 63) - 3 * math.sin(math.pi * 3 * x / 63); low = 8 + 5 * math.sin(x * .19)
        for y in range(63):
            if low < y < top and ((x + y) % 7 == 0 or (x - y) % 7 == 0): c.dot(x, y, tone((92, 112, 104), .8 + .3 * y / 64))
        for s in (0, 1): c.dot(x, top + s, tone((176, 150, 104), 1 if x % 3 else .7))
        c.dot(x, low, tone((130, 112, 84), .9))
    for x in range(6, 62, 10): c.disc(x, 51 - 7 * math.sin(math.pi * x / 63) - 3 * math.sin(math.pi * 3 * x / 63), 3, lambda i, j, d: tone((214, 124, 62) if x % 20 == 6 else (224, 214, 186), 1.1 - d * .3 + j * .05))
net()
os.makedirs(os.path.join(root, 'Fx'), exist_ok=True); os.makedirs('Tools/originals/Fx', exist_ok=True); im.save('Tools/originals/Fx/strand_growth.png')   # then make_fine_growth.py
seals = [   # facing right: asleep, looking up, calling, and only the head in the water
    ["", "", "", "", "", "", "................aaaa....", "....aaaaaaaaaaaabbbbak..", ".aaabbbbbbbbbbbbbbbbbbk.", "aabbbbbbcbbbbbcbbbbbbb..", ".cccccccccdccccccccccc..", "..e.......dd............"],
    ["", "", "..............aaa.......", ".............abbka......", ".............abbbbk.....", "............aabbbw......", "...aaaaaaaaaabbbb.......", ".aaabbbbbbbbbbbbb.......", "aabbbbbcbbbbbbbbb.......", "abbbbbbbbbcbbbbcb.......", ".ccccccccccdccccc.......", "..e.........dd.........."],
    ["", "..............aa.k......", ".............abkbb......", ".............abbb.......", ".............abbbbw.....", "............aabbb.......", "...aaaaaaaaaabbbb.......", ".aaabbbbbbbbbbbbb.......", "aabbbbbcbbbbbbbbb.......", "abbbbbbbbbcbbbbcb.......", ".ccccccccccdccccc.......", ".e..........dd.........."],
    ["", "", "", "", "", "..........aaaa..........", ".........abbkba.........", ".........abbbbbk........", ".........cbbbbw.........", ".......f.ccbbb..f.......", ".....ff.fcccccf..fff....", "........ffff.ff........."]]
key = dict(a=(156, 158, 160), b=(118, 122, 130), c=(84, 88, 100), d=(64, 68, 80), e=(84, 88, 100), k=(28, 28, 36), w=(226, 222, 214), f=(214, 236, 240)); s = Image.new('RGBA', (96, 12), (0, 0, 0, 0))
for n, art in enumerate(seals):
    for y, row in enumerate(art):
        for x, ch in enumerate(row):
            if ch in key: s.putpixel((n * 24 + x, y), key[ch] + (255,))
s.save(os.path.join(root, 'Critters', 'seal_4.png')); print('strand growth done')
