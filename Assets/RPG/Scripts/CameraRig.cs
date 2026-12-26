using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

namespace RPG
{
    /// Fixed-angle follow camera. Scenery standing between the camera and the player is hidden but keeps its shadow.
    public class CameraRig : MonoBehaviour
    {
        public static CameraRig I; public float yaw = 180, pitch = 21, distance = 19, height = 1.1f, smooth = 7; public bool indoors;
        public float Reach => distance * (indoors ? 1 : Settings.CameraScale) * wide; public (Vector3 at, float yaw, float pitch, float dist)? Script;   // cutscenes take over here
        Vector3 focus; float check, shake, wide = 1; readonly Dictionary<Renderer, ShadowCastingMode> hidden = new Dictionary<Renderer, ShadowCastingMode>(); static readonly Collider[] buf = new Collider[1024]; static readonly RaycastHit[] hits = new RaycastHit[128];
        Camera cam; readonly List<DepthOfField> blur = new List<DepthOfField>();
        /// Distances are written for a 32 degree lens. A longer lens stands further back to show the same amount.
        public static float Lens(Camera c) => .28675f / Mathf.Tan(c.fieldOfView * Mathf.Deg2Rad / 2);
        void Awake() { I = this; cam = GetComponent<Camera>(); }
        void Start() { foreach (var v in FindObjectsOfType<PostProcessVolume>()) if (v.profile.TryGetSettings<DepthOfField>(out var d)) blur.Add(d); }
        public static void Kick(float n) { if (I && Settings.Shake.Value == 1) I.shake = Mathf.Max(I.shake, n); }
        public void Snap() { if (PlayerController.I) focus = PlayerController.I.transform.position; Place(); check = 0; }
        void LateUpdate()
        {
            if (PlayerController.I == null) return; var aim = PlayerController.I.transform.position; float w = Boat.Current ? 1.3f : 1; if (Combat.I && Combat.I.Boss) { var b = Combat.I.Boss.transform.position; if (Vector3.Distance(aim, b) < 24) { aim = Vector3.Lerp(aim, b, .28f); w = 1.18f; } } wide = Mathf.Lerp(wide, w, Time.unscaledDeltaTime * 2);
            focus = Vector3.Lerp(focus, aim, 1 - Mathf.Exp(-smooth * Time.unscaledDeltaTime)); Place(); if ((check -= Time.unscaledDeltaTime) > 0) return; check = .12f;
            var now = new HashSet<Renderer>(Blockers(Script?.at ?? focus, cam)); foreach (var r in hidden.Keys.Where(r => r == null || !now.Contains(r)).ToList()) { if (r) r.shadowCastingMode = hidden[r]; hidden.Remove(r); }
            foreach (var r in now) if (!hidden.ContainsKey(r)) { hidden[r] = r.shadowCastingMode; r.shadowCastingMode = ShadowCastingMode.ShadowsOnly; }
        }
        void Place()
        {
            var at = focus; float y = yaw, p = pitch, d = Reach; if (Script.HasValue) (at, y, p, d) = Script.Value; d *= Lens(cam); foreach (var b in blur) { b.focusDistance.value = d + .3f; b.aperture.value = Settings.Aperture * (Script.HasValue ? 2.4f : 1); } var q = Quaternion.Euler(p, y, 0); var off = Vector3.zero; if (shake > .01f) { off = q * (Vector3)(Random.insideUnitCircle * shake * .35f); shake = Mathf.Lerp(shake, 0, Time.unscaledDeltaTime * 9); }
            transform.SetPositionAndRotation(at + Vector3.up * height - q * Vector3.forward * d + off, q);
        }
        static Transform Piece(Transform t) { while (t.parent != null && t.parent.name != "Scenery" && t.parent.name != "RPG") t = t.parent; return t; }
        public static IEnumerable<Renderer> Blockers(Vector3 player, Camera lens)
        {
            var cam = lens.transform.position; var from = player + Vector3.up * 1.6f; var dir = cam - from; var seen = new HashSet<Transform>(); int mask = ~(1 << 2 | 1 << 4); var cols = new List<Collider>();
            int n = Physics.SphereCastNonAlloc(from, 1.3f, dir.normalized, hits, dir.magnitude, mask, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) cols.Add(hits[i].collider);   // on the sight line
            int sure = cols.Count; n = Physics.OverlapCapsuleNonAlloc(cam, Vector3.Lerp(cam, from, .8f), 7, buf, mask, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) cols.Add(buf[i]);   // between the lens and the player, but maybe only along the edge
            float depth = lens.WorldToViewportPoint(from).z; int at = -1;
            foreach (var h in cols)
            {
                at++; if (h is TerrainCollider || h.name.StartsWith("Keep")) continue; var p = Piece(h.transform); if (!seen.Add(p)) continue;
                var rs = p.GetComponentsInChildren<Renderer>().Where(r => !(r is SpriteRenderer) && !(r is ParticleSystemRenderer)).ToArray(); if (rs.Length == 0 || rs.Max(r => r.bounds.max.y) < player.y + 2.2f) continue; if (at >= sure && !Looms(lens, rs, depth)) continue; foreach (var r in rs) yield return r;
            }
        }
        /// Low things near the lens stay as blurred silhouettes along the bottom of the picture. Anything rising into the middle is hidden.
        static bool Looms(Camera lens, Renderer[] rs, float player)
        {
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); if (lens.WorldToViewportPoint(b.center).z > player - 1.5f) return false; float x0 = 9, x1 = -9, y0 = 9, y1 = -9;
            for (int i = 0; i < 8; i++) { var v = lens.WorldToViewportPoint(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1))); if (v.z < 1) return true; x0 = Mathf.Min(x0, v.x); x1 = Mathf.Max(x1, v.x); y0 = Mathf.Min(y0, v.y); y1 = Mathf.Max(y1, v.y); }
            return x1 > .16f && x0 < .84f && y1 > .3f && y0 < 1;
        }
    }
}
