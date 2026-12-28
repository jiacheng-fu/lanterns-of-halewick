"""Turns an old sheet of 17 pictures (6 across, 3 down: 6 standing, 6 walking, 2 drawing back, 2 striking, 1 being hit) into the full sheet of 40 that the game reads.
A sheet marked "steps 8" has 21 pictures, 7 across: 8 standing and 8 walking, and then the same five.
Run from the project folder:  python Tools/fit_moves.py folder-with-the-old-sheets name pace legs|body [name pace legs|body ...]"""
import sys, math
import numpy as np
from PIL import Image
OUT = 'Assets/RPG/Resources/Monsters/Moves'; LOW = 6
def bend(f, foot, lean=0, tall=1, dx=0):
    """Leans, stretches and shifts a picture about its feet, pixel by pixel."""
    H, W = f.shape[:2]; yy, xx = np.mgrid[0:H, 0:W].astype(float); up = foot - yy; mid = W / 2; wide = 1 / math.sqrt(tall); c, s = math.cos(math.radians(lean)), math.sin(math.radians(lean)); x = xx - mid - dx
    a, b = x * c - up * s, x * s + up * c; sx, sy = np.rint(mid + a / wide).astype(int), np.rint(foot - b / tall).astype(int); ok = (sx >= 0) & (sx < W) & (sy >= 0) & (sy < H) & (yy < foot + 1); o = np.zeros_like(f); o[ok] = f[sy[ok], sx[ok]]; return o
def crumble(f, k):
    o = f.copy(); H, W = f.shape[:2]; yy, xx = np.mgrid[0:H, 0:W]; n = ((xx * 7 + yy * 13 + (xx * yy) % 5 * 3) % 16) / 16; ys = np.nonzero(f[..., 3].any(1))[0]; o[n < k * 1.25 - (yy - ys[0]) / max(1, ys[-1] - ys[0]) * .3] = 0; return o
def fit(src, name, pace, legs):
    im = Image.open(f'{src}/{name}.png').convert('RGBA'); n = int(im.info.get('steps', 6)); q = 7 if n == 8 else 6; w, h = im.width // q, im.height // 3; side = max(0, int(h * .45)); W, H = w + side * 2, h; foot = H - LOW
    g = []
    for i in range(n * 2 + 5): c = Image.new('RGBA', (W, H)); c.paste(im.crop((i % q * w, i // q * h, i % q * w + w, i // q * h + h)), (side, 0)); g.append(np.array(c))
    st, wk, (d1, d2, h1, h2, hurt) = g[:n], g[n:n * 2], g[n * 2:]; e = lambda f, *a: bend(f, foot, *a)
    fr = [st[i * n // 8] for i in range(8)] + [wk[i * n // 8] for i in range(8)] + [e(d1, -2), d2, e(d2, -4, .98), e(d2, -6, .96)] + [e(h1, 3, 1, 2), e(h2, 6, 1.02, 4), e(h2, 3, 1, 2)] + [e(h1, 1), e(d1, 1)]
    fr += [e(hurt, -6, .97, -2), e(hurt, -10, .95, -3), e(hurt, -4)] + [e(hurt, -4, .9), e(hurt, -5, .78), e(hurt, -4, .64), e(hurt, -3, .54)]; fr += [crumble(fr[-1], k) for k in (.2, .45, .7, .95)] + [e(st[0], -3, .93), e(st[1], -7, 1.05), e(st[2], -9, 1.1), e(st[1], -5, 1.05)]
    al = np.max([f[..., 3] for f in fr], 0) > 127; xs = np.nonzero(al.any(0))[0]; ys = np.nonzero(al.any(1))[0]; half = max(W // 2 - xs[0], xs[-1] + 1 - W // 2) + 1; x0, x1, y0 = max(0, W // 2 - half), min(W, W // 2 + half), max(0, ys[0] - 1); fr = [f[y0:, x0:x1] for f in fr]; H, W = fr[0].shape[:2]
    s = Image.new('RGBA', (W * 8, H * 5)); [s.paste(Image.fromarray(f), (i % 8 * W, i // 8 * H)) for i, f in enumerate(fr)]; s.save(f'{OUT}/{name}.png', optimize=True); at = f'{OUT}/margins.txt'; own = [l for l in open(at).read().splitlines() if l and l.split()[0] != name]; still = Image.open(f'{OUT}/../{name}.png'); open(at, 'w', newline='\n').write('\n'.join(own + [f'{name} {(W - still.width) // 2} {LOW} {float(pace):.1f} {legs}']) + '\n'); print(name, W, H)
if __name__ == '__main__':
    a = sys.argv[2:]
    for i in range(0, len(a), 3): fit(sys.argv[1], *a[i:i + 3])
