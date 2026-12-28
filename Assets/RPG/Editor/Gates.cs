using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using Random = UnityEngine.Random;

/// Gatehouses where one area leads into the next, and homesteads along the roads.
public static partial class WorldBuilder
{
    static readonly Style Vale = new Style { id = "Vale", wall = "Plaster", vines = true };
    static readonly Dictionary<Vector2, GameObject> barred = new Dictionary<Vector2, GameObject>();
    /// Two towers with an arch between them, a name board, braziers and a wall that runs out to where the walkable land ends. Must stand before the walkable area is baked. way points out of the area.
    static void Arch(Style st, Vector2 at, Vector2 way, string title, Material cloth, System.Func<Vector2, float> open, bool shut = false, bool through = false)
    {
        bool dune = st.id == "Dune"; if (st.mats == null) Kitted(st); if (dune) Mudded(st); string wall = dune ? "Plaster" : "UnevenBrick", cap = dune ? "Pale" : "RockTrim"; Physics.SyncTransforms(); var f = new Vector3(way.x, 0, way.y).normalized; var r = new Vector3(f.z, 0, -f.x); float turn = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg, y = Y(at.x, at.y); var o = new Vector3(at.x, y, at.y);
        var g = new GameObject("Gatehouse " + title); g.transform.SetParent(scenery); var k = new Joiner(st); void Solid(Vector3 c, Vector3 size, float a) { var b = new GameObject("Keep solid"); b.transform.SetParent(g.transform); b.transform.SetPositionAndRotation(c, Quaternion.Euler(0, a, 0)); b.AddComponent<BoxCollider>().size = size; }
        const float Gap = 2.7f, T = 2.5f, High = 5.6f; float mid = Gap + T / 2;
        foreach (int s in new[] { -1, 1 })
        {
            var c = o + r * (s * mid); float low = Mathf.Min(Y(c.x, c.z), y) - 1; if (dune) k.Taper("Plaster", new Vector3(c.x, low, c.z), new Vector2(T + .7f, T + .7f), new Vector2(T, T), y + High - low, turn); else k.Slab("UnevenBrick", new Vector3(c.x, low, c.z), new Vector3(T, y + High - low, T), turn); k.Slab(dune ? "UnevenBrick" : "RockTrim", new Vector3(c.x, low, c.z), new Vector3(T + (dune ? .75f : .4f), y + .5f - low, T + (dune ? .75f : .4f)), turn); k.Slab(cap, new Vector3(c.x, y + High - .7f, c.z), new Vector3(T + .36f, .24f, T + .36f), turn);
            for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) if (dune) { if (i != 0 && j != 0) Horn(k, c + Vector3.up * High + r * (i * (T / 2 - .3f)) + f * (j * (T / 2 - .3f)), 1.5f); } else if (i != 0 || j != 0) k.Slab("UnevenBrick", c + Vector3.up * High + r * (i * (T / 2 - .3f)) + f * (j * (T / 2 - .3f)), new Vector3(.5f, .5f, .5f), turn);
            if (dune) k.Taper("Plaster", c + Vector3.up * High, new Vector2(1.3f, 1.3f), new Vector2(.4f, .4f), 1.2f, turn); else k.Add("Roof_Tower_RoundTiles", new Vector3(c.x, y + High + .15f, c.z), turn, new Vector3(.56f, .72f, .56f)); Solid(new Vector3(c.x, y + High / 2, c.z), new Vector3(T + .1f, High + 2, T + .1f), turn);
            if (!dune) k.Add("Window_Thin_Round1", new Vector3(c.x, y + 2.7f, c.z) + Vector3.forward * (T / 2 + .06f), 0);
        }
        // the arch itself
        k.Slab(wall, o + Vector3.up * 3.9f, new Vector3(Gap * 2 + .2f, 1, 1.5f), turn); k.Slab(cap, o + Vector3.up * 3.72f, new Vector3(Gap * 2 + .2f, .22f, 1.7f), turn); k.Slab(cap, o + Vector3.up * 4.86f, new Vector3(Gap * 2 + .2f, .16f, 1.7f), turn); for (int i = 0; i < 5; i++) if (dune) Horn(k, o + Vector3.up * 5 + r * ((i - 2) * 1.15f), 1.1f); else k.Slab("UnevenBrick", o + Vector3.up * 5 + r * ((i - 2) * 1.15f), new Vector3(.6f, .5f, 1.5f), turn);
        foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) k.Slab(wall, o + Vector3.up * (3 + i * .3f) + r * (s * (Gap - .12f - i * .2f)), new Vector3(.35f + i * .4f, .32f, 1.4f), turn);
        for (int i = 0; i < 7; i++) k.Slab("RockTrim", new Vector3(at.x, Y(at.x, at.y) + .02f, at.y) + r * ((i - 3) * .76f), new Vector3(.7f, .05f, 1.5f), turn);
        // the wall on both sides, following the ground, until the land is closed off anyway
        foreach (int s in new[] { -1, 1 }) for (float d = Gap + T + .7f; d < 26; d += 1.5f)
            {
                var c = o + r * (s * d); if (open(new Vector2(c.x, c.z)) > 8.4f) break; float h = Y(c.x, c.z), low = Mathf.Min(h, Mathf.Min(Y(c.x + r.x, c.z + r.z), Y(c.x - r.x, c.z - r.z))) - .6f, top = Mathf.Max(h, y - 2) + 2.5f; if (Physics.OverlapSphere(new Vector3(c.x, h + 1.4f, c.z), .7f).Any(q => !(q is TerrainCollider) && q.name != "Keep solid" && !q.name.StartsWith("Tree"))) continue;
                k.Slab(wall, new Vector3(c.x, low, c.z), new Vector3(1.52f, top - low, .8f), turn); k.Slab(cap, new Vector3(c.x, top, c.z), new Vector3(1.54f, .14f, 1), turn); if ((int)(d / 1.5f) % 2 == 0) if (dune) Horn(k, new Vector3(c.x, top + .12f, c.z), .9f); else k.Slab("UnevenBrick", new Vector3(c.x, top + .14f, c.z), new Vector3(.7f, .4f, .7f), turn); Solid(new Vector3(c.x, (low + top) / 2 + .3f, c.z), new Vector3(1.6f, top - low + .6f, .9f), turn);
            }
        k.Done("Gate stone", g.transform);
        // cloth, name board and bars
        var b0 = new Build(new GameObject("Gate trim").transform); b0.root.SetParent(g.transform); b0.root.position = o; foreach (int s in new[] { -1, 1 }) { var c = r * (s * mid); b0.Box(Dark, c.x, 4.42f, c.z + T / 2 + .1f, 1.3f, .1f, .1f); b0.Box(cloth, c.x, 2.5f, c.z + T / 2 + .1f, 1, 1.95f, .05f); b0.Box(GoldM, c.x, 2.42f, c.z + T / 2 + .1f, 1.04f, .1f, .07f); b0.Box(GoldM, c.x, 3.2f, c.z + T / 2 + .13f, .42f, .42f, .04f, false); }
        b0.Finish("Gate trim"); if (Mathf.Abs(f.z) > .5f) Nameboard(g.transform, o + new Vector3(0, 4.36f, 1.02f), title);   // a road that runs across the picture shows its arch from the side, where a board would hang in the air: there the small map gives the name
        if (shut) { var bar = new GameObject("Bars"); bar.transform.SetParent(g.transform); bar.transform.SetPositionAndRotation(o, Quaternion.Euler(0, turn, 0)); var b1 = new Build(bar.transform); for (int i = 0; i < 9; i++) b1.Box(Iron, -2.4f + i * .6f, .1f, .3f, .1f, 3.4f, .1f); for (int i = 0; i < 3; i++) b1.Box(Dark, 0, .5f + i * 1.15f, .3f, 5.2f, .2f, .16f); b1.Finish("Bars"); foreach (var m in bar.GetComponentsInChildren<Transform>()) m.gameObject.isStatic = false; barred[at] = bar; }
        foreach (int s in new[] { -1, 1 }) { var c = o - f * 3 + r * (s * 3.6f); Prop("Brazier", c.x, c.z); } if (!through) { Block(new Vector3(at.x, y, at.y) + f * 3.4f, new Vector3(7, 3, .6f), turn); foreach (int s in new[] { -1, 1 }) Block(new Vector3(at.x, y, at.y) + f * 2.4f + r * (s * 3.3f), new Vector3(.6f, 3, 2.6f), turn); }
        foreach (var x in scenery.Cast<Transform>().Where(x => (x.name.StartsWith("Tree") || x.name.StartsWith("Rock")) && new Vector2(Vector3.Dot(x.position - o, r), Vector3.Dot(x.position - o, f)) is Vector2 v && (Mathf.Abs(v.x) < 6.6f && v.y > -9 && v.y < 20 || Mathf.Abs(v.x) < 15 && Mathf.Abs(v.y) < 2)).ToList()) Object.DestroyImmediate(x.gameObject); Physics.SyncTransforms();
    }
    /// A carved board with the name of a place, hung from the arch on two iron hooks. The pictures come from Tools/make_sign_art.py.
    static void Nameboard(Transform on, Vector3 at, string title)
    {
        string pic = Vil + "Sign " + title + ".png", p = "Assets/RPG/World/Sign " + title + ".mat"; if (AssetImporter.GetAtPath(pic) is TextureImporter ti) { if (ti.wrapMode != TextureWrapMode.Clamp || !ti.alphaIsTransparency || !ti.mipMapsPreserveCoverage) { ti.wrapMode = TextureWrapMode.Clamp; ti.alphaIsTransparency = true; ti.mipMapsPreserveCoverage = true; ti.alphaTestReferenceValue = .5f; ti.anisoLevel = 4; ti.npotScale = TextureImporterNPOTScale.None; ti.SaveAndReimport(); } } else throw new FileNotFoundException(pic);
        var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find("Legacy Shaders/Transparent/Cutout/Diffuse")); AssetDatabase.CreateAsset(m, p); } m.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(pic); m.SetFloat("_Cutoff", .5f); m.color = C(1, 1, 1); EditorUtility.SetDirty(m);
        const float W = 4.9f, H = W * 160 / 512, Deep = .13f; const int Layers = 7; var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();   // cut-out layers close behind each other give the shaped edge its thickness
        for (int i = 0; i < Layers; i++) { int n = v.Count; float z = -Deep * (Layers - 1 - i) / (Layers - 1); foreach (int a in new[] { 1, -1 }) foreach (int b in new[] { -1, 1 }) { v.Add(new Vector3(a * W / 2, b * H / 2, z)); uv.Add(new Vector2(a < 0 ? 1 : 0, b < 0 ? 0 : 1)); } tri.AddRange(new[] { n, n + 1, n + 2, n + 2, n + 1, n + 3 }); }
        var mesh = new Mesh { name = "Name board" }; mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds(); if (mesh.normals[0].z < 0) { tri.Reverse(); mesh.SetTriangles(tri, 0); mesh.RecalculateNormals(); mesh.RecalculateTangents(); }
        var g = new GameObject("Name board"); g.transform.SetParent(on); g.transform.SetPositionAndRotation(at, Quaternion.Euler(-4, 0, 0)); g.AddComponent<MeshFilter>().sharedMesh = mesh; g.AddComponent<MeshRenderer>().sharedMaterial = m; g.isStatic = true;
        var hook = new Build(new GameObject("Gate hooks").transform); hook.root.SetParent(on); hook.root.position = at; foreach (int s in new[] { -1, 1 }) { hook.Box(Iron, s * 1.95f, .3f, -.02f, .07f, .5f, .07f); hook.Box(Iron, s * 1.95f, .74f, -.16f, .07f, .07f, .36f); } hook.Finish("Gate hooks");
    }
    /// The way out that belongs to a gatehouse.
    /// The road goes on past every gate, as far as anybody can see through it: no boulder or tree may stand on it.
    static void Swept()
    {
        int n = 0; var gates = Object.FindObjectsOfType<Portal>().Where(p => p.way.sqrMagnitude > .1f).ToArray(); foreach (var t in Object.FindObjectsOfType<Transform>().Where(t => t.name.StartsWith("Rock") || t.name.StartsWith("Tree")).ToArray())
        {
            if (!t || t.parent && (t.parent.name.StartsWith("Rock") || t.parent.name.StartsWith("Tree"))) continue; var r = t.GetComponentInChildren<Renderer>(); float wide = r ? Mathf.Min(1.6f, Mathf.Min(r.bounds.extents.x, r.bounds.extents.z) * .7f) : .5f;
            if (gates.Any(p => { var o = t.position - p.transform.position; o.y = 0; float far = Vector3.Dot(o, p.way), side = (o - p.way * far).magnitude; return far > -1 && far < 22 && side < 2.6f + wide; })) { n++; Object.DestroyImmediate(t.gameObject); }
        }
        Debug.Log($"[RPG] {n} rocks and trees taken off the roads beyond {gates.Length} gates");
    }
    static Portal Exit(string n, Vector2 at, Vector2 way, string scene, string spawn) { var p = Gate(n, V3(at.x, at.y), scene, spawn); p.way = new Vector3(way.x, 0, way.y); if (barred.TryGetValue(at, out var b)) p.bars = b; if (new Vector2(p.transform.position.x - at.x, p.transform.position.z - at.y).magnitude > 1.5f) Debug.Log($"[RPG] WARN gate {n} is off its arch: {p.transform.position} wanted {at}"); return p; }

    /// Levels the ground for a house and its garden and lets it run out into the land around it.
    static void Croftland(Vector2 at, float w, float l, float h, float ease)
    {
        var d = ter.terrainData; var o = ter.transform.position; int n = d.heightmapResolution; float sx = d.size.x / (n - 1), sz = d.size.z / (n - 1); int x0 = Mathf.Clamp(Mathf.FloorToInt((at.x - w - ease - o.x) / sx), 0, n - 1), x1 = Mathf.Clamp(Mathf.CeilToInt((at.x + w + ease - o.x) / sx), 0, n - 1), z0 = Mathf.Clamp(Mathf.FloorToInt((at.y - l - ease - o.z) / sz), 0, n - 1), z1 = Mathf.Clamp(Mathf.CeilToInt((at.y + l + ease - o.z) / sz), 0, n - 1);
        var near = scenery.Cast<Transform>().Where(t => Mathf.Abs(t.position.x - at.x) < w + ease && Mathf.Abs(t.position.z - at.y) < l + ease && Mathf.Abs(t.position.y - Y(t.position.x, t.position.z)) < 1.5f).Select(t => (t, up: t.position.y - Y(t.position.x, t.position.z))).ToList();   // whatever already grows here keeps its feet on the ground
        var hs = d.GetHeights(x0, z0, x1 - x0 + 1, z1 - z0 + 1); for (int j = 0; j <= z1 - z0; j++) for (int i = 0; i <= x1 - x0; i++) { float dx = Mathf.Max(0, Mathf.Abs((x0 + i) * sx + o.x - at.x) - w), dz = Mathf.Max(0, Mathf.Abs((z0 + j) * sz + o.z - at.y) - l); hs[j, i] = Mathf.Lerp((h - o.y) / d.size.y, hs[j, i], Mathf.SmoothStep(0, 1, new Vector2(dx, dz).magnitude / ease)); }
        d.SetHeights(x0, z0, hs); foreach (var (t, up) in near) t.position = new Vector3(t.position.x, Y(t.position.x, t.position.z) + up, t.position.z); Physics.SyncTransforms();
    }
    /// Single houses with a garden, facing the camera, close to a road.
    static void Homesteads(Region r, Style st, int count, Vector3[] avoid)
    {
        if (st.mats == null) Kitted(st); Physics.SyncTransforms(); int made = 0; avoid = avoid.Concat(Yards(r.id, 0)).ToArray(); var done = new List<Vector2>(); bool snow = st.snow > 0; var k = new Dresser();
        for (int i = 0; i < 24000 && made < count; i++)
        {
            var p = new Vector2(Random.Range(14f, r.w - 14), Random.Range(14f, r.l - 14)); float road = r.Road(p); if (road < 6.5f || road > 12 || r.Road(p + Vector2.up * 5) > road - 2 || r.Open(p) > 1 || r.noTree(p) || Y(p.x, p.y) < r.water + 1.6f || done.Any(q => (q - p).magnitude < (i < 9000 ? 26 : 19)) || avoid.Any(a => (new Vector2(a.x, a.y) - p).magnitude < a.z + 6)) continue;
            float lo = 99, hi = -99; for (int a = -4; a <= 4; a += 2) for (int b = -4; b <= 7; b++) { float h = Y(p.x + a, p.y + b); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); } if (hi - lo > (i < 2500 ? 1.3f : i < 9000 ? 2.4f : 3)) continue;
            var box = Physics.OverlapBox(new Vector3(p.x, (lo + hi) / 2 + 2, p.y + 1.5f), new Vector3(5, 2.5f, 6)).Where(c => !(c is TerrainCollider)).ToList(); if (box.Any(c => !Veil.Root(c.transform).name.StartsWith("Tree") && !Veil.Root(c.transform).name.StartsWith("Rock"))) continue; foreach (var c in box) if (c) Object.DestroyImmediate(Veil.Root(c.transform).gameObject);
            Croftland(new Vector2(p.x, p.y + 2.2f), 7.2f, 6.8f, lo = hi = (lo + hi) / 2, 5); done.Add(p); made++; int sil = sills.Count; int floors = 1 + made % 2, w = made % 3 == 0 ? 6 : 4; Cottage(st, p.x, p.y, 0, w, 6, floors, false, .92f, hi + .05f); Boxes(k, sil, snow); Smoke(vents[vents.Count - 1]); float front = p.y + 3.2f;
            foreach (int s in new[] { -1, 1 })
            {   // fenced garden on both sides of the path
                for (float x = 1.3f; x < 5; x += 1.15f) Rail(k, new Vector2(p.x + s * x, front + 4), new Vector2(p.x + s * (x + 1.15f), front + 4), snow); for (float z = 0; z < 4; z += 1) Rail(k, new Vector2(p.x + s * 5.9f, front + z), new Vector2(p.x + s * 5.9f, front + z + 1), snow); Block(V3(p.x + s * 3.6f, front + 4), new Vector3(4.7f, 1, .25f)); Block(V3(p.x + s * 5.9f, front + 2), new Vector3(.25f, 1, 4));
                for (int q = 0; q < 2; q++) { var c = V3(p.x + s * 3.5f, front + 1.1f + q * 1.3f); k.Quad(Bit.Soil, c + Vector3.up * .05f, Vector3.right * 1.7f, Vector3.forward * .42f, Vector3.up); for (int x = 0; x < 6; x++) { var a = c + new Vector3(x * .56f - 1.4f, .2f, 0); a.y = Y(a.x, a.z) + .2f; if (snow) k.Puff(Bit.Snow, a, Vector3.forward, .2f); else k.Puff(new[] { Bit.Cabbage, Bit.Pumpkin, Bit.LeafC, Bit.Lemon }[(made + q + (s > 0 ? 2 : 0)) % 4], a, Vector3.forward, .22f); } }
            }
            Prop("Lamp1", p.x + 1.6f, front + 4.7f); Prop(made % 2 == 0 ? "Barrel1" : "Crate2", p.x - w / 2f - .1f, front + .2f, made * 40); if (made % 2 == 0) Prop("Trunk_Lumber", p.x + w / 2f + 2.2f, p.y, 80, .8f); else Washing(k, V3(p.x + w / 2f + 1.2f, p.y + 1), V3(p.x + w / 2f + 4.6f, p.y + 1)); Physics.SyncTransforms();
        }
        k.Finish("Homestead gardens"); Debug.Log($"[RPG] {r.id}: {made} homesteads " + string.Join(" ", done));
    }
    static void Rail(Dresser k, Vector2 p, Vector2 q, bool snow = false) { var a = V3(p.x, p.y); var b = V3(q.x, q.y); var n = Vector3.Cross(b - a, Vector3.up).normalized; k.Box(Bit.Wood, Bit.Wood, a + Vector3.down * .1f, .13f, 1, .13f, Vector3.forward); if (snow) k.Puff(Bit.Snow, a + Vector3.up * .92f, Vector3.up, .1f); foreach (float h in new[] { .4f, .72f }) { k.Quad(Bit.Wood, (a + b) / 2 + Vector3.up * h, (b - a) / 2 * 1.04f, Vector3.up * .05f, n, true); k.Quad(Bit.Wood, (a + b) / 2 + Vector3.up * (h + .05f), (b - a) / 2 * 1.04f, n * .05f, Vector3.up, true); } }
    /// Flower boxes under the windows of every house built since a given window.
    static void Boxes(Dresser k, int from, bool snow)
    {
        GameObject last = null; for (int i = from; i < sills.Count; i++) { var (at, turn, on) = sills[i]; if (on != last) { k.Hang("Window boxes", false, on.transform); last = on; } var f = turn * Vector3.forward; if (f.z < -.3f || Random.value < .25f) continue; k.Box(Bit.Wood, Bit.Soil, at, 1.15f, .2f, .26f, f); k.Bush(at + Vector3.up * .3f, new Vector3(f.z > .5f ? .55f : .2f, .17f, f.z > .5f ? .17f : .55f), snow ? new[] { Bit.Pine, Bit.LeafB } : Greens, snow ? Berries[Random.Range(0, 3)] : Beds[Random.Range(0, Beds.Length)], .65f, .115f); } k.Loose();
    }
    static void Mill(Style s, GameObject tw)
    {
        var hub = new GameObject("Keep sails").transform; hub.SetParent(scenery); hub.position = tw.transform.position + new Vector3(0, 8.3f, 3.1f); var m = new GameObject("Sails"); m.transform.SetParent(hub, false); m.AddComponent<Spin>(); for (int i = 0; i < 4; i++) { var arm = new Joiner(s); arm.Slab("WoodTrim", Vector3.zero, new Vector3(.2f, 5.2f, .16f)); arm.Slab("Plaster", new Vector3(.52f, 1.1f, -.03f), new Vector3(.86f, 4, .04f)); for (int q = 0; q < 6; q++) arm.Slab("WoodTrim", new Vector3(.5f, 1.06f + q * .8f, .02f), new Vector3(1, .07f, .08f)); arm.Slab("WoodTrim", new Vector3(.98f, 1.06f, .02f), new Vector3(.08f, 4.1f, .08f)); if (i == 0) arm.Slab("WoodTrim", new Vector3(0, -.3f, -.4f), new Vector3(.6f, .6f, 1)); var o = arm.Done("Arm", m.transform); o.isStatic = false; o.transform.localRotation = Quaternion.Euler(0, 0, i * 90 + 20); }
    }
    /// How far a point is from the strip of road that carries on outside a gate: 0 on the road, 1 well away from it. Keeps the banks open there.
    static float Notch(List<(Vector2 p, Vector2 d)> exits, Vector2 p) { float m = 1; foreach (var (e, d) in exits) { float t = Vector2.Dot(p - e, d); if (t < -3) continue; m = Mathf.Min(m, Mathf.InverseLerp(3.4f, 6.5f, Mathf.Abs(Vector2.Dot(p - e, new Vector2(d.y, -d.x))))); } return Mathf.SmoothStep(0, 1, m); }
    static float Beyond(List<(Vector2 p, Vector2 d)> exits, Vector2 p) { float m = 999; foreach (var (e, d) in exits) { float t = Vector2.Dot(p - e, d); if (t > -3) m = Mathf.Min(m, Mathf.Abs(Vector2.Dot(p - e, new Vector2(d.y, -d.x)))); } return m; }
    /// The rocky step where walkable land ends.
    static float Bank(float open, float high) => high * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(6, 8.3f, open));
}
