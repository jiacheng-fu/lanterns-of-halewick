using System.Linq; using RPG; using UnityEngine; using Random = UnityEngine.Random;

/// What joins lonely pieces of ruin into one building again.
public static partial class WorldBuilder
{
    /// Courses of a wall that has mostly gone, from ha high to hb high. Low enough to look over, solid enough to go round.
    static void Courses(Dresser k, Vector2 a, Vector2 b, float ha, float hb, bool ivy = true)
    {
        var d = (b - a).normalized; float len = (b - a).magnitude; var along = new Vector3(d.x, 0, d.y); var out_ = new Vector3(-d.y, 0, d.x); if (out_.z < 0) out_ = -out_; const float high = .3f, wide = .62f; int n = Mathf.Max(1, Mathf.RoundToInt(len / wide)); int seed = (int)(a.x * 7 + a.y * 13);
        for (int i = 0; i < n; i++)
        {
            float t = (i + .5f) / n, h = Mathf.Lerp(ha, hb, t) + (H(i, seed, 501) - .5f) * .45f; int c = Mathf.Max(1, Mathf.RoundToInt(h / high)); var p = Vector2.Lerp(a, b, t); for (int y = 0; y < c; y++) { float slip = (y % 2 - .5f) * wide * .5f + (H(i, y, seed) - .5f) * .06f; var at = V3(p.x, p.y) + along * slip + Vector3.up * (y * high - .12f); k.Box(Bit.Stone, Bit.Stone, at, wide * (.88f + .1f * H(i, y, seed + 1)), high * .96f, .5f + .08f * H(y, i, seed + 2), out_); if (y == c - 1 && ivy && H(i, seed, 502) < .4f) for (int q = 0; q < 7; q++) k.Puff(q % 3 == 0 ? Bit.LeafC : Bit.LeafB, at + along * (H(i, q, 503) - .5f) * .7f + Vector3.up * (high - q * .13f) + out_ * .28f, out_ + Vector3.up * .4f, .16f); }
            if (H(i, seed, 504) < .35f) { var f = p + new Vector2(out_.x, out_.z) * (.6f + .8f * H(i, seed, 505)); k.Box(Bit.Stone, Bit.Stone, V3(f.x, f.y) + Vector3.down * .1f, .42f, .26f, .34f, Quaternion.Euler(0, H(i, seed, 506) * 180, 0) * Vector3.forward); }
        }
        Block(V3((a.x + b.x) / 2, (a.y + b.y) / 2), new Vector3(len, Mathf.Max(ha, hb), .55f), -Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
    }
    /// The ring in the Whisperwood: once a round hall, and the arch was its door.
    static void WoodRuin()
    {
        foreach (var t in Object.FindObjectsOfType<Transform>().Where(t => t.name.StartsWith("Tree") && (Near(P2(t.position.x, t.position.z), 78, 146, 4.6f) || Near(P2(t.position.x, t.position.z), 60, 150, 4.6f))).ToList()) if (t) Object.DestroyImmediate(t.gameObject);   // a fir grew through the awning
        var k = new Dresser(); Physics.SyncTransforms(); var mid = P2(120, 38); Vector2 On(float a, float r) => mid + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
        for (int i = 0; i < 14; i++)
        {   // between one tall piece and the next, but only where the ring was never open
            float a = (i + .24f) * Mathf.PI * 2 / 14 + .2f, b = (i + .56f) * Mathf.PI * 2 / 14 + .2f; var p = On(a, 21); var q = On(b, 21); if (i % 3 == 2 || new[] { p, q, (p + q) / 2 }.Any(o => RoadDist(o) < 4.2f)) continue; bool up = i % 2 == 0; Courses(k, p, q, up ? 1.3f : .5f, up ? .4f : 1.1f);
        }
        foreach (int s in new[] { -1, 1 }) { var a = P2(118 + s * 2.6f, 63.1f); Courses(k, a, a + new Vector2(s * 2.6f, -.35f), 2, .7f); }   // the walls either side of the door
        for (int i = 0; i < 9; i++) { var p = P2(118 + (H(i, 1, 511) - .5f) * 7, 64.6f + H(i, 2, 511) * 2.6f); if (Mathf.Abs(p.x - 118) < 1.6f) continue; k.Box(Bit.Stone, Bit.Stone, V3(p.x, p.y) + Vector3.down * .12f, .5f, .3f, .36f, Quaternion.Euler(0, i * 47, 0) * Vector3.forward); } k.Finish("Ruin courses");
    }
    /// The old chapel outside the port: a nave behind the arch, with what is left of the altar.
    static void ChapelRuin(Dresser k)
    {
        Courses(k, P2(218.6f, 52), P2(221.4f, 52), 1.2f, 2.1f); Courses(k, P2(226.6f, 52), P2(229.4f, 52), 2.1f, 1.1f); Courses(k, P2(217.6f, 50.6f), P2(217.6f, 46), .9f, .5f); Courses(k, P2(230.4f, 50.6f), P2(230.4f, 46), 1.1f, .6f); for (int i = 0; i < 26; i++) { float x = 219.4f + i % 9 * 1.15f, z = 53.4f + i / 9 * .95f; if (H(i, 3, 512) < .3f) continue; k.Quad(Bit.Stone, V3(x, z) + Vector3.up * .035f, Vector3.right * .5f, Vector3.forward * .42f, Vector3.up); }
    }
}
