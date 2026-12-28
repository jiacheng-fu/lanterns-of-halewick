"""Goblins who live like villagers: the people of Skepley in the Tanglewood.
They wear the clothes of the townsfolk sheets (made by make_region_folk.py, run that first), with the skin of Resources/Monsters/goblin.png, long ears and shorter legs.
Usage: python Tools/make_goblin_folk.py            (writes Resources/Characters/Goblin-*.png and Resources/Faces/Goblin-*.png)
"""
import os, colorsys, hashlib
from PIL import Image, ImageDraw
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'RPG', 'Resources')
# name: (sheet, portrait, rows taken out of the legs and body)
FOLK = {
    'Goblin-Mudge': ('Adult-M-006', 'Adult-M-006', (21, 26, 28)), 'Goblin-Snick': ('Adult-F-004~tangle5', 'Adult-F-004~tangle5', (21, 26, 28)),
    'Goblin-Brack': ('Adult-M-009~tangle3', 'Adult-M-009~tangle3', (26,)), 'Goblin-Gristle': ('Old-F-001~tangle3', 'Old-F-001~tangle3', (22, 26, 28)),
    'Goblin-Dab': ('Child-M-002~tangle2', 'Child-M-002~tangle5', (26, 28)),
    'Goblin-Posy': ('Adult-F-003~tangle3', 'Adult-F-003~tangle3', (21, 26, 28)), 'Goblin-Bodkin': ('Adult-M-002~tangle2', 'Adult-M-002', (21, 26, 28)),
}
RAMP = [(0, (18, 34, 12)), (90, (38, 74, 20)), (140, (66, 118, 28)), (185, (104, 164, 40)), (215, (142, 200, 58)), (255, (178, 226, 92))]
EDGE, EAR, INNER = (22, 34, 14, 255), (120, 182, 48, 255), (164, 110, 74, 255)
def ramp(l):
    for (a, c), (b, d) in zip(RAMP, RAMP[1:]):
        if l <= b: t = (l - a) / (b - a); return tuple(int(x + (y - x) * t) for x, y in zip(c, d))
    return RAMP[-1][1]
LOW = .6
def skin(p):
    if p[3] < 100: return False
    h, s, v = colorsys.rgb_to_hsv(p[0] / 255, p[1] / 255, p[2] / 255); return .02 < h < .098 and .22 < s < .74 and v > LOW and p[0] > p[2] + 36
def green(im, box=None):
    q = im.load(); n = 0
    for y in range(im.height):
        for x in range(im.width):
            p = q[x, y]
            if skin(p): q[x, y] = ramp(.3 * p[0] + .59 * p[1] + .11 * p[2]) + (p[3],); n += 1
    return n
def squat(f, rows):
    keep = [y for y in range(32) if y not in rows]; o = Image.new('RGBA', (24, 32)); top = 32 - len(keep)
    for i, y in enumerate(keep): o.paste(f.crop((0, y, 24, y + 1)), (0, top + i))
    return o
def dots(f, pts, c):
    for x, y in pts:
        if 0 <= x < 24 and 0 <= y < 32: f.putpixel((x, y), c)
def ear(f, x, y, d):
    """A long ear from the side of the head at x, pointing the way d and up."""
    dots(f, [(x, y - 1), (x + d, y - 2), (x + 2 * d, y - 3), (x + 3 * d, y - 4), (x + 4 * d, y - 4), (x + 4 * d, y - 3), (x + 3 * d, y - 2), (x + 3 * d, y - 1), (x + 2 * d, y), (x + d, y + 1), (x, y + 2)], EDGE)
    dots(f, [(x, y), (x + d, y - 1), (x + 2 * d, y - 2), (x + 3 * d, y - 3), (x, y + 1), (x + d, y)], EAR); dots(f, [(x + 2 * d, y - 1)], INNER)
def sheet(name, src, rows):
    im = Image.open(f'{R}/Characters/{src}.png').convert('RGBA'); level = {}; frames = []
    for r in range(4):
        for c in range(3): frames.append(im.crop((c * 24, r * 32, c * 24 + 24, r * 32 + 32)))
    def head(f):
        top = next(y for y in range(32) if any(f.getpixel((x, y))[3] > 100 for x in range(24))); ys = [y for y in range(top, top + 15) for x in range(24) if skin(f.getpixel((x, y)))]; return top, (sum(ys) / len(ys) if ys else top + 9)
    eyes = [head(frames[6 + c]) for c in range(3)]
    for r in range(4):
        for c in range(3):
            f = frames[r * 3 + c]; top, mid = head(f); y = round(top + eyes[c][1] - eyes[c][0]); xs = [x for x in range(24) if f.getpixel((x, y))[3] > 100]; green(f)
            if r in (0, 2): ear(f, min(xs), y, -1); ear(f, max(xs), y, 1)
            else: ear(f, (min(xs) + max(xs)) // 2 + (-1 if r == 1 else 1), y, -1 if r == 1 else 1)
            frames[r * 3 + c] = squat(f, rows)
    o = Image.new('RGBA', (72, 128))
    for i, f in enumerate(frames): o.paste(f, (i % 3 * 24, i // 3 * 32))
    o.save(f'{R}/Characters/{name}.png')
def face(name, src):
    a = Image.open(f'{R}/Faces/{src}.png').convert('RGBA'); pts = [(x, y) for y in range(a.height) for x in range(a.width) if skin(a.getpixel((x, y)))]; rows = {}
    for x, y in pts: rows.setdefault(y, []).append(x)
    wide = sorted(rows, key=lambda y: -(max(rows[y]) - min(rows[y])))[:12]; wide = [y for y in wide if y < a.height * .72] or [a.height // 2]; mid = int(sum(wide) / len(wide)); l, r = min(min(rows[y]) for y in wide), max(max(rows[y]) for y in wide); green(a)
    pad = 11; o = Image.new('RGBA', (a.width + 2 * pad, a.height)); d = ImageDraw.Draw(o); o.paste(a, (pad, 0), a); l += pad; r += pad
    for x, s in ((l, -1), (r, 1)):
        x = max(16, min(o.width - 17, x)); d.polygon([(x - s * 2, mid - 5), (x + s * 15, mid - 14), (x + s * 9, mid - 2), (x - s * 1, mid + 7)], fill=ramp(190) + (255,), outline=EDGE); d.polygon([(x + s * 1, mid - 3), (x + s * 11, mid - 11), (x + s * 7, mid - 3), (x + s * 1, mid + 3)], fill=ramp(125) + (255,)); d.line([(x + s * 1, mid - 3), (x + s * 11, mid - 11)], fill=INNER)
    o.save(f'{R}/Faces/{name}.png')
def meta(folder, name):
    t = open(f'{R}/{folder}/Adult-M-001.png.meta').read(); old = t.split('guid: ')[1][:32]
    with open(f'{R}/{folder}/{name}.png.meta', 'w', newline='') as f: f.write(t.replace(old, hashlib.md5(f'halewick {folder} {name}'.encode()).hexdigest()))
if __name__ == '__main__':
    for n, (s, f, rows) in FOLK.items(): LOW = .74 if n == 'Goblin-Bodkin' else .54; sheet(n, s, rows); face(n, f); meta('Characters', n); meta('Faces', n); print(n)
