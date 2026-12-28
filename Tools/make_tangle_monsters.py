"""Makes the monsters of the Tanglewood that come with drawings of their own steps: the walking tree, the red cap and the boar. (The others are cut up by make_monster_moves.py.)
Run from the project folder:  python -I Tools/make_tangle_monsters.py forestfiendspackoga.zip Boar.zip   (see CREDITS.txt for where they come from)"""
import sys, zipfile, io, random
import numpy as np
from PIL import Image
from PIL.PngImagePlugin import PngInfo
OUT = 'Assets/RPG/Resources/Monsters'
def quant(fr, n, ink):
    """Few colours for the whole set, hard edges and a dark line around, like the other monsters."""
    w = sum(f.width for f in fr); h = max(f.height for f in fr); al = Image.new('RGBA', (w, h)); x = 0
    for f in fr: al.paste(f, (x, 0)); x += f.width
    a = np.array(al); m = a[..., 3] > 120; q = np.array(al.convert('RGB').quantize(n, dither=0).convert('RGB')); p = np.pad(m, 1); edge = m & ~(p[:-2, 1:-1] & p[2:, 1:-1] & p[1:-1, :-2] & p[1:-1, 2:]); q[edge] = (q[edge] * .35 + np.array(ink) * .65).astype(np.uint8)
    b = Image.fromarray(np.dstack([q, m * 255]).astype(np.uint8)); r = []; x = 0
    for f in fr: r.append(b.crop((x, 0, x + f.width, f.height))); x += f.width
    return r
def tone(im, f): a = np.array(im).astype(float); l = a[..., :3] @ [.3, .59, .11]; a[..., :3] = np.clip(f(a[..., :3], l[..., None]), 0, 255); return Image.fromarray(a.astype(np.uint8))
def sheet(name, frames, still, grow=0):
    """frames: 21 pictures (8 standing, 8 walking, 2 drawing back, 2 striking, 1 being hit) on one canvas, all with the same corner; still is cut out of the first."""
    box = still.getbbox(); w, h = box[2] - box[0], box[3] - box[1]; pad = max(12, int(max(w, h) * .3)) + grow; low = 6; W, H = w + pad * 2, h + pad + low; s = Image.new('RGBA', (W * 7, H * 3)); note = PngInfo(); note.add_text('steps', '8')
    for i, f in enumerate(frames): c = Image.new('RGBA', (W, H)); c.paste(f, (pad - box[0], pad - box[1])); s.paste(c, (i % 7 * W, i // 7 * H))
    still.crop(box).save(f'{OUT}/{name}.png', optimize=True); s.save(f'{OUT}/Moves/{name}.png', optimize=True, pnginfo=note); own = open(f'{OUT}/Moves/margins.txt').read().splitlines(); own = [o for o in own if o and o.split()[0] != name] + [f'{name} {pad} {low}']; open(f'{OUT}/Moves/margins.txt', 'w', newline='\n').write('\n'.join(own) + '\n'); print(name, w, h, 'frame', W, H)
def fiend(z, folder, names, scale, look, colours, ink, name, extra=None):
    """Every motion has its own canvas: they are laid over one another by the feet of the first drawing, which is always the same."""
    C = 260; got = {}; base = None
    for k in set(names.values()):
        fs = sorted(n for n in z.namelist() if f'{folder}/{k}__' in n); ims = [Image.open(io.BytesIO(z.read(n))).convert('RGBA') for n in fs]; b = ims[0].point(lambda v: v).getchannel('A').point(lambda v: 255 if v > 120 else 0).getbbox(); f = []
        for im in ims: c = Image.new('RGBA', (C, C)); c.paste(im, (C // 2 - (b[0] + b[2]) // 2, C - 40 - b[3])); f.append(c)
        got[k] = f
    eight = (0, 1, 3, 4, 5, 6, 8, 9); pick = [(names['idle'], i) for i in eight] + [(names['walk'], i) for i in eight] + [(names['hit'], 6), (names['hit'], 7), (names['hit2'], 1), (names['hit2'], 5), (names['hurt'], 2)]
    s = int(C * scale); fr = []
    for k, i in pick: f = got[k][min(i, len(got[k]) - 1)].resize((s, s), Image.BOX); fr.append(tone(f, look))
    fr = quant(fr, colours, ink); fr = [extra(f, i) for i, f in enumerate(fr)] if extra else fr; sheet(name, fr, fr[0])
z = zipfile.ZipFile(sys.argv[1])
# the crab tree: moss and old gold instead of lime, and small red apples that hang where the leaves are
def crab(c, l): g = np.clip((c[..., 1:2] - c[..., 0:1] * .86) / 40, 0, 1); leaf = np.concatenate([l * .62 + 6, l * .72 + 8, l * .3 + 16], -1); wood = np.concatenate([c[..., 0:1] * .86 + 6, c[..., 1:2] * .84 + 6, c[..., 2:3] * .8 + 14], -1); return leaf * g + wood * (1 - g)
def apples(f, i):
    a = np.array(f); ys, xs = np.nonzero(a[..., 3]); top = ys.min(); mid = (xs[ys < top + 34].min() + xs[ys < top + 34].max()) / 2; wide = xs[ys < top + 34].max() - mid; r = random.Random(3)
    for k in range(15):
        x = int(mid + (r.random() * 2 - 1) * wide * .8); y = int(top + 9 + r.random() * 27); p = a[max(0, y - 1):y + 3, max(0, x - 1):x + 3]
        if p.shape[:2] != (4, 4) or (p[..., 3] < 255).any() or (p[..., 1].astype(int) < p[..., 0]).sum() > 5: continue
        for dy, row in enumerate(('.oo.', 'orro', 'oRro', '.oo.')):
            for dx, q in enumerate(row):
                if q != '.': a[y - 1 + dy, x - 1 + dx, :3] = {'o': (70, 22, 26), 'r': (176, 40, 38), 'R': (236, 122, 84)}[q]
    return Image.fromarray(a)
fiend(z, '_walking_tree_pack/Low', dict(idle='Idle1', walk='Walk', hit='Attack2', hit2='Hurt', hurt='Attack1'), .96, crab, 26, (26, 22, 24), 'crabtree', apples)
fiend(z, '_Pack_crazy_mushroom/Low', dict(idle='red_idle1', walk='red_walk', hit='red_attack2', hit2='red_hurt', hurt='red_attack1'), .5, lambda c, l: l + (c - l) * np.array([.78, .8, .72]) - 6, 22, (34, 22, 26), 'crosscap')
# the boar: twice as large with the corners rounded off, turned about, tusks, a red eye and a back full of moss
def twice(a):
    o = a.repeat(2, 0).repeat(2, 1); p = np.pad(a, ((1, 1), (1, 1), (0, 0)), mode='edge'); up, dn, lf, rt, me = p[:-2, 1:-1], p[2:, 1:-1], p[1:-1, :-2], p[1:-1, 2:], a; eq = lambda u, v: (u == v).all(-1)
    for y, x, u, v, s, t in ((0, 0, lf, up, dn, rt), (0, 1, up, rt, lf, dn), (1, 0, lf, dn, up, rt), (1, 1, dn, rt, lf, up)): m = eq(u, v) & ~eq(u, s) & ~eq(v, t); o[y::2, x::2][m] = u[m]
    return o
b = zipfile.ZipFile(sys.argv[2]); cut = lambda n: [np.array(Image.open(b.open(f'Boar/Boar_{n}.png')).convert('RGBA'))[:, i * 64:i * 64 + 64][:, ::-1] for i in range(Image.open(b.open(f'Boar/Boar_{n}.png')).width // 64)]
def boar(a, i):
    a = twice(a); m = a[..., 3] > 0; h, w = m.shape; l = a[..., :3].astype(float) @ [.3, .59, .11]; r = random.Random(7); out = a.copy(); ink = l < 14; out[..., :3] = np.where(ink[..., None], (28, 22, 26), np.dstack([l * 1.12 + 14, l * .98 + 12, l * .82 + 20]).astype(np.uint8)); top = {x: np.nonzero(m[:, x])[0].min() for x in range(w) if m[:, x].any()}; xs = sorted(top); x0, x1 = xs[0], xs[-1]; W = x1 - x0
    for x in range(x0 + int(W * .16), x0 + int(W * .74)):   # moss, deepest over the shoulders, with a few ferns standing up
        n = r.random(); t = (x - x0) / W; d = int(5 + 7 * np.sin((t - .16) / .58 * np.pi) + n * 4); y = top[x]
        if y > h * .72: continue
        for k in range(-1 - (n > .72) - 2 * (n > .92), d):
            if 0 <= y + k < h and (k < 0 or m[y + k, x]): c = (150, 168, 74) if k < 1 and n > .4 else (106, 132, 56) if (k * 3 + x * 5) % 7 < 3 or k < 3 else (70, 98, 48); out[y + k, x] = (*((44, 58, 34) if k == -1 - (n > .72) - 2 * (n > .92) else c), 255)
        if m[y:, x].any() and n > .5 and y + d < h and m[y + d, x]: out[y + d, x, :3] = (56, 74, 40)
    ys = [y for y in range(h) if m[y, x1 - 1]]; sy = int(np.mean(ys)) if ys else h // 2   # by the snout
    for dx, dy in ((-7, 0), (-6, -1), (-5, -3), (-5, -2), (-6, 0), (-4, -4), (-4, -5), (-12, 2), (-11, 1), (-10, 0), (-10, -1)): out[np.clip(sy + dy, 0, h - 1), x1 + dx] = (238, 228, 196, 255)
    return Image.fromarray(out)
def eye(f, still=[None]):
    a = np.array(f); xs = np.nonzero(a[..., 3].any(0))[0]; x1 = xs[-1]; ys = np.nonzero(a[:, x1 - 1, 3])[0]; sy = int(ys.mean()); y, x = sy - 8, x1 - 16; a[y:y + 2, x:x + 2] = (226, 74, 48, 255); a[y - 1, x - 1:x + 3] = (28, 22, 26, 255); return Image.fromarray(a)
def lean(f, dx, sh, squash=1): w, h = f.size; foot = h - 1; return f.transform(f.size, Image.AFFINE, (1, sh, -dx - sh * foot, 0, squash, foot * (1 - squash)), 0)
I, K, R = cut('Idle'), cut('Walk'), cut('Run'); fr = [eye(boar(a, 0)) for a in [I[i % len(I)] for i in range(8)] + [K[i % len(K)] for i in range(8)] + [I[0], I[0], R[2], R[3], I[0]]]
fr[16:] = lean(fr[16], -3, -.06, 1.05), lean(fr[17], -7, -.12, 1.12), lean(fr[18], 12, .1), lean(fr[19], 7, .05), lean(fr[20], -6, -.22, 1.04); print("boar drawings:", len(I), "standing", len(K), "walking")
sheet('mossboar', fr, fr[0])
