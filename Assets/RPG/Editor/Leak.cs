using System.Linq; using RPG; using UnityEngine; using UnityEngine.AI;
/// The way on foot from where a land begins to a place that ought to be out of reach. RPG_SPOTS="scene:x,z;…"
public static class Leak
{
    public static void All()
    {
        string open = null; foreach (var one in System.Environment.GetEnvironmentVariable("RPG_SPOTS").Split(';'))
        {
            var a = one.Split(':'); if (a[0] != open) Scout.Open(open = a[0]); var v = a[1].Split(',').Select(float.Parse).ToArray(); var p = new Vector3(v[0], Terrain.activeTerrain.SampleHeight(new Vector3(v[0], 0, v[1])), v[1]);
            NavMesh.SamplePosition(GameObject.Find("Player").transform.position, out var s, 6, -1); if (!NavMesh.SamplePosition(p, out var t, 2, -1)) { Debug.Log($"[RPG] leak {one}: no ground to walk on"); continue; }
            var way = new NavMeshPath(); NavMesh.CalculatePath(s.position, t.position, -1, way); Debug.Log($"[RPG] leak {one}: {way.status} reachable {Zone.Reachable(s.position, t.position)}: " + string.Join(" ", way.corners.Reverse().Take(14).Select(c => $"({c.x:0.0},{c.z:0.0})")));
        }
    }
}
