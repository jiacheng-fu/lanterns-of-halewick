using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Walk into it to travel to another scene.
    public class Portal : MonoBehaviour
    {
        public string scene, spawn, label, needs, locked; public float radius = 2.2f; float armed; static readonly List<Portal> all = new List<Portal>();
        void OnEnable() { armed = 0; all.Add(this); } void OnDisable() => all.Remove(this);
        public static bool Near(Vector3 p, float r) => all.Any(a => Vector3.Distance(a.transform.position, p) < r);
        void Update()
        {
            var p = PlayerController.I; if (p == null || Game.I == null || Game.I.Busy) return; var d = p.transform.position - transform.position; d.y = 0;
            if (d.magnitude > radius + 1) armed = 1; else if (armed > 0 && d.magnitude < radius) { armed = 0; if (!string.IsNullOrEmpty(needs) && !Game.I.State.Done(needs)) Game.I.Run(UI.Say(null, null, new[] { locked })); else Game.I.Travel(scene, spawn); }
        }
    }
}
