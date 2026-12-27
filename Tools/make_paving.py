"""Draws the paving of the villages and the harbour: one sheet of about a thousand stones, no two alike, that joins
up with itself at the edges. The colours are taken from the small painted tiles it replaces.
Usage: make_paving.py <folder with the small *Pave.png> <World/Village folder>"""
import sys
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter
from scipy.spatial import cKDTree

SRC, OUT = sys.argv[1:3]; N, STONES = 2048, 1050; rng = np.random.default_rng(11)


def noise(cells, seed, stretch=1):
    """Smooth noise that tiles, about 0 with a spread of 1."""
    a = np.random.default_rng(seed).standard_normal((N, N)); s = N / cells / 2.5; a = gaussian_filter(a, (s, s * stretch), mode='wrap'); return a / a.std()


# stones: wider than tall, evened out a little so none are slivers
SQ = np.array([1, 1.35]); box = np.array([N * SQ[0], N * SQ[1]]); p = rng.random((STONES, 2)) * box
probe = rng.random((220000, 2)) * box
for _ in range(5):
    own = cKDTree(p, boxsize=box).query(probe)[1]; d = (probe - p[own] + box / 2) % box - box / 2
    c = np.maximum(np.bincount(own, minlength=STONES), 1); p = (p + .8 * np.stack([np.bincount(own, d[:, k], STONES) for k in (0, 1)], -1) / c[:, None]) % box
y, x = np.mgrid[0:N, 0:N].astype(np.float64)
wx, wy = noise(60, 1) * 4 + noise(170, 2) * 1.6, noise(60, 3) * 4 + noise(170, 4) * 1.6
q = np.stack([(x + wx), (y + wy) * SQ[1]], -1).reshape(-1, 2) % box
_, near = cKDTree(p, boxsize=box).query(q, k=7, workers=4); rel = (p[near] - q[:, None] + box / 2) % box - box / 2
a = rel[:, :1]; b = rel[:, 1:]; edge = ((a + b) / 2 * (b - a)).sum(-1) / np.linalg.norm(b - a, axis=-1)
k = 7.; rim = (-k * np.log(np.exp(-edge / k).sum(-1))).reshape(N, N); who = near[:, 0].reshape(N, N)     # soft minimum: rounded corners
gap = rng.uniform(3, 7.5, STONES)[who]; d = rim - gap                                                # width of the joint differs
tone = np.clip(rng.normal(0, .06, STONES), -.12, .12)[who]; fine, wash, streak = noise(400, 5), noise(26, 6), noise(120, 7, 5)
# painted look: flat washes with visible steps, a broken light line inside the edge (stronger above and to the left), a soft shadow in the joint
step = lambda v, n: np.round(v * n) / n
gy, gx = np.gradient(gaussian_filter(rim, 2, mode='wrap')); side = np.clip((gx + gy) / 1.6, -1, 1)
broken = np.clip(.5 + noise(46, 8) * .55, 0, 1); line = np.exp(-((d - 5.5) / 2.3) ** 2) * broken * (.62 + .38 * side)
body = .5 + tone + step(wash * .022 + streak * .018, 60) + fine * .007 + np.clip(d / 60, 0, .05)
crack = np.exp(-(noise(20, 9) / .012) ** 2) * (rng.random(STONES) < .16)[who] * (d > 5)
mortar = .27 + step(noise(70, 10) * .035, 40) + fine * .012 - .09 * np.exp(-np.clip(-d, 0, None) / 3)
on = np.clip(d / 1.6 + .5, 0, 1); sunk = np.clip(noise(9, 12) * .9 - 1.1, 0, 1) * .55                    # here and there earth has crept over the stones
grey = mortar * (1 - on) + (body + line * .3 - crack * .13 - .07 * np.exp(-np.clip(d, 0, None) / 3) * (side < 0)) * on
grey = grey * (1 - sunk) + (mortar + .05) * sunk
rank = np.argsort(np.argsort(grey[::8, ::8].ravel())) / (grey[::8, ::8].size - 1); order = np.argsort(grey[::8, ::8].ravel()); gs = grey[::8, ::8].ravel()[order]
for name in ['Coast', 'Farm', 'Peak', 'Port', 'Vale']:
    t = np.asarray(Image.open(f'{SRC}/{name}Pave.png').convert('RGB')).reshape(-1, 3) / 255.; t = t[np.argsort(t.mean(-1))]
    at = np.linspace(0, 1, 65); ramp = np.stack([gaussian_filter(np.interp(at, np.linspace(0, 1, len(t)), gaussian_filter(t[:, c], 900)), 1) for c in range(3)], -1)
    r = np.interp(grey, gs, np.linspace(0, 1, len(gs))); img = np.stack([np.interp(r, at, ramp[:, c]) for c in range(3)], -1)
    warm = (rng.normal(0, .025, STONES)[who] * on)[..., None] * np.array([1, .1, -1]); img = img * (1 + warm)
    Image.fromarray((np.clip(img, 0, 1) * 255 + rng.random((N, N, 1)) * .9).clip(0, 255).astype('uint8')).save(f'{OUT}/{name}Pave.png', optimize=True)
