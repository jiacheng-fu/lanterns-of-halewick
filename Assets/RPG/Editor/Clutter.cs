using System.Collections.Generic; using System.Globalization; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using UnityEngine.AI;

/// Finds small things that shut a lane, a stair or a bridge, or leave too little room to get past. What it finds goes on a list, and the builder leaves those things out the next time.
public static class Clutter
{
    public const string List = "Assets/RPG/Editor/clutter.txt"; static readonly string[] Small = { "Fishnet", "Barrel", "Crate", "Cargo", "Bench", "Cart", "Trunk", "Garbage", "Trough", "Signboard", "Well", "Stall", "Lamp", "Rock", "Keep block", "Shovel", "Boat" };
    static Dictionary<string, List<Vector2>> known; static float Num(string s) => float.Parse(s, CultureInfo.InvariantCulture);
    public static bool Banned(string scene, float x, float z, float r = .7f)
    {
        if (known == null) { known = new Dictionary<string, List<Vector2>>(); if (File.Exists(List)) foreach (var l in File.ReadAllLines(List)) { var a = l.Split(' '); if (a.Length < 3) continue; if (!known.TryGetValue(a[0], out var k)) known[a[0]] = k = new List<Vector2>(); k.Add(new Vector2(Num(a[1]), Num(a[2]))); } }
        return known.TryGetValue(scene, out var all) && all.Any(p => (p - new Vector2(x, z)).sqrMagnitude < r * r);
    }
    /// Puts away the loose things on the list, before the walkable ground is measured.
    public static void Clear()
    {
        string s = Object.FindObjectOfType<Zone>().id; int n = 0;   // the scene has no name yet while it is being built
         foreach (var t in Object.FindObjectsOfType<Transform>()) { var g = t.gameObject; if (g.name == "Keep block" || !Small.Any(k => g.name.StartsWith(k)) || t.parent && Small.Any(k => t.parent.name.StartsWith(k)) || !Banned(s, t.position.x, t.position.z, .45f)) continue; g.SetActive(false); n++; } if (n > 0) Debug.Log($"[RPG] {s}: {n} things cleared out of the way");
    }
    static float Around(Vector3 a, Vector3 b, NavMeshPath path) { if (!NavMesh.CalculatePath(a, b, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete) return 999; var c = path.corners; float n = 0; for (int i = 1; i < c.Length; i++) n += (c[i] - c[i - 1]).magnitude; return n; }
    /// Everything small and solid in the loaded scene that is in the way, and why.
    public static List<(GameObject g, Vector3 at, string why)> Find(Vector3 home)
    {
        var bad = new List<(GameObject, Vector3, string)>(); var path = new NavMeshPath(); var seen = new HashSet<GameObject>(); const int N = 20;
        foreach (var c in Object.FindObjectsOfType<Collider>())
        {
            if (c is TerrainCollider || c.isTrigger) continue; var g = PrefabUtility.GetOutermostPrefabInstanceRoot(c.gameObject); if (!g) g = c.gameObject; if (!Small.Any(n => g.name.StartsWith(n)) || !seen.Add(g)) continue;
            var cs = g.GetComponentsInChildren<Collider>().Where(x => !x.isTrigger).ToList(); var b = cs[0].bounds; foreach (var x in cs) b.Encapsulate(x.bounds); if (Mathf.Max(b.size.x, b.size.z) > 4.6f || b.size.y > 7) continue; var at = new Vector3(b.center.x, b.min.y + .2f, b.center.z);
            // twenty places round it: which of them can be stood on?
            var on = new Vector3?[N]; for (int i = 0; i < N; i++) { var d = Quaternion.Euler(0, i * 360f / N, 0) * Vector3.forward; var p = at + new Vector3(d.x * (b.extents.x + .62f), 0, d.z * (b.extents.z + .62f)); if (NavMesh.SamplePosition(p, out var h, .8f, NavMesh.AllAreas) && Combat.Flat(h.position - p).magnitude < .3f) on[i] = h.position; }
            int none = System.Array.FindIndex(on, o => !o.HasValue); if (none < 0 || on.Count(o => o.HasValue) < 2) continue; var runs = new List<List<Vector3>>(); bool going = false;
            for (int i = 1; i <= N; i++) { var o = on[(none + i) % N]; if (o.HasValue) { if (!going) runs.Add(new List<Vector3>()); runs[runs.Count - 1].Add(o.Value); } going = o.HasValue; }
            // only sides with real ground beyond them count, not the slit between a lamp and a wall; and a length of fence is meant to be in the way
            if (g.name == "Keep block" && Physics.OverlapBox(b.center, b.extents + new Vector3(.5f, 0, .5f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore).Count(x => x.gameObject != g && x.name == "Keep block") > 1) continue;
            runs.RemoveAll(r => { var m = r[r.Count / 2]; var o = Combat.Flat(m - at).normalized; bool joined = Zone.Reachable(home, m); int far = 0; for (int q = 0; q < 24; q++) { var e = m + Quaternion.Euler(0, q * 15, 0) * o * (joined ? 1.7f : 2.6f); if (!NavMesh.Raycast(m, e, out _, NavMesh.AllAreas)) far++; } return far < (joined ? 3 : 9); }); if (runs.Count == 0) continue;
            if (!runs.Any(r => Zone.Reachable(home, r[0]))) continue; string why = null; float size = Mathf.Max(b.size.x, b.size.z);
            for (int i = 0; i < runs.Count && why == null; i++) for (int j = i + 1; j < runs.Count && why == null; j++) { float far = Around(runs[i][runs[i].Count / 2], runs[j][runs[j].Count / 2], path); if (far > size * 2 + 5) why = far > 900 ? "shuts" : $"detour{far:0}"; }
            foreach (var r in runs) if (why == null && r.Count >= 6) { var m = r[r.Count / 2]; var o = Combat.Flat(m - at).normalized; if (NavMesh.Raycast(m, m + o * 2, out var hit, NavMesh.AllAreas) && hit.distance < .35f) why = "tight"; }
            if (why != null) bad.Add((g, at, why));
        }
        return bad;
    }
    public static void All()
    {
        string only = System.Environment.GetEnvironmentVariable("RPG_ONLY"); bool write = System.Environment.GetEnvironmentVariable("RPG_LIST") != null; var lines = File.Exists(List) ? File.ReadAllLines(List).ToList() : new List<string>();
        foreach (var s in new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere" })
        {
            if (!string.IsNullOrEmpty(only) && !only.Split(',').Contains(s)) continue; Scout.Open(s); var bad = Find(s == "game" ? new Vector3(204, 4.2f, 165) : GameObject.Find("Player").transform.position);
            foreach (var (g, at, why) in bad.OrderBy(b => b.why)) { var p = g.name == "Keep block" ? at : g.transform.position; Debug.Log($"[RPG] clutter {s} {why}: {g.name} at {at.x:0.0} {at.y:0.0} {at.z:0.0}"); lines.Add(string.Format(CultureInfo.InvariantCulture, "{0} {1:0.00} {2:0.00} {3} {4}", s, p.x, p.z, g.name.Replace(' ', '_'), why)); }
            Debug.Log($"[RPG] clutter {s}: {bad.Count} things in the way");
        }
        if (write) File.WriteAllLines(List, lines.Distinct());
    }
}
