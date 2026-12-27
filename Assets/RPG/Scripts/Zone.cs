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
        { var p = new NavMeshPath(); return NavMesh.CalculatePath(a, b, NavMesh.AllAreas, p) && p.status == NavMeshPathStatus.PathComplete; }
    }
}
