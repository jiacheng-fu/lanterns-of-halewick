using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using UnityEngine.AI; using Random = UnityEngine.Random;

/// Port Halewick beyond its old map: the country outside the walls with the hamlet of Westfield, and new colours, stalls and the great lantern inside them.
public static partial class WorldBuilder
{
    static readonly Vector2 EastGate = new Vector2(354, 151), NorthGate = new Vector2(313, 20);
    static readonly Rect[] Crops = { new Rect(334, 96, 19, 15), new Rect(328, 164, 22, 13) };
    static readonly List<(Vector2 p, Vector2 d)> OutExits = new List<(Vector2, Vector2)> { (EastGate, Vector2.right), (NorthGate, Vector2.down) };
    static bool Crop(Vector2 p, float m = 0) => Crops.Any(f => p.x > f.xMin - m && p.x < f.xMax + m && p.y > f.yMin - m && p.y < f.yMax + m);
    static readonly Region Out = new Region
    {
        id = "Outskirts", w = 400, l = 400, water = 1.05f, trees = 420, rocks = 90, gap = 14,
        roads = new[] { new[] { new Vector2(284, 154), new Vector2(300, 154), new Vector2(318, 153), new Vector2(336, 151), new Vector2(356, 151) }, new[] { new Vector2(317, 153), new Vector2(317, 134), new Vector2(325, 116), new Vector2(322, 96), new Vector2(328, 76), new Vector2(318, 58), new Vector2(313, 38), new Vector2(313, 18) }, new[] { new Vector2(318, 58), new Vector2(285, 64), new Vector2(250, 60), new Vector2(224, 58) }, new[] { new Vector2(318, 153), new Vector2(316, 180), new Vector2(311, 205), new Vector2(308, 236) } },
        clear = new[] { new Vector3(336, 150, 21), new Vector3(342, 104, 15), new Vector3(303, 88, 13), new Vector3(338, 58, 13), new Vector3(224, 59, 13), new Vector3(268, 64, 11), new Vector3(308, 238, 13), new Vector3(300, 150, 13), new Vector3(309, 122, 10), new Vector3(313, 206, 14), new Vector3(338, 170, 14) }
    };
    static readonly Rect[] Old = { Rect.MinMaxRect(100, 96, 284, 420), Rect.MinMaxRect(100, 48, 205, 100), Rect.MinMaxRect(100, 80, 250, 100), Rect.MinMaxRect(240, 92, 284, 100), Rect.MinMaxRect(280, 104, 302, 142), Rect.MinMaxRect(280, 132, 314, 142), Rect.MinMaxRect(280, 160, 314, 183), Rect.MinMaxRect(280, 142, 296, 215) };
    /// Metres outside the old town, or 0 within it.
    public static float Away(Vector2 p) { float m = 999; foreach (var r in Old) m = Mathf.Min(m, new Vector2(Mathf.Max(0, Mathf.Max(r.xMin - p.x, p.x - r.xMax)), Mathf.Max(0, Mathf.Max(r.yMin - p.y, p.y - r.yMax))).magnitude); return m; }
    /// Closed to walkers. The far shore, where the rowing boat can land, stays open.
    static bool Shut(Vector2 p) => p.y < 48 && p.x < 205 || Away(p) > 0 && Out.Open(p) > 7.5f && !Near(p, 308, 262, 20) || p.x > 392 || p.y < 5;

    static Material Town2(string tex, int i)
    {
        var roofs = new[] { C(1.05f, .42f, .25f), C(.34f, .5f, .72f), C(.95f, .55f, .24f), C(.42f, .56f, .3f), C(.62f, .3f, .4f), C(.3f, .55f, .56f) }; var walls = new[] { C(1.08f, 1, .8f), C(1.1f, 1.04f, .94f), C(1.12f, .86f, .72f), C(.98f, 1.02f, .84f), C(1.12f, .95f, .6f), C(.84f, .98f, 1.08f) };
        string p = $"Assets/RPG/World/{tex}Town{i}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); var from = AssetDatabase.LoadAssetAtPath<Material>($"Assets/Top-Down city/Origin/Materials Textures/{tex}.mat"); if (!m) { m = new Material(Shader.Find("RPG/Town House")); AssetDatabase.CreateAsset(m, p); } m.shader = Shader.Find("RPG/Town House"); m.mainTexture = from.mainTexture; m.SetTexture("_BumpMap", from.GetTexture("_BumpMap")); m.SetFloat("_Glossiness", .06f); m.SetColor("_Roof", roofs[i]); m.SetColor("_Wall", walls[i]); m.enableInstancing = true; EditorUtility.SetDirty(m); return m;
    }
    /// Each quarter of the town gets its own family of roofs, so you can tell where you are.
    static void Paint()
    {
        int n = 0; foreach (var g in Object.FindObjectsOfType<Transform>().Where(t => PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject) && (t.name.StartsWith("House") || t.name.StartsWith("Shed") || t.name.StartsWith("Outhouse"))))
        {
            var p = g.position; int[] kin = p.x < 184 ? new[] { 1, 5 } : p.z < 128 ? p.x < 236 ? new[] { 4, 0 } : new[] { 3, 5 } : p.x > 244 ? new[] { 2, 3 } : new[] { 0, 0, 2, 1 }; int pick = kin[(int)(H((int)p.x, (int)p.z, 5) * kin.Length * .999f)];
            foreach (var r in g.GetComponentsInChildren<MeshRenderer>()) { var ms = r.sharedMaterials; bool any = false; for (int i = 0; i < ms.Length; i++) { if (!ms[i]) continue; foreach (var tex in new[] { "Houses1", "Houses2" }) if (ms[i].name == tex || ms[i].name.StartsWith(tex + "Town")) { ms[i] = Town2(tex, pick); any = true; break; } } if (any) { r.sharedMaterials = ms; n++; } }
        }
        Debug.Log($"[RPG] town painted: {n} parts");
    }

    /// Shapes and paints the land outside the walls. Always starts from the untouched terrain, so building twice gives the same result.
    static void Land()
    {
        ter = Object.FindObjectOfType<Terrain>(); var td = ter.terrainData; string now = AssetDatabase.GetAssetPath(td), first = now.Replace(".asset", " Untouched.asset"); if (!File.Exists(first)) { AssetDatabase.CopyAsset(now, first); AssetDatabase.Refresh(); } var src = AssetDatabase.LoadAssetAtPath<TerrainData>(first);
        int N = td.heightmapResolution, A = td.alphamapResolution; float W = td.size.x, L = td.size.z, H0 = td.size.y; var was = td.GetHeights(0, 0, N, N); var h = src.GetHeights(0, 0, N, N); var soft = Blur(h, 14, 3); var made = new float[N, N];
        var flats = new[] { new Vector4(335, 147, 23, 10.4f), new Vector4(342, 104, 13, 12.2f), new Vector4(338, 58, 9, 13), new Vector4(224, 59, 9, 11.8f), new Vector4(338, 170, 11, 11) }.Concat(In("Outskirts").Select(s => new Vector4(s.x, s.z, s.r, Y0(soft, (s.At + s.road) / 2, W, L, N) * H0))).ToArray();
        for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
            {
                var p = new Vector2(i * W / (N - 1), j * L / (N - 1)); float v = h[j, i] * H0, k = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.5f, 9, Away(p))); made[j, i] = h[j, i]; if (k <= 0) continue; float o = Out.Open(p), notch = Notch(OutExits, p), g = Mathf.Lerp(v, soft[j, i] * H0, Mathf.InverseLerp(6, 1, o) * .9f);
                foreach (var f in flats) g = Mathf.Lerp(g, f.w, Mathf.SmoothStep(1, 0, Mathf.InverseLerp(f.z, f.z + 9, (p - new Vector2(f.x, f.y)).magnitude)));
                if (v > 2.6f) { g += Bank(o + Noise(p.x, p.y, 7) * .8f, 3.8f) * notch + Mathf.SmoothStep(0, 1, Mathf.InverseLerp(9, 40, o)) * (5 + Noise(p.x, p.y, 30) * 7) * notch; if (notch < 1 && o > -2) g = Mathf.Lerp(g, Y0(soft, NearestExit(p), W, L, N) * H0, (1 - notch) * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-2, 4.5f, o))); }   // eased, or the road breaks where the open land ends
                made[j, i] = Mathf.Lerp(v, g, k) / H0;
            }
        // whatever stands out there moves with the ground
        var things = Object.FindObjectsOfType<Transform>().Where(t => PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject) && Away(new Vector2(t.position.x, t.position.z)) > 1.5f && !t.name.StartsWith("Lighthouse")).ToList(); var old = things.ToDictionary(t => t, t => ter.SampleHeight(t.position)); td.SetHeights(0, 0, made); int moved = 0, gone = 0;
        foreach (var t in things) { float d = ter.SampleHeight(t.position) - old[t]; if (Mathf.Abs(d) > .02f) { t.position += Vector3.up * d; moved++; } var p = new Vector2(t.position.x, t.position.z); bool way = (t.name.StartsWith("Tree") || t.name.StartsWith("Rock")) && (Out.Road(p) < 4 || Beyond(OutExits, p) < 4 && Out.Open(p) > 0 || Crop(p, 2) || Near(p, 336, 147, 19) || Near(p, 338, 58, 8) || Near(p, 224, 59, 8) || Near(p, 303, 88, 5)); if (way && t.gameObject.activeSelf) { t.gameObject.SetActive(false); gone++; } }
        // ground colours: grass, a paved high road, dirt lanes, furrows and bare rock on the banks
        TerrainLayer Lay(string k, Texture2D t, float tile) { var to = "Assets/RPG/World/Town" + k + ".terrainlayer"; var c = AssetDatabase.LoadAssetAtPath<TerrainLayer>(to); if (!c) { c = new TerrainLayer(); AssetDatabase.CreateAsset(c, to); } c.diffuseTexture = t; c.tileSize = Vector2.one * Wide(t, tile); c.smoothness = Sheer(t) ? 1 : 0; c.metallic = Laid(t) ? 1 : 0; EditorUtility.SetDirty(c); return c; }
        ter.materialTemplate = LandMat("Assets/RPG/World/TownTerrain.mat", 1.05f); var first4 = src.terrainLayers; var (grass, _, stone, _) = Classify(first4); first4 = first4.ToArray(); first4[stone] = Lay("Flags", AssetDatabase.LoadAssetAtPath<Texture2D>(Vil + "PortPave.png"), 3.2f); var am0 = src.GetAlphamaps(0, 0, A, A); int n0 = first4.Length; td.terrainLayers = first4.Concat(new[] { Lay("Track", DirtT, 5), Lay("Field", FieldT, 5), Lay("Bank", CliffT, 6) }).ToArray(); var am = new float[A, A, n0 + 3];
        for (int j = 0; j < A; j++) for (int i = 0; i < A; i++)
            {
                var p = new Vector2(i * W / (A - 1), j * L / (A - 1)); float k = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1, 5, Away(p) + Noise(p.x, p.y, 3) * 2)); for (int q = 0; q < n0; q++) am[j, i, q] = am0[j, i, q] * (1 - k); if (k <= 0) continue; float hh = made[Mathf.Min(N - 1, j * 2), Mathf.Min(N - 1, i * 2)] * H0;
                float steep = Mathf.InverseLerp(33, 45, td.GetSteepness(i / (A - 1f), j / (A - 1f))), high = 99; for (int q = 1; q < Out.roads[0].Length; q++) high = Mathf.Min(high, Seg(p, Out.roads[0][q - 1], Out.roads[0][q])); if (p.x > EastGate.x) high = Mathf.Abs(p.y - EastGate.y); high = Mathf.InverseLerp(3.2f, 2.2f, high + Noise(p.x, p.y, 3) * 1.6f); float yard = Mathf.InverseLerp(9.5f, 7.5f, (p - new Vector2(334, 150)).magnitude + Noise(p.x, p.y, 4) * 3); high = Mathf.Max(high, yard);
                float lane = Mathf.InverseLerp(2.8f, 1.6f, Mathf.Min(Out.Road(p), Beyond(OutExits, p) + (Out.Open(p) < 0 ? 99 : 0)) + Noise(p.x, p.y, 5) * 2), crop = Crop(p) ? 1 : 0, beach = Mathf.InverseLerp(3.4f, 2.2f, hh); foreach (var c in new[] { new Vector2(338, 58), new Vector2(224, 59), new Vector2(303, 88) }) lane = Mathf.Max(lane, Mathf.InverseLerp(8, 5, (p - c).magnitude + Noise(p.x, p.y, 4) * 5)); lane = Mathf.Max(lane, beach); float left = k;
                void Put(int l, float a) { a = Mathf.Clamp01(a) * left; am[j, i, l] += a; left -= a; } Put(n0 + 2, steep); Put(n0 + 1, crop); Put(stone, high); Put(n0, lane); am[j, i, grass] += left;
            }
        td.SetAlphamaps(0, 0, am); int D = td.detailWidth, layers = td.detailPrototypes.Length; for (int l = 0; l < layers; l++) { var m = td.GetDetailLayer(0, 0, D, D, l); for (int j = 0; j < D; j++) for (int i = 0; i < D; i++) { var p = new Vector2((i + .5f) / D * W, (j + .5f) / D * L); if (Away(p) < 4) continue; int a = Mathf.Min(A - 1, i * A / D), b = Mathf.Min(A - 1, j * A / D); bool ok = am[b, a, grass] > .75f && made[Mathf.Min(N - 1, j * N / D), Mathf.Min(N - 1, i * N / D)] * H0 > 3; m[j, i] = ok && (l == 0 ? Random.value < .22f + Noise(p.x, p.y, 8) * .5f : Noise(p.x + l * 40, p.y, 7) > .16f && Random.value < .18f) ? 1 : 0; } td.SetDetailLayer(0, 0, l, m); }
        EditorUtility.SetDirty(td); Debug.Log($"[RPG] land outside town shaped: {moved} things moved with it, {gone} trees and rocks taken off the roads");
    }
    static Vector2 NearestExit(Vector2 p) => OutExits.OrderBy(e => (e.p - p).sqrMagnitude).First().p;
    static float Y0(float[,] h, Vector2 p, float W, float L, int N) => h[Mathf.Clamp(Mathf.RoundToInt(p.y / L * (N - 1)), 0, N - 1), Mathf.Clamp(Mathf.RoundToInt(p.x / W * (N - 1)), 0, N - 1)];
    static float[,] Blur(float[,] a, int r, int times)
    {
        int n = a.GetLength(0); var s = (float[,])a.Clone(); var t = new float[n, n]; for (int q = 0; q < times * 2; q++) { for (int j = 0; j < n; j++) { float sum = 0; for (int i = -r; i <= r; i++) sum += s[j, Mathf.Clamp(i, 0, n - 1)]; for (int i = 0; i < n; i++) { t[i, j] = sum / (2 * r + 1); sum += s[j, Mathf.Min(n - 1, i + r + 1)] - s[j, Mathf.Max(0, i - r)]; } } (s, t) = (t, s); }   // each pass turns the picture over, so two passes blur both ways
        return s;
    }

    /// The hamlet of Westfield and the old places around it. Runs before the walkable area is baked.
    static void Country()
    {
        scenery = new GameObject("Scenery").transform; scenery.SetParent(root); Land(); Random.InitState(2024); Kitted(Vale); houses.Clear(); sills.Clear(); vents.Clear(); doors.Clear(); boards.Clear(); settled = null; var k = new Dresser(); var st = Vale; Out.noTree = p => Away(p) < 5 || Crop(p, 3) || Near(p, 336, 148, 23) || Near(p, 338, 58, 11) || Near(p, 224, 59, 11) || Near(p, 303, 88, 9) || Beyond(OutExits, p) < 5.5f && Out.Open(p) > -4; Physics.SyncTransforms();
        // two rows of houses north of the high road, a mill, an open yard with a well
        Row(st, 321.5f, 349, 143.6f, 2, new Vector2(334.5f, 338)); Row(st, 325, 347, 134.2f, 2); innDoor = boards.Where(d => d.z > 142).OrderBy(d => Mathf.Abs(d.x - 333)).First(); Mill(st, Tower(st, 330, 105, 3, Y(330, 105) + .1f)); Boxes(k, 0, false); foreach (var v in vents.OrderBy(_ => Random.value).Take(5)) Smoke(v); Prop("Well2", 331, 155.5f);
        foreach (var (a, x, z, turn) in new[] { ("Lamp1", 322f, 147.5f, 0f), ("Lamp1", 334, 147, 0), ("Lamp1", 347, 147, 0), ("Lamp1", 327, 158, 0), ("Bench", 336, 157, 0), ("Cart_cargo", 344, 156.5f, 70), ("Trunk_Lumber", 324, 146, 80), ("Barrel1", 340.5f, 145, 0), ("Barrel2", 341.3f, 145.3f, 0), ("Cargo_group1", 349, 145.6f, 0), ("Crate2", 328, 145.2f, 20), ("Signboard1", 320.6f, 149.5f, 180), ("Lamp1", 315, 131, 0), ("Lamp1", 320, 98, 0), ("Lamp1", 325, 74, 0), ("Lamp1", 316, 42, 0), ("Lamp1", 313, 184, 0), ("Lamp1", 302, 151, 0), ("Trough", 345, 162, 90), ("Bench", 300, 91, 0), ("Bench", 304, 234, 0), ("Boat1", 296, 250, 40), ("Fishnet1", 304, 243, 10), ("Barrel1", 311, 243, 0), ("Trunk_Lumber", 313, 232, 30) }) Prop(a, x, z, turn);
        Stall(V3(326, 153), Bit.Pumpkin, Bit.Cabbage, true); Stall(V3(341.5f, 153.5f), Bit.Apple, Bit.Lemon, false); foreach (var (x, z) in new[] { (337f, 162f), (320f, 158f) }) Washing(k, V3(x, z), V3(x + 4, z));
        foreach (var f in Crops)
        {   // furrows of barley and cabbages inside a rail fence with a gap on the road side
            for (float x = f.xMin; x < f.xMax - .5f; x += 1.2f) foreach (float z in new[] { f.yMin, f.yMax }) if (Mathf.Abs(x - f.center.x) > 1.6f) { Rail(k, new Vector2(x, z), new Vector2(x + 1.2f, z)); Block(V3(x + .6f, z), new Vector3(1.2f, 1, .2f)); } for (float z = f.yMin; z < f.yMax - .5f; z += 1.2f) foreach (float x in new[] { f.xMin, f.xMax }) if (Mathf.Abs(z - f.center.y) > 1.6f) { Rail(k, new Vector2(x, z), new Vector2(x, z + 1.2f)); Block(V3(x, z + .6f), new Vector3(.2f, 1, 1.2f)); }
            int row = 0; for (float z = f.yMin + 1.4f; z < f.yMax - 1; z += 1.5f, row++) for (float x = f.xMin + 1; x < f.xMax - .8f; x += .62f) { if (Random.value < .12f) continue; var at = V3(x, z); if (row % 3 == 2) k.Puff(Bit.Cabbage, at + Vector3.up * .17f, Vector3.forward, .24f); else if (row % 3 == 1) k.Puff(Bit.Pumpkin, at + Vector3.up * .17f, Vector3.forward, .22f); else for (int q = 0; q < 2; q++) { float hh = Random.Range(.4f, .58f); k.Quad(Bit.Reed, at + new Vector3(q * .24f, hh, Random.Range(-.15f, .15f)), Vector3.right * .2f, new Vector3(Random.Range(-.06f, .06f), hh, 0), Vector3.forward + Vector3.up, true); } }
        }
        // standing stones on the hill
        for (int i = 0; i < 9; i++) { float a = i * Mathf.PI * 2 / 9 + .35f; var c = V3(303 + Mathf.Cos(a) * 6, 88 + Mathf.Sin(a) * 5); float hh = Random.Range(1.6f, 2.9f); k.Box(Bit.Stone, Bit.Stone, c + Vector3.down * .3f, .85f, hh, .55f, Quaternion.Euler(0, Random.Range(-20f, 20f), 0) * Vector3.forward); Fern(k, c + Vector3.forward * .5f, Bit.LeafA, .35f); Block(c, new Vector3(.95f, 2.2f, .7f)); }
        // the ruined watchtower, the old chapel and its graves
        var wt = Tower(Vale, 342, 53, 2, Y(342, 53) + .1f); foreach (var (n, x, z, turn, sink) in new[] { ("Wallbig1_el1", 333f, 51f, 90f, .3f), ("Wallbig1_el3", 330, 57, 0, .8f), ("Brazier", 336, 55, 0, 0), ("Brazier", 345, 60, 0, 0), ("Garbage3", 333, 60, 0, 0), ("Cart", 341, 63, 40, 0), ("Arch", 224, 52, 0, 0), ("Wallbig1_el2", 217, 54, 90, .5f), ("Wallbig1_el4", 231, 54, 90, .9f), ("Brazier", 220, 57, 0, 0), ("Garbage1", 229, 58, 0, 0), ("Lamp1", 240, 57, 0, 0) }) Prop(n, x, z, turn, 1, sink);
        for (int i = 0; i < 10; i++) { var c = V3(215.5f + i % 5 * 1.9f + (i % 5 > 1 ? 7 : 0), 62.5f + i / 5 * 2.4f); k.Box(Bit.Stone, Bit.Stone, c + Vector3.down * .1f, .6f, Random.Range(.8f, 1.1f), .22f, Quaternion.Euler(0, Random.Range(-12f, 12f), 0) * Vector3.forward); if (i % 2 == 0) k.Bush(c + new Vector3(0, .18f, .4f), new Vector3(.3f, .18f, .2f), Greens, Beds[i % Beds.Length], .6f, .11f); Block(c, new Vector3(.7f, .9f, .4f)); }
        ChapelRuin(k); k.Finish("Country life"); planted.Clear(); foreach (var t in Object.FindObjectsOfType<Transform>()) if (t.name.StartsWith("Tree") || t.name.StartsWith("Rock")) planted.Add(new Vector2(t.position.x, t.position.z));
        Out.trees = planted.Count + 260; Plant(Out, new[] { "Tree1", "Tree2", "Tree3" }, new[] { "Rock2", "Rock3", "Rock4", "Rock5", "Rock6" }, .8f, 1.3f); Outposts(Out); Homesteads(Out, Vale, 3, new[] { new Vector3(336, 148, 26), new Vector3(338, 58, 12), new Vector3(224, 59, 12), new Vector3(303, 88, 10), new Vector3(313, 20, 12), new Vector3(342, 104, 14) });
        Arch(Vale, EastGate, Vector2.right, "The Whisperwood", Green, p => Away(p) > 0 ? Out.Open(p) : -9); Arch(Vale, NorthGate, Vector2.down, "Greenhollow", GoldM, p => Away(p) > 0 ? Out.Open(p) : -9);
        var keep = new[] { new Vector3(336, 150, 25), new Vector3(338, 58, 11), new Vector3(224, 59, 11), new Vector3(303, 88, 9), new Vector3(342, 104, 14), new Vector3(338, 170, 14), new Vector3(354, 151, 9), new Vector3(313, 20, 9), new Vector3(308, 238, 6) }; grounds = Out; grounds = Out; Wayside(Out, keep); Pieces(Out, 34, keep.Concat(life).ToArray(), "hay", "fruit", "log", "rocks", "berries", "stones", "hive", "camp", "toadstools", "fruit"); Wedges(); Cover(Out, 520);
    }
    /// The square: the great lantern, more stalls and long banners.
    /// True if a banner fits flat on the house as it is drawn: no window, shutter, beam end or roof in the way. The shapes the camera and feet use are too simple to tell.
    static bool Smooth(RaycastHit w, out float front)
    {
        front = 0; var made = Veil.Root(w.collider.transform).GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled && r.bounds.SqrDistance(w.point) < 9).Select(r => r.GetComponent<MeshFilter>()).Where(m => m && m.sharedMesh).Select(m => { var g = new GameObject("tmp"); g.transform.SetPositionAndRotation(m.transform.position, m.transform.rotation); g.transform.localScale = m.transform.lossyScale; var c = g.AddComponent<MeshCollider>(); c.sharedMesh = m.sharedMesh; return c; }).ToList();
        Physics.SyncTransforms(); float near = 99, far = -99; bool ok = made.Count > 0; for (int q = 0; q < 35 && ok; q++) { var ray = new Ray(w.point + new Vector3(-.5f + q % 5 * .25f, .1f - q / 5 * .35f, 1.5f), Vector3.back); float d = 99; foreach (var c in made) if (c.Raycast(ray, out var h, 2.5f) && h.distance < d) { d = h.distance; ok &= h.normal.z > .9f; } near = Mathf.Min(near, d); far = Mathf.Max(far, d); ok &= far - near < .14f; }
        foreach (var c in made) Object.DestroyImmediate(c.gameObject); front = 1.5f - near; return ok;
    }
    static void Square()
    {
        foreach (var t in Object.FindObjectsOfType<Transform>().Where(t => (t.name == "Scaffold2_TD" || t.name.StartsWith("Garbage")) && (t.position - new Vector3(212, t.position.y, 164)).magnitude < 9).ToList()) t.gameObject.SetActive(false);
        var at = new Vector3(211, 0, 161.5f); at.y = Y(at.x, at.z); var g = new GameObject("Great lantern"); g.transform.SetParent(scenery); g.transform.position = at; var b = new Build(g.transform);
        for (int i = 0; i < 4; i++) { float a = i * 45; b.Box(Stone, 0, -.2f, 0, 4.1f, .5f, 1.7f, false, a); b.Box(Slab, 0, .3f, 0, 3.2f, .3f, 1.33f, false, a); b.Box(Stone, 0, .6f, 0, 1.75f, 1.5f, .73f, false, a); b.Box(Slab, 0, 2.1f, 0, 2.2f, .22f, .92f, false, a); }
        b.Box(Iron, 0, 2.3f, 0, 1.5f, .16f, 1.5f); b.Box(Ember, 0, 2.46f, 0, .95f, 1.7f, .95f, false, 0, true); foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) b.Box(Iron, i * .62f, 2.4f, j * .62f, .14f, 1.95f, .14f); foreach (int i in new[] { -1, 1 }) { b.Box(Iron, i * .62f, 3.25f, 0, .06f, .08f, 1.2f); b.Box(Iron, 0, 3.25f, i * .62f, 1.2f, .08f, .06f); }
        for (int i = 0; i < 4; i++) b.Box(i == 3 ? GoldM : Iron, 0, 4.35f + i * .2f, 0, 1.75f - i * .42f, .22f, 1.75f - i * .42f); b.Box(GoldM, 0, 5.1f, 0, .12f, .5f, .12f); b.Finish("Great lantern"); var c = g.AddComponent<BoxCollider>(); c.center = Vector3.up * 2; c.size = new Vector3(3.6f, 4.4f, 3.6f);
        var l = new GameObject("Great light").AddComponent<Light>(); l.transform.SetParent(g.transform, false); l.transform.localPosition = new Vector3(0, 3.4f, .9f); l.type = LightType.Point; l.color = C(1, .72f, .36f); l.range = 17; l.intensity = 2.2f; l.lightmapBakeType = LightmapBakeType.Realtime; l.gameObject.AddComponent<Flicker>(); Halo(l, 5, .8f); Particles("Lantern moths", root, at + Vector3.up * 3.6f, new Color(1, .82f, .4f, .9f), 3, 5, .16f, .5f, new Vector3(2.6f, 1.8f, 2.6f), .06f, 24, 1.3f);
        var k = new Dresser(); for (int i = 0; i < 8; i++) { var d = Quaternion.Euler(0, i * 45 + 22, 0) * Vector3.forward; k.Bush(at + d * 2.1f + Vector3.up * .3f, new Vector3(.62f, .28f, .5f), Greens, Beds[i % Beds.Length], .65f, .13f); }
k.Finish("Square flowers"); Banners();
    }
    /// Banners on tall walls that face the camera.
    static void Banners()
    {
        var k = new Dresser();
        int flags = 0; var hung = new List<Vector3>(); for (int i = 0; i < 14000 && flags < 26; i++)
        {
            var from = new Vector3(Random.Range(160f, 285), Random.Range(8f, 10.5f), Random.Range(88f, 206)); if (!Physics.Raycast(from, Vector3.back, out var w, 9, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) || !House(w.collider) || w.normal.z < .93f || hung.Any(q => (q - w.point).magnitude < 9)) continue; if (!Smooth(w, out float front)) continue;
            hung.Add(w.point); flags++; k.Hang("Banner", false, w.collider.transform); var c0 = w.point + Vector3.forward * (front + .05f); var col = Bit.Ban0 + flags % 3; k.Quad(Bit.Wood, c0 + Vector3.up * .04f, Vector3.right * .56f, Vector3.up * .05f, Vector3.forward, true); k.Quad(col, c0 + Vector3.down * .5f, Vector3.right * .48f, Vector3.up * .5f, Vector3.forward, true); k.Quad(col + 3, c0 + Vector3.down * 1.48f, Vector3.right * .48f, Vector3.up * .49f, Vector3.forward, true); k.Loose();
        }
        k.Finish("Banners"); Debug.Log($"[RPG] square: {flags} banners {string.Join(" ", hung.Select(h => $"{h.x:0},{h.y:0.0},{h.z:0}"))}");
    }
    static void CountryFolk()
    {
        void P(string id, float x, float z, float w) => Person(id, V3(x, z), w); P("tilda", 330, 151.5f, 1.5f); P("ivo", 214.5f, 164.5f, 1); P("pedlar", 341.5f, 151.5f, 0); P("ef1", 346, 151, 3); P("ef2", 319, 150, 2); P("ef3", 336, 156, 0); P("efkid1", 333, 153, 7); P("efkid2", 328, 156, 7); P("efhand", 338, 170, 4); P("rambler", 303, 92, 2); P("angler", 306, 240, 0); var g = new GameObject("Place Westfield"); g.transform.SetParent(root); g.transform.position = V3(336, 152); var pl = g.AddComponent<Place>(); pl.title = "Westfield"; pl.track = "farm"; pl.size = new Vector3(40, 40, 52);
        Entrance("Halfway House", innDoor, "HalfDoor", "Enter the Halfway House", "stew"); Beast("dog", "dog_tan", V3(334, 154), 9); Beast("cat", "cat_brown", V3(323, 148), 5); for (int i = 0; i < 5; i++) Beast("chicken", "chicken", V3(343 + i % 3, 158 + i), 5); Beast("cow", "cow", V3(322, 172), 5); Beast("pig", "pig", V3(320, 166), 4); foreach (var (x, z) in new[] { (310f, 212f), (316f, 204f), (318f, 210f) }) Beast("sheep", "sheep", V3(x, z), 6);
        int n = 0; foreach (var (x, z) in new[] { (303f, 88f), (337f, 60f), (224f, 57f), (307f, 245f) }) { var l = Loot("moth" + ++n, "moth", 1, 0, V3(x, z), "Flowers1C", .4f, "Cup the Lantern Moth in your hands"); l.needsQuest = "e3"; Glow(l.transform, C(1, .78f, .35f), 5, 3.5f); }
        Loot("out1", "hipotion", 1, 0, V3(345, 56)); Loot("out2", null, 0, 140, V3(229, 63)); Loot("out3", "ether", 1, 0, V3(268, 62)); Loot("out4", "tonic", 1, 0, V3(300, 85)); Loot("out5", "charm1", 1, 0, V3(312, 247)); Loot("out6", "revive", 1, 0, V3(350, 108)); Boss("e2", "boss_rusk", "Sir Rusk", "knight", new[] { "rusk" }, V3(338, 59), "HALT. Toll is ten gold. Also your boots. Also your sword.", "...No? Then Sir Rusk takes it off the bodies. That's extra.");
        Note(V3(320.6f, 151) + Vector3.up * .5f, "Read the sign", "Westfield", "West: the Whisperwood. North: Greenhollow. East: Port Halewick, mind the gulls. South: quiet."); Note(V3(303, 93) + Vector3.up * .5f, "Look at the stones", "The Nine Watchers", "Nine stones, or ten, depending on who counts. Someone has left fresh flowers.", "Scratched low on the tallest: \"Maren and Isolde were here. We were not scared.\""); Note(V3(224, 55) + Vector3.up * .5f, "Read the worn plaque", "The Old Chapel", "\"For those the sea kept, and those the hill kept.\"", "The newest name has been cut deeper than the others, as if by someone who came back to do it again.");
        Encounters("Hills", new Vector3(318, 0, 82), new Vector3(84, 60, 92), 0); Encounters("Ridge", new Vector3(246, 0, 62), new Vector3(54, 60, 34), 0); Encounters("South wood", new Vector3(314, 0, 206), new Vector3(46, 60, 44), 0); Fireflies(new Vector3(318, 13, 110), new Vector3(80, 6, 190), 140);
    }
}
