using System.Collections.Generic; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using Random = UnityEngine.Random;

/// What may grow where. Garden flowers stay in the villages; outside them each land has its own plants, nothing grows on a road or in a boss ring,
/// snow has drifts, tracks and buried fences, sand has nets, posts and footprints, and nothing big stands between the camera and a thing to use.
public static partial class WorldBuilder
{
    static Region grounds;   // set by Furnish
    static readonly Dictionary<string, Vector3[]> Rings = new Dictionary<string, Vector3[]>   // x, z, radius
    {
        { "Whisperwood", new[] { new Vector3(66, 154, 9), new Vector3(190, 126, 9), new Vector3(120, 36, 15) } }, { "Outskirts", new[] { new Vector3(338, 59, 10) } }, { "Greenhollow", new[] { new Vector3(188, 44, 11) } }, { "Saltcove", new[] { new Vector3(122, 36, 11) } }, { "Frostpeak", new[] { new Vector3(146, 94, 11), new Vector3(110, 34, 13) } }, { "Suncleft", new[] { new Vector3(116, 34, 13) } }, { "Fenmere", new[] { new Vector3(32, 91, 10) } }, { "Hollin", new[] { new Vector3(64, 76, 11) } }, { "LongStrand", new[] { new Vector3(137, 71, 11) } }, { "Tanglewood", new[] { new Vector3(114, 73, 11) } }
    };

    static bool Ringed(Vector2 p) { if (grounds == null) return false; return Rings.TryGetValue(grounds.id, out var g) && g.Any(r => Near(p, r.x, r.y, r.z)); }
    /// Where the lords stand. The stage in front of each stays open, so that the first look at one is of him and not of a lemon tree.
    static readonly Dictionary<string, Vector2[]> Stages = new Dictionary<string, Vector2[]>
    {
        { "Whisperwood", new[] { P2(66, 154), P2(190, 126), P2(120, 34) } }, { "Greenhollow", new[] { P2(188, 44) } }, { "Saltcove", new[] { P2(122, 36) } }, { "Frostpeak", new[] { P2(146, 94), P2(110, 34) } }, { "Suncleft", new[] { P2(116, 34) } }, { "Fenmere", new[] { P2(32, 91) } }, { "Outskirts", new[] { P2(338, 59) } }, { "Hollin", new[] { P2(64, 76) } }, { "LongStrand", new[] { P2(137, 71) } }, { "Tanglewood", new[] { P2(114, 73) } }
    };
    static bool Before(Vector2 p, Vector2 lord, float more = 0) => Mathf.Abs(p.x - lord.x) < 4.2f + more && p.y - lord.y > -1.2f - more && p.y - lord.y < 7.5f + more;
    static string Realm => zone.id == "game" ? "Outskirts" : zone.id;
    static bool Staged(Vector2 p, float more = 0) => zone && Stages.TryGetValue(Realm, out var l) && l.Any(q => Before(p, q, more));
    /// Trees on a stage go, and what somebody left there is put to one side of it.
    static void ClearStages()
    {
        if (!Stages.TryGetValue(Realm, out var lords)) return; Physics.SyncTransforms(); int moved = 0, gone = 0; bool lasting = zone.id == "game"; string[] small = { "Crate", "Barrel", "Cargo", "Cart", "Trunk", "Garbage", "Brazier", "Bench", "Sack" }; var seen = new HashSet<Transform>();
        foreach (var c in Object.FindObjectsOfType<MeshRenderer>()) { var t = c.transform; if (!c.enabled) continue; while (t.parent && t.parent != scenery && t.parent != root && !t.name.StartsWith("Tree") && !t.name.StartsWith("Rock") && !small.Any(s => t.name.StartsWith(s))) t = t.parent; bool tree = t.name.StartsWith("Tree"), rock = t.name.StartsWith("Rock"), prop = small.Any(s => t.name.StartsWith(s)); if (!tree && !rock && !prop || !seen.Add(t)) continue; var b = c.bounds; foreach (var q in lords) { float grow = tree ? .4f : Mathf.Min(b.extents.x, 1.6f), foot = Y(q.x, q.y); var p = tree ? P2(t.position.x, t.position.z) : P2(b.center.x, b.center.z); if (!Before(p, q, rock ? grow + 1.5f : grow) || b.max.y - Y(p.x, p.y) < .6f) continue; if (prop && !lasting) { float side = Mathf.Sign(p.x - q.x), to = q.x + side * (4.9f + b.extents.x); var at = V3(to, p.y); if (!Physics.OverlapBox(at + Vector3.up * 1.2f, new Vector3(b.extents.x, .9f, b.extents.z)).Any(o => !(o is TerrainCollider) && !o.transform.IsChildOf(t)) && Mathf.Abs(at.y - foot) < 1.5f) { t.position += new Vector3(to - p.x, at.y - Y(p.x, p.y), 0); moved++; break; } } t.gameObject.SetActive(false); gone++; break; } }
        Physics.SyncTransforms(); Debug.Log($"[RPG] {grounds.id}: stages of {lords.Length} lords opened, {moved} things put aside, {gone} taken away");
    }
    /// In a village or beside somebody's house, where people plant flowers.
    static bool Homely(Vector3 at)
    {
        var p = P2(at.x, at.z); if (zone.id == "game" && Harbourtown.Sd(p) < 1.5f) return true; if (grounds != null && (grounds.town != null && grounds.town.Sd(p) < 1.5f || In(grounds.id).Any(s => (s.At - p).magnitude < s.r + 1))) return true; return Physics.OverlapSphere(at + Vector3.up, 4.5f).Any(House);
    }
    /// Too near the middle of a road outside the towns, or in a boss ring.
    static bool Underfoot(Vector3 at) { var p = P2(at.x, at.z); return grounds != null && !(zone.id == "game" && Harbourtown.Sd(p) < 1.5f) && !(grounds.town != null && grounds.town.Sd(p) < 1.5f) && (grounds.Road(p) < 2.2f || Ringed(p)); }

    /// A clump of what grows in this land and in no other. Nothing to bump into.
    static void Native(Dresser k, Vector3 at, Vector3 along, float s)
    {
        var w = Weeds; string id = grounds != null ? grounds.id : zone.id; float R(float a, float b) => Random.Range(a, b); Vector3 G(float a) { var p = at + along * R(-a, a) + new Vector3(0, 0, R(-a, a) * .5f); p.y = V3(p.x, p.z).y; return Mathf.Abs(p.y - at.y) > .3f ? at : p; }
        void Spire(Vector3 f, float h, Bit bell, int n, float fat) { float lean = R(-.12f, .12f); k.Quad(Bit.LeafB, f + new Vector3(lean * .5f, h / 2, 0), Vector3.right * .018f, new Vector3(lean, h, 0) / 2, Vector3.forward + Vector3.up * .4f, true); for (int i = 0; i < n; i++) { float t = i / (n - 1f); k.Puff(bell, f + new Vector3(lean * (.4f + .6f * t) + (i % 2 == 0 ? fat : -fat) * .6f * (1 - t), h * (.4f + .6f * t), .02f), Vector3.forward + Vector3.up * .3f, fat * (1.1f - .6f * t)); } }
        switch (id)
        {
            case "Frostpeak":
                if (Random.value < .6f) { for (int i = 0; i < 3; i++) Fern(k, G(.35f), Bit.Pine, R(.34f, .5f) * (.6f + s * .6f)); for (int i = 0; i < 7; i++) k.Puff(Bit.Apple, G(.34f) + Vector3.up * R(.16f, .36f), Vector3.forward + Vector3.up * .5f, .045f); }   // holly
                else { for (int i = 0; i < 3; i++) { float q = R(.24f, .44f) * (.6f + s * .7f); var f = G(.45f); k.Box(Bit.Stone, Bit.Stone, f + Vector3.down * q * .3f, q * 1.4f, q, q, Quaternion.Euler(0, R(0, 180), 0) * Vector3.forward); k.Quad(i == 0 ? Bit.LeafC : Bit.Turf, f + Vector3.up * (q * .7f + .012f), Vector3.right * q * .36f, Vector3.forward * q * .3f, Vector3.up); } w.Tuft(Gr.MarB, G(.6f), .5f, Rime, .5f); }   // stones with lichen
                break;
            case "Suncleft": case "RedStair": for (int i = 0; i < 3; i++) w.Tuft((Gr)Random.Range(0, 3), G(.5f), R(.5f, .95f), Straw0, .7f); for (int i = 0; i < 2; i++) w.Tuft(Gr.Holly, G(.4f), R(.6f, .85f), C(1, .74f, .52f), .3f); break;   // dry thistle
            case "LongStrand": case "Saltcove": w.Tuft(Gr.MarA, G(.4f), R(.8f, 1.2f), Bright, .8f); for (int i = 0; i < 4; i++) w.Tuft(Gr.Thrift, G(.55f), R(.38f, .55f), Bright, .3f); break;   // sea pink
            case "Hollin": for (int i = 0; i < 6; i++) { float h = R(.2f, .36f); k.Quad(Bit.Heath, G(.55f) + Vector3.up * (h - .04f), Quaternion.Euler(0, R(-24f, 24f), 0) * Vector3.right * h, new Vector3(0, h, -h * .12f), Vector3.forward + Vector3.up, true); } break;
            case "Fenmere": Bog(k, at, R(.7f, 1.1f)); break;
            case "Tanglewood": Fern(k, G(.3f), Bit.LeafC, R(.45f, .75f)); Fern(k, G(.5f), Bit.LeafC, R(.35f, .6f)); for (int i = 0; i < 3; i++) Spire(G(.45f), R(.8f, 1.25f), Bit.Pink, 9, .075f); break;   // foxglove
            case "Whisperwood": Fern(k, G(.3f), Bit.LeafC, R(.4f, .65f)); Fern(k, G(.5f), Bit.LeafB, R(.3f, .5f)); for (int i = 0; i < 8; i++) { var f = G(.5f); k.Quad(Bit.LeafB, f + Vector3.up * .1f, Vector3.right * .012f, Vector3.up * .1f, Vector3.forward + Vector3.up, true); k.Puff(Bit.White, f + Vector3.up * .21f, Vector3.up + Vector3.forward * .7f, .05f); } break;   // wood anemones
            case "Greenhollow": for (int i = 0; i < 3; i++) w.Tuft((Gr)Random.Range(0, 3), G(.45f), R(.4f, .7f), Grass0, .7f); for (int i = 0; i < 9; i++) k.Puff(Bit.Yellow, G(.5f) + Vector3.up * R(.2f, .34f), Vector3.up + Vector3.forward * .7f, .04f); break;   // buttercups
            default: for (int i = 0; i < 2; i++) w.Tuft((Gr)Random.Range(0, 3), G(.45f), R(.4f, .7f), Grass0, .7f); for (int i = 0; i < 7; i++) Spire(G(.4f), R(.38f, .58f), Bit.Lilac, 5, .035f); break;   // lavender
        }
    }

    // ---------------------------------------------------------------- snow and sand
    static readonly List<(Vector3 at, float rx, float rz, float h, float yaw)> mounds = new List<(Vector3, float, float, float, float)>();
    /// A smooth low bank of whatever the ground is made of.
    static void Mound(Vector3 at, float rx, float rz, float h, float yaw = 0) => mounds.Add((at, rx, rz, h, yaw));
    static void Banked(Texture2D t)
    {
        if (mounds.Count == 0) return; const string p = "Assets/RPG/World/SnowBank.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m, p); } m.mainTexture = t; m.SetFloat("_Glossiness", 0); m.SetFloat("_SpecularHighlights", 0); m.SetFloat("_GlossyReflections", 0); EditorUtility.SetDirty(m); const int N = 10;
        foreach (var g in mounds.GroupBy(o => (Mathf.FloorToInt(o.at.x / 60), Mathf.FloorToInt(o.at.z / 60))))
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var u = new List<Vector2>(); var tr = new List<int>(); foreach (var o in g)
            {
                var q = Quaternion.Euler(0, o.yaw, 0); float H0(float a, float b) { float r = a * a + b * b; return r >= 1 ? 0 : (1 - r) * (1 - r) * (1 + .35f * a); } Vector3 P(float a, float b) { var f = o.at + q * new Vector3(a * o.rx, 0, b * o.rz); f.y = Y(f.x, f.z) + o.h * H0(a, b) - (a * a + b * b > .8f ? .06f : 0); return f; } int from = v.Count;
                for (int j = 0; j <= N; j++) for (int i = 0; i <= N; i++) { float a = i * 2f / N - 1, b = j * 2f / N - 1; var f = P(a, b); v.Add(f); n.Add(Vector3.Cross(P(a, b + .05f) - P(a, b - .05f), P(a + .05f, b) - P(a - .05f, b)).normalized); u.Add(new Vector2(f.x, f.z) / 6); }
                for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float a = (i + .5f) * 2 / N - 1, b = (j + .5f) * 2 / N - 1; if (a * a + b * b > 1.1f) continue; int e = from + j * (N + 1) + i; tr.AddRange(new[] { e, e + N + 1, e + 1, e + 1, e + N + 1, e + N + 2 }); }
            }
            for (int i = 0; i < n.Count; i++) if (n[i].y < 0) n[i] = -n[i]; var me = new Mesh { name = "Snow banks", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; me.SetVertices(v); me.SetNormals(n); me.SetUVs(0, u); me.SetTriangles(tr, 0); me.RecalculateBounds(); var go = new GameObject("Ground plants banks " + g.Key, typeof(MeshFilter), typeof(MeshRenderer)); go.transform.SetParent(root); go.GetComponent<MeshFilter>().sharedMesh = me; go.GetComponent<MeshRenderer>().sharedMaterial = m;
        }
        mounds.Clear();
    }
    /// Signs that somebody was here: tracks, a fence the snow has nearly had, a net left out to dry.
    static void Traces(Region r, Dresser k)
    {
        bool snow = r.id == "Frostpeak"; if (!snow && r.id != "Saltcove") return; var old = Random.state; Random.InitState(6117); var w = Weeds; var td = ter.terrainData; var print = snow ? C(.6f, .7f, .9f) : C(.72f, .57f, .38f); int trails = 0, fences = 0; float R(float a, float b) => Random.Range(a, b);
        bool Soft(Vector2 p) => p.x > 8 && p.y > 8 && p.x < r.w - 8 && p.y < r.l - 8 && r.Open(p) < 4 && Y(p.x, p.y) > r.water + .7f && (r.town == null || r.town.Sd(p) > 1.5f) && Classed(td, V3(p.x, p.y), "Ground") > .55f && td.GetSteepness(p.x / r.w, p.y / r.l) < 20;
        for (int i = 0; i < 900 && trails < 34; i++)
        {   // a person, a hare or a gull, on the way to somewhere else
            var p = P2(R(10, r.w - 10), R(10, r.l - 10)); if (!Soft(p)) continue; trails++; float a = R(0, 360), bend = R(-5f, 5f); int kind = trails % 3, n = Random.Range(12, 26); for (int q = 0; q < n && Soft(p); q++) { var d = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad)); var s = new Vector2(d.y, -d.x); void Foot(Vector2 o, float wide, float deep) => w.Lay(Gr.Pale, V3(o.x, o.y), wide, deep, a, print, .022f); if (kind != 1) { Foot(p + s * (q % 2 == 0 ? .13f : -.13f), .15f, .29f); p += d * .58f; } else { Foot(p + s * .09f, .07f, .16f); Foot(p - s * .09f, .07f, .16f); if (snow) { Foot(p - d * .24f, .07f, .08f); Foot(p - d * .38f, .07f, .08f); } p += d * (snow ? 1 : .34f); } a += bend + R(-4f, 4f); }
        }
        var put = new List<Vector2>(); for (int i = 0; i < 3000 && fences < (snow ? 7 : 14); i++)
        {
            var p = P2(R(12, r.w - 12), R(12, r.l - 12)); float road = r.Road(p); if (road < 5 || road > 13 || !Soft(p) || Ringed(p) || put.Any(q => (q - p).sqrMagnitude < 260) || life.Any(q => Near(p, q.x, q.y, q.z + 2)) || Physics.OverlapSphere(V3(p.x, p.y) + Vector3.up, 3).Any(c => !(c is TerrainCollider))) continue; put.Add(p); fences++; float a = R(-28f, 28f); var d3 = Quaternion.Euler(0, a, 0) * Vector3.right; int m = snow ? 5 : 3; float gap = snow ? 1.3f : 1.7f; Vector3 F(int q) { var f = V3(p.x, p.y) + d3 * (q - (m - 1) / 2f) * gap; return V3(f.x, f.z); } Vector3 Top(int q) => F(q) + new Vector3(H(q, fences, 611) * .3f - .15f, snow ? .72f - q * .12f : 1.15f - .2f * H(q, fences, 612), H(q, fences, 613) * .24f - .12f);
            for (int q = 0; q < m; q++) { w.Beam(Gr.Drift, F(q) + Vector3.down * .2f, Top(q), .12f, .12f, snow ? Slate0 : Sawn); if (snow) k.Puff(Bit.Snow, Top(q) + Vector3.up * .02f, Vector3.up, .1f); if (q == 0) continue; if (snow) { if (q != 2) w.Beam(Gr.Drift, Vector3.Lerp(F(q - 1), Top(q - 1), .8f), Vector3.Lerp(F(q), Top(q), q == 3 ? .3f : .8f), .05f, .1f, Slate0); w.Beam(Gr.Drift, Vector3.Lerp(F(q - 1), Top(q - 1), .4f), Vector3.Lerp(F(q), Top(q), .35f), .05f, .1f, Slate0); } }
            if (snow) { Mound(F(3) + Vector3.back * .1f, 2.3f, 1.05f, .62f, a); Mound(F(1), 1.3f, .7f, .26f, a); for (int q = 0; q < 5; q++) { var f = V3(p.x + R(-2.6f, 1), p.y + R(.4f, 1.1f)); w.Tuft((Gr)(q % 3), f, R(.45f, .8f), Rime, .5f); } }
            else { if (fences % 2 == 0) { w.Sheet(Gr.Net, F(0), F(1), 1, Bright, 0, .12f); w.Sheet(Gr.Net, F(1), F(2), .95f, Bright, 0, .1f); } else { w.Lay(Gr.Net, V3(p.x + .3f, p.y + 1), 2, 1.5f, a + 12, Bright, .05f, 2); w.Beam(Gr.Drift, Vector3.Lerp(F(0), Top(0), .8f), Vector3.Lerp(F(1), Top(1), .75f), .03f, .03f, Dry); } w.Ball(Gr.Float, V3(p.x - 1.2f, p.y + .5f), .26f, Bright); w.Ball(Gr.Buoy, V3(p.x + 1.3f, p.y + .7f), .32f, Bright); for (int q = 0; q < 4; q++) Shell(k, V3(p.x + R(-1.8f, 1.8f), p.y + R(.5f, 1.6f))); w.Tuft(Gr.MarC, V3(p.x + 1.9f, p.y - .2f), R(1, 1.5f), Bright); w.Tuft(Gr.MarA, V3(p.x - 2, p.y - .1f), R(.8f, 1.3f), Bright); }
            if (!snow) Block((F(0) + F(m - 1)) / 2, new Vector3(gap * (m - 1) + .3f, .9f, .5f), a);   // the snowed-in ones are low enough to step over; the paths in Frostpeak have no room for more corners
        }
        if (snow) for (int i = 0, n = 0; i < 2600 && n < 210; i++) { var p = P2(R(10, r.w - 10), R(10, r.l - 10)); if (!Soft(p) || r.Road(p) < 3 || Mathf.PerlinNoise(p.x * .09f + 60, p.y * .09f) < .42f) continue; n++; float s = R(.8f, 2.1f); Mound(V3(p.x, p.y), s, s * R(.4f, .6f), s * R(.1f, .19f), R(-20f, 20f)); }   // the wind blows along the valley
        Banked(r.ground); Random.state = old; Debug.Log($"[RPG] {r.id}: {trails} trails, {fences} old {(snow ? "fences" : "nets and posts")}");
    }

    // ---------------------------------------------------------------- the view
    /// What stands between the camera and a thing to use: 6 metres to the south of it, wider the further off. Only rocks count, they do not fade.
    static bool Hides(Bounds b, Vector3 at) { float d = b.center.z - at.z, near = b.min.z - at.z; if (d < .3f || near > 6) return false; if (Mathf.Abs(b.center.x - at.x) > b.extents.x * .8f + 1.1f + Mathf.Max(0, near) * .22f) return false; return b.max.y - at.y > .5f + Mathf.Max(0, near) * .36f; }
    /// Before the walkable ground is measured: rocks in front of shrines, camps and boss rings are cut down until they can be looked over, or taken away.
    static void Wedges()
    {
        ClearStages(); bool lasting = zone.id == "game"; var stops = Object.FindObjectsOfType<Attraction>().Select(a => a.transform.position).Concat(life.Select(q => V3(q.x, q.y))).ToList(); if (Rings.TryGetValue(grounds.id, out var g)) stops.AddRange(g.Select(q => V3(q.x, q.y))); int cut = 0, gone = 0; var seen = new HashSet<Transform>();
        foreach (var c in Object.FindObjectsOfType<MeshRenderer>().Where(c => c.enabled && c.name.StartsWith("Rock"))) { var t = c.transform; while (t.parent && t.parent.name.StartsWith("Rock")) t = t.parent; if (!seen.Add(t)) continue; var b = c.bounds; if (b.size.y < .7f) continue; foreach (var s in stops) { if (!Hides(b, s)) continue; float want = .5f + Mathf.Max(0, b.min.z - s.z) * .36f, foot = Y(b.center.x, b.center.z), high = b.max.y - foot, k = (s.y + want - foot) / Mathf.Max(.1f, high); if (k < .3f || lasting) { t.gameObject.SetActive(false); gone++; break; } var mid = new Vector3(b.center.x, foot, b.center.z); t.position = mid + (t.position - mid) * k; t.localScale *= k; cut++; Physics.SyncTransforms(); b = c.bounds; } }
        Physics.SyncTransforms(); Debug.Log($"[RPG] {grounds.id}: {cut} rocks lowered and {gone} put away in front of {stops.Count} places");
    }
    /// After it is measured: is this place hidden by a rock on the near side?
    static bool Shut(Vector3 at) => Staged(P2(at.x, at.z), .5f) || Ringed(P2(at.x, at.z)) || Physics.OverlapBox(at + new Vector3(0, 1.6f, 3.6f), new Vector3(1.4f, 1.1f, 2.8f)).Any(c => c.name.StartsWith("Rock") && Hides(c.bounds, at));
}
