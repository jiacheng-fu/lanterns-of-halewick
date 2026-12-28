using System.Collections.Generic; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using Random = UnityEngine.Random;

/// The floor of the Red Stair: flags that end at a kerb and not in a fog, sand that has blown up against every wall, a line of what fell off the cliff at the foot of it, and the blue tiles, which are the only cool thing in the city.
public static partial class WorldBuilder
{
    /// Faded tiles, a square in a square, and a good many of them gone.
    static Texture2D TileT => Tex("tilePave", 256, (x, y) =>
    {
        int a = x / 16, b = y / 16, u = x % 16, v = y % 16; float d = Mathf.Abs(u - 7.5f) + Mathf.Abs(v - 7.5f), sq = Mathf.Max(Mathf.Abs(u - 7.5f), Mathf.Abs(v - 7.5f)); var sand = Mul(C(.56f, .44f, .33f), .86f + .2f * TN(x, y, 21, 256, 251) + .06f * (H(x, y, 252) - .5f)); if (sq > 7 || H(a, b, 253) > .84f || TN(x, y, 9, 256, 254) > .8f) return sand;
        var c = d < 4 ? C(.66f, .58f, .45f) : d < 7.6f ? C(.2f, .37f, .4f) : (a + b) % 2 == 0 ? C(.36f, .53f, .5f) : C(.45f, .57f, .52f); return Mul(Color.Lerp(c, sand, .12f + .3f * TN(x, y, 13, 256, 255)), .84f + .3f * H(a, b, 256) * .7f);
    });
    static void Glazing(Style st) { if (st.mats.TryGetValue("Glaze", out var h) && h) return; string p = $"{Vil}Mats/{st.id}Glaze.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(st.mats["Plaster"]); AssetDatabase.CreateAsset(m, p); } m.shader = st.mats["Plaster"].shader; m.CopyPropertiesFromMaterial(st.mats["Plaster"]); m.color = Color.white; m.mainTexture = TileT; EditorUtility.SetDirty(m); st.mats["Glaze"] = m; }

    // ---------------------------------------------------------------- the ground
    const float Flag = .9f;   // the size of a stone at the edge of the street
    /// How far outside the paving, below 0 on it. It goes in whole stones.
    static float Edge(Vector2 p) { p = P2((Mathf.Floor(p.x / Flag) + .5f) * Flag, (Mathf.Floor(p.y / Flag) + .5f) * Flag); float d = Courts.Min(c => (p - P2(c.x, c.y)).magnitude - c.z); for (int i = 0; i < Streets.Length; i++) d = Mathf.Min(d, Along(p, Streets[i]) - (i == 0 ? 3.1f : 2.3f)); return d + Noise(p.x, p.y, 2.4f) * 1.3f; }
    /// Where the sand has the street back.
    static bool Lost(Vector2 p) { p = P2((Mathf.Floor(p.x / Flag) + .5f) * Flag, (Mathf.Floor(p.y / Flag) + .5f) * Flag); return Noise(p.x + 11, p.y + 7, 9) + Noise(p.x, p.y + 50, 3) * .4f < -.25f; }
    static float Banded(Vector2 p) { float s = 0; foreach (var c in Courts) if (c.z >= 8) s = Mathf.Max(s, Mathf.InverseLerp(.85f, .6f, Mathf.Abs((p - P2(c.x, c.y)).magnitude - c.z + 2.1f))); return s * Mathf.InverseLerp(-.16f, -.08f, Noise(p.x + 30, p.y + 80, 5)); }
    static readonly Vector2[] Four = { P2(0, -1), P2(1, 0), P2(-1, 0), P2(0, 1) };
    /// How much higher it is a step or two away: a wall stands there.
    static float Wall(Vector2 p, float far) { float y = Y(p.x, p.y), m = 0; foreach (var d in Four) m = Mathf.Max(m, Y(p.x + d.x * far, p.y + d.y * far) - y); return m; }
    static float Drifted(Region r, Vector2 p) { float o = r.Open(p); if (o < -9 || o > 8 || ter.terrainData.GetSteepness(p.x / r.w, p.y / r.l) > 26) return 0; float n = Noise(p.x + 60, p.y, 4); return Mathf.Max(Mathf.InverseLerp(1, 1.5f, Wall(p, 1.5f + n)), Mathf.InverseLerp(1, 1.6f, Wall(p, 2.9f + n * 2)) * .7f) * Mathf.InverseLerp(-.3f, -.1f, n); }

    // ---------------------------------------------------------------- what lies on it
    static void StairFloor(Region r)
    {
        var old = Random.state; Random.InitState(907); Carved(Stony); Glazing(Stony); Physics.SyncTransforms(); var kerbs = Enumerable.Range(0, 4).Select(i => new Joiner(Stony)).ToArray(); int laid = 0, fell = 0;
        bool Taken(Vector3 at) => Flights.Any(f => Mathf.Abs(at.x - f.x) < 5 && Mathf.Abs(at.z - f.z) < 8) || Physics.CheckSphere(at + Vector3.up * .6f, .35f, ~(1 << 4));
        for (int i = 8; i * Flag < r.w - 8; i++) for (int j = 8; j * Flag < 203; j++)
            {
                var p = P2((i + .5f) * Flag, (j + .5f) * Flag); if (Edge(p) > 0 || r.Open(p) > 5) continue; var k = kerbs[(p.x > 100 ? 1 : 0) + (p.y > 110 ? 2 : 0)]; int q = 0; if (Lost(p)) { if (Edge(p) < -.8f && H(i, j, 261) < .16f && r.Road(p) > 1 && !Taken(V3(p.x, p.y))) k.Slab(q % 2 == 0 ? "Lit" : "Plaster", V3(p.x, p.y) + Vector3.down * .1f, new Vector3(.4f + H(i, j, 262) * .4f, .15f, .36f + H(i, j, 263) * .2f), H(i, j, 264) * 90, H(i, j, 265)); continue; }
                foreach (var d in Four) { q++; if (Edge(p + d * Flag) <= 0 || H(i * 5 + q, j, 266) > .8f) continue; var at = p + d * Flag * .5f; var c = V3(at.x, at.y); if (Taken(c) || Mathf.Abs(Y(at.x + d.x, at.y + d.y) - c.y) > .5f) continue; bool side = d.x == 0; float up = .07f + H(i, j * 5 + q, 267) * .08f; k.Slab(H(i, j + q, 268) < .45f ? "Lit" : H(i, j + q, 268) < .8f ? "Plaster" : "Low", c + Vector3.down * .3f, side ? new Vector3(Flag - .05f, .3f + up, .27f) : new Vector3(.27f, .3f + up, Flag - .05f), H(i, j * 3 + q, 269) * 5 - 2.5f, H(i, j, 270)); laid++; }
            }
        for (int i = 0; i < 4; i++) Set(kerbs[i], "Kerb stones", Vector3.zero);
        // the channels that ran beside the street, dry, and still blue at the bottom
        foreach (var line in new[] { new[] { P2(131.8f, 105), P2(124.2f, 117.4f), P2(118.4f, 131) }, new[] { P2(88, 170.4f), P2(103, 174) }, new[] { P2(67.4f, 118.6f), P2(87, 130.4f) }, new[] { P2(107.8f, 141), P2(107.8f, 146.4f) }, new[] { P2(113.6f, 180), P2(113.6f, 197) }, new[] { P2(55.4f, 84), P2(63, 73.6f) } }) DryRun(line);
        // what comes down from the cliff lies at the foot of it
        var stones = Enumerable.Range(0, 4).Select(i => new Joiner(Stony)).ToArray(); var g = new Dresser(); var had = new List<Vector2>(); int rocks = 0; for (int i = 0; i < 60000 && fell < 760; i++)
        {
            var p = P2(Random.Range(8f, r.w - 8), Random.Range(8f, 203f)); float o = r.Open(p); if (o < -7 || o > 7 || r.Road(p) < 3.4f || had.Any(q => (q - p).sqrMagnitude < .8f)) continue; float y = Y(p.x, p.y); var d = Four.OrderByDescending(q => Y(p.x + q.x * 1.3f, p.y + q.y * 1.3f)).First(); if (Y(p.x + d.x * 1.3f, p.y + d.y * 1.3f) < y + 1.7f || Mathf.Abs(Y(p.x - d.x * .8f, p.y - d.y * .8f) - y) > .4f) continue; var at = V3(p.x, p.y); if (Taken(at)) continue; had.Add(p); fell++; var k = stones[(p.x > 100 ? 1 : 0) + (p.y > 110 ? 2 : 0)]; float pick = Random.value;
            if (pick < .07f && rocks < 34 && r.Road(p) > 5 && o > .5f) { rocks++; var on = p + d * .5f; Bed(Prop("Rock" + Random.Range(3, 6), on.x, on.y, Random.Range(0, 360), Random.Range(.4f, .75f), .3f)); } else if (pick < .2f) Scrub(g, at, Random.Range(.35f, .6f));
            else { int n = Random.Range(2, 5); for (int q = 0; q < n; q++) { float s = q == 0 ? Random.Range(.3f, .62f) : Random.Range(.12f, .28f); var c = p + d * Random.Range(-.25f, .5f) + P2(d.y, d.x) * Random.Range(-.7f, .7f); if (Lies(c.x, c.y, s * .5f)) k.Slab(q % 3 == 1 ? "Low" : "Plaster", new Vector3(c.x, Y(c.x, c.y) - s * .25f, c.y), new Vector3(s, s * Random.Range(.55f, .85f), s * .75f), Random.Range(0, 180f), Random.value); } }
        }
        for (int i = 0; i < 4; i++) Set(stones[i], "Fallen from the cliff", Vector3.zero); g.Finish("Dry grass at the wall"); Debug.Log($"[RPG] Red Stair: {laid} kerb stones, {fell} heaps at the foot of the cliff, {rocks} rocks"); Random.state = old;
    }
    static void DryRun(params Vector2[] p)
    {
        var k = new Joiner(Stony); for (int i = 1; i < p.Length; i++) { var d = (p[i] - p[i - 1]).normalized; float len = (p[i] - p[i - 1]).magnitude, turn = Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg; int n = Mathf.Max(1, Mathf.RoundToInt(len / 1.1f)); for (int q = 0; q < n; q++) { var c = p[i - 1] + d * ((q + .5f) * len / n); foreach (int s in new[] { -1, 1 }) { if (H(i * 40 + q, s + 2, 271) > .88f) continue; var o = c + P2(-d.y, d.x) * s * .36f; k.Slab(q % 3 == 0 ? "Lit" : "RockTrim", new Vector3(o.x, Y(o.x, o.y) - .2f, o.y), new Vector3(len / n - .03f, .31f, .2f), turn + H(q, s + 2, 272) * 4 - 2, q * .3f); } if (Noise(c.x, c.y, 4) > -.12f) k.Slab("Glaze", new Vector3(c.x, Y(c.x, c.y) - .16f, c.y), new Vector3(len / n + .02f, .2f, .54f), turn, q * .55f); } }
        k.Done("Dry channel", scenery);
    }
    /// What a tomb stands on when its door is above the ground: the rock left standing under it, and the stair they cut. The lower steps are gone, and that is why nobody has been up.
    static void Podium(Joiner k, float w, float up, float deep, Vector3 at)
    {
        Glazing(Stony); float front = deep + .5f; void Mass(string mat, float x, float y0, float y1, float wide, float to) => k.Slab(mat, new Vector3(x, y0 - up, (to - 1.4f) / 2), new Vector3(wide, y1 - y0, to + 1.4f)); Mass("Plaster", 0, -.6f, up - .3f, w + .1f, front - .16f); Mass("Low", 0, -.6f, .42f, w + .5f, front + .08f); Mass("Lit", 0, up - .3f, up, w + .5f, front + .06f); k.Slab("Glaze", new Vector3(0, -.62f, front - .15f), new Vector3(w - .3f, .3f, .05f)); int n = Mathf.Max(2, Mathf.RoundToInt(w / 1.5f)); for (int i = 0; i <= n; i++) k.Slab("Lit", new Vector3(Mathf.Lerp(-w / 2 + .2f, w / 2 - .2f, i / (float)n), .4f - up, front - .1f), new Vector3(.34f, up - .75f, .16f));
        Physics.SyncTransforms(); int steps = Mathf.RoundToInt(up / .3f) - 1; float run = steps * .3f; foreach (int s in new[] { 1, -1 })
        {
            var mid = at + new Vector3(s * (w / 2 + .3f + run / 2), up / 2 + .3f, front / 2); if (Physics.OverlapBox(mid, new Vector3(run / 2, up / 2, .6f), Quaternion.identity, ~(1 << 4)).Any(c => !(c is TerrainCollider))) continue;
            for (int i = 0; i < steps; i++) { float h = up - (i + 1) * .3f; if (h < up * .36f) break; Mass(i % 2 == 0 ? "Plaster" : "Low", s * (w / 2 + .25f + i * .3f + .15f), -.6f, h - .1f, .31f, front - .2f); Mass("Lit", s * (w / 2 + .25f + i * .3f + .15f), h - .1f, h, .34f, front - .14f); } for (int i = 0; i < 6; i++) { float e = .3f + H(i, (int)at.x, 273) * .35f; k.Slab(i % 2 == 0 ? "Lit" : "Plaster", new Vector3(s * (w / 2 + run * (.62f + .1f * i)), -up - .12f, front - .3f + H(i, (int)at.x, 274) * .7f), new Vector3(e, e * .7f, e * .8f), i * 37); } return;
        }
    }
    /// Set pieces of the ground: what is left when a street has been empty for a thousand years.
    static void StonePiece(string kind, Dresser k, Vector3 at, System.Func<float, float, Vector3> G)
    {
        var f = Vector3.forward; Vector2 W(float x, float z) => P2(at.x + x, at.z + z); switch (kind)
        {
            case "rooms": { Carved(Stony); Glazing(Stony); var j = new Joiner(Stony); Course(j, W(-2.7f, -1.6f), W(2.7f, -1.6f), .75f, .4f, .9f, .3f); Course(j, W(-2.7f, -1.1f), W(-2.7f, 1.5f), .6f, .3f); Course(j, W(.3f, -1.1f), W(.3f, .7f), .4f, .25f); Course(j, W(2.7f, -1.1f), W(2.7f, .6f), .3f, .25f); Course(j, W(-2.2f, 1.6f), W(-1.2f, 1.6f), .25f); j.Slab("Glaze", G(-1.3f, .1f) + Vector3.down * .14f, new Vector3(1.8f, .19f, 1.7f)); j.Slab("Lit", G(1.4f, -.6f) + Vector3.down * .2f, new Vector3(.8f, .62f, .5f), 8); Set(j, "Keep low walls", Vector3.zero); Scrub(k, G(1.9f, .9f), .5f); Jar(k, G(-2.1f, -.9f) + Vector3.down * .12f, .36f, f); break; }
            case "cornice":
                {   // a front let go of its crown, and it broke in three
                    Carved(Stony); Glazing(Stony); for (int q = 0; q < 3; q++) { var j = new Joiner(Stony); float w = new[] { 1.7f, 1.2f, .9f }[q]; j.Slab("Low", Vector3.zero, new Vector3(w, .4f, .66f)); j.Slab("Lit", Vector3.up * .4f, new Vector3(w + .12f, .34f, .9f)); j.Slab("Glaze", new Vector3(0, .1f, .34f), new Vector3(w - .16f, .2f, .04f)); if (q < 2) for (int i = 0; i < 3; i++) j.Slab("Plaster", new Vector3((i - 1) * w * .3f, .74f, -.05f), new Vector3(w * .3f, .56f - i * .17f, .5f)); var g = Set(j, "Keep fallen cornice", G(new[] { -.9f, .95f, .3f }[q], new[] { -.3f, .1f, 1 }[q]) + Vector3.down * .16f); g.transform.rotation = Quaternion.Euler(Random.Range(-14f, 14), Random.Range(-34f, 34), new[] { 9, -16, 24 }[q]); }
                    Block(at, new Vector3(3.6f, 1, 1.5f)); Block(G(.3f, 1), new Vector3(1, .9f, .8f)); for (int q = 0; q < 6; q++) k.Box(Bit.Clay, Bit.Clay, G(Random.Range(-1.9f, 1.9f), Random.Range(.7f, 1.4f)) + Vector3.down * .05f, Random.Range(.12f, .3f), .16f, .2f, Quaternion.Euler(0, Random.Range(0, 90f), 0) * f); Scrub(k, G(-1.6f, .7f), .5f); break;
                }
            case "store":
                {   // oil or grain, set in the ground to stay cool. The lids were worth taking, the jars were not
                    Carved(Stony); var j = new Joiner(Stony); Course(j, W(-2.1f, -.9f), W(2.1f, -.9f), 1, .5f, .7f); Course(j, W(-2.1f, -.4f), W(-2.1f, .9f), .5f, .3f); Set(j, "Keep store wall", Vector3.zero); for (int q = 0; q < 6; q++) { float s = .46f + H(q, (int)at.x, 281) * .1f; var p = G(-1.4f + q % 4 * .82f + q / 4 * .4f, q < 4 ? -.2f : .55f); if (q == 2) { foreach (int e in new[] { 0, 1 }) k.Box(Bit.Clay, Bit.Coal, p + Vector3.down * .1f, .95f * s, .3f, .95f * s, Quaternion.Euler(0, e * 45, 0) * f); for (int i = 0; i < 5; i++) k.Box(Bit.Clay, Bit.Clay, p + new Vector3(Random.Range(-.4f, .5f), -.04f, Random.Range(.4f, .9f)), .2f, .1f, .14f, Quaternion.Euler(0, i * 40, 0) * f); } else Jar(k, p + Vector3.down * (.3f + .2f * H(q, 3, 282)), s, f); } Block(G(-.2f, 0), new Vector3(3.2f, .9f, 1.3f)); break;
                }
            case "trough": { Carved(Stony); Glazing(Stony); var j = new Joiner(Stony); foreach (int s in new[] { -1, 1 }) { j.Slab("RockTrim", new Vector3(0, -.4f, s * .72f), new Vector3(3, 1, .3f), 0, .2f); j.Slab("RockTrim", new Vector3(s * 1.35f, -.4f, 0), new Vector3(.3f, 1, 1.2f), 0, .4f); j.Slab("Lit", new Vector3(0, .58f, s * .72f), new Vector3(3.1f, .1f, .38f)); j.Slab("Lit", new Vector3(s * 1.35f, .58f, 0), new Vector3(.38f, .1f, 1.1f)); } j.Slab("Glaze", new Vector3(0, .16f, .88f), new Vector3(2.7f, .26f, .04f)); j.Slab("Glaze", new Vector3(0, -.3f, 0), new Vector3(2.5f, .56f, 1.2f)); j.Slab("Low", new Vector3(0, -.4f, 1.25f), new Vector3(1.4f, .52f, .6f)); Set(j, "Keep dry trough", at, Random.Range(-12f, 12)); k.Heap(Bit.Sand, G(.6f, 0) + Vector3.up * .2f, 1.2f, 1, f, .14f); Block(at, new Vector3(3.2f, .9f, 1.8f)); Scrub(k, G(1.8f, .9f), .45f); break; }
        }
    }
}
