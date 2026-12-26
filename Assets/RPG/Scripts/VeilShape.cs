using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// The true drawn shape of a piece of scenery, for the camera only: many houses have no collision on their upper floors and roofs. Everything else ignores this layer.
    public class VeilShape : MonoBehaviour
    {
        public Transform owner; static readonly Dictionary<Collider, Transform> all = new Dictionary<Collider, Transform>(); Collider mine;
        void OnEnable() { mine = GetComponent<Collider>(); if (mine && owner) all[mine] = owner; } void OnDisable() { if (mine) all.Remove(mine); }
        public static Transform Owner(Collider c) => all.TryGetValue(c, out var t) ? t : Application.isPlaying ? null : c.TryGetComponent<VeilShape>(out var s) ? s.owner : null;
    }
}
