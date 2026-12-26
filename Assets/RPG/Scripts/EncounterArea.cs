using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Area where random battles happen.
    public class EncounterArea : MonoBehaviour
    {
        public int tier; public Vector3 size = new Vector3(40, 30, 40); float next = -1;
        void Update()
        {
            var p = PlayerController.I; if (p == null || Game.I == null || Game.I.Busy) return;
            var d = p.transform.position - transform.position;
            if (Mathf.Abs(d.x) > size.x / 2 || Mathf.Abs(d.z) > size.z / 2) { next = -1; return; }
            if (next < 0) next = p.DistanceWalked + Random.Range(22f, 48f);
            if (p.DistanceWalked < next) return;
            next = p.DistanceWalked + Random.Range(28f, 60f);
            var g = GameData.Encounters[tier]; Game.I.StartBattle(g[Random.Range(0, g.Length)], null);
        }
        void OnDrawGizmosSelected() { Gizmos.color = new Color(1, 0, 0, .3f); Gizmos.DrawWireCube(transform.position, size); }
    }
}
