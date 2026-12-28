using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEngine; using UnityEngine.AI;

/// Finds stairs, bridges and paths that look walkable but cannot be walked on. Run with -executeMethod Walkable.Town
public static class Walkable
{
    static readonly string[] Names = { "stair", "bridge", "step", "pier", "road", "ladder", "dock", "platform", "floor" };
    static string Tag => System.Environment.GetEnvironmentVariable("RPG_TAG") ?? "";
    public static void Town() => Run("game", new Vector3(204, 4.2f, 165), new Rect(122, 30, 200, 294));
    /// The same test for the countryside.
    public static void Wild() { string only = System.Environment.GetEnvironmentVariable("RPG_ONLY"); foreach (var (s, l) in new[] { ("Whisperwood", 260), ("Greenhollow", 260), ("Saltcove", 260), ("Frostpeak", 280), ("Suncleft", 260), ("Fenmere", 220) }.Concat(WorldBuilder.Plots.Select(p => (p.id, p.l)))) if (string.IsNullOrEmpty(only) || only.Split(',').Contains(s)) Run(s, Vector3.zero, new Rect(0, 0, WorldBuilder.PlotOf(s)?.w ?? 220, l)); }
    static void Run(string scene, Vector3 start, Rect area)
    {
        Scout.Open(scene); if (start == Vector3.zero) start = GameObject.Find("Player").transform.position; if (scene == "game" && System.Environment.GetEnvironmentVariable("RPG_REBAKE") != null) { NavMesh.RemoveAllNavMeshData(); NavMesh.AddNavMeshData(WorldBuilder.BakeTown(GameObject.Find("Plane"))); } NavMesh.SamplePosition(start, out var s, 5, NavMesh.AllAreas); var path = new NavMeshPath(); int mask = ~(1 << 2 | 1 << 4); var known = new Dictionary<Vector3Int, bool>();
        bool Walk(Vector3 p) { var k = Vector3Int.RoundToInt(p * 4); if (known.TryGetValue(k, out bool v)) return v; return known[k] = NavMesh.SamplePosition(p, out var h, .7f, NavMesh.AllAreas) && Mathf.Abs(h.position.y - p.y) < .6f && NavMesh.CalculatePath(s.position, h.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete; }
        var sb = new List<string>(); var kinds = Object.FindObjectsOfType<Collider>().Where(c => !(c is TerrainCollider) && !c.isTrigger).GroupBy(c => c.gameObject).Select(g => g.Key).ToList();
        foreach (var g in kinds.Where(g => Names.Any(n => g.name.ToLower().Contains(n) || g.transform.parent && g.transform.parent.name.ToLower().Contains(n))))
        {
            var cs = g.GetComponents<Collider>(); var b = cs[0].bounds; foreach (var c in cs) b.Encapsulate(c.bounds); int top = 0, ok = 0; float lo = 99, hi = -99; float step = Mathf.Max(.4f, Mathf.Max(b.size.x, b.size.z) / 30);
            for (float x = b.min.x + .1f; x < b.max.x; x += step) for (float z = b.min.z + .1f; z < b.max.z; z += step)
                foreach (var h in Physics.RaycastAll(new Vector3(x, b.max.y + .5f, z), Vector3.down, b.size.y + 1, mask, QueryTriggerInteraction.Ignore).Where(h => h.collider.gameObject == g && h.normal.y > .7f).OrderByDescending(h => h.point.y).Take(1))
                { if (Physics.CheckCapsule(h.point + Vector3.up * .75f, h.point + Vector3.up * 1.5f, .2f, mask, QueryTriggerInteraction.Ignore)) continue; top++; if (Walk(h.point)) { ok++; lo = Mathf.Min(lo, h.point.y); hi = Mathf.Max(hi, h.point.y); } }
            sb.Add($"{(top == 0 ? -1 : 100 * ok / top),4}% of {top,4}  {g.name,-26} parent {(g.transform.parent ? g.transform.parent.name : "-"),-22} centre {b.center} size {b.size} walked y {lo:0.0}..{hi:0.0}");
        }
        File.WriteAllLines(Path.Combine(Survey.Out, "walk_" + scene + Tag + ".txt"), sb.OrderBy(l => l)); Debug.Log($"[RPG] walkable {scene}: {sb.Count} stairs, bridges and paths listed");
        // pockets of walkable ground that nothing leads to
        var tri = NavMesh.CalculateTriangulation(); var ids = new Dictionary<Vector3Int, int>(); var up = new List<int>(); int Find(int a) { while (up[a] != a) a = up[a] = up[up[a]]; return a; } int Id(Vector3 v) { var k = Vector3Int.RoundToInt(v * 20); if (!ids.TryGetValue(k, out int i)) { ids[k] = i = up.Count; up.Add(i); } return i; }
        for (int i = 0; i < tri.indices.Length; i += 3) { int a = Id(tri.vertices[tri.indices[i]]), b = Id(tri.vertices[tri.indices[i + 1]]), c = Id(tri.vertices[tri.indices[i + 2]]); up[Find(b)] = Find(a); up[Find(c)] = Find(a); }
        var parts = Enumerable.Range(0, tri.indices.Length / 3).Select(i => new[] { tri.vertices[tri.indices[i * 3]], tri.vertices[tri.indices[i * 3 + 1]], tri.vertices[tri.indices[i * 3 + 2]] }).GroupBy(v => Find(Id(v[0]))).Select(g => (area: g.Sum(v => Vector3.Cross(v[1] - v[0], v[2] - v[0]).magnitude / 2), all: g.SelectMany(v => v).ToList())).OrderByDescending(p => p.area);
        foreach (var p in parts) { var o = p.all[0]; if (p.area < 5 || NavMesh.CalculatePath(s.position, o, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete) continue; float lo = p.all.Min(v => v.y), hi = p.all.Max(v => v.y); Debug.Log($"[RPG] pocket {p.area:0} m2 x {p.all.Min(v => v.x):0}..{p.all.Max(v => v.x):0} z {p.all.Min(v => v.z):0}..{p.all.Max(v => v.z):0} height {lo:0.0}..{hi:0.0}"); }
        // the map: green can be walked, red is open, flat and close in height to where you can walk, but cannot be reached
        var cam = new GameObject("map cam").AddComponent<Camera>(); cam.orthographic = true; cam.transform.SetPositionAndRotation(new Vector3(area.center.x, 120, area.center.y), Quaternion.Euler(90, 0, 0)); cam.orthographicSize = area.height / 2; cam.farClipPlane = 300; int H = 2940, W = Mathf.RoundToInt(H * area.width / area.height); var rt = new RenderTexture(W, H, 24); cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var t = new Texture2D(W, H, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, W, H), 0, 0);
        float px = area.height / H; int cell = 4; for (int i = 0; i < W; i += cell) for (int j = 0; j < H; j += cell)
            {
                var p = new Vector3(area.xMin + i * px, 80, area.yMin + j * px); if (!Physics.Raycast(p, Vector3.down, out var h, 120, mask, QueryTriggerInteraction.Ignore) || h.point.y < 1.1f) continue; bool w = Walk(h.point); if (!w && h.normal.y < .72f) continue; var c = w ? new Color(.1f, 1, .2f) : new Color(1, .1f, .1f);
                for (int a = 0; a < cell; a++) for (int d = 0; d < cell; d++) if (i + a < W && j + d < H) t.SetPixel(i + a, j + d, Color.Lerp(t.GetPixel(i + a, j + d), c, .35f));
            }
        t.Apply(); File.WriteAllBytes(Path.Combine(Survey.Out, "walk_" + scene + Tag + ".jpg"), t.EncodeToJPG(88)); Object.DestroyImmediate(cam.gameObject);
    }
}
