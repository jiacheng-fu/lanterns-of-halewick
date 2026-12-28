"""The round badge for animals made friends with: make_paw_badge.py <Resources/UI>"""
import sys, math
from PIL import Image, ImageDraw
ui = sys.argv[1]; S = 4; n = 128 * S; big = Image.open(ui + '/m_camp.png').convert('RGBA').resize((n, n), Image.LANCZOS); c = 64 * S; R = 49.5 * S; d = Image.new('RGBA', (n, n), (0, 0, 0, 0)); px = ImageDraw.Draw(d)
for y in range(int(c - R), int(c + R) + 1):
    k = (y - (c - R)) / (2 * R); w = math.sqrt(max(0, R * R - (y - c) ** 2)); px.line((c - w, y, c + w, y), fill=(int(176 - 66 * k), int(112 - 50 * k), int(66 - 34 * k), 255))
ink = (34, 24, 20, 255); cream = (248, 232, 200, 255)
def pad(x, y, a, b, turn, grow, col):
    im = Image.new('RGBA', (n, n), (0, 0, 0, 0)); ImageDraw.Draw(im).ellipse(((x - a - grow) * S, (y - b - grow) * S, (x + a + grow) * S, (y + b + grow) * S), fill=col); d.alpha_composite(im.rotate(turn, Image.BICUBIC, center=(x * S, y * S)))
toes = [(38, 57, 7.5, 10.5, 24), (53, 42, 8, 11.5, 8), (75, 42, 8, 11.5, -8), (90, 57, 7.5, 10.5, -24)]; heel = [(64, 72, 15, 13, 0), (53, 82, 11, 9.5, 20), (75, 82, 11, 9.5, -20), (64, 82, 12, 8, 0)]
for grow, col in ((3.6, ink), (0, cream)):
    for p in toes + heel: pad(*p, grow, col)
m = Image.new('L', (n, n), 0); ImageDraw.Draw(m).ellipse((c - R, c - R, c + R, c + R), fill=255); big.paste(d, (0, 0), m); ImageDraw.Draw(big).ellipse((c - R, c - R, c + R, c + R), outline=ink, width=int(1.6 * S)); big.resize((128, 128), Image.LANCZOS).save(ui + '/m_pet.png')
