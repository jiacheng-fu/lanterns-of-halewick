using System.Collections.Generic; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using Random = UnityEngine.Random;

/// What makes the Long Strand a shore and not a yellow field: the line the last tide left, what grows in salt, what the sea has brought and what people have done with it.
/// The pictures are on one small sheet (Tools/make_strand_growth.py). Nothing here stands on a way.
public static partial class WorldBuilder
{
    enum Gr { MarA, MarB, MarC, Holly, Thrift, Kale, Kelp, Wrack, Cotton, Mussel, Star, Bone, Drift, Pale, Float, Buoy, PoolA, PoolB, Flat, Net }
    static readonly Color Bright = Color.white, Rust = C(.5f, .33f, .25f), Grey = C(.86f, .86f, .88f), Tarry = C(.3f, .28f, .3f), Dry = C(.8f, .84f, .66f);
    static Material growthMat; static Material GrowthMat { get { const string p = "Assets/RPG/World/StrandGrowth.mat"; if (!growthMat) growthMat = AssetDatabase.LoadAssetAtPath<Material>(p); if (!growthMat) { growthMat = new Material(Shader.Find("RPG/Strand Growth")); AssetDatabase.CreateAsset(growthMat, p); } growthMat.shader = Shader.Find("RPG/Strand Growth"); growthMat.mainTexture = Resources.Load<Texture2D>("Fx/strand_growth"); EditorUtility.SetDirty(growthMat); return growthMat; } }
    static Material StrandSeaMat { get { var m = WaterMat("StrandSea", new Color(.3f, .7f, .68f, .56f), new Color(.05f, .25f, .38f, .97f), 3, .42f); m.shader = Shader.Find("RPG/Strand Sea"); m.SetFloat("_Surf", 1); EditorUtility.SetDirty(m); return m; } }
    static Weed shore;

    /// One mesh per 30 metre patch, as a Dresser, but it can bend in the wind, take a tint, follow the ground and make round things.
    class Weed
    {
        readonly Dictionary<Vector2Int, (List<Vector3> v, List<Vector3> n, List<Vector2> u, List<Color> c, List<int> t)> parts = new Dictionary<Vector2Int, (List<Vector3>, List<Vector3>, List<Vector2>, List<Color>, List<int>)>(); public bool one; public int quads;
        static Rect Cell(Gr g) { int i = (int)g; const float e = .0012f; return i < 16 ? new Rect(i % 8 / 8f + e, 1 - (i / 8 + 1) / 4f + e * 2, 1 / 8f - e * 2, 1 / 4f - e * 4) : new Rect((i - 16) / 4f + e, e * 2, 1 / 4f - e * 2, .5f - e * 4); }
        void Four(Gr g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd, Color low, Color high, Rect? of = null)
        {
            var key = one ? default : new Vector2Int(Mathf.FloorToInt((a.x + c.x) / 60), Mathf.FloorToInt((a.z + c.z) / 60)); if (!parts.TryGetValue(key, out var p)) parts[key] = p = (new List<Vector3>(), new List<Vector3>(), new List<Vector2>(), new List<Color>(), new List<int>()); int i = p.v.Count; var r = Cell(g); if (of is Rect o) r = new Rect(r.x + o.x * r.width, r.y + o.y * r.height, o.width * r.width, o.height * r.height); quads++;
            p.v.AddRange(new[] { a, b, c, d }); p.n.AddRange(new[] { na.normalized, nb.normalized, nc.normalized, nd.normalized }); p.u.AddRange(new[] { new Vector2(r.x, r.y), new Vector2(r.xMax, r.y), new Vector2(r.xMax, r.yMax), new Vector2(r.x, r.yMax) }); p.c.AddRange(new[] { low, low, high, high }); p.t.AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 });
        }
        static Color Still(Color c) { c.a = 0; return c; } static Color Loose(Color c, float a) { c.a = a; return c; }
        /// A plant that stands up and looks at you.
        public void Tuft(Gr g, Vector3 at, float s, Color c, float sway = 1, float yaw = 0) { var r = Quaternion.Euler(0, yaw, 0) * Vector3.right * s * .5f * (Mathf.Repeat(at.x * 3.7f + at.z, 1) < .5f ? -1 : 1); var u = new Vector3(0, s, -.16f * s); var n = Vector3.up + Vector3.forward * .35f; at += Vector3.down * .05f * s; Four(g, at - r, at + r, at + r + u, at - r + u, n, n, n, n, Still((g <= Gr.MarC && c == Bright ? Dry : g == Gr.Holly ? c * .8f : c) * .82f), Loose(g <= Gr.MarC && c == Bright ? Dry : g == Gr.Holly ? c * .8f : c, sway)); }
        /// Something flat that lies on the ground and follows it.
        public void Lay(Gr g, Vector3 at, float w, float d, float yaw, Color c, float up = .05f, int n = 1, bool level = false)
        {
            c = Still(c); var q = Quaternion.Euler(0, yaw, 0); Vector3 P(float a, float b) { var p = at + q * new Vector3((a - .5f) * w, 0, (b - .5f) * d); if (!level) p.y = Y(p.x, p.z); p.y += up; return p; } var td = ter.terrainData; var no = level ? Vector3.up : td.GetInterpolatedNormal(at.x / td.size.x, at.z / td.size.z);
            for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) { float a = (float)i / n, b = (float)j / n, e = 1f / n; Four(g, P(a, b), P(a + e, b), P(a + e, b + e), P(a, b + e), no, no, no, no, c, c, new Rect(a, b, e, e)); }
        }
        /// A round thing that gets thinner: a trunk, a rib, a jaw.
        public void Limb(Gr g, Vector3[] at, float from, float to, Color c, int sides = 6)
        {
            c = Still(c); int n = at.Length; var side = new Vector3[n]; var up = new Vector3[n]; for (int i = 0; i < n; i++) { var d = (at[Mathf.Min(i + 1, n - 1)] - at[Mathf.Max(i - 1, 0)]).normalized; side[i] = Vector3.Cross(d, Mathf.Abs(d.y) > .9f ? Vector3.forward : Vector3.up).normalized; up[i] = Vector3.Cross(side[i], d); if (i > 0 && Vector3.Dot(side[i], side[i - 1]) < 0) { side[i] = -side[i]; up[i] = -up[i]; } }
            Vector3 O(int i, int k) { float a = k * Mathf.PI * 2 / sides; return side[i] * Mathf.Cos(a) + up[i] * Mathf.Sin(a); } float R(int i) => Mathf.Lerp(from, to, i / (n - 1f)); for (int i = 0; i < n - 1; i++) for (int k = 0; k < sides; k++) { Vector3 a = O(i, k), b = O(i, k + 1), e = O(i + 1, k), f = O(i + 1, k + 1); Four(g, at[i] + a * R(i), at[i + 1] + e * R(i + 1), at[i + 1] + f * R(i + 1), at[i] + b * R(i), a, e, f, b, c, c, new Rect(0, (float)k / sides, 1, 1f / sides)); }
            foreach (int i in new[] { 0, n - 1 }) if (R(i) > .06f) for (int k = 0; k < sides; k += 2) { var d = (at[i] - at[i == 0 ? 1 : n - 2]).normalized; Four(g, at[i], at[i] + O(i, k) * R(i), at[i] + O(i, k + 1) * R(i), at[i] + O(i, k + 2) * R(i), d, d, d, d, c * .7f, c * .7f, new Rect(0, 0, .3f, .3f)); }
        }
        /// A plank, a post or a beam from one place to another.
        public void Beam(Gr g, Vector3 a, Vector3 b, float w, float h, Color c)
        {
            c = Still(c); var d = (b - a).normalized; var r = Vector3.Cross(Mathf.Abs(d.y) > .9f ? Vector3.forward : Vector3.up, d).normalized * w / 2; var u = Vector3.Cross(d, r.normalized) * h / 2; float o = Mathf.Repeat(a.x * 1.7f + a.y * 2.3f + a.z, .7f), l = Mathf.Min(1, (b - a).magnitude / 1.6f); var cut = new Rect(0, o, l, .28f);
            void Side(Vector3 x, Vector3 y) => Four(g, a + x - y, b + x - y, b + x + y, a + x + y, x, x, x, x, c, c, cut); Side(r, u); Side(-r, u); Side(u, r); Side(-u, r); foreach (var (p, n) in new[] { (a, -d), (b, d) }) Four(g, p - r - u, p + r - u, p + r + u, p - r + u, n, n, n, n, c * .8f, c * .8f, new Rect(0, o, .16f, .16f));
        }
        /// A picture stretched between two posts, or a fence that goes with the ground.
        public void Sheet(Gr g, Vector3 a, Vector3 b, float h, Color c, float sway = 0, float from = 0) { var n = Vector3.Cross(Vector3.up, b - a); if (n.z < 0) n = -n; Four(g, a + Vector3.up * from, b + Vector3.up * from, b + Vector3.up * (from + h), a + Vector3.up * (from + h), n, n, n, n, Loose(c, sway), Still(c)); }
        public void Ball(Gr g, Vector3 at, float s, Color c) { Tuft(g, at, s, c, 0); }
        /// Wet kelp in a tangle.
        public void Tangle(Vector3 at, float s = 1) { for (int q = 0; q < 3; q++) Lay(q == 2 ? Gr.Wrack : Gr.Kelp, at + new Vector3(Random.Range(-.3f, .3f), 0, Random.Range(-.2f, .2f)) * s, s * Random.Range(.7f, 1), s * Random.Range(.6f, .9f), Random.Range(0, 360f), Bright * Random.Range(.8f, 1.1f), .05f + q * .012f + Mathf.Max(0, at.y - Y(at.x, at.z))); }
        public GameObject Finish(string name)
        {
            GameObject g = null; foreach (var kv in parts) { var me = new Mesh { name = name, indexFormat = kv.Value.v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 }; me.SetVertices(kv.Value.v); me.SetNormals(kv.Value.n); me.SetUVs(0, kv.Value.u); me.SetColors(kv.Value.c); me.SetTriangles(kv.Value.t, 0); me.RecalculateBounds(); g = new GameObject(one ? name : name + " " + kv.Key, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(root); g.GetComponent<MeshFilter>().sharedMesh = me; g.GetComponent<MeshRenderer>().sharedMaterial = GrowthMat; }
            parts.Clear(); return g;
        }
    }

    // ---------------------------------------------------------------- helpers
    /// Where the ground first gets as low as this on the way out to sea.
    static float StrandLine(float z, float y, float from = 104) { float x = from; while (x < 200 && Y(x, z) > y) x += .25f; return x; }
    static bool StrandFree(Vector2 p, float r) => StrandWay(p) > r + 1.7f && !StrandKeep.Any(k => (new Vector2(k.x, k.y) - p).magnitude < k.z + r) && !Crowded(p, r);
    static bool Crowded(Vector2 p, float r) => strandTaken.Any(k => (new Vector2(k.x, k.y) - p).magnitude < k.z + r); static readonly List<Vector3> strandTaken = new List<Vector3>();
    /// Places that belong to somebody: people, bells, things to find, puzzles.
    static readonly Vector3[] StrandKeep = { new Vector3(141.4f, 280.4f, 3), new Vector3(133.4f, 249.6f, 3), new Vector3(140.4f, 166, 3), new Vector3(178.4f, 163, 2.4f), new Vector3(130.6f, 79.4f, 3), new Vector3(136.4f, 253.4f, 2.6f), new Vector3(73.4f, 68.6f, 2.4f), new Vector3(143, 278.2f, 2.4f), new Vector3(80.4f, 67.4f, 2.4f), new Vector3(151.6f, 281, 6), new Vector3(143, 238, 9), new Vector3(143, 250, 5), new Vector3(143, 226, 5), new Vector3(137, 71, 9), new Vector3(64, 221, 15), new Vector3(137, 108, 7.5f), new Vector3(44, 132, 9), new Vector3(42, 121, 5), new Vector3(29, 187, 2), new Vector3(90, 287, 2), new Vector3(177, 211, 2.2f), new Vector3(184, 158, 8), new Vector3(80, 62, 9), new Vector3(110, 305, 7), new Vector3(100, 15, 7) };
    /// A thing of its own place; says so in the log if somebody has to walk through it.
    static Vector3 StrandAt(string what, float x, float z, float r) { float w = StrandWay(P2(x, z)); if (w < r + 1.2f) Debug.Log($"[RPG] WARN {what} at {x}, {z} is {w:0.0} m from the way"); strandTaken.Add(new Vector3(x, z, r)); return V3(x, z); }
    static void StrandBirds(string kind, float near, params Vector3[] at) { if (at.Length == 0) return; var g = new GameObject("Colony " + kind); g.transform.SetParent(root); g.transform.position = at.Aggregate(Vector3.zero, (a, b) => a + b) / at.Length; var c = g.AddComponent<StrandColony>(); c.kind = kind; c.at = at; c.near = near; c.swims = kind == "seal"; }
    /// The top of whatever stands here.
    static bool StrandTop(float x, float z, out Vector3 p) { p = default; if (!Physics.Raycast(new Vector3(x, 40, z), Vector3.down, out var h, 60, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) || h.collider is TerrainCollider || h.normal.y < .6f) return false; p = h.point; return true; }
    static void Trunk(Weed w, Vector3 at, float len, float r, float yaw, Color c, bool solid = true)
    {   // a tree that has been to sea: no bark, no twigs, and what is left of its roots
        var d = Quaternion.Euler(0, yaw, 0) * Vector3.right; Vector3 G(float t) { var p = at + d * (t - .5f) * len; p.y = Y(p.x, p.z) + r * .55f + Mathf.Sin(t * 3 + yaw) * .06f; return p; } w.Limb(Gr.Drift, new[] { G(0), G(.3f), G(.62f), G(1) }, r, r * .5f, c, 7); var foot = G(0); for (int i = 0; i < 5; i++) { var o = Quaternion.AngleAxis(i * 72 + yaw, d) * Vector3.up; w.Limb(Gr.Drift, new[] { foot + d * .15f, foot - d * .25f + o * r * 1.3f, foot - d * .4f + o * r * 2.3f }, r * .42f, .03f, c * .92f, 4); }
        var stub = G(.55f); w.Limb(Gr.Drift, new[] { stub, stub + Vector3.up * .5f + d * .3f, stub + Vector3.up * .8f + d * .75f }, r * .34f, .04f, c, 4); if (solid) { var b = Block(at + Vector3.down * .3f, new Vector3(len * .96f, 1.1f, r * 2.1f)); b.transform.rotation = Quaternion.LookRotation(Vector3.Cross(d, Vector3.up)); }
    }
    static void Pots(Dresser k, Weed w, Vector3 at, int n)
    {   // shrimp pots, with their floats
        for (int i = 0; i < n; i++) { var p = at + new Vector3(i % 3 * .86f + i / 3 * .4f, i / 3 * .5f, 0); if (i < 3) p.y = Y(p.x, p.z) - .03f; k.Box(Bit.Basket, Bit.Basket, p, .8f, .3f, .56f, Vector3.forward); k.Box(Bit.Basket, Bit.Basket, p + Vector3.up * .3f, .6f, .16f, .44f, Vector3.forward); k.Box(Bit.Rope, Bit.Rope, p + Vector3.up * .46f, .16f, .06f, .16f, Vector3.forward); } w.Ball(Gr.Buoy, at + new Vector3(-.55f, 0, .3f), .42f, Bright); w.Ball(Gr.Float, at + new Vector3(1.1f, 0, .55f), .34f, Bright); Block(at + new Vector3(.86f, -.1f, 0), new Vector3(2.7f, 1, .7f));
    }
    static void NetRack(Weed w, float x, float z, int n)
    {   // nets to dry, and you can see through them
        for (int i = 0; i <= n; i++) { var p = V3(x + i * 3.1f, z); w.Beam(Gr.Drift, p + Vector3.down * .3f, p + new Vector3(.05f, 2.25f, 0), .15f, .15f, Bright); w.Beam(Gr.Drift, p + new Vector3(0, -.2f, -.8f), p + new Vector3(0, 1.5f, 0), .1f, .1f, Grey * .9f); if (i == n) continue; var q = V3(x + (i + 1) * 3.1f, z); w.Sheet(Gr.Net, p + Vector3.up * .3f, q + Vector3.up * .3f, 2, i % 2 == 0 ? Bright : C(.95f, .8f, .66f), .25f); } Block(V3(x + n * 1.55f, z), new Vector3(n * 3.1f + .2f, 1.4f, .3f));
    }
    static void PoolAt(Weed w, float x, float z, float s, int seed)
    {   // water the sea has forgotten, with the people who live in it
        var at = StrandAt("a pool", x, z, s * .6f); if (seed == 7) at.y += .035f; w.Lay(Gr.Flat, at + new Vector3(-s * .5f, 0, -s * .36f), s * .9f, s * .7f, seed * 40, C(1, .97f, .92f), .05f); w.Lay(Gr.Flat, at + new Vector3(s * .52f, 0, s * .2f), s * .8f, s * .6f, seed * 70 + 90, C(.9f, .9f, .9f), .055f); w.Lay(seed % 2 == 0 ? Gr.PoolA : Gr.PoolB, at, s, s * .84f, seed * 53, Bright, .075f, 2); for (int i = 0; i < 4; i++) { float a = seed + i * 1.7f; w.Lay(i % 2 == 0 ? Gr.Mussel : Gr.Wrack, at + new Vector3(Mathf.Cos(a) * s * .62f, 0, Mathf.Sin(a) * s * .5f), .7f, .6f, a * 50, Bright, .085f); }
    }
    static void SandFence(Weed w, params Vector2[] line)
    {   // palings, to make the wind drop what it carries
        for (int i = 1; i < line.Length; i++) { var a = line[i - 1]; var b = line[i]; int n = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / 1.5f)); for (int j = 0; j < n; j++) { var p = Vector2.Lerp(a, b, (float)j / n); var q = Vector2.Lerp(a, b, (j + 1f) / n); if (StrandWay((p + q) / 2) < 2.6f) continue; if (H(i, j, 91) < .12f) continue; w.Sheet(Gr.Pale, V3(p.x, p.y) + Vector3.down * .15f, V3(q.x, q.y) + Vector3.down * .15f, .95f + H(j, i, 92) * .15f, Bright); var m = (p + q) / 2; var c = Block(V3(m.x, m.y) + Vector3.down * .1f, new Vector3((q - p).magnitude, .95f, .16f)); c.transform.rotation = Quaternion.LookRotation(Vector3.Cross(new Vector3(q.x - p.x, 0, q.y - p.y), Vector3.up)); } }
    }

    // ---------------------------------------------------------------- the whole of it
    static void StrandAlive(Region r)
    {
        var old = Random.state; Random.InitState(1207); strandTaken.Clear(); var w = shore; var k = new Dresser(); var f = Vector3.forward; Physics.SyncTransforms();
        StrandBare(); StrandWhale(w); StrandArch(w); StrandCamps(w, k); StrandTides(w); StrandSets(w, k, r); StrandWrack(w); StrandCovered(w, k, r); StrandStones(r, w, k);
        // people who can fly
        var perch = new List<Vector3>(); foreach (var o in Object.FindObjectsOfType<MeshRenderer>()) { var t = Veil.Root(o.transform); if (!t.name.StartsWith("Rock") || o.bounds.center.x < 118 || o.bounds.center.z > 176 || o.bounds.max.y < 5.4f) continue; var c = o.bounds.center; if (StrandTop(c.x + (H((int)c.x, (int)c.z, 5) - .5f) * .8f, c.z, out var p) && perch.All(q => (q - p).sqrMagnitude > 2)) perch.Add(p); }
        foreach (var g in perch.GroupBy(p => Mathf.FloorToInt(p.z / 26))) StrandBirds("gull", 4, g.Take(7).ToArray()); foreach (float z in new[] { 297f, 219 }) { float x = StrandShore(150, z) - 9; StrandBirds("gull", 4.5f, Enumerable.Range(0, 3).Select(i => new Vector3(x + 6.66f + i * 2.96f, Mathf.Max(Mathf.Max(Y(x + 6.66f + i * 2.96f, z), 2.6f) + .95f, 4.7f) + .12f, z)).ToArray()); }
        k.Finish("Shore works"); w.Finish("Shore growth"); Debug.Log($"[RPG] strand: {w.quads} squares of growth, {k.quads} of works, {perch.Count} perches"); Random.state = old;
        var m = Particles("Night sea mist", root, new Vector3(150, 5.6f, 190), new Color(.62f, .74f, .84f, .13f), 5, 13, 11, .25f, new Vector3(46, .6f, 230), .01f, 70, .15f); m.GetComponent<ParticleSystemRenderer>().sharedMaterial = SmokeMat; m = Particles("Sea spray", root, new Vector3(150, 5, 60), new Color(.95f, .98f, 1, .32f), 10, 1.6f, .28f, .5f, new Vector3(20, .3f, 100), .9f, 40, .3f); m.GetComponent<ParticleSystemRenderer>().sharedMaterial = SmokeMat;
    }
    /// No lawn on the beach.
    static void StrandBare() { var td = ter.terrainData; int w = td.detailWidth, h = td.detailHeight; for (int l = 0; l < td.detailPrototypes.Length; l++) { var d = td.GetDetailLayer(0, 0, w, h, l); for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { if (d[j, i] == 0) continue; float x = (i + .5f) / w * td.size.x, z = (j + .5f) / h * td.size.z; if (x > StrandGreen(z) + 3) d[j, i] = 0; } td.SetDetailLayer(0, 0, l, d); } }

    /// She came ashore the winter before the ship did, and it took longer for people to stop talking about her.
    static void StrandWhale(Weed w)
    {
        const float yaw = 24, Len = 12; var mid = StrandAt("the whale", 161.5f, 249.5f, 6.4f); var d = Quaternion.Euler(0, yaw, 0) * Vector3.left; var s = Vector3.Cross(Vector3.up, d); var bone = C(1, .98f, .94f); Vector3 G(float t) { var p = mid + d * (t - .5f) * Len; p.y = Y(p.x, p.z) + .12f; return p; }
        for (int i = 0; i < 22; i++) { float t = .24f + i * .0355f, q = Mathf.Lerp(1, .3f, i / 21f); var p = G(t); p.y += Mathf.Sin(i * 1.3f) * .04f; w.Limb(Gr.Bone, new[] { p - d * .15f, p + d * .15f }, .19f * q, .17f * q, bone, 6); w.Beam(Gr.Bone, p, p + Vector3.up * .62f * q - d * .12f, .07f, .16f * q, bone); w.Beam(Gr.Bone, p - s * .5f * q, p + s * .5f * q, .14f * q, .06f, bone * .94f); }
        for (int i = 0; i < 8; i++) foreach (int e in new[] { -1, 1 }) { if (e > 0 && i == 5 || e < 0 && i == 2) continue; float t = .27f + i * .062f, big = Mathf.Sin(Mathf.PI * (.24f + i * .085f)), wide = 1.5f * big, high = 2.75f * big, fall = H(i, e + 2, 61) * .22f; var p = G(t); var c = new Vector3[6]; for (int j = 0; j < 6; j++) { float a = j / 5f * 2.35f; c[j] = p + s * e * (Mathf.Sin(a) * wide + fall * j * .2f) + Vector3.up * high * (1 - Mathf.Cos(a)) * .56f - d * j * .09f; } w.Limb(Gr.Bone, c, .12f, .045f, bone * (.9f + H(i, e + 5, 7) * .14f), 5); }
        var h = G(.2f); w.Limb(Gr.Bone, new[] { h + Vector3.up * .32f, h + Vector3.up * .5f - d * .7f, h + Vector3.up * .36f - d * 1.7f, h + Vector3.up * .06f - d * 3.2f }, .62f, .1f, bone, 8); foreach (int e in new[] { -1, 1 }) w.Limb(Gr.Bone, new[] { h + s * e * .75f, h + s * e * 1.15f - d * 1.4f, h + s * e * .5f - d * 3.4f + Vector3.up * .05f }, .15f, .07f, bone * .92f, 5);
        void Hold(float t, Vector3 size) { var b = Block(G(t) + Vector3.down * .4f, size); b.transform.rotation = Quaternion.LookRotation(s); } Hold(.49f, new Vector3(6, 1.7f, 2.5f)); Hold(.86f, new Vector3(3.2f, 1, .8f)); Hold(.08f, new Vector3(3.4f, 1.3f, 2)); for (int i = 0; i < 6; i++) w.Lay(i % 2 == 0 ? Gr.Wrack : Gr.Kelp, mid + d * Random.Range(-5f, 5) + s * Random.Range(-1.5f, 1.5f), 1, .8f, i * 63, Bright);
        StrandBirds("gull", 4.5f, h + Vector3.up * .95f - d * .6f, G(.6f) + s * 2.4f, G(.75f) - s * 1.7f, G(.93f) + s * 1.3f); Note(h + s * 2.2f + Vector3.up * .7f, "Look at the bones", "The bones", "A whale, a long time ago. Someone has scratched a height on the longest rib for every child in Smokewrack. The last mark is higher than you are, and says \"Josper, on tiptoe\".");
    }
    /// The jaw of her stands over the way, as the villages of whalers have it. You go under it to go north.
    static void StrandArch(Weed w)
    {
        var c = V3(129.4f, 212); foreach (int e in new[] { -1, 1 }) { var p = new Vector3[8]; for (int i = 0; i < 8; i++) { float t = i / 7f; p[i] = c + new Vector3(e * (3.2f * Mathf.Cos(t * Mathf.PI / 2 * .96f) + .5f * Mathf.Sin(t * Mathf.PI)), -.5f + 5.7f * Mathf.Sin(t * Mathf.PI / 2), 0); } w.Limb(Gr.Bone, p, .3f, .13f, C(1, .97f, .92f), 7); var foot = V3(c.x + e * 3.3f, c.z); for (int i = 0; i < 6; i++) { var o = Quaternion.Euler(0, i * 60 + e * 20, 0) * Vector3.forward * .5f; w.Beam(Gr.Bone, foot + o + Vector3.down * .2f - Vector3.right * .2f, foot + o + Vector3.down * .1f + Vector3.right * .2f, .4f, .5f + H(i, e + 3, 5) * .2f, C(.5f, .5f, .54f)); } Block(foot, new Vector3(1.1f, 1.6f, 1.1f)); w.Tuft(Gr.Thrift, foot + new Vector3(e * .4f, 0, .75f), .6f, Bright); w.Tuft(Gr.MarB, foot + new Vector3(e * 1, 0, -.3f), 1.3f, Bright); }
        w.Ball(Gr.Float, c + new Vector3(-.35f, 4.35f, .1f), .5f, Bright); w.Ball(Gr.Buoy, c + new Vector3(.3f, 4.05f, .1f), .44f, Bright); w.Beam(Gr.Drift, c + new Vector3(-.35f, 4.8f, 0), c + new Vector3(-.35f, 5.2f, 0), .03f, .03f, Tarry); w.Beam(Gr.Drift, c + new Vector3(.3f, 4.45f, 0), c + new Vector3(.3f, 5.2f, 0), .03f, .03f, Tarry);
    }
    /// Where people work: the boat builder by the gate, the shrimper, the comber in his lean-to, the kelp burners' beach fire and the slip under the camp.
    static void StrandCamps(Weed w, Dresser k)
    {
        var f = Vector3.forward;
        {   // a boat with her keel in the air, the tar on the fire, and planks on the trestles
            var c = StrandAt("the boat yard", 128, 298, 4.2f); var b = c + new Vector3(1.6f, 0, -1.4f); b.y = Y(b.x, b.z); const int N = 6; var rim = new Vector3[2, N]; var keel = new Vector3[N]; for (int i = 0; i < N; i++) { float t = i / (N - 1f), h = Mathf.Sin(Mathf.PI * Mathf.Lerp(.14f, 1, t)); keel[i] = b + new Vector3((t - .5f) * 5, .3f + .75f * Mathf.Sqrt(Mathf.Max(0, h)), 0); for (int e = 0; e < 2; e++) rim[e, i] = b + new Vector3((t - .5f) * 5.2f, .3f + .12f * Mathf.Abs(t - .5f), (e * 2 - 1) * 1.02f * Mathf.Sqrt(Mathf.Max(0, h))); }
            for (int i = 0; i < N - 1; i++) for (int e = 0; e < 2; e++) { Vector3 M(int j, float q) => Vector3.Lerp(rim[e, j], keel[j], q) + new Vector3(0, .24f, (e * 2 - 1) * .16f) * Mathf.Sin(q * Mathf.PI); for (int q = 0; q < 3; q++) w.Beam(Gr.Drift, M(i, (q + .5f) / 3), M(i + 1, (q + .5f) / 3), .1f, .44f, q == 0 ? C(.94f, .9f, .82f) : q == 1 ? C(.36f, .33f, .34f) : i < 3 ? C(.46f, .42f, .42f) : C(.95f, .74f, .56f)); } for (int i = 0; i < N - 1; i++) w.Beam(Gr.Drift, keel[i], keel[i + 1], .14f, .2f, C(.94f, .9f, .82f)); foreach (float x in new[] { -1.5f, 1.5f }) w.Beam(Gr.Drift, b + new Vector3(x, .15f, -1.2f), b + new Vector3(x, .15f, 1.2f), .24f, .34f, Grey); Block(b, new Vector3(5, 1.2f, 2));
            var t0 = V3(c.x - 2.6f, c.z + .8f); foreach (float x in new[] { -.9f, .9f }) foreach (int e in new[] { -1, 1 }) w.Beam(Gr.Drift, t0 + new Vector3(x + e * .06f, -.1f, e * .34f), t0 + new Vector3(x, .78f, 0), .08f, .08f, Grey); for (int i = 0; i < 3; i++) w.Beam(Gr.Drift, t0 + new Vector3(-1.4f, .84f + i * .06f, (i - 1) * .22f), t0 + new Vector3(1.4f + i * .2f, .84f + i * .06f, (i - 1) * .2f), .22f, .05f, C(1, .84f, .66f)); Block(t0, new Vector3(2.8f, 1, .8f));
            var p = V3(c.x + .2f, c.z + 2.2f); w.Limb(Gr.Bone, new[] { p + Vector3.up * .42f, p + Vector3.up * .86f }, .36f, .42f, Tarry * .8f, 9); foreach (int e in new[] { 0, 1, 2 }) w.Beam(Gr.Drift, p + Quaternion.Euler(0, e * 120, 0) * f * .42f, p + Vector3.up * .5f, .07f, .07f, Tarry); for (int i = 0; i < 9; i++) k.Box(Bit.Stone, Bit.Stone, p + Quaternion.Euler(0, i * 40, 0) * f * .66f + Vector3.down * .06f, .34f, .24f, .26f, Quaternion.Euler(0, i * 40, 0) * f); Flame(root, p + Vector3.up * .12f, .5f); Glowing(p + Vector3.up * .9f, 7, 1.5f); Smoke(p + Vector3.up * .9f); Block(p, new Vector3(1.3f, 1, 1.3f));
        }
        // what you see first: the beach has been used, and by people who will be back
        Trunk(w, StrandAt("the first trunk", 103.6f, 292.4f, 2.4f), 4.2f, .36f, -14, Bright); w.Tuft(Gr.MarC, V3(101.6f, 291.6f), 1.8f, Bright); w.Tuft(Gr.MarA, V3(102.6f, 291.3f), 1.5f, Bright); w.Tuft(Gr.Holly, V3(105.4f, 293.6f), .9f, Bright, .3f); w.Ball(Gr.Buoy, V3(104.2f, 293.5f), .46f, Bright); w.Lay(Gr.Net, V3(102.2f, 294.2f), 1.8f, 1.5f, 24, Bright, .06f); Pots(k, w, StrandAt("the first pots", 121.2f, 291.6f, 1.6f), 4); w.Tuft(Gr.MarB, V3(120.4f, 290.8f), 1.5f, Bright); w.Tuft(Gr.MarC, V3(123.8f, 291.2f), 1.7f, Bright); w.Tuft(Gr.Holly, V3(123.4f, 292.6f), .8f, Bright, .3f); SandFence(w, P2(97.6f, 299), P2(102, 300.4f), P2(105.6f, 299.6f));
        Pots(k, w, StrandAt("the shrimp pots", 137.4f, 272.6f, 1.7f), 5); NetRack(w, 138, 269, 2); strandTaken.Add(new Vector3(141, 269, 3.4f)); NetRack(w, 119, 176, 2); strandTaken.Add(new Vector3(122, 176, 3.4f));
        {   // the comber: a roof of wreck planks, a lamp, and everything he has ever found
            var c = StrandAt("the comber's lean-to", 119.4f, 214.6f, 3); Vector3 P(float x, float y, float z) => new Vector3(c.x + x, c.y + y, c.z + z); foreach (float x in new[] { -1.7f, 0, 1.7f }) w.Limb(Gr.Drift, new[] { P(x, -.3f, .8f), P(x + .08f, 1, .78f), P(x, 2.05f, .8f) }, .1f, .08f, Bright, 5); foreach (float x in new[] { -1.7f, 1.7f }) w.Limb(Gr.Drift, new[] { P(x, -.3f, -1.1f), P(x, 1.35f, -1.1f) }, .1f, .08f, Bright, 5); w.Beam(Gr.Drift, P(-1.95f, 2.08f, .8f), P(1.95f, 2.08f, .8f), .14f, .14f, Grey); w.Beam(Gr.Drift, P(-1.95f, 1.4f, -1.1f), P(1.95f, 1.4f, -1.1f), .14f, .14f, Grey);
            for (int i = 0; i < 9; i++) { float x = -1.85f + i * .46f, o = H(i, 4, 71) * .3f; w.Beam(Gr.Drift, P(x, 1.36f - o * .1f, -1.35f - o), P(x + .05f, 2.24f, 1.1f + o * .6f), .42f, .05f, new[] { C(.8f, .8f, .86f), C(.54f, .68f, .7f), C(.95f, .8f, .66f), C(.72f, .5f, .42f) }[i % 4]); } for (int i = 0; i < 6; i++) w.Beam(Gr.Drift, P(-1.8f, .12f + i * .2f, -1.15f), P(1.8f, .12f + i * .2f, -1.15f), .05f, .18f, Grey * (.72f + H(i, 2, 3) * .2f));
            k.Box(Bit.Cloth, Bit.RedCloth, P(-.7f, .05f, -.5f), 1.5f, .22f, .7f, f); k.Box(Bit.Wood, Bit.Wood, P(1.1f, 0, -.6f), .8f, .5f, .6f, f); w.Ball(Gr.Float, P(.95f, .48f, -.5f), .34f, Bright); w.Ball(Gr.Float, P(1.3f, .48f, -.45f), .26f, C(.8f, 1, .9f)); foreach (var (x, y, g) in new[] { (-1.5f, 1.45f, Gr.Buoy), (-1.05f, 1.6f, Gr.Float), (-.5f, 1.5f, Gr.Star), (.45f, 1.56f, Gr.Float), (.95f, 1.44f, Gr.Buoy) }) { w.Ball(g, P(x, y, .9f), g == Gr.Star ? .4f : .3f, Bright); w.Beam(Gr.Drift, P(x, y + .25f, .88f), P(x, 2.05f, .88f), .02f, .02f, Tarry); } k.Box(Bit.Clay, Bit.Clay, P(1.5f, 1.35f, .92f), .2f, .26f, .2f, f); Glowing(P(1.5f, 1.4f, 1.15f), 8, 1.6f); Trunk(w, V3(c.x - .2f, c.z + 2.7f), 2.2f, .2f, 8, Bright); Block(P(0, 0, -.4f), new Vector3(3.7f, 2, 1.7f)); w.Lay(Gr.Net, V3(c.x + 3, c.z - .4f), 1.8f, 1.6f, 30, Bright, .06f);
        }
        {   // her anchor, where it let go
            var c = StrandAt("the anchor", 139.5f, 218, 1.6f); Vector3 P(float x, float y) => c + new Vector3(x + y * .34f, y, -y * .1f); w.Beam(Gr.Bone, P(0, -.4f), P(0, 2.5f), .2f, .2f, Rust); w.Beam(Gr.Drift, P(-.95f, 2.1f), P(.95f, 2.1f), .2f, .2f, Grey * .8f); for (int e = -1; e < 2; e += 2) { w.Limb(Gr.Bone, new[] { P(0, .05f), P(e * .55f, .12f), P(e * 1.05f, .5f), P(e * 1.25f, .85f) }, .13f, .08f, Rust, 6); w.Beam(Gr.Bone, P(e * 1.02f, .7f), P(e * 1.36f, .95f), .4f, .06f, Rust); } for (int i = 0; i < 10; i++) { var o = P(0, 2.55f) + new Vector3(Mathf.Sin(i * .63f) * .2f, .15f + Mathf.Cos(i * .63f) * .2f, 0); w.Beam(Gr.Bone, o, P(0, 2.55f) + new Vector3(Mathf.Sin((i + 1) * .63f) * .2f, .15f + Mathf.Cos((i + 1) * .63f) * .2f, 0), .06f, .06f, Rust); } for (int i = 0; i < 16; i++) { var o = V3(c.x + 1.2f + i * .3f, c.z + .5f + Mathf.Sin(i * .6f) * .5f) + Vector3.up * .06f; w.Beam(Gr.Bone, o, V3(c.x + 1.44f + i * .3f, c.z + .5f + Mathf.Sin((i + .8f) * .6f) * .5f) + Vector3.up * .06f, i % 2 == 0 ? .17f : .07f, i % 2 == 0 ? .06f : .15f, Rust); } Block(c, new Vector3(1.9f, 1.4f, .6f));
        }
        {   // kelp on the racks, and the pit it goes into
            var c = StrandAt("the kelp fire", 144.5f, 150.5f, 4); for (int q = 0; q < 2; q++) { var a = V3(c.x - 3.6f, c.z - 2.4f + q * 1.7f); for (int i = 0; i < 3; i++) { var p = V3(a.x + i * 1.9f, a.z); w.Beam(Gr.Drift, p + new Vector3(-.3f, -.2f, 0), p + new Vector3(.06f, 1.5f, 0), .09f, .09f, Bright); w.Beam(Gr.Drift, p + new Vector3(.3f, -.2f, 0), p + new Vector3(-.06f, 1.5f, 0), .09f, .09f, Bright); } var u = V3(a.x, a.z) + Vector3.up * 1.42f; var v = V3(a.x + 3.8f, a.z) + Vector3.up * 1.42f; w.Beam(Gr.Drift, u - Vector3.right * .3f, v + Vector3.right * .3f, .1f, .1f, Grey); for (int i = 0; i < 13; i++) { var p = Vector3.Lerp(u, v, (i + .3f) / 13); w.Sheet(Gr.Kelp, p + Vector3.down * 1.02f + Vector3.forward * .08f, p + new Vector3(.5f, -1.02f, .08f), 1.05f, Bright * (.8f + H(i, q, 5) * .4f), .5f); } Block(V3(a.x + 1.9f, a.z), new Vector3(4, 1.4f, .5f)); }
            var o = V3(c.x + 2.6f, c.z - .2f); for (int i = 0; i < 12; i++) { var d = Quaternion.Euler(0, i * 30, 0) * f; k.Box(Bit.Stone, Bit.Stone, o + d * 1.1f + Vector3.down * .08f, .52f, .34f + H(i, 1, 1) * .16f, .4f, d); } for (int i = 0; i < 16; i++) { var d = Random.insideUnitCircle * .8f; k.Puff(Bit.Coal, o + new Vector3(d.x, .16f + (1 - d.magnitude) * .2f, d.y), Vector3.up, .2f); } w.Lay(Gr.Kelp, o, 1.3f, 1, 40, C(.6f, .5f, .5f), .36f, 1, false); Flame(root, o + Vector3.up * .28f, .8f); Glowing(o + Vector3.up * .8f, 8, 1.8f); Smoke(o + Vector3.up * .7f); Block(o, new Vector3(2.7f, .9f, 2.5f)); foreach (float x in new[] { 1.9f, 2.6f }) { k.Box(Bit.Straw, Bit.Straw, V3(o.x + x - .4f, o.z + 1.8f), .5f, .6f, .42f, f); k.Box(Bit.Rope, Bit.Straw, V3(o.x + x - .4f, o.z + 1.8f) + Vector3.up * .56f, .2f, .13f, .18f, f); } Block(V3(o.x + 1.85f, o.z + 1.8f), new Vector3(1.3f, .9f, .5f));
        }
        {   // the slip: skids down to the water, the capstan that hauls, and a boat half way
            float top = 141, z = 97.4f; StrandAt("the slip", 143, z, 3.4f); for (int i = 0; i < 9; i++) { float x = top - 1 + i * .95f; w.Beam(Gr.Drift, V3(x, z - 1) + Vector3.up * .04f, V3(x, z + 1) + Vector3.up * .04f, .24f, .16f, Grey * (.8f + H(i, 2, 9) * .25f)); } var c = V3(top - 3.4f, z); w.Limb(Gr.Drift, new[] { c + Vector3.down * .2f, c + Vector3.up * .5f, c + Vector3.up * 1.05f }, .3f, .22f, Grey, 8); foreach (float a in new[] { 20f, 110 }) { var d = Quaternion.Euler(0, a, 0) * Vector3.right * 1.15f; w.Beam(Gr.Drift, c - d + Vector3.up * .95f, c + d + Vector3.up * .95f, .1f, .1f, Bright); } w.Beam(Gr.Drift, c + Vector3.up * .4f, V3(top + 1.4f, z) + Vector3.up * .5f, .05f, .05f, C(.9f, .76f, .55f)); Block(c, new Vector3(.8f, 1.1f, .8f)); Prop("Boat1", top + 3, z, 92, .85f);
        }
        SandFence(w, P2(118.6f, 246), P2(117.4f, 238), P2(119, 230)); SandFence(w, P2(119.6f, 162), P2(118.4f, 154), P2(119.6f, 146), P2(116.8f, 139)); SandFence(w, P2(73, 246), P2(80, 252), P2(88, 255.4f)); SandFence(w, P2(104, 262), P2(110, 258));
        StrandChapelYard(w);
    }
    /// The village round the chapel, what there is of it: stones that lean, and three houses with fish in them.
    static void StrandChapelYard(Weed w)
    {
        foreach (var (x, z, lean) in new[] { (187.6f, 164.6f, 9f), (189.4f, 163.4f, -14), (191.2f, 162, 6), (189.8f, 160.6f, 22), (191.6f, 158.6f, -7) }) { if (Y(x, z) < 4.4f) continue; var p = V3(x, z); var u = Quaternion.Euler(-6, 0, lean) * Vector3.up; w.Beam(Gr.Bone, p - u * .3f, p + u * .82f, .56f, .16f, C(.56f, .58f, .6f)); w.Beam(Gr.Bone, p + u * .8f, p + u * .98f, .36f, .16f, C(.56f, .58f, .6f)); w.Lay(Gr.Wrack, p + Vector3.forward * .3f, .8f, .5f, lean * 9, Bright, .06f); w.Tuft(Gr.Thrift, p + new Vector3(.35f, 0, .12f), .42f, Bright, .3f); Block(p, new Vector3(.6f, .95f, .25f)); }
        foreach (var (x, z, yaw, n) in new[] { (171f, 139f, 12f, 5), (187.5f, 141, -20, 6), (199f, 147.5f, 38, 5) })
        {   // walls that end in the sea. The gable with its chimney has stood the longest
            var k = new Joiner(Vale); var q = Quaternion.Euler(0, yaw, 0); float floor = Mathf.Max(1.8f, Y(x, z) - .3f); for (int i = 0; i < n; i++) { float t = (i - (n - 1) / 2f) * .82f, top = 5.3f + Mathf.Max(0, 2.1f - Mathf.Abs(t) * 1.1f) + H(i, n, 33) * .5f; var p = new Vector3(x, floor, z) + q * new Vector3(t, 0, 0); k.Slab("UnevenBrick", p, new Vector3(.84f, top - floor, .55f), yaw, i * .7f); k.Slab("RockTrim", p + Vector3.up * (top - floor), new Vector3(.76f, .1f, .5f), yaw); } var c = new Vector3(x, floor, z) + q * new Vector3(0, 0, -.1f); k.Slab("Brick", c, new Vector3(.9f, 8.3f - floor + H(n, (int)x, 4), .7f), yaw); for (int i = 0; i < 4; i++) { var p = new Vector3(x, floor, z) + q * new Vector3((n - 1) * .41f, 0, .8f + i * .8f); k.Slab("UnevenBrick", p, new Vector3(.55f, 5.4f - i * .32f + H(i, n, 9) * .3f - floor, .82f), yaw, i * .4f); } k.Done("Drowned house", scenery); StrandBirds("gull", 3, new Vector3(x, 8.32f + H(n, (int)x, 4), z));
        }
    }
    /// What the ebb leaves open, and who comes to it.
    static void StrandTides(Weed w)
    {
        int n = 0; foreach (var (x, z, s) in new[] { (147f, 127f, 3.4f), (149.6f, 129.4f, 2.4f), (145.2f, 122.4f, 2.6f), (146.6f, 118.2f, 3), (153, 163.4f, 2.4f), (133.6f, 56.6f, 2), (166, 200.6f, 2.2f) }) PoolAt(w, x, z, s, ++n);
        for (int i = 0; i < 90; i++) { float z = Random.Range(48f, 132f), x = StrandLine(z, Random.Range(4.2f, 5)) + Random.Range(-1.5f, .5f); if (!StrandFree(P2(x, z), .4f)) continue; w.Lay(new[] { Gr.Mussel, Gr.Flat, Gr.Wrack, Gr.Mussel, Gr.Star }[i % 5], V3(x, z), i % 5 == 4 ? .5f : Random.Range(.7f, 1.5f), i % 5 == 4 ? .5f : Random.Range(.6f, 1.1f), i * 47, Bright, .055f + i % 3 * .01f); }
        // seals, where nobody goes and everybody can see them
        Vector3 Bank(float z, float y) { float x = StrandLine(z, y); return V3(x, z); } StrandBirds("seal", 6, Bank(191, 4.5f), Bank(194.4f, 4.35f) + Vector3.left * .8f, Bank(188.6f, 4.3f)); StrandBirds("seal", 6, V3(181.5f, 212.6f), V3(179.6f, 215.4f)); Vector3 e = Bank(134, 4.4f); StrandBirds("seal", 5.5f, e, Bank(136.6f, 4.5f));
        // the great driftwood, all with their roots to the land, as the sea turns them
        foreach (var (x, z, len, yaw) in new[] { (151f, 264.4f, 5.4f, -12f), (146.5f, 292, 3.8f, 20), (152.5f, 228, 4.6f, -30), (148.4f, 199, 5.2f, 14), (143.6f, 184.6f, 3.2f, -24), (166, 206.8f, 3.6f, 28), (138.6f, 136, 4, 10), (137.6f, 119, 3.4f, -16) }) { var at = StrandAt("a drift trunk", x, z, len * .5f); Trunk(w, at, len, .3f + len * .02f, yaw, Bright * Random.Range(.88f, 1.05f)); }
    }
    /// Small finds in the empty places, each with a beginning and an end: never the same three things in a row.
    static void StrandSets(Weed w, Dresser k, Region r)
    {
        var f = Vector3.forward; int made = 0; var done = new List<Vector2>(); for (int i = 0; i < 9000 && made < 46; i++)
        {
            var p = P2(Random.Range(46f, 158f), Random.Range(20f, 306f)); float x = p.x, z = p.y; if (r.Open(p) > 2 || !StrandFree(p, 1.6f) || Y(x, z) < 5.3f || done.Any(q => (q - p).sqrMagnitude < 110) || ter.terrainData.GetSteepness(x / 220, z / 320) > 14 || Physics.OverlapSphere(V3(x, z) + Vector3.up, 2).Any(c => !(c is TerrainCollider))) continue; done.Add(p); int n = made++; var at = StrandAt("a find", x, z, 1.4f); bool green = x < StrandGreen(z) - 4, stones = z < 124 && !green; Vector3 G(float a, float b) => V3(x + a, z + b);
            if (green && z > 104) { w.Tuft(Gr.MarC, G(-.7f, -.3f), 1.7f, Bright); w.Tuft(Gr.MarA, G(.3f, -.5f), 1.9f, Bright); w.Tuft(Gr.MarB, G(1, 0), 1.4f, Bright); w.Tuft(Gr.Holly, G(-.2f, .5f), .9f, Bright, .3f); w.Tuft(Gr.Holly, G(.7f, .7f), .7f, Bright, .3f); continue; }
            if (green) switch (n % 3)
                {
                    case 0: for (int q = 0; q < 3; q++) for (int j = 0; j < 4 - q; j++) k.Box(Bit.Soil, Bit.Turf, G(-1 + j * .52f + q * .26f, 0) + Vector3.up * q * .24f, .48f, .25f, .6f, f); Block(G(-.2f, 0), new Vector3(2.1f, .9f, .7f)); w.Tuft(Gr.Cotton, G(1.4f, .4f), .8f, Bright); w.Tuft(Gr.Cotton, G(1.8f, -.3f), .9f, Bright); break;   // peat, stacked to dry
                    case 1: w.Lay(Gr.PoolB, at, 2.4f, 1.8f, 20 + n * 31, C(.5f, .42f, .32f), .06f, 2); for (int q = 0; q < 6; q++) w.Tuft(Gr.Cotton, G(Mathf.Cos(q * 1.05f) * 1.5f, Mathf.Sin(q * 1.05f) * 1.1f), .85f, Bright); break;   // a bog hole
                    default: Prop("Rock" + (3 + n % 3), x, z, n * 77, .55f, .25f); for (int q = 0; q < 5; q++) w.Tuft(q % 2 == 0 ? Gr.Thrift : Gr.Cotton, G(Random.Range(-1.4f, 1.4f), Random.Range(.4f, 1.2f)), .6f, Bright, .5f); break;
                }
            else if (stones) switch (n % 4)
                {
                    case 0: w.Lay(Gr.Flat, at, 2.6f, 2, n * 41, C(1.1f, 1.08f, 1), .06f, 2); w.Tuft(Gr.Kale, G(-.8f, .3f), 1.1f, Bright, .15f); w.Tuft(Gr.Kale, G(.7f, -.4f), .9f, Bright, .15f); w.Tuft(Gr.Kale, G(.9f, .7f), .7f, Bright, .15f); break;
                    case 1: Pots(k, w, G(-.8f, 0), 3 + n % 3); w.Lay(Gr.Net, G(1.8f, .5f), 1.5f, 1.3f, n * 31, Bright, .06f); break;
                    case 2: Prop("Rock" + (3 + n % 3), x, z, n * 51, .5f, .3f); w.Tuft(Gr.Kale, G(1, .5f), 1, Bright, .15f); w.Lay(Gr.Mussel, G(-.9f, .7f), .8f, .7f, n * 20, Bright); w.Tuft(Gr.Thrift, G(-.5f, .8f), .6f, Bright, .4f); break;
                    default: { var s = Quaternion.Euler(0, n * 37, 0) * Vector3.right; for (int q = 0; q < 5; q++) { var a = at + s * (q - 2) * .55f; w.Limb(Gr.Drift, new[] { a + Vector3.down * .2f, a + new Vector3(0, .55f + .2f * (2 - Mathf.Abs(q - 2)), .2f), a + new Vector3(0, .9f + .25f * (2 - Mathf.Abs(q - 2)), .55f) }, .08f, .05f, Grey * .8f, 4); } w.Beam(Gr.Drift, at - s * 1.7f, at + s * 1.7f, .2f, .2f, Grey * .75f); var b = Block(at + Vector3.forward * .2f, new Vector3(3, .95f, .7f)); b.transform.rotation = Quaternion.LookRotation(Vector3.Cross(s, Vector3.up)); break; }   // what is left of a small boat
                }
            else switch (n % 6)
                {
                    case 0: Trunk(w, at, 2.8f, .24f, n * 47 % 50 - 25, Bright); w.Tuft(Gr.Holly, G(.4f, .7f), .8f, Bright, .3f); w.Lay(Gr.Wrack, G(-.8f, .6f), .9f, .7f, n * 30, Bright); break;
                    case 1: for (int q = 0; q < 3; q++) w.Beam(Gr.Drift, G(-.9f + q * .5f, -.4f + q * .3f) + Vector3.up * .06f, G(.6f + q * .3f, .1f + q * .34f) + Vector3.up * .1f, .24f, .06f, new[] { Grey, C(.55f, .7f, .72f), C(.96f, .8f, .64f) }[q]); w.Ball(Gr.Buoy, G(1, -.2f), .5f, Bright); w.Lay(Gr.Net, G(-.3f, .7f), 1.6f, 1.2f, n * 24, Bright, .07f); break;   // a hatch, a float and a net that came together
                    case 2: w.Tuft(Gr.MarA, G(-.5f, -.4f), 1.7f, Bright); w.Tuft(Gr.MarC, G(.4f, -.5f), 1.5f, Bright); w.Tuft(Gr.Holly, G(-.1f, .3f), .95f, Bright, .3f); w.Tuft(Gr.Holly, G(.8f, .1f), .7f, Bright, .3f); break;
                    case 3: for (int q = 0; q < 8; q++) { var d = Quaternion.Euler(0, q * 45, 0) * f; k.Box(Bit.Stone, Bit.Stone, at + d * .55f + Vector3.down * .06f, .3f, .22f, .24f, d); } for (int q = 0; q < 6; q++) k.Puff(Bit.Coal, G(Random.Range(-.3f, .3f), Random.Range(-.25f, .25f)) + Vector3.up * .08f, Vector3.up, .18f); Trunk(w, G(0, -1.2f), 2.4f, .2f, 4, Bright); w.Lay(Gr.Mussel, G(1, .6f), .7f, .6f, n * 20, Bright); break;   // somebody's supper
                    case 4: { var s = Quaternion.Euler(0, n * 37, 0) * Vector3.right; for (int q = 0; q < 6; q++) { var o = at + s * (q - 2.5f) * .6f; float h = .5f + .35f * Mathf.Sin(q * .62f); w.Limb(Gr.Drift, new[] { o + Vector3.down * .2f, o + new Vector3(0, h, .16f), o + new Vector3(0, h * 1.7f, .55f) }, .09f, .05f, Grey * .8f, 4); } w.Beam(Gr.Drift, at - s * 2, at + s * 2, .2f, .22f, Grey * .75f); w.Tuft(Gr.MarC, G(.7f, -.6f), 1.5f, C(.8f, .84f, .66f)); w.Lay(Gr.Wrack, G(-.6f, .8f), .8f, .7f, n * 20, Bright); var b = Block(at + Vector3.forward * .2f, new Vector3(3.6f, .95f, .8f)); b.transform.rotation = Quaternion.LookRotation(Vector3.Cross(s, Vector3.up)); break; }
                    default: k.Box(Bit.Wood, Bit.Straw, at + Vector3.down * .2f, .9f, .62f, .7f, Quaternion.Euler(0, n * 29, 0) * f); w.Lay(Gr.Kelp, at, .9f, .7f, n * 20, Bright, .46f, 1, true); w.Ball(Gr.Float, G(.8f, .3f), .36f, Bright); w.Lay(Gr.Wrack, G(-.8f, .4f), .9f, .7f, n * 25, Bright); Block(at, new Vector3(1, .9f, .9f)); break;
                }
        }
        Debug.Log($"[RPG] strand finds: {made}");
    }
    /// The line of the last high water, one long dark ribbon with everything in it, and a thinner one where the ebb stopped.
    static void StrandWrack(Weed w)
    {
        for (float z = 100; z < 316; z += .42f)
        {
            float x = StrandLine(z, 5.3f + Mathf.Sin(z * .21f) * .08f) + (Mathf.PerlinNoise(z * .31f, 4) - .5f) * 1.6f; float much = Mathf.PerlinNoise(z * .09f, 21); if (x < 199 && StrandWay(P2(x, z)) > 2.2f && !Near(P2(x, z), 143, 238, 8) && Random.value < .3f + much) { float s = Random.Range(.55f, 1.05f) * (.7f + much * .6f); w.Lay(Random.value < .5f ? Gr.Wrack : Gr.Kelp, V3(x, z), s, s * .8f, Random.Range(0, 360f), Bright * Random.Range(.62f, .95f), .05f + Random.value * .02f); if (Random.value < .2f) w.Beam(Gr.Drift, V3(x - .4f, z) + Vector3.up * .06f, V3(x + Random.Range(-.1f, .5f), z + Random.Range(-.5f, .5f)) + Vector3.up * .09f, .07f, .07f, Bright); if (Random.value < .09f) w.Lay(Random.value < .5f ? Gr.Star : Gr.Mussel, V3(x + .5f, z), .5f, .5f, z * 40, Bright, .075f); if (Random.value < .03f) w.Ball(Random.value < .5f ? Gr.Float : Gr.Buoy, V3(x - .5f, z), .32f, Bright); }
            if (Random.value > .34f) continue; x = StrandLine(z, 4.45f) + Random.Range(-.5f, .3f); if (x < 199 && StrandWay(P2(x, z)) > 2.2f && !Near(P2(x, z), 143, 238, 8)) w.Lay(Gr.Wrack, V3(x, z), .6f, .5f, z * 70, Bright * .7f, .05f);
        }
    }
    /// Small growth by the kind of ground: what stands salt, what stands stones, what stands wind.
    static void StrandCovered(Weed w, Dresser k, Region r)
    {
        int n = 0; for (int i = 0; i < 26000 && n < 620; i++)
        {
            var p = P2(Random.Range(16f, 170f), Random.Range(12f, 312f)); if (r.Open(p) > 12 || r.Road(p) < 2.2f || Y(p.x, p.y) < 4.5f || Mathf.PerlinNoise(p.x * .11f, p.y * .11f) < .4f || Crowded(p, .1f) || ter.terrainData.GetSteepness(p.x / 220, p.y / 320) > 32) continue; var at = V3(p.x, p.y); float pick = Random.value; bool green = p.x < StrandGreen(p.y) - 4; n++;
            if (green && p.y > 104) { if (pick < .34f) w.Tuft(Gr.Holly, at, Random.Range(.55f, .95f), Bright, .3f); else if (pick < .7f) w.Tuft(Gr.MarB, at, Random.Range(.9f, 1.5f), Bright); else w.Tuft(Gr.Thrift, at, Random.Range(.4f, .65f), Bright, .4f); }
            else if (green) { if (pick < .4f) for (int q = 0; q < 3; q++) w.Tuft(Gr.Cotton, V3(p.x + Random.Range(-.8f, .8f), p.y + Random.Range(-.5f, .5f)), Random.Range(.6f, .95f), Bright); else if (pick < .8f) w.Tuft(Gr.Thrift, at, Random.Range(.45f, .75f), Bright, .4f); else Fern(k, at, Bit.LeafC, Random.Range(.3f, .5f)); }
            else if (p.y < 124) { if (pick < .3f && at.y > 5.4f) w.Tuft(Gr.Kale, at, Random.Range(.6f, 1.15f), Bright, .15f); else if (pick < .5f) w.Lay(Gr.Flat, at, Random.Range(.6f, 1.5f), Random.Range(.5f, 1.1f), i * 37, C(1.1f, 1.08f, 1.04f) * Random.Range(.8f, 1.15f)); else for (int q = 0; q < 4; q++) { float s = Random.Range(.12f, .3f); k.Box(Bit.Stone, Bit.Stone, V3(p.x + Random.Range(-.8f, .8f), p.y + Random.Range(-.5f, .5f)) + Vector3.down * .06f, s * 1.4f, s, s, Quaternion.Euler(0, Random.Range(0, 90f), 0) * Vector3.forward); } }
            else if (pick < .42f) Shell(k, at); else if (pick < .62f) w.Beam(Gr.Drift, at + Vector3.up * .05f, V3(p.x + Random.Range(.3f, .9f), p.y + Random.Range(-.4f, .4f)) + Vector3.up * .08f, .08f, .08f, Bright); else if (pick < .8f) w.Lay(Gr.Wrack, at, .7f, .55f, i * 31, Bright * .85f); else if (at.y > 5.7f) w.Tuft(pick < .9f ? Gr.Holly : Gr.MarB, at, Random.Range(.6f, 1.1f), Bright, .5f); else w.Lay(Gr.Star, at, .4f, .4f, i * 17, Bright);
        }
    }
    /// On the other side of the gate, in Saltcove: what comes down the road from Smokewrack to be sold. So you can smell the place before you see it.
    static void StrandGateSide()
    {
        var old = Random.state; var w = new Weed(); var k = new Dresser(); NetRack(w, 101.2f, 24.6f, 1); w.Ball(Gr.Buoy, V3(105.4f, 25), .44f, Bright); w.Ball(Gr.Float, V3(100.6f, 25.2f), .36f, Bright); for (int i = 0; i < 4; i++) { var p = V3(90.2f + i % 3 * .6f, 23 + i / 3 * .5f); k.Box(Bit.Sand, Bit.Sand, p, .52f, .64f, .44f, Quaternion.Euler(0, i * 11 - 12, 0) * Vector3.forward); k.Box(Bit.Rope, Bit.Sand, p + Vector3.up * .6f, .2f, .13f, .18f, Vector3.forward); } Block(V3(90.8f, 23.2f), new Vector3(1.9f, .9f, .9f)); w.Tangle(V3(92.1f, 23.9f), .8f); w.Tangle(V3(89.4f, 24), .7f); w.Finish("Strand goods"); k.Finish("Strand sacks"); StrandBirds("gull", 4, V3(101.25f, 24.6f) + Vector3.up * 2.24f, V3(104.35f, 24.6f) + Vector3.up * 2.24f); Random.state = old;
    }
    /// The pool behind the dunes has a fisherman in grey.
    static void StrandPool(Dresser k) { var o = new Vector3(27, 4.07f, 166); Lilies(k, o + new Vector3(-3, 0, -2.4f), 7); Lilies(k, o + new Vector3(2.6f, 0, 3), 6); Heron(k, V3(30.6f, 160.4f), 1.1f); Heron(k, V3(22, 170.6f)); }
}
