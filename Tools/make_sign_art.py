"""Name boards for the gates, one per place: shaped planks with carved and gilded letters, iron straps and a painted emblem. All drawn here.
Usage: make_sign_art.py <Almendra-Bold.ttf> <World/Village> <Resources/UI, for the round emblems shown on arrival>"""
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
from scipy.ndimage import gaussian_filter, binary_erosion, binary_dilation, distance_transform_edt
FONT, OUT, ROUND = sys.argv[1:4]; W, H, S = 1536, 480, 3; y, x = np.mgrid[0:H, 0:W].astype(float)

def mask(draw):
    im = Image.new('L', (W, H)); draw(ImageDraw.Draw(im)); return np.asarray(im) > 127
def mix(a, b, m): m = np.clip(m, 0, 1)[..., None]; return a * (1 - m) + np.array(b, float) * m
def hexa(s): return np.array([int(s[i:i + 2], 16) for i in (0, 2, 4)]) / 255

# ---- the emblems, drawn round (0,0) in a disc of radius 100
def poly(d, c, pts): d.polygon([(c[0] + a, c[1] + b) for a, b in pts], fill=255)
def disc(d, c, a, b, r, f=255): d.ellipse([c[0] + a - r, c[1] + b - r, c[0] + a + r, c[1] + b + r], fill=f)
def line(d, c, pts, w): d.line([(c[0] + a, c[1] + b) for a, b in pts], fill=255, width=w, joint='curve')
def turn(pts, deg): t = np.radians(deg); return [(a * np.cos(t) - b * np.sin(t), a * np.sin(t) + b * np.cos(t)) for a, b in pts]
def lantern(d, c):
    d.arc([c[0] - 22, c[1] - 84, c[0] + 22, c[1] - 40], 180, 360, fill=255, width=9); poly(d, c, [(-14, -62), (14, -62), (44, -34), (-44, -34)]); poly(d, c, [(-36, -26), (36, -26), (28, 44), (-28, 44)]); poly(d, c, [(-42, 52), (42, 52), (32, 72), (-32, 72)])
    d.polygon([(c[0] + a, c[1] + b) for a, b in [(0, -16), (16, 14), (10, 34), (-10, 34), (-16, 14)]], fill=0)
def leaf(d, c):
    p = [(0, -82), (20, -52), (46, -56), (38, -24), (64, -4), (36, 14), (40, 44), (8, 36), (0, 44), (-8, 36), (-40, 44), (-36, 14), (-64, -4), (-38, -24), (-46, -56), (-20, -52)]; poly(d, c, p); line(d, c, [(0, 30), (0, 84)], 11); d.line([(c[0], c[1] - 50), (c[0], c[1] + 36)], fill=0, width=6)
    for s in (-1, 1):
        for h in (0, 1): d.line([(c[0], c[1] + 18 - h * 34), (c[0] + s * 30, c[1] - 6 - h * 30)], fill=0, width=5)
def wheat(d, c):
    for a in (-24, 0, 24):
        line(d, c, turn([(0, 82), (0, -40)], a * .8), 7)
        for i in range(5):
            for s in (-1, 1): q = turn([(0, 0), (s * 15, -9), (s * 17, -27), (s * 3, -17)], 0); poly(d, c, turn([(u, v - 52 + i * 19) for u, v in q], a * .8))
        poly(d, c, turn([(0, -88), (8, -68), (0, -52), (-8, -68)], a * .8))
    poly(d, c, [(-26, 34), (26, 34), (22, 48), (-22, 48)])
def shell(d, c):
    poly(d, c, [(0, 70)] + [(80 * np.sin(np.radians(t)) * (1 + .05 * np.cos(np.radians(t * 9))), 62 - 128 * np.cos(np.radians(t)) * (1 + .05 * np.cos(np.radians(t * 9)))) for t in np.linspace(-72, 72, 90)]); poly(d, c, [(-28, 52), (28, 52), (22, 78), (-22, 78)])
    for t in (-48, -24, 0, 24, 48): d.line([(c[0], c[1] + 58), (c[0] + 72 * np.sin(np.radians(t)), c[1] + 58 - 108 * np.cos(np.radians(t)))], fill=0, width=6)
def peak(d, c):
    poly(d, c, [(-86, 58), (-14, -72), (18, -20), (36, -44), (88, 58)]); d.line([(c[0] + a, c[1] + b) for a, b in [(-46, -10), (-30, 4), (-16, -16), (0, 6), (14, -14)]], fill=0, width=8); poly(d, c, [(-70, 68), (70, 68), (60, 78), (-60, 78)])
def sun(d, c):
    disc(d, c, 0, 0, 36)
    for i in range(12): poly(d, c, turn([(-11, -46), (11, -46), (0, -90 if i % 2 == 0 else -72)], i * 30))
    disc(d, c, 0, 0, 24, 0); disc(d, c, 0, 0, 15)
def heron(d, c):
    line(d, c, [(-6, 84), (-4, 26)], 7); line(d, c, [(14, 84), (10, 30), (20, 12)], 7); poly(d, c, [(-52, 40), (-30, 2), (6, -14), (30, -2), (28, 20), (4, 34), (-22, 34)]); line(d, c, [(20, 6), (34, -14), (24, -36), (14, -52), (22, -66)], 13); disc(d, c, 24, -68, 12); poly(d, c, [(28, -76), (80, -58), (28, -60)]); line(d, c, [(16, -76), (-12, -84)], 5)
    for a, h in ((-64, 10), (-78, 34), (58, 20)): line(d, c, [(a, 84), (a + 2, h)], 5); line(d, c, [(a + 2, h + 6), (a + 3, h - 22)], 12)

def wheel(d, c):
    disc(d, c, 0, 0, 80); disc(d, c, 0, 0, 62, 0)
    for i in range(4): line(d, c, turn([(-66, 0), (66, 0)], i * 45 + 22), 12)
    disc(d, c, 0, 0, 21); disc(d, c, 0, 0, 8, 0)
def wave(d, c):
    for k, h in enumerate((-34, 8, 50)): line(d, c, [(a, h + 15 * np.sin(a / 13.5 + k * 1.6)) for a in range(-72 + k % 2 * 8, 74 - k % 2 * 8, 3)], 15)

#        name              file        emblem   wood, dark to light                     field of the emblem, letters dark, light      edge of the board
PLACES = [('Port Halewick', lantern, ['2a1712', '6b3f26', 'a8693c'], '1f3f66', 'c98a2c', 'ffe7a0', 'crest'), ('The Whisperwood', leaf, ['1d1a12', '4c4226', '7f7040'], '2c5130', 'bfa24a', 'f6ecb0', 'bark'), ('Greenhollow', wheat, ['2b1a10', '7a4f2a', 'bd8547'], '6b7f2c', 'd99a2c', 'fff0b0', 'wave'),
          ('Saltcove', shell, ['3a332e', '87796a', 'c6b79f'], '2d7480', '1c5562', '3b93a0', 'drift'), ('Frostpeak', peak, ['1c1a22', '4d4448', '80726e'], '39597f', '9fc4dc', 'f6ffff', 'crest'), ('Suncleft', sun, ['4a2a18', '9d6438', 'd6a468'], '1f8088', 'd9ad74', 'fffaf0', 'wave'), ('The Fenmere', heron, ['1b1d18', '474a3a', '757a5e'], '35584c', 'b9b27a', 'f1efc6', 'drift')]
_like = {p[0]: p for p in PLACES}; PLACES += [(n, e, *_like[o][2:]) for n, e, o in [('The Tanglewood', leaf, 'The Whisperwood'), ('The Long Strand', wave, 'Saltcove'), ('The Red Stair', sun, 'Suncleft'), ('Hollin Point', lantern, 'Frostpeak'), ('Whisperwood', leaf, 'The Whisperwood'), ('The High Road', wheel, 'Port Halewick'), ('Valley Road', wheel, 'Greenhollow'), ('Coast Road', wheel, 'Saltcove'), ('South Beach', wave, 'Saltcove'), ('Mountain Road', wheel, 'Frostpeak'), ('The Caravan Road', wheel, 'Suncleft'), ('Dune Gate', sun, 'Suncleft')]]; ZONE = {'The Tanglewood': 'Tanglewood', 'The Long Strand': 'LongStrand', 'The Red Stair': 'RedStair', 'Hollin Point': 'Hollin', 'Port Halewick': 'game', 'The Whisperwood': 'Whisperwood', 'Greenhollow': 'Greenhollow', 'Saltcove': 'Saltcove', 'Frostpeak': 'Frostpeak', 'Suncleft': 'Suncleft', 'The Fenmere': 'Fenmere'}; LIKE = {'Mountain Road': 'Frostpeak', 'Whisperwood': 'The Whisperwood', 'The Caravan Road': 'Suncleft', 'Dune Gate': 'Suncleft'}

def board(kind, rng):
    """How far down from its middle the edge of the board lies, and where its ends are."""
    u = np.abs(np.arange(W) - W / 2) / (W / 2 - 40); v = np.clip(u, 0, 1); half = np.full(W, 150.)
    if kind == 'crest': half += 44 * np.exp(-(v / .26) ** 2) - 26 * np.exp(-((v - .42) / .1) ** 2) + 16 * np.exp(-((v - .8) / .1) ** 2)
    if kind == 'wave': half += 22 * np.cos(v * np.pi * 3) + 8
    if kind == 'bark': half += gaussian_filter(rng.standard_normal(W), 26) * 90 + 8
    if kind == 'drift': half += gaussian_filter(rng.standard_normal(W), 60) * 90 - 4
    top = H / 2 - half; low = H / 2 + (half if kind in ('wave', 'bark', 'drift') else np.full(W, 156.) - 10 * np.cos(v * np.pi * 2)); return top, low

for name, emblem, wood, field, dark, light, kind in PLACES:
    rng = np.random.default_rng(sum(map(ord, name))); style = LIKE.get(name, name); noise = lambda sy, sx: (lambda a: a / a.std())(gaussian_filter(rng.standard_normal((H, W)), (sy, sx))); wood = [hexa(c) for c in wood]
    top, low = board(kind, rng); mid = (y - top) / (low - top); planks = np.clip((mid * 3).astype(int), 0, 2); inset = np.array([[26, 0, 34], [0, 22, 8], [30, 6, 0]])[rng.integers(3)][planks]; ends = 34 + inset + gaussian_filter(rng.standard_normal((H, W)), (5, 0)) * (14 if kind in ('drift', 'bark') else 5)
    body = (y > top) & (y < low) & (x > ends) & (x < W - ends); seam = np.abs((mid * 3) % 1 - .5) > .484; body &= ~(seam & (mid > .2) & (mid < .8) & ((x < ends + 14) | (x > W - ends - 14))); depth = distance_transform_edt(body)
    # wood: long grain that bends round knots, each plank a little different
    bend = np.zeros((H, W)); knots = np.zeros((H, W))
    for _ in range(7): kx, ky = rng.uniform(150, W - 150), rng.uniform(100, H - 100); r = np.hypot((x - kx) / 3.2, y - ky); bend += 22 * np.exp(-(r / 26) ** 2) * np.sign(y - ky); knots += np.exp(-(r / 9) ** 2)
    g = .52 + noise(1.6, 90) * .07 + noise(5, 160) * .06 + np.sin((y + bend + noise(14, 200) * 7) * .42) * .055 + np.array([.05, -.05, .015])[planks] - knots * .3
    g -= (seam & (mid > .1) & (mid < .9)) * .42; g += np.exp(-((mid * 3) % 1 - .08) ** 2 / .0012) * .07
    edge = np.clip(1 - depth / 15, 0, 1); up = np.gradient(gaussian_filter(depth.clip(0, 18), 2), axis=0); g += up * .26 * (depth < 20) - edge * .1
    c = np.stack([np.interp(g, [0, .5, 1], [w[i] for w in wood]) for i in range(3)], -1)
    # a line of old paint just inside the edge
    rim = (depth > 24) & (depth < 32); c = mix(c, hexa(dark), rim * (.75 - (noise(3, 9) > 1) * .5)); c *= (1 - .35 * ((depth > 32) & (depth < 36)))[..., None]
    # iron straps with nails
    for sx in (150, W - 150):
        strap = (np.abs(x - sx) < 21) & body; c = np.where(strap[..., None], np.array([.17, .165, .18]) * (1 + noise(3, 3) * .09 + .35 * (x - sx < -14) - .3 * (x - sx > 14))[..., None], c); c *= (1 - .4 * ((x - sx > 20) & (x - sx < 28)))[..., None]
        for ny in (.2, .5, .8): py = top[sx] + (low[sx] - top[sx]) * ny; r = np.hypot(x - sx, y - py); c = np.where((r < 11)[..., None], np.array([.42, .41, .43]) * (1.15 - (x - sx + y - py) * .035)[..., None], c)
    # the emblem on its painted disc
    cx, cy = 292, H // 2; r = np.hypot(x - cx, y - cy); R = 126; c *= (1 - .5 * np.exp(-((np.hypot(x - cx - 5, y - cy - 8) - R) / 9) ** 2))[..., None]; face = hexa(field) * (1 + noise(4, 4) * .07 + (cy - y) / R * .16)[..., None]; c = np.where((r < R)[..., None], face, c)
    ring = (r > R - 13) & (r < R); lit = ((cx - x) + (cy - y)) / (r + 1); c = np.where(ring[..., None], hexa(dark) * (.95 + .4 * lit)[..., None] if kind != 'drift' else np.array([.72, .62, .42]) * (.85 + .3 * np.sin(np.arctan2(y - cy, x - cx) * 40 + r * .4))[..., None], c)
    # letters, cut into the wood: dark on the lit side, bright on the lower lip, gilded inside
    room = W - 150 - 40 - (cx + R + 34); size = 250
    while True:
        f = ImageFont.truetype(FONT, size); box = f.getbbox(name)
        if box[2] - box[0] <= room and size <= 212: break
        size -= 2
    tx = cx + R + 34 + (room - (box[2] - box[0])) / 2 - box[0]; cap = f.getbbox('H'); ty = H / 2 - (cap[1] + cap[3]) / 2
    word = mask(lambda d: d.text((tx, ty), name, font=f, fill=255)); mark = mask(lambda d: emblem(d, (cx, cy)))
    def carve(c, m, dk, lt, deep):
        out = distance_transform_edt(~m); c = c * (1 - .62 * np.exp(-(np.roll(np.roll(out, -4, 0), -2, 1) / 5.) ** 2) * ~m)[..., None]; c = mix(c, wood[2] * 1.12, (~m & np.roll(m, 4, 0)) * .6)
        ins = distance_transform_edt(m); s = gaussian_filter(np.minimum(ins, deep), 1.3); lit = -(np.gradient(s, axis=0) + .5 * np.gradient(s, axis=1)); t = np.clip(.56 + lit * .62 + (H / 2 - y) / H * .3 + noise(2, 5) * .035, 0, 1); gold = hexa(dk) * (1 - t)[..., None] + hexa(lt) * t[..., None]
        worn = np.clip((noise(3, 6) - 1.75) * 2, 0, .8); return np.where(m[..., None], mix(gold, wood[1], worn), c)
    c = carve(c, word, dark, light, 9); c = carve(c, mark, 'd9b25a' if kind == 'drift' or style == 'Suncleft' else dark, 'fff0bc' if kind == 'drift' or style == 'Suncleft' else light, 7)
    # weather: snow on the top edge in the mountains, moss in the wet woods and marsh, sun-bleached dust in the desert
    from_top = y - top - gaussian_filter(rng.standard_normal(W), 16) * 60
    if style == 'Frostpeak': s = body & (from_top < 26 + gaussian_filter(rng.standard_normal(W), 9) * 60); c = np.where(s[..., None], np.array([.9, .95, 1.]) * (1 - np.clip(from_top - 6, 0, 30) * .009)[..., None], c)
    if style in ('The Whisperwood', 'The Fenmere'): s = np.clip((noise(9, 14) * .6 + noise(3, 4) * .4 + 1.1 - np.minimum(from_top, 90) / 30 - (word | mark) * 2) * 1.2, 0, .85); c = mix(c, [.3, .4, .15], s * (1 + noise(2, 2) * .2))
    c = np.clip(c, 0, 1); a = body.astype(float); near = distance_transform_edt(~body, return_indices=True)[1]; c = c[near[0], near[1]]                                   # the colour runs on past the edge, so no dark fringe shows
    if name in ZONE: k = 132; cut = np.concatenate([np.clip(c, 0, 1), np.clip(R + .5 - r, 0, 1)[..., None]], -1)[cy - k:cy + k, cx - k:cx + k]; Image.fromarray((cut * 255).astype('uint8')).resize((192, 192), Image.LANCZOS).save(f'{ROUND}/e_{ZONE[name]}.png')
    small = lambda q: q.reshape(H // S, S, W // S, S, -1).mean((1, 3)); c = np.round(small(c) * 40) / 40; im = np.concatenate([c, small(a)], -1)
    Image.fromarray((im * 255).clip(0, 255).astype('uint8')).save(f"{OUT}/Sign {name}.png")
