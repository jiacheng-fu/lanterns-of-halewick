using RPG; using UnityEngine;

/// What tells you who lives in a room: the things on the mantel, the work on the table, the lamp they read by. Everything here is small and used by one or two rooms only.
public static partial class WorldBuilder
{
    static Material Compass => Rich("compass", (x, y) => { float u = x - 31.5f, v = y - 31.5f, r = Mathf.Sqrt(u * u + v * v), a = Mathf.Repeat(Mathf.Atan2(v, u) * 4 / Mathf.PI, 1), q = Mathf.Repeat(Mathf.Atan2(v, u) / (Mathf.PI / 2), 1); var sea = C(.16f, .25f, .36f); var c = sea; if (r > 27 && r < 29 || r > 22 && r < 23) c = C(.74f, .6f, .34f); else if (r < 21 * (1 - 1.7f * Mathf.Min(q, 1 - q)) + 1) c = q < .5f ? C(.86f, .78f, .6f) : C(.6f, .2f, .16f); else if (r < 15 * (1 - 1.5f * Mathf.Abs(q - .5f) * 2) && Mathf.Abs(q - .5f) < .3f) c = q < .5f ? C(.42f, .56f, .62f) : C(.3f, .42f, .5f); return Mul(c, .86f + .18f * H(x / 2, y, 240)); });
    static readonly Color Oil = new Color(1, .7f, .4f);

    // ---------------------------------------------------------------- small things
    /// A little ship. With a string it hangs from the ceiling, as sailors hang them in thanks.
    static void Model(float x, float y, float z, float s, Material hull, Material sail, bool hung = false)
    {
        R.Prism(hull, new Vector3(x, y + .1f * s, z), new Vector3(x + .42f * s, y + .16f * s, z), .13f * s, .015f, 6); R.Prism(hull, new Vector3(x, y + .1f * s, z), new Vector3(x - .3f * s, y + .13f * s, z), .13f * s, .08f * s, 6); R.Box(Pale, x + .02f * s, y + .19f * s, z, .56f * s, .03f * s, .17f * s);
        foreach (var (o, h) in new[] { (-.13f, .5f), (.13f, .62f) }) { R.Box(Dark, x + o * s, y + .2f * s, z, .022f * s, h * s, .022f * s); R.Box(sail, x + (o + .02f) * s, y + .3f * s, z - .02f * s, .2f * s, h * .3f * s, .02f * s); R.Box(sail, x + (o + .02f) * s, y + (.32f + h * .32f) * s, z - .02f * s, .15f * s, h * .24f * s, .02f * s); } R.Box(Red, x + .2f * s, y + .8f * s, z, .12f * s, .05f * s, .012f);
        if (hung) foreach (float o in new[] { -.24f, .28f }) R.Box(Straw, x + o * s, y + .2f * s, z, .014f, 4 - y, .014f); else R.Box(Dark, x, y - .03f, z, .3f * s, .05f, .16f * s);
    }
    static void Clock(float x, float y, float z) { R.Box(Panel, x, y, z, .3f, .42f, .16f); R.Box(Pale, x, y + .42f, z, .36f, .05f, .2f); R.Prism(Linen, new Vector3(x, y + .27f, z - .08f), new Vector3(x, y + .27f, z - .1f), .11f, .11f, 10); R.Box(Coal, x, y + .27f, z - .11f, .02f, .08f, .01f); R.Box(Coal, x + .03f, y + .265f, z - .11f, .07f, .018f, .01f); }
    static void Shell(float x, float y, float z, float s = 1) { R.Prism(Linen, new Vector3(x, y, z), new Vector3(x + .04f * s, y + .16f * s, z), .1f * s, .02f, 7); R.Prism(Clay, new Vector3(x + .02f, y, z - .03f), new Vector3(x + .02f, y + .05f, z - .03f), .08f * s, .06f * s, 7); }
    /// A shelf that holds one kind of thing: 0 cheeses, 1 helmets, 2 rolled charts, 3 jars of tea, all alike, 4 folded cloth, 5 net floats and shells.
    static void ShelfOf(int kind, float x, float z, float w, int seed)
    {
        R.Box(Panel, x, 0, z, w, .75f, .5f); R.Box(Dark, x, .75f, z + .18f, w, 1.75f, .1f); foreach (int s in new[] { -1, 1 }) R.Box(Dark, x + s * (w / 2 - .04f), .75f, z, .09f, 1.75f, .46f); R.Box(Dark, x, 2.46f, z - .04f, w + .16f, .13f, .6f); R.Box(Pale, x, .75f, z - .03f, w + .08f, .06f, .54f); R.Solid(x, 0, z, w, 2.4f, .5f);
        for (int i = 0; i < 4; i++)
        {
            float y = i == 3 ? 2.59f : .81f + i * .56f, step = kind == 3 ? .17f : kind == 5 ? .26f : kind == 4 ? .42f : .37f; if (i > 0 && i < 3) R.Box(Pale, x, y - .05f, z, w - .1f, .05f, .42f); int n = Mathf.FloorToInt((w - .16f) / step);
            for (int k = 0; k < n; k++)
            {
                int q = seed * 13 + i * 7 + k; float px = x + (k - (n - 1) / 2f) * step, e = H(q, i, 241), pz = z - .05f; if (e < (i == 3 ? .45f : .1f)) continue;
                if (kind == 0) { var c = e > .7f ? Red : e > .45f ? GoldM : Straw; if (e > .8f) { R.Prism(c, new Vector3(px, y + .17f, pz + .06f), new Vector3(px, y + .17f, pz - .08f), .17f, .17f, 12); R.Prism(Linen, new Vector3(px, y + .17f, pz - .08f), new Vector3(px, y + .17f, pz - .09f), .1f, .1f, 10); } else { R.Prism(c, new Vector3(px, y, pz), new Vector3(px, y + .13f, pz), .17f, .17f, 12); if (e < .5f) R.Prism(c, new Vector3(px, y + .14f, pz), new Vector3(px, y + .25f, pz), .15f, .15f, 12); } }
                else if (kind == 1) { var c = e > .6f ? Iron : e > .35f ? Copper : GoldM; R.Prism(c, new Vector3(px, y, pz), new Vector3(px, y + .17f, pz), .15f, .14f, 9); R.Prism(c, new Vector3(px, y + .17f, pz), new Vector3(px, y + .27f, pz), .14f, .04f, 9); R.Box(Coal, px, y + .09f, pz - .14f, .19f, .045f, .03f); R.Box(c, px, y + .02f, pz - .15f, .03f, .14f, .03f); if (e > .5f) R.Box(e > .75f ? Red : Blue, px, y + .2f, pz + .02f, .045f, .16f, .3f); }
                else if (kind == 2) for (int j = 0; j < 3; j++) R.Prism(Chart, new Vector3(px + (j % 2 - .5f) * .13f + (j == 2 ? .07f : 0), y + .06f + j / 2 * .11f, pz + .14f), new Vector3(px + (j % 2 - .5f) * .13f + (j == 2 ? .07f : 0), y + .06f + j / 2 * .11f, pz - .16f), .06f, .06f, 7, Linen);
                else if (kind == 3) { R.Prism(Green, new Vector3(px, y, pz), new Vector3(px, y + .17f, pz), .065f, .07f, 7); R.Prism(Straw, new Vector3(px, y + .17f, pz), new Vector3(px, y + .22f, pz), .06f, .05f, 7); R.Box(Linen, px, y + .05f, pz - .07f, .07f, .06f, .012f); }
                else if (kind == 4) for (int j = 0; j < 2 + (int)(e * 2.9f); j++) R.Box(new[] { Red, Linen, Blue, Green, Sacking, QuiltPlum }[(int)(H(q, j, 242) * 5.99f)], px, y + j * .08f, pz, .34f - j % 2 * .02f, .075f, .3f);
                else if (e > .55f) { R.Prism(Vial((int)(e * 40) % 2 == 0 ? 3 : 1), new Vector3(px, y, pz), new Vector3(px, y + .11f, pz), .05f, .11f, 8); R.Prism(Vial((int)(e * 40) % 2 == 0 ? 3 : 1), new Vector3(px, y + .11f, pz), new Vector3(px, y + .21f, pz), .11f, .04f, 8); } else Shell(px, y, pz, 1.1f);
            }
        }
    }
    static void Web(float x, float y, float s)
    {   // in the corner of the back wall
        float z = rd / 2 - .12f; Vector3 P(int i, float r) { float a = Mathf.Lerp(0, 90, i / 5f) * Mathf.Deg2Rad; return new Vector3(x + s * Mathf.Sin(a) * r, y - Mathf.Cos(a) * r, z - .3f * r); } for (int i = 0; i < 6; i++) R.Prism(Linen, P(i, 0), P(i, 1.1f + .2f * H(i, 3, 243)), .007f, .007f, 3); foreach (float r in new[] { .3f, .55f, .8f, 1 }) for (int i = 0; i < 5; i++) R.Prism(Linen, P(i, r), P(i + 1, r), .005f, .005f, 3);
    }

    // ---------------------------------------------------------------- the rooms
    /// The Gull herself, stuffed, in a hat. Nobody dares to move her.
    static void GullThings()
    {
        const float x = -5, z = 1.15f, y = 1.01f; R.Box(Dark, x, y, z, .42f, .07f, .28f); foreach (float o in new[] { -.05f, .06f }) R.Box(Copper, x + o, y + .07f, z, .025f, .13f, .025f); R.Prism(Linen, new Vector3(x - .2f, y + .27f, z), new Vector3(x + .12f, y + .34f, z), .06f, .13f, 7); R.Prism(Linen, new Vector3(x + .12f, y + .34f, z), new Vector3(x + .2f, y + .52f, z), .12f, .08f, 7); R.Prism(Iron, new Vector3(x - .34f, y + .27f, z - .08f), new Vector3(x + .08f, y + .37f, z - .09f), .02f, .08f, 5); R.Prism(GoldM, new Vector3(x + .26f, y + .5f, z), new Vector3(x + .42f, y + .47f, z), .035f, .01f, 5); R.Box(Coal, x + .25f, y + .52f, z - .07f, .03f, .03f, .02f); R.Box(Blue, x + .19f, y + .58f, z, .24f, .025f, .22f); R.Box(Blue, x + .18f, y + .6f, z, .15f, .1f, .14f);
        Model(-3.75f, 2.02f, 4, .95f, Red, Linen); Clock(-2.95f, 1.99f, 4); Shell(-4.35f, 1.99f, 3.95f); Shell(-4.55f, 1.99f, 3.85f, .7f); R.Box(Dark, 3, 2.05f, -1.68f, .1f, .08f, .3f); R.Prism(GoldM, new Vector3(3, 1.72f, -1.78f), new Vector3(3, 2, -1.78f), .17f, .07f, 9); R.Box(Straw, 3, 1.4f, -1.78f, .03f, .34f, .03f);   // the bell for last orders
        for (int i = 0; i < 6; i++) { R.Box(GoldM, 2.9f, 1.55f + i / 3 * .34f, -.6f + i % 3 * .3f, .03f, .05f, .05f); R.Box(i == 4 ? Copper : GoldM, 2.88f, 1.36f + i / 3 * .34f, -.6f + i % 3 * .3f, .03f, .19f, .06f); }
    }
    static void ForgeThings()
    {
        Lantern(1, 2.45f, -1.2f, Oil, "oil", 1.25f, 1.6f, 9, true); const float bx = -5.35f, bz = 2.55f; R.Box(Dark, bx, 0, bz, .16f, .6f, .9f); R.Box(Pale, bx, .56f, bz, .82f, .08f, 1.25f); for (int i = 0; i < 5; i++) R.Box(i % 2 == 0 ? Fur : Dark, bx, .64f + i * .09f, bz + .04f * i, .74f - (i % 2) * .12f, .09f, 1.15f - .1f * i); R.Box(Pale, bx, 1.09f, bz + .16f, .82f, .08f, .95f); R.Prism(Pale, new Vector3(bx, 1.17f, bz + .1f), new Vector3(bx, 1.5f, bz - 1.15f), .035f, .03f, 5); R.Prism(Iron, new Vector3(bx + .3f, .78f, bz + .3f), new Vector3(bx + .75f, .95f, bz + .35f), .1f, .06f, 6); R.Solid(bx, 0, bz, .85f, 1.2f, 1.3f);
        foreach (float x in new[] { -4.2f, -3.4f, -2.6f }) for (int i = 0; i < 7; i++) { float a = Mathf.Lerp(-40, 220, i / 6f) * Mathf.Deg2Rad; R.Box(i % 6 == 0 ? Iron : GoldM, x + Mathf.Cos(a) * .17f, 2.58f - Mathf.Sin(a) * .19f, 2.72f, .085f, .085f, .05f); }
        R.Box(Dark, -.75f, 2.35f, rd / 2 - .06f, 1.5f, .1f, .08f); for (int i = 0; i < 5; i++) { float x = -1.35f + i * .3f, l = .5f + .22f * H(i, 1, 244), z = rd / 2 - .16f; R.Box(i % 2 == 0 ? Iron : Pale, x, 2.38f - l, z, .04f, l, .04f); if (i % 2 == 0) R.Box(Iron, x + .07f, 2.38f - l, z, .04f, l, .04f); else R.Box(Iron, x, 2.3f - l, z, .24f, .12f, .12f); }
        {   // the grindstone
            const float x = 4.85f, z = -.35f; foreach (int s in new[] { -1, 1 }) foreach (int k in new[] { -1, 1 }) R.Prism(Dark, new Vector3(x + s * .3f, 0, z + k * .4f), new Vector3(x + s * .2f, .72f, z + k * .1f), .05f, .05f, 5); foreach (int s in new[] { -1, 1 }) R.Box(Pale, x + s * .22f, .68f, z, .08f, .08f, .9f); R.Prism(FieldStone, new Vector3(x - .1f, .74f, z), new Vector3(x + .1f, .74f, z), .42f, .42f, 14); R.Prism(Iron, new Vector3(x - .3f, .74f, z), new Vector3(x + .42f, .74f, z), .035f, .035f, 6); R.Box(Iron, x + .42f, .5f, z, .04f, .26f, .05f); R.Solid(x, 0, z, .8f, 1.1f, .9f);
        }
    }
    static void Quench(float x, float z)
    {   // a cask sawn in half along its length
        R.Prism(Staves, new Vector3(x - .75f, .36f, z), new Vector3(x + .75f, .36f, z), .38f, .38f, 10); foreach (float k in new[] { -.6f, 0, .6f }) R.Prism(Iron, new Vector3(x + k - .04f, .36f, z), new Vector3(x + k + .04f, .36f, z), .4f, .4f, 10); R.Box(Dark, x, .56f, z, 1.56f, .1f, .78f); R.Box(Pool, x, .62f, z, 1.36f, .06f, .58f); foreach (float k in new[] { -.55f, .55f }) R.Box(Dark, x + k, 0, z, .14f, .2f, .8f); R.Prism(Iron, new Vector3(x + .3f, .5f, z + .1f), new Vector3(x + .72f, 1.05f, z - .16f), .025f, .025f, 5); R.Solid(x, 0, z, 1.5f, .7f, .8f);
    }
    static void ArmourerBench(float x, float z)
    {
        foreach (int s in new[] { -1, 1 }) foreach (int k in new[] { -1, 1 }) R.Box(Dark, x + s * .78f, 0, z + k * .32f, .12f, .72f, .12f); R.Box(Pale, x, .72f, z, 1.85f, .1f, .92f); R.Box(Dark, x, .2f, z, 1.6f, .07f, .7f); R.Solid(x, 0, z, 1.8f, .85f, .9f); const float y = .82f; R.Box(Fur, x + .45f, y, z - .1f, .7f, .02f, .55f, false, 9); R.Box(Fur, x + .5f, y + .02f, z - .1f, .4f, .02f, .66f, false, -12); R.Box(Iron, x + .4f, y + .04f, z - .1f, .04f, .02f, .4f, false, 40);
        R.Prism(Dark, new Vector3(x - .5f, y, z + .05f), new Vector3(x - .5f, y + .2f, z + .05f), .09f, .07f, 7); R.Prism(Copper, new Vector3(x - .5f, y + .2f, z + .05f), new Vector3(x - .5f, y + .42f, z + .05f), .17f, .16f, 9); R.Prism(Copper, new Vector3(x - .5f, y + .42f, z + .05f), new Vector3(x - .5f, y + .55f, z + .05f), .16f, .04f, 9); R.Box(Coal, x - .5f, y + .3f, z - .11f, .22f, .05f, .03f); R.Box(Red, x - .5f, y + .47f, z + .07f, .05f, .2f, .34f); R.Box(Pale, x - .15f, y, z - .25f, .05f, .05f, .3f, false, 60); R.Box(Iron, x - .27f, y, z - .32f, .12f, .09f, .1f, false, 60); Candle(x + .8f, y, z + .3f); Candle(x - .82f, y, z + .3f); R.Lamp(x, 1.5f, z, new Color(1, .64f, .3f), 4.4f, 1.2f);
        for (int i = 0; i < 3; i++) R.Prism(i == 1 ? Red : i == 2 ? Fur : Blue, new Vector3(x - .6f + i * .25f, .34f, z + .3f), new Vector3(x - .6f + i * .25f, .34f, z - .3f), .11f, .11f, 8, Straw); Stool(x - .1f, z + .85f);
    }
    static void VotiveShips() { Model(-3, 2.35f, .5f, 1.35f, Blue, Linen, true); Model(3.1f, 2.5f, -1.2f, 1.2f, Red, Linen, true); Model(-2.8f, 2.55f, -3.6f, 1.05f, Green, Linen, true); foreach (int s in new[] { -1, 1 }) Lantern(s * 1.55f, 2.5f, -1.4f, Oil, "oil", 1.1f, s < 0 ? 1.4f : 0, 9); }
    static void GuildThings()
    {
        Hide(2.5f, -1.5f, 2.3f, 6); Hide(-2.5f, -.5f, 2.2f, -8, Sacking); float z = rd / 2 - .5f;   // what they brought home: claws in a row, a skull with horns, and one boot
        for (int i = 0; i < 6; i++) R.Prism(Linen, new Vector3(-.15f + i * .3f, 1.99f, z - .25f), new Vector3(-.05f + i * .3f, 2.2f + .06f * (i % 3), z - .32f), .05f, .008f, 5); R.Prism(Linen, new Vector3(.6f, 2.95f, z - .25f), new Vector3(.6f, 2.55f, z - .5f), .2f, .1f, 7); R.Box(Coal, .5f, 2.76f, z - .46f, .09f, .08f, .04f); R.Box(Coal, .7f, 2.76f, z - .46f, .09f, .08f, .04f); foreach (int s in new[] { -1, 1 }) { R.Prism(Linen, new Vector3(.6f + s * .15f, 2.95f, z - .28f), new Vector3(.6f + s * .55f, 3.05f, z - .35f), .07f, .05f, 6); R.Prism(Linen, new Vector3(.6f + s * .55f, 3.05f, z - .35f), new Vector3(.6f + s * .7f, 3.36f, z - .4f), .05f, .008f, 6); }
        foreach (int s in new[] { -1, 1 }) R.Prism(Pale, new Vector3(6.1f, 0, .9f + s * .6f), new Vector3(6.35f, 2, .9f + s * .5f), .05f, .05f, 5); foreach (float y in new[] { .3f, 1.85f }) R.Box(Pale, 6.18f + y * .1f, y, .9f, .07f, .07f, 1.2f); R.Box(Fur, 6.24f, .5f, .9f, .05f, 1.25f, .85f); R.Box(Fur, 6.24f, .75f, .9f, .055f, .7f, 1.05f);
    }
    static void BramThings()
    {
        Lantern(.2f, 2.4f, -.4f, Oil, "oil", 1.15f, 1.7f, 9, true); Model(2.1f, 2.63f, 3.4f, 1.05f, Blue, Linen); R.Prism(Dark, new Vector3(-4.3f, 3.15f, 1.2f), new Vector3(4.3f, 3.15f, 1.2f), .04f, .04f, 5);   // the net is up for the winter
        for (int i = 0; i < 25; i++) { float x = -4.2f + i * .35f, a = .22f + .26f * Mathf.Abs(Mathf.Sin(i * .52f)); R.Box(Straw, x, 3.15f - a, 1.2f, .018f, a, .018f); R.Prism(Straw, new Vector3(x, 3.15f - a, 1.2f), new Vector3(x + .35f, 3.15f - .22f - .26f * Mathf.Abs(Mathf.Sin((i + 1) * .52f)), 1.2f), .012f, .012f, 3); R.Prism(Straw, new Vector3(x, 3.15f - a * .5f, 1.2f), new Vector3(x + .35f, 3.15f - .11f - .13f * Mathf.Abs(Mathf.Sin((i + 1) * .52f)), 1.2f), .01f, .01f, 3); if (i % 6 == 3) R.Prism(i % 4 == 1 ? Red : Linen, new Vector3(x, 3.08f - a, 1.2f), new Vector3(x, 3.24f - a, 1.2f), .08f, .08f, 7); }
        R.Box(Dark, -1.2f, 2.2f, rd / 2 - .06f, .8f, .08f, .06f); foreach (var (x, m) in new[] { (-1.4f, GoldM), (-1, Blue) }) { R.Box(m, x, 1.35f, rd / 2 - .14f, .3f, .8f, .1f); R.Box(m, x - .19f, 1.6f, rd / 2 - .13f, .1f, .5f, .09f); R.Box(m, x + .19f, 1.6f, rd / 2 - .13f, .1f, .5f, .09f); }   // two oilskins: one of them has not been worn for years
    }
    static void KidsThings()
    {
        var (a, b, c) = (new Color(1, .62f, .5f), new Color(.6f, .84f, 1), new Color(1, .84f, .46f)); Lantern(-1.1f, 2.65f, -.5f, a, "pinkpaper", 1.5f); Lantern(0, 2.45f, -.5f, c, "goldpaper", 1.7f, 1.7f, 9, true); Lantern(1.1f, 2.65f, -.5f, b, "bluepaper", 1.5f); float z = rd / 2 - .8f; Model(1.75f, 2.02f, z, .8f, Green, Linen); Clock(2.4f, 1.99f, z + .05f); R.Box(Red, 2.85f, 1.99f, z, .13f, .13f, .13f, false, 20); R.Box(Blue, 3, 1.99f, z, .13f, .13f, .13f, false, -14); R.Box(GoldM, 2.92f, 2.12f, z, .13f, .13f, .13f, false, 30);
        {   // the castle: a quilt over two chairs, no grown-ups
            const float x = -3.25f, k = -2.75f; for (int i = 0; i < 11; i++) { float w = 1.5f * (1 - i / 11.5f); R.Box(i % 4 == 3 ? QuiltBlue : QuiltRed, x, .08f + i * .1f, k, w, .105f, 1.05f - .012f * i); } R.Box(Lit("fort", new Color(1, .7f, .36f), 1.1f), x, .02f, k - .5f, .5f, .5f, .1f); R.Box(Lit("fort", new Color(1, .7f, .36f), 1.1f), x, .5f, k - .48f, .28f, .2f, .1f); foreach (int s in new[] { -1, 1 }) R.Box(Dark, x + s * .05f, 0, k + s * .5f, .06f, 1.35f, .06f); R.Box(GoldM, x + .16f, 1.2f, k - .5f, .26f, .16f, .02f); R.Box(Linen, x - .3f, .02f, k - .62f, .36f, .1f, .26f, false, 12); R.Solid(x, 0, k, 1.5f, 1.1f, 1.05f);
        }
        for (int i = 0; i < 7; i++) { float x = 1.75f + i * .42f, q = -2.75f; int two = i % 3 == 2 ? 2 : 1; for (int j = 0; j < two; j++) { float o = two == 2 ? (j - .5f) * .42f : 0; foreach (int s in new[] { -1, 1 }) { R.Box(Linen, x, .002f, q + o + s * .19f, .4f, .008f, .022f); R.Box(Linen, x + s * .19f, .002f, q + o, .022f, .008f, .4f); } } if (i == 4) break; }   // chalk
        for (int i = 0; i < 6; i++) R.Box(i % 2 == 0 ? Red : Blue, .32f, .8f + i * .13f + .02f * H(i, 2, 245), rd / 2 - .13f, .16f, .025f, .03f);   // how tall they were
    }
    static void OdoThings()
    {
        Lantern(.4f, 2.45f, -.7f, Oil, "oil", 1.2f, 1.9f, 9.5f, true); Lantern(-4.2f, 2.6f, 1.4f, Oil, "oil", 1); float z = rd / 2 - .8f; Clock(-2.6f, 1.99f, z); foreach (var (x, s) in new[] { (-3.3f, 1.2f), (-3.05f, .9f), (-2.05f, 1), (-1.85f, 1.3f) }) Jug(x, 1.99f, z, s);
        {   // the churn, and pans of cream standing on a bench
            const float x = 1.15f, k = 3.35f; R.Prism(Staves, new Vector3(x, 0, k), new Vector3(x, .95f, k), .3f, .2f, 10, Lid); foreach (float h in new[] { .1f, .45f, .8f }) R.Prism(Iron, new Vector3(x, h, k), new Vector3(x, h + .05f, k), .31f - h * .1f, .31f - h * .1f, 10); R.Prism(Pale, new Vector3(x, .95f, k), new Vector3(x, 1.65f, k), .03f, .03f, 6); R.Solid(x, 0, k, .6f, 1, .6f);
        }
    }
    static void KeeperThings()
    {
        Lantern(.4f, 2.45f, -.6f, Oil, "oil", 1.25f, 1.9f, 9.5f, true); R.Prism(Chart, new Vector3(-.95f, .87f, -.45f), new Vector3(-.4f, .87f, -.4f), .05f, .05f, 7); Model(-.05f, .84f, -.55f, .6f, Blue, Linen);
        {   // the old lens, taken down when the new one came. He polishes it still
            const float x = 1.75f, z = 3.5f; var glass = Lit("lens", C(.6f, .86f, .84f), .55f); R.Prism(Dark, new Vector3(x, 0, z), new Vector3(x, .4f, z), .5f, .44f, 8); R.Prism(GoldM, new Vector3(x, .4f, z), new Vector3(x, .48f, z), .5f, .5f, 12); var r = new[] { .3f, .38f, .43f, .45f, .43f, .38f, .3f, .2f }; for (int i = 0; i < 7; i++) { float y = .48f + i * .17f; R.Prism(glass, new Vector3(x, y, z), new Vector3(x, y + .14f, z), r[i], r[i + 1], 12); R.Prism(GoldM, new Vector3(x, y + .14f, z), new Vector3(x, y + .17f, z), r[i + 1] + .02f, r[i + 1] + .02f, 12); } R.Prism(GoldM, new Vector3(x, 1.67f, z), new Vector3(x, 1.85f, z), .22f, .05f, 9); R.Solid(x, 0, z, 1, 1.7f, 1);
        }
    }
    static void YorunThings()
    {
        Lantern(.2f, 2.4f, -.8f, new Color(1, .62f, .32f), "ember", 1.2f, 1.5f, 9, true); R.Prism(Coal, new Vector3(0, .52f, 2.85f), new Vector3(0, .84f, 2.85f), .22f, .28f, 9, Crust); R.Box(Iron, 0, .84f, 2.85f, .03f, .5f, .03f); float z = rd / 2 - .8f; Clock(.75f, 1.99f, z); foreach (var (x, s) in new[] { (-.8f, .3f), (-.45f, .22f), (-.15f, .26f) }) { R.Prism(Pale, new Vector3(x, 1.99f, z), new Vector3(x, 1.99f + s, z), .08f, .06f, 6); R.Prism(Pale, new Vector3(x, 1.99f + s, z), new Vector3(x, 2.1f + s, z - .03f), .07f, .03f, 6); }   // bears he carves when the snow is up to the sill
        Hide(-2.4f, -2.6f, .9f, 20, Sacking); foreach (int s in new[] { -1, 1 }) { R.Prism(Pale, new Vector3(-3 + s * .13f, 1.5f, rd / 2 - .12f), new Vector3(-3 + s * .13f, 2.3f, rd / 2 - .12f), .12f, .16f, 9); }
    }
    /// Nobody has lived here since the Marrow went down. The fire is cold, the table is under a sheet, and part of the roof is on the floor.
    static void IsleThings()
    {
        {
            const float x = 2.2f; float z = rd / 2 - .5f; var m = WallSlate; foreach (int s in new[] { -1, 1 }) R.Box(m, x + s * .98f, 0, z, .55f, 1.5f, 1); R.Box(m, x, 1.36f, z, 2.5f, .52f, 1); R.Box(m, x, 1.9f, z + .12f, 1.6f, 2, .7f); R.Box(FieldStone, x, 0, z - .35f, 2.8f, .12f, 1.7f); R.Box(Coal, x, .1f, z + .4f, 1.5f, 1.4f, .1f); R.Box(Dark, x, 1.86f, z - .14f, 2.9f, .13f, 1.24f); R.Prism(Coal, new Vector3(x - .1f, .12f, z), new Vector3(x - .1f, .26f, z), .5f, .12f, 8); R.Prism(Staves, new Vector3(x - .3f, .2f, z - .5f), new Vector3(x + .35f, .26f, z - .2f), .07f, .07f, 6, Coal); R.Solid(x, 0, z, 2.6f, 2, 1.3f); R.Box(Linen, x - .7f, 1.99f, z - .35f, .3f, .05f, .22f, false, 9); Bottle(x + .5f, 1.99f, z - .3f, 3, 1.5f); R.Prism(Linen, new Vector3(x + .9f, 1.99f, z - .3f), new Vector3(x + .9f, 2.03f, z - .3f), .07f, .05f, 7);
        }
        {   // the table, still laid for one, and the chair where it fell
            const float x = 1.2f, z = -.7f; R.Box(Linen, x, .12f, z, 1.3f, .66f, .95f); R.Box(Linen, x, .76f, z, 1.36f, .04f, 1); foreach (float k in new[] { -.55f, -.2f, .2f, .5f }) R.Box(Linen, x + k, .02f, z - .47f, .22f, .5f, .05f); R.Solid(x, 0, z, 1.3f, .8f, 1); R.Prism(Copper, new Vector3(x - .3f, .8f, z - .1f), new Vector3(x - .3f, .9f, z - .1f), .1f, .14f, 8, Coal); Candle(x + .25f, .8f, z); R.Lamp(x + .25f, 1.35f, z, new Color(1, .66f, .36f), 5, 1.7f, true); R.Box(Dark, 2.55f, .1f, -1.5f, .5f, .06f, .5f, false, 24); R.Box(Dark, 2.35f, .02f, -1.6f, .07f, .5f, .5f, false, 24); foreach (int s in new[] { -1, 1 }) R.Prism(Dark, new Vector3(2.6f, .16f, -1.5f + s * .2f), new Vector3(3, .3f, -1.35f + s * .2f), .03f, .03f, 4);
        }
        for (int i = 0; i < 11; i++) { float a = i * 2.4f, q = .12f * i; R.Box(i % 3 == 0 ? Dark : FieldStone, -2.3f + Mathf.Cos(a) * q, 0, -1.5f + Mathf.Sin(a) * q * .7f, .2f + .22f * H(i, 1, 246), .08f + .13f * H(i, 2, 246), .2f + .14f * H(i, 3, 246), false, i * 31); } R.Prism(Dark, new Vector3(-3.4f, .1f, -1.9f), new Vector3(-1.5f, .3f, -1.1f), .09f, .08f, 5); R.Solid(-2.3f, 0, -1.5f, 1.3f, .35f, .9f);
        var cold = new Color(.58f, .76f, 1); foreach (var (o, w) in new[] { (0f, .75f), (.35f, .4f) }) { var b = cold * .17f; b.a = 1; Sheet(0, new Vector3(-1.5f - w + o, 4.6f, .7f), new Vector3(-2.3f - w * 1.3f + o, .03f, -1.4f), new Vector3(-2.3f + w * 1.3f + o, .03f, -1.4f), new Vector3(-1.5f + w + o, 4.6f, .7f), b, b, b, b); } Daylamp(-2.2f, 1.6f, -1.2f, cold, 6.5f, 2.2f); Dust(-2, 1.8f, -.6f, new Vector3(1.6f, 2, 1.4f)); Web(-rw / 2 + .1f, 3.7f, 1); Web(rw / 2 - .1f, 3.7f, -1); Web(-1.5f, 3.6f, 1);
    }
    /// Gran's lamp, Gran's wool, and what the sea has given her.
    static void HanneThings()
    {
        Lantern(-.6f, 2.4f, -.7f, Oil, "oil", 1.25f, 1.8f, 9, true); float z = rd / 2 - .8f; Clock(-1.3f, 1.99f, z); Shell(-2, 1.99f, z, 1.2f); Shell(-1.75f, 1.99f, z - .05f, .8f); Model(-.6f, 2.02f, z, .75f, Red, Linen); R.Prism(Copper, new Vector3(-1.3f, .5f, rd / 2 - .9f), new Vector3(-1.3f, .84f, rd / 2 - .9f), .24f, .3f, 10, Roast); R.Box(Iron, -1.3f, .84f, rd / 2 - .9f, .03f, .5f, .03f);
        for (int i = 0; i < 6; i++) { float x = .65f + i * .19f, l = .3f + .3f * H(i, 1, 247); R.Box(Straw, x, 3.1f - l, rd / 2 - .4f, .012f, l, .012f); R.Prism(Vial(i % 4), new Vector3(x, 3 - l, rd / 2 - .4f), new Vector3(x, 3.12f - l, rd / 2 - .4f), .03f, .055f, 5); }   // sea glass on strings
        {   // her chair, on rockers, with the shawl on it, and the basket
            const float x = 1.55f, k = 1.55f; foreach (int s in new[] { -1, 1 }) { R.Prism(Dark, new Vector3(x + s * .27f, .1f, k - .5f), new Vector3(x + s * .27f, .04f, k), .035f, .035f, 5); R.Prism(Dark, new Vector3(x + s * .27f, .04f, k), new Vector3(x + s * .27f, .12f, k + .5f), .035f, .035f, 5); R.Box(Dark, x + s * .27f, .06f, k - .22f, .06f, .62f, .06f); R.Box(Dark, x + s * .27f, .06f, k + .24f, .06f, 1.2f, .06f); R.Box(Pale, x + s * .29f, .66f, k, .09f, .05f, .56f); } R.Box(QuiltPlum, x, .4f, k, .52f, .1f, .5f); R.Box(Pale, x, .5f, k + .25f, .5f, .7f, .05f); R.Box(QuiltRed, x, .74f, k + .22f, .56f, .5f, .09f); R.Solid(x, 0, k, .7f, 1.2f, .8f); R.Prism(Straw, new Vector3(x + .7f, 0, k - .2f), new Vector3(x + .7f, .24f, k - .2f), .17f, .23f, 9); foreach (var (o, p, m) in new[] { (-.07f, 0f, Red), (.08f, .05f, Blue), (.02f, -.08f, GoldM) }) { R.Prism(m, new Vector3(x + .7f + o, .2f, k - .2f + p), new Vector3(x + .7f + o, .29f, k - .2f + p), .05f, .09f, 7); R.Prism(m, new Vector3(x + .7f + o, .29f, k - .2f + p), new Vector3(x + .7f + o, .37f, k - .2f + p), .09f, .04f, 7); } R.Solid(x + .7f, 0, k - .2f, .4f, .4f, .4f);
        }
    }
}
