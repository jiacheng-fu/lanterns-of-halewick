using System.Collections.Generic; using System.Linq; using RPG; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using Random = UnityEngine.Random;

/// Puts village houses together from the parts of Quaternius's Medieval Village MegaKit. Each village has its own colours, walls and shapes.
public static partial class WorldBuilder
{
    const string Vil = "Assets/RPG/World/Village/";
    internal class Style { public string id, from, wall, corner = "Corner_ExteriorWide_Wood"; public float snow; public bool balcony, vines, porch, brick; public Color tint = Color.white, roof = Color.white; public Dictionary<string, Material> mats; }
    static void Kitted(Style st)
    {
        if (!AssetDatabase.IsValidFolder("Assets/RPG/World/Village/Mats")) AssetDatabase.CreateFolder("Assets/RPG/World/Village", "Mats"); st.mats = new Dictionary<string, Material>();
        Material M(string n, string shader, string tex, float cut = 0) { string p = $"{Vil}Mats/{st.id}{n}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); var sh = AssetDatabase.LoadAssetAtPath<Shader>(Vil + shader + ".shader"); if (!m) { m = new Material(sh); AssetDatabase.CreateAsset(m, p); } m.shader = sh; if (tex != null) { m.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Vil + tex + ".png"); m.SetFloat("_Snow", st.snow); m.SetFloat("_Cutoff", cut); } EditorUtility.SetDirty(m); return m; }
        foreach (var (k, t) in new[] { ("WoodTrim", "Wood"), ("Plaster", "Plaster"), ("UnevenBrick", "Uneven"), ("Brick", "Brick"), ("RoundTiles", "Tiles"), ("RockTrim", "Rock") }) { st.mats[k] = M(t, "Village", (st.from ?? st.id) + (st.brick && t == "Uneven" ? "Brick" : t)); st.mats[k].color = t == "Plaster" ? st.tint : t == "Tiles" ? st.roof : Color.white; } st.mats["Vine"] = M("Vine", "Village", "Vine", .5f); st.mats["WindowGlass"] = M("Window", "Window", null); st.mats["MetalOrnaments"] = st.mats["RockTrim"];
        foreach (var f in AssetDatabase.FindAssets("t:Model", new[] { Vil + "Parts" }).Select(AssetDatabase.GUIDToAssetPath)) { var im = (ModelImporter)AssetImporter.GetAtPath(f); if (im.isReadable && im.materialImportMode == ModelImporterMaterialImportMode.ImportStandard) continue; im.isReadable = true; im.importAnimation = false; im.SaveAndReimport(); }
    }
    static Material MatFor(Style st, string name) { foreach (var k in new[] { "WoodTrim", "Plaster", "UnevenBrick", "RoundTiles", "RockTrim", "Vine", "WindowGlass", "MetalOrnaments", "Brick" }) if (name.Contains(k)) return st.mats[k]; return st.mats["WoodTrim"]; }
    /// Collects parts and joins them into one mesh, so a whole house is a single object to draw.
    class Joiner
    {
        readonly Style st; readonly Dictionary<Material, List<CombineInstance>> by = new Dictionary<Material, List<CombineInstance>>(); public Joiner(Style s) { st = s; }
        public void Add(string part, Vector3 at, float yaw = 0, Vector3? scale = null)
        {
            var a = AssetDatabase.LoadAssetAtPath<GameObject>($"{Vil}Parts/{part}.fbx"); if (!a) throw new System.Exception("no part " + part); var to = Matrix4x4.TRS(at, Quaternion.Euler(0, yaw, 0), scale ?? Vector3.one);
            foreach (var mf in a.GetComponentsInChildren<MeshFilter>()) { var ms = mf.GetComponent<MeshRenderer>().sharedMaterials; for (int i = 0; i < mf.sharedMesh.subMeshCount; i++) { var m = MatFor(st, ms[Mathf.Min(i, ms.Length - 1)].name); if (!by.TryGetValue(m, out var l)) by[m] = l = new List<CombineInstance>(); l.Add(new CombineInstance { mesh = mf.sharedMesh, subMeshIndex = i, transform = to * mf.transform.localToWorldMatrix }); } }
        }
        public void Slab(string mat, Vector3 foot, Vector3 size, float yaw = 0, float shift = 0) { var t = GameObject.CreatePrimitive(PrimitiveType.Cube); var me = Object.Instantiate(t.GetComponent<MeshFilter>().sharedMesh); Object.DestroyImmediate(t); var v = me.vertices; var n = me.normals; var u = new Vector2[v.Length]; for (int i = 0; i < v.Length; i++) { var p = Vector3.Scale(v[i], size); u[i] = (Mathf.Abs(n[i].y) > .5f ? new Vector2(p.x, p.z) : Mathf.Abs(n[i].x) > .5f ? new Vector2(p.z, p.y) : new Vector2(p.x, p.y)) / 2 + new Vector2(shift, shift * .37f); } me.uv = u; var m = st.mats[mat]; if (!by.TryGetValue(m, out var l)) by[m] = l = new List<CombineInstance>(); l.Add(new CombineInstance { mesh = me, transform = Matrix4x4.TRS(foot + Vector3.up * size.y / 2, Quaternion.Euler(0, yaw, 0), size) }); }
        /// Any mesh at all.
        public void Raw(string mat, Mesh me, Matrix4x4 to) { var m = st.mats[mat]; if (!by.TryGetValue(m, out var l)) by[m] = l = new List<CombineInstance>(); l.Add(new CombineInstance { mesh = me, transform = to }); }
        /// A straight pole or beam from one point to another.
        public void Stick(string mat, Vector3 a, Vector3 b, float w, float h = 0)
        {
            var t = GameObject.CreatePrimitive(PrimitiveType.Cube); var me = Object.Instantiate(t.GetComponent<MeshFilter>().sharedMesh); Object.DestroyImmediate(t); var size = new Vector3(w, h > 0 ? h : w, (b - a).magnitude); var v = me.vertices; var n = me.normals; var u = new Vector2[v.Length]; for (int i = 0; i < v.Length; i++) { var p = Vector3.Scale(v[i], size); u[i] = new Vector2(p.z, Mathf.Abs(n[i].x) > .5f ? p.y : p.x) / 2 + new Vector2(a.x * .37f + a.z * .21f, a.y); } me.uv = u;
            Raw(mat, me, Matrix4x4.TRS((a + b) / 2, Quaternion.LookRotation(b - a, Mathf.Abs((b - a).normalized.y) > .98f ? Vector3.forward : Vector3.up), size));
        }
        /// A box that is wider or narrower at the top than at the foot, with its lid.
        public void Taper(string mat, Vector3 foot, Vector2 bottom, Vector2 top, float h, float yaw = 0)
        {
            var v = new List<Vector3>(); var no = new List<Vector3>(); var u = new List<Vector2>(); for (int s = 0; s < 4; s++)
            {
                bool x = s % 2 == 0; float w0 = (x ? bottom.x : bottom.y) / 2, w1 = (x ? top.x : top.y) / 2, d0 = (x ? bottom.y : bottom.x) / 2, d1 = (x ? top.y : top.x) / 2; var r = Quaternion.Euler(0, s * 90, 0); v.AddRange(new[] { r * new Vector3(-w0, 0, d0), r * new Vector3(w0, 0, d0), r * new Vector3(w1, h, d1), r * new Vector3(-w1, h, d1) }); var n = (r * new Vector3(0, d0 - d1, h)).normalized; for (int i = 0; i < 4; i++) no.Add(n); u.AddRange(new[] { new Vector2(-w0, 0) / 2, new Vector2(w0, 0) / 2, new Vector2(w1, h) / 2, new Vector2(-w1, h) / 2 });
            }
            float a = top.x / 2, b = top.y / 2; v.AddRange(new[] { new Vector3(-a, h, -b), new Vector3(-a, h, b), new Vector3(a, h, b), new Vector3(a, h, -b) }); for (int i = 0; i < 4; i++) no.Add(Vector3.up); u.AddRange(new[] { new Vector2(-a, -b) / 2, new Vector2(-a, b) / 2, new Vector2(a, b) / 2, new Vector2(a, -b) / 2 });
            var me = new Mesh { vertices = v.ToArray(), normals = no.ToArray(), uv = u.ToArray(), triangles = Enumerable.Range(0, 5).SelectMany(q => new[] { 0, 1, 2, 0, 2, 3 }.Select(i => i + q * 4)).ToArray() }; var m = st.mats[mat]; if (!by.TryGetValue(m, out var l)) by[m] = l = new List<CombineInstance>(); l.Add(new CombineInstance { mesh = me, transform = Matrix4x4.TRS(foot, Quaternion.Euler(0, yaw, 0), Vector3.one) });
        }
        /// A round wall between two heights, wider or narrower at the top, with its lid.
        public void Drum(string mat, float a, float b, float ra, float rb, int n, Vector3 mid = default)
        {
            var v = new List<Vector3>(); var no = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>(); Vector3 D(int i) => Quaternion.Euler(0, i * 360f / n, 0) * Vector3.forward; float round = Mathf.Max(1, Mathf.Round(Mathf.PI * (ra + rb) / 2)), lean = (ra - rb) / Mathf.Max(.01f, b - a);
            for (int i = 0; i <= n; i++) { var d = D(i % n); var q = (d + Vector3.up * lean).normalized; float s = Vector2.Distance(new Vector2(ra, a), new Vector2(rb, b)); v.Add(d * ra + Vector3.up * a); v.Add(d * rb + Vector3.up * b); no.Add(q); no.Add(q); u.Add(new Vector2(round * i / n, a / 2)); u.Add(new Vector2(round * i / n, a / 2 + s / 2)); if (i < n) { int k = i * 2; t.AddRange(new[] { k, k + 1, k + 2, k + 2, k + 1, k + 3 }); } }
            int c = v.Count; v.Add(Vector3.up * b); no.Add(Vector3.up); u.Add(Vector2.zero); for (int i = 0; i <= n; i++) { var p = D(i % n) * rb; v.Add(p + Vector3.up * b); no.Add(Vector3.up); u.Add(new Vector2(p.x, p.z) / 2); if (i < n) t.AddRange(new[] { c, c + 1 + i, c + 2 + i }); }
            var m = new Mesh { vertices = v.ToArray(), normals = no.ToArray(), uv = u.ToArray() }; var g = Vector3.Cross(v[1] - v[0], v[2] - v[0]); if (Vector3.Dot(g, no[0]) < 0) for (int i = 0; i < n * 6; i += 3) (t[i], t[i + 1]) = (t[i + 1], t[i]); g = Vector3.Cross(v[c + 1] - v[c], v[c + 2] - v[c]); if (g.y < 0) for (int i = n * 6; i < t.Count; i += 3) (t[i], t[i + 1]) = (t[i + 1], t[i]); m.triangles = t.ToArray();
            var w = st.mats[mat]; if (!by.TryGetValue(w, out var l)) by[w] = l = new List<CombineInstance>(); l.Add(new CombineInstance { mesh = m, transform = Matrix4x4.Translate(mid) });
        }
        public GameObject Done(string name, Transform parent)
        {
            var g = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(parent, false); var per = new List<CombineInstance>(); var wide = by.Values.Sum(l => l.Sum(q => q.mesh.vertexCount)) > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16; foreach (var l in by.Values) { var one = new Mesh { indexFormat = wide }; one.CombineMeshes(l.ToArray(), true, true); per.Add(new CombineInstance { mesh = one }); }
            var me = new Mesh { name = name, indexFormat = wide }; me.CombineMeshes(per.ToArray(), false, false); me.tangents = null; me.colors = null; me.uv2 = me.uv3 = me.uv4 = null; me.Optimize(); me.RecalculateBounds(); foreach (var p in per) Object.DestroyImmediate(p.mesh); g.GetComponent<MeshFilter>().sharedMesh = me; g.GetComponent<MeshRenderer>().sharedMaterials = by.Keys.ToArray(); g.isStatic = true; return g;
        }
    }
    /// w and d are in metres and even. The gable faces local +z. With side = true the door sits in the long right-hand wall instead. Returns the spot in front of the door.
    static Vector3 Cottage(Style st, float x, float z, float yaw, int w, int d, int floors, bool side = false, float s = .92f, float? ground = null)
    {
        var k = new Joiner(st); var local = new List<(Vector3 p, float yaw)>(); int pick = Random.Range(0, 1000); bool round = pick % 3 == 0; string win = round ? "Round" : "Flat"; int doorAt = side ? d / 4 : (w / 2 - 1) / 2; Vector3 door = default; string low = st.id == "Farm" && pick % 2 == 0 ? "UnevenBrick" : st.wall;
        void Wall(int f, Vector3 at, float turn, bool isDoor, int i, bool back)
        {
            string wall = f == 0 ? low : st.id == "Peak" ? "Plaster" : st.wall; var q = Quaternion.Euler(0, turn, 0); at.y = f * 3;
            if (isDoor) { k.Add($"Wall_{wall}_Door_{win}", at, turn); k.Add($"DoorFrame_{win}_WoodDark", at, turn); k.Add($"Door_1_{win}", at + q * new Vector3(.51f, 0, 0), turn); if (f == 0) { door = at + q * new Vector3(0, 0, 1.3f); if (st.porch) k.Add("Roof_Wooden_2x1", at + q * new Vector3(0, 2.55f, .02f), turn, new Vector3(.95f, .7f, .8f)); } return; }
            bool glass = !back && (i + f + pick) % 3 != 0 || back && (i + pick) % 3 == 0; if (!glass) { k.Add(wall == "Plaster" && (i + pick) % 2 == 0 ? "Wall_Plaster_WoodGrid" : $"Wall_{wall}_Straight", at, turn); if (st.vines && !back && f == 0 && (i + pick) % 4 == 1) k.Add("Prop_Vine1", at + q * new Vector3(0, 2.4f, .1f), turn); return; }
            if (f > 0 && (i + pick) % 4 == 0) { k.Add($"Wall_{wall}_Window_Thin_Round", at, turn); k.Add("Window_Thin_Round1", at, turn); return; } local.Add((at + q * new Vector3(0, .92f, .24f), turn)); k.Add($"Wall_{wall}_Window_Wide_{win}", at, turn); k.Add($"Window_Wide_{win}1", at, turn); k.Add($"WindowShutters_Wide_{win}_Open", at, turn);
        }
        for (int f = 0; f < floors; f++)
        {
            for (int i = 0; i < w / 2; i++) { float a = -w / 2f + 1 + 2 * i; bool up = st.balcony && f == 1 && i == doorAt && !side; Wall(f, new Vector3(a, 0, d / 2f), 0, f == 0 && !side && i == doorAt || up, i, false); Wall(f, new Vector3(-a, 0, -d / 2f), 180, false, i, true); if (st.balcony && f == 1 && !side) { k.Add("Floor_WoodDark", new Vector3(a, 3.02f, d / 2f + 1)); k.Add("Floor_WoodDark", new Vector3(a, 2.92f, d / 2f + 1)); k.Add("Balcony_Cross_Straight", new Vector3(a, 3.1f, d / 2f + .95f)); } }
            for (int i = 0; i < d / 2; i++) { float a = -d / 2f + 1 + 2 * i; bool up = st.balcony && f == 1 && i == doorAt && side; Wall(f, new Vector3(w / 2f, 0, -a), 90, f == 0 && side && i == doorAt || up, i, false); Wall(f, new Vector3(-w / 2f, 0, a), 270, false, i, !side); if (st.balcony && f == 1 && side) { k.Add("Floor_WoodDark", new Vector3(w / 2f + 1, 3.02f, -a), 90); k.Add("Floor_WoodDark", new Vector3(w / 2f + 1, 2.92f, -a), 90); k.Add("Balcony_Cross_Straight", new Vector3(w / 2f + .95f, 3.1f, -a), 90); } }
            foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) k.Add(st.corner, new Vector3(i * w / 2f, f * 3, j * d / 2f));
        }
        if (st.balcony && floors > 1) { if (side) foreach (int j in new[] { -1, 1 }) { k.Add("Balcony_Cross_Straight", new Vector3(w / 2f + 1, 3.1f, j * (d / 2f - 1)), j > 0 ? 0 : 180); k.Add("Prop_Support", new Vector3(w / 2f, 0, j * (d / 2f - .2f)), 90); } else foreach (int i in new[] { -1, 1 }) { k.Add("Balcony_Cross_Straight", new Vector3(i * (w / 2f - 1), 3.1f, d / 2f + 1), i * 90); k.Add("Prop_Support", new Vector3(i * (w / 2f - .2f), 0, d / 2f)); } }
        float top = floors * 3; k.Add($"Roof_RoundTiles_{w}x{d}", new Vector3(0, top, 0)); k.Add($"Roof_Front_Brick{w}", new Vector3(0, top, d / 2f)); k.Add($"Roof_Front_Brick{w}", new Vector3(0, top, -d / 2f), 180); k.Add(pick % 2 == 0 ? "Prop_Chimney" : "Prop_Chimney2", new Vector3(-w / 4f, top + (w > 4 ? 1.6f : .9f), -d / 4f)); if (stilts) foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) { k.Slab("Brick", new Vector3(i * (w / 2f - .4f), -1.8f, j * (d / 2f - .4f)), new Vector3(.5f, 1.6f, .5f)); k.Slab("RockTrim", new Vector3(i * (w / 2f - .4f), -.2f, j * (d / 2f - .4f)), new Vector3(1.1f, .16f, 1.1f)); } else k.Slab("Brick", Vector3.down * 2.4f, new Vector3(w + .36f, 2.46f, d + .36f)); if (st.vines && pick % 3 != 1) k.Add("Prop_Vine2", new Vector3(w / 2f - .8f, top - .1f, d / 2f + .1f));
        var g = k.Done($"House {st.id} {x:0} {z:0}", scenery); float y = ground ?? Mathf.Max(Y(x, z), (Y(x - 2, z + 2) + Y(x + 2, z + 2)) / 2) + .04f; g.transform.SetPositionAndRotation(new Vector3(x, y, z), Quaternion.Euler(0, yaw, 0)); g.transform.localScale = Vector3.one * s;
        var c = g.AddComponent<BoxCollider>(); c.center = new Vector3(0, top / 2 - .5f, 0); c.size = new Vector3(w + .3f, top + 1, d + .3f); var r = g.AddComponent<BoxCollider>(); r.center = new Vector3(0, top + 1.6f, 0); r.size = new Vector3(w * .7f, 3.2f, d); houses.Add(g); foreach (var q in local) sills.Add((g.transform.TransformPoint(q.p), g.transform.rotation * Quaternion.Euler(0, q.yaw, 0), g)); vents.Add(g.transform.TransformPoint(new Vector3(-w / 4f, top + (w > 4 ? 4.9f : 4.1f), -d / 4f))); var step = g.transform.TransformPoint(door); doors.Add(step); if (!side || floors > 1) boards.Add(step); return step;
    }
    static readonly List<GameObject> houses = new List<GameObject>(); static readonly List<(Vector3 at, Quaternion turn, GameObject on)> sills = new List<(Vector3, Quaternion, GameObject)>(); static readonly List<Vector3> vents = new List<Vector3>(), doors = new List<Vector3>(), boards = new List<Vector3>();
    /// Single kit pieces such as wagons and fences.
    static GameObject Piece(Style st, string part, float x, float z, float yaw, float s = .9f) { var k = new Joiner(st); k.Add(part, Vector3.zero); var g = k.Done(part, scenery); g.transform.SetPositionAndRotation(V3(x, z), Quaternion.Euler(0, yaw, 0)); g.transform.localScale = Vector3.one * s; var b = g.GetComponent<MeshFilter>().sharedMesh.bounds; var c = g.AddComponent<BoxCollider>(); c.center = b.center; c.size = b.size; return g; }

    /// A sheet of sample houses for checking how the parts fit.
    public static void VillageSheet()
    {
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects); scenery = new GameObject("Scenery").transform; var pl = GameObject.CreatePrimitive(PrimitiveType.Plane); pl.transform.localScale = Vector3.one * 20; pl.GetComponent<Renderer>().material.color = new Color(.3f, .4f, .2f); var sun = Object.FindObjectOfType<Light>(); sun.transform.rotation = Quaternion.Euler(45, 205, 0); sun.intensity = 1.2f; RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = Color.gray; QualitySettings.shadowDistance = 150; int n = 0;
        foreach (var st in new[] { Farmy, Coasty, Peaky }) { Kitted(st); Random.InitState(4 + n); float z = -n * 60; Cottage(st, -22, z, 0, 6, 8, 1, false, .92f, 0); Cottage(st, -10, z, 0, 4, 6, 2, false, .92f, 0); Cottage(st, 4, z, -90, 6, 10, 2, true, .92f, 0); Cottage(st, 20, z, 0, 8, 8, 2, false, .92f, 0); var p = GameObject.CreatePrimitive(PrimitiveType.Capsule); p.transform.position = new Vector3(-3, .8f, z + 7); p.transform.localScale = new Vector3(.6f, .8f, .6f); Shader.SetGlobalFloat("_Night", n == 2 ? 1 : 0); Survey.View($"vil_{st.id}.jpg", new Vector3(0, 3, z), 180, 22, 34); n++; }
        Survey.View("vil_back.jpg", new Vector3(0, 3, -8), 20, 24, 34);
    }
}
/// Lays out whole villages: packed rows of houses on two levels, a paved square, and everything that makes a street look lived in.
public static partial class WorldBuilder
{
    static Vector3 innDoor;
    static bool Near(Vector2 p, float x, float z, float r) => (p - new Vector2(x, z)).magnitude < r;
    static int lastFloors;
    static (int w, int d, bool side, int floors) Shape(int most, bool shallow) { bool side = Random.value < .5f; int w = side ? Random.value < .5f ? 4 : 6 : Random.value < .55f ? 4 : 6, d = !side ? 6 : w == 4 ? Random.value < .5f ? 6 : 8 : Random.value < .6f ? 8 : 10; int f = Random.Range(1, most + 1); if (f == lastFloors) f = f == most ? Mathf.Max(1, f - 1) : f + 1; lastFloors = f; return (w, d, side, f); }
    /// Houses shoulder to shoulder, all facing the camera.
    static void Row(Style s, float x0, float x1, float front, int most, params Vector2[] gaps)
    {
        for (float x = x0; x < x1 - 3.7f;)
        {
            var (w, d, side, f) = Shape(most, true); float e = (side ? d : w) * .92f + .14f; if (x + e > x1 || gaps.Any(g => x + e > g.x && x < g.x)) { w = 4; d = 6; side = false; e = 3.82f; } var hit = gaps.Where(g => x + e > g.x && x < g.y).ToArray(); if (hit.Length > 0) { x = hit[0].y; continue; }
            float deep = (side ? w : d) * .92f; Cottage(s, x + e / 2, front - deep / 2 - Random.Range(0, .5f), side ? -90 : 0, w, d, f, side, .92f, Y(x + e / 2, front + .4f) + .04f); x += e + (Random.value < .22f ? 1.1f : 0);
        }
    }
    /// Houses along the side of the square. dir is 1 when they look towards +x.
    static void Column(Style s, float z0, float z1, float front, int dir, int most)
    { for (float z = z0; z < z1 - 3.7f;) { var (w, d, side, f) = Shape(most, true); float e = (side ? d : w) * .92f + .14f; if (z + e > z1) { w = 4; d = 6; side = false; e = 3.82f; } float deep = (side ? w : d) * .92f; Cottage(s, front - dir * (deep / 2 + Random.Range(0, .4f)), z + e / 2, side ? dir > 0 ? 0 : 180 : 90 * dir, w, d, f, side, .92f, Y(front + dir * .4f, z + e / 2) + .04f); z += e + (Random.value < .2f ? 1 : 0); } }
    static GameObject Tower(Style st, float x, float z, int floors, float ground)
    {
        var k = new Joiner(st); string w = st.id == "Coast" ? "Plaster" : "UnevenBrick"; for (int f = 0; f < floors; f++) for (int i = 0; i < 4; i++) for (int j = 0; j < 2; j++) { var q = Quaternion.Euler(0, i * 90, 0); var at = q * new Vector3(j * 2 - 1, 0, 2) + Vector3.up * f * 3; bool win = f == floors - 1 || (f + i + j) % 3 == 0 && f > 0, door = f == 0 && i == 0 && j == 0; k.Add(door ? $"Wall_{w}_Door_Round" : win ? $"Wall_{w}_Window_Thin_Round" : $"Wall_{w}_Straight", at, i * 90); if (door) { k.Add("DoorFrame_Round_WoodDark", at); k.Add("Door_1_Round", at + Vector3.right * .51f); } else if (win) k.Add("Window_Thin_Round1", at, i * 90); if (j == 0) k.Add(st.corner, q * new Vector3(2, 0, 2) + Vector3.up * f * 3); }
        k.Add("Roof_Tower_RoundTiles", Vector3.up * floors * 3); k.Slab("Brick", Vector3.down * 1.5f, new Vector3(4.5f, 1.6f, 4.5f)); var g = k.Done("House tower " + st.id, scenery); g.transform.position = new Vector3(x, ground, z); g.transform.localScale = Vector3.one * .95f; var c = g.AddComponent<BoxCollider>(); c.center = Vector3.up * floors * 1.5f; c.size = new Vector3(4.4f, floors * 3 + 2, 4.4f); houses.Add(g); return g;
    }
    /// The light at Saltcove: a whitewashed round tower with bands in the blue of the village roofs, a railed walk under the lamp room, and the keeper's cottage at its foot. Returns the spot in front of the cottage door.
    static Vector3 Lighthouse(Style st, float x, float z, float? ground = null)
    {
        Kitted(st); var chance = Random.state; Random.InitState(3); var k = new Joiner(st); string bp = Vil + "Mats/" + st.id + "Paint.mat"; var paint = AssetDatabase.LoadAssetAtPath<Material>(bp); if (!paint) { paint = new Material(st.mats["Plaster"]); AssetDatabase.CreateAsset(paint, bp); } paint.shader = st.mats["Plaster"].shader; paint.CopyPropertiesFromMaterial(st.mats["Plaster"]); paint.color = C(.13f, .4f, .58f); EditorUtility.SetDirty(paint); st.mats["Paint"] = paint;
        const float R0 = 2.35f, R1 = 1.5f, Foot = 1.3f, Top = 11.8f; float At(float h) => Mathf.Lerp(R0, R1, Mathf.Pow((h - Foot) / (Top - Foot), .8f)); void Drum(string m, float a, float b, float ra, float rb) => k.Drum(m, a, b, ra, rb, 16);
        Drum("UnevenBrick", -2, Foot, 2.75f, 2.6f); Drum("RockTrim", Foot, Foot + .16f, 2.72f, 2.66f); const int N = 9; for (int i = 0; i < N; i++) { float a = Mathf.Lerp(Foot + .1f, Top, i / (float)N), b = Mathf.Lerp(Foot + .1f, Top, (i + 1f) / N); Drum(i == 3 || i == 4 || i == 7 ? "Paint" : "Plaster", a, b, At(a), At(b)); }
        // windows, one above the other but never quite in line
        foreach (var (h, turn) in new[] { (4f, 18f), (7f, -24f), (10f, 12f) }) { var q = Quaternion.Euler(0, turn, 0); float r = At(h) - .06f; k.Slab("WoodTrim", q * new Vector3(0, 0, r) + Vector3.up * (h - .5f), new Vector3(.72f, 1.12f, .3f), turn); k.Slab("WindowGlass", q * new Vector3(0, 0, r + .03f) + Vector3.up * (h - .4f), new Vector3(.5f, .9f, .3f), turn); k.Slab("WoodTrim", q * new Vector3(0, 0, r + .05f) + Vector3.up * (h - .4f), new Vector3(.06f, .9f, .3f), turn); k.Slab("RockTrim", q * new Vector3(0, 0, r + .06f) + Vector3.up * (h - .62f), new Vector3(.9f, .12f, .36f), turn); }
        // the walk and its rail
        Drum("RockTrim", Top - .5f, Top, 1.6f, 2.25f); Drum("WoodTrim", Top, Top + .14f, 2.4f, 2.4f); const int P = 16; for (int i = 0; i < P; i++) { float t = i * 360f / P; var q = Quaternion.Euler(0, t, 0); k.Slab("WoodTrim", q * new Vector3(0, 0, 2.26f) + Vector3.up * (Top + .1f), new Vector3(.09f, .95f, .09f), t); var mid = Quaternion.Euler(0, t + 180f / P, 0); foreach (float h in new[] { .5f, .98f }) k.Slab("WoodTrim", mid * new Vector3(0, 0, 2.22f) + Vector3.up * (Top + h), new Vector3(.92f, .08f, .08f), t + 180f / P); }
        // the lamp room: glass between posts, on a low wall, under a tiled cap
        Drum("Plaster", Top + .1f, Top + .7f, 1.3f, 1.3f); Drum("RockTrim", Top + .7f, Top + .8f, 1.38f, 1.38f); Drum("WindowGlass", Top + .8f, Top + 2.2f, 1.18f, 1.18f); for (int i = 0; i < 8; i++) { float t = i * 45; k.Slab("WoodTrim", Quaternion.Euler(0, t, 0) * new Vector3(0, 0, 1.2f) + Vector3.up * (Top + .75f), new Vector3(.12f, 1.5f, .12f), t); } Drum("WoodTrim", Top + 2.2f, Top + 2.34f, 1.7f, 1.7f); Drum("RoundTiles", Top + 2.3f, Top + 3.2f, 1.78f, .95f); Drum("RoundTiles", Top + 3.2f, Top + 4.1f, .95f, .1f); Drum("RockTrim", Top + 4f, Top + 4.3f, .16f, .16f); Drum("RockTrim", Top + 4.3f, Top + 4.7f, .16f, .02f);
        float y = ground ?? Y(x, z) - .1f; var g = k.Done("Lighthouse tower", scenery); g.transform.position = new Vector3(x, y, z); var body = g.AddComponent<BoxCollider>(); body.center = Vector3.up * 7; body.size = new Vector3(4.6f, 16, 4.6f);
        var lamp = new GameObject("Tower lamp"); lamp.transform.SetParent(scenery); lamp.transform.position = new Vector3(x, y + Top + .3f, z); Glow(lamp.transform, C(1, .8f, .5f), 9, 2.4f); Halo(lamp.GetComponentInChildren<Light>(), 4.5f, .8f);
        var door = Cottage(st, x - 3.9f, z + .6f, 0, 4, 6, 1, false, .92f, ground); Random.state = chance; return door;
    }
    /// Its own object, so it can fade when someone walks behind it.
    static void Stall(Vector3 at, Bit a, Bit b, bool red)
    {
        var k = new Dresser { one = true }; var f = Vector3.forward; foreach (int s in new[] { -1, 1 }) { k.Box(Bit.Wood, Bit.Wood, at + new Vector3(s * 1.15f, 0, .55f), .1f, 1.95f, .1f, f); k.Box(Bit.Wood, Bit.Wood, at + new Vector3(s * 1.15f, 0, -.7f), .1f, 2.5f, .1f, f); } k.Box(Bit.Wood, Bit.Cloth, at, 2.2f, .8f, .85f, f);
        for (int i = 0; i < 8; i++) { if (i % 2 == 0 == red) continue; var c = Bit.Cloth; float x = -1.15f + (i + .5f) * .3f - .05f; k.Quad(c, at + new Vector3(x, 2.24f, 0), Vector3.right * .15f, new Vector3(0, .29f, -.82f), Vector3.up + f * .3f, true); k.Quad(c, at + new Vector3(x, 1.86f, .83f), Vector3.right * .15f, Vector3.up * .11f, f, true); }
        for (int i = 0; i < 3; i++) { var m = at + new Vector3(-.72f + i * .72f, .8f, .06f); k.Box(Bit.Basket, Bit.Soil, m, .64f, .16f, .6f, f); k.Heap(i % 2 == 0 ? a : b, m + Vector3.up * .15f, .62f, .56f, f, .11f); } k.Box(Bit.Wood, Bit.Soil, at + new Vector3(1.55f, 0, .45f), .6f, .36f, .5f, f); k.Heap(b, at + new Vector3(1.55f, .33f, .45f), .56f, .46f, f, .13f); Block(at, new Vector3(2.5f, 1.4f, 1.2f)); var c0 = k.Finish("Stall").AddComponent<BoxCollider>(); Awning(c0.transform, at, !red); c0.center = at + Vector3.up * 1.25f; c0.size = new Vector3(2.5f, 2.5f, 1.2f);
    }
    static void Washing(Dresser k, Vector3 a, Vector3 b)
    { foreach (var p in new[] { a, b }) k.Box(Bit.Wood, Bit.Wood, p, .09f, 2.2f, .09f, Vector3.forward); var u = a + Vector3.up * 2.1f; var d = b - a; int n = Mathf.RoundToInt(d.magnitude / .62f); k.Quad(Bit.Rope, u + d / 2, d / 2, Vector3.up * .018f, Vector3.forward, true); for (int i = 1; i < n; i++) if (Random.value < .85f) { float h = Random.Range(.3f, .5f); k.Quad(new[] { Bit.Cloth, Bit.RedCloth, Bit.Cloth }[i % 3], u + d * i / n + Vector3.down * h, d.normalized * .24f, Vector3.up * h, Vector3.forward, true); } }
    static Material smokeMat; static Material SmokeMat { get { const string p = "Assets/RPG/World/Smoke.mat"; if (!smokeMat) smokeMat = AssetDatabase.LoadAssetAtPath<Material>(p); if (!smokeMat) { smokeMat = new Material(Shader.Find("Legacy Shaders/Particles/Alpha Blended")); AssetDatabase.CreateAsset(smokeMat, p); } smokeMat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/RPG/Resources/UI/glow.png"); return smokeMat; } }
    static void Smoke(Vector3 at)
    { var s = Particles("Chimney smoke", root, at, new Color(.8f, .8f, .85f, .2f), 3.2f, 5.5f, 1.3f, .12f, Vector3.one * .2f, .75f, 30, .25f); s.GetComponent<ParticleSystemRenderer>().sharedMaterial = SmokeMat; var z = s.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, .35f, 1, 1.6f)); }
    static void Glowing(Vector3 at, float range, float power) { var l = new GameObject("Hearth light").AddComponent<Light>(); l.transform.SetParent(root); l.transform.position = at; l.type = LightType.Point; l.color = C(1, .55f, .22f); l.range = range; l.intensity = power; l.lightmapBakeType = LightmapBakeType.Realtime; l.gameObject.AddComponent<Flicker>(); Halo(l, 3.4f, .7f); }

    static void Settlement(Region r, Layout v)
    {
        var s = v.st; Kitted(s); houses.Clear(); sills.Clear(); vents.Clear(); doors.Clear(); boards.Clear(); Random.InitState((int)(v.Box.x * 7 + v.Box.y)); bool farm = v.look == "Farm", dune = v.look == "Dune", sea = v.sea, snow = s.snow > 0; soft.Clear(); if (dune) Mudded(s); GameObject mill = null;
        var town = s; foreach (var l in v.lots)
        {
            if (l.kind.StartsWith("House")) { Packed(l); continue; } s = Front(v, l);
            float t = l.yaw * Mathf.Deg2Rad; var f = l.side ? new Vector2(Mathf.Cos(t), -Mathf.Sin(t)) : new Vector2(Mathf.Sin(t), Mathf.Cos(t)); float deep = (l.side ? l.w : l.d) * .46f, front = Y(l.x + f.x * (deep + .4f), l.z + f.y * (deep + .4f)), high = front; var q = Quaternion.Euler(0, l.yaw, 0); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) { var c = q * new Vector3(a * l.w * .46f, 0, b * l.d * .46f); high = Mathf.Max(high, Y(l.x + c.x, l.z + c.z)); }
            float ground = (l.kind == "wharf" || l.kind == "inn" && sea ? front : Mathf.Max(front, high - .7f)) + .04f; if (dune) { Adobe(v, l, ground); continue; } if (l.kind == "tower" || l.kind == "steeple" || l.kind == "clock" || l.kind == "beacon") { Tower(s, l.x, l.z, l.floors, ground); continue; } if (l.kind == "mill") { mill = Tower(s, l.x, l.z, l.floors, ground); continue; }
            bool porch = s.porch, vines = s.vines; string wall = s.wall; if (l.kind == "barn") { s.porch = false; s.wall = farm ? "UnevenBrick" : wall; } if (l.kind.StartsWith("church") || l.kind == "keep") { s.porch = false; s.wall = "UnevenBrick"; } s.balcony = sea && (l.kind == "wharf" || l.kind == "inn"); stilts = l.kind == "store"; var door = Cottage(s, l.x, l.z, l.yaw, l.w, l.d, l.floors, l.side, .92f, ground + (stilts ? .8f : 0)); s.porch = porch; s.vines = vines; s.wall = wall; s.balcony = false; stilts = false; if (l.kind == "inn") innDoor = door; if (l.kind != "") named[l.kind] = door; if (l.kind.StartsWith("church") || l.kind == "keep" || l.kind == "store" || l.kind == "barn") boards.Remove(door);
        }
        s = town; Ring(v); foreach (var y in v.yards) Churchyard(v, y); if (sea) Harbour(v); foreach (var (at, way, name) in v.ways) Arch(s, at, way, name, farm || dune ? Red : sea || v.look == "Port" ? Blue : Green, p => 99, false, true);
        // anything older that ended up inside a house or on a street goes
        Physics.SyncTransforms(); foreach (var t in scenery.Cast<Transform>().Where(t => (t.name.StartsWith("Tree") || t.name.StartsWith("Rock")) && v.Sd(new Vector2(t.position.x, t.position.z)) < 1.5f).ToList()) Object.DestroyImmediate(t.gameObject);
        var k = new Dresser(); Boxes(k, 0, snow); settled = v; foreach (var a in soft) a(k); soft.Clear(); foreach (var p in vents.OrderBy(_ => Random.value).Take(farm ? 8 : sea ? 6 : v.look == "Port" ? 12 : 15)) Smoke(p);
        foreach (var (id, x, z, yaw) in v.feats)
        {
            if (id.StartsWith("Fishnet") || Clutter.Banned(zone.id, x, z)) continue;   /* nets across a walkway cannot be seen from this height */ var c = V3(x, z); switch (id)
            {
                case "appletree": { var j = new Joiner(s); for (int i = 0; i < 12; i++) j.Slab("Brick", Quaternion.Euler(0, i * 30, 0) * Vector3.forward * 2.1f, new Vector3(1.22f, .62f, .5f), i * 30); for (int i = 0; i < 3; i++) j.Slab("WoodTrim", Vector3.zero, new Vector3(3.6f, .5f + i * .004f, 2.1f), i * 60); j.Done("Keep planter", scenery).transform.position = c; Block(c, new Vector3(4.6f, 1.2f, 4.6f)); k.Box(Bit.Wood, Bit.Wood, c + Vector3.up * .4f, .6f, 3.4f, .55f, Vector3.forward); foreach (var (o, w) in new[] { (new Vector3(0, 5.2f, 0), new Vector3(2.9f, 1.9f, 2.4f)), (new Vector3(-1.7f, 4.3f, .3f), new Vector3(1.7f, 1.2f, 1.4f)), (new Vector3(1.8f, 4.4f, .2f), new Vector3(1.7f, 1.2f, 1.4f)) }) k.Bush(c + o, w, Greens, new[] { Bit.Apple }, .1f, .26f); k.Bush(c + new Vector3(0, .75f, 1.3f), new Vector3(1.7f, .3f, .4f), Greens, Beds[0], .7f, .13f); break; }
                case "fire": { var j = new Joiner(s); for (int i = 0; i < 14; i++) j.Slab("Brick", Quaternion.Euler(0, i * 25.7f, 0) * Vector3.forward * 1.7f, new Vector3(.78f, .5f, .45f), i * 25.7f); j.Done("Keep fire ring", scenery).transform.position = c; for (int i = 0; i < 5; i++) k.Box(Bit.Wood, Bit.Coal, c + Quaternion.Euler(0, i * 72, 0) * Vector3.forward * .5f, .3f, .9f, .3f, Quaternion.Euler(0, i * 72, 0) * Vector3.forward); Flame(root, c + Vector3.up * .7f, 2.6f); Flame(root, c + Vector3.up * .9f, 3.2f); Flame(root, c + new Vector3(0, .7f, .7f), 1.8f); Particles("Fire core", root, c + new Vector3(0, .8f, .3f), new Color(1, .8f, .35f, 1), 30, .7f, 1.1f, .1f, new Vector3(.7f, .1f, .4f), 2.2f, 60, .2f); Particles("Fire sparks", root, c + Vector3.up * 1.5f, new Color(1, .6f, .2f, 1), 9, 2.6f, .13f, .3f, Vector3.one * .6f, 1.9f, 40, 1); Glowing(c + Vector3.up * 3.4f, 17, 1.25f); Block(c, new Vector3(3.6f, 1.2f, 3.6f)); break; }
                case "oasis": c.y = Y(x + 7, z); Spring(v, c); Runnel(s, P2(x + 1.4f, z + 6.2f), P2(x + 1.4f, z + 18.3f)); Runnel(s, P2(x - 8, z + 18.3f), P2(x + 11.4f, z + 18.3f)); Runs(); break;
                case "fountain": Fountain(v, c); break;
                case "Crane2": { var q = Quaternion.Euler(0, yaw, 0); k.Box(Bit.Wood, Bit.Wood, c, 1.7f, .35f, 1.7f, Vector3.forward); k.Box(Bit.Wood, Bit.Wood, c, .5f, 5.6f, .5f, Vector3.forward); foreach (int e in new[] { -1, 1 }) k.Box(Bit.Wood, Bit.Wood, c + q * new Vector3(e * .55f, 0, 0), .2f, 3.2f, .2f, Vector3.forward); k.Box(Bit.Wood, Bit.Wood, c + Vector3.up * 5.3f + q * Vector3.forward * 1.3f, .34f, .34f, 4.4f, q * Vector3.forward); k.Box(Bit.Wood, Bit.Wood, c + Vector3.up * 3.9f + q * Vector3.forward * .9f, .24f, 1.4f, .24f, Vector3.forward); var hook = c + Vector3.up * 5.3f + q * Vector3.forward * 3.2f; k.Quad(Bit.Rope, hook + Vector3.down * 1.4f, Vector3.right * .03f, Vector3.up * 1.4f, Vector3.forward, true); k.Box(Bit.Basket, Bit.Straw, hook + Vector3.down * 3.5f, .8f, .7f, .8f, Vector3.forward); Block(c, new Vector3(1.8f, 5, 1.8f)); break; }
                case "lantern": break;   // built with the square
                case "well": Prop("Well2", x, z, yaw); break;
                default: Prop(id, x, z, yaw); break;
            }
        }
        var good = dune ? new[] { (Bit.Orange, Bit.Spice), (Bit.Spice, Bit.Grape), (Bit.Clay, Bit.Lemon), (Bit.Pumpkin, Bit.Orange) } : sea ? new[] { (Bit.Lemon, Bit.Coco), (Bit.Shell, Bit.Orange), (Bit.Grape, Bit.Lemon), (Bit.Cabbage, Bit.Orange) } : new[] { (Bit.Apple, Bit.Pumpkin), (Bit.Cabbage, Bit.Orange), (Bit.Grape, Bit.Apple), (Bit.Lemon, Bit.Cabbage) }; for (int i = 0; i < v.stalls.Length; i++) Stall(V3(v.stalls[i].x, v.stalls[i].y), good[i % 4].Item1, good[i % 4].Item2, i % 2 == 0);
        for (int i = 0; i < v.crofts.Length; i++) Garden(k, v, v.crofts[i], i); Filling(k, v); k.Finish("Village life"); if (mill) Mill(s, mill); foreach (var l in v.lamps) Prop("Lamp1", l.x, l.y, 0); int lines = snow ? 0 : dune ? Shade(v) : Lines(v); if (dune) Serai(s, 176, 212);
        Debug.Log($"[RPG] village {v.name}: {houses.Count} houses, {v.crofts.Length} gardens, {sills.Count} windows, {lines} washing lines");
    }
    static bool stilts;
    /// The place name, inn and people of a town. Everyone's spot is on the plan.
    static void Folk(string title, string track, Layout v, string inn, string spawn) => Settle(title, track, V3(v.Box.center.x, v.Box.center.y), new Vector3(v.Box.width + 4, 40, v.Box.height + 3), inn, spawn, v.folk);
    static void Settle(string title, string track, Vector3 at, Vector3 size, string inn, string spawn, params (string id, float x, float z, float wander)[] people) { var g = new GameObject("Place " + title); g.transform.SetParent(root); g.transform.position = at; var p = g.AddComponent<Place>(); p.title = title; p.track = track; p.size = size; Entrance(inn, innDoor, spawn, "Enter " + inn, "stew"); foreach (var q in people) Person(q.id, V3(q.x, q.z), q.wander); }
}
