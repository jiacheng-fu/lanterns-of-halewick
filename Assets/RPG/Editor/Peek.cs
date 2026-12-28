using System.Linq; using RPG; using UnityEngine;
/// Several checks and pictures in one start of the editor. RPG_DO="Clutter.All;Covered.All;Peek.Rooms"
public static class Peek
{
    public static void Run()
    {
        foreach (var d in System.Environment.GetEnvironmentVariable("RPG_DO").Split(';')) { var a = d.Split('.'); var t = System.Diagnostics.Stopwatch.StartNew(); Debug.Log("[RPG] === " + d); try { typeof(Peek).Assembly.GetType(a[0]).GetMethod(a[1], System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static).Invoke(null, null); } catch (System.Exception e) { Debug.LogError("[RPG] " + d + " broke: " + e); } Debug.Log($"[RPG] === {d} took {t.Elapsed.TotalSeconds:0} s"); }
    }
    /// What stands near these places. RPG_ONLY=scene RPG_NEAR=x,z;x,z
    public static void Near() { Scout.Open(System.Environment.GetEnvironmentVariable("RPG_ONLY").Split(',')[0]); foreach (var s in System.Environment.GetEnvironmentVariable("RPG_NEAR").Split(';')) { var a = s.Split(',').Select(float.Parse).ToArray(); var seen = Object.FindObjectsOfType<Renderer>().Cast<Component>().Concat(Object.FindObjectsOfType<Collider>()).Select(c => (c, b: c is Renderer r ? r.bounds : ((Collider)c).bounds)).Where(o => !(o.c is TerrainCollider) && o.b.size.x < 14 && o.b.SqrDistance(new Vector3(a[0], o.b.center.y, a[1])) < 6.25f).Select(o => { string n = o.c.name; for (var t = o.c.transform.parent; t && t.parent; t = t.parent) n = t.name + "/" + n; return $"{n} {o.c.GetType().Name} {o.b.center} {o.b.size}"; }).Distinct().OrderBy(x => x); Debug.Log($"[RPG] near {s}:\n  " + string.Join("\n  ", seen)); } }
    /// What stands taller than the knee between the camera and each lord.
    public static void Stages()
    {
        foreach (var s in System.Environment.GetEnvironmentVariable("RPG_ONLY").Split((char)44)) { if (s == "Interiors") continue; Scout.Open(s); foreach (var b in Object.FindObjectsOfType<BossSpot>()) { var o = b.transform.position; var hits = new System.Collections.Generic.Dictionary<string, (int n, Vector3 at, float top)>(); foreach (var f in Object.FindObjectsOfType<MeshFilter>()) { var r = f.GetComponent<Renderer>(); if (!f.sharedMesh || !r || !r.enabled || !r.bounds.Intersects(new Bounds(o + new Vector3(0, 2, 4), new Vector3(8, 3, 6)))) continue; foreach (var v in f.sharedMesh.vertices) { var p = f.transform.TransformPoint(v) - o; if (Mathf.Abs(p.x) > 4 || p.z < 1 || p.z > 7 || p.y < .75f || p.y > 5) continue; string n = f.name + " " + Mathf.RoundToInt(p.x / 1.5f) + " " + Mathf.RoundToInt(p.z / 1.5f); hits.TryGetValue(n, out var h); hits[n] = (h.n + 1, p, Mathf.Max(h.top, p.y)); } } Scout.At($"stage_{s}_{b.flag}.jpg", o + Vector3.forward * 6.5f); Debug.Log($"[RPG] stage {s} {b.speaker} {o}: {hits.Count} in the way " + string.Join("; ", hits.Take(14).Select(h => $"{h.Key} top {h.Value.top:0.0}"))); } }
    }
    /// Every room as the player sees it: just inside the door, and from the middle.
    public static void Rooms()
    {
        Scout.Open("Interiors"); var only = System.Environment.GetEnvironmentVariable("RPG_ROOMS"); foreach (var p in Object.FindObjectsOfType<Place>())
        {
            int n = Mathf.RoundToInt(p.transform.position.x / 60); if (!string.IsNullOrEmpty(only) && !only.Split(',').Contains(n.ToString())) continue; float d = p.size.z - 6; Vector3 At(float z) => p.transform.TransformPoint(0, 0, z);
            Scout.At($"in_{n:00}_a.jpg", At(-d / 2 + 2.6f)); Scout.At($"in_{n:00}_b.jpg", At(0)); Debug.Log($"[RPG] room {n} {p.title} lights {p.GetComponentsInChildren<Light>().Length}");
        }
    }
}
