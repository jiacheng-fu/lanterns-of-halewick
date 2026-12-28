"""Dyes the clothes and hair of a 24x32 walking sheet and leaves the skin alone. Used by make_folk_art.py and make_region_folk.py."""
import colorsys, random
from collections import Counter
CLOTH = [(4, .72, .95), (32, .62, .9), (46, .6, 1), (78, .45, .85), (128, .42, .8), (182, .5, .85), (212, .55, .95), (285, .35, .85), (336, .42, .95), (24, .4, .72)]   # madder, tan, weld, olive, green, teal, woad, plum, rose, brown
HAIR = [(24, .5, .5), (20, .55, .72), (28, .5, .95), (42, .5, 1.2), (12, .7, .95), (30, .12, .45), (35, .08, 1)]   # dark brown to blond, ginger, black, grey

def dye(im, seed, n, cloth_=None, hair_=True):
    """new clothes and hair for one sheet. cloth_: only these colours, for people of one place. hair_: False leaves the hair as it is"""
    rnd = random.Random(seed); head, body, face = Counter(), Counter(), Counter(); px = im.load()
    for r in range(4):
        for c in range(3):
            rows = [y for y in range(32) if any(px[c * 24 + x, r * 32 + y][3] for x in range(24))]; top, low = rows[0], rows[-1]; neck = top + (low - top) * .5
            for y in rows:
                for x in range(24):
                    p = px[c * 24 + x, r * 32 + y]
                    if not p[3]: continue
                    (head if y < neck else body)[p[:3]] += 1
                    if r == 2 and top + (low - top) * .28 < y < neck - 1 and 9 <= x <= 14: face[p[:3]] += 1
    hsv = {p: colorsys.rgb_to_hsv(*(v / 255 for v in p)) for p in set(head) | set(body)}
    skin = {p for p, k in face.items() if k >= 2 and .015 < hsv[p][0] < .125 and hsv[p][1] > .2}
    def near(p): return any(sum(abs(a - b) for a, b in zip(p, q)) < 40 for q in skin)
    hair = [p for p in hsv if p not in skin and head[p] > 3 * body[p] and head[p] >= 12 and hsv[p][2] > .13 and not near(p) and not (hsv[p][1] < .12 and hsv[p][2] > .9)]
    cloth = [p for p in hsv if p not in skin and p not in hair and body[p] >= 6 and body[p] > head[p] * .8 and hsv[p][1] > .17 and hsv[p][2] > .16 and not near(p)]
    swap = {}; groups = []
    for p in sorted(cloth, key=lambda q: -body[q]):   # colours of one garment share a hue
        h = hsv[p][0] * 360
        for g in groups:
            if min(abs(h - g[0]), 360 - abs(h - g[0])) < 32: g[1].append(p); break
        else: groups.append((h, [p]))
    used = []
    for i, (h, ps) in enumerate(groups[:3]):
        far = [c for c in CLOTH if min(abs(c[0] - h), 360 - abs(c[0] - h)) > 34 and all(abs(c[0] - u) > 20 for u in used)]; pick = (cloth_[(rnd.randrange(len(cloth_)) + n * 2 + i) % len(cloth_)] if cloth_ else far[(rnd.randrange(3) * 3 + n * 4 + i * 2) % len(far)]); used.append(pick[0]); mean = sum(hsv[p][1] for p in ps) / len(ps)
        for p in ps:
            a, s, v = hsv[p]; d = (a * 360 - h + 180) % 360 - 180; swap[p] = ((pick[0] + d * .5) % 360 / 360, min(.95, pick[1] * (.55 + .45 * s / max(mean, .01)) * (.8 if i else 1)), min(1, v * (.55 + .5 * pick[2])))
    grey = hair and sum(head[p] for p in hair if hsv[p][1] < .16) > sum(head[p] for p in hair) * .5
    if hair and hair_ and not (grey and seed.startswith('Old')):
        tones = HAIR[:6] if seed.startswith('Child') else HAIR; pick = tones[(rnd.randrange(len(tones)) + n * 3) % len(tones)]; lum = sum(hsv[p][2] * head[p] for p in hair) / sum(head[p] for p in hair)
        for p in hair: a, s, v = hsv[p]; swap[p] = (pick[0] / 360, min(.9, pick[1] * (1.15 - .3 * v)), min(.97, v / lum * .55 * (.55 + .6 * pick[2])))
    q = im.copy(); to = {p: tuple(round(v * 255) for v in colorsys.hsv_to_rgb(*c)) + (255,) for p, c in swap.items()}; q.putdata([to.get(p[:3], p) if p[3] else p for p in im.getdata()]); return q
