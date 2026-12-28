using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using UnityEngine.AI;
/// Finer materials for what is already there: real rock on the cliffs and a book of footsteps. RPG/Fine/Set up changes no scene, only what the scenes point to.
public static class Fine
{
    const string RockDir = "Assets/RPG/World/Rock/";
    /// The photographed rock (Tools/make_rock.py), coloured like the painted one it stands in for.
    public static Texture2D Rock(string name)
    {
        string p = RockDir + name + ".png"; var i = (TextureImporter)AssetImporter.GetAtPath(p); if (!i) { AssetDatabase.ImportAsset(p); i = (TextureImporter)AssetImporter.GetAtPath(p); }
        if (i.wrapMode != TextureWrapMode.Repeat || i.maxTextureSize != 512 || !i.mipmapEnabled || i.filterMode != FilterMode.Bilinear) { i.maxTextureSize = 512; i.wrapMode = TextureWrapMode.Repeat; i.mipmapEnabled = true; i.filterMode = FilterMode.Bilinear; i.anisoLevel = 4; i.textureCompression = TextureImporterCompression.CompressedHQ; i.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    }
    [MenuItem("RPG/Fine/Set up")] public static void Setup()
    {
        int n = 0; foreach (var g in AssetDatabase.FindAssets("t:TerrainLayer", new[] { "Assets/RPG/World" })) { var l = AssetDatabase.LoadAssetAtPath<TerrainLayer>(AssetDatabase.GUIDToAssetPath(g)); var t = l.diffuseTexture; if (!t || t.name != "cliff" && t.name != "bluerock" && t.name != "redrock") continue; l.diffuseTexture = Rock(t.name); l.smoothness = 1; EditorUtility.SetDirty(l); n++; }
        const string to = "Assets/RPG/Resources/StepBook.asset"; var b = AssetDatabase.LoadAssetAtPath<StepBook>(to); if (!b) { b = ScriptableObject.CreateInstance<StepBook>(); AssetDatabase.CreateAsset(b, to); }
        // the pack is not level: how much each has to come up or down to sit with grass
        var vol = new Dictionary<string, float> { { "DirtyGround", 1 }, { "Grass", 1 }, { "Gravel", .62f }, { "Leaves", .9f }, { "Metal", .7f }, { "Mud", 1 }, { "Rock", .55f }, { "Sand", 1.25f }, { "Snow", .95f }, { "Tile", .95f }, { "Wood", .65f } };
        b.kinds = vol.Select(k => new StepBook.Kind { name = k.Key, vol = k.Value, clips = AssetDatabase.FindAssets("t:AudioClip", new[] { $"Assets/Footsteps - Essentials/Footsteps_{k.Key}/Footsteps_{k.Key}_Walk" }).Take(8).Select(x => AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(x))).ToArray() }).ToArray(); EditorUtility.SetDirty(b); AssetDatabase.SaveAssets();
        Debug.Log($"[RPG] fine: {n} rock layers, {b.kinds.Sum(k => k.clips.Length)} footsteps, empty: {string.Join(",", b.kinds.Where(k => k.clips.Length == 0).Select(k => k.name))}"); foreach (var w in Soundscape.Wanted()) if (!Resources.Load<AudioClip>("Audio/" + w)) Debug.LogError("[RPG] FAIL no sound " + w); foreach (var s in WorldBuilder.Outdoors) if (!Soundscape.Known(s)) Debug.LogError("[RPG] FAIL no soundscape for " + s); foreach (var t in new[] { "flame", "flameb", "fireburst", "darkburst", "smoke", "dust", "icespike", "icespikeb", "pillar", "heal", "hit", "fireball", "orb", "light", "shade", "crater" }) if (FineFx.Art(t) == null) Debug.LogError("[RPG] FAIL no fine drawing " + t);
    }
    /// The places in each land where most bare rock is in view, from the game's camera, and what is underfoot. RPG_ONLY picks lands.
    public static void Faces()
    {
        string only = System.Environment.GetEnvironmentVariable("RPG_ONLY"), tag = System.Environment.GetEnvironmentVariable("RPG_TAG") ?? "new"; foreach (var s in WorldBuilder.Outdoors)
        {
            if (!string.IsNullOrEmpty(only) && !only.Split(',').Contains(s)) continue; Scout.Open(s); var t = Terrain.activeTerrain; var d = t.terrainData; var rock = Enumerable.Range(0, d.terrainLayers.Length).Where(i => d.terrainLayers[i].diffuseTexture && new[] { "cliff", "bluerock", "redrock" }.Contains(d.terrainLayers[i].diffuseTexture.name)).ToArray(); var m = d.GetAlphamaps(0, 0, d.alphamapWidth, d.alphamapHeight); var rig = Camera.main.GetComponent<CameraRig>(); var ahead = Quaternion.Euler(0, rig.yaw, 0) * Vector3.forward; var tri = NavMesh.CalculateTriangulation().vertices; var from = GameObject.Find("Player").transform.position; if (NavMesh.SamplePosition(from, out var fh, 6, -1)) from = fh.position;
            float Rocky(Vector3 p) { p -= t.transform.position; int x = (int)(p.x / d.size.x * d.alphamapWidth), z = (int)(p.z / d.size.z * d.alphamapHeight); return x < 0 || z < 0 || x >= d.alphamapWidth || z >= d.alphamapHeight ? 0 : rock.Sum(i => m[z, x, i]); }
            var side = Vector3.Cross(Vector3.up, ahead); var best = new List<(float k, Vector3 p)>(); for (float z = tri.Min(p => p.z); z < tri.Max(p => p.z); z += 6) for (float x = tri.Min(p => p.x); x < tri.Max(p => p.x); x += 6) { var g = new Vector3(x, 0, z); g.y = t.SampleHeight(g) + t.transform.position.y; if (!NavMesh.SamplePosition(g, out var h, 2, -1)) continue; float k = 0; for (float a = 2; a < 13; a += 2) for (float b = -8; b <= 8; b += 2) { var q = h.position + ahead * a + side * b; if (t.SampleHeight(q) + t.transform.position.y > h.position.y + .8f) k += Rocky(q); } if (k > 4) best.Add((k, h.position)); }
            int n = 0; var used = new List<Vector3>(); foreach (var (k, p) in best.OrderByDescending(b => b.k)) { if (used.Any(u => (u - p).magnitude < 40) || !Zone.Reachable(from, p)) continue; Scout.At($"rock_{s}_{n}_{tag}.jpg", p); used.Add(p); if (++n == 2) break; } Debug.Log($"[RPG] faces {s}: {string.Join(" ", used)} of {best.Count}");
        }
    }
    /// What the steps would sound like all over each land, counted, so nothing is silent or silly.
    public static void Ground()
    {
        foreach (var s in WorldBuilder.Outdoors.Concat(new[] { "Interiors" })) { Scout.Open(s); Footfall.Forget(); var v = NavMesh.CalculateTriangulation(); var c = new Dictionary<string, int>(); var odd = new Dictionary<string, int>(); Random.InitState(3); for (int i = 0; i < 3000; i++) { int k = Random.Range(0, v.indices.Length / 3) * 3; var p = (v.vertices[v.indices[k]] + v.vertices[v.indices[k + 1]] + v.vertices[v.indices[k + 2]]) / 3; var u = Footfall.Under(p) ?? "usual"; c[u] = c.TryGetValue(u, out int a) ? a + 1 : 1; if (u == "usual" && Physics.Raycast(p + Vector3.up * .9f, Vector3.down, out var h, 2.2f, ~(1 << 2 | 1 << 4))) { var r = h.collider.GetComponentInChildren<Renderer>(); var o = h.collider.name + "/" + (r && r.sharedMaterial ? r.sharedMaterial.name : "-"); odd[o] = odd.TryGetValue(o, out int b) ? b + 1 : 1; } } Debug.Log($"[RPG] steps {s}: {string.Join(", ", c.OrderByDescending(x => x.Value).Select(x => $"{x.Key} {x.Value}"))} | {string.Join(", ", odd.OrderByDescending(x => x.Value).Take(9).Select(x => $"{x.Key} {x.Value}"))}"); }
    }
}
