using System;
using UnityEngine;

namespace RPG
{
    /// Draws the pictures between the pictures. A walk sheet has three steps for each of four directions; from their parts (head, chest, legs or skirt) this makes whole-pixel frames for walking, trotting, running, breathing, blinking, turning and stopping.
    /// Pure arithmetic on pixels, rows counted from the top. Only the sheets of people in view are drawn, once, and kept (see Motion).
    public static class Gait
    {
        public const int W = 32, H = 36, OX = 4, OY = 4, SW = 24, SH = 32;   // one picture; the 24 x 32 original stands on its bottom edge with 4 pixels to spare on the other sides
        public const int Walk = 0, Trot = 1, Run = 2, Rest = 3, Roll = 4, Sets = 5; public static readonly int[] Size = { 8, 8, 8, 20, 8 };
        /// Pictures of the Rest set.
        public const int Stand = 0, Sink = 1, Out = 2, Blink = 3, BlinkOut = 4, Left = 5, Right = 6, Nod = 7, Off = 8, Skid = 9, Land = 10, Crouch = 11, TalkA = 12, TalkB = 13, Reel = 14, HeadNext = 15, HeadLast = 16, Guard = 17, GuardOut = 18, Up = 19;
        // how far a foot reaches in front of the hip, how much of the round it stays on the ground, how high it swings, how high both feet leave the ground, how far the body leans
        static readonly float[] Reach = { 5, 6, 7 }, Down = { .5f, .3f, .25f }, Swing = { 2, 3, 4.5f }; static readonly int[] Lean = { 0, 1, 3 };
        static readonly int[][] Bob = { new[] { -1, -1, 0, 0, -1, -1, 0, 0 }, new[] { -1, -1, 0, 1, -1, -1, 0, 1 }, new[] { -1, -1, 1, 1, -1, -1, 1, 1 } }, Air = { new int[8], new[] { 0, 0, 0, 1, 0, 0, 0, 1 }, new[] { 0, 0, 1, 2, 0, 0, 1, 2 } };
        static readonly int[] Arms = { 0, 0, 1, 2, 2, 2, 1, 0 };
        /// Metres covered by one full round (two steps). While a foot is down it moves back exactly as fast as the ground, so this is what the reach and the time on the ground come to.
        public static float Stride(int set, bool small) => 2 * Reach[set] * (small ? .8f : 1) / Down[set] / 20;

        static readonly string[] Skirts = { "Adult-F", "Amanda", "Bard", "Child-F", "Cultist", "Healer", "Mage", "Mask", "King", "Noble-F", "Old-", "Princess" }, Odd = { "Mushroom", "Seed", "Flower", "Poprigunchik", "Shrump", "GrassSpirit" }, Capes = { "Bard", "King", "Mask", "Mage", "Healer", "Princess", "Noble-F" };
        static bool Any(string n, string[] l) { foreach (var s in l) if (n.StartsWith(s, StringComparison.Ordinal)) return true; return false; }
        public static bool Skirt(string n) => Any(n, Skirts) && !n.StartsWith("Adult-F-001", StringComparison.Ordinal); public static bool Small(string n) => n.StartsWith("Child", StringComparison.Ordinal); public static bool Strange(string n) => Any(n, Odd);

        // ---------------------------------------------------------------- drawing
        [ThreadStatic] static Color32[] src, dst; [ThreadStatic] static int at, wide, row; static readonly Color32 none = new Color32(0, 0, 0, 0);
        static Color32 Src(int r, int c, int x, int y) => x < 0 || x >= SW || y < 0 || y >= SH ? none : src[(r * SH + y) * SW * 3 + c * SW + x];
        static void Put(int x, int y, Color32 p) { x += OX; y += OY; if (p.a > 127 && x >= 0 && x < W && y >= 0 && y < H) dst[at + y * wide + x] = p; }
        static Color32 Dim(Color32 p, float k) => new Color32((byte)(p.r * k), (byte)(p.g * k), (byte)(p.b * k), p.a);
        static int Rnd(float f) => (int)Math.Floor(f + .5f);
        static int Top(int r, int c) { for (int y = 0; y < SH; y++) for (int x = 0; x < SW; x++) if (Src(r, c, x, y).a > 127) return y; return 0; }
        static int Foot(int r, int c) { for (int y = SH - 1; y >= 0; y--) for (int x = 0; x < SW; x++) if (Src(r, c, x, y).a > 127) return y; return SH - 1; }

        struct Look
        {
            public int arms, up, head, lean, nod, headRow, side, hem, air; public bool shut, wide; public float a, b, la, lb; public bool split;
        }
        /// Draws one picture of one direction into a sheet. from: the walk sheet, 72 x 128, first row at the top.
        public static void Draw(Color32[] from, string name, int r, int set, int i, Color32[] to, int offset, int stride)
        {
            src = from; dst = to; at = offset; wide = stride; row = r; for (int y = 0; y < H; y++) Array.Clear(to, offset + y * stride, W);
            if (set == Roll) { Tumble(r, i, Small(name)); return; }
            var k = new Look { arms = 1, headRow = r }; bool side = r == 1 || r == 3; if (set != Rest) Step(ref k, set, i, side, Small(name) ? .8f : 1); else Still(ref k, i, side);
            if (Strange(name)) Blob(k, set, i); else Body(name, k, side, set);
        }
        static void Step(ref Look k, int set, int i, bool side, float small)
        {
            float t = i / 8f; k.arms = set == Run ? i < 1 || i > 5 ? 0 : i < 5 && i > 1 ? 2 : 1 : Arms[i]; k.up = Bob[set][i]; k.head = Bob[set][(i + 7) % 8]; k.lean = Lean[set]; k.air = Air[set][i]; k.split = true; float reach = Reach[set] * small;
            Way(set, t, reach, out k.a, out k.la); Way(set, (t + .5f) % 1, reach, out k.b, out k.lb);   // a is the near leg, b the far one
            k.hem = Rnd((set == Walk ? 1.4f : 1.8f) * (float)Math.Sin((t + .12f) * Math.PI * 2)) - (set == Run ? 2 : set == Trot ? 1 : 0); if (set == Run && k.up - k.head > 1) k.head = k.up - 1; if (k.head - k.up > 1) k.head = k.up + 1;
        }
        /// Where a foot is: straight back while it is down, up and forward again in the air.
        static void Way(int set, float t, float reach, out float x, out float lift)
        {
            float d = Down[set]; if (t < d) { x = reach * (1 - 2 * t / d); lift = 0; return; }
            float u = (t - d) / (1 - d), s = u * u * (3 - 2 * u); x = -reach + 2 * reach * s; lift = Swing[set] * (float)Math.Sin(Math.PI * Math.Pow(u, set == Walk ? 1 : .7));
        }
        static void Still(ref Look k, int i, bool side)
        {
            switch (i)
            {
                case Sink: k.head = -1; break; case Out: k.head = k.up = -1; break; case Blink: k.shut = true; break; case BlinkOut: k.shut = true; k.head = k.up = -1; break;
                case Left: k.side = -1; break; case Right: k.side = 1; break; case Nod: k.head = -1; k.nod = 1; break;
                case Off: k.split = true; k.a = 2; k.b = -2; k.lean = 1; k.up = k.head = -1; k.arms = 2; break;
                case Skid: k.split = true; k.a = 4; k.b = -1; k.lean = -1; k.up = k.head = -1; k.arms = 0; k.hem = 1; break;
                case Land: k.up = k.head = -2; break; case Crouch: k.up = k.head = -4; break;
                case TalkA: k.arms = 0; k.head = k.up = 0; k.nod = 0; break; case TalkB: k.arms = 2; k.head = -1; k.nod = 1; break;
                case Reel: k.split = true; k.a = 3; k.b = -2; k.lean = -2; k.arms = 0; k.shut = true; k.hem = 1; break;
                case HeadNext: k.headRow = (row + 1) % 4; break; case HeadLast: k.headRow = (row + 3) % 4; break;
                case Guard: k.split = true; k.a = 3; k.b = -3; k.up = k.head = -1; k.lean = 1; k.arms = 0; k.wide = true; break; case GuardOut: k.split = k.wide = true; k.a = 3; k.b = -3; k.up = k.head = -2; k.lean = 1; k.arms = 0; break;
                case Up: k.up = k.head = 1; break;
            }
        }

        static void Body(string name, Look k, bool side, int set)
        {
            bool skirt = Skirt(name), small = Small(name); int foot = Foot(row, 1), neck = small ? 18 : 16, waist = small ? 25 : 24, ahead = row == 3 ? -1 : 1, lo = k.air;
            int drop = Top(row, k.arms) - Top(row, 1); if (drop < -2 || drop > 2) drop = 0; int upX(int y) => k.side + (side ? ahead * Rnd(k.lean * Math.Max(0, waist - y) / 14f) : 0);
            int up = k.up + k.air, head = k.head + k.air, hip = waist - up;
            if (side && set != Rest && Any(name, Capes) || side && set >= Trot && skirt) Trail(Any(name, Capes), k, ahead, up, neck, set, drop);
            if (skirt) Hem(k, side, ahead, waist, hip, foot, lo, drop);
            else if (side) { Limb(k.b, k.lb, .66f, waist, hip, foot - lo, foot, ahead); Limb(k.a, k.la, 1, waist, hip, foot - lo, foot, ahead); }
            else Halves(k, waist, hip, foot - lo, foot);
            for (int y = neck; y < waist + (skirt ? 0 : 0); y++) for (int x = 0; x < SW; x++) Put(x + upX(y), y - up, Src(row, k.arms, x, y + drop));
            int hx = upX(6) + (side ? ahead * k.nod : 0), hr = k.headRow, hdrop = hr == row ? drop : 0, hc = hr == row ? k.arms : 1;
            if (head > up) for (int x = 0; x < SW; x++) Put(x + hx, neck - 1 - up, Src(hr, hc, x, neck - 1 + hdrop));   // the neck stretches
            for (int y = 0; y < neck; y++) for (int x = 0; x < SW; x++) Put(x + hx, y - head, Src(hr, hc, x, y + hdrop));
            if (k.shut) Shut(hr, hc, hdrop, hx, head, neck);
        }
        /// A trouser leg seen from the side: the standing leg, its rows pushed along to the foot. A lifted foot makes it shorter and bends the knee forward.
        static void Limb(float reach, float lift, float light, int waist, int hip, int ground, int foot, int ahead)
        {
            int end = ground - Rnd(lift), len = end - hip; if (len < 2) len = 2; int was = foot - waist;
            for (int j = 0; j <= len; j++)
            {
                int back = len - j; float t = Math.Min(1, j / Math.Max(1, len - 1f)); int y = back < 2 ? foot - back : waist + Rnd(j * (was - 2f) / Math.Max(1, len - 2)); if (y > foot) y = foot; int push = Rnd(ahead * (reach * t + lift * .8f * (float)Math.Sin(t * Math.PI)));
                for (int x = 0; x < SW; x++) { var p = Src(row, 1, x, y); if (light < 1) p = Dim(p, light); Put(x + push, hip + j, p); }
            }
        }
        /// Both legs from the front or behind: the one that is further away from the camera stands higher.
        static void Halves(Look k, int waist, int hip, int ground, int foot)
        {
            for (int leg = 0; leg < 2; leg++)
            {
                float reach = leg == 0 ? k.a : k.b, lift = leg == 0 ? k.la : k.lb; bool toward = row == 2; int rise = k.split && !k.wide ? Rnd(lift + (toward ? -reach : reach) * .22f + 1) : 0; if (rise < 0) rise = 0; int end = ground - rise, len = Math.Max(2, end - hip), was = foot - waist; bool left = leg == 0 == (row == 2);
                for (int j = 0; j <= len; j++) { int back = len - j, y = back < 2 ? foot - back : waist + Rnd(j * (was - 2f) / Math.Max(1, len - 2)); for (int x = left ? 0 : SW / 2; x < (left ? SW / 2 : SW); x++) { var p = Src(row, 1, x, y); if (rise > 1 && back < 5) p = Dim(p, .82f); Put(x + (k.wide && j > len / 2 ? left ? -1 : 1 : 0), hip + j, p); } }
            }
        }
        /// Skirts, robes and capes: the drawn step, with the hem a little behind.
        static void Hem(Look k, bool side, int ahead, int waist, int hip, int foot, int air, int drop)
        {
            int end = foot - air, len = Math.Max(2, end - hip), top = waist + drop, was = foot - top; for (int j = 0; j <= len; j++) { float t = j / (float)len; int y = top + Rnd(t * was), push = Rnd(k.hem * t * t) * (side ? ahead : k.hem == 0 ? 0 : 1); if (!side) push = Rnd(Math.Max(-1, Math.Min(1, k.hem)) * t * .8f); for (int x = 0; x < SW; x++) Put(x + push, hip + j, Src(row, k.arms, x, y)); }
        }
        /// Long hair and cloaks stream out behind, a frame late.
        static void Trail(bool cape, Look k, int ahead, int up, int neck, int set, int drop)
        {
            int low = cape ? 24 : neck + 3; for (int y = neck - 5; y < low; y++) for (int n = 1; n <= (set == Run ? 2 : 1); n++) { int edge = ahead > 0 ? 0 : SW - 1; while (edge >= 0 && edge < SW && Src(row, k.arms, edge, y + drop).a < 128) edge += ahead; for (int q = 0; q < 5; q++) { int x = edge + ahead * q; Put(x - ahead * n + ahead * Rnd(k.lean * Math.Max(0, 20 - y) / 14f), y - up - (set == Run ? n / 2 : 0), Src(row, k.arms, x, y + drop)); } }
        }
        /// Closes the eyes: a bright spot two pixels high with a dark lash above it is an eye.
        static void Shut(int r, int c, int drop, int hx, int head, int neck)
        {
            if (r == 0) return; for (int y = neck - 6; y < neck - 2; y++) for (int x = 5; x < 19; x++)
            {
                var p = Src(r, c, x, y + drop); if (Math.Min(p.r, Math.Min(p.g, p.b)) < 190) continue; var above = Src(r, c, x, y - 1 + drop); if (above.r + above.g + above.b > 330 || above.a < 128) continue; var next = Src(r, c, x, y + 1 + drop); var skin = Src(r, c, x, y + 2 + drop); if (Math.Min(next.r, Math.Min(next.g, next.b)) < 150) { skin = next; next = p; } if (r == 2) skin = Src(r, c, x < 12 ? 11 : 12, y + drop); int inward = r == 1 ? 1 : r == 3 ? -1 : x < 12 ? 1 : -1;
                for (int q = 0; q < 2; q++) for (int s = 0; s < 2; s++) Put(x + hx + inward * s, y + q - head, q == 1 ? Dim(skin, .4f) : skin); Put(x + hx, y - 1 - head, skin); Put(x + hx + inward, y - 1 - head, skin);
            }
        }
        /// Rolled up like a ball, turned an eighth of the way round for each picture. Towards the camera and away from it the head goes under and comes up again.
        static void Tumble(int r, int i, bool small)
        {
            int neck = small ? 18 : 16, top = Top(r, 1), foot = Foot(r, 1), waist = small ? 25 : 24; bool side = r == 1 || r == 3; const int body = 8; int tall = neck - top + body, view = side || i < 2 || i > 6 ? r : (r + 2) % 4; float mid = tall / 2f, cy = H - 1 - (side ? Math.Max(mid, 9) : mid);
            float turn = side ? (r == 1 ? 1 : -1) * i * (float)Math.PI / 4 : i > 2 && i < 6 ? (float)Math.PI : 0, cos = (float)Math.Cos(turn), sin = (float)Math.Sin(turn); if (!side && (i == 2 || i == 6)) { view = 0; tall = neck - top + 3; mid = tall / 2f; cy = H - 1 - mid; }
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                float dx = x - 15.5f, dy = y - cy, ax = dx * cos + dy * sin, ay = -dx * sin + dy * cos; int j = Rnd(ay + mid), sx = Rnd(ax + 11.5f), sy = j < 0 || j >= tall ? -1 : j < neck - top ? top + j : j < neck - top + 5 ? neck + Rnd((j - neck + top) * (waist - neck) / 5f) : foot - (neck - top + body - 1 - j); if (sy < 0) continue; var p = Src(view, 1, sx, sy); if (p.a > 127) dst[at + y * wide + x] = p;
            }
        }
        /// Mushrooms, seeds and the like have no legs to speak of: they stretch and squat.
        static void Blob(Look k, int set, int i)
        {
            int c = k.arms, foot = Foot(row, c), top = Top(row, c), tall = foot - top + 1, grow = set == Rest ? k.up : Bob[Trot][i], len = Math.Max(3, tall + grow); if (len > foot + OY) len = foot + OY; for (int j = 0; j < len; j++) { int y = foot - j * (tall - 1) / Math.Max(1, len - 1); for (int x = 0; x < SW; x++) Put(x, foot - j - k.air, Src(row, c, x, y)); }
        }
    }
}
