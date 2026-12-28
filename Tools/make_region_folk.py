"""Dresses the plain townspeople for where they live: cloth in the colours of the place, and what people there wear on their heads.
Makes Characters/<cut>~<place><n>.png from the sheets that are there already (3 and 4 keep the hair of the old portrait), and a portrait to match for everybody named in Scripts/FolkData.cs.
Run from the project folder:  python Tools/make_region_folk.py [places]"""
import colorsys, glob, hashlib, os, random, re, sys
import numpy as np
from PIL import Image
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); OUT = 'Assets/RPG/Resources'
from folk_dye import dye
META = open(f'{OUT}/Characters/Adult-M-001.png.meta').read(); FACE = open(f'{OUT}/Faces/Adult-M-001.png.meta').read()
def save(im, folder, name, meta):
    p = f'{OUT}/{folder}/{name}.png'; im.save(p, optimize=True); old = meta.split('guid: ')[1][:32]
    with open(p + '.meta', 'w', newline='') as f: f.write(meta.replace(old, hashlib.md5(f'halewick {folder} {name}'.encode()).hexdigest()))

# Hats, 18 wide, the middle of the head between the 9th and 10th column. First the row they start on, counted from the top of the head.
# o outline, a cloth, b lit, c band or shade, d trim. "side" faces right, "back" is seen from behind; without them the front will do.
HATS = {
 'straw': dict(at=-2, brim=3, front=['......oooooo......', '.....obbbaaao.....', '.....obbaaaao.....', '.....odddddco.....', '..ooobbaaaaaaooo..', '.obbbaaaaaaaaaaco.', '..oooooooooooooo..']),
 'rush': dict(at=-3, brim=3, front=['........oo........', '.......obao.......', '......obaaco......', '.....obaacaco.....', '....obaacaacao....', '...obaacaaacaco...', '..obaacaaaaacaco..', '..oooooooooooooo..']),
 'flat': dict(at=-1, brim=2, front=['.....oooooooo.....', '...oobbbaaaaaoo...', '..obbaaaaaaaaaco..', '..occaaaaaaaacco..', '...oooooooooooo...'], side=['.....ooooooo......', '...oobbbaaaaoo....', '..obbaaaaaaaaaoo..', '..occaaaaaaaaaaco.', '...ooooooooooooo..']),
 'sailor': dict(at=-2, brim=2, front=['.....oooooooo.....', '...oobbbbaaaaoo...', '..obbbbaaaaaaaco..', '..oocaaaaaaacooo..'[:18], '...oddddddddddo...', '...oooooooooooo...']),
 'bandana': dict(at=-1, brim=3, front=['.....oooooooo.....', '....obbaaaaaao....', '...obaadaadaaao...', '...oaadaadaadao...', '...occcccccccco...'], side=['.....ooooooo......', '....obbaaaaaao....', '...obaadaadaaao...', '..ooadaadaadaao...', '.oaocccccccccco...', '.oaao.............', '..oo..............']),
 'beanie': dict(at=-3, brim=3, front=['........dd........', '.......dddd.......', '.....oobaaaoo.....', '....obabaabaao....', '...obaabaabaaao...', '...obaabaabaaao...', '...occcccccccco...', '...occcccccccco...']),
 'souwester': dict(at=-1, brim=3, front=['.....oooooooo.....', '....obbbaaaaao....', '...obbaaaaaaaco...', '..oobaaaaaaaacoo..', '.obbaaaaaaaaaaaco.', '..oooooooooooooo..'], side=['.....ooooooo......', '....obbbaaaaao....', '...obbaaaaaaaco...', '..obbaaaaaaaaaco..', 'oobaaaaaaaaaaaaco.', 'obaaoooooooooooo..', '.ooo..............']),
 'fur': dict(at=-2, brim=3, front=['....oooooooooo....', '..oobcbbcbbcbcoo..', '..obbcbbcbbcbbco..', '..obcbbcbbcbbcbo..', '..ocbbcbbcbbcbco..', '..obcbcbbcbbcbbo..', '...oooooooooooo...']),
 'turban': dict(at=-3, brim=3, front=['.......oooo.......', '.....oobbaaoo.....', '....obbacaabao....', '...obaacaabacao...', '..obacaabbacaaao..', '..oacaabbacaabao..', '..ooaabdbacaaboo..', '....oooooooooo....']),
 'tricorn': dict(at=-2, brim=3, front=['.....oooooooo.....', '....obbaaaaaao....', '.oo.obaaaaaaao.oo.', '.odoobaaaaaaaoodo.', '.oaddaaaaaaaaddao.', '..ooaddddddddaoo..', '....oooooooooo....'], side=['.....oooooo.......', '....obbaaaao......', '....obaaaaao...oo.', '.oooobaaaaaaooodo.', '.oddddaaaaaaddddo.', '..ooooddddddoooo..']),
 'cap': dict(at=-1, brim=2, front=['.....oooooooo.....', '....obbdaadaao....', '...obadaadaadao...', '...oddddddddddo...']),
 # these go round the face
 'gauze': dict(at=-2, brim=3, front=['......oooooo......', '.....obbbaaao.....', '.....obbaaaao.....', '..ooobaaaaaaaooo..', '.obbbaaaaaaaaaaco.', '..oooooooooooooo..', '...oddo....oddo...', '...odo......odo...', '...odo......odo...', '...odo......odo...', '...odo......odo...', '...odo......odo...', '...oddo....oddo...', '...oddo....oddo...', '....oo......oo....'], side=['......oooooo......', '.....obbbaaao.....', '.....obbaaaao.....', '..ooobaaaaaaaooo..', '.obbbaaaaaaaaaaco.', '..oooooooooooooo..', '...odddddo........', '...oddddo.........', '...oddddo.........', '...oddddo.........', '...odddddo........', '..oddddddo........', '..oddddddo........', '...oooooo.........'], back=['......oooooo......', '.....obbbaaao.....', '.....obbaaaao.....', '..ooobaaaaaaaooo..', '.obbbaaaaaaaaaaco.', '..oooooooooooooo..'] + ['...oddddddddddo...'] * 5 + ['..oddddddddddddo..'] * 2 + ['...oooooooooooo...']),   # a beekeeper's hat and veil
 'scarf': dict(at=-1, brim=2, front=['.....oooooooo.....', '....obbaaaaaao....', '...obbaaaaaaaao...', '...obaaaaaaaaao...', '...oaao....oaao...', '...oao......oao...', '...oao......oao...', '...oao......oao...', '...oao......oao...', '...oaao....oaco...', '....oaaooooaco....', '.....occaacco.....'], side=['.....ooooooo......', '....obbaaaaaoo....', '...obbaaaaaaaao...', '...obaaaaaaaaao...', '...obaaaaao.......', '...obaaaao........', '...obaaaao........', '...oaaaaao........', '...oaaaaao........', '...ocaaaaao.......', '....ocaaaaaoo.....', '.....occaaaao.....'], back=['.....oooooooo.....', '....obbaaaaaao....'] + ['...obbaaaaaaaao...'] * 2 + ['...obaaaaaaaaao...'] * 5 + ['...ocaaaaaaaaco...', '....ocaaaaaaco....', '.....occcccco.....']),
 'veil': dict(at=-1, brim=2, front=['.....oooooooo.....', '....obbaaaaaao....', '...obbaaaaaaaao...', '...oddddddddddo...', '...oaao....oaao...', '...oao......oao...', '...oao......oao...', '...oao......oao...', '..obao......oaao..', '..obaao....oaaco..', '..obaaaooooaaaco..', '..obaaaaaaaaaaco..', '...ocaaaaaaaaco...', '....oooccccooo....'], side=['.....ooooooo......', '....obbaaaaaoo....', '...obbaaaaaaaao...', '...oddddddddddo...', '...obaaaaao.......', '...obaaaao........', '...obaaaao........', '..obaaaaao........', '..obaaaaao........', '..obaaaaaao.......', '..obaaaaaaaoo.....', '..obaaaaaaaao.....', '..ocaaaaaaao......', '...oocccccoo......'], back=['.....oooooooo.....', '....obbaaaaaao....', '...obbaaaaaaaao...', '...oddddddddddo...'] + ['...obaaaaaaaaao...'] * 4 + ['..obaaaaaaaaaaco..'] * 4 + ['..ocaaaaaaaaacco..', '...oocccccccoo....']),
 'hood': dict(at=-3, brim=2, front=['........oo........', '.......obao.......', '.....oobaaaoo.....', '....obbaaaaaao....', '...obbaaaaaaaao...', '...obadddddddao...', '..obadd....ddaao..', '..oad........dao..', '..oad........dao..', '..oad........dao..', '..oad........dao..', '..oaad......daco..', '...oaadd..ddaco...', '...ocaaaddaaaco...', '....oocaaaacoo....', '......oooooo......'], side=['..oo..............', '..obooooooo.......', '...obbaaaaaoo.....', '...obbaaaaaaaoo...', '...obaaaaaaaaado..', '..obbaaaaaaddd....', '..obaaaaaadd......', '..obaaaaaad.......', '..obaaaaaad.......', '..obaaaaaad.......', '..oaaaaaaad.......', '..ocaaaaaadd......', '...ocaaaaaaddo....', '...ocaaaaaaaao....', '....oocaaaacoo....', '......oooooo......'], back=['........oo........', '.......obao.......', '.....oobaaaoo.....', '....obbaaaaaao....'] + ['...obbaaaaaaaao...'] * 2 + ['..obbaaaaaaaaaco..'] * 6 + ['...obaaaaaaaaco...', '...ocaaaaaaaaco...', '....oocaaaacoo....', '......oooooo......']),
}
INK = (34, 24, 32)
def shades(c, trim, band=None): f = lambda k: tuple(min(255, int(v * k)) for v in c); return dict(o=INK, a=c, b=tuple(min(255, int(v * 1.16 + 18)) for v in c), c=band or f(.68), d=trim)
CREAM, WHITE, GOLD, RED = (232, 220, 190), (240, 240, 236), (226, 178, 74), (176, 48, 52)
# cloth: hue, how strong, how bright. women, men, old, young: the hats people pick from, None for bare heads.
PLACES = {
 'port': dict(cloth=[(216, .6, .7), (4, .66, .85), (208, .45, 1.05), (34, .3, 1.15), (222, .5, .55)], women=[('scarf', WHITE, WHITE), None, ('straw', (214, 190, 140), (48, 74, 130)), None], men=[('sailor', WHITE, (44, 66, 122)), ('tricorn', (52, 62, 104), GOLD), ('bandana', (172, 50, 50), CREAM), None, ('sailor', (52, 70, 122), WHITE)], kids=[('sailor', WHITE, RED), None, None]),
 'farm': dict(cloth=[(40, .66, .95), (82, .5, .75), (20, .62, .78), (56, .5, 1), (28, .5, .6)], women=[('straw', (232, 198, 104), (188, 66, 48)), ('scarf', (206, 98, 60), GOLD), ('straw', (232, 198, 104), (104, 132, 62)), ('scarf', (226, 196, 116), GOLD)], men=[('straw', (226, 190, 96), (120, 80, 46)), ('straw', (206, 164, 84), (92, 116, 60)), None, ('straw', (238, 208, 122), (180, 60, 44))], kids=[('straw', (232, 198, 104), (188, 66, 48)), None]),
 'coast': dict(cloth=[(180, .55, .85), (12, .55, 1.05), (196, .5, .95), (172, .4, 1.1), (190, .62, .6)], stripes=True, women=[('scarf', (92, 176, 178), WHITE), None, ('souwester', (236, 192, 72), WHITE), ('scarf', (232, 122, 98), WHITE)], men=[('souwester', (236, 192, 72), WHITE), ('beanie', (202, 74, 60), WHITE), ('beanie', (58, 122, 140), CREAM), None, ('souwester', (88, 124, 116), WHITE)], kids=[('beanie', (58, 138, 150), WHITE), ('souwester', (236, 192, 72), WHITE), None]),
 'peak': dict(cloth=[(356, .68, .72), (222, .6, .72), (22, .5, .6), (268, .35, .68), (200, .4, .8)], collar=((236, 230, 220), (188, 176, 166)), women=[('hood', (168, 48, 56), (240, 236, 228)), ('fur', (206, 196, 184), WHITE), ('hood', (62, 84, 142), (240, 236, 228))], men=[('fur', (120, 88, 66), WHITE), ('fur', (176, 168, 164), WHITE), ('hood', (96, 72, 60), (232, 224, 210)), ('beanie', (150, 48, 54), WHITE)], kids=[('beanie', (176, 54, 58), WHITE), ('hood', (74, 104, 164), (240, 236, 228))]),
 'dune': dict(cloth=[(42, .3, 1.2), (36, .72, 1.05), (232, .55, .68), (28, .22, 1.25), (12, .6, .78), (178, .45, .75)], women=[('veil', (238, 230, 208), GOLD), ('veil', (60, 74, 142), GOLD), ('veil', (222, 146, 58), CREAM), ('veil', (150, 54, 64), GOLD)], men=[('turban', (240, 234, 216), RED), ('veil', (240, 234, 220), (58, 46, 48)), ('turban', (226, 148, 56), GOLD), ('turban', (64, 82, 152), GOLD)], kids=[('cap', (240, 232, 212), (60, 122, 142)), ('veil', (226, 178, 96), CREAM), ('cap', (176, 60, 56), GOLD)]),
 'fen': dict(cloth=[(74, .42, .62), (30, .42, .6), (200, .22, .7), (92, .34, .55), (48, .4, .72)], women=[('hood', (98, 108, 72), (132, 142, 92)), ('rush', (186, 172, 104), INK), ('hood', (92, 106, 118), (126, 142, 150)), ('scarf', (132, 128, 96), INK)], men=[('rush', (178, 162, 96), INK), ('hood', (92, 96, 60), (128, 130, 84)), ('rush', (150, 142, 90), INK), ('hood', (112, 88, 64), (146, 118, 84))], kids=[('hood', (110, 122, 78), (150, 160, 104)), ('rush', (186, 172, 104), INK)]),
 'wood': dict(cloth=[(118, .4, .58), (24, .5, .55), (14, .3, .5), (140, .3, .6)], women=[('hood', (62, 98, 62), (112, 146, 72)), ('flat', (92, 74, 64), INK)], men=[('flat', (74, 66, 66), INK), ('flat', (104, 80, 56), INK), ('hood', (58, 86, 58), (108, 138, 70))], kids=[('flat', (84, 72, 66), INK), ('hood', (66, 104, 62), (118, 150, 76))]),
 'tangle': dict(cloth=[(44, .55, .72), (76, .4, .6), (22, .5, .62), (52, .3, .95), (96, .3, .5)], women=[('gauze', (208, 172, 92), (196, 196, 168)), ('scarf', (182, 142, 62), CREAM), ('gauze', (190, 160, 96), (184, 186, 160))], men=[('gauze', (198, 164, 90), (190, 190, 162)), ('hood', (104, 92, 52), (164, 142, 74)), ('flat', (112, 88, 52), INK)], kids=[('straw', (214, 180, 96), (112, 132, 60)), None, ('gauze', (208, 172, 92), (196, 196, 168))]),   # wax, moss and bark
 'strand': dict(cloth=[(30, .34, .62), (84, .3, .55), (2, .48, .62), (206, .24, .62), (40, .2, 1.05)], collar=((214, 204, 180), (168, 156, 132)), women=[('scarf', (206, 194, 164), WHITE), ('scarf', (112, 116, 74), WHITE), None, ('scarf', (142, 62, 56), WHITE)], men=[('souwester', (70, 72, 76), WHITE), ('beanie', (136, 60, 54), CREAM), ('beanie', (104, 108, 72), CREAM), ('bandana', (92, 84, 78), CREAM), None], kids=[('beanie', (112, 116, 76), CREAM), ('souwester', (84, 86, 88), WHITE), None]),
 'stair': dict(cloth=[(8, .55, .8), (30, .16, 1.2), (200, .26, .72), (48, .5, .9), (350, .3, .6)], women=[('scarf', (186, 88, 58), CREAM), ('hood', (206, 178, 138), (150, 72, 52)), ('scarf', (226, 206, 168), (170, 70, 50))], men=[('turban', (178, 80, 56), CREAM), ('hood', (196, 164, 124), (140, 66, 48)), ('straw', (222, 196, 140), (150, 60, 44)), ('turban', (226, 208, 172), (150, 60, 44))], kids=[('cap', (178, 80, 56), CREAM), ('scarf', (222, 200, 160), RED), None]),
 'moor': dict(cloth=[(286, .3, .62), (24, .34, .5), (212, .2, .62), (330, .3, .66), (40, .22, .9)], women=[('scarf', (138, 106, 150), CREAM), ('hood', (92, 82, 104), (176, 160, 170)), None, ('scarf', (196, 186, 164), (120, 90, 130))], men=[('flat', (96, 82, 76), INK), ('beanie', (112, 88, 128), CREAM), ('flat', (86, 92, 104), INK), None, ('beanie', (70, 80, 96), (170, 140, 176))], kids=[('beanie', (150, 112, 160), CREAM), ('scarf', (150, 116, 90), CREAM), None]),
}

def stamp(px, art, kind, cx, top, ink, box):
    """one hat on one head. box is the frame it may draw in"""
    h = HATS[kind]; x0 = cx - 9
    for i, row in enumerate(art):
        for j, c in enumerate(row):
            x, y = x0 + j, top + h['at'] + i
            if c != '.' and box[0] <= x < box[2] and box[1] <= y < box[3]: px[x, y] = ink[c] + (255,)
def flip(rows): return [r[::-1] for r in rows]
def heads(im):
    """for each of the 12 frames: where the head begins and its middle column"""
    px = im.load(); res = []
    for r in range(4):
        for c in range(3):
            X, Y = c * 24, r * 32; wide = lambda y: [x for x in range(X, X + 24) if px[x, y][3]]; top = next(y for y in range(Y, Y + 32) if len(wide(y)) >= 7); low = max(y for y in range(Y, Y + 32) if wide(y)); res.append((r, c, top, low))
    return res
def frame_head(im, name):
    """the top of the head under big hair, and its middle, from the plain rule that heads are 11 pixels to the chin"""
    out = []; tall = name.startswith('Child')
    for r, c, top, low in heads(im):
        body = low - (21 if tall else 26)   # everybody has the same skeleton
        px = im.load(); Y = r * 32; xs = [x for y in range(low - (11 if tall else 14), low - 7) for x in range(c * 24, c * 24 + 24) if px[x, y][3]]; mid = (min(xs) + max(xs) + 1) // 2 if r in (0, 2) and not name.startswith('Old') else c * 24 + 12
        out.append((r, c, max(top, body - 1), mid))
    return out
def wear(im, name, hat, place):
    kind, colour, trim = hat; h = HATS[kind]; ink = shades(colour, trim); q = im.copy(); px = q.load()
    for r, c, top, mid in frame_head(im, name):
        side = r in (1, 3); art = h.get('side', h['front']) if side else h.get('back', h['front']) if r == 0 else h['front']; art = flip(art) if r == 3 else art; cx = mid + (0 if not side else 0); box = (c * 24, r * 32, c * 24 + 24, r * 32 + 32)
        around = 'back' in h
        for y in range(box[1], min(box[3], top + h['brim'] + (9 if around else 0))):
            for x in range(box[0], box[2]):
                if y < top + h['brim'] or abs(x + .5 - cx) > (6 if not side else 7): 
                    if y < top + h['brim'] or not name.startswith('Old') or abs(x + .5 - cx) < 9: px[x, y] = (0, 0, 0, 0)   # hair that will not go under it
        stamp(px, art, kind, cx, top, ink, box)
    return q
def details(im, name, p):
    q = im.copy(); px = q.load(); kid = name.startswith('Child')
    for r, c, top, mid in frame_head(im, name):
        neck = top + (10 if kid else 11); half = 3 if r in (1, 3) else 5
        if 'collar' in p:
            for y in (neck, neck + 1):
                for x in range(mid - half, mid + half):
                    if px[x, y][3] and (r != 2 or y > neck or abs(x + .5 - mid) > 2): px[x, y] = p['collar'][(x + y) % 3 == 0] + (255,)
        if p.get('stripes') and name.startswith(('Adult-M', 'Child-M')):
            for y in range(neck + 1, neck + 7, 2):
                for x in range(mid - half + 1, mid + half - 1):
                    v = px[x, y]
                    if v[3] and max(v[:3]) - min(v[:3]) > 26 and not (v[0] > v[2] + 40 and v[0] > 150): px[x, y] = (226, 230, 226, 255)
    return q
def seed_of(name): return int(hashlib.md5(name.encode()).hexdigest(), 16)
LIVERY = {'port': (218, .6, .8), 'farm': (84, .5, .7), 'coast': (178, .6, .8), 'peak': (354, .7, .75), 'dune': (38, .7, 1), 'fen': (70, .4, .55), 'wood': (118, .45, .55), 'strand': (30, .4, .55), 'stair': (8, .6, .75), 'moor': (284, .32, .55), 'tangle': (48, .5, .65)}
def look(cut, place, n):
    if cut.startswith('Fighter'): base = Image.open(f'{OUT}/Characters/{cut}.png').convert('RGBA'); return dye(base, cut, n, [LIVERY[place]], False), None, base   # the watch: the same coat for all of them
    p = PLACES[place]; base = Image.open(f'{OUT}/Characters/{cut}.png').convert('RGBA'); im = dye(base, cut + place, n, p['cloth'], n < 3); im = details(im, cut, p); hats = p['kids' if cut.startswith('Child') else 'women' if '-F' in cut else 'men']; hat = hats[(seed_of(re.sub('d$', '', cut)) + n * 2 + cut.endswith('d')) % len(hats)]
    if hat and hat[0] in ('hood', 'scarf', 'veil') and cut.startswith('Old-M-001'): hat = next((h for h in hats if h and h[0] not in ('hood', 'scarf', 'veil')), None)   # nothing goes over that beard
    return im, hat, base

# ---- portraits: where the middle and the top of the head are in each of them
SKULL = {'Adult-F-b': (26, 4), 'Adult-M-b': (20, 1), 'Child-F-b': (26, 4), 'Child-M-b': (21, 1), 'Old-F-b': (19, 1), 'Old-M-b': (19, 1), 'Adult-F-001': (29, 5), 'Adult-F-002': (30, 5), 'Adult-F-003': (31, 4), 'Adult-F-004': (22, 9), 'Adult-F-005': (28, 4), 'Adult-F-006': (30, 1), 'Adult-M-001': (31, 5), 'Adult-M-002': (24, 4), 'Adult-M-003': (24, 4), 'Adult-M-004': (23, 6), 'Adult-M-005': (25, 16), 'Adult-M-006': (24, 3), 'Adult-M-007': (24, 3), 'Adult-M-008': (25, 3), 'Adult-M-009': (27, 2), 'Old-F-001': (26, 3), 'Old-M-001': (23, 1), 'Child-F-001': (27, 3), 'Child-F-002': (28, 5), 'Child-M-001': (28, 5), 'Child-M-002': (30, 9)}
def brimmed(im, hat):
    """a wide straw hat set on a face that is already veiled"""
    a = np.array(im); H, W = a.shape[:2]; y, x = np.mgrid[0:H, 0:W].astype(float); cx = W / 2; straw = np.array(hat[1], float); b = np.zeros((H + 8, W + 12, 4), np.uint8); b[8:, 6:6 + W] = a; a = b; y, x = np.mgrid[0:H + 8, 0:W + 12].astype(float); cx += 6; dx, dy = x - cx, y - 8
    for m, k in ((((dx / 18) ** 2 + ((dy - 7) / 14) ** 2 <= 1) & (dy < 9), 1), ((dx / 32) ** 2 + ((dy - 11) / 5.5) ** 2 <= 1, 1.06)):
        l = np.clip(.95 - dx / 90 - (dy - 4) / 60 + .09 * np.sin(dx * 1.5) * np.sin(dy * 1.5), .5, 1.2) * k; a[m, :3] = np.clip(straw * l[..., None], 0, 255)[m]; a[m, 3] = 255; e = m & ~(np.roll(m, 1, 0) & np.roll(m, -1, 0) & np.roll(m, 1, 1) & np.roll(m, -1, 1)); a[e, :3] = straw * .3 + np.array(INK) * .5
    g = (np.abs(dx) < 18) & (dy > 4) & (dy < 8); a[g, :3] = np.array(hat[2]) * .8; ys, xs = np.nonzero(a[..., 3]); return Image.fromarray(a[ys.min():ys.max() + 1, xs.min():xs.max() + 1])
def portrait(cut, hat, before, after):
    im = Image.open(f'{OUT}/Faces/{cut}.png').convert('RGBA'); a = np.array(im); cx, top = SKULL[re.sub('d$', '', cut)]; pad, up = 6, 12; b = np.zeros((a.shape[0] + up, a.shape[1] + pad * 2, 4), np.uint8); b[up:, pad:pad + a.shape[1]] = a; a = b; cx += pad; top += up; H, W = a.shape[:2]; y, x = np.mgrid[0:H, 0:W].astype(float)
    # the bit of clothing at the bottom takes the colour that the clothes took
    was, now = np.array(before.convert('RGB')).reshape(4, 32, 72, 3)[2, 16:26, 24:48], np.array(after.convert('RGB')).reshape(4, 32, 72, 3)[2, 16:26, 24:48]; moved = np.abs(was.astype(int) - now).sum(-1) > 12
    if moved.sum() > 8:
        k = (now[moved].mean(0) + 6) / (was[moved].mean(0) + 6); low = (y > H - 9) & (a[..., 3] > 0); c = a[..., :3].astype(float); skin = (c[..., 0] > c[..., 1] * 1.12) & (c[..., 1] > c[..., 2] * 1.08) & (c[..., 0] > 95); grey = (c.max(-1) - c.min(-1) < 45) & (c.max(-1) > 120); m = low & ~skin & ~grey; a[m, :3] = np.clip(c[m] * k, 0, 255)
    if hat and hat[0] == 'gauze': im = portrait(cut, ('veil', hat[2], hat[2]), before, after); return brimmed(im, hat)
    if hat:
        kind, col, trim = hat; ink = shades(col, trim); T = lambda k: np.array(ink[k], float); ell = lambda ox, oy, rx, ry: ((x - cx - ox) / rx) ** 2 + ((y - top - oy) / ry) ** 2 <= 1; dy = y - top; dx = x - cx
        def lay(mask, base, folds=None):
            light = np.clip(.55 - dx / 62 - (dy - 6) / 70, 0, 1) if folds is None else np.clip(.55 - dx / 62 - (dy - 6) / 90 + folds, 0, 1); q = np.digitize(light, (.28, .5, .74)); tones = np.array([base * .62, base * .82, base, np.minimum(255, base * 1.13 + 16)]); a[mask, :3] = tones[q][mask]; a[mask, 3] = 255
            e = mask & ~(np.roll(mask, 1, 0) & np.roll(mask, -1, 0) & np.roll(mask, 1, 1) & np.roll(mask, -1, 1)); a[e, :3] = base * .3 + np.array(INK) * .5
        def bare(line, keep): a[(dy < line) & ~keep] = 0
        weave = .11 * np.sin(dx * 1.5) * np.sin(dy * 1.5); cloth, band = T('a'), T('d')
        if kind in ('straw', 'rush', 'souwester', 'sailor', 'flat', 'tricorn'):
            if kind == 'straw': crown, brim, line, tex = ell(0, 9, 19, 17) & (dy < 13), ell(0, 13, 32, 6), 13, weave
            elif kind == 'rush': crown, brim, line, tex = (dy > -10) & (dy < 13) & (np.abs(dx) < 3 + (dy + 10) * 1.25), ell(0, 13, 32, 5), 13, .16 * np.sin(np.arctan2(dx, dy + 14) * 26)
            elif kind == 'souwester': crown, brim, line, tex = ell(0, 11, 22, 16) & (dy < 13), ell(0, 13, 31, 6), 13, None
            elif kind == 'sailor': crown, brim, line, tex = ell(0, 3, 27, 9), (np.abs(dx) < 21) & (dy > 7) & (dy < 14), 10, None
            elif kind == 'flat': crown, brim, line, tex = ell(0, 5, 27, 11) & (dy < 11), ell(0, 11, 22, 5), 11, weave * .6
            else: crown, brim, line, tex = ell(0, 9, 19, 16) & (dy < 12), (np.abs(dx) < 33) & (dy > 8 - np.abs(dx) * .42) & (dy < 15 - np.maximum(0, np.abs(dx) - 14) * .45), 12, None
            bare(line, crown | brim); lay(crown, cloth, tex)
            if kind == 'straw': lay(crown & (dy > 4), band)
            lay(brim, band if kind == 'sailor' else cloth, tex)
            if kind == 'tricorn': g = brim & (np.abs(dy - (8 - np.abs(dx) * .42)) < 1.7); a[g, :3] = band
        elif kind in ('bandana', 'beanie', 'cap', 'turban', 'fur'):
            if kind == 'turban': shape, tex, line = ell(0, 5, 26, 17) & (dy < 15 - np.abs(dx) * .12), .24 * np.sin((dy + np.abs(dx) * .55) * .95), 12
            elif kind == 'fur': shape, tex, line = (np.abs(dx) < 25 - np.maximum(0, -dy - 2) * .8) & (dy > -8) & (dy < 14), .34 * np.sin(dx * 1.9 + np.sin(dy * 1.7) * 2) * np.sin(dy * 1.3), 13
            elif kind == 'beanie': shape, tex, line = ell(0, 11, 22, 18) & (dy < 15), .16 * np.sin(dx * 1.25), 13
            elif kind == 'cap': shape, tex, line = ell(0, 11, 21, 13) & (dy < 11), None, 10
            else: shape, tex, line = ell(0, 12, 22, 15) & (dy < 14 - np.abs(dx) * .1), None, 12
            bare(line, shape); lay(shape, cloth, tex)
            if kind == 'beanie': lay(shape & (dy > 7), cloth * .8, .16 * np.sin(dx * 1.9)); lay(ell(0, -8, 5, 5), band)
            if kind == 'cap': g = shape & (dy > 6) & (dy < 10); a[g, :3] = band; g = shape & (dy < 5) & (np.sin(dx * .7) * np.sin(dy * .9) > .5); a[g, :3] = band
            if kind == 'bandana': g = shape & (np.sin(dx * .8 + 1) * np.sin(dy * .8) > .62); a[g, :3] = band
            if kind == 'turban': lay(ell(0, 6, 3, 4), band)
        else:   # goes round the face
            turn = -3 if re.search('F-004|M-004', cut) else 0; hole = ell(turn, 31, 17, 24 if kind == 'hood' else 23); outer = ell(0, 25, 27, 31) | (dy > 25) & (np.abs(dx) < 27 + np.maximum(0, dy - 44) * .2)
            if kind == 'hood': outer |= (dy < 10) & (dy > -12) & (np.abs(dx) < 3 + (dy + 12) * .95)
            if kind == 'scarf': outer &= dy < 60 - np.abs(dx) * .3
            ring = outer & ~hole; a[~outer & (dy < 62)] = 0; lay(ring, cloth, .12 * np.sin(dx * .5 + dy * .16) if kind != 'hood' else None)
            if kind == 'hood': r = ell(turn, 31, 21, 28) & ring; lay(r, band, .3 * np.sin(dx * 2.1) * np.sin(dy * 1.9) if sum(trim) > 600 else None)
            if kind == 'veil': g = ring & (dy > 3) & (dy < 8); lay(g, band)
    ys, xs = np.nonzero(a[..., 3]); return Image.fromarray(a[ys.min():ys.max() + 1, xs.min():xs.max() + 1])

# who of the grown-ups lives where. Looks in Scripts/Nerve.cs has the same list
CUTS = {'port': 'F-001 F-002 F-005 F-006 M-001 M-003 M-007 M-008', 'farm': 'F-002 F-004 F-006 M-002 M-006 M-009 M-007', 'coast': 'F-001 F-003 F-005 M-002 M-004 M-006 M-005', 'peak': 'F-003 F-002 F-005 M-001 M-006 M-003 M-008', 'dune': 'F-004 F-005 F-001 F-003 M-001 M-004 M-005 M-008', 'fen': 'F-002 F-003 F-004 F-006 M-003 M-007 M-009 M-002', 'wood': 'F-005 F-001 M-004 M-006 M-001', 'strand': 'F-001 F-003 F-006 M-002 M-005 M-006 M-009', 'stair': 'F-002 F-003 F-006 M-001 M-002 M-003 M-006 M-009', 'moor': 'F-003 F-006 F-002 F-004 M-002 M-005 M-003 M-009', 'tangle': 'F-003 F-004 M-002 M-006 M-009'}
if __name__ == '__main__':
    used = set(t for f in ['FolkData.cs'] + sorted(f for f in os.listdir('Assets/RPG/Scripts') if re.fullmatch(r'Land\w+\.cs', f)) for t in re.findall(r'"([\w-]+~[a-z]+\d)"', open(f'Assets/RPG/Scripts/{f}', encoding='utf-8').read()) if t.split('~')[1][:-1] in PLACES); todo = set(used)
    for place, cuts in CUTS.items():
        for c in ['Adult-' + c for c in cuts.split()] + ['Old-F-001', 'Old-M-001', 'Child-F-001', 'Child-F-002', 'Child-M-001', 'Child-M-002']:
            for s in ('', 'd'): todo |= {f'{c}{s}~{place}{n}' for n in (1, 2)}
        todo |= {f'Fighter-{c}-02{s}~{place}1' for c in 'MF' for s in ('', 'd', 'b')}
        for c in ('Adult-F-b', 'Adult-M-b', 'Old-F-b', 'Old-M-b', 'Child-F-b', 'Child-M-b'): todo |= {f'{c}~{place}{n}' for n in (1, 2)}
    if sys.argv[1:]: todo, used = ({t for t in q if re.sub(r'.*~|\d$', '', t) in sys.argv[1:]} for q in (todo, used))   # only these places
    for t in sorted(todo):
        cut, tag = t.split('~'); im, hat, base = look(cut, tag[:-1], int(tag[-1])); save(wear(im, cut, hat, tag) if hat else im, 'Characters', t, META)
        if t in used: save(portrait(cut, hat, base, im), 'Faces', t, FACE)
    print(len(todo), 'sheets,', len(used), 'portraits')
