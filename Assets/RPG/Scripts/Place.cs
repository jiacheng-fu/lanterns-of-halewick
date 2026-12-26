using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Named part of a scene, such as one room, with its own title and music.
    public class Place : MonoBehaviour
    {
        public string title, track; public Vector3 size; static readonly List<Place> all = new List<Place>(); void OnEnable() => all.Add(this); void OnDisable() => all.Remove(this);
        public static Place At(Vector3 p) { foreach (var a in all) { var d = p - a.transform.position; if (Mathf.Abs(d.x) < a.size.x / 2 && Mathf.Abs(d.z) < a.size.z / 2) return a; } return null; }
    }
}
