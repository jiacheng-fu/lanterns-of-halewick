using System.Collections.Generic; using System.Linq; using RPG; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using Random = UnityEngine.Random;

/// Puts village houses together from the parts of Quaternius's Medieval Village MegaKit. Each village has its own colours, walls and shapes.
public static partial class WorldBuilder
{
    const string Vil = "Assets/RPG/World/Village/";
    class Style { public string id, from, wall, corner = "Corner_ExteriorWide_Wood"; public float snow; public bool balcony, vines, porch, brick; public Color tint = Color.white, roof = Color.white; public Dictionary<string, Material> mats; }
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
        public void Slab(string mat, Vector3 foot, Vector3 size, float yaw = 0) { var t = GameObject.CreatePrimitive(PrimitiveType.Cube); var me = Object.Instantiate(t.GetComponent<MeshFilter>().sharedMesh); Object.DestroyImmediate(t); var v = me.vertices; var n = me.normals; var u = new Vector2[v.Length]; for (int i = 0; i < v.Length; i++) { var p = Vector3.Scale(v[i], size); u[i] = (Mathf.Abs(n[i].y) > .5f ? new Vector2(p.x, p.z) : Mathf.Abs(n[i].x) > .5f ? new Vector2(p.z, p.y) : new Vector2(p.x, p.y)) / 2; } me.uv = u; var m = st.mats[mat]; if (!by.TryGetValue(m, out var l)) by[m] = l = new List<CombineInstance>(); l.Add(new CombineInstance { mesh = me, transform = Matrix4x4.TRS(foot + Vector3.up * size.y / 2, Quaternion.Euler(0, yaw, 0), size) }); }
        public GameObject Done(string name, Transform parent)
        {
            var g = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(parent, false); var per = new List<CombineInstance>(); foreach (var l in by.Values) { var one = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; one.CombineMeshes(l.ToArray(), true, true); per.Add(new CombineInstance { mesh = one }); }
            var me = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; me.CombineMeshes(per.ToArray(), false, false); me.tangents = null; me.colors = null; me.uv2 = me.uv3 = me.uv4 = null; me.Optimize(); me.RecalculateBounds(); foreach (var p in per) Object.DestroyImmediate(p.mesh); g.GetComponent<MeshFilter>().sharedMesh = me; g.GetComponent<MeshRenderer>().sharedMaterials = by.Keys.ToArray(); g.isStatic = true; return g;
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
    /// Its own object, so it can fade when someone walks behind it.
    static void Stall(Vector3 at, Bit a, Bit b, bool red)
    {
        var k = new Dresser { one = true }; var f = Vector3.forward; foreach (int s in new[] { -1, 1 }) { k.Box(Bit.Wood, Bit.Wood, at + new Vector3(s * 1.15f, 0, .55f), .1f, 1.95f, .1f, f); k.Box(Bit.Wood, Bit.Wood, at + new Vector3(s * 1.15f, 0, -.7f), .1f, 2.5f, .1f, f); } k.Box(Bit.Wood, Bit.Cloth, at, 2.2f, .8f, .85f, f);
        for (int i = 0; i < 8; i++) { var c = i % 2 == 0 == red ? Bit.RedCloth : Bit.Cloth; float x = -1.15f + (i + .5f) * .3f - .05f; k.Quad(c, at + new Vector3(x, 2.24f, 0), Vector3.right * .15f, new Vector3(0, .29f, -.82f), Vector3.up + f * .3f, true); k.Quad(c, at + new Vector3(x, 1.86f, .83f), Vector3.right * .15f, Vector3.up * .11f, f, true); }
        for (int i = 0; i < 3; i++) { var m = at + new Vector3(-.72f + i * .72f, .8f, .06f); k.Box(Bit.Basket, Bit.Soil, m, .64f, .16f, .6f, f); k.Heap(i % 2 == 0 ? a : b, m + Vector3.up * .15f, .62f, .56f, f, .11f); } k.Box(Bit.Wood, Bit.Soil, at + new Vector3(1.55f, 0, .45f), .6f, .36f, .5f, f); k.Heap(b, at + new Vector3(1.55f, .33f, .45f), .56f, .46f, f, .13f); Block(at, new Vector3(2.5f, 1.4f, 1.2f)); var c0 = k.Finish("Stall").AddComponent<BoxCollider>(); c0.center = at + Vector3.up * 1.25f; c0.size = new Vector3(2.5f, 2.5f, 1.2f);
    }
    static void Washing(Dresser k, Vector3 a, Vector3 b)
    { foreach (var p in new[] { a, b }) k.Box(Bit.Wood, Bit.Wood, p, .09f, 2.2f, .09f, Vector3.forward); var u = a + Vector3.up * 2.1f; var d = b - a; int n = Mathf.RoundToInt(d.magnitude / .62f); k.Quad(Bit.Rope, u + d / 2, d / 2, Vector3.up * .018f, Vector3.forward, true); for (int i = 1; i < n; i++) if (Random.value < .85f) { float h = Random.Range(.3f, .5f); k.Quad(new[] { Bit.Cloth, Bit.RedCloth, Bit.Cloth }[i % 3], u + d * i / n + Vector3.down * h, d.normalized * .24f, Vector3.up * h, Vector3.forward, true); } }
    static Material smokeMat; static void Smoke(Vector3 at)
    { const string p = "Assets/RPG/World/Smoke.mat"; if (!smokeMat) smokeMat = AssetDatabase.LoadAssetAtPath<Material>(p); if (!smokeMat) { smokeMat = new Material(Shader.Find("Legacy Shaders/Particles/Alpha Blended")); AssetDatabase.CreateAsset(smokeMat, p); } smokeMat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/RPG/Resources/UI/glow.png"); var s = Particles("Chimney smoke", root, at, new Color(.8f, .8f, .85f, .2f), 3.2f, 5.5f, 1.3f, .12f, Vector3.one * .2f, .75f, 30, .25f); s.GetComponent<ParticleSystemRenderer>().sharedMaterial = smokeMat; var z = s.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, .35f, 1, 1.6f)); }
    static void Glowing(Vector3 at, float range, float power) { var l = new GameObject("Hearth light").AddComponent<Light>(); l.transform.SetParent(root); l.transform.position = at; l.type = LightType.Point; l.color = C(1, .55f, .22f); l.range = range; l.intensity = power; l.lightmapBakeType = LightmapBakeType.Realtime; l.gameObject.AddComponent<Flicker>(); Halo(l, 3.4f, .7f); }

    static void Settlement(Region r, Layout v)
    {
        var s = v.st; Kitted(s); houses.Clear(); sills.Clear(); vents.Clear(); doors.Clear(); boards.Clear(); Random.InitState((int)(v.Box.x * 7 + v.Box.y)); bool farm = v.look == "Farm", sea = v.sea, snow = s.snow > 0; GameObject mill = null;
        var town = s; foreach (var l in v.lots)
        {
            if (l.kind.StartsWith("House")) { Packed(l); continue; } s = Front(v, l);
            float t = l.yaw * Mathf.Deg2Rad; var f = l.side ? new Vector2(Mathf.Cos(t), -Mathf.Sin(t)) : new Vector2(Mathf.Sin(t), Mathf.Cos(t)); float deep = (l.side ? l.w : l.d) * .46f, front = Y(l.x + f.x * (deep + .4f), l.z + f.y * (deep + .4f)), high = front; var q = Quaternion.Euler(0, l.yaw, 0); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) { var c = q * new Vector3(a * l.w * .46f, 0, b * l.d * .46f); high = Mathf.Max(high, Y(l.x + c.x, l.z + c.z)); }
            float ground = (l.kind == "wharf" || l.kind == "inn" && sea ? front : Mathf.Max(front, high - .7f)) + .04f; if (l.kind == "tower" || l.kind == "steeple" || l.kind == "clock" || l.kind == "beacon") { Tower(s, l.x, l.z, l.floors, ground); continue; } if (l.kind == "mill") { mill = Tower(s, l.x, l.z, l.floors, ground); continue; }
            bool porch = s.porch, vines = s.vines; string wall = s.wall; if (l.kind == "barn") { s.porch = false; s.wall = farm ? "UnevenBrick" : wall; } if (l.kind.StartsWith("church") || l.kind == "keep") { s.porch = false; s.wall = "UnevenBrick"; } s.balcony = sea && (l.kind == "wharf" || l.kind == "inn"); stilts = l.kind == "store"; var door = Cottage(s, l.x, l.z, l.yaw, l.w, l.d, l.floors, l.side, .92f, ground + (stilts ? .8f : 0)); s.porch = porch; s.vines = vines; s.wall = wall; s.balcony = false; stilts = false; if (l.kind == "inn") innDoor = door; if (l.kind != "") named[l.kind] = door; if (l.kind.StartsWith("church") || l.kind == "keep" || l.kind == "store" || l.kind == "barn") boards.Remove(door);
        }
        s = town; Ring(v); foreach (var y in v.yards) Churchyard(v, y); if (sea) Harbour(v); foreach (var (at, way, name) in v.ways) Arch(s, at, way, name, farm ? Red : sea || v.look == "Port" ? Blue : Green, p => 99, false, true);
        // anything older that ended up inside a house or on a street goes
        Physics.SyncTransforms(); foreach (var t in scenery.Cast<Transform>().Where(t => (t.name.StartsWith("Tree") || t.name.StartsWith("Rock")) && v.Sd(new Vector2(t.position.x, t.position.z)) < 1.5f).ToList()) Object.DestroyImmediate(t.gameObject);
        var k = new Dresser(); Boxes(k, 0, snow); settled = v; foreach (var p in vents.OrderBy(_ => Random.value).Take(farm ? 8 : sea ? 6 : v.look == "Port" ? 12 : 15)) Smoke(p);
        foreach (var (id, x, z, yaw) in v.feats)
        {
            var c = V3(x, z); switch (id)
            {
                case "appletree": { var j = new Joiner(s); for (int i = 0; i < 12; i++) j.Slab("Brick", Quaternion.Euler(0, i * 30, 0) * Vector3.forward * 2.1f, new Vector3(1.22f, .62f, .5f), i * 30); for (int i = 0; i < 3; i++) j.Slab("WoodTrim", Vector3.zero, new Vector3(3.6f, .5f + i * .004f, 2.1f), i * 60); j.Done("Keep planter", scenery).transform.position = c; Block(c, new Vector3(4.6f, 1.2f, 4.6f)); k.Box(Bit.Wood, Bit.Wood, c + Vector3.up * .4f, .6f, 3.4f, .55f, Vector3.forward); foreach (var (o, w) in new[] { (new Vector3(0, 5.2f, 0), new Vector3(2.9f, 1.9f, 2.4f)), (new Vector3(-1.7f, 4.3f, .3f), new Vector3(1.7f, 1.2f, 1.4f)), (new Vector3(1.8f, 4.4f, .2f), new Vector3(1.7f, 1.2f, 1.4f)) }) k.Bush(c + o, w, Greens, new[] { Bit.Apple }, .1f, .26f); k.Bush(c + new Vector3(0, .75f, 1.3f), new Vector3(1.7f, .3f, .4f), Greens, Beds[0], .7f, .13f); break; }
                case "fire": { var j = new Joiner(s); for (int i = 0; i < 14; i++) j.Slab("Brick", Quaternion.Euler(0, i * 25.7f, 0) * Vector3.forward * 1.7f, new Vector3(.78f, .5f, .45f), i * 25.7f); j.Done("Keep fire ring", scenery).transform.position = c; for (int i = 0; i < 5; i++) k.Box(Bit.Wood, Bit.Coal, c + Quaternion.Euler(0, i * 72, 0) * Vector3.forward * .5f, .3f, .9f, .3f, Quaternion.Euler(0, i * 72, 0) * Vector3.forward); Flame(root, c + Vector3.up * .7f, 2.6f); Flame(root, c + Vector3.up * .9f, 3.2f); Flame(root, c + new Vector3(0, .7f, .7f), 1.8f); Particles("Fire core", root, c + new Vector3(0, .8f, .3f), new Color(1, .8f, .35f, 1), 30, .7f, 1.1f, .1f, new Vector3(.7f, .1f, .4f), 2.2f, 60, .2f); Particles("Fire sparks", root, c + Vector3.up * 1.5f, new Color(1, .6f, .2f, 1), 9, 2.6f, .13f, .3f, Vector3.one * .6f, 1.9f, 40, 1); Glowing(c + Vector3.up * 3.4f, 17, 1.25f); Block(c, new Vector3(3.6f, 1.2f, 3.6f)); break; }
                case "fountain": Fountain(v, c); break;
                case "Crane2": { var q = Quaternion.Euler(0, yaw, 0); k.Box(Bit.Wood, Bit.Wood, c, 1.7f, .35f, 1.7f, Vector3.forward); k.Box(Bit.Wood, Bit.Wood, c, .5f, 5.6f, .5f, Vector3.forward); foreach (int e in new[] { -1, 1 }) k.Box(Bit.Wood, Bit.Wood, c + q * new Vector3(e * .55f, 0, 0), .2f, 3.2f, .2f, Vector3.forward); k.Box(Bit.Wood, Bit.Wood, c + Vector3.up * 5.3f + q * Vector3.forward * 1.3f, .34f, .34f, 4.4f, q * Vector3.forward); k.Box(Bit.Wood, Bit.Wood, c + Vector3.up * 3.9f + q * Vector3.forward * .9f, .24f, 1.4f, .24f, Vector3.forward); var hook = c + Vector3.up * 5.3f + q * Vector3.forward * 3.2f; k.Quad(Bit.Rope, hook + Vector3.down * 1.4f, Vector3.right * .03f, Vector3.up * 1.4f, Vector3.forward, true); k.Box(Bit.Basket, Bit.Straw, hook + Vector3.down * 3.5f, .8f, .7f, .8f, Vector3.forward); Block(c, new Vector3(1.8f, 5, 1.8f)); break; }
                case "lantern": break;   // built with the square
                case "well": Prop("Well2", x, z, yaw); break;
                default: Prop(id, x, z, yaw); break;
            }
        }
        var good = sea ? new[] { (Bit.Lemon, Bit.Coco), (Bit.Shell, Bit.Orange), (Bit.Grape, Bit.Lemon), (Bit.Cabbage, Bit.Orange) } : new[] { (Bit.Apple, Bit.Pumpkin), (Bit.Cabbage, Bit.Orange), (Bit.Grape, Bit.Apple), (Bit.Lemon, Bit.Cabbage) }; for (int i = 0; i < v.stalls.Length; i++) Stall(V3(v.stalls[i].x, v.stalls[i].y), good[i % 4].Item1, good[i % 4].Item2, i % 2 == 0);
        for (int i = 0; i < v.crofts.Length; i++) Garden(k, v, v.crofts[i], i); Filling(k, v); k.Finish("Village life"); if (mill) Mill(s, mill); foreach (var l in v.lamps) Prop("Lamp1", l.x, l.y, 0); int lines = snow ? 0 : Lines(v);
        Debug.Log($"[RPG] village {v.name}: {houses.Count} houses, {v.crofts.Length} gardens, {sills.Count} windows, {lines} washing lines");
    }
    static bool stilts;
    /// The place name, inn and people of a town. Everyone's spot is on the plan.
    static void Folk(string title, string track, Layout v, string inn, string spawn) => Settle(title, track, V3(v.Box.center.x, v.Box.center.y), new Vector3(v.Box.width + 4, 40, v.Box.height + 3), inn, spawn, v.folk);
    static void Settle(string title, string track, Vector3 at, Vector3 size, string inn, string spawn, params (string id, float x, float z, float wander)[] people) { var g = new GameObject("Place " + title); g.transform.SetParent(root); g.transform.position = at; var p = g.AddComponent<Place>(); p.title = title; p.track = track; p.size = size; Entrance(inn, innDoor, spawn, "Enter " + inn, "stew"); foreach (var q in people) Person(q.id, V3(q.x, q.z), q.wander); }
    static void Tavern(int n, string title, string spawn, string scene, Material wall, Material rug, Material sheet, string host, string regular, string prize, string book, params string[] pages)
    {
        bool log = wall == LogWall; var floor = n == 11 ? HerrWarm : n == 12 ? HerrGrey : n == 13 ? HerrDark : FlagWarm; Room(n, title, spawn, scene, 14, 9.5f, floor, wall, !log, "inn", n == 12 ? PanelGrey : n == 13 ? PanelRed : null); Beams(5); Hearth(-3.4f); SideWindow(-1.6f); Window(-.4f); Counter(3.6f, 1.2f, 4); Casks(6, 3.9f, 2); WallShelf(3, 1.3f, 3.6f, n * 3, false); WallShelf(3, 2, 3.6f, n * 5 + 1, false); WallShelf(3.9f, 2.7f, 5, n * 7 + 2, false); R.Icon("stew", 3, 1.25f, 1.2f, .45f); R.Icon("bread", 3.9f, 1.25f, 1.2f, .45f); Hanging(1.6f, 5.6f, 3.1f, 1.5f, n);
        Carpet(rug, -1.4f, -1.2f, 5, 3.4f); RoundTable(-2.8f, -.9f, .8f, n, Red); Stool(-3.95f, -.9f); Stool(-1.65f, -.9f); RoundTable(1.4f, -2.2f, .8f, n + 1, Linen); Stool(.25f, -2.2f); Stool(2.55f, -2.2f); RoundTable(4.8f, -1.5f, .75f, n + 2, n == 12 ? Blue : Green); Stool(3.7f, -1.5f); Stool(5.9f, -1.5f); Bed(-6, 3.2f, sheet); R.Box(sheet, -5.1f, .3f, 3.9f, .08f, 2.1f, 1.5f); R.Prism(GoldM, new Vector3(-5.1f, 2.42f, 4.7f), new Vector3(-5.1f, 2.42f, 2), .035f, .035f, 6); R.Box(sheet, -5.1f, .3f, 2.4f, .1f, 2.1f, .35f); Picture(-6, 2, .7f, .6f, n % 6);
        if (n == 11) { Picture(-1.6f, 1.8f, .8f, .8f, 4); Banner(1, 3, Red, .6f, 1.4f, "bread"); Barrel(-6.4f, .6f, .9f, true); Barrel(-6.4f, -3.4f, .95f, true); Crate(-5.4f, -4, .8f, 10, 2); Crate(5.6f, -4, .85f, -8, 2); Crate(4.6f, -4.2f, .7f, 12, 2); }
        else if (n == 12) { NetWall(-1.6f, 3, 1.3f); Picture(.85f, 1.9f, .6f, .6f, 0); Rope(-6.3f, .7f); Barrel(-6.4f, -3.5f, .95f); Crate(-5.4f, -4, .8f, 10, 3); Crate(5.7f, -4, .85f, -8); R.Prism(Red, new Vector3(4.6f, 0, -4.1f), new Vector3(4.6f, .5f, -4.1f), .28f, .1f, 9); R.Prism(Vial(3), new Vector3(-1.9f, 3.05f, 3.4f), new Vector3(-.9f, 3.05f, 3.4f), .2f, .05f, 7); }
        else if (n == 13) { Antlers(-1.6f, 2.4f); Banner(1, 3, Blue, .6f, 1.4f, "ice"); Logs(-6.1f, .4f); Logs(-6, -3.6f, 2); Sack(-5, -4.1f); Crate(5.7f, -4, .85f, -8); R.Box(Fur, 1.4f, .03f, -3.5f, 1.6f, .03f, .9f, false, 8); }
        else { Picture(-1.6f, 1.8f, .9f, .7f, 5); Banner(1, 3, Green, .6f, 1.4f, "map"); foreach (int s in new[] { 0, 1, 2 }) R.Prism(Straw, new Vector3(-6.3f + s * .3f, 0, .5f - s % 2 * .3f), new Vector3(-6.3f + s * .3f, 1.1f, .5f - s % 2 * .3f), .14f, .24f, 7); R.Solid(-6, 0, .4f, 1, 1, .7f); Sack(-6.3f, -3.4f, 1.1f, Straw); Sack(-5.6f, -3.9f); Crate(5.7f, -4, .85f, -8); Barrel(4.6f, -4, .85f); }
        Barrel(6.5f, .3f, .9f); Plant(2.9f, -4.1f); Chandelier(-.6f, -.6f, 1.8f); Sconce(1.9f, true); Sconce(-1, false); Who(host, 3.6f, 2.3f); Who(regular, -1.6f, .6f, 1); Who(regular.Replace("guest", "2"), -2.8f, -2.2f); Who(regular.Replace("guest", "3"), 4.8f, -.4f); Prize(prize, "hipotion", 1, 0, 6.2f, -2.8f); Book(-2.8f, 0, "Read the slate", book, pages);
    }
}
