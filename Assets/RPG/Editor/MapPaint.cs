using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading.Tasks; using RPG; using UnityEditor; using UnityEngine; using UnityEngine.AI;

/// Draws a map the way an illustrator would: paper, ink and flat colour. Everything on it is measured from the scene: where you can walk, roads, water, walls and every roof.
public static partial class MapPaint
{
    const byte Ground = 0, Roof = 1, Wall = 2, Deck = 3, Quay = 4, Sea = 5;
    static Vector3 C(float r, float g, float b) => new Vector3(r, g, b); static readonly Vector3 Ink = C(.23f, .16f, .12f), Paper = C(.86f, .76f, .57f), Road = C(.95f, .87f, .68f), RoadInk = C(.52f, .38f, .24f), Street = C(.93f, .85f, .69f), Water = C(.45f, .64f, .66f), Deep = C(.33f, .51f, .57f), Foam = C(.72f, .83f, .8f);
    struct Look { public Vector3 far, near, leaf, roof; public bool pine; }
    static Look Of(string s) => s == "Whisperwood" ? new Look { far = C(.45f, .52f, .36f), near = C(.74f, .74f, .5f), leaf = C(.3f, .42f, .28f), roof = C(.62f, .44f, .3f), pine = true } : s == "Greenhollow" ? new Look { far = C(.6f, .65f, .4f), near = C(.82f, .8f, .55f), leaf = C(.42f, .52f, .27f), roof = C(.7f, .37f, .25f) } : s == "Saltcove" ? new Look { far = C(.62f, .66f, .43f), near = C(.93f, .84f, .62f), leaf = C(.4f, .52f, .31f), roof = C(.31f, .49f, .62f) } : s == "Frostpeak" ? new Look { far = C(.68f, .75f, .8f), near = C(.94f, .94f, .9f), leaf = C(.4f, .53f, .56f), roof = C(.4f, .48f, .62f), pine = true } : s == "Suncleft" ? new Look { far = C(.8f, .58f, .4f), near = C(.92f, .76f, .55f), leaf = C(.5f, .56f, .3f), roof = C(.88f, .68f, .48f) } : s == "Fenmere" ? new Look { far = C(.47f, .54f, .38f), near = C(.72f, .72f, .47f), leaf = C(.38f, .5f, .3f), roof = C(.72f, .58f, .36f) } : new Look { far = C(.58f, .62f, .39f), near = C(.82f, .79f, .55f), leaf = C(.4f, .5f, .27f), roof = C(.68f, .37f, .26f) };

    /// One area as numbers. Grids are half a metre a cell and pictures are W by H, both turned so that right is smaller x and up is smaller z, as on the screen.
    class Area
    {
        public string scene; public float x0, z0, w, h, cell, px; public int gw, gh, W, H; public bool[] wet, town; public float[] walk, road, field, height; public Vector3[] far, near; public byte[] kind, tone; public ushort[] id; public List<Vector3> roofs = new List<Vector3> { Vector3.zero }; public List<(float x, float z, float size, int kind)> marks = new List<(float, float, float, int)>(); public Look look; public float stroke = 1, gain = 1; public float[] expo; public Rect land;
        public int At(float x, float z) { int i = Mathf.Clamp((int)((x0 + w - x) / cell), 0, gw - 1), j = Mathf.Clamp((int)((z0 + h - z) / cell), 0, gh - 1); return j * gw + i; }
        public Vector2 Mid(int i, int j) => new Vector2(x0 + w - (i + .5f) * cell, z0 + h - (j + .5f) * cell);
    }
    static float Get(float[] g, Area a, float u, float v) { u = Mathf.Clamp(u - .5f, 0, a.gw - 1.001f); v = Mathf.Clamp(v - .5f, 0, a.gh - 1.001f); int i = (int)u, j = (int)v; float fx = u - i, fy = v - j; int n = j * a.gw + i; return (g[n] * (1 - fx) + g[n + 1] * fx) * (1 - fy) + (g[n + a.gw] * (1 - fx) + g[n + a.gw + 1] * fx) * fy; }
    static Vector3 Get(Vector3[] g, Area a, float u, float v) { u = Mathf.Clamp(u - .5f, 0, a.gw - 1.001f); v = Mathf.Clamp(v - .5f, 0, a.gh - 1.001f); int i = (int)u, j = (int)v; int n = j * a.gw + i; return Vector3.LerpUnclamped(Vector3.LerpUnclamped(g[n], g[n + 1], u - i), Vector3.LerpUnclamped(g[n + a.gw], g[n + a.gw + 1], u - i), v - j); }
    static float[] Soft(float[] a, int w, int h, int r, int times = 2)
    {
        for (int t = 0; t < times; t++) { var b = new float[a.Length]; Parallel.For(0, h, j => { for (int i = 0; i < w; i++) { float s = 0; for (int k = -r; k <= r; k++) s += a[j * w + Mathf.Clamp(i + k, 0, w - 1)]; b[j * w + i] = s / (2 * r + 1); } }); var c = new float[a.Length]; Parallel.For(0, w, i => { for (int j = 0; j < h; j++) { float s = 0; for (int k = -r; k <= r; k++) s += b[Mathf.Clamp(j + k, 0, h - 1) * w + i]; c[j * w + i] = s / (2 * r + 1); } }); a = c; } return a;
    }
    static Vector3[] Soft(Vector3[] a, int w, int h, int r) { var x = Soft(a.Select(v => v.x).ToArray(), w, h, r); var y = Soft(a.Select(v => v.y).ToArray(), w, h, r); var z = Soft(a.Select(v => v.z).ToArray(), w, h, r); return a.Select((_, i) => new Vector3(x[i], y[i], z[i])).ToArray(); }
    /// Cells to the nearest cell that is on.
    static float[] Away(System.Func<int, bool> on, int w, int h)
    {
        var d = new float[w * h]; for (int i = 0; i < d.Length; i++) d[i] = on(i) ? 0 : 9999; void Pull(int n, int i, int j, float c) { if (i >= 0 && j >= 0 && i < w && j < h) d[n] = Mathf.Min(d[n], d[j * w + i] + c); }
        for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { int n = j * w + i; Pull(n, i - 1, j, 1); Pull(n, i, j - 1, 1); Pull(n, i - 1, j - 1, 1.414f); Pull(n, i + 1, j - 1, 1.414f); } for (int j = h - 1; j >= 0; j--) for (int i = w - 1; i >= 0; i--) { int n = j * w + i; Pull(n, i + 1, j, 1); Pull(n, i, j + 1, 1); Pull(n, i + 1, j + 1, 1.414f); Pull(n, i - 1, j + 1, 1.414f); } return d;
    }
    /// Fills gaps and drops specks smaller than this many cells, such as the feet of stalls and trees.
    static void Tidy(bool[] g, int w, int h, int least, bool holes = false)
    {
        var seen = new bool[g.Length]; var stack = new Stack<int>(); var part = new List<int>(); for (int s = 0; s < g.Length; s++) { if (seen[s]) continue; bool v = g[s]; part.Clear(); stack.Push(s); seen[s] = true; while (stack.Count > 0) { int n = stack.Pop(); part.Add(n); int i = n % w, j = n / w; void Try(int a, int b) { if (a < 0 || b < 0 || a >= w || b >= h) return; int m = b * w + a; if (!seen[m] && g[m] == v) { seen[m] = true; stack.Push(m); } } Try(i - 1, j); Try(i + 1, j); Try(i, j - 1); Try(i, j + 1); } if (part.Count < least && !(holes && v)) foreach (int n in part) g[n] = !v; }
    }

    // ---------------------------------------------------------------- measuring a scene
    static readonly Dictionary<string, Area> done = new Dictionary<string, Area>();
    public static Atlas.Sheet Draw(string scene, string dir)
    {
        var v = NavMesh.CalculateTriangulation().vertices; var a = new Area { scene = scene, look = Of(scene), cell = .5f, x0 = v.Min(p => p.x) - 14, z0 = v.Min(p => p.z) - 14 }; a.w = v.Max(p => p.x) + 14 - a.x0; a.h = v.Max(p => p.z) + 14 - a.z0; a.gw = Mathf.CeilToInt(a.w / a.cell); a.gh = Mathf.CeilToInt(a.h / a.cell); a.w = a.gw * a.cell; a.h = a.gh * a.cell; a.px = 2 * Mathf.Floor(10 * 2000 / Mathf.Max(a.w, a.h)) / 10; a.W = Mathf.RoundToInt(a.w * a.px / 2) * 2; a.H = Mathf.RoundToInt(a.h * a.px / 2) * 2;
        Measure(a); Daylight(Far + 500); Print(a, Snap(a), $"{dir}/{scene}.jpg"); Shapes(a); done[scene] = a; var t = new Texture2D(a.gw, a.gh, TextureFormat.RGBA32, false); t.SetPixels(a.walk.Select(q => new Color(1, 1, 1, Mathf.InverseLerp(.35f, .65f, q))).ToArray()); File.WriteAllBytes($"{dir}/{scene} walk.png", t.EncodeToPNG()); Object.DestroyImmediate(t); return new Atlas.Sheet { scene = scene, x = a.x0, z = a.z0, w = a.w, h = a.h };
    }
    static void Measure(Area a)
    {
        int n = a.gw * a.gh; var ter = Object.FindObjectOfType<Terrain>(); var td = ter.terrainData; var o = ter.transform.position; a.land = new Rect(o.x + 1, o.z + 1, td.size.x - 2, td.size.z - 2); var am = td.GetAlphamaps(0, 0, td.alphamapWidth, td.alphamapHeight); int A = td.alphamapWidth; var names = td.terrainLayers.Select(l => l.name).ToArray(); bool port = a.scene == "game", kit = names.Any(x => x.EndsWith("Paving"));
        int L(string s) => System.Array.FindIndex(names, x => x.EndsWith(s)); int path = L("Path"), pave = L("Paving"), crop = a.scene == "Greenhollow" ? L("Extra") : L("Field"), extra = a.scene == "Saltcove" ? L("Extra") : -1, stone = -1; if (port) { stone = WorldBuilder.Classify(td.terrainLayers.Take(names.Length - 3).ToArray()).Item3; path = L("Track"); } else if (!kit) { var c = WorldBuilder.Classify(td.terrainLayers.Take(names.Length - 1).ToArray()); path = c.Item2; stone = c.Item3; }
        var seas = Object.FindObjectsOfType<MeshRenderer>().Where(r => (r.name == "Water" || r.name == "Plane") && r.bounds.size.x > 20).Select(r => r.bounds).ToArray(); var start = GameObject.Find("Player").transform.position; NavMesh.SamplePosition(start, out var home, 5, NavMesh.AllAreas); var boat = Object.FindObjectOfType<Boat>(); int mask = ~(1 << 2 | 1 << 4);
        a.wet = new bool[n]; a.town = new bool[n]; a.height = new float[n]; var open = new bool[n]; var road = new float[n]; var field = new float[n]; a.near = new Vector3[n]; a.far = new Vector3[n]; var sure = new Dictionary<Vector2Int, bool>();
        for (int j = 0; j < a.gh; j++) for (int i = 0; i < a.gw; i++)
            {
                int k = j * a.gw + i; var p = a.Mid(i, j); float qx = Mathf.Clamp(p.x, o.x + .5f, o.x + td.size.x - .5f), qz = Mathf.Clamp(p.y, o.z + .5f, o.z + td.size.z - .5f), y = ter.SampleHeight(new Vector3(qx, 0, qz)) + o.y; a.height[k] = y; a.wet[k] = seas.Any(b => qx > b.min.x && qx < b.max.x && qz > b.min.z && qz < b.max.z && y < b.max.y);
                bool built = false; if (Physics.Raycast(new Vector3(p.x, 150, p.y), Vector3.down, out var hit, 300, mask, QueryTriggerInteraction.Ignore) && NavMesh.SamplePosition(hit.point, out var on, .6f, NavMesh.AllAreas) && Mathf.Abs(on.position.y - hit.point.y) < .7f) { open[k] = Zone.Reachable(home.position, on.position) || boat && Zone.Reachable(boat.isleLand, on.position); built = !(hit.collider is TerrainCollider); }
                int s = Mathf.Clamp((int)((qx - o.x) / td.size.x * A), 0, A - 1), t = Mathf.Clamp((int)((qz - o.z) / td.size.z * A), 0, A - 1); float W(int q) => q < 0 ? 0 : am[t, s, q]; bool inside = port && WorldBuilder.Away(p) <= 0 && p.y < 240; a.town[k] = inside || W(pave) > .35f; road[k] = inside ? 0 : W(path) + (port ? W(stone) : 0); if (!port && !kit) a.town[k] = W(stone) > .5f && p.y < 70; field[k] = W(crop);
                a.near[k] = Vector3.Lerp(a.look.near, C(.79f, .79f, .53f), W(extra)); a.far[k] = a.look.far;
            }
        Tidy(open, a.gw, a.gh, 90); a.walk = Soft(open.Select(b => b ? 1f : 0).ToArray(), a.gw, a.gh, 1); a.road = Soft(road, a.gw, a.gh, 2); a.field = Soft(field, a.gw, a.gh, 1); a.near = Soft(a.near, a.gw, a.gh, 3); Tidy(a.wet, a.gw, a.gh, 60);
        foreach (var t in Object.FindObjectsOfType<Transform>()) if (Veil.Root(t) == t && (t.name.StartsWith("Tree") || t.name.StartsWith("Rock")) && t.GetComponentInChildren<Renderer>() is Renderer r && r.enabled) { var p = t.position; if (p.x < a.x0 || p.z < a.z0 || p.x > a.x0 + a.w || p.z > a.z0 + a.h) continue; int k = a.At(p.x, p.z); bool tree = t.name.StartsWith("Tree"); if (a.town[k] && tree || a.wet[k] && tree) continue; float size = tree ? open[k] ? 2 : 2.7f : Mathf.Clamp(r.bounds.extents.x * .8f, .6f, 2.2f); if (!tree && size < 1) continue; a.marks.Add((p.x, p.z, size, tree ? a.look.pine ? 1 : 0 : 2)); }
        Fill(a, open, 5.2f, 2.7f);
    }
    /// Woods, and hills where the land is high, on everything the player cannot reach.
    static void Fill(Area a, bool[] open, float gap, float size)
    {
        var rnd = new System.Random(7); float R(float lo, float hi) => lo + (float)rnd.NextDouble() * (hi - lo); var wide = Away(k => open[k] || a.wet[k], a.gw, a.gh); var cells = new Dictionary<(int, int), List<Vector2>>(); void Note(Vector2 p) { var c = ((int)(p.x / gap), (int)(p.y / gap)); if (!cells.TryGetValue(c, out var l)) cells[c] = l = new List<Vector2>(); l.Add(p); } bool Free(Vector2 p, float g) { int x = (int)(p.x / gap), z = (int)(p.y / gap); for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) if (cells.TryGetValue((x + i, z + j), out var l) && l.Any(q => (q - p).sqrMagnitude < g * g)) return false; return true; }
        foreach (var m in a.marks) Note(new Vector2(m.x, m.z)); int tries = (int)(a.w * a.h * .8f / (size * size)); for (int i = 0; i < tries; i++) { var p = new Vector2(R(a.x0, a.x0 + a.w), R(a.z0, a.z0 + a.h)); int k = a.At(p.x, p.y); float d = wide[k] * a.cell; bool peak = a.scene == "Frostpeak" && d > size * 3.6f && rnd.NextDouble() < .06; if (d < size * .7f || a.town[k] || a.road[k] > .3f || !Free(p, peak ? size * 3 : gap * .82f)) continue; Note(p); if (peak) { for (int q = 0; q < 6; q++) Note(p + new Vector2(Mathf.Cos(q), Mathf.Sin(q)) * size * 2); a.marks.Add((p.x, p.y, size * R(2.6f, 3.6f), 3)); } else a.marks.Add((p.x, p.y, size * R(.85f, 1.15f), a.look.pine ? 1 : 0)); }
    }
    static readonly Dictionary<Material, Vector3> slates = new Dictionary<Material, Vector3>();
    /// The colour of a tiled roof, brought into the range of the map's inks.
    static Vector3 Slate(Material m)
    {
        if (slates.TryGetValue(m, out var v)) return v; var rt = RenderTexture.GetTemporary(8, 8); Graphics.Blit(m.mainTexture, rt); RenderTexture.active = rt; var x = new Texture2D(8, 8); x.ReadPixels(new Rect(0, 0, 8, 8), 0, 0); var p = x.GetPixels(); RenderTexture.active = null; RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(x); var c = new Color(p.Average(q => q.r) * m.color.r, p.Average(q => q.g) * m.color.g, p.Average(q => q.b) * m.color.b); Color.RGBToHSV(c, out float h, out float s, out float l); c = Color.HSVToRGB(h, Mathf.Clamp(s * 1.05f, .22f, .56f), .64f); return slates[m] = C(c.r, c.g, c.b);
    }
    /// How far things lean up the page for every metre of height. The ground itself stays exact, so marks and roads are still where they should be.
    const float Lean = .45f;
    /// Seen from above and a little from the south: which thing each point belongs to, and how much light its slope catches. Upright fronts are marked, and get windows.
    static void Shapes(Area a)
    {
        var sh = ShaderUtil.CreateShaderAsset("Shader \"Hidden/MapShape\" { Properties { _Id (\"Id\", Vector) = (0,0,0,0) _Up (\"Up\", Vector) = (0,0,0,0) } SubShader { Tags { \"RenderType\"=\"Opaque\" } Cull Off Pass { CGPROGRAM\n#pragma vertex v\n#pragma fragment f\n#include \"UnityCG.cginc\"\nfloat4 _Id, _Up; struct o { float4 p : SV_POSITION; float3 n : TEXCOORD0; float3 w : TEXCOORD1; }; o v(appdata_base i) { o r; float3 w = mul(unity_ObjectToWorld, i.vertex).xyz; r.w = float3(w.x, w.y - _Up.x, w.z); w.z -= _Up.y * max(0, w.y - _Up.x); r.p = mul(UNITY_MATRIX_VP, float4(w, 1)); r.n = UnityObjectToWorldNormal(i.normal); return r; } float4 f(o i) : SV_Target { float3 n = normalize(i.n); if (_Up.y > 0) clip(i.w.y + .4); if (n.y < 0) n = -n; bool front = _Up.y > 0 && n.y < .35; if (front) { if (_Up.z > 0) { float a = frac(i.w.x / 2.1), b = frac(i.w.y / 2.9); if (a > .32 && a < .68 && b > .36 && b < .72) return float4(_Id.x, _Id.y, _Id.z + 128.0 / 255, 0); } return float4(_Id.x, _Id.y, _Id.z + 128.0 / 255, i.w.y < .5 ? .5 : 1); } return float4(_Id.x, _Id.y, _Id.z, saturate(dot(n, normalize(float3(.55, .62, -.55))))); } ENDCG } } }", false);
        var mats = new Dictionary<(int, int, float), Material>(); Material M(int kind, int id, float foot = 0) { if (!mats.TryGetValue((kind, id, foot), out var m)) { m = new Material(sh); m.SetVector("_Id", new Vector4(kind / 255f, id % 256 / 255f, id / 256 / 255f, 0)); if (kind == Roof || kind == Wall) m.SetVector("_Up", new Vector4(foot, Lean, kind == Roof ? 1 : 0, 0)); mats[(kind, id, foot)] = m; } return m; }
        foreach (var g in Object.FindObjectsOfType<LODGroup>()) g.enabled = false; var ids = new Dictionary<Transform, int>(); var feet = new Dictionary<Transform, float>(); foreach (var r in Object.FindObjectsOfType<Renderer>())
        {
            var t = Veil.Root(r.transform); string s = t.name; bool Is(params string[] w) => w.Any(q => s.StartsWith(q)); int kind = !(r is MeshRenderer) || r.name == "Halo" || r.name == "light" || !r.enabled ? -1 : Is("House", "Shed", "Outhouse", "Lighthouse", "Hut") ? Roof : Is("Wall", "Gatehouse", "Arch", "Town wall") && !Is("Gatehouse") || Is("Gatehouse") && r.name != "Gate trim" && !r.name.StartsWith("Bars") ? Wall : Is("Pier", "Dock", "Bridge", "Wooden_Stairs") ? Deck : Is("Edge_El", "Road", "Stairs") ? Quay : (r.name == "Water" || r.name == "Plane") && r.bounds.size.x > 20 ? Sea : s.StartsWith("Far") ? Ground : -1;
            if (kind < 0) { r.enabled = false; continue; } if (!ids.TryGetValue(t, out int id)) { id = 0; if (kind == Roof) { id = a.roofs.Count; var c = a.look.roof; var own = r.sharedMaterials.FirstOrDefault(q => q && q.HasProperty("_Roof")); if (own) { var q = own.GetColor("_Roof"); float hue; Color.RGBToHSV(q, out hue, out float sat, out _); var w = Color.HSVToRGB(hue, Mathf.Min(sat, .52f), .64f); c = C(w.r, w.g, w.b); } else { var tile = r.sharedMaterials.FirstOrDefault(q => q && q.mainTexture && q.mainTexture.name.EndsWith("Tiles")); if (tile) c = Slate(tile); }
                float f = .94f + .12f * ((t.position.x * 7.3f + t.position.z * 3.1f) % 1 + 1) % 1; a.roofs.Add(c * f); } ids[t] = id; } float foot = 0; if (kind == Roof || kind == Wall) { var spot = kind == Roof ? t : r.transform; if (!feet.TryGetValue(spot, out foot)) { var b = r.bounds; foreach (var o in kind == Roof ? t.GetComponentsInChildren<MeshRenderer>() : new[] { (MeshRenderer)r }) b.Encapsulate(o.bounds); foot = NavMesh.SamplePosition(new Vector3(b.center.x, Mathf.Lerp(b.min.y, b.max.y, .3f), b.max.z), out var on, 9, NavMesh.AllAreas) && on.position.y > b.min.y - 1 && on.position.y < b.center.y ? on.position.y : b.min.y; feet[spot] = foot; } } r.sharedMaterials = Enumerable.Repeat(M(kind, id, foot), r.sharedMaterials.Length).ToArray(); r.enabled = true;
        }
        foreach (var t in Object.FindObjectsOfType<Terrain>()) { t.materialTemplate = M(Ground, 0); t.drawTreesAndFoliage = false; t.drawInstanced = false; t.heightmapPixelError = 1; }
        bool fog = RenderSettings.fog; RenderSettings.fog = false; var cam = new GameObject("map cam").AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = a.h / 2; cam.aspect = a.w / a.h; cam.farClipPlane = 400; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0, 0, 0, .5f); cam.renderingPath = RenderingPath.Forward; cam.allowHDR = cam.allowMSAA = false; cam.transform.SetPositionAndRotation(new Vector3(a.x0 + a.w / 2, 200, a.z0 + a.h / 2), Quaternion.LookRotation(Vector3.down, Vector3.back));
        var rt = new RenderTexture(a.W, a.H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear); cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var tx = new Texture2D(a.W, a.H, TextureFormat.RGBA32, false, true); tx.ReadPixels(new Rect(0, 0, a.W, a.H), 0, 0); RenderTexture.active = null; var px = tx.GetPixels32(); a.kind = new byte[px.Length]; a.tone = new byte[px.Length]; a.id = new ushort[px.Length]; Parallel.For(0, px.Length, i => { a.kind[i] = px[i].r; a.id[i] = (ushort)(px[i].g + px[i].b * 256); a.tone[i] = px[i].a; }); Object.DestroyImmediate(tx); cam.targetTexture = null; Object.DestroyImmediate(rt); Object.DestroyImmediate(cam.gameObject); RenderSettings.fog = fog;
    }

    // ---------------------------------------------------------------- drawing it
    static float Step(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
    static void Paint(Area a, string file)
    {
        int W = a.W, H = a.H, gw = a.gw; float per = 1 / (a.px * a.cell), k = a.stroke, cell = a.cell; var wetSoft = Soft(a.wet.Select(b => b ? 1f : 0).ToArray(), gw, a.gh, 2); var shore = Soft(Away(i => wetSoft[i] < .5f, gw, a.gh), gw, a.gh, 1); var fromWalk = Soft(Away(i => a.walk[i] > .5f, gw, a.gh), gw, a.gh, 1); var inTown = Soft(a.town.Select(b => b ? 1f : 0).ToArray(), gw, a.gh, 2); var grain = new float[256 * 256]; var rnd = new System.Random(3); for (int i = 0; i < grain.Length; i++) grain[i] = (float)rnd.NextDouble() - .5f; var blot = new float[gw * a.gh]; for (int j = 0; j < a.gh; j++) for (int i = 0; i < gw; i++) blot[j * gw + i] = Mathf.PerlinNoise(i * .021f / k + 3, j * .021f / k + 9) * .6f + Mathf.PerlinNoise(i * .07f / k, j * .07f / k + 5) * .4f - .5f;
        var c = new Vector3[W * H]; var solid = new bool[W * H]; Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int n = y * W + x; float u = (x + .5f) * per, v = (y + .5f) * per; float walk = Get(a.walk, a, u, v), wet = Get(wetSoft, a, u, v), b = Get(blot, a, u, v); Vector3 col; int kind = a.kind[n];
                if (wet > .5f)
                {
                    float d = Get(shore, a, u, v) * cell / k; col = Vector3.Lerp(Water, Deep, Step(1, 26, d + b * 8)); foreach (var (at, wide, how) in new[] { (1.3f, .22f, .6f), (3.1f, .17f, .38f), (5.6f, .14f, .22f) }) col = Vector3.Lerp(col, Foam, how * (1 - Step(wide * .6f, wide * 1.4f, Mathf.Abs(d + b * 1.2f - at)))); col = Vector3.Lerp(Ink, col, Step(.18f, .34f, d + .05f));
                }
                else
                {
                    float town = Get(inTown, a, u, v), rd = Get(a.road, a, u, v), f = Get(a.field, a, u, v); var far = Get(a.far, a, u, v); var near = Get(a.near, a, u, v); float d = Get(fromWalk, a, u, v) * cell / k; far *= 1 + b * .2f; near *= 1 + b * .1f; far = Vector3.Lerp(far * .74f, far, Step(0, 4.5f, d)); col = walk > .5f ? near : far;
                    if (f > .5f) { float row = Mathf.Repeat(v * cell, 2.2f); col = row < 1.1f ? C(.83f, .68f, .4f) : C(.75f, .58f, .33f); col *= 1 + b * .1f; } else if (f > .4f) col = RoadInk;
                    if (town > .5f) { if (walk > .5f) col = Street * (1 + b * .07f); } else { if (walk > .5f && rd > .42f) col = rd > .52f ? Road : Vector3.Lerp(col, RoadInk, .62f); else if (walk <= .5f && rd > .5f) col = Vector3.Lerp(col, Road, .55f); float e = Mathf.Abs(walk - .5f); if (e < .2f) col = Vector3.Lerp(Vector3.Lerp(col, Ink, .8f), col, Step(.06f, .2f, e)); }
                    if (town > .5f && Mathf.Abs(walk - .5f) < .16f) col = Vector3.Lerp(col, RoadInk, .55f);
                }
                if (kind >= Roof && kind <= Quay)
                {
                    int r = Mathf.Max(1, Mathf.RoundToInt(.13f * a.px * Mathf.Min(k, 1))); bool edge = false, seam = false; foreach (var (i, j) in new[] { (r, 0), (-r, 0), (0, r), (0, -r) }) { int p = Mathf.Clamp(x + i, 0, W - 1), q = Mathf.Clamp(y + j, 0, H - 1), m = q * W + p; if (a.kind[m] != kind || a.id[m] % 32768 != a.id[n] % 32768) edge = true; else if (a.id[m] != a.id[n]) seam = true; } float l = a.tone[n] / 255f; l = l < .4f ? .87f : l < .62f ? .96f : l < .8f ? 1.04f : 1.18f;
                    if (kind == Quay) { if (walk <= .5f && wet <= .5f || wet > .5f) { col = C(.74f, .67f, .55f) * (edge ? .7f : 1); } }
                    else { bool front = a.id[n] >= 32768; int own = a.id[n] % 32768; if (front) { l = a.tone[n] < 40 ? .42f : a.tone[n] < 160 ? .88f : 1; } var body = front && kind == Roof ? (l < .5f ? C(.62f, .49f, .39f) : C(.93f, .84f, .68f) * l) : front ? C(.63f, .58f, .52f) * l : kind == Roof ? a.roofs[Mathf.Min(own, a.roofs.Count - 1)] * l : kind == Wall ? C(.77f, .72f, .64f) * Mathf.Min(l, 1.1f) : C(.76f, .6f, .41f) * (Mathf.Repeat(v * cell, .8f) < .16f ? .84f : 1); col = edge ? Vector3.Lerp(body, Ink, kind == Deck ? .6f : kind == Wall || front ? .62f : .8f) : seam ? Vector3.Lerp(body, Ink, .22f) : body; solid[n] = true; }
                }
                c[n] = col;
            }
        });
        // a soft shadow under roofs and walls, falling down and to the left
        int sx = Mathf.RoundToInt(.7f * a.px * Mathf.Min(k, 1)); if (k < 2) Parallel.For(0, H, y => { for (int x = 0; x < W; x++) { int n = y * W + x; if (solid[n]) continue; for (int s = 1; s <= sx; s += 2) { int p = x + s, q = y + s; if (p >= W || q >= H) break; int m = q * W + p; if (a.kind[m] == Roof || a.kind[m] == Wall) { c[n] = Vector3.Scale(c[n], C(.74f, .72f, .76f)); break; } } } });
        foreach (var m in a.marks.OrderBy(m => m.z)) Glyph(a, c, solid, m.x, m.z, m.size, m.kind);
        int w2 = W / 2, h2 = H / 2; var o = new Color[w2 * h2]; Parallel.For(0, h2, y => { for (int x = 0; x < w2; x++) { int n = y * 2 * W + x * 2; var q = (c[n] + c[n + 1] + c[n + W] + c[n + W + 1]) / 4; q = Vector3.Lerp(q, Vector3.Scale(q, Paper) * 1.22f, .42f); q *= 1 + grain[(y & 255) * 256 + (x & 255)] * .035f; float e = Mathf.Min(Mathf.Min(x, w2 - x), Mathf.Min(y, h2 - y)) / (float)w2; q = Vector3.Lerp(Vector3.Scale(q, C(.66f, .56f, .46f)), q, Step(0, .05f, e + (Get(blot, a, x * 2 * per, y * 2 * per)) * .02f)); o[y * w2 + x] = new Color(q.x, q.y, q.z, 1); } });
        var t = new Texture2D(w2, h2, TextureFormat.RGB24, false); t.SetPixels(o); File.WriteAllBytes(file, t.EncodeToJPG(92)); Object.DestroyImmediate(t); Debug.Log($"[RPG] map drawn: {file} {w2}x{h2}");
    }
    /// 0 a leafy tree, 1 a pine, 2 a rock, 3 a mountain, 4 a house.
    static void Glyph(Area a, Vector3[] c, bool[] solid, float wx, float wz, float s, int kind)
    {
        float cx = (a.x0 + a.w - wx) * a.px, cy = (a.z0 + a.h - wz) * a.px, r = s * a.px, ink = Mathf.Max(1.3f, .17f * a.px * a.stroke); int k0 = a.At(wx, wz); var leaf = a.look.leaf; if (a.stroke > 1) leaf = Vector3.Scale(a.far[k0], C(.66f, .78f, .62f)); float vary = .92f + .16f * Mathf.Repeat(wx * 3.7f + wz * 1.9f, 1);
        int x0 = Mathf.Max(0, (int)(cx - r * 1.5f)), x1 = Mathf.Min(a.W - 1, (int)(cx + r * 1.5f)), y0 = Mathf.Max(0, (int)(cy - r * 1.2f)), y1 = Mathf.Min(a.H - 1, (int)(cy + r * 2.4f)); for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
            {
                int n = y * a.W + x; if (solid[n]) continue; float u = (x - cx) / r, v = (y - cy) / r, d; Vector3 col;   // d: distance inside the outline, in glyph sizes
                if (kind == 0) { float d1 = .78f - new Vector2(u, v - .75f).magnitude, d2 = .5f - new Vector2(u + .5f, v - .42f).magnitude, d3 = .5f - new Vector2(u - .5f, v - .42f).magnitude; d = Mathf.Max(d1, Mathf.Max(d2, d3)); col = leaf * ((u - .1f) * .7f - (v - .7f) * .7f > .12f ? .8f : -u + v > .95f ? 1.2f : 1); if (d < 0 && Mathf.Abs(u) < .13f && v > -.45f && v < .3f) { c[n] = Ink; continue; } }
                else if (kind == 1) { float t = Mathf.Repeat(v / .62f, 1), row = Mathf.Floor(v / .62f); d = v < 0 || v > 1.86f ? -1 : (.86f - row * .2f) * (1 - t * (row > 1.5f ? 1 : .62f)) - Mathf.Abs(u); d = Mathf.Min(d * .8f, v < .31f ? v : 9); col = leaf * (u > .08f ? .8f : 1.12f); if (d < 0 && Mathf.Abs(u) < .13f && v > -.35f && v <= 0) { c[n] = Ink; continue; } }
                else if (kind == 2) { d = Mathf.Min(.8f - new Vector2(u, v * 1.35f - .15f).magnitude, v + .45f); col = C(.62f, .59f, .55f) * (u - v * .6f > .1f ? .8f : 1.08f); }
                else if (kind == 3) { float top = 1.75f + .06f * Mathf.Sin(u * 23), side = u < .1f ? 1.55f : 1.75f; d = Mathf.Min((top - v - Mathf.Abs(u) * side) * .55f, v + .02f); bool lit = u < .06f * Mathf.Sin(v * 9) - .02f; col = v > 1.05f + .13f * Mathf.Sin(u * 17) ? C(.97f, .97f, .96f) * (lit ? 1 : .86f) : C(.6f, .63f, .68f) * (lit ? 1.08f : .76f); }
                else { float roof = 1.25f - v - Mathf.Abs(u) * .75f; bool up = v > .5f; d = up ? Mathf.Min(roof * .8f, v - .5f + .3f) : Mathf.Min(.72f - Mathf.Abs(u), v + .1f); col = up ? a.roofs[1 + k0 % (a.roofs.Count - 1)] * (u > 0 ? .86f : 1.1f) : C(.93f, .85f, .7f) * (u > 0 ? .9f : 1); }
                if (d <= 0) continue; float px = d * r; c[n] = px < ink ? Vector3.Lerp(col * vary, Ink, kind == 3 ? .8f : .68f) : col * vary;
            }
    }

    // ---------------------------------------------------------------- the whole country on one sheet
    const float Gap = 34;
    /// Where each area lies on the country's map, worked out from its gates: the gate you leave by faces the gate you arrive at.
    static Dictionary<string, Vector2> Places(Atlas at)
    {
        Vector2 Way(string s, string to) { var o = at.spots.First(w => w.kind == "way" && w.scene == s && w.id == to); return new Vector2(o.pos.x, o.pos.z); } var d = new Dictionary<string, Vector2> { ["game"] = Vector2.zero };
        void Join(string from, string to, Vector2 dir, float gap) => d[to] = d[from] + Way(from, to) + dir * gap - Way(to, from); Join("game", "Greenhollow", Vector2.down, Gap); Join("Greenhollow", "Frostpeak", Vector2.down, Gap); Join("game", "Whisperwood", Vector2.right, Gap); Join("game", "Saltcove", new Vector2(-1, .2f).normalized, 205); Join("Saltcove", "Suncleft", Vector2.left, Gap); Join("Whisperwood", "Fenmere", Vector2.up, Gap); return d;
    }
    public static void Country(Atlas at, string dir)
    {
        var place = Places(at); var a = new Area { scene = "World", cell = 1.5f, stroke = 3.4f }; float x0 = 999, x1 = -999, z0 = 999, z1 = -999; foreach (var s in done.Values) { var o = place[s.scene]; x0 = Mathf.Min(x0, s.x0 + o.x); x1 = Mathf.Max(x1, s.x0 + s.w + o.x); z0 = Mathf.Min(z0, s.z0 + o.y); z1 = Mathf.Max(z1, s.z0 + s.h + o.y); }
        a.x0 = x0 - 45; a.z0 = z0 - 40; a.w = x1 + 45 - a.x0; a.h = z1 + 25 - a.z0; a.gw = Mathf.CeilToInt(a.w / a.cell); a.gh = Mathf.CeilToInt(a.h / a.cell); a.w = a.gw * a.cell; a.h = a.gh * a.cell; a.px = 2 * 2000 / Mathf.Max(a.w, a.h); a.W = Mathf.RoundToInt(a.w * a.px / 2) * 2; a.H = Mathf.RoundToInt(a.h * a.px / 2) * 2; a.look = Of("game"); a.roofs.AddRange(new[] { "game", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere" }.Select(s => Of(s).roof));
        int n = a.gw * a.gh; a.wet = new bool[n]; a.town = new bool[n]; a.walk = new float[n]; a.road = new float[n]; a.field = new float[n]; a.near = new Vector3[n]; a.far = new Vector3[n]; a.kind = new byte[a.W * a.H]; a.tone = new byte[a.W * a.H]; a.id = new ushort[a.W * a.H]; var near = done.ToDictionary(d => d.Key, d => Away(q => d.Value.walk[q] > .5f, d.Value.gw, d.Value.gh)); var open = new bool[n]; float east = done["game"].x0; var cove = place["Saltcove"]; float fen = place["Fenmere"].x + done["Fenmere"].x0;
        for (int j = 0; j < a.gh; j++) for (int i = 0; i < a.gw; i++)
            {
                int k = j * a.gw + i; var p = a.Mid(i, j); float bend = Mathf.PerlinNoise(p.y * .013f + 4, 2) - .5f, bump = Mathf.PerlinNoise(p.x * .03f, p.y * .03f) - .5f; Area s = done.Values.FirstOrDefault(q => { var o = p - place[q.scene]; return o.x > q.x0 && o.y > q.z0 && o.x < q.x0 + q.w && o.y < q.z0 + q.h; }), close = done.Values.OrderBy(q => { var o = p - place[q.scene] - new Vector2(q.x0 + q.w / 2, q.z0 + q.h / 2); return Mathf.Max(Mathf.Abs(o.x) - q.w / 2, Mathf.Abs(o.y) - q.h / 2); }).First();
                float left = cove.x + 150 + bump * 34 + Mathf.Sin(p.y * .017f + 1) * 34 * Mathf.Clamp01(-p.y / 60 + .2f), right = east + 6 + (bend * 130 + bump * 26 - Mathf.Clamp01((-p.y - 120) / 300) * 30) * Mathf.Clamp01(-p.y / 80), mid = (left + right) / 2, least = Mathf.Lerp(26, 11, Mathf.Clamp01((-p.y - 200) / 250)); left = Mathf.Min(left, mid - least); right = Mathf.Max(right, mid + least);   // the river never closes on its way down from the snow
                a.wet[k] = p.y > -470 + bend * 60 + bump * 40 + Mathf.Abs(p.x - 70) * .5f && p.x < right && p.x > left || p.y > 288 + bump * 40 && p.x > cove.x + 150 + bump * 26 && p.x < fen - 22 + bump * 50 + bend * 40; { var g0 = p - place["Fenmere"]; if (WorldBuilder.Outflow(g0) > bump * 5 - 1.5f) a.wet[k] = true; } a.far[k] = close.look.far; a.near[k] = close.look.near; if (s == null) continue; var g = p - place[s.scene]; int m = s.At(g.x, g.y); a.wet[k] = s.wet[m]; a.near[k] = s.near[m]; int on = 0, st = 0; float rd = 0, fl = 0; for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { int q = s.At(g.x + x * .75f, g.y + y * .75f); if (s.walk[q] > .5f) on++; if (s.town[q]) st++; if (!s.wet[q] && s.land.Contains(g)) rd = Mathf.Max(rd, s.road[q]); fl += s.field[q]; } bool close2 = near[s.scene][m] < 14; open[k] = on > 2 || st > 4 && close2 && !s.wet[m]; a.town[k] = st > 4 && close2 && !s.wet[m]; a.road[k] = a.town[k] ? 0 : rd > .45f ? 1 : 0; a.field[k] = fl / 9;
            }
        // roads between the gates, seen as one line from town to town
        void Lay(Vector2 p, Vector2 q) { for (float t = 0; t <= 1; t += .004f) { var o = Vector2.Lerp(p, q, t); for (float x = -4; x <= 4; x += 1) for (float y = -4; y <= 4; y += 1) { float d = new Vector2(x, y).magnitude; if (d > 4) continue; int k = a.At(o.x + x, o.y + y); if (a.wet[k]) continue; if (d < 2.6f) a.road[k] = 1; } } }
        var way = at.spots.Where(w => w.kind == "way" && place.ContainsKey(w.scene) && place.ContainsKey(w.id) && !(w.scene == "game" && w.id == "Saltcove") && !(w.scene == "Saltcove" && w.id == "game")).ToList(); foreach (var w in way) { var b = way.First(o => o.scene == w.id && o.id == w.scene); var p = new Vector2(w.pos.x, w.pos.z) + place[w.scene]; var q = new Vector2(b.pos.x, b.pos.z) + place[b.scene]; Lay(p, q); for (float t = 0; t <= 1; t += .02f) { var o = Vector2.Lerp(p, q, t); for (int x = -9; x <= 9; x++) for (int y = -9; y <= 9; y++) if (x * x + y * y < 81) open[a.At(o.x + x, o.y + y)] = true; } }
        Tidy(open, a.gw, a.gh, 60); Tidy(open, a.gw, a.gh, 330, true); Tidy(a.wet, a.gw, a.gh, 40); a.wet = Soft(a.wet.Select(b => b ? 1f : 0).ToArray(), a.gw, a.gh, 2).Select(f => f > .5f).ToArray(); a.walk = Soft(open.Select(b => b ? 1f : 0).ToArray(), a.gw, a.gh, 1); a.road = Soft(a.road, a.gw, a.gh, 1, 1); a.near = Soft(a.near, a.gw, a.gh, 5); a.far = Soft(a.far, a.gw, a.gh, 16); a.town = a.town.Select((b, i) => b && !a.wet[i]).ToArray();
        // one small house for every few real ones, where they really stand
        foreach (var s in done.Values) { var o = place[s.scene]; var taken = new List<Vector2>(); var seen = new HashSet<int>(); for (int y = 0; y < s.H; y += 9) for (int x = 0; x < s.W; x += 9) { int q = y * s.W + x; if (s.kind[q] != Roof || !seen.Add(s.id[q] % 32768)) continue; var p = new Vector2(s.x0 + s.w - x / s.px, s.z0 + s.h - y / s.px) + o; if (taken.Any(t => Mathf.Abs(t.x - p.x) < 13 && Mathf.Abs(t.y - p.y) < 12)) continue; taken.Add(p); a.marks.Add((p.x, p.y, 6.2f, 4)); } }
        Homes(a, place); Range(a); Fill(a, open, 17, 8.5f); a.marks = a.marks.Select(q => q.kind == 0 && a.far[a.At(q.x, q.z)] is Vector3 f && (f.z > .55f || f.x < .53f) ? (q.x, q.z, q.size, 1) : q).ToList(); Land(a, place, dir + "/World.jpg"); foreach (var s in at.sheets) { s.ox = place[s.scene].x; s.oz = place[s.scene].y; } at.sheets.Add(new Atlas.Sheet { scene = "World", x = a.x0, z = a.z0, w = a.w, h = a.h }); done.Clear();
    }
    /// The wild north-east, where nobody goes: a range that runs from the snow down to the red rocks, a spur, and low hills that turn to desert. Points are parts of the sheet, from its top left.
    static void Range(Area a)
    {
        var rnd = new System.Random(23); float R() => (float)rnd.NextDouble(); var had = a.marks.Where(m => m.kind == 3).Select(m => (p: new Vector2(m.x, m.z), m.size)).ToList();
        foreach (var (line, wide, tall, most) in new[] {
            (new[] { new Vector2(.565f, .045f), new Vector2(.66f, .075f), new Vector2(.745f, .12f), new Vector2(.83f, .165f), new Vector2(.89f, .235f), new Vector2(.915f, .32f), new Vector2(.89f, .4f), new Vector2(.925f, .47f) }, 62f, 21f, 95),
            (new[] { new Vector2(.745f, .12f), new Vector2(.72f, .2f), new Vector2(.765f, .27f), new Vector2(.825f, .315f) }, 40f, 17f, 34),
            (new[] { new Vector2(.765f, .27f), new Vector2(.725f, .36f), new Vector2(.78f, .44f), new Vector2(.69f, .49f) }, 60f, 10f, 34) })
            for (int i = 0, n = 0; i < 5000 && n < most; i++)
            {
                float t = R() * (line.Length - 1.001f), off = R() + R() - 1; int s = (int)t; var q = Vector2.Lerp(line[s], line[s + 1], t - s); var d = (line[s + 1] - line[s]).normalized; var p = new Vector2(a.x0 + a.w * (1 - q.x), a.z0 + a.h * q.y) + new Vector2(d.y, d.x) * off * wide; float size = Mathf.Lerp(tall, tall * .45f, Mathf.Abs(off)) * (.85f + .3f * R());
                if (p.x < a.x0 + 8 || p.x > a.x0 + a.w - 8 || p.y < a.z0 + 18 || had.Any(o => new Vector2(o.p.x - p.x, (o.p.y - p.y) * 1.4f).magnitude < (o.size + size) * .72f)) continue; bool ok = true; float r = size * 1.5f + 10; for (float x = -r; x <= r && ok; x += 4) for (float z = -r; z <= r; z += 4) { int k = a.At(p.x + x, p.y + z); if (a.walk[k] > .3f || a.wet[k]) { ok = false; break; } }
                if (!ok) continue; n++; had.Add((p, size)); a.marks.Add((p.x, p.y, size, 3));
            }
    }
    /// Mountains stand round Frostpeak, and red ones round the desert.
    static void Homes(Area a, Dictionary<string, Vector2> place)
    {
        var rnd = new System.Random(5); foreach (var (where, most) in new[] { ("Frostpeak", 46), ("Suncleft", 26) }) { if (!done.TryGetValue(where, out var peak)) continue; var o = place[where]; var had = new List<Vector2>(); for (int i = 0; i < 4000 && had.Count < most; i++) { var p = new Vector2(o.x + peak.x0 - 70 + (float)rnd.NextDouble() * (peak.w + 140), o.y + peak.z0 - 40 + (float)rnd.NextDouble() * (peak.h * .95f)); if (p.x < a.x0 + 12 || p.x > a.x0 + a.w - 12 || p.y < a.z0 + 30 || had.Any(q => Mathf.Abs(q.x - p.x) < 30 && Mathf.Abs(q.y - p.y) < 21)) continue; bool ok = true; for (int x = -20; x <= 20 && ok; x += 4) for (int z = -30; z <= 6; z += 4) { int k = a.At(p.x + x, p.y + z); if (a.walk[k] > .3f || a.wet[k]) { ok = false; break; } } if (!ok) continue; had.Add(p); a.marks.Add((p.x, p.y, 15 + (float)rnd.NextDouble() * 5, 3)); } }
    }
}
