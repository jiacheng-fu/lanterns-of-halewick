"""The straw man of the practice post, and the map badges for waylights and practice."""
from PIL import Image, ImageDraw
import math
UI = 'Assets/RPG/Resources/UI'
def badge(name, top, bottom, draw):
    src = Image.open(f'{UI}/m_shrine.png').convert('RGBA'); k = 4; n = 128 * k; big = src.resize((n, n), Image.LANCZOS); px = big.load(); c = 64 * k; r = 46.5 * k; disc = Image.new('RGBA', (n, n)); d = disc.load()
    for y in range(int(c - r), int(c + r) + 1):
        t = (y - c + r) / (2 * r); col = tuple(int(top[i] * (1 - t) + bottom[i] * t) for i in range(3))
        for x in range(int(c - r), int(c + r) + 1):
            q = math.hypot(x - c, y - c)
            if q <= r: s = .72 + .28 * min(1, (r - q) / (5 * k)); d[x, y] = tuple(int(v * s) for v in col) + (255,)
    big.alpha_composite(disc); g = Image.new('RGBA', (n, n)); draw(ImageDraw.Draw(g), k); a = g.split()[3]
    edge = Image.new('RGBA', (n, n)); e = Image.new('RGBA', (n, n), (38, 24, 20, 255))
    for i in range(16):
        w = i * math.pi / 8; edge.paste(e, (int(math.cos(w) * 1.8 * k), int(math.sin(w) * 1.8 * k)), a)
    big.alpha_composite(edge); big.alpha_composite(g); big.resize((128, 128), Image.LANCZOS).save(f'{UI}/{name}.png')
def lantern(cream, glow):
    def f(d, k):
        def R(*b, c=cream): d.rectangle([v * k for v in b], fill=c)
        d.polygon([(v * k, w * k) for v, w in ((64, 26), (86, 44), (42, 44))], fill=cream); R(60, 20, 68, 30); R(46, 44, 82, 48); R(48, 48, 53, 76); R(75, 48, 80, 76); R(44, 76, 84, 82); R(56, 82, 72, 98); R(46, 98, 82, 105)
        if glow: d.polygon([(v * k, w * k) for v, w in ((64, 50), (71, 63), (69, 71), (59, 71), (57, 63))], fill=(255, 236, 150, 255))
    return f
def man(d, k):
    c = (253, 240, 208, 255); d.ellipse([54 * k, 26 * k, 74 * k, 46 * k], fill=c); d.rectangle([38 * k, 54 * k, 90 * k, 61 * k], fill=c); d.polygon([(v * k, w * k) for v, w in ((52, 49), (76, 49), (72, 82), (56, 82))], fill=c); d.rectangle([61 * k, 82 * k, 67 * k, 100 * k], fill=c); d.rectangle([48 * k, 98 * k, 80 * k, 104 * k], fill=c)
badge('m_light', (96, 190, 226), (38, 104, 168), lantern((255, 246, 220, 255), True)); badge('m_light0', (122, 122, 130), (74, 74, 84), lantern((206, 200, 190, 255), False)); badge('m_drill', (196, 116, 60), (136, 66, 34), man)
# the straw man, one pixel to one pixel with the other foes
W, H = 44, 50; im = Image.new('RGBA', (W, H)); d = ImageDraw.Draw(im); O = (46, 28, 24, 255); S0, S1, S2, S3 = (120, 82, 40, 255), (176, 128, 58, 255), (218, 174, 88, 255), (244, 214, 134, 255); B0, B1 = (84, 54, 36, 255), (124, 84, 52, 255); I0, I1, I2 = (70, 76, 92, 255), (118, 128, 146, 255), (186, 196, 208, 255); R0, R1 = (134, 36, 32, 255), (190, 62, 46, 255)
def box(x0, y0, x1, y1, c, o=True):
    if o: d.rectangle([x0 - 1, y0 - 1, x1 + 1, y1 + 1], fill=O)
    d.rectangle([x0, y0, x1, y1], fill=c)
box(20, 34, 23, 47, B0); d.line([20, 34, 20, 47], fill=B1); box(13, 46, 30, 48, B0); d.line([13, 46, 30, 46], fill=B1); box(3, 20, 40, 23, B0); d.line([3, 20, 40, 20], fill=B1)
for x0, x1 in ((2, 7), (36, 41)):
    box(x0, 18, x1, 25, S1); d.line([x0, 18, x1, 18], fill=S3); d.line([x0, 25, x1, 25], fill=S0)
    for y in range(18, 26, 2): d.point((x0 - 1 if x0 < 20 else x1 + 1, y), fill=S2)
d.polygon([(13, 18), (30, 18), (31, 30), (27, 38), (16, 38), (12, 30)], fill=S1, outline=O)
for y in range(19, 37):
    for x in range(14, 30):
        if im.getpixel((x, y)) == S1:
            v = (x * 7 + y * 3) % 11; d.point((x, y), fill=S2 if x < 21 and v < 7 else S3 if x < 19 and v == 8 else S0 if x > 26 or v == 9 else S1)
d.line([13, 27, 30, 27], fill=B0); d.line([13, 28, 30, 28], fill=B1); d.line([16, 38, 14, 41], fill=S2); d.line([21, 38, 20, 42], fill=S1); d.line([26, 38, 28, 41], fill=S2)
d.ellipse([17, 20, 26, 29 - 2], outline=R0); d.ellipse([19, 22, 24, 25], fill=R1); d.point((21, 23), fill=(250, 240, 220, 255))
d.ellipse([14, 5, 29, 19], fill=S2, outline=O); d.ellipse([15, 6, 24, 15], fill=S3); d.arc([15, 6, 28, 18], 0, 90, fill=S1); d.rectangle([17, 11, 18, 12], fill=O); d.rectangle([24, 11, 25, 12], fill=O); d.line([18, 15, 24, 15], fill=O); d.point((17, 14), fill=O); d.point((25, 14), fill=O)
d.pieslice([13, 0, 30, 17], 180, 360, fill=I1, outline=O); d.line([12, 8, 31, 8], fill=O); d.line([13, 9, 30, 9], fill=I0); d.line([16, 4, 18, 2], fill=I2); d.line([15, 6, 15, 5], fill=I2); d.line([27, 4, 28, 7], fill=I0); d.point((21, 0), fill=I2)
im.save('Assets/RPG/Resources/Monsters/dummy.png'); print('ok', im.size)
