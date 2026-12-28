using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using UnityEngine.AI; using Random = UnityEngine.Random;

/// What grows in one region and nowhere else: the colours of its flower beds, one tall wild flower, its trees, and the cloth over its market stalls.
public static partial class WorldBuilder
{
    static string land = "";   // the ground is planted before the zone is there
    static string Here => zone ? zone.id : land;
    // ---------------------------------------------------------------- beds. Always seven to a region, so that changing one moves nothing else
    static readonly Bit[][] AnyBeds = { new[] { Bit.Rose, Bit.Pink }, new[] { Bit.Pink, Bit.White }, new[] { Bit.White, Bit.Yellow }, new[] { Bit.Coral, Bit.White }, new[] { Bit.Lilac, Bit.White }, new[] { Bit.Rose }, new[] { Bit.Coral, Bit.Yellow } };
    static readonly Dictionary<string, Bit[][]> beds = new Dictionary<string, Bit[][]>
    {
        { "game", new[] { new[] { Bit.Lilac, Bit.White }, new[] { Bit.White }, new[] { Bit.Lilac }, new[] { Bit.Rose, Bit.White }, new[] { Bit.Lilac, Bit.White }, new[] { Bit.White, Bit.Lilac }, new[] { Bit.Rose } } },
        { "Whisperwood", new[] { new[] { Bit.White }, new[] { Bit.Pink }, new[] { Bit.Apple }, new[] { Bit.White, Bit.Pink }, new[] { Bit.Grape }, new[] { Bit.White }, new[] { Bit.Pink } } },
        { "Greenhollow", new[] { new[] { Bit.Yellow }, new[] { Bit.Yellow, Bit.White }, new[] { Bit.Rose, Bit.Yellow }, new[] { Bit.Yellow, Bit.Coral }, new[] { Bit.White, Bit.Yellow }, new[] { Bit.Rose }, new[] { Bit.Coral, Bit.Yellow } } },
        { "Saltcove", new[] { new[] { Bit.Coral, Bit.Pink }, new[] { Bit.Pink, Bit.White }, new[] { Bit.Coral }, new[] { Bit.Pink }, new[] { Bit.White }, new[] { Bit.Coral, Bit.White }, new[] { Bit.Pink, Bit.Coral } } },
        { "Fenmere", new[] { new[] { Bit.Yellow }, new[] { Bit.White }, new[] { Bit.Yellow, Bit.White }, new[] { Bit.Lilac, Bit.White }, new[] { Bit.Yellow }, new[] { Bit.White }, new[] { Bit.Lilac } } }
    };
    static readonly Bit[] AnyGreens = { Bit.LeafA, Bit.LeafB, Bit.LeafC };
    static readonly Dictionary<string, Bit[]> greens_ = new Dictionary<string, Bit[]> { { "game", new[] { Bit.LeafB, Bit.LeafA, Bit.LeafB } }, { "Whisperwood", new[] { Bit.Pine, Bit.LeafB, Bit.Pine } }, { "Greenhollow", new[] { Bit.LeafA, Bit.LeafC, Bit.LeafC } }, { "Fenmere", new[] { Bit.LeafB, Bit.Pine, Bit.LeafA } } };
    static Bit[][] Beds => PlotOf(Here)?.beds ?? (beds.TryGetValue(Like(Here), out var b) ? b : AnyBeds);
    static Bit[] Greens => PlotOf(Here)?.greens ?? (greens_.TryGetValue(Like(Here), out var g) ? g : AnyGreens);

    // ---------------------------------------------------------------- the picture: eight tall flowers, and under them cloths, leaves and bark
    static readonly string[] Lands = { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere" };   // the column of each in the picture
    const int NW = 256, NH = 128, NC = 32; const int OakLeaf = 0, SaltLeaf = 1, OakBark = 2, SaltBark = 3, RowanFruit = 4;
    static Material nativeMat, nativeLeaf;
    static Material Native(bool leaf)
    {
        if (nativeMat) return leaf ? nativeLeaf : nativeMat; Directory.CreateDirectory(TexDir); string p = TexDir + "native.asset"; var t = NativePicture(); File.WriteAllBytes("Logs/native.png", t.EncodeToPNG()); var had = AssetDatabase.LoadAssetAtPath<Texture2D>(p); if (had) { EditorUtility.CopySerialized(t, had); EditorUtility.SetDirty(had); } else AssetDatabase.CreateAsset(t, p); t = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
        Material Mat(string n, string shader) { string mp = TexDir + n + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(mp); if (!m) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, mp); } m.shader = Shader.Find(shader); m.mainTexture = t; m.SetFloat("_Cutoff", .4f); m.SetFloat("_Through", .9f); m.enableInstancing = true; EditorUtility.SetDirty(m); return m; }
        nativeLeaf = Mat("native leaf", "RPG/Leaf Cutout"); nativeMat = Mat("native", "RPG/Worn"); nativeMat.SetFloat("_Wear", .5f); nativeMat.SetFloat("_Mode", 1); nativeMat.SetOverrideTag("RenderType", "TransparentCutout"); nativeMat.EnableKeyword("_ALPHATEST_ON"); nativeMat.renderQueue = 2450; nativeMat.SetFloat("_Glossiness", 0); nativeMat.SetFloat("_SpecularHighlights", 0); return leaf ? nativeLeaf : nativeMat;
    }
    static Texture2D NativePicture()
    {
        var px = new Color[NW * NH]; int ox = 0, oy = 0, w = NC, h = NC * 2; Color Clear(Color c) => new Color(c.r, c.g, c.b, 0);
        void Put(int x, int y, Color c) { if (x >= 0 && y >= 0 && x < w && y < h) px[(oy + y) * NW + ox + x] = new Color(c.r, c.g, c.b, 1); }
        void Cell(int col, int row, Color back) { ox = col * NC; oy = row * NC; w = NC; h = row == 2 ? NC * 2 : NC; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) px[(oy + y) * NW + ox + x] = Clear(back); }
        void Dot(float cx, float cy, float rx, float ry, Color c, float turn = 0) { float co = Mathf.Cos(turn), si = Mathf.Sin(turn), m = Mathf.Max(rx, ry) + 1; for (int y = (int)(cy - m); y <= cy + m; y++) for (int x = (int)(cx - m); x <= cx + m; x++) { float a = x - cx, b = y - cy, u = (a * co + b * si) / rx, v = (b * co - a * si) / ry; if (u * u + v * v <= 1) Put(x, y, Mul(c, 1 + (b - a) * .035f + .12f * (H(x, y, 7) - .5f))); } }
        void Stem(float x0, float y0, float x1, float y1, float r0, float r1, Color c) { float n = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) * 1.5f; for (int i = 0; i <= n; i++) { float k = i / n, r = Mathf.Lerp(r0, r1, k); Dot(Mathf.Lerp(x0, x1, k), Mathf.Lerp(y0, y1, k), r, r, c); } }
        var leaf = C(.33f, .52f, .22f); var dark = C(.24f, .4f, .2f);
        // lavender: grey-green blades and a dozen spikes
        Cell(0, 2, C(.5f, .42f, .7f)); for (int i = 0; i < 13; i++) { float a = (i - 6) / 6f, tip = 16 + a * 14, top = 46 - Mathf.Abs(a) * 12 + H(i, 3, 5) * 12; Stem(16 + a * 3, 0, tip, top, .8f, .6f, C(.47f, .57f, .42f)); for (int k = 0; k < 6; k++) Dot(tip - a * k * .8f + (k % 2 - .5f), top - k * 2.5f + 4, 1.9f, 1.4f, k % 2 == 0 ? C(.5f, .34f, .8f) : C(.38f, .24f, .66f)); }
        // foxgloves: a tall spire of bells over broad leaves
        Cell(1, 2, C(.6f, .3f, .5f)); for (int i = 0; i < 7; i++) { float a = (i - 3) * .42f; Dot(16 + a * 8, 5 + (3 - Mathf.Abs(i - 3)) * 1.3f, 2.4f, 7, dark, -a * .8f); } foreach (var (x, top, s) in new[] { (11f, 62f, 1f), (23f, 46f, .85f) }) { Stem(16, 0, x, top, 1, .5f, leaf); for (int k = 0; k < 11; k++) { float y = top - 1 - k * 3.4f * s, r = Mathf.Min(3.1f, .9f + k * .32f) * s; if (y < 14) break; Dot(x + (k % 2 == 0 ? -1.9f : 1.9f) * s * Mathf.Min(1, k * .3f), y, r, r * 1.15f, k < 2 ? C(.62f, .7f, .42f) : C(.8f, .36f, .62f)); if (k > 2) Dot(x + (k % 2 == 0 ? -2.6f : 2.6f) * s, y - r * .7f, r * .5f, .8f, C(.98f, .8f, .88f)); } }
        // sunflowers
        Cell(2, 2, C(.5f, .5f, .2f)); foreach (var (x, y, s, c) in new[] { (11f, 52f, 9.5f, 1f), (24f, 34f, 7f, .92f) }) { Stem(16, 0, x, y, 1.2f, 1, leaf); for (int k = 0; k < 3; k++) { float ly = 8 + k * y * .22f; Dot(Mathf.Lerp(16, x, ly / y) + (k % 2 == 0 ? -5 : 5), ly, 5, 2.4f, k == 1 ? leaf : dark, k % 2 == 0 ? -.4f : .4f); } for (int k = 0; k < 13; k++) { float a = k * Mathf.PI * 2 / 13; Dot(x + Mathf.Cos(a) * s * .68f, y + Mathf.Sin(a) * s * .68f, s * .36f, s * .17f, Mul(k % 2 == 0 ? C(1, .78f, .16f) : C(.96f, .64f, .1f), c), a); } Dot(x, y, s * .46f, s * .46f, C(.36f, .22f, .12f)); Dot(x - .5f, y + .5f, s * .22f, s * .22f, C(.5f, .32f, .16f)); }
        // sea holly: steel blue thistles in silver ruffs, and thrift at the foot
        Cell(3, 2, C(.5f, .6f, .65f)); foreach (var (x, y, s) in new[] { (16f, 42f, 5f), (6f, 30f, 4f), (26f, 32f, 4.2f), (18f, 24f, 3.4f) }) { Stem(16, 0, x, y, 1, .8f, C(.5f, .62f, .6f)); for (int k = 0; k < 9; k++) { float a = k * Mathf.PI * 2 / 9 + .2f; Dot(x + Mathf.Cos(a) * s, y - 1 + Mathf.Sin(a) * s * .8f, s * .7f, .9f, k % 2 == 0 ? C(.5f, .64f, .78f) : C(.36f, .52f, .7f), a); } Dot(x, y + .6f, s * .55f, s * .75f, C(.2f, .32f, .74f)); } for (int i = 0; i < 5; i++) { float x = 4 + i * 6; Stem(x, 0, x, 7 + i % 2 * 4, .6f, .6f, leaf); Dot(x, 9 + i % 2 * 4, 2.6f, 2.1f, C(.95f, .4f, .56f)); }
        // fireweed gone to frost: crimson spikes with white tips
        Cell(4, 2, C(.6f, .4f, .5f)); for (int i = 0; i < 5; i++) { float a = (i - 2) / 2f, x = 16 + a * 11, top = 56 - Mathf.Abs(a) * 14 - i % 2 * 5; Stem(16 + a * 4, 0, x, top, .9f, .6f, C(.52f, .24f, .22f)); for (int k = 0; k < 10; k++) { float y = top - k * 3; Dot(Mathf.Lerp(16 + a * 4, x, y / top) + (k % 2 == 0 ? -1.8f : 1.8f), y, 1.1f + k * .14f, 1.3f, k < 2 ? C(.94f, .96f, 1) : k < 7 ? C(.82f, .2f, .42f) : C(.36f, .46f, .3f)); } }
        // aloe: fat blue-green blades and an orange torch
        Cell(5, 2, C(.5f, .5f, .3f)); foreach (var (x, top) in new[] { (17f, 60f), (24f, 46f) }) { Stem(16, 4, x, top - 8, .9f, .8f, C(.56f, .42f, .24f)); for (int k = 0; k < 8; k++) Dot(x + (k % 2 == 0 ? -1.2f : 1.2f), top - k * 2.3f, .8f + k * .27f, 1.7f, k < 2 ? C(1, .8f, .3f) : k < 5 ? C(.98f, .5f, .16f) : C(.86f, .3f, .14f)); } for (int i = 0; i < 9; i++) { float a = (i - 4) / 4f; Stem(16 + a * 3, 0, 16 + a * 15, 24 - Mathf.Abs(a) * 14, 2.3f, .5f, i % 2 == 0 ? C(.4f, .56f, .46f) : C(.32f, .47f, .4f)); }
        // yellow flag iris: swords of leaf and drooping petals
        Cell(6, 2, C(.5f, .55f, .25f)); for (int i = 0; i < 9; i++) { float a = (i - 4) / 4f; Stem(16 + a * 5, 0, 16 + a * 14, 50 - Mathf.Abs(a) * 16 - i % 3 * 4, 1.5f, .4f, i % 2 == 0 ? C(.36f, .54f, .26f) : C(.28f, .44f, .24f)); } foreach (var (x, y) in new[] { (10f, 50f), (21f, 58f), (25f, 40f) }) { Stem(16, 6, x, y, .8f, .7f, leaf); Dot(x - 3, y - 1.5f, 3, 1.8f, C(1, .8f, .16f), .6f); Dot(x + 3, y - 1.5f, 3, 1.8f, C(.96f, .72f, .12f), -.6f); Dot(x, y + 2, 1.4f, 3, C(1, .88f, .36f)); Dot(x, y - .5f, 1, 1, C(.6f, .34f, .1f)); }
        // cloths
        var cloth = new[] { (C(.16f, .24f, .44f), 0), (C(.24f, .4f, .22f), 1), (C(.36f, .52f, .2f), 0), (C(.1f, .56f, .58f), 0), (C(.62f, .12f, .16f), 1), (C(.88f, .54f, .14f), 2), (C(.5f, .46f, .26f), 1) };
        for (int i = 0; i < cloth.Length; i++) { Cell(i, 1, cloth[i].Item1); var (c, weave) = cloth[i]; for (int y = 0; y < NC; y++) for (int x = 0; x < NC; x++) Put(x, y, Mul(weave == 1 && (y % 11 < 3 || x % 11 < 2) ? Mul(c, .62f) : weave == 2 && Mathf.Abs(x % 16 - 8) + Mathf.Abs(y % 16 - 8) is int d && d > 3 && d < 7 ? C(.2f, .26f, .5f) : c, (.94f + .08f * Mathf.Sin(x * .55f)) * ((x + y) % 2 == 0 ? 1.03f : .97f))); }
        // leaves and bark
        void Sprig(int col, Color c, int n, float len, float wide, int seed) { Cell(col, 0, c); for (int i = 0; i < n; i++) { float a = H(i, 1, seed) * 6.28f, r = Mathf.Sqrt(H(i, 2, seed)) * 11; Dot(16 + Mathf.Cos(a) * r, 16 + Mathf.Sin(a) * r, len, wide, Mul(c, .68f + .55f * H(i, 4, seed)), H(i, 3, seed) * 3.1f); } }
        Sprig(OakLeaf, C(.47f, .62f, .2f), 34, 4.2f, 2.3f, 91); Sprig(SaltLeaf, C(.52f, .64f, .5f), 46, 4.8f, 1, 92);
        for (int i = 0; i < 2; i++) { Cell(OakBark + i, 0, Color.gray); var c = i == 0 ? C(.42f, .32f, .23f) : C(.6f, .54f, .46f); for (int y = 0; y < NC; y++) for (int x = 0; x < NC; x++) Put(x, y, Mul(c, (Mathf.Sin(x * 1.3f + Mathf.Sin(y * .35f) * 1.6f) > .55f ? .62f : .95f) + .16f * (H(x / 2, y / 3, 93) - .5f))); }
        Cell(RowanFruit, 0, C(.7f, .16f, .1f)); for (int i = 0; i < 15; i++) Dot(9 + H(i, 1, 94) * 14, 8 + H(i, 2, 94) * 15, 2.9f, 2.9f, Mul(C(1, .24f, .22f), .75f + .4f * H(i, 3, 94)));
        var t = new Texture2D(NW, NH, TextureFormat.RGBA32, 4, false) { name = "native", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, anisoLevel = 2 }; t.SetPixels(px); t.Apply(true); return t;
    }

    // ---------------------------------------------------------------- meshes
    class Weave
    {
        public readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); readonly List<Vector2> u = new List<Vector2>(); readonly List<int>[] t = { new List<int>(), new List<int>() };
        /// One square. Row 2 is a tall flower, 1 a cloth, 0 a leaf or bark. part 1 is what stirs in the wind.
        public void Quad(int col, int row, Vector3 c, Vector3 right, Vector3 up, Vector3 normal, int part = 0) { int i = v.Count; const float e = .004f; float x0 = col * NC / (float)NW + e, x1 = (col + 1) * NC / (float)NW - e, y0 = row * NC / (float)NH + e, y1 = (row == 2 ? 1 : (row + 1) * NC / (float)NH) - e; v.AddRange(new[] { c - right - up, c + right - up, c + right + up, c - right + up }); for (int k = 0; k < 4; k++) n.Add(normal.normalized); u.AddRange(new[] { new Vector2(x0, y0), new Vector2(x1, y0), new Vector2(x1, y1), new Vector2(x0, y1) }); t[part].AddRange(new[] { i, i + 3, i + 2, i, i + 2, i + 1, i, i + 2, i + 3, i, i + 1, i + 2 }); }
        public Mesh Done(string name) { var m = new Mesh { name = name }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, u); m.subMeshCount = t[1].Count > 0 ? 2 : 1; m.SetTriangles(t[0], 0); if (t[1].Count > 0) m.SetTriangles(t[1], 1); m.RecalculateBounds(); m.RecalculateTangents(); return m; }
    }
    /// Farmland has round oaks and the coast has trees the wind has bent. Everywhere else keeps the firs of the pack.
    static GameObject Tree(string prefab)
    {
        bool farm = Here == "Greenhollow"; if (!farm && Here != "Saltcove" && Here != "Hollin" || !prefab.StartsWith("Tree")) return null; bool first = prefab == "Tree1" || prefab == "Tree3"; string name = "Tree" + (farm ? "Oak" : Here == "Hollin" ? "Thorn" : "Salt") + (first ? "A" : "B"), p = $"Assets/RPG/World/{name}.prefab"; var had = made_.Contains(name) ? AssetDatabase.LoadAssetAtPath<GameObject>(p) : null; if (had) return had; made_.Add(name);
        var old = Random.state; Random.InitState(farm ? first ? 11 : 12 : first ? 13 : 14); var k = new Weave(); int bark = farm ? OakBark : SaltBark, leaf = farm ? OakLeaf : SaltLeaf;
        void Limb(Vector3 a, Vector3 b, float ra, float rb) { var d = b - a; var s = Vector3.Cross(d, Vector3.forward).normalized; var f = Vector3.Cross(s, d).normalized; for (int i = 0; i < 6; i++) { float q = i * Mathf.PI / 3; var o = s * Mathf.Cos(q) + f * Mathf.Sin(q); float r = (ra + rb) / 2; k.Quad(bark, 0, (a + b) / 2 + o * r * .87f, Vector3.Cross(d, o).normalized * r * .56f, d * .52f + o * (rb - ra) * .5f, o); } }
        void Crown(Vector3 c, Vector3 size, float grain) { int n = Mathf.RoundToInt((size.x * size.y + size.x * size.z + size.y * size.z) * 3.1f / (grain * grain)); for (int i = 0; i < n; i++) { var d = Random.onUnitSphere; if (d.y < -.35f) d.y = -d.y; var at = c + Vector3.Scale(d, size) * (i % 3 == 0 ? .7f : Random.Range(.88f, 1.06f)); var f = (d + Random.insideUnitSphere * .5f).normalized; var r = Vector3.Cross(Vector3.up, f).normalized; var u = Vector3.Cross(f, r); float a = Random.Range(0, 6.28f), g = grain * Random.Range(.85f, 1.2f); var r2 = r * Mathf.Cos(a) + u * Mathf.Sin(a); k.Quad(leaf, 0, at, r2 * g, Vector3.Cross(f, r2) * g, d + Vector3.up * .5f, 1); } }
        if (farm)
        {
            Limb(new Vector3(0, -.3f, 0), new Vector3(.05f, 1.7f, 0), .4f, .27f); Limb(new Vector3(.05f, 1.6f, 0), new Vector3(first ? -.9f : .9f, 3, .1f), .22f, .12f); Limb(new Vector3(.05f, 1.6f, 0), new Vector3(first ? .7f : -.6f, 3.3f, -.1f), .22f, .12f);
            Crown(new Vector3(0, first ? 4 : 3.7f, 0), first ? new Vector3(1.9f, 1.5f, 1.8f) : new Vector3(2.3f, 1.25f, 2), .55f); Crown(new Vector3(first ? -1.5f : 1.6f, 3.1f, .3f), new Vector3(1.1f, .85f, 1.1f), .5f); Crown(new Vector3(first ? 1.5f : -1.6f, 3.4f, -.1f), new Vector3(1.1f, .8f, 1.1f), .5f); if (!first) Crown(new Vector3(-.3f, 4.8f, 0), new Vector3(1.2f, .7f, 1.1f), .5f);
        }
        else
        {
            var a = new Vector3(0, -.3f, 0); var b = new Vector3(.25f, 1.3f, 0); var c = new Vector3(1.1f, first ? 2.6f : 2.2f, .05f); var d = c + new Vector3(1, .5f, 0); Limb(a, b, .27f, .2f); Limb(b, c, .2f, .13f); Limb(c, d, .13f, .07f); Limb(b, new Vector3(-.2f, 2.3f, .1f), .12f, .07f);
            Crown(new Vector3(1.2f, c.y + .5f, 0), new Vector3(1.4f, .5f, 1.1f), .42f); Crown(d + Vector3.up * .3f, new Vector3(1.1f, .42f, .85f), .4f); Crown(new Vector3(-.1f, 2.5f, .1f), new Vector3(.9f, .42f, .8f), .4f); if (first) Crown(new Vector3(.7f, 3.8f, -.1f), new Vector3(.9f, .36f, .7f), .4f);
        }
        if (Here == "Hollin") for (int i = 0; i < 26; i++) k.Quad(RowanFruit, 0, new Vector3(Random.Range(-.7f, 2.7f), Random.Range(2.2f, 2.75f), Random.Range(.3f, 1.15f) * (i % 4 == 0 ? -1 : 1)), Vector3.right * .13f, Vector3.up * .13f, Vector3.forward + Vector3.up * .4f, 1);   // rowans: the berries are part of the tree
        Random.state = old; var mesh = k.Done(name); string mp = $"Assets/RPG/World/{name}.asset"; var kept = AssetDatabase.LoadAssetAtPath<Mesh>(mp); if (kept) { EditorUtility.CopySerialized(mesh, kept); EditorUtility.SetDirty(kept); } else AssetDatabase.CreateAsset(mesh, mp);
        var g = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer), typeof(CapsuleCollider)); g.GetComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(mp); g.GetComponent<MeshRenderer>().sharedMaterials = new[] { Native(false), Here == "Hollin" ? Thorny() : Native(true) }; var o = g.GetComponent<CapsuleCollider>(); o.radius = .6f; o.height = 5; o.center = new Vector3(farm ? 0 : .3f, 2.2f, 0); var asset = PrefabUtility.SaveAsPrefabAsset(g, p); Object.DestroyImmediate(g); return asset;
    }
    /// The leaves of the shore again, in the dull green of a tree that has only ever known wind.
    static Material Thorny() { string p = TexDir + "native thorn.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Native(true)); AssetDatabase.CreateAsset(m, p); } m.CopyPropertiesFromMaterial(Native(true)); m.color = C(.86f, .72f, .38f); EditorUtility.SetDirty(m); return m; }
    static readonly HashSet<string> made_ = new HashSet<string>();
    /// The coloured half of a stall's awning. Hangs under the stall, so it fades with it.
    static void Awning(Transform stall, Vector3 at, bool odd)
    {
        int col = Mathf.Max(0, System.Array.IndexOf(Lands, Like(Here))); var k = new Weave(); var f = Vector3.forward; for (int i = odd ? 1 : 0; i < 8; i += 2) { float x = -1.15f + (i + .5f) * .3f - .05f; k.Quad(col, 1, at + new Vector3(x, 2.24f, 0), Vector3.right * .15f, new Vector3(0, .29f, -.82f), Vector3.up + f * .3f); k.Quad(col, 1, at + new Vector3(x, 1.86f, .83f), Vector3.right * .15f, Vector3.up * .11f, f); }
        var g = new GameObject("Awning", typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(stall, false); g.GetComponent<MeshFilter>().sharedMesh = k.Done("Awning"); g.GetComponent<MeshRenderer>().sharedMaterial = Native(false);
    }
    /// Drifts of the region's own flower along the edges of the walkable ground: never on a road, in a field, or near anything people use. Nothing to bump into.
    static void Wildflowers()
    {
        int col = System.Array.IndexOf(Lands, Like(Here)); if (col < 0) return; Physics.SyncTransforms(); var old = Random.state; Random.InitState(4242); var td = Terrain.activeTerrains.OrderByDescending(x => x.terrainData.size.x).First(); var data = td.terrainData; var size = data.size; var from = GameObject.Find("Player").transform.position; int mask = ~(1 << 2 | 1 << 4), clumps = 0, stems = 0; var parts = new Dictionary<Vector2Int, Weave>(); var done = new List<Vector3>();
        var keep = Object.FindObjectsOfType<MonoBehaviour>().Where(m => m is Attraction || m is Door || m is Portal || m is Pickup || m is Readable || m is Npc || m is BossSpot).Select(m => (m.transform.position, m is BossSpot ? 11f : m is Portal ? 5f : 3.2f)).ToArray(); var names = data.terrainLayers.Select(l => l ? l.name : "").ToArray(); int grass = System.Array.FindIndex(names, x => x.EndsWith("Ground")); if (grass < 0) grass = Classify(data.terrainLayers).Item1; bool sandy = Here == "Saltcove" || Here == "Suncleft"; var maps = data.GetAlphamaps(0, 0, data.alphamapWidth, data.alphamapHeight);
        bool Wild(Vector3 p) { if (Here == "Saltcove" && p.y < 5.3f) return false; if (Here == "LongStrand" && p.x > StrandGreen(p.z) - 4) return false; int x = Mathf.Clamp((int)((p.x - td.transform.position.x) / size.x * data.alphamapWidth), 0, data.alphamapWidth - 1), y = Mathf.Clamp((int)((p.z - td.transform.position.z) / size.z * data.alphamapHeight), 0, data.alphamapHeight - 1), best = 0; for (int i = 0; i < names.Length; i++) { if (maps[y, x, i] > maps[y, x, best]) best = i; if (i != grass && maps[y, x, i] > .3f && !(sandy && (names[i].EndsWith("Extra") || names[i].EndsWith("Ground")))) return false; } return best == grass || sandy; }
        bool Behind(Vector3 at) { for (float d = .3f; d < 1.6f; d += .3f) if (NavMesh.SamplePosition(at + Vector3.back * d, out _, .25f, NavMesh.AllAreas)) return true; return false; }   // somebody could walk behind it and be hidden
        float tall = new[] { .55f, .86f, .92f, .6f, .74f, .62f, .74f }[col];
        for (int i = 0; i < 6000 && clumps < 130; i++)
        {
            var p = td.transform.position + new Vector3(Random.Range(5, size.x - 5), 0, Random.Range(5, size.z - 5)); p.y += td.SampleHeight(p); if (!NavMesh.SamplePosition(p, out var h, 3, NavMesh.AllAreas) || !NavMesh.FindClosestEdge(h.position, out var e, NavMesh.AllAreas) || e.distance > 2.6f || e.distance < .05f || (e.position - h.position).normalized.z > .35f || done.Any(q => (q - e.position).sqrMagnitude < 40) || !Zone.Reachable(from, h.position)) continue; if (Underfoot(e.position)) continue; int n = Random.Range(4, 9), put = 0; var away = Combat.Flat(e.position - h.position).normalized; var along = Vector3.Cross(Vector3.up, away);   // beyond the edge and never on the near side, where they would stand in front of people
            for (int j = 0; j < n * 3 && put < n; j++)
            {
                var at = e.position + away * Random.Range(.15f, 1.3f) + along * Random.Range(-1.7f, 1.7f); if (!Physics.Raycast(at + Vector3.up * 2.5f, Vector3.down, out var g, 5, mask, QueryTriggerInteraction.Ignore) || !(g.collider is TerrainCollider) || Mathf.Abs(g.point.y - e.position.y) > .8f || g.normal.y < .8f) continue; at = g.point;
                if (!Wild(at) || !Wild(at + Vector3.right * .8f) || !Wild(at + Vector3.left * .8f) || !Wild(at + Vector3.forward * .8f) || !Wild(at + Vector3.back * .8f) || sown != null && sown(new Vector2(at.x, at.z)) || Behind(at) || keep.Any(q => (q.Item1 - at).sqrMagnitude < q.Item2 * q.Item2) || Physics.CheckSphere(at + Vector3.up * .8f, .6f, mask, QueryTriggerInteraction.Ignore)) continue;
                var cell = new Vector2Int(Mathf.FloorToInt(at.x / 40), Mathf.FloorToInt(at.z / 40)); if (!parts.TryGetValue(cell, out var k)) parts[cell] = k = new Weave(); float s = tall * Random.Range(.75f, 1.15f), yaw = Random.Range(-28, 28f); var up = new Vector3(Random.Range(-.08f, .08f), 1, -.12f) * s; foreach (float a in new[] { yaw, yaw + 90 }) k.Quad(col, 2, at + up * .97f, Quaternion.Euler(0, a, 0) * Vector3.right * s * .5f, up, Vector3.up + Vector3.forward * .5f); put++; stems++;
            }
            if (put > 0) { clumps++; done.Add(e.position); }
        }
        foreach (var kv in parts) { var g = new GameObject("Wild flowers " + kv.Key, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(root); g.GetComponent<MeshFilter>().sharedMesh = kv.Value.Done("Wild flowers"); var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = Native(true); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
        Random.state = old; Debug.Log($"[RPG] wild flowers {Here}: {stems} in {clumps} drifts, {parts.Count} meshes");
    }
}
