using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// One per playable scene: the baked walkable area, spawn point, music and name.
    public class Zone : MonoBehaviour
    {
        public string id = "game", title = "Port Halewick", track = "town", ambience; public bool outdoors = true; public NavMeshData navMesh; public Transform defaultSpawn;
        NavMeshDataInstance inst;
        void OnEnable() { if (navMesh != null) inst = NavMesh.AddNavMeshData(navMesh); }
        void OnDisable() { inst.Remove(); }
        void Start() { foreach (var t in FindObjectsOfType<TMPro.TextMeshPro>()) if (t.name == "Gate name") t.font = UI.Head; }   // painted boards use the same lettering as the rest of the game
        public static bool Snap(Vector3 p, float r, out Vector3 hit)
        { bool ok = NavMesh.SamplePosition(p, out var h, r, NavMesh.AllAreas); hit = ok ? h.position : p; return ok; }
        /// True when a walker can go straight or around from a to b.
        public static bool Reachable(Vector3 a, Vector3 b)
            => Route(a, b, null);
        static NavMeshPath leg;
        /// The way from a to b. The path search gives up on very long ways, so it is carried on from where it stopped.
        public static bool Route(Vector3 a, Vector3 b, System.Collections.Generic.List<Vector3> way)
        {
            if (leg == null) leg = new NavMeshPath(); way?.Clear(); for (int hop = 0; hop < 4; hop++)
            {
                if (!NavMesh.CalculatePath(a, b, NavMesh.AllAreas, leg) || leg.status == NavMeshPathStatus.PathInvalid) return false; var c = leg.corners; if (way != null) for (int i = hop == 0 ? 0 : 1; i < c.Length; i++) way.Add(c[i]);
                if (leg.status == NavMeshPathStatus.PathComplete) return true; if (c.Length < 2 || (c[c.Length - 1] - a).sqrMagnitude < 4) return false; a = c[c.Length - 1];
            }
            return false;
        }
    }
}
