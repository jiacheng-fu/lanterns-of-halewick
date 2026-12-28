"""The two boards the goblins of Skepley may paint, and the icons of their two candles. All drawn here.
Usage: make_tangle_sign.py <Almendra-Bold.ttf> <World/Village> <Resources/Icons>"""
import sys, random
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
FONT, OUT, ICONS = sys.argv[1:4]; W, H, S = 512, 192, 2

def planks(rng):
    a = np.zeros((H, W, 3)); y, x = np.mgrid[0:H, 0:W]; n = np.random.default_rng(rng.randrange(999))
    for i in range(3):
        base = np.array([[150, 104, 62], [166, 118, 72], [140, 96, 58]][i], float); m = (y >= i * 64) & (y < (i + 1) * 64)
        grain = 10 * np.sin(y * .55 + 2.2 * np.sin(x / 61 + i * 2) + i) + 5 * np.sin(y * 1.7 + x / 90) + n.normal(0, 3, (H, W)); a[m] = (base + grain[..., None])[m]
        a[(y == i * 64) | (y == i * 64 + 1)] *= .5; a[y == i * 64 + 3] *= 1.12
    for ex in (0, 1, W - 1, W - 2): a[:, ex] *= .6
    im = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).convert('RGBA'); d = ImageDraw.Draw(im)
    for px in (18, W - 18):
        for i in range(3): d.ellipse([px - 5, i * 64 + 27, px + 5, i * 64 + 37], fill=(52, 44, 44)); d.ellipse([px - 3, i * 64 + 28, px + 1, i * 64 + 32], fill=(120, 110, 106))
    return im
def write(im, words, mid, size, ink, rng):
    f = [ImageFont.truetype(FONT, int(size * k)) for k in (.86, 1, 1.12, 1.24)]; pick = [rng.choice(f) for _ in words]; w = [p.getlength(c) + size * .04 if c != ' ' else size * .32 for c, p in zip(words, pick)]; x = mid[0] - sum(w) / 2
    for c, p, v in zip(words, pick, w):
        if c != ' ':
            t = Image.new('L', (int(size * 2), int(size * 2))); ImageDraw.Draw(t).text((size, size), c, font=p, fill=255, anchor='mm'); t = t.rotate(rng.uniform(-9, 9), Image.BICUBIC).filter(ImageFilter.MaxFilter(3)); at = (int(x + v / 2 - size), int(mid[1] - size + rng.uniform(-4, 4)))
            im.paste((60, 34, 22), (at[0] + 2, at[1] + 3), t); im.paste(ink, at, t)
        x += v
def apple(d, x, y, r, c=(190, 48, 40)): d.ellipse([x - r, y - r, x + r, y + r], fill=c, outline=(70, 24, 24), width=2); d.ellipse([x - r * .55, y - r * .6, x - r * .1, y - r * .15], fill=(240, 150, 120)); d.line([x, y - r, x + 2, y - r * 1.6], fill=(70, 44, 26), width=3); d.ellipse([x + 2, y - r * 1.8, x + r * .9, y - r * 1.2], fill=(86, 132, 56))
def pig(d, x, y):
    p, o = (232, 150, 150), (110, 52, 58)
    for q in (-20, -8, 10, 20): d.rectangle([x + q - 3, y + 10, x + q + 3, y + 24], fill=p, outline=o)
    d.ellipse([x - 30, y - 16, x + 26, y + 16], fill=p, outline=o, width=2); d.ellipse([x + 12, y - 20, x + 40, y + 8], fill=p, outline=o, width=2); d.polygon([(x + 18, y - 17), (x + 20, y - 29), (x + 28, y - 19)], fill=p, outline=o); d.ellipse([x + 32, y - 8, x + 44, y + 4], fill=(214, 122, 126), outline=o); d.ellipse([x + 26, y - 11, x + 29, y - 8], fill=(30, 20, 20)); d.arc([x - 42, y - 12, x - 28, y + 2], 60, 330, fill=o, width=3)
def goblin(d, x, y):
    g, o = (112, 158, 74), (44, 58, 34)
    d.polygon([(x - 14, y + 34), (x + 14, y + 34), (x + 10, y + 6), (x - 10, y + 6)], fill=(150, 92, 54), outline=o); d.line([x + 9, y + 12, x + 27, y - 8], fill=o, width=9); d.line([x + 9, y + 12, x + 27, y - 8], fill=g, width=5); d.line([x - 9, y + 12, x - 20, y + 26], fill=g, width=6)
    d.polygon([(x - 12, y - 6), (x - 36, y - 14), (x - 12, y + 2)], fill=g, outline=o); d.polygon([(x + 12, y - 6), (x + 34, y - 16), (x + 12, y + 2)], fill=g, outline=o); d.ellipse([x - 15, y - 18, x + 15, y + 10], fill=g, outline=o, width=2)
    for e in (-6, 6): d.ellipse([x + e - 3, y - 7, x + e + 3, y - 1], fill=(250, 240, 180)); d.point((x + e, y - 4), fill=(20, 20, 20))
    d.arc([x - 7, y - 4, x + 7, y + 6], 20, 160, fill=o, width=2); d.ellipse([x - 22, y - 20, x + 22, y - 12], fill=(226, 184, 92), outline=(110, 74, 30)); d.pieslice([x - 13, y - 34, x + 13, y - 4], 180, 360, fill=(226, 184, 92), outline=(110, 74, 30))

r = random.Random(4); im = planks(r); write(im, 'Skepley', (256, 58), 74, (246, 226, 168), r); write(im, 'EVERYbody eats', (252, 138), 43, (244, 214, 140), r); d = ImageDraw.Draw(im)
for x, y, q in ((52, 40, 12), (78, 62, 10), (52, 150, 11), (462, 158, 11), (464, 118, 8)): apple(d, x, y, q)
pig(d, 436, 52); im.save(OUT + '/Sign Skepley eats.png')
r = random.Random(11); im = planks(r); write(im, 'Skepley', (236, 58), 74, (246, 226, 168), r); write(im, 'goblins LIVE here', (240, 140), 48, (244, 214, 140), r); goblin(ImageDraw.Draw(im), 462, 66); im.save(OUT + '/Sign Skepley goblins.png')

def candles(lit):
    im = Image.new('RGBA', (34, 34)); d = ImageDraw.Draw(im); o = (46, 28, 30)
    for x, top, bot in ((9, 14, 30), (19, 10, 30)) if not lit else ((9, 20, 30), (19, 17, 30)):
        d.rectangle([x - 1, top - 1, x + 7, bot + 1], fill=o); d.rectangle([x, top, x + 6, bot], fill=(226, 184, 104)); d.rectangle([x, top, x + 1, bot], fill=(250, 222, 150)); d.rectangle([x + 5, top, x + 6, bot], fill=(178, 126, 66)); d.line([x + 3, top - 3, x + 3, top - 1], fill=o)
        if lit: d.polygon([(x + 3, top - 14), (x + 7, top - 6), (x + 3, top - 2), (x - 1, top - 6)], fill=(244, 140, 40)); d.polygon([(x + 3, top - 10), (x + 5, top - 6), (x + 3, top - 3), (x + 1, top - 6)], fill=(255, 236, 150)); d.rectangle([x + 2, top, x + 3, top + 4], fill=(250, 222, 150))
        else: d.rectangle([x, 22, x + 6, 24], fill=(150, 60, 52))
    return im
candles(False).save(ICONS + '/rent.png'); candles(True).save(ICONS + '/rentpaid.png')
