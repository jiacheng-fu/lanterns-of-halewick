using System.Linq; using RPG; using UnityEditor; using UnityEngine; using UnityEngine.AI; using UnityEngine.SceneManagement;
/// Checks that the walkable area lies on real ground everywhere. Where it does not, people sink through bridges or float.
public static class Footing
{
    public static void All()
    {
        int fails = 0; foreach (var scene in new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere", "Interiors" })
        {
            Scout.Open(scene); Physics.SyncTransforms(); Random.InitState(5); int n = 0, off = 0; string where = ""; var t = NavMesh.CalculateTriangulation();
            var from = scene == "game" ? new Vector3(204, 4.2f, 165) : GameObject.Find("Player").transform.position; if (NavMesh.SamplePosition(from, out var start, 6, NavMesh.AllAreas)) from = start.position;
            for (int i = 0; i < t.indices.Length; i += 3)
            {
                Vector3 a = t.vertices[t.indices[i]], b = t.vertices[t.indices[i + 1]], c = t.vertices[t.indices[i + 2]]; int m = (int)Mathf.Clamp(Vector3.Cross(b - a, c - a).magnitude * 2, 1, 200);
                for (int k = 0; k < m; k++)
                {
                    float u = Random.value, v = Random.value; if (u + v > 1) { u = 1 - u; v = 1 - v; } var p = a + (b - a) * u + (c - a) * v;
                    if (!NavMesh.SamplePosition(p, out var h, 3, NavMesh.AllAreas) || new Vector2(h.position.x - p.x, h.position.z - p.z).magnitude > .1f) continue; n++;
                    float gap = Physics.RaycastAll(h.position + Vector3.up * 30, Vector3.down, 60, ~(1 << 4), QueryTriggerInteraction.Ignore).Where(q => q.normal.y > .55f && !(q.collider.transform.parent && q.collider.transform.parent.name == "Veil shapes")).Select(q => Mathf.Abs(q.point.y - h.position.y)).DefaultIfEmpty(99).Min();
                    if (gap > .7f && Zone.Reachable(from, h.position)) { off++; if (where.Length < 400) where += $" {h.position:0.0} by {gap:0.0}"; }
                }
            }
            int lit = 0, far = 0, cut = 0; var way = new NavMeshPath();
            for (int i = 0; i < t.indices.Length; i += 3 * Mathf.Max(1, t.indices.Length / 3 / 1500))
            {   // a place that two hops reach but one does not is one the path search gave up on. Zone.Route carries on from there, so a few are fine
                var goal = (t.vertices[t.indices[i]] + t.vertices[t.indices[i + 1]] + t.vertices[t.indices[i + 2]]) / 3; far++; NavMesh.CalculatePath(from, goal, NavMesh.AllAreas, way); if (way.status != NavMeshPathStatus.PathPartial) continue;
                var stop = way.corners.Last(); NavMesh.CalculatePath(stop, goal, NavMesh.AllAreas, way); if (way.status == NavMeshPathStatus.PathComplete) cut++;
            }
            where = $" [{t.indices.Length / 3} pieces, {100f * cut / far:0.0}% of paths give up]" + where; foreach (var f in Object.FindObjectsOfType<ParticleSystem>().Where(f => f.name == "Fire"))
            {
                var p = f.transform.position; if (!NavMesh.SamplePosition(p, out var h, 1, NavMesh.AllAreas) || Mathf.Abs(h.position.y - p.y) > .9f || new Vector2(h.position.x - p.x, h.position.z - p.z).magnitude > .25f || !Zone.Reachable(from, h.position)) continue; lit++; where += $" IN THE FIRE {p:0.0}";
            }
            bool ok = n > 100 && lit == 0 && cut * 25 <= far && off * 10000 <= n * 2; if (!ok) fails++; Debug.Log($"[RPG] footing {scene}: {(ok ? "PASS" : "FAIL")} {off} of {n} points off the ground{where}");
        }
        Debug.Log($"[RPG] footing: {fails} failures"); EditorApplication.Exit(fails > 0 ? 1 : 0);
    }
}
