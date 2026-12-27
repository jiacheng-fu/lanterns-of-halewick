using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Keeps a stretch of wilderness stocked with visible enemies, out of sight of the player.
    public class EncounterArea : MonoBehaviour
    {
        public int tier; public Vector3 size = new Vector3(40, 30, 40); public int crowd = 7; readonly List<FieldEnemy> mine = new List<FieldEnemy>(); float next; bool first = true;
        public bool Has(Vector3 p) { var d = p - transform.position; return Mathf.Abs(d.x) <= size.x / 2 && Mathf.Abs(d.z) <= size.z / 2; }
        void Update()
        {
            var p = PlayerController.I; if (!p || Combat.Paused || (next -= Time.deltaTime) > 0) return; next = first ? .05f : 1.4f; mine.RemoveAll(e => !e); var me = p.transform.position;
            foreach (var e in mine) if (!e.Engaged && Vector3.Distance(e.transform.position, me) > 62) Destroy(e.gameObject);
            var near = new Bounds(transform.position, new Vector3(size.x + 70, 200, size.z + 70)); if (!near.Contains(me) || mine.Count >= crowd || Combat.I.Boss) { first = false; return; }
            for (int i = 0; i < 8; i++)
            {
                var o = Random.insideUnitCircle.normalized * Random.Range(first ? 17f : 25f, 46f); var at = me + new Vector3(o.x, 0, o.y); if (!Has(at)) continue; at.y = me.y; if (Physics.Raycast(new Vector3(at.x, 200, at.z), Vector3.down, out var g, 400, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) at.y = g.point.y;
                if (!NavMesh.SamplePosition(at, out var h, 2.5f, NavMesh.AllAreas) || !Zone.Reachable(me, h.position) || Portal.Near(h.position, 13) || Place.At(h.position)) continue; var group = GameData.Encounters[tier]; var ids = group[Random.Range(0, group.Length)]; var b = new Bounds(transform.position, new Vector3(size.x, 400, size.z));
                foreach (var id in ids) { var c = Random.insideUnitCircle * 2.4f; var e = Combat.Spawn(id, h.position + new Vector3(c.x, 0, c.y), b); if (e) mine.Add(e); } return;
            }
            first = false;
        }
        void OnDrawGizmosSelected() { Gizmos.color = new Color(1, 0, 0, .3f); Gizmos.DrawWireCube(transform.position, size); }
    }
}
