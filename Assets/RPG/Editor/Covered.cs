using System.Collections.Generic; using System.Linq; using RPG; using UnityEngine; using UnityEngine.AI;

/// Stands on every walkable spot and compares what is really drawn in front of the player with what the camera would fade. -executeMethod Covered.All
public static class Covered
{
    public static void All() { string only = System.Environment.GetEnvironmentVariable("RPG_ONLY"); foreach (var s in new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere" }) if (string.IsNullOrEmpty(only) || only.Split(',').Contains(s)) Run(s); }
    static void Run(string scene)
    {
        Scout.Open(scene); var cam = Camera.main; var rig = cam.GetComponent<CameraRig>(); cam.aspect = 16 / 9f; var start = GameObject.Find("Player").transform.position; NavMesh.SamplePosition(start, out var s, 5, NavMesh.AllAreas); var tri = NavMesh.CalculateTriangulation().vertices; float x0 = tri.Min(v => v.x), x1 = tri.Max(v => v.x), z0 = tri.Min(v => v.z), z1 = tri.Max(v => v.z);
        var spots = new List<(Vector3 p, HashSet<Renderer> fade)>(); var angle = new Dictionary<Vector3, float>(); float step = scene == "game" ? 1.6f : 3f;
        for (float x = x0; x < x1; x += step) for (float z = z0; z < z1; z += step) foreach (float y in new[] { 2f, 4.2f, 6.8f, 10, 14, 19, 25 }) { if (!NavMesh.SamplePosition(new Vector3(x, y, z), out var h, 2.6f, NavMesh.AllAreas) || new Vector2(h.position.x - x, h.position.z - z).magnitude > .3f || spots.Any(o => (o.p - h.position).sqrMagnitude < .5f) || !Zone.Reachable(s.position, h.position)) continue; Aim(h.position); spots.Add((h.position, new HashSet<Renderer>(Veil.Blockers(h.position, cam)))); }
        void Aim(Vector3 p) { if (!angle.TryGetValue(p, out var a)) angle[p] = a = CameraRig.Clear(p, rig.yaw, rig.pitch, rig.distance * CameraRig.Lens(cam), rig.height); var q = Quaternion.Euler(a, rig.yaw, 0); cam.transform.SetPositionAndRotation(p + Vector3.up * rig.height - q * Vector3.forward * rig.distance * CameraRig.Lens(cam), q); }
        // the drawn shapes, as colliders of their own
        var owner = new Dictionary<Collider, Renderer>(); foreach (var c in Object.FindObjectsOfType<Collider>()) if (!(c is TerrainCollider)) c.enabled = false; var low = new HashSet<Renderer>(Object.FindObjectsOfType<LODGroup>().SelectMany(g => g.GetLODs().Skip(1).SelectMany(l => l.renderers)));
        foreach (var r in Object.FindObjectsOfType<MeshRenderer>()) { var f = r.GetComponent<MeshFilter>(); if (!r.enabled || low.Contains(r) || !f || !f.sharedMesh || f.sharedMesh.vertexCount > 60000 || r.sharedMaterial && r.sharedMaterial.renderQueue >= 2900) continue; var c = r.gameObject.AddComponent<MeshCollider>(); c.sharedMesh = f.sharedMesh; owner[c] = r; }
        Physics.SyncTransforms(); int bad = 0, covered = 0; var who = new Dictionary<string, (int n, Vector3 at)>();
        foreach (var (p, fade) in spots)
        {
            Aim(p); var side = cam.transform.right * .4f; var names = new List<string>(); bool all = true, any = true;
            foreach (var to in new[] { p + Vector3.up * .7f, p + Vector3.up * 1.4f, p + Vector3.up + side, p + Vector3.up - side })
            {
                var d = to - cam.transform.position; var hits = Physics.RaycastAll(cam.transform.position, d.normalized, d.magnitude - .5f).Where(k => owner.ContainsKey(k.collider)).ToList(); any &= hits.Count > 0; var left = hits.FirstOrDefault(k => !fade.Contains(owner[k.collider])); if (left.collider == null) { all = false; break; }
                var t = left.collider.transform; string path = t.name; while (t.parent) { t = t.parent; path = t.name + "/" + path; } names.Add(path);
            }
            if (any) covered++; if (!all) continue; bad++; var key = names.GroupBy(n => n).OrderByDescending(g => g.Count()).First().Key; who.TryGetValue(key, out var w); who[key] = (w.n + 1, p);
        }
        Debug.Log($"[RPG] {(bad == 0 ? "PASS" : "FAIL")} covered {scene}: {spots.Count} spots, {covered} behind something, {bad} where it does not fade"); foreach (var k in who.OrderByDescending(k => k.Value.n).Take(25)) Debug.Log($"[RPG]    {k.Value.n}x {k.Key} e.g. {k.Value.at}");
    }
}
