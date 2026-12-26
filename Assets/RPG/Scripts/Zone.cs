using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// One per playable scene: the baked walkable area, spawn points and danger level.
    public class Zone : MonoBehaviour
    {
        public string id = "Town", title = "Port Halewick"; public NavMeshData navMesh;
        public Transform defaultSpawn; public AudioClip music;
        NavMeshDataInstance inst;
        void OnEnable() { if (navMesh != null) inst = NavMesh.AddNavMeshData(navMesh); }
        void OnDisable() { inst.Remove(); }
        public static bool Snap(Vector3 p, float r, out Vector3 hit)
        { bool ok = NavMesh.SamplePosition(p, out var h, r, NavMesh.AllAreas); hit = ok ? h.position : p; return ok; }
        /// True when a walker can go straight or around from a to b.
        public static bool Reachable(Vector3 a, Vector3 b)
        { var p = new NavMeshPath(); return NavMesh.CalculatePath(a, b, NavMesh.AllAreas, p) && p.status == NavMeshPathStatus.PathComplete; }
    }
}
