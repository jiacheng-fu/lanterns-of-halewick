using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace RPG
{
    /// Fixed-angle follow camera. Scenery standing between the camera and the player is hidden but keeps its shadow.
    public class CameraRig : MonoBehaviour
    {
        public static CameraRig I; public float yaw = 180, pitch = 33, distance = 19, height = 1.1f, smooth = 7;
        Vector3 focus; float check; readonly Dictionary<Renderer, ShadowCastingMode> hidden = new Dictionary<Renderer, ShadowCastingMode>();
        void Awake() => I = this;
        public void Snap() { if (PlayerController.I) focus = PlayerController.I.transform.position; Place(); check = 0; }
        void LateUpdate()
        {
            if (PlayerController.I == null) return;
            focus = Vector3.Lerp(focus, PlayerController.I.transform.position, 1 - Mathf.Exp(-smooth * Time.deltaTime)); Place();
            if ((check -= Time.deltaTime) > 0) return; check = .12f;
            var now = new HashSet<Renderer>(Blockers(focus, transform.position));
            foreach (var r in hidden.Keys.Where(r => r == null || !now.Contains(r)).ToList()) { if (r) r.shadowCastingMode = hidden[r]; hidden.Remove(r); }
            foreach (var r in now) if (!hidden.ContainsKey(r)) { hidden[r] = r.shadowCastingMode; r.shadowCastingMode = ShadowCastingMode.ShadowsOnly; }
        }
        void Place() { var q = Quaternion.Euler(pitch, yaw, 0); transform.SetPositionAndRotation(focus + Vector3.up * height - q * Vector3.forward * distance, q); }

        static Transform Piece(Transform t) { while (t.parent != null && t.parent.name != "Scenery" && t.parent.name != "RPG") t = t.parent; return t; }
        public static IEnumerable<Renderer> Blockers(Vector3 player, Vector3 cam)
        {
            var from = player + Vector3.up * 1.6f; var dir = cam - from; var seen = new HashSet<Transform>();
            // anything on the sight line, plus anything looming right in front of the lens
            var hits = Physics.SphereCastAll(from, 1.3f, dir.normalized, dir.magnitude, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore).Select(h => h.collider)
                .Concat(Physics.OverlapCapsule(cam, Vector3.Lerp(cam, from, .42f), 3.6f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore));
            foreach (var h in hits)
            {
                if (h is TerrainCollider) continue; var p = Piece(h.transform); if (!seen.Add(p)) continue;
                var rs = p.GetComponentsInChildren<Renderer>().Where(r => !(r is SpriteRenderer)).ToArray(); if (rs.Length == 0 || rs.Max(r => r.bounds.max.y) < player.y + 2.2f) continue;
                foreach (var r in rs) yield return r;
            }
        }
    }
}
