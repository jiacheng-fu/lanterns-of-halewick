"""Icons for the Long Strand: a page of a ship's log, a bell, kelp and a wick, drawn here, and three fish dyed from fish that are there already.
Run from the project folder:  python Tools/make_strand_icons.py"""
import colorsys
from PIL import Image, ImageDraw
OUT = 'Assets/RPG/Resources/Icons'
def ringed(im, ink=(38, 26, 30, 255)):
    a = im.load(); q = im.copy(); p = q.load(); W, H = im.size
    for y in range(H):
        for x in range(W):
            if not a[x, y][3] and any(0 <= x + i < W and 0 <= y + j < H and a[x + i, y + j][3] for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))): p[x, y] = ink
    return q
def page():
    im = Image.new('RGBA', (34, 34)); d = ImageDraw.Draw(im); d.polygon([(7, 5), (23, 3), (27, 7), (28, 28), (24, 30), (9, 30), (6, 26)], fill=(226, 208, 164, 255)); d.polygon([(23, 3), (27, 7), (23, 8)], fill=(178, 152, 108, 255)); d.line([(7, 5), (22, 3)], fill=(246, 236, 204, 255)); d.line([(7, 6), (6, 26)], fill=(246, 236, 204, 255))
    d.line([(24, 29), (28, 27)], fill=(186, 160, 116, 255)); d.line([(10, 29), (24, 29)], fill=(186, 160, 116, 255))
    for i, (a, b) in enumerate([(10, 20), (10, 24), (9, 23), (10, 25), (9, 21), (9, 15)]):
        y = 9 + i * 3
        for x in range(a, b):
            if (x * 7 + i * 5) % 6: im.putpixel((x, y), (92, 66, 58, 255))
    d.ellipse([18, 21, 26, 28], outline=(170, 134, 92, 255)); return ringed(im)
def bell():
    im = Image.new('RGBA', (34, 34)); d = ImageDraw.Draw(im); d.ellipse([14, 2, 19, 7], outline=(150, 98, 36, 255), width=2); d.polygon([(12, 7), (21, 7), (24, 14), (25, 21), (29, 26), (4, 26), (8, 21), (9, 14)], fill=(214, 160, 62, 255)); d.polygon([(12, 7), (15, 7), (13, 16), (12, 25), (5, 25), (9, 21), (10, 14)], fill=(250, 214, 122, 255)); d.polygon([(20, 7), (21, 7), (24, 14), (25, 21), (28, 26), (22, 26), (21, 15)], fill=(158, 104, 40, 255)); d.line([(9, 20), (24, 20)], fill=(140, 90, 36, 255)); d.line([(5, 25), (28, 25)], fill=(120, 76, 30, 255)); d.ellipse([14, 26, 19, 31], fill=(110, 70, 34, 255)); d.line([(11, 13), (13, 13)], fill=(110, 170, 150, 255)); d.line([(22, 17), (23, 19)], fill=(110, 170, 150, 255)); return ringed(im)
def kelp():
    im = Image.new('RGBA', (34, 34)); d = ImageDraw.Draw(im)
    for x, w, c in ((8, 3, (52, 66, 30)), (25, -3, (52, 66, 30)), (13, 2, (86, 98, 40)), (20, -2, (86, 98, 40)), (17, 0, (126, 134, 56))):
        for y in range(5, 30):
            q = x + round(2.2 * ((y // 3) % 2) - 1 + w * (y - 5) / 25); d.rectangle([q - 2, y, q + 2, y], fill=c + (255,)); im.putpixel((q, y), tuple(min(255, v + 26) for v in c) + (255,))
    d.rectangle([7, 15, 26, 18], fill=(178, 140, 84, 255)); d.line([(7, 15), (26, 15)], fill=(214, 178, 118, 255)); return ringed(im)
def wick():
    im = Image.new('RGBA', (34, 34)); d = ImageDraw.Draw(im); d.polygon([(6, 12), (22, 6), (28, 20), (12, 27)], fill=(216, 194, 146, 255)); d.polygon([(6, 12), (22, 6), (23, 9), (7, 15)], fill=(240, 224, 184, 255)); d.line([(12, 9), (18, 24)], fill=(150, 44, 40, 255), width=2); d.line([(7, 20), (26, 13)], fill=(150, 44, 40, 255), width=2); d.line([(24, 15), (31, 26)], fill=(238, 236, 226, 255), width=3); d.line([(26, 20), (28, 23)], fill=(190, 184, 170, 255)); return ringed(im)
def tide(high):   # a post in the sand, and how far up it the sea is
    im = Image.new('RGBA', (34, 34)); d = ImageDraw.Draw(im); d.rectangle([2, 27, 31, 31], fill=(222, 190, 128, 255)); d.rectangle([14, 3, 19, 30], fill=(150, 104, 62, 255)); d.line([(14, 3), (14, 30)], fill=(196, 146, 92, 255))
    for y in (7, 13, 19): d.line([(14, y), (19, y)], fill=(236, 226, 200, 255))
    top = 10 if high else 25
    for x in range(2, 32):
        y = top + (1 if x // 4 % 2 else 0); d.line([(x, y), (x, 31)], fill=(52, 150, 190, 235)); d.line([(x, y), (x, y + 1)], fill=(226, 248, 252, 255))
    return ringed(im)
def dyed(src, hue, sat, val):
    im = Image.open(f'{OUT}/{src}.png').convert('RGBA'); p = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = p[x, y]
            if a:
                h, s, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
                if v > .22: r, g, b = colorsys.hsv_to_rgb(hue, min(1, s * sat + .06), min(1, v * val)); p[x, y] = (int(r * 255), int(g * 255), int(b * 255), a)
    return im
for n, im in {'logpage': page(), 'charm_bell': bell(), 'strandkelp': kelp(), 'lampwick': wick(), 'tide_in': tide(True), 'tide_out': tide(False), 'f_dab': dyed('f_ray', .09, .8, 1), 'f_bass': dyed('f_herring', .55, .5, 1.05), 'f_gar': dyed('f_eel', .5, .8, 1.15)}.items(): im.save(f'{OUT}/{n}.png')
