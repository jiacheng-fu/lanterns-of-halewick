using System.Linq; using RPG; using UnityEngine; using UnityEngine.AI;
/// The player's view of named places at named hours, and how many triangles stand in each: for looking at the same ground before and after.
/// RPG_SPOTS="scene:x,z;scene:x,z" RPG_HOURS=13,23 RPG_OUT=folder
public static class GroundShots
{
    static void Clock(DayNight d, float h) { if (d) { typeof(DayNight).GetMethod("Awake", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(d, null); d.Show(h); } foreach (var c in Object.FindObjectsOfType<StrandColony>()) c.Place(); foreach (var p in Object.FindObjectsOfType<ParticleSystem>()) p.Simulate(6, true, true); }
    public static void All()
    {
        var hours = (System.Environment.GetEnvironmentVariable("RPG_HOURS") ?? "13").Split(','); foreach (var land in System.Environment.GetEnvironmentVariable("RPG_SPOTS").Split(';').Select(s => s.Trim().Split(':')).Where(a => a.Length == 2).GroupBy(a => a[0]))
        {
            Scout.Open(land.Key); var day = Object.FindObjectOfType<DayNight>(); var all = Object.FindObjectsOfType<MeshFilter>().Where(m => m.sharedMesh && m.GetComponent<MeshRenderer>() && m.GetComponent<MeshRenderer>().enabled).Select(m => (m.GetComponent<MeshRenderer>().bounds, n: Enumerable.Range(0, m.sharedMesh.subMeshCount).Sum(i => (long)m.sharedMesh.GetIndexCount(i)) / 3)).ToList(); long most = 0;
            foreach (var h in hours) { Clock(day, float.Parse(h)); System.Environment.SetEnvironmentVariable("RPG_HOUR", h); foreach (var a in land) { var v = a[1].Split(',').Select(float.Parse).ToArray(); var p = new Vector3(v[0], 0, v[1]); p.y = Terrain.activeTerrain.SampleHeight(p); if (NavMesh.SamplePosition(p + Vector3.up * .3f, out var q, 3, -1)) p = q.position; Scout.At($"g_{land.Key}_{h}_{v[0]:000}_{v[1]:000}.jpg", p); var f = GeometryUtility.CalculateFrustumPlanes(Camera.main); long n = all.Where(m => GeometryUtility.TestPlanesAABB(f, m.bounds)).Sum(m => m.n); most = System.Math.Max(most, n); if (h == hours[0]) Debug.Log($"[RPG] ground {land.Key} {v[0]},{v[1]}: {n / 1000} thousand triangles"); } }
            Debug.Log($"[RPG] ground {land.Key}: worst view {most / 1000} thousand triangles");
        }
    }
}
