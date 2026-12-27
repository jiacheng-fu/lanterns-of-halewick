using System.Linq; using RPG; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.AI;
/// Renders what the player would see at each spawn point and place in a scene, for checking.
public static class Scout
{
    public static void At(string file, Vector3 p)
    {
        Daylight.Show(float.Parse(System.Environment.GetEnvironmentVariable("RPG_HOUR") ?? "13"));
        var c = Camera.main; var r = c.GetComponent<CameraRig>(); var q = Quaternion.Euler(r.indoors ? r.pitch : CameraRig.Clear(p, r.yaw, r.pitch, r.distance * CameraRig.Lens(c), r.height), r.yaw, 0); GameObject.Find("Player").transform.position = p; c.transform.SetPositionAndRotation(p + Vector3.up * r.height - q * Vector3.forward * r.distance * CameraRig.Lens(c), q); foreach (var s in Object.FindObjectsOfType<SpriteRenderer>()) if (s.GetComponentInParent<IconSprite>() == null) { s.transform.rotation = Quaternion.Euler(0, r.yaw, 0); if (s.GetComponent<CharacterSprite>() || s.GetComponentInParent<Animal>() || s.GetComponent<MonsterSprite>()) { var k = s.transform.localScale; k.y = k.x * CameraRig.Tall(c, s.transform.position); s.transform.localScale = k; } }
        var hide = Veil.Blockers(p, c).Distinct().ToList(); foreach (var b in hide) b.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; Survey.Shot(c, file, 1280, 720); foreach (var b in hide) b.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
    }
    public static void Open(string s) { EditorSceneManager.OpenScene("Assets/Scenes/" + s + ".unity"); NavMesh.RemoveAllNavMeshData(); var z = Object.FindObjectOfType<Zone>(); if (z && z.navMesh) NavMesh.AddNavMeshData(z.navMesh); Physics.SyncTransforms(); }
    /// Pictures of chosen places: RPG_SPOTS="scene:x,z;scene:x,z,yaw,pitch,distance". Two numbers use the game's own camera.
    public static void Spots()
    {
        string open = null; int n = 0; foreach (var one in System.Environment.GetEnvironmentVariable("RPG_SPOTS").Split(';'))
        {
            var a = one.Split(':'); if (a[0] != open) { Open(a[0]); open = a[0]; } var v = a[1].Split(',').Select(float.Parse).ToArray(); var p = new Vector3(v[0], 0, v[1]); p.y = Terrain.activeTerrain ? Terrain.activeTerrain.SampleHeight(p) + Terrain.activeTerrain.transform.position.y : 0; if (NavMesh.SamplePosition(p + Vector3.up * .3f, out var q, 4, -1)) p = q.position;
            string f = $"spot_{a[0]}_{n++:00}.jpg"; if (v.Length > 2) Survey.View(f, p, v[2], v[3], v[4]); else At(f, p);
        }
    }
    /// What the player sees all over the walkable land, one picture every few metres, for looking through as sheets.
    public static void Tour()
    {
        string only = System.Environment.GetEnvironmentVariable("RPG_ONLY"); foreach (var (s, gap) in new[] { ("game", 13f), ("Whisperwood", 22f), ("Greenhollow", 22f), ("Saltcove", 20f), ("Frostpeak", 22f), ("Suncleft", 22f), ("Fenmere", 22f) })
        {
            if (!string.IsNullOrEmpty(only) && !only.Split(',').Contains(s)) continue; Open(s); var from = s == "game" ? new Vector3(204, 4.2f, 165) : GameObject.Find("Player").transform.position; NavMesh.SamplePosition(from, out var f, 6, NavMesh.AllAreas); var v = NavMesh.CalculateTriangulation().vertices; int n = 0; var names = new System.Collections.Generic.List<string>();
            for (float z = v.Max(p => p.z); z > v.Min(p => p.z); z -= gap * .7f) for (float x = v.Max(p => p.x); x > v.Min(p => p.x); x -= gap) foreach (float y in new[] { 3f, 8, 14, 22, 32 }) if (NavMesh.SamplePosition(new Vector3(x, y, z), out var h, 4, NavMesh.AllAreas) && new Vector2(h.position.x - x, h.position.z - z).magnitude < 2.5f && Zone.Reachable(f.position, h.position)) { At($"tour_{s}_{n:000}.jpg", h.position); names.Add($"{n} {h.position}"); n++; break; }
            System.IO.File.WriteAllLines(System.IO.Path.Combine(Survey.Out, $"tour_{s}.txt"), names); Debug.Log($"[RPG] tour {s}: {n} pictures");
        }
    }
    public static void Rooms() { WorldBuilder.BuildInside(); Open("Interiors"); foreach (var p in Object.FindObjectsOfType<Place>()) At($"in_{Mathf.RoundToInt(p.transform.position.x / 60)}.jpg", p.transform.position); }
    public static void Reach() { EditorSceneManager.OpenScene("Assets/Scenes/game.unity"); NavMesh.RemoveAllNavMeshData(); NavMesh.AddNavMeshData(UnityEditor.AssetDatabase.LoadAssetAtPath<NavMeshData>("Assets/RPG/Nav/Town.asset")); Debug.Log("[RPG] reach " + NavBake.Dump("nav.txt", new Vector3(204, 4.2f, 165), new Bounds(new Vector3(245, 10, 150), new Vector3(170, 40, 250)), 2)); }
    /// One picture at every spawn, boss, door and person, so new areas can be checked quickly.
    public static void Wild() { foreach (var s in new[] { "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere" }) { Open(s); var tr = Object.FindObjectOfType<Terrain>().terrainData.size; Survey.Top($"top_{s}.jpg", tr.x / 2, tr.z / 2, tr.z / 2 + 5, 1000, 200); int n = 0; foreach (var o in new[] { GameObject.Find(s == "Whisperwood" ? "TownSpawn" : s == "Greenhollow" ? "TownRoad" : s == "Saltcove" ? "Pier" : s == "Suncleft" ? "PassRoad" : s == "Fenmere" ? "WoodRoad" : "ValleyRoad").transform }.Concat(Object.FindObjectsOfType<Door>().Select(d => d.transform)).Concat(Object.FindObjectsOfType<BossSpot>().Select(b => b.transform)).Concat(Object.FindObjectsOfType<Animal>().Take(4).Select(b => b.transform)).Concat(Object.FindObjectsOfType<Pickup>().Take(3).Select(b => b.transform))) At($"wd_{s}_{n++}.jpg", o.position + Vector3.forward * 2); } }
    public static void TownShots() { Open("game"); int n = 0; foreach (var o in Object.FindObjectsOfType<Door>().Select(d => d.transform.position).Concat(new[] { new Vector3(196, 3, 196), new Vector3(211, 4.2f, 167), new Vector3(257, 4.2f, 184), new Vector3(308, 11.5f, 52) })) At($"td_{n++}.jpg", o + Vector3.forward); EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity"); Survey.Shot(Camera.main, "td_title.jpg", 1280, 720); }
    public static void AllShots() { Wild(); TownShots(); }
}
