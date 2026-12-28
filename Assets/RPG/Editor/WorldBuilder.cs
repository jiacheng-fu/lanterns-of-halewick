using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.AI; using UnityEngine.Rendering.PostProcessing; using UnityEngine.SceneManagement;

/// Menu: RPG > Rebuild. Regenerates lighting, people and paths. Hand-placed scenery is left alone in town.
public static partial class WorldBuilder
{
    const string Town = "Assets/Scenes/game.unity", Wood = "Assets/Scenes/Whisperwood.unity", Menu = "Assets/Scenes/MainMenu.unity", Pack = "Assets/Top-Down city/Prefabs/";
    static Transform root; static Vector3 anchor; static readonly List<Vector3> used = new List<Vector3>(); static Material spriteMat; static Zone zone;

    /// The steps of the small bridges and wooden stairs rise at 45 degrees, so the town allows a little more than that.
    /// The feet of the canal bridges just clear the water. Nobody should end up standing on them.
    static readonly Bounds[] UnderBridges = { new Bounds(new Vector3(182, -.5f, 170), new Vector3(13, 5, 7.5f)), new Bounds(new Vector3(182, -.5f, 148.7f), new Vector3(13, 5, 7.5f)) };
    public static NavMeshData BakeTown(GameObject plane)
    {
        // one barrel and one fence panel shut the crane dock off from the street
        foreach (var g in Object.FindObjectsOfType<Transform>().Where(g => g.name == "Barrel1" && (g.position - new Vector3(246.9f, 4.1f, 133.7f)).magnitude < 1.5f || g.name == "Fence1" && (g.position - new Vector3(248.7f, 4.2f, 135.8f)).magnitude < 1.6f).ToList()) { Debug.Log("[RPG] cleared " + g.name + g.position); g.gameObject.SetActive(false); }
        NavMeshData Bake() => NavBake.Bake("Assets/RPG/Nav/Town.asset", new Bounds(new Vector3(243, 14, 168), new Vector3(242, 50, 314)), 1.05f, new[] { plane }, Shut, 47, UnderBridges); var d = Bake(); var inst = NavMesh.AddNavMeshData(d); int n = 0;
        // the top step of each dock ends at a hole in the quay's collision: lay a hidden plank across to the nearest walkable ground
        var town = new Vector3(204, 4.2f, 165); NavMesh.SamplePosition(town, out var t, 5, NavMesh.AllAreas); int mask = ~(1 << 2 | 1 << 4);
        bool Clear(Vector3 a, Vector3 b) { for (float e = 0; e <= 1; e += .1f) { var m = Vector3.Lerp(a, b, e); if (Physics.CheckCapsule(m + Vector3.up * .75f, m + Vector3.up * 1.5f, .25f, mask, QueryTriggerInteraction.Ignore)) return false; } return true; }
        void Join(string what, IEnumerable<Vector3> tops)
        {
            var from = new List<Vector3>(); foreach (var p in tops) if (NavMesh.SamplePosition(p, out var a, 1.4f, NavMesh.AllAreas)) { if (Zone.Reachable(t.position, a.position)) return; from.Add(a.position); }
            for (float r = .5f; r < 6; r += .25f) foreach (var a in from) for (int k = 0; k < 32; k++)
                {
                    var q = a + Quaternion.Euler(0, k * 11.25f, 0) * Vector3.forward * r; if (!NavMesh.SamplePosition(q, out var b, 1.1f, NavMesh.AllAreas) || new Vector2(b.position.x - q.x, b.position.z - q.z).magnitude > .4f || !Clear(a, b.position) || !Zone.Reachable(t.position, b.position)) continue;
                    var way = (b.position - a).normalized * .5f; Ramp(a - way * .2f, b.position + way, 1.5f); n++; Debug.Log($"[RPG] plank for the {what}: {a} to {b.position}"); return;
                }
            var near = from.SelectMany(a => Enumerable.Range(0, 32 * 24).Select(i => (a, q: a + Quaternion.Euler(0, i % 32 * 11.25f, 0) * Vector3.forward * (.5f + i / 32 * .25f)))).Where(p => NavMesh.SamplePosition(p.q, out var h, 1.1f, NavMesh.AllAreas) && Zone.Reachable(t.position, h.position)).OrderBy(p => (p.a - p.q).sqrMagnitude).FirstOrDefault();
            Debug.Log($"[RPG] FAIL no way onto the {what}, {from.Count} starts, nearest {near.a} to {near.q}: " + string.Join(" | ", Physics.OverlapCapsule(near.a + Vector3.up, near.q + Vector3.up, .3f, mask, QueryTriggerInteraction.Ignore).Select(c => (c.transform.parent ? c.transform.parent.name + "/" : "") + c.name + c.bounds.center)));
        }
        foreach (var (what, x, y, z) in new[] { ("canal dock", 186.5f, 4.2f, 176.3f), ("south dock", 221.5f, 4.3f, 200.4f), ("crane dock", 243.6f, 4.1f, 134.2f), ("market dock", 257.5f, 4.1f, 175.7f), ("stone dock", 258.5f, 4.1f, 198), ("bridge pier", 247.1f, 4.2f, 160.4f), ("fish pier", 245.6f, 4.2f, 188.4f) }) Join(what, new[] { new Vector3(x, y, z) });
        inst.Remove(); if (n > 0) d = Bake(); inst = NavMesh.AddNavMeshData(d); int low = 0; foreach (var b in UnderBridges) for (float x = b.min.x; x < b.max.x; x += .5f) for (float z = b.min.z; z < b.max.z; z += .5f) if (NavMesh.SamplePosition(new Vector3(x, 1, z), out var h, .9f, NavMesh.AllAreas) && h.position.y < 2 && (h.position - new Vector3(x, h.position.y, z)).magnitude < .3f) low++; Debug.Log($"[RPG] standing room under the bridges: {low}"); inst.Remove(); return d;
    }

    [MenuItem("RPG/Rebuild town (relight, repopulate, repath)")] public static void BuildTown()
    {
        Settings(); var sc = EditorSceneManager.OpenScene(Town);
        // Old dating-sim and prototype objects.
        string[] dead = { "Dialogue", "Hearts", "Canvas", "EventSystem", "endTrigger", "goofyNPC", "waterGate", "Edge (1)", "Player", "Camera", "2dFollowCamera", "Footsteps", "OldManAudioSource", "backgroundMusic", "backgroundAmbience", "oldNPC", "RPG", "Button Holder", "Water" };
        foreach (var g in sc.GetRootGameObjects().Where(g => dead.Any(d => g.name.StartsWith(d))).ToList()) Object.DestroyImmediate(g);
        Begin("Port Halewick", "game", new Vector3(191.5f, 2.2f, 197)); var sun = Object.FindObjectsOfType<Light>().First(l => l.type == LightType.Directional); Atmosphere(sun, false);
        Ramp(new Vector3(194.9f, 4.18f, 188.8f), new Vector3(197.6f, 3.93f, 188.8f), 1.5f);
        var plane = GameObject.Find("Plane"); NavMesh.RemoveAllNavMeshData(); Settled(Out); Country(); PortTown(); Square(); Quarterdeck(); Fringe(Out, Harbourtown);
        zone.navMesh = BakeTown(plane); NavMesh.AddNavMeshData(zone.navMesh); Anchor(new Vector3(204, 4.2f, 165));
        Player(new Vector3(191.5f, 2.2f, 197)); zone.defaultSpawn = Spot("StartSpawn", new Vector3(191.5f, 2.2f, 197)); Spot("InnSpawn", named["inn"] + Vector3.forward * 2); Spot("GateSpawn", V3(345, 151));

        Person("edric", new Vector3(193, 4.2f, 194), 0); Person("pirate", new Vector3(222, 2.2f, 201.5f), 0); Person("t11", new Vector3(200.5f, 4.2f, 190), 3); foreach (var q in Harbourtown.folk) if (q.id[0] != '@') Person(q.id, V3(q.x, q.z), q.r);
        Loot("town1", "potion", 2, 0, Mark("town1")); Loot("town2", "ether", 1, 0, Mark("town2")); Loot("town3", null, 0, 120, Mark("town3")); Loot("town4", "revive", 1, 0, Mark("town4")); Loot("town5", "hipotion", 1, 0, Mark("town5")); Loot("town6", "sword2", 1, 0, Mark("town6"));
        var net = Loot("net", "net", 1, 0, Mark("net"), "Fishnet2", .35f, "Pick up the fishing net"); net.needsQuest = "s5";
        Exit("ToForest", EastGate, Vector2.right, "Whisperwood", "TownSpawn"); CountryFolk(); OutpostFolk("Outskirts");
        Entrance("Inn", named["inn"] + Vector3.back * 1.5f, "InnBed", "Enter the Drowsy Gull", "bread"); Entrance("Smith", named["smith"] + new Vector3(-.9f, 0, -1.8f), "SmithDoor", "Enter Greta's Forge", "sword2"); Entrance("Armour", named["armour"], "ArmourDoor", "Enter Osric's Armoury", "armor2"); Entrance("Chapel", named["church"], "ChapelDoor", "Enter the chapel", "bell");
        Entrance("Guild", named["guild"] + Vector3.back * 1.1f, "GuildDoor", "Enter the Hunters' Guild", "t_beasts"); Entrance("Bram", named["bram"], "BramDoor", "Enter Bram's cottage", "fish"); Entrance("Kids", named["kids"], "KidsDoor", "Enter Pip and Nell's house", "key");
        Exit("ToFarm", NorthGate, Vector2.down, "Greenhollow", "TownRoad"); Spot("FarmSpawn", V3(313, 30)); var boat = new GameObject("Wren's boat"); boat.transform.SetParent(root); boat.transform.position = Snap(new Vector3(224.2f, 2.2f, 205), "boat", .3f, 0); var sail = boat.AddComponent<Door>(); sail.scene = "Saltcove"; sail.spawn = "Pier"; sail.label = "Sail to Saltcove"; sail.needs = "m2"; sail.locked = "Captain Wren's boat won't sail until the forest road is open again."; Spot("BoatSpawn", new Vector3(222, 2.2f, 204)); Ferry(new Vector3(227.6f, 1.2f, 205)); settled = null; Glow(boat.transform, new Color(.5f, .8f, 1), 5, 2);
        void B(string k, string s, string at, float w) => Beast(k, s, Mark(at), w); B("cat", "cat_black", "cat1", 7); B("cat", "cat_white", "cat2", 6); B("cat", "cat_brown", "cat3", 4); B("dog", "dog_brown", "dog1", 10); B("dog", "dog_white", "dog2", 9); B("chicken", "chicken", "hen1", 4); B("chicken", "chicken", "hen2", 4); B("chicken", "chicken", "hen3", 4);
        if (plane) plane.GetComponent<Renderer>().sharedMaterial = WaterMat("TownWater", new Color(.2f, .6f, .6f, .7f), new Color(.04f, .27f, .38f, .95f), 3.5f, .35f); Isle(); Lamps(); Dress(new Vector3(204, 4.2f, 165), new Vector4(160, 90, 300, 205), 230, true, 34); Dress(V3(336, 151), new Vector4(298, 24, 358, 240), 130, false, 0); Dress(V3(336, 151), new Vector4(210, 48, 298, 74), 30, false, 0); Dress(IsleLand, new Vector4(160, 274, 206, 314), 22, true, 0); if (NavMesh.SamplePosition(new Vector3(308, 1.4f, 262), out var far, 6, NavMesh.AllAreas)) { Dress(far.position, new Vector4(272, 206, 322, 312), 44, false, 0); Debug.Log("[RPG] far shore joined to town: " + Zone.Reachable(far.position, new Vector3(204, 4.2f, 165))); } End(sc);
    }

    // ---------------------------------------------------------------- forest
    static readonly Vector2[] Road = { new Vector2(55, 268), new Vector2(84, 268), new Vector2(114, 253), new Vector2(148, 232), new Vector2(140, 205), new Vector2(96, 190), new Vector2(72, 158), new Vector2(112, 134), new Vector2(132, 104), new Vector2(116, 74), new Vector2(120, 38) };
    static readonly Vector2[] Side = { new Vector2(112, 134), new Vector2(156, 140), new Vector2(188, 128) }, FenRoad = { new Vector2(148, 232), new Vector2(156, 252), new Vector2(150, 268), new Vector2(150, 286) }, TangleRoad = { new Vector2(119, 72), new Vector2(150, 70), new Vector2(163, 44), new Vector2(160, 14) };
    static Vector3[] clearAll; static Vector3[] Clear => clearAll ??= Clear0.Concat(Yards("Whisperwood")).ToArray(); static Vector2[][] waysAll; static Vector2[][] Ways => waysAll ??= new[] { Road, Side, FenRoad, TangleRoad }.Concat(Lanes("Whisperwood")).ToArray();
    static readonly Vector3[] Clear0 = { new Vector3(74, 268, 12), new Vector3(148, 230, 12), new Vector3(70, 158, 19), new Vector3(190, 128, 16), new Vector3(120, 38, 25), new Vector3(112, 134, 10), new Vector3(150, 272, 11) };   // x, z, radius
    static float Seg(Vector2 p, Vector2 a, Vector2 b) { var d = b - a; return (p - (a + d * Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude))).magnitude; }
    static float RoadDist(Vector2 p) { float m = 999; foreach (var w in Ways) for (int i = 1; i < w.Length; i++) m = Mathf.Min(m, Seg(p, w[i - 1], w[i])); return m; }
    static float Open(Vector2 p) { float m = RoadDist(p) - 9; foreach (var c in Clear) m = Mathf.Min(m, (p - new Vector2(c.x, c.y)).magnitude - c.z); return m; }  // negative inside playable space
    /// The high road from Port Halewick leaves the port going west, so it comes in here on the east side.
    static readonly Vector2 WoodGate = new Vector2(58, 268), FenGate = new Vector2(150, 284), TangleGate = new Vector2(160, 15); static readonly List<(Vector2 p, Vector2 d)> WoodExits = new List<(Vector2, Vector2)> { (WoodGate, Vector2.left), (FenGate, Vector2.up), (TangleGate, Vector2.down) };
    static float Noise(float x, float z, float s) => Mathf.PerlinNoise(x / s + 31.7f, z / s + 12.3f) - .5f;
    /// The pool drains south to the Fenmere.
    static readonly Vector2[] Brook = { new Vector2(172, 210), new Vector2(178, 234), new Vector2(188, 252), new Vector2(193, 276), new Vector2(201, 304) };
    static float Height(float x, float z)
    {
        var p = new Vector2(x, z); float o = Open(p) + Noise(x, z, 14) * 7; float h = 6 + Noise(x, z, 38) * 2.2f + Noise(x, z, 9) * .25f + Mathf.SmoothStep(0, 1, Mathf.InverseLerp(3, 26, o)) * (11 + Noise(x, z, 22) * 9); h = Pads("Whisperwood", x, z, h, (a, b) => 6 + Noise(a, b, 38) * 2.2f);
        float pond = (p - new Vector2(172, 210)).magnitude + Noise(x, z, 10) * 6; float notch = Notch(WoodExits, p); if (notch < 1) h = Mathf.Lerp(6 + (p.x < 100 ? Noise(WoodGate.x, z, 38) : Noise(x, p.y < 60 ? TangleGate.y : FenGate.y, 38)) * 2.2f, h, notch); h += Bank(Open(p), 3.6f) * notch; h = Mathf.Lerp(h, 1.5f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(24, 12, pond))); float brook = 99; for (int i = 1; i < Brook.Length; i++) brook = Mathf.Min(brook, Seg(p + new Vector2(Noise(x, z, 12), Noise(x + 40, z, 12)) * 7, Brook[i - 1], Brook[i])); h = Mathf.Min(h, Mathf.Lerp(2.2f, 5.2f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(2, 6, brook))) + Mathf.Max(0, brook - 6) * .75f); return Mathf.Clamp(h, 0, 39);
    }

    [MenuItem("RPG/Rebuild Whisperwood")] public static void BuildWood()
    {
        Settings(); Random.InitState(4211); var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); const int W = 240, L = 300, H = 40, N = 513, A = 512; Directory.CreateDirectory("Assets/RPG/World");
        string path = "Assets/RPG/World/Whisperwood.asset"; AssetDatabase.DeleteAsset(path); var td = new TerrainData { heightmapResolution = N }; td.size = new Vector3(W, H, L); td.alphamapResolution = A; td.SetDetailResolution(512, 32); td.SetDetailScatterMode(DetailScatterMode.InstanceCountMode); AssetDatabase.CreateAsset(td, path);
        var hs = new float[N, N]; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) hs[j, i] = Height(i * W / (N - 1f), j * L / (N - 1f)) / H; td.SetHeights(0, 0, hs);
        TerrainLayer Lay(string k, float tile) { var src = AssetDatabase.LoadAssetAtPath<TerrainLayer>("Assets/_TerrainAutoUpgrade/" + k + ".terrainlayer"); var to = "Assets/RPG/World/" + k.Substring(6, 7) + ".terrainlayer"; AssetDatabase.DeleteAsset(to); var c = new TerrainLayer { diffuseTexture = src.diffuseTexture, normalMapTexture = src.normalMapTexture, tileSize = Vector2.one * tile, smoothness = 0, metallic = 0, diffuseRemapMax = k.Contains("Ground3") ? new Vector4(.62f, 1, .8f, 1) : Vector4.one }; AssetDatabase.CreateAsset(c, to); return c; }
        td.terrainLayers = new[] { Lay("layer_Ground1Ground1_nmp2023054508611406", 5), Lay("layer_Ground2Ground2_nmp2023054508611406", 5), Lay("layer_Ground3Ground3_nmp2023054508611406", 5), Lay("layer_Ground5Ground5_nmp793646612c42751", 5), Lay("layer_Ground6Ground6_nmp2023054508611406", 5) }; var orig = td.terrainLayers; { var to = "Assets/RPG/World/WoodBank.terrainlayer"; AssetDatabase.DeleteAsset(to); var c = new TerrainLayer { diffuseTexture = CliffT, tileSize = Vector2.one * 12, smoothness = 1, metallic = 0 }; AssetDatabase.CreateAsset(c, to); td.terrainLayers = orig.Append(c).ToArray(); }
        var (grass, dirt, stone, rock) = Classify(orig); rock = 5; var am = new float[A, A, 6];
        for (int j = 0; j < A; j++) for (int i = 0; i < A; i++)
        {
            float x = i * W / (A - 1f), z = j * L / (A - 1f); var p = new Vector2(x, z); float steep = td.GetSteepness(i / (A - 1f), j / (A - 1f)); float r = Mathf.InverseLerp(3.6f, 1.6f, Mathf.Min(RoadDist(p), p.x < 60 || p.y > 280 || p.y < 20 ? Beyond(WoodExits, p) : 99) + Noise(x, z, 5) * 2.2f), k = Mathf.InverseLerp(30, 44, steep), ru = Mathf.InverseLerp(23, 16, (p - new Vector2(120, 38)).magnitude + Noise(x, z, 6) * 9), camp = Mathf.InverseLerp(15, 9, (p - new Vector2(70, 158)).magnitude + Noise(x, z, 6) * 7);
            float d = Mathf.Max(r, camp) * (1 - ru); am[j, i, stone] += ru * (1 - k); am[j, i, dirt] += d * (1 - k); am[j, i, rock] += k; am[j, i, grass] += (1 - ru) * (1 - d) * (1 - k); float sum = 0; for (int q = 0; q < 6; q++) sum += am[j, i, q]; for (int q = 0; q < 6; q++) am[j, i, q] /= Mathf.Max(sum, 1e-4f);
        }
        td.SetAlphamaps(0, 0, am);
        td.detailPrototypes = Enumerable.Range(1, 3).Select(n => new DetailPrototype { prototypeTexture = AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Top-Down city/Grass/Grass{n}.tif"), renderMode = DetailRenderMode.GrassBillboard, usePrototypeMesh = false, minHeight = .35f, maxHeight = .8f, minWidth = .5f, maxWidth = 1.1f, healthyColor = new Color(.5f, .85f, .45f), dryColor = new Color(.66f, .8f, .4f), noiseSpread = .3f }).ToArray();
        for (int n = 0; n < 3; n++) { var m = new int[512, 512]; for (int j = 0; j < 512; j++) for (int i = 0; i < 512; i++) { float x = i * W / 511f, z = j * L / 511f; if (RoadDist(new Vector2(x, z)) > 2.8f && am[j, i, grass] > .75f && Height(x, z) > 4 && (n == 0 ? Random.value < .55f + Noise(x, z, 8) * .8f : Noise(x + n * 40, z, 7) > .14f && Random.value < .3f)) m[j, i] = 1; } td.SetDetailLayer(0, 0, n, m); }
        var tg = Terrain.CreateTerrainGameObject(td); tg.name = "Terrain"; var ter = tg.GetComponent<Terrain>(); ter.detailObjectDistance = 75; ter.heightmapPixelError = 3; ter.basemapDistance = 400; ter.materialTemplate = LandMat("Assets/RPG/World/WoodTerrain.mat", 3.4f);

        var scenery = new GameObject("Scenery").transform; float Y(float x, float z) => ter.SampleHeight(new Vector3(x, 0, z));
        GameObject Put(string prefab, float x, float z, float yaw, float scale = 1, float sink = 0) { if (prefab.StartsWith("Signboard")) return Signpost(new Vector3(x, Y(x, z), z)); var a = AssetDatabase.LoadAssetAtPath<GameObject>(Pack + prefab + ".prefab"); if (!a) throw new FileNotFoundException(prefab); var g = (GameObject)PrefabUtility.InstantiatePrefab(a, scenery); g.transform.SetPositionAndRotation(new Vector3(x, Y(x, z) - sink, z), Quaternion.Euler(0, yaw, 0) * a.transform.rotation); g.transform.localScale = a.transform.localScale * scale; return g; }
        Water(new Vector3(178, 3.4f, 232), 82, 156, WaterMat("WoodWater", new Color(.25f, .56f, .45f, .7f), new Color(.06f, .22f, .24f, .95f), 2.4f, .3f));
        // trees thicken away from the road and leave the road and clearings open
        var spots = new List<Vector2>();
        for (int i = 0; i < 9000 && spots.Count < 620; i++)
        { var p = new Vector2(Random.Range(6f, W - 6), Random.Range(6f, L - 6)); float o = Open(p); if (o < -2.5f && !(RoadDist(p) > 6 && Random.value < .05f && o > -8) || Height(p.x, p.y) < 4.2f || spots.Any(q => (q - p).sqrMagnitude < (o > 20 ? 34 : 15))) continue; spots.Add(p); Put("Tree" + Random.Range(1, 4), p.x, p.y, Random.Range(0, 360), Random.Range(.8f, 1.35f), .15f); }
        for (int i = 0, n = 0; i < 4000 && n < 120; i++) { var p = new Vector2(Random.Range(8f, W - 8), Random.Range(8f, L - 8)); float o = Open(p); if (o < 0 || o > 14 || spots.Any(q => (q - p).sqrMagnitude < 9)) continue; n++; spots.Add(p); Put("Rock" + new[] { 1, 2, 3, 4, 5, 6 }[Random.Range(0, 6)], p.x, p.y, Random.Range(0, 360), Random.Range(.5f, 1), .4f); }
        // goblin camp
        foreach (var c in new (string, float, float, float)[] { ("Shed6_Fabric", 60, 150, 20), ("Shed6_Fabric", 78, 146, -35), ("Shed4", 58, 166, 80), ("Brazier", 70, 156, 0), ("Cargo_group1", 82, 160, 30), ("Cargo_group2", 64, 171, 0), ("Barrel1", 76, 168, 0), ("Barrel2", 78, 169, 40), ("Cart", 84, 168, 60), ("Trunk_Lumber", 74, 150, 10), ("Garbage2", 66, 160, 0), ("Crate1", 55, 158, 15), ("Fence1", 88, 152, 0), ("Fence2", 60, 142, 0), ("Fence2", 70, 140, 8) }) Put(c.Item1, c.Item2, c.Item3, c.Item4);
        // ruins ring
        for (int i = 0; i < 14; i++) { float a = i * Mathf.PI * 2 / 14 + .2f; float x = 120 + Mathf.Cos(a) * 21, z = 38 + Mathf.Sin(a) * 21; if (RoadDist(new Vector2(x, z)) < 5 && z > 45) continue; Put(new[] { "Wallbig1_el1", "Wallbig1_el3", "Wallbig1_el2", "Wall1_el3", "Wallbig1_el4" }[i % 5], x, z, -a * Mathf.Rad2Deg + 90, 1, i % 3 * .7f); }
        foreach (var c in new (string, float, float, float)[] { ("Arch", 118, 63, 0), ("Brazier", 110, 30, 0), ("Brazier", 130, 30, 0), ("Brazier", 110, 47, 0), ("Brazier", 130, 47, 0), ("Rock5", 104, 40, 20), ("Rock4", 135, 36, 70), ("Garbage3", 114, 36, 0), ("Garbage1", 126, 42, 0) }) Put(c.Item1, c.Item2, c.Item3, c.Item4);
        foreach (var c in new (string, float, float, float)[] { ("Lamp1", 82, 262, 0), ("Signboard1", 90, 260, 180), ("Bench", 154, 232, 90), ("Lamp1", 143, 226, 0), ("Well2", 154, 226, 0), ("Cart_cargo", 106, 196, 40), ("Trunk_Lumber", 100, 184, 0), ("Lamp1", 118, 132, 0) }) Put(c.Item1, c.Item2, c.Item3, c.Item4);

        Vector3 V(float x, float z) => new Vector3(x, Y(x, z), z);
        Begin("The Whisperwood", "Whisperwood", V(74, 268)); var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.transform.SetParent(root); Atmosphere(sun, true); NavMesh.RemoveAllNavMeshData();
        WorldBuilder.ter = ter; WorldBuilder.scenery = scenery; var wild = new Region { id = "Whisperwood", w = W, l = L, water = 3.4f, roads = Ways, clear = Clear }; withSites.Add(wild); { var yards = Yards("Whisperwood", -1); wild.noTree = p => yards.Any(y => Near(p, y.x, y.y, y.z)); } var turf = orig[grass]; Skirt(wild, turf.diffuseTexture, Color.white, new[] { "Tree1", "Tree2", "Tree3" }); Outposts(wild); Homesteads(wild, Vale, 3, Plan["Whisperwood"].avoid); Arch(Vale, WoodGate, Vector2.left, "Port Halewick", Blue, Open); Arch(Vale, FenGate, Vector2.up, "The Fenmere", Green, Open, true); Arch(Vale, TangleGate, Vector2.down, "The Tanglewood", Green, Open, true); WoodRuin(); Furnish(wild);
        zone.navMesh = NavBake.Bake("Assets/RPG/Nav/Whisperwood.asset", new Bounds(new Vector3(W / 2f, 18, L / 2f), new Vector3(W - 6, 44, L - 6)), 3.65f, null, Edge(wild)); NavMesh.AddNavMeshData(zone.navMesh); Anchor(V(78, 268));
        Player(V(71, 268)); zone.defaultSpawn = Spot("TownSpawn", V(70, 268)); Exit("ToTown", WoodGate, Vector2.left, "game", "GateSpawn"); var fen = Exit("ToFen", FenGate, Vector2.up, "Fenmere", "WoodRoad"); fen.needs = "m3"; fen.locked = "The marsh folk barred their gate when the raids began. They will open it once the warlord is dealt with."; Spot("FenSpawn", V(150, 276)); var tangle = Exit("ToTangle", TangleGate, Vector2.down, "Tanglewood", "SouthRoad"); tangle.needs = "m3"; tangle.locked = "Somebody has roped off the old north road. A board says: NOT UNTIL THE GOBLINS ARE GONE."; Spot("TangleSpawn", V(161, 25)); Put("Signboard1", 154.4f, 272.9f, 0); Note(V(154.4f, 274) + Vector3.up * .5f, "Read the sign", "The Fenmere", "Heronwade, by the causeway. Stay on it. If a light calls you by name, it is lying.");
        OutpostFolk("Whisperwood"); Encounters("Outer wood", new Vector3(162, 0, 230), new Vector3(156, 40, 72), 0); Encounters("Deep wood", new Vector3(120, 0, 135), new Vector3(240, 40, 118), 1); Encounters("Ruins", new Vector3(120, 0, 38), new Vector3(240, 40, 76), 2);
        int hn = 0; foreach (var h in new[] { new Vector2(110, 256), new Vector2(156, 224), new Vector2(134, 200), new Vector2(92, 196), new Vector2(118, 142) }) { var l = Loot("herb" + ++hn, "herb", 1, 0, V(h.x, h.y), "Flowers1C", .55f, "Pick Moonherb"); l.needsQuest = "s2"; Glow(l.transform, new Color(.35f, .6f, 1), 3, 4); }
        Loot("wood1", "hipotion", 2, 0, V(160, 236)); Loot("wood2", "ether", 2, 0, V(60, 160)); Loot("wood3", "staff2", 1, 0, V(76, 172)); Loot("wood4", "charm3", 1, 0, V(196, 134)); Loot("wood5", "revive", 1, 0, V(104, 50)); Loot("wood6", null, 0, 250, V(134, 50));
        Boss("m3", "boss_warlord", "Grukk", "warlord", new[] { "goblin", "warlord", "shaman" }, V(66, 154), "You come to MY camp? With THAT little sword?", "Red Lady pays good gold for Halewick. Grukk earn it now!");
        Boss("s6", "boss_golem", "Mossback Sentinel", "golem", new[] { "golem" }, V(190, 126), "The boulder unfolds. Stone eyes open.");
        Boss("m4", "boss_witch", "Morwen the Red", "witch", new[] { "cultist", "witch", "cultist" }, V(120, 34), "Maren's little errand-runner. You are late.", "The circle is drawn. All it lacks is blood, and I am not particular about whose.");
        Boss("m5", "boss_demon", "Azhural", "demon", new[] { "demon" }, V(120, 34), "SHE GAVE HERSELF GLADLY.", "WHAT WILL YOU GIVE, SMALL FLAME?");
        Person("woodcutter", V(98, 266), 3); Person("scout", V(122, 252), 4); Person("herbalist", V(142, 234), 5); Fireflies(new Vector3(120, 10, 150), new Vector3(130, 5, 250), 220); Lamps(); Dress(V(120, 258), new Vector4(20, 20, 220, 290), 110, false, 0); EditorSceneManager.SaveScene(sc, Wood); End(sc);
    }
    public static (int, int, int, int) Classify(TerrainLayer[] l)
    {   // pick ground textures by average colour: greenest = grass, flattest grey = stone
        var c = l.Select(t => { var rt = RenderTexture.GetTemporary(8, 8); Graphics.Blit(t.diffuseTexture, rt); RenderTexture.active = rt; var x = new Texture2D(8, 8); x.ReadPixels(new Rect(0, 0, 8, 8), 0, 0); var p = x.GetPixels(); RenderTexture.active = null; RenderTexture.ReleaseTemporary(rt); return new Color(p.Average(q => q.r), p.Average(q => q.g), p.Average(q => q.b)); }).ToArray();
        var idx = Enumerable.Range(0, l.Length).ToList(); int g = idx.OrderByDescending(i => c[i].g - .5f * (c[i].r + c[i].b)).First(); var rest = idx.Where(i => i != g).OrderBy(i => Mathf.Abs(c[i].r - c[i].b)).ToList();
        Debug.Log("[RPG] ground " + string.Join(" ", l.Select((t, i) => t.diffuseTexture.name + c[i]))); return (g, rest[rest.Count - 1], rest[1], rest[rest.Count - 1]);
    }

    // ---------------------------------------------------------------- shared parts
    static void Settings()
    {
        Directory.CreateDirectory("Assets/RPG/Nav"); PlayerSettings.colorSpace = ColorSpace.Linear; PlayerSettings.productName = "Lanterns of Halewick";
        for (int q = 0; q < QualitySettings.names.Length; q++) { QualitySettings.SetQualityLevel(q); QualitySettings.shadowDistance = 60; QualitySettings.shadowResolution = ShadowResolution.VeryHigh; QualitySettings.shadowCascades = 4; QualitySettings.shadows = ShadowQuality.All; QualitySettings.pixelLightCount = 4; QualitySettings.vSyncCount = 1; }
        const string m = "Assets/RPG/World/SpriteLit.mat"; Directory.CreateDirectory("Assets/RPG/World"); AssetDatabase.Refresh(); spriteMat = AssetDatabase.LoadAssetAtPath<Material>(m); if (!spriteMat) { spriteMat = new Material(Shader.Find("RPG/SpriteLit")); AssetDatabase.CreateAsset(spriteMat, m); }
    }
    static void Begin(string title, string id, Vector3 at) { used.Clear(); root = new GameObject("RPG").transform; zone = root.gameObject.AddComponent<Zone>(); zone.id = id; zone.title = title; zone.track = id == "game" ? "town" : "wood"; zone.ambience = id == "game" || id == "Saltcove" ? "waves" : "forest"; }
    static void Anchor(Vector3 p) { if (!NavMesh.SamplePosition(p, out var h, 8, NavMesh.AllAreas)) throw new System.Exception("No walkable ground at " + p); anchor = h.position; }
    /// Moves the generated meshes out of the scene file.
    static void Box(Scene s)
    {
        if (s.path == Town) return; string Path(int i) => $"Assets/RPG/World/{s.name}Meshes{(i == 0 ? "" : (i + 1).ToString())}.asset"; for (int i = 0; i < 9; i++) AssetDatabase.DeleteAsset(Path(i)); MeshBox box = null; int n = 0; long held = 0;   // several files when there is a lot, so none grows past what GitHub takes gladly
        foreach (var f in s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MeshFilter>(true)).Where(f => f.sharedMesh && !EditorUtility.IsPersistent(f.sharedMesh))) { f.sharedMesh.hideFlags = HideFlags.None; MeshUtility.SetMeshCompression(f.sharedMesh, ModelImporterMeshCompression.Off);
            var me = f.sharedMesh; long size = 0; for (int i = 0; i < me.vertexBufferCount; i++) size += (long)me.GetVertexBufferStride(i) * me.vertexCount; for (int i = 0; i < me.subMeshCount; i++) size += me.GetIndexCount(i) * (me.indexFormat == UnityEngine.Rendering.IndexFormat.UInt16 ? 2 : 4); if (!box || held + size > 40_000_000) { box = ScriptableObject.CreateInstance<MeshBox>(); AssetDatabase.CreateAsset(box, Path(n++)); held = 0; } held += size;
            AssetDatabase.AddObjectToAsset(f.sharedMesh, box); }
    }
    static void End(Scene s) { if (s.path != Menu && zone && zone.outdoors) { Finds(); Moored(); Swept(); } Box(s); if (s.path != Menu && zone && zone.outdoors) { Leaves(); Settle(); Border(); Wildflowers(); Mow(); Hang(); Shapes(); Repaint(); } EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s); AssetDatabase.SaveAssets(); sown = null; land = ""; }

    /// Nearest open point that can be walked to from the middle of the zone.
    static Vector3 Snap(Vector3 want, string who, float clear = .55f, float gap = 1.4f)
    {
        var path = new NavMeshPath(); for (float r = 0; r < 22; r += .8f) for (int k = 0; k < (r == 0 ? 1 : 14); k++)
        {
            var o = Quaternion.Euler(0, k * 360f / 14, 0) * Vector3.forward * r; if (!NavMesh.SamplePosition(want + o, out var h, 3.5f, NavMesh.AllAreas)) continue; if (used.Any(u => (u - h.position).sqrMagnitude < gap * gap)) continue;
            if (!NavMesh.FindClosestEdge(h.position, out var e, NavMesh.AllAreas) || e.distance < clear) continue; if ((!NavMesh.CalculatePath(anchor, h.position, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete) && !Zone.Reachable(anchor, h.position)) continue;   // one search gives up on a long way over many boards
            used.Add(h.position); if (r > 6) Debug.Log($"[RPG] {who} moved {r:0}m to {h.position}"); return h.position;
        }
        throw new System.Exception($"No reachable place for {who} near {want}");
    }
    static CharacterSprite Body(Transform t, string sheet) { var g = new GameObject("Sprite", typeof(SpriteRenderer)); g.transform.SetParent(t, false); var c = g.AddComponent<CharacterSprite>(); c.sheet = sheet; c.material = spriteMat; g.GetComponent<SpriteRenderer>().sharedMaterial = spriteMat; return c; }
    static NavMeshAgent Agent(GameObject g, float r) { var a = g.AddComponent<NavMeshAgent>(); a.radius = r; a.height = 1.7f; return a; }
    static void Player(Vector3 at)
    {
        var g = new GameObject("Player"); g.transform.SetParent(root); g.transform.position = Snap(at, "player", .3f); Agent(g, .38f); var p = g.AddComponent<PlayerController>(); p.sprite = Body(g.transform, "Fighter-M-01"); p.steps = g.AddComponent<AudioSource>(); p.steps.playOnAwake = false;
        p.stepClips = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Footsteps - Essentials/Footsteps_" + string.Format("{0}/Footsteps_{0}_Walk", zone.id == "game" ? "Rock" : zone.id == "Interiors" ? "Wood" : zone.id == "Saltcove" || zone.id == "Suncleft" ? "Sand" : zone.id == "Frostpeak" ? "Snow" : zone.id == "Fenmere" ? "Wood" : PlotOf(zone.id)?.steps ?? "Grass") }).Take(8).Select(x => AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(x))).ToArray();
        var c = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); c.tag = "MainCamera"; c.transform.SetParent(root); var cam = c.GetComponent<Camera>(); cam.fieldOfView = 22; cam.nearClipPlane = .3f; cam.farClipPlane = 420; cam.renderingPath = RenderingPath.DeferredShading; cam.allowHDR = true; cam.allowMSAA = false;
        var rig = c.AddComponent<CameraRig>(); rig.pitch = 21; rig.distance = 19; var q = Quaternion.Euler(rig.pitch, rig.yaw, 0); c.transform.SetPositionAndRotation(g.transform.position + Vector3.up - q * Vector3.forward * rig.distance * CameraRig.Lens(cam), q);
        var l = c.AddComponent<PostProcessLayer>(); l.volumeLayer = 1; l.volumeTrigger = c.transform; l.antialiasingMode = PostProcessLayer.Antialiasing.SubpixelMorphologicalAntialiasing;
        l.Init(AssetDatabase.FindAssets("t:PostProcessResources").Select(x => AssetDatabase.LoadAssetAtPath<PostProcessResources>(AssetDatabase.GUIDToAssetPath(x))).First());
    }
    static void Person(string id, Vector3 at, float wander)
    { var g = new GameObject("NPC " + GameData.Npcs[id].name + " (" + id + ")"); g.transform.SetParent(root); g.transform.position = Snap(at, id); Agent(g, .34f); var n = g.AddComponent<Npc>(); n.id = id; n.wander = wander; n.speed = id.StartsWith("kid") ? 2.4f : 1.4f; n.sprite = Body(g.transform, GameData.Wears(id, zone.id)); }
    static Transform Spot(string n, Vector3 at) { var g = new GameObject(n); g.transform.SetParent(root); g.transform.position = Snap(at, n, .3f, 0); used.RemoveAt(used.Count - 1); return g.transform; }
    static Pickup Loot(string flag, string item, int count, int gold, Vector3 at, string prefab = "Crate1", float scale = .55f, string label = "Open the supply crate")
    {
        var g = new GameObject("Pickup " + flag); g.transform.SetParent(root); var on = Snap(at, flag, .45f); if (Physics.Raycast(on + Vector3.up * .8f, Vector3.down, out var floor, 1.6f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) on.y = floor.point.y; g.transform.position = on; var v = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Pack + prefab + ".prefab"), g.transform); v.transform.localPosition = Vector3.zero; v.transform.localScale *= scale;
        foreach (var c in v.GetComponentsInChildren<Collider>()) c.enabled = false; var b = v.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((x, y) => { x.Encapsulate(y); return x; }); v.transform.position += new Vector3(g.transform.position.x - b.center.x, g.transform.position.y - b.min.y, g.transform.position.z - b.center.z);
        var p = g.AddComponent<Pickup>(); p.flag = flag; p.item = item; p.count = count; p.gold = gold; p.label = label; return p;
    }
    static void Boss(string quest, string flag, string who, string monster, string[] group, Vector3 at, params string[] taunt)
    {
        var g = new GameObject("Boss " + who); g.transform.SetParent(root); g.transform.position = Snap(at, who, 1, 0); used.RemoveAt(used.Count - 1); var b = g.AddComponent<BossSpot>(); b.quest = quest; b.flag = flag; b.speaker = who; b.group = group; b.taunt = taunt;
        var s = new GameObject("Sprite", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>(); s.transform.SetParent(g.transform, false); s.gameObject.AddComponent<MonsterSprite>().monster = monster; s.sharedMaterial = spriteMat; s.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
    }
    static Portal Gate(string n, Vector3 at, string scene, string spawn) { var g = new GameObject(n); g.transform.SetParent(root); g.transform.position = Snap(at, n, .3f, 0); used.RemoveAt(used.Count - 1); var p = g.AddComponent<Portal>(); p.scene = scene; p.spawn = spawn; Glow(g.transform, new Color(1, .85f, .5f), 6, 3); return p; }
    static void Encounters(string n, Vector3 at, Vector3 size, int tier) { var g = new GameObject("Encounters " + n); g.transform.SetParent(root); g.transform.position = at; var e = g.AddComponent<EncounterArea>(); e.size = size; e.tier = tier; }
    static void Glow(Transform t, Color c, float range, float power) { var l = new GameObject("Glow").AddComponent<Light>(); l.transform.SetParent(t, false); l.transform.localPosition = Vector3.up * 1.2f; l.type = LightType.Point; l.color = c; l.range = range; l.intensity = power; l.lightmapBakeType = LightmapBakeType.Realtime; }
    /// Flat litter lies exactly level with the ground and shimmers against it, so it is lifted a finger's width. The same rock standing twice in one spot loses its twin.
    static void Settle()
    {
        var seen = new HashSet<(string, Vector3Int)>(); int up = 0, twin = 0; var land = Object.FindObjectOfType<Terrain>();
        foreach (var r in Object.FindObjectsOfType<MeshRenderer>()) { var t = r.transform; if (t.name.StartsWith("Rock") && !seen.Add((t.name, Vector3Int.RoundToInt(r.bounds.center * 10)))) { if (PrefabUtility.IsPartOfPrefabInstance(t) && !PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject)) r.enabled = false; else Object.DestroyImmediate(t.gameObject); twin++; continue; } if (t.name.StartsWith("Garbage") && r.bounds.size.y < .8f) { float ground = land.SampleHeight(r.bounds.center) + land.transform.position.y, gap = r.bounds.min.y - ground; if (gap > -.6f && gap < .04f) { t.position += Vector3.up * .07f; up++; } } }
        Debug.Log($"[RPG] settled {up} heaps, removed {twin} twins");
    }
    static void Hang()
    {   // small things with nothing under them hang on the nearest house
        foreach (var c in Object.FindObjectsOfType<Cling>()) if (c.found) Object.DestroyImmediate(c); Physics.SyncTransforms(); int n = 0; var names = new SortedDictionary<string, int>();
        foreach (var g in Object.FindObjectsOfType<MeshRenderer>().Where(r => r.enabled).GroupBy(r => Veil.Root(r.transform)).ToList())
        {
            var b = g.First().bounds; foreach (var r in g) b.Encapsulate(r.bounds); if (b.size.magnitude > 5 || g.Key.name.StartsWith("House") || g.Key.name.StartsWith("Shed") || g.Key.name.StartsWith("Tree") || g.Key.GetComponentInChildren<Cling>() || g.Key.GetComponentInChildren<Pickup>() || g.Key.GetComponentInChildren<UnityEngine.AI.NavMeshAgent>()) continue;
            if (Physics.RaycastAll(new Vector3(b.center.x, b.min.y + .3f, b.center.z), Vector3.down, 1.1f).Any(h => Veil.Root(h.transform) != g.Key && !House(h.collider))) continue; var on = Physics.OverlapBox(b.center, b.extents + Vector3.one * .35f).Where(c => House(c) && Veil.Root(c.transform) != g.Key).OrderBy(c => c.bounds.SqrDistance(b.center)).FirstOrDefault(); if (!on) continue;
            var k = g.Key.gameObject.AddComponent<Cling>(); k.found = true; k.to = new[] { on.transform }; n++; string s = System.Text.RegularExpressions.Regex.Replace(g.Key.name, @"\s*\(\d+\)", ""); names[s] = names.TryGetValue(s, out int q) ? q + 1 : 1;
        }
        Debug.Log($"[RPG] {n} things hang on houses: " + string.Join(", ", names.Select(k => k.Key + " " + k.Value)));
    }
    /// Gives the camera the drawn shape of everything tall enough to hide the player. Must come after the walkable area is baked.
    static void Shapes()
    {
        foreach (var o in Object.FindObjectsOfType<VeilShape>()) Object.DestroyImmediate(o.gameObject); var old = GameObject.Find("Veil shapes"); if (old) Object.DestroyImmediate(old);
        var set = new GameObject("Veil shapes").transform; var rpg = GameObject.Find("RPG"); if (rpg) set.SetParent(rpg.transform); int n = 0; var low = new HashSet<Renderer>(Object.FindObjectsOfType<LODGroup>().SelectMany(g => g.GetLODs().Skip(1).SelectMany(l => l.renderers)));
        foreach (var r in Object.FindObjectsOfType<MeshRenderer>())
        {
            var f = r.GetComponent<MeshFilter>(); var m = r.sharedMaterial; if (!r.enabled || !f || !f.sharedMesh || !m || low.Contains(r) || m.renderQueue >= 2900 || r.bounds.size.y < (Mathf.Max(r.bounds.size.x, r.bounds.size.z) > 1.1f ? .95f : 1.7f) || r.GetComponentInParent<Boat>() || m.shader.name.Contains("Cutout") || r.name == "Far hills") continue;
            var g = new GameObject("Shape") { layer = 2, isStatic = false }; g.transform.SetParent(set); g.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation); g.transform.localScale = r.transform.lossyScale; g.AddComponent<MeshCollider>().sharedMesh = f.sharedMesh; g.AddComponent<VeilShape>().owner = r.transform; n++;
        }
        foreach (var r in Object.FindObjectsOfType<MeshRenderer>().Where(r => r.name == "Far hills")) { var g = new GameObject("Far ground") { layer = 2 }; g.transform.SetParent(set); g.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation); g.AddComponent<MeshCollider>().sharedMesh = r.GetComponent<MeshFilter>().sharedMesh; }
        Debug.Log($"[RPG] {n} shapes for the camera");
    }
    public static void AllShapes() { foreach (var p in Outdoors.Select(s => $"Assets/Scenes/{s}.unity")) { var sc = EditorSceneManager.OpenScene(p); Shapes(); EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc); } }
    static void Ramp(Vector3 a, Vector3 b, float w) { var g = new GameObject("Hidden ramp"); g.transform.SetParent(root); var d = b - a; g.transform.SetPositionAndRotation((a + b) / 2, Quaternion.LookRotation(d)); var c = g.AddComponent<BoxCollider>(); c.size = new Vector3(w, .1f, d.magnitude + .3f); g.layer = 2; }
    static void Lamps()
    {   // every street lamp and brazier actually gives light
        int n = 0, deep = 0; var set = new GameObject("Lamp light").transform; set.SetParent(root); var land = Object.FindObjectOfType<Terrain>();
        // the old map's lamps and flags that the new ground has swallowed
        if (land) foreach (var g in Object.FindObjectsOfType<Transform>().Where(t => PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject) && (t.name.StartsWith("Lamp") || t.name.StartsWith("Banner"))).ToList()) { var rs = g.GetComponentsInChildren<MeshRenderer>(); if (rs.Length == 0) continue; var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); if (b.max.y < land.SampleHeight(b.center) + land.transform.position.y + (g.name[0] == 'L' ? 2.2f : 0)) { g.gameObject.SetActive(false); deep++; } } Debug.Log("[RPG] buried lamps and flags put away: " + deep);
        foreach (var g in Object.FindObjectsOfType<Transform>().Where(t => PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject) && (t.name.StartsWith("Lamp") || t.name.StartsWith("Brazier"))).ToList())
        {
            foreach (var old in g.GetComponentsInChildren<Light>()) old.enabled = false; var rs = g.GetComponentsInChildren<MeshRenderer>(); if (rs.Length == 0) continue; bool fire = g.name.StartsWith("Brazier"); var b = rs.OrderBy(r => r.bounds.size.sqrMagnitude).First().bounds; if (fire) b = rs[0].bounds;
            var l = new GameObject("Light").AddComponent<Light>(); l.transform.SetParent(set); l.transform.position = fire ? new Vector3(b.center.x, b.max.y + .5f, b.center.z) : b.center; l.type = LightType.Point; l.color = fire ? new Color(1, .5f, .2f) : new Color(1, .68f, .34f); l.range = fire ? 10 : 8; l.intensity = fire ? 2.6f : 1.9f; l.lightmapBakeType = LightmapBakeType.Realtime; l.shadows = LightShadows.None; Halo(l, fire ? 3.4f : 3); var hang = l.gameObject.AddComponent<Cling>(); hang.to = new[] { g }; n++;
        }
        // where several burn close together each burns lower, and lower again on snow, or the ground between them goes flat yellow
        var fires = set.GetComponentsInChildren<Light>(); bool snow = zone.gameObject.scene.name == "Frostpeak"; var low = fires.Select(l => (snow ? .68f : .9f) / (1 + .6f * fires.Where(o => o != l).Sum(o => Mathf.Clamp01(1.25f - Vector3.Distance(o.transform.position, l.transform.position) / 8) * (o.range > 9 ? 1 : .6f)))).ToArray(); for (int i = 0; i < fires.Length; i++) fires[i].intensity *= Mathf.Max(.36f, low[i]);
        // a flame right beside a pale wall burns it white, so it is lower there
        Physics.SyncTransforms(); foreach (var l in fires.Where(l => l.range > 9)) { float gap = 9; for (int k = 0; k < 12; k++) if (Physics.Raycast(l.transform.position, Quaternion.Euler(0, k * 30, 0) * Vector3.forward, out var h, 4, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && !(h.collider is TerrainCollider) && h.collider.bounds.size.y > 2.6f) gap = Mathf.Min(gap, h.distance); l.intensity *= Mathf.Lerp(.55f, 1, Mathf.InverseLerp(1, 4, gap)); }
        zone.GetComponent<DayNight>().lamps = set; Debug.Log("[RPG] lamps lit " + n);
    }
    static void Halo(Light l, float size, float power = 1)
    {
        const string p = "Assets/RPG/World/Halo.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find("RPG/Halo")); AssetDatabase.CreateAsset(m, p); }
        var g = GameObject.CreatePrimitive(PrimitiveType.Quad); g.name = "Halo"; Object.DestroyImmediate(g.GetComponent<Collider>()); g.transform.SetParent(l.transform, false); g.transform.localScale = Vector3.one * size * 2 / l.transform.lossyScale.x; var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; var h = g.AddComponent<Halo>(); h.source = l; h.size = size; h.power = power;
    }
    /// Soft moving shadows of clouds or leaves, so sunlight is never one flat sheet.
    static Texture2D Dapple(bool leaves)
    {
        string p = $"Assets/RPG/World/{(leaves ? "Leaf" : "Cloud")}Shade.asset"; var t = AssetDatabase.LoadAssetAtPath<Texture2D>(p); bool made = !t; const int n = 256; if (made) t = new Texture2D(n, n, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
        float N(float x, float y, int f) { float P(float a, float b) => Mathf.PerlinNoise(a * f + f * 9.1f, b * f + f * 3.7f); return Mathf.Lerp(Mathf.Lerp(P(x, y), P(x - 1, y), x), Mathf.Lerp(P(x, y - 1), P(x - 1, y - 1), x), y); }
        for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float u = x / (float)n, v = y / (float)n, k = leaves ? N(u, v, 4) * .5f + N(u, v, 11) * .35f + N(u, v, 23) * .15f : N(u, v, 3) * .65f + N(u, v, 7) * .35f; k = Mathf.SmoothStep(leaves ? .34f : .55f, 1, Mathf.InverseLerp(leaves ? .42f : .36f, leaves ? .56f : .6f, k)); t.SetPixel(x, y, new Color(k, k, k, k)); }
        t.Apply(); if (made) AssetDatabase.CreateAsset(t, p); else EditorUtility.SetDirty(t); return t;
    }
    static void Atmosphere(Light sun, bool wood)
    {
        sun.lightmapBakeType = LightmapBakeType.Realtime; sun.transform.rotation = Quaternion.Euler(wood ? 48 : 40, 222, 0); sun.color = wood ? new Color(1, .94f, .8f) : new Color(1, .88f, .72f); sun.intensity = wood ? 1.5f : 1.7f; sun.shadows = LightShadows.Soft; sun.shadowStrength = .88f; sun.cookie = Dapple(wood); sun.cookieSize = wood ? 26 : 60; sun.shadowBias = .04f; sun.shadowNormalBias = .3f; RenderSettings.sun = sun;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight; RenderSettings.ambientSkyColor = wood ? new Color(.46f, .6f, .84f) : new Color(.52f, .61f, .9f); RenderSettings.ambientEquatorColor = wood ? new Color(.4f, .48f, .52f) : new Color(.48f, .48f, .6f); RenderSettings.ambientGroundColor = new Color(.24f, .22f, .28f);
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = wood ? new Color(.3f, .43f, .52f) : new Color(.5f, .5f, .6f); RenderSettings.fogStartDistance = 30; RenderSettings.fogEndDistance = wood ? 105 : 165; if (!RenderSettings.skybox) RenderSettings.skybox = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GetAllAssetPaths().First(p => p.StartsWith("Assets/Free Stylized Skybox") && p.EndsWith(".mat")));
        Look(wood ? "Wood" : "Town", wood ? .9f : 1f, wood ? -6 : -8, 12, 28.5f); if (!zone.GetComponent<DayNight>()) zone.gameObject.AddComponent<DayNight>().sun = sun;
    }
    static void Look(string name, float exposure, float warm, float colour, float focus)
    {
        string path = $"Assets/RPG/World/{name}Look.asset"; AssetDatabase.DeleteAsset(path); var pr = ScriptableObject.CreateInstance<PostProcessProfile>(); AssetDatabase.CreateAsset(pr, path);
        T Add<T>() where T : PostProcessEffectSettings { var e = pr.AddSettings<T>(); e.name = typeof(T).Name; e.enabled.Override(true); AssetDatabase.AddObjectToAsset(e, pr); return e; }
        var dof = Add<DepthOfField>(); dof.focusDistance.Override(focus); dof.aperture.Override(2.2f); dof.focalLength.Override(200 * Mathf.Sqrt(focus / 28.5f)); dof.kernelSize.Override(KernelSize.Large);
        var bl = Add<Bloom>(); bl.intensity.Override(5); bl.threshold.Override(1f); bl.softKnee.Override(.7f); bl.diffusion.Override(7.4f); bl.color.Override(new Color(1, .9f, .75f));
        var cg = Add<ColorGrading>(); cg.gradingMode.Override(GradingMode.HighDefinitionRange); cg.tonemapper.Override(Tonemapper.ACES); cg.postExposure.Override(exposure); cg.saturation.Override(colour + 8); cg.contrast.Override(13); cg.lift.Override(new Vector4(.93f, .98f, 1.12f, -.004f)); cg.gamma.Override(new Vector4(1, .985f, 1.02f, .1f)); cg.gain.Override(new Vector4(1.06f, 1, .9f, .16f)); cg.temperature.Override(warm);
        var ao = Add<AmbientOcclusion>(); ao.mode.Override(AmbientOcclusionMode.MultiScaleVolumetricObscurance); ao.intensity.Override(.7f); ao.thicknessModifier.Override(1.2f); var vg = Add<Vignette>(); vg.intensity.Override(.36f); vg.smoothness.Override(.38f); vg.color.Override(new Color(.02f, .02f, .07f));
        EditorUtility.SetDirty(pr); var v = new GameObject("Look").AddComponent<PostProcessVolume>(); v.transform.SetParent(root); v.isGlobal = true; v.sharedProfile = pr;
    }

    public static void Settlements() { BuildFarm(); BuildCoast(); BuildPeak(); }
    public static void All() { BuildTown(); BuildWood(); BuildFarm(); BuildCoast(); BuildPeak(); BuildDune(); BuildFen(); BuildLands(); BuildInside(); BuildTitle(); }
    public static void BuildExe()
    {
        string to = System.Environment.GetEnvironmentVariable("RPG_BUILD") ?? "../Builds/Lanterns of Halewick";
        if (!File.Exists("Assets/RPG/Resources/TextShadow.mat")) { var m = new Material(TMPro.TMP_Settings.defaultFontAsset.material); m.EnableKeyword("UNDERLAY_ON"); AssetDatabase.CreateAsset(m, "Assets/RPG/Resources/TextShadow.mat"); AssetDatabase.SaveAssets(); }
        PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new[] { AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/RPG/World/icon.png") }); Directory.CreateDirectory(to); File.Copy("CREDITS.txt", to + "/CREDITS.txt", true); File.Copy("HOW TO PLAY.txt", to + "/HOW TO PLAY.txt", true); var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = EditorBuildSettings.scenes.Select(s => s.path).ToArray(), locationPathName = to + "/Lanterns of Halewick.exe", target = BuildTarget.StandaloneWindows64 });
        Debug.Log($"[RPG] build {r.summary.result} {r.summary.totalSize / 1048576} MB, {r.summary.totalErrors} errors"); if (r.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(3);
    }
}
