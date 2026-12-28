using System.Linq; using RPG; using UnityEngine; using UnityEngine.AI;
/// The player's view on an even grid over all the ground that can be walked, for every hour that is asked for, to look through as sheets.
/// RPG_ONLY=scene,scene RPG_GAP=15 RPG_HOURS=13,18.6,23 RPG_BOX=x0,z0,x1,z1 (per scene, with ; between)
public static class Eye
{
    /// Sun, air and lamps as they are at that hour. Scout only sets the colour of the rays, so its pictures are all of midday.
    static void Clock(float h) { var d = Object.FindObjectOfType<DayNight>(); if (!d) return; if (at != d) { at = d; typeof(DayNight).GetMethod("Awake", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(d, null); } d.Show(h); foreach (var c in Object.FindObjectsOfType<StrandColony>()) c.Place(); foreach (var p in Object.FindObjectsOfType<ParticleSystem>()) p.Simulate(6, true, true); }
    /// The same view of single places, walkable or not. RPG_ONLY=scene RPG_AT=x,y,z;x,y,z RPG_HOURS=13,23
    public static void Spots() { string s = System.Environment.GetEnvironmentVariable("RPG_ONLY"); Scout.Open(s); foreach (var hour in System.Environment.GetEnvironmentVariable("RPG_HOURS").Split(',')) { Clock(float.Parse(hour)); System.Environment.SetEnvironmentVariable("RPG_HOUR", hour); foreach (var t in System.Environment.GetEnvironmentVariable("RPG_AT").Split(';')) { var q = t.Split(',').Select(float.Parse).ToArray(); Scout.At($"spot_{s}_{hour}_{q[0]:000}_{q[2]:000}.jpg", new Vector3(q[0], q[1], q[2])); } } }
    static DayNight at;
    public static void Grid()
    {
        string Env(string n, string or) => string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable(n)) ? or : System.Environment.GetEnvironmentVariable(n); float gap = float.Parse(Env("RPG_GAP", "15")); var box = Env("RPG_BOX", "").Split(';'); int nth = 0;
        foreach (var s in Env("RPG_ONLY", "LongStrand").Split(','))
        {
            Scout.Open(s); var tri = NavMesh.CalculateTriangulation().vertices; var from = GameObject.Find("Player").transform.position; NavMesh.SamplePosition(from, out var f, 6, -1); var b = nth < box.Length && box[nth] != "" ? box[nth].Split(',').Select(float.Parse).ToArray() : new[] { tri.Min(p => p.x), tri.Min(p => p.z), tri.Max(p => p.x), tri.Max(p => p.z) }; nth++; var spots = new System.Collections.Generic.List<Vector3>();
            for (float z = b[3] - 4; z > b[1]; z -= gap) for (float x = b[0] + 3; x < b[2]; x += gap) foreach (float y in new[] { 5.5f, 9, 3, 14, 22 }) if (NavMesh.SamplePosition(new Vector3(x, y, z), out var h, 5, -1) && new Vector2(h.position.x - x, h.position.z - z).magnitude < 3 && Zone.Reachable(f.position, h.position)) { spots.Add(h.position); break; }
            foreach (var hour in Env("RPG_HOURS", "13").Split(',')) { Clock(float.Parse(hour)); System.Environment.SetEnvironmentVariable("RPG_HOUR", hour); foreach (var p in spots) Scout.At($"eye_{s}_{hour}_{Mathf.RoundToInt(p.x):000}_{Mathf.RoundToInt(p.z):000}.jpg", p); }
            Debug.Log($"[RPG] eye {s}: {spots.Count} places");
        }
    }
}
