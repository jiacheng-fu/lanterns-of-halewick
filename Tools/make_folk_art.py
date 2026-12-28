"""More townspeople. Cuts the walking sheets and portraits out of two further 24x32 character packs (see CREDITS.txt)
and dyes the plain villagers' clothes and hair, so a crowd is not made of twins.
usage: python make_folk_art.py <folder with 'black' and 'ext'> <Resources folder>"""
import hashlib, os, sys
from PIL import Image
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from folk_dye import dye
src, out = sys.argv[1], sys.argv[2]
META = open(f'{out}/Characters/Adult-M-001.png.meta').read(); FACE = open(f'{out}/Faces/Adult-M-001.png.meta').read()

def save(im, folder, name, meta):
    p = f'{out}/{folder}/{name}.png'; im.save(p, optimize=True); old = meta.split('guid: ')[1][:32]
    with open(p + '.meta', 'w', newline='') as f: f.write(meta.replace(old, hashlib.md5(f'halewick {folder} {name}'.encode()).hexdigest()))

def cut(path):
    im = Image.open(path).convert('RGBA'); back = im.getpixel((0, 0))[:3]; grey = im.getpixel((152, 127))[:3]
    def clear(q): q.putdata([(0, 0, 0, 0) if p[:3] == back or p[3] == 0 else p for p in q.getdata()]); return q
    walk = clear(im.crop((0, 0, 72, 128))); part = im.crop((73, 0, 153, 72)); px = part.load()
    xs = [x for x in range(80) for y in range(72) if px[x, y][:3] == back]; ys = [y for x in range(80) for y in range(72) if px[x, y][:3] == back]
    return walk, clear(part.crop((min(xs), min(ys), max(xs) + 1, max(ys) + 1)))

made = 0
def add(path, name, dyes=0, face=True, keep=True):
    global made; walk, port = cut(path)
    if keep: save(walk, 'Characters', name, META); made += 1
    if keep and face: save(port, 'Faces', name, FACE)
    base = walk if keep else Image.open(f'{out}/Characters/{name}.png').convert('RGBA')
    for n in range(dyes): save(dye(base, name, n), 'Characters', f'{name}~{n + 1}', META); made += 1

npc, hero, dark = f'{src}/ext/NPC', f'{src}/ext/Heroes', f'{src}/black'
plain = [f'Adult-F-00{i}' for i in range(1, 7)] + [f'Adult-M-00{i}' for i in range(1, 10)] + ['Old-F-001', 'Old-M-001', 'Old-M-002', 'Child-F-001', 'Child-F-002', 'Child-M-001', 'Child-M-002']
for p in plain: add(f'{npc}/Townfolk-{p} light.png', p, 2, keep=False); add(f'{npc}/Townfolk-{p} dark.png', p + 'd', 2)
for a in ('Adult-F', 'Adult-M', 'Old-F', 'Old-M', 'Child-F', 'Child-M'): add(f'{dark}/Townfolk-{a}.png', a + '-b', 2)
for i in (1, 2): add(f'{npc}/Aristocrat-M-0{i} light.png', f'Noble-M-0{i}', 1); add(f'{npc}/Aristocrat-M-0{i} dark.png', f'Noble-M-0{i}d', 1)
for i in (1, 2, 3): add(f'{npc}/Aristocrate-F-0{i} dark.png', f'Noble-F-0{i}d', 1)
for a, b in (('Pirate-F-01', 'Pirate-F-01d'), ('Snow-M-01', 'Snow-M-01d'), ('Bard-M-01', 'Bard-M-01d')): add(f'{npc}/{a} dark.png', b)
for a in ('Fighter-M-02', 'Fighter-F-02', 'Ranger-M-01', 'Ranger-F-01', 'Healer-M-01', 'Healer-F-01'): add(f'{hero}/{a} dark.png', a + 'd'); add(f'{dark}/{a}.png', a + 'b')
print(made, 'sheets')
