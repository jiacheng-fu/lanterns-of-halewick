using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEngine;

/// Building blocks made in code: small pixel textures, merged box meshes, fires, water and signs.
public static partial class WorldBuilder
{
    const string TexDir = "Assets/RPG/World/Tex/";
    static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
    static float H(int x, int y, int s) { uint h = (uint)(x * 374761393 + y * 668265263 + s * 982451653); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffff) / 65535f; }
    /// Tiling smooth noise.
    static float TN(float x, float y, int cells, int size, int s) { float u = x / size * cells, v = y / size * cells; int a = Mathf.FloorToInt(u), b = Mathf.FloorToInt(v); float f = Mathf.SmoothStep(0, 1, u - a), g = Mathf.SmoothStep(0, 1, v - b); float P(int i, int j) => H((i % cells + cells) % cells, (j % cells + cells) % cells, s); return Mathf.Lerp(Mathf.Lerp(P(a, b), P(a + 1, b), f), Mathf.Lerp(P(a, b + 1), P(a + 1, b + 1), f), g); }
    static Texture2D Tex(string name, int size, System.Func<int, int, Color> f, bool smooth = false)
    {
        Directory.CreateDirectory(TexDir); string p = TexDir + name + ".png"; var t = new Texture2D(size, size, TextureFormat.RGB24, false); for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) t.SetPixel(x, y, f(x, y)); File.WriteAllBytes(p, t.EncodeToPNG()); AssetDatabase.ImportAsset(p);
        var i = (TextureImporter)AssetImporter.GetAtPath(p); i.filterMode = smooth ? FilterMode.Bilinear : FilterMode.Point; i.wrapMode = TextureWrapMode.Repeat; i.textureCompression = TextureImporterCompression.Uncompressed; i.mipmapEnabled = true; i.anisoLevel = 4; i.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    }
    static Material Mat(string name, System.Func<int, int, Color> f, float tile = 1, Color? glow = null, int size = 32)
    {
        if (mats.TryGetValue(name, out var m) && m) return m; string p = TexDir + name + ".mat"; var tex = Tex(name, size, f); m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m, p); }
        m.shader = Shader.Find("RPG/Worn"); m.mainTexture = tex; m.mainTextureScale = Vector2.one * tile; m.SetFloat("_Glossiness", 0); m.SetFloat("_Metallic", 0); m.SetFloat("_SpecularHighlights", 0); m.enableInstancing = true; if (glow.HasValue) { m.EnableKeyword("_EMISSION"); m.SetTexture("_EmissionMap", tex); m.SetColor("_EmissionColor", glow.Value); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; } EditorUtility.SetDirty(m); return mats[name] = m;
    }
    static Color C(float r, float g, float b) => new Color(r, g, b);
    static Color Mul(Color c, float k) => new Color(c.r * k, c.g * k, c.b * k);
    static System.Func<int, int, Color> Planks(Color c, int s) => (x, y) => { int row = y / 8, along = (x + row * 37 + (int)(H(row, 9, s) * 20)) % 128; bool gap = y % 8 == 0 || along == 0; float grain = H((x + row * 29) / 9, y, s) * .6f + H((x + row * 17) / 23, y, s + 1) * .4f - .5f; bool nail = (along == 2 || along == 126) && y % 8 == 4; return Mul(c, gap ? .55f : nail ? .5f : .84f + .2f * H(row, 3, s) + .2f * grain + (y % 8 == 7 ? .08f : 0)); };   // long boards with grain, never short ones that look like bricks
    static System.Func<int, int, Color> Bricks(Color c, int s) => (x, y) => { int row = y / 8, o = row % 2 * 8; bool gap = y % 8 == 0 || (x + o) % 16 == 0; return Mul(c, gap ? .5f : .8f + .28f * H((x + o) / 16 % 2, row, s) + .1f * (H(x, y, s) - .5f) + (y % 8 == 7 ? .1f : 0)); };
    static System.Func<int, int, Color> Speck(Color c, float n, int s) => (x, y) => Mul(c, 1 - n / 2 + n * (H(x, y, s) * .4f + TN(x, y, 6, 32, s) * .6f));
    static System.Func<int, int, Color> Rug(Color c, Color d) => (x, y) => { int e = Mathf.Min(Mathf.Min(x, 31 - x), Mathf.Min(y, 31 - y)); bool line = e == 1 || e == 4, dia = (Mathf.Abs(x - 15.5f) + Mathf.Abs(y - 15.5f)) % 9 < 1.6f && e > 5; return Mul(line || dia ? d : c, .92f + .12f * H(x, y, 9)); };
    static Material Floor => Mat("floor", Planks(C(.56f, .37f, .22f), 1), .5f, null, 128); static Material Dark => Mat("darkwood", Planks(C(.34f, .21f, .13f), 2), .5f, null, 128); static Material Pale => Mat("palewood", Planks(C(.72f, .54f, .34f), 3), .5f, null, 128); static Material Plaster => Mat("plaster", Speck(C(.84f, .77f, .64f), .16f, 4)); static Material Stone => Mat("stone", Bricks(C(.52f, .5f, .49f), 5), 2); static Material Slab => Mat("slab", Bricks(C(.6f, .57f, .54f), 6), 1);
    static Material Iron => Mat("iron", Speck(C(.27f, .29f, .33f), .3f, 7)); static Material Red => Mat("redcloth", Speck(C(.62f, .14f, .13f), .2f, 8)); static Material Blue => Mat("bluecloth", Speck(C(.18f, .3f, .52f), .2f, 9)); static Material Green => Mat("greencloth", Speck(C(.24f, .42f, .25f), .2f, 10)); static Material Linen => Mat("linen", Speck(C(.92f, .88f, .8f), .12f, 11)); static Material GoldM => Mat("goldtrim", Speck(C(.86f, .64f, .24f), .25f, 12)); static Material Leaf => Mat("leaf", Speck(C(.26f, .5f, .22f), .5f, 13)); static Material Clay => Mat("clay", Speck(C(.66f, .36f, .24f), .2f, 14));
    static Material Ember => Mat("ember", (x, y) => Color.Lerp(C(1, .35f, .05f), C(1, .8f, .3f), H(x / 3, y / 3, 15)), 1, new Color(3f, 1.7f, .7f)); static Material Glass => Mat("window", (x, y) => x % 16 < 2 || y % 16 < 2 ? C(.25f, .17f, .1f) : Mul(C(.62f, .82f, 1), .85f + .2f * H(x / 4, y / 4, 16)), 1, new Color(1.15f, 1.2f, 1.25f));
    static Material Books => Mat("books", (x, y) => { int b = (x / 3) + y / 16 * 11; bool shelf = y % 16 < 2; if (shelf) return C(.3f, .19f, .12f); int tall = 10 + (int)(H(b, 1, 17) * 4); if (y % 16 > tall) return C(.1f, .07f, .06f); var c = new[] { C(.55f, .16f, .14f), C(.16f, .3f, .5f), C(.2f, .42f, .26f), C(.62f, .47f, .2f), C(.4f, .24f, .45f), C(.72f, .66f, .54f) }[(int)(H(b, 2, 17) * 5.99f)]; return Mul(c, x % 3 == 0 ? .6f : y % 16 == tall - 2 ? 1.35f : 1); });
    static Material Stained => Mat("stained", (x, y) => { float d = Mathf.Abs(x - 15.5f) + Mathf.Abs(y - 15.5f); if (x % 8 == 0 || y % 8 == 0 || Mathf.Abs(d - 11) < 1) return C(.08f, .07f, .09f); return d < 5 ? C(1, .9f, .5f) : d < 11 ? C(.9f, .3f, .25f) : (x / 8 + y / 8) % 2 == 0 ? C(.25f, .5f, .95f) : C(.3f, .75f, .5f); }, 1, new Color(1.5f, 1.5f, 1.5f));
    static Material RugRed => Mat("rugred", Rug(C(.58f, .13f, .14f), C(.86f, .64f, .28f)), 1); static Material RugBlue => Mat("rugblue", Rug(C(.16f, .25f, .46f), C(.8f, .76f, .6f)), 1);

    /// Collects boxes and merges them into one mesh per material.
    class Build
    {
        public readonly Transform root; readonly Dictionary<Material, (List<Vector3> v, List<Vector3> n, List<Vector2> u, List<int> t)> parts = new Dictionary<Material, (List<Vector3>, List<Vector3>, List<Vector2>, List<int>)>(); public Build(Transform r) => root = r;
        static readonly (Vector3 n, Vector3 a, Vector3 b)[] faces = { (Vector3.up, Vector3.right, Vector3.forward), (Vector3.down, Vector3.right, Vector3.back), (Vector3.forward, Vector3.left, Vector3.up), (Vector3.back, Vector3.right, Vector3.up), (Vector3.right, Vector3.forward, Vector3.up), (Vector3.left, Vector3.back, Vector3.up) };
        /// Box standing on height y. fit stretches the texture once over each face.
        public void Box(Material m, float x, float y, float z, float sx, float sy, float sz, bool solid = false, float yaw = 0, bool fit = false)
        {
            if (!parts.TryGetValue(m, out var p)) parts[m] = p = (new List<Vector3>(), new List<Vector3>(), new List<Vector2>(), new List<int>()); var c = new Vector3(x, y + sy / 2, z); var q = Quaternion.Euler(0, yaw, 0); var h = new Vector3(sx, sy, sz) / 2;
            foreach (var f in faces)
            {
                float d = Mathf.Abs(Vector3.Dot(f.n, h)), a = Mathf.Abs(Vector3.Dot(f.a, h)), b = Mathf.Abs(Vector3.Dot(f.b, h)); int i = p.v.Count; var off = fit ? Vector2.zero : new Vector2(Vector3.Dot(c, f.a), Vector3.Dot(c, f.b)) * .5f;
                foreach (var s in new[] { new Vector2(-1, -1), new Vector2(-1, 1), new Vector2(1, 1), new Vector2(1, -1) }) { p.v.Add(c + q * (f.n * d + f.a * a * s.x + f.b * b * s.y)); p.n.Add(q * f.n); p.u.Add(fit ? (s + Vector2.one) / 2 : off + new Vector2(a * s.x, b * s.y) * .5f); }
                bool flip = Vector3.Dot(Vector3.Cross(f.b, f.a), f.n) < 0; p.t.AddRange(flip ? new[] { i, i + 2, i + 1, i, i + 3, i + 2 } : new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
            }
            if (solid) Solid(x, y, z, sx, sy, sz, yaw);
        }
        /// Round thing between two points: barrels, plates, bottles, poles. The lid picture is stretched once over each end.
        public void Prism(Material m, Vector3 a, Vector3 b, float ra, float rb, int n = 8, Material lid = null)
        {
            var ax = (b - a).normalized; var s = Mathf.Abs(ax.y) > .9f ? Vector3.right : Vector3.Cross(Vector3.up, ax).normalized; var t = Vector3.Cross(ax, s); float len = (b - a).magnitude; Vector3 D(float k) { float w = (k + .5f) / n * Mathf.PI * 2; return s * Mathf.Cos(w) + t * Mathf.Sin(w); }
            void Tri(Material q, Vector3 x, Vector3 y, Vector3 z, Vector2 ux, Vector2 uy, Vector2 uz, Vector3 nor) { if (!parts.TryGetValue(q, out var p)) parts[q] = p = (new List<Vector3>(), new List<Vector3>(), new List<Vector2>(), new List<int>()); int i = p.v.Count; bool ok = Vector3.Dot(Vector3.Cross(y - x, z - x), nor) > 0; p.v.AddRange(new[] { x, y, z }); p.n.AddRange(new[] { nor, nor, nor }); p.u.AddRange(new[] { ux, uy, uz }); p.t.AddRange(ok ? new[] { i, i + 1, i + 2 } : new[] { i, i + 2, i + 1 }); }
            float round = Mathf.Max(1, Mathf.Round(Mathf.PI * (ra + rb) * 2)) * .5f;
            for (int k = 0; k < n; k++)
            {
                var d = D(k); var e = D(k + 1); var nor = (d + e).normalized; float u = (float)k / n * round, w = (k + 1f) / n * round, v = len * .5f; Tri(m, a + d * ra, b + d * rb, b + e * rb, new Vector2(u, 0), new Vector2(u, v), new Vector2(w, v), nor); Tri(m, a + d * ra, b + e * rb, a + e * ra, new Vector2(u, 0), new Vector2(w, v), new Vector2(w, 0), nor);
                Vector2 U(Vector3 q) => new Vector2(.5f + Vector3.Dot(q, s) * .5f, .5f + Vector3.Dot(q, t) * .5f); var c = lid ? lid : m; if (rb > .01f) Tri(c, b, b + d * rb, b + e * rb, Vector2.one / 2, U(d), U(e), ax); if (ra > .01f) Tri(c, a, a + d * ra, a + e * ra, Vector2.one / 2, U(d), U(e), -ax);
            }
        }
        public void Solid(float x, float y, float z, float sx, float sy, float sz, float yaw = 0) { var g = new GameObject("Keep block"); g.transform.SetParent(root, false); g.transform.localPosition = new Vector3(x, y + sy / 2, z); g.transform.localRotation = Quaternion.Euler(0, yaw, 0); g.AddComponent<BoxCollider>().size = new Vector3(sx, sy, sz); }
        public void Finish(string name)
        {
            foreach (var kv in parts) { var me = new Mesh { name = name + " " + kv.Key.name }; if (kv.Value.v.Count > 65000) me.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; me.SetVertices(kv.Value.v); me.SetNormals(kv.Value.n); me.SetUVs(0, kv.Value.u); me.SetTriangles(kv.Value.t, 0); me.RecalculateBounds(); var g = new GameObject(me.name, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(root, false); g.GetComponent<MeshFilter>().sharedMesh = me; g.GetComponent<MeshRenderer>().sharedMaterial = kv.Key; g.isStatic = true; }
        }
        public Vector3 W(float x, float y, float z) => root.TransformPoint(new Vector3(x, y, z));
        public GameObject Icon(string icon, float x, float y, float z, float size = 1, float roll = 0)
        { var g = new GameObject("Icon " + icon, typeof(SpriteRenderer)); g.transform.SetParent(root, false); g.transform.localPosition = new Vector3(x, y, z); g.transform.localRotation = Quaternion.Euler(0, 0, roll); g.transform.localScale = Vector3.one * size * 100 / 34f; g.GetComponent<SpriteRenderer>().sharedMaterial = spriteMat; g.AddComponent<IconSprite>().icon = icon; return g; }
        public Light Lamp(float x, float y, float z, Color c, float range, float power, bool shadow = false) { var l = new GameObject("Light").AddComponent<Light>(); l.transform.SetParent(root, false); l.transform.localPosition = new Vector3(x, y, z); l.type = LightType.Point; l.color = c; l.range = range; l.intensity = power; l.lightmapBakeType = LightmapBakeType.Realtime; if (shadow) { l.shadows = LightShadows.Soft; l.shadowStrength = .7f; l.shadowBias = .06f; } l.gameObject.AddComponent<Flicker>(); Halo(l, 2.4f, .55f); return l; }
    }

    static Material Glow2 { get { const string p = TexDir + "Particle.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { Directory.CreateDirectory(TexDir); m = new Material(Shader.Find("Legacy Shaders/Particles/Additive")); AssetDatabase.CreateAsset(m, p); } m.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/RPG/Resources/UI/glow.png"); return m; } }
    static ParticleSystem Particles(string name, Transform parent, Vector3 at, Color c, float rate, float life, float size, float speed, Vector3 box, float rise, int max = 200, float noise = 0)
    {
        var g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.position = at; var p = g.AddComponent<ParticleSystem>(); var m = p.main; m.startColor = c; m.startLifetime = new ParticleSystem.MinMaxCurve(life * .6f, life); m.startSize = new ParticleSystem.MinMaxCurve(size * .6f, size); m.startSpeed = speed; m.maxParticles = max; m.simulationSpace = ParticleSystemSimulationSpace.World; m.prewarm = true;
        var e = p.emission; e.rateOverTime = rate; var s = p.shape; s.shapeType = ParticleSystemShapeType.Box; s.scale = box; var v = p.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = v.z = new ParticleSystem.MinMaxCurve(0, 0); v.y = new ParticleSystem.MinMaxCurve(rise, rise);
        var o = p.colorOverLifetime; o.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .2f), new GradientAlphaKey(.8f, .7f), new GradientAlphaKey(0, 1) }); o.color = gr; if (noise > 0) { var n = p.noise; n.enabled = true; n.strength = noise; n.frequency = .35f; } var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = Glow2; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return p;
    }
    static void Flame(Transform parent, Vector3 at, float size) { var p = Particles("Fire", parent, at, new Color(1, .45f, .12f, .8f), 26, .8f, .55f * size, .1f, new Vector3(.5f, .05f, .3f) * size, 1.3f * size, 60, .2f); var s = p.sizeOverLifetime; s.enabled = true; s.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, .15f)); }
    static void Fireflies(Vector3 mid, Vector3 box, int n) => Particles("Night fireflies", root, mid, new Color(.8f, 1, .4f, .9f), n / 5f, 6, .22f, .1f, box, .02f, n, .8f);
    static Material WaterMat(string name, Color shallow, Color deep, float depth, float shore, float foam = 1) { string p = "Assets/RPG/World/" + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find("RPG/Water")); AssetDatabase.CreateAsset(m, p); } m.shader = Shader.Find("RPG/Water"); m.SetColor("_Shallow", shallow); m.SetColor("_Deep", deep); m.SetFloat("_Depth", depth); m.SetFloat("_Shore", shore); m.SetColor("_Foam", new Color(.92f, .98f, 1, foam)); EditorUtility.SetDirty(m); return m; }
    static GameObject Water(Vector3 at, float sx, float sz, Material m) { var w = GameObject.CreatePrimitive(PrimitiveType.Plane); w.name = "Water"; Object.DestroyImmediate(w.GetComponent<Collider>()); w.layer = 4; w.transform.position = at; w.transform.localScale = new Vector3(sx / 10, 1, sz / 10); var r = w.GetComponent<Renderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return w; }
    /// The house a sign hangs on.
    static Transform Behind(Vector3 at) => Physics.OverlapSphere(at, 3.5f).Where(c => House(c) || !(c is TerrainCollider) && c.bounds.size.y > 5 && !Loose(c)).OrderBy(c => c.bounds.SqrDistance(at)).Select(c => c.transform).FirstOrDefault();
    /// Clears grass out of floors, docks, boats, rocks and water, where it would poke through.
    /// Every sheet of water in the scene. A mountain tarn says nothing about the shore far below it: only the water right above a place counts there.
    internal static System.Func<Vector3, float> WaterOver()
    {
        var all = Object.FindObjectsOfType<MeshRenderer>().Where(r => r.name == "Water").Select(r => (b: r.bounds, y: r.transform.position.y)).ToArray(); var plane = zone && zone.id == "game" ? GameObject.Find("Plane") : null; float sea = plane ? plane.transform.position.y : -999;
        return p => { float top = sea; foreach (var w in all) if (w.y > top && p.x > w.b.min.x && p.x < w.b.max.x && p.z > w.b.min.z && p.z < w.b.max.z) top = w.y; return top; };
    }
    static void Mow()
    {
        Physics.SyncTransforms(); var near = new Collider[64]; foreach (var t in Object.FindObjectsOfType<Terrain>())
        {
            var td = t.terrainData; int w = td.detailWidth, h = td.detailHeight, cut = 0; var sea = WaterOver(); var bad = new Dictionary<int, bool>(); var layers = Enumerable.Range(0, td.detailPrototypes.Length).Select(l => td.GetDetailLayer(0, 0, w, h, l)).ToArray();
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
            {
                if (!layers.Any(l => l[j, i] > 0)) continue; var p = t.transform.position + new Vector3((i + .5f) / w * td.size.x, 0, (j + .5f) / h * td.size.z); p.y = t.SampleHeight(p) + t.transform.position.y; bool off = p.y < sea(p) + .05f;
                if (!off) { int n = Physics.OverlapCapsuleNonAlloc(p + Vector3.up * .3f, p + Vector3.up * .8f, .28f, near, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore); for (int q = 0; q < n && !off; q++) off = !(near[q] is TerrainCollider); if (!off) off = Physics.Raycast(p + Vector3.up * 1.2f, Vector3.down, out var u, 1.15f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && !(u.collider is TerrainCollider); }
                if (off) { cut++; foreach (var l in layers) l[j, i] = 0; }
            }
            if (cut > 0) { for (int l = 0; l < layers.Length; l++) td.SetDetailLayer(0, 0, l, layers[l]); EditorUtility.SetDirty(td); } Debug.Log($"[RPG] {t.name}: grass cleared from {cut} places");
        }
    }
    /// Shop front: a door to use, a hanging icon and a lantern so it can be spotted from the street.
    /// A flat piece of wall near a door that a sign fits on, judged by what is drawn. The place is the middle of its lower edge.
    static bool Facade(Vector3 door, out Vector3 place)
    {
        place = door; var mine = new List<MeshCollider>(); var skip = new[] { "Dressing", "Ground plants", "Lamp", "Border" };
        foreach (var r in Object.FindObjectsOfType<MeshRenderer>()) { var f = r.GetComponent<MeshFilter>(); if (!r.enabled || !f || !f.sharedMesh || r.bounds.SqrDistance(door + Vector3.up * 2) > 25 || r.bounds.size.x > 60 || skip.Any(s => Veil.Root(r.transform).name.StartsWith(s) || r.name.StartsWith(s))) continue; var c = r.gameObject.AddComponent<MeshCollider>(); c.sharedMesh = f.sharedMesh; mine.Add(c); }
        Physics.SyncTransforms(); var set = new HashSet<Collider>(mine); float best = 99; float Hit(float x, float y) { float z = -99; foreach (var h in Physics.RaycastAll(new Vector3(x, y, door.z + 1.2f), Vector3.back, 5)) if (set.Contains(h.collider) && h.normal.z > .9f) z = Mathf.Max(z, h.point.z); else if (set.Contains(h.collider)) return -99; return z; }
        foreach (float dx in new[] { 0, .3f, -.3f, .7f, -.7f, 1.1f, -1.1f, 1.5f, -1.5f, 1.9f, -1.9f, 2.3f, -2.3f }) for (float y = 1.7f; y < 3.8f; y += .15f)
            {
                if (Mathf.Abs(dx) < .95f && y < 2.5f) continue; float lo = 99, hi = -99; for (int i = -2; i <= 2 && hi - lo < .3f; i++) for (int j = 0; j <= 4; j++) { float z = Hit(door.x + dx + i * .25f, door.y + y + j * .26f); lo = Mathf.Min(lo, z); hi = Mathf.Max(hi, z); }
                if (hi - lo > .22f || lo < door.z - 3.5f) continue; float cost = Mathf.Abs(dx) * .6f + Mathf.Abs(y - 2.6f) + (hi - lo) * 3; if (cost < best) { best = cost; place = new Vector3(door.x + dx, door.y + y, hi + .06f); }
            }
        foreach (var c in mine) Object.DestroyImmediate(c); Physics.SyncTransforms(); return best < 90;
    }
    /// Where a signpost can stand beside a door without being in the way.
    static Vector3 Verge(Vector3 door)
    {
        foreach (float s in new[] { 1.7f, -1.7f, 2.2f, -2.2f, 2.7f, -2.7f }) foreach (float z in new[] { .2f, .7f, -.3f, 1.2f }) { var q = door + new Vector3(s, 0, z); if (!Physics.Raycast(q + Vector3.up * 2.5f, Vector3.down, out var h, 4, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) || Mathf.Abs(h.point.y - door.y) > .7f || Physics.CheckCapsule(h.point + Vector3.up * .8f, h.point + Vector3.up * 2.4f, .5f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) continue; return h.point; }
        return door + new Vector3(1.8f, 0, .3f);
    }
    static void Entrance(string name, Vector3 at, string spawn, string label, string icon)
    {
        var p = Snap(at, "door " + name, .3f, 0); used.RemoveAt(used.Count - 1); if (Vector3.Distance(p, at) > 4) Debug.Log($"[RPG] WARN door {name} is far from its house: {p} wanted {at}"); var g = new GameObject("Door " + name); g.transform.SetParent(root); g.transform.position = p; var d = g.AddComponent<Door>(); d.scene = "Interiors"; d.spawn = spawn; d.label = label;
        Spot("At" + spawn, p + Vector3.forward * .4f); var b = new Build(new GameObject("Sign").transform); b.root.SetParent(g.transform, false); b.root.rotation = Quaternion.Euler(0, 180, 0); bool wall = Facade(p, out var face); b.root.position = wall ? face : Verge(p);
        if (wall) { b.Box(Dark, 0, 0, 0, .95f, .95f, .08f); b.Box(GoldM, 0, .95f, 0, 1.05f, .08f, .12f); b.Finish("Sign"); b.Icon(icon, 0, .47f, -.08f, .75f); }
        else { b.Box(Dark, -.62f, -.3f, 0, .14f, 3, .14f, true); b.Box(Dark, 0, 2.42f, 0, 1.3f, .1f, .1f); b.Box(GoldM, -.62f, 2.7f, 0, .2f, .06f, .2f); foreach (int s in new[] { -1, 1 }) b.Box(GoldM, .05f + s * .3f, 2.2f, 0, .03f, .24f, .03f); b.Box(Dark, .05f, 1.36f, 0, .9f, .86f, .07f); b.Finish("Sign"); b.Icon(icon, .05f, 1.79f, -.08f, .7f); }
        Debug.Log($"[RPG] sign {name}: {(wall ? "on the wall" : "on a post")} at {b.root.position}"); var shop = Behind(p + Vector3.up * 2); if (shop && wall) { var c = b.root.gameObject.AddComponent<Cling>(); c.to = new[] { shop }; } else if (wall) Debug.Log("[RPG] WARN no house behind the sign of " + name); Glow(b.root, new Color(1, .75f, .42f), 4, .8f);
    }
    static Animal Beast(string kind, string sheet, Vector3 at, float wander, string quest = null, string flag = null, string item = null)
    { var g = new GameObject("Animal " + sheet); g.transform.SetParent(root); g.transform.position = Snap(at, sheet, .4f, 1f); var a = Agent(g, kind == "cow" ? .55f : kind == "camel" ? .7f : .3f); a.avoidancePriority = 80; a.acceleration = 6; a.angularSpeed = 0; var s = new GameObject("Sprite", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>(); s.transform.SetParent(g.transform, false); s.sharedMaterial = spriteMat; s.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; s.receiveShadows = true; var n = g.AddComponent<Animal>(); n.kind = kind; n.sheet = sheet; n.wander = wander; n.needsQuest = quest; n.flag = flag; n.questItem = item; return n; }
    static void Note(Vector3 at, string label, string heading, params string[] pages) { var g = new GameObject("Read " + heading); g.transform.SetParent(root); g.transform.position = at; var r = g.AddComponent<Readable>(); r.label = label; r.heading = heading; r.pages = pages; }
}
