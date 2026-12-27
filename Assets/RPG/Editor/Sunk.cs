using System.Linq; using RPG; using UnityEngine; using UnityEngine.AI;
/// Finds walkable places where the camera would end up under a hillside, from where the ground is see-through and the world looks torn open, or where a hill hides the player.
public static class Sunk
{
    public static void All()
    {
        string only = System.Environment.GetEnvironmentVariable("RPG_ONLY"); foreach (var s in new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere" })
        {
            if (!string.IsNullOrEmpty(only) && !only.Split(',').Contains(s)) continue; Scout.Open(s); var c = Camera.main; var r = c.GetComponent<CameraRig>(); var from = s == "game" ? new Vector3(204, 4.2f, 165) : GameObject.Find("Player").transform.position; NavMesh.SamplePosition(from, out var f, 6, -1); var v = NavMesh.CalculateTriangulation().vertices; int n = 0, bad = 0; string where = "";
            for (float z = v.Min(p => p.z); z < v.Max(p => p.z); z += 5) for (float x = v.Min(p => p.x); x < v.Max(p => p.x); x += 5) foreach (float y in new[] { 3f, 8, 14, 22, 32 })
                    {
                        if (!NavMesh.SamplePosition(new Vector3(x, y, z), out var h, 4, -1) || new Vector2(h.position.x - x, h.position.z - z).magnitude > 2 || !Zone.Reachable(f.position, h.position)) continue; n++; var q = Quaternion.Euler(CameraRig.Clear(h.position, r.yaw, r.pitch, r.distance * CameraRig.Lens(c), r.height), r.yaw, 0); var at = h.position + Vector3.up * r.height - q * Vector3.forward * r.distance * CameraRig.Lens(c);
                        if (Physics.RaycastAll(new Vector3(at.x, 200, at.z), Vector3.down, 400).Any(k => (k.collider is TerrainCollider || k.collider.name == "Far ground") && k.point.y > at.y)) { bad++; if (bad < 12) where += $" ({h.position.x:0},{h.position.y:0},{h.position.z:0})"; }
                        else if (new[] { .3f, .9f, 1.5f }.All(up => { var o = h.position + Vector3.up * up; return Physics.RaycastAll(o, (at - o).normalized, (at - o).magnitude).Any(k => k.collider is TerrainCollider || k.collider.name == "Far ground"); })) { bad++; if (bad < 12) where += $" hidden ({h.position.x:0},{h.position.y:0},{h.position.z:0})"; }
                        break;
                    }
            Debug.Log($"[RPG] sunk {s}: {(bad == 0 ? "PASS" : "FAIL")} camera under the ground or behind a hill at {bad} of {n} places{where}");
        }
    }
}
