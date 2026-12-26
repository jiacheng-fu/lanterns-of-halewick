using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Walk into it to travel to another scene.
    public class Portal : MonoBehaviour
    {
        public string scene, spawn, label; public float radius = 2.2f; float armed;
        void OnEnable() => armed = 0;
        void Update()
        {
            var p = PlayerController.I; if (p == null || Game.I == null || Game.I.Busy) return;
            var d = p.transform.position - transform.position; d.y = 0;
            if (d.magnitude > radius + 1) armed = 1;
            else if (armed > 0 && d.magnitude < radius) Game.I.Travel(scene, spawn);
        }
    }
}
