using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEngine; using UnityEngine.AI;
/// Finds invisible walls: places where the walkable ground ends although nothing that can be seen stands there and the ground simply carries on.
public static class Walls
{
    public static void All() { string only = System.Environment.GetEnvironmentVariable("RPG_ONLY"); foreach (var s in new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere" }) if (string.IsNullOrEmpty(only) || only.Split(',').Contains(s)) Run(s); }
    static void Run(string scene)
    {
        Scout.Open(scene); var bad = Find(scene, GameObject.Find("Player").transform.position, out int total);
        string Tidy(string n) => System.Text.RegularExpressions.Regex.Replace(n, @"\s*\(\d+\)", ""); File.WriteAllLines(Path.Combine(Survey.Out, $"walls_{scene}.txt"), bad.Select(b => $"{b.p.x:0.0} {b.p.y:0.0} {b.p.z:0.0} {b.d.x:0.0} {b.d.z:0.0} {b.by}"));
        Debug.Log($"[RPG] walls {scene}: {bad.Count} m of {total} m of border have nothing to see: " + string.Join(", ", bad.GroupBy(b => Tidy(b.by)).OrderByDescending(g => g.Count()).Take(22).Select(g => $"{g.Key} {g.Count()} e.g. {g.First().p}")));
    }
    /// The walkable ground is stored in square tiles whose edges do not share corners. Where two tiles meet the way simply goes on, so that is no border.
    static bool Seam(Vector3 p, Vector3 n) => NavMesh.SamplePosition(p - n * .15f, out var a, .8f, NavMesh.AllAreas) && NavMesh.SamplePosition(p + n * .3f, out var b, .8f, NavMesh.AllAreas) && Combat.Flat(b.position - p - n * .3f).magnitude < .06f && !NavMesh.Raycast(a.position, b.position, out _, NavMesh.AllAreas);
    /// Every metre of border without anything to see: the place, the way out and what stops you.
    public static List<(Vector3 p, Vector3 d, string by)> Find(string scene, Vector3 start, out int total)
    {
        NavMesh.SamplePosition(start, out var s0, 6, NavMesh.AllAreas); var tri = NavMesh.CalculateTriangulation(); float sea = -99; foreach (var o in Object.FindObjectsOfType<Transform>()) if (o.name == "Water") sea = o.position.y; if (scene == "game") sea = 1.05f;
        // edges that belong to one triangle only are the border
        var id = new Dictionary<Vector3Int, int>(); int Key(Vector3 p) { var k = Vector3Int.RoundToInt(p * 50); if (!id.TryGetValue(k, out int i)) id[k] = i = id.Count; return i; } var edges = new Dictionary<(int, int), (Vector3 a, Vector3 b, Vector3 c, int n)>();
        for (int i = 0; i < tri.indices.Length; i += 3) for (int k = 0; k < 3; k++) { var a = tri.vertices[tri.indices[i + k]]; var b = tri.vertices[tri.indices[i + (k + 1) % 3]]; var c = tri.vertices[tri.indices[i + (k + 2) % 3]]; int u = Key(a), v = Key(b); var e = u < v ? (u, v) : (v, u); edges[e] = edges.TryGetValue(e, out var old) ? (a, b, c, old.n + 1) : (a, b, c, 1); }
        // what stands there, as colliders of what is drawn
        var solid = Object.FindObjectsOfType<Collider>().Where(c => c.gameObject.layer != 2 && c.gameObject.layer != 4 && !c.isTrigger).ToList(); var drawn = new HashSet<Collider>(); foreach (var r in Object.FindObjectsOfType<MeshRenderer>()) { var f = r.GetComponent<MeshFilter>(); if (!r.enabled || !f || !f.sharedMesh || r.name == "Far hills" || r.sharedMaterial && r.sharedMaterial.renderQueue >= 2900 || r.name.StartsWith("Ground plants")) continue; var c = new GameObject("Drawn " + r.name) { layer = 5 }; c.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation); c.transform.localScale = r.transform.lossyScale; var m = c.AddComponent<MeshCollider>(); m.sharedMesh = f.sharedMesh; drawn.Add(m); }
        Physics.SyncTransforms(); total = 0; int real = ~(1 << 2 | 1 << 4 | 1 << 5); var bad = new List<(Vector3 p, Vector3 d, string by)>(); var buffer = new Collider[256];
        foreach (var e in edges.Values.Where(e => e.n == 1))
        {
            var dir = e.b - e.a; float len = Combat.Flat(dir).magnitude; if (len < .05f) continue; var inward = e.c - e.a; var normal = Vector3.Cross(Vector3.up, dir).normalized; if (Vector3.Dot(normal, inward) > 0) normal = -normal;
            for (float t = .5f; t < len; t += 1)
            {
                var p = Vector3.Lerp(e.a, e.b, t / len); if (NavMesh.SamplePosition(p - normal * .12f, out var on, 4.5f, NavMesh.AllAreas) && Combat.Flat(on.position - p).magnitude < .3f) p.y = on.position.y;   // long edges cut straight through hills
                if (Seam(p, normal)) continue; total++; if (Physics.Raycast(p + Vector3.up * 1.2f, Vector3.down, out var g0, 2.6f, real, QueryTriggerInteraction.Ignore)) p.y = g0.point.y; bool open = true; float y = p.y;
                for (float q = .3f; q <= 1.25f && open; q += .3f) { if (!Physics.Raycast(p + normal * q + Vector3.up * 1.2f, Vector3.down, out var g, 2.4f, real | 1 << 5, QueryTriggerInteraction.Ignore) || Mathf.Abs(g.point.y - y) > .32f || g.point.y < sea + .12f || g.normal.y < .77f) open = false; else y = g.point.y; }
                if (!open) continue; var mid = p + normal * .65f; if (Physics.CheckCapsule(mid + Vector3.up * .55f, mid + Vector3.up * 1.3f, .5f, 1 << 5)) continue; if (!Zone.Reachable(s0.position, p - normal * .1f)) continue;
                int n = Physics.OverlapCapsuleNonAlloc(mid + Vector3.up * .5f, mid + Vector3.up * 1.4f, .5f, buffer, real, QueryTriggerInteraction.Ignore); var by = buffer.Take(n).FirstOrDefault(c => !(c is TerrainCollider)); bad.Add((p, normal, by ? Veil.Root(by.transform).name + "/" + by.name : "area limit"));
            }
        }
        foreach (var d in drawn) Object.DestroyImmediate(d.gameObject); Physics.SyncTransforms(); return bad;
    }
}
