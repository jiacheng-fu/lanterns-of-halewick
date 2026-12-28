using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace RPG
{
    /// Fixed-angle follow camera. Scenery standing between the camera and the player fades out but keeps its shadow (see Veil).
    public class CameraRig : MonoBehaviour
    {
        public static CameraRig I; public float yaw = 180, pitch = 21, distance = 19, height = 1.1f, smooth = 7; public bool indoors;
        public float Reach => distance * (indoors ? 1 : Settings.CameraScale) * wide; public (Vector3 at, float yaw, float pitch, float dist)? Script;   // cutscenes take over here
        Vector3 focus; float check, shake, wide = 1, lift, want, calm; static readonly RaycastHit[] land = new RaycastHit[16]; Vector3 last;
        Camera cam; readonly List<DepthOfField> blur = new List<DepthOfField>();
        /// Distances are written for a 32 degree lens. A longer lens stands further back to show the same amount.
        public static float Lens(Camera c) => .28675f / Mathf.Tan(c.fieldOfView * Mathf.Deg2Rad / 2);
        /// Real time, so hit stops do not freeze the camera. Fixed steps while a clip is being filmed.
        static float Dt => Time.captureDeltaTime > 0 ? Time.captureDeltaTime : Time.unscaledDeltaTime;
        /// How much taller upright pictures must be drawn so that people look as tall from a steep angle as they do from the usual low one.
        /// Somebody near the bottom of the screen is seen from more steeply above than somebody in the middle, so the place matters too.
        public static float Tall(Camera c, Vector3 at)
        {
            if (!c) return 1; var p = c.transform.InverseTransformPoint(at); float tilt = c.transform.eulerAngles.x * Mathf.Deg2Rad; return Mathf.Clamp(.93f / Mathf.Max(.3f, Mathf.Cos(tilt) + (p.z > 1 ? Mathf.Clamp(p.y / p.z, -.35f, .35f) : 0) * Mathf.Sin(tilt)), 1, 2.6f);
        }
        void Awake() { I = this; cam = GetComponent<Camera>(); }
        void Start() { Horizon.Raise(null); foreach (var v in FindObjectsOfType<PostProcessVolume>()) if (v.profile.TryGetSettings<DepthOfField>(out var d)) blur.Add(d); }
        public static void Kick(float n) { Pads.Rumble(n * 1.4f, .1f + n * .2f); if (I && Settings.Shake.Value == 1) I.shake = Mathf.Max(I.shake, n); }
        public void Snap() { if (PlayerController.I) focus = PlayerController.I.transform.position; lift = want = indoors ? 0 : Clear(focus, yaw, pitch, Reach * Lens(cam), height) - pitch; Place(); check = 0; last = Vector3.one * 99999; }
        /// Leans in on the boss for a moment.
        public static void Look(float t) => look = Time.unscaledTime + t; static float look;
        void LateUpdate()
        {
            if (PlayerController.I == null) return; var aim = PlayerController.I.transform.position; float w = Boat.Current ? 1.3f : 1; if (Combat.I && Combat.I.Boss) { var b = Combat.I.Boss.transform.position; if (Vector3.Distance(aim, b) < 24) { bool now = Time.unscaledTime < look; aim = Vector3.Lerp(aim, b, now ? .6f : .28f); w = now ? .9f : 1.18f; } } wide = Mathf.Lerp(wide, w, Dt * 2);
            focus = Vector3.Lerp(focus, aim, 1 - Mathf.Exp(-smooth * Dt)); lift = Mathf.Lerp(lift, want, 1 - Mathf.Exp(-1.6f * Dt)); Place();
            bool cut = (transform.position - last).sqrMagnitude > 16; last = transform.position; if (cut) check = 0;   // the picture jumped, so nobody should see a fade
            if ((check -= Dt) <= 0) { check = .1f; Rise(); Veil.Look(Script?.at ?? focus, cam); } Veil.Step(cut ? 1 : Dt / .4f); Tread.Tick();
        }
        /// Looks around for a better angle ten times a second, and only moves when it is clearly better.
        void Rise()
        {
            if (indoors) return; float dist = Reach * Lens(cam), to = Clear(focus, yaw, pitch, dist, height) - pitch; if (to > want + 3) { if ((calm += .1f) > (to > 34 - pitch ? .25f : .6f)) { want = to; calm = 0; } } else if (to < want - 3) { if ((calm += .1f) > .9f) { want = to; calm = 0; } } else calm = 0;
        }
        static readonly Vector2[] body = { new Vector2(0, .12f), new Vector2(0, 1), new Vector2(-.6f, .2f), new Vector2(.6f, .2f) };
        const int See = ~(1 << 4);
        /// The best pitch for somebody at this place: nothing solid may cover them, and roofs, walls and hills should hide as little as possible of what is around them. The normal low angle wins when it is about as good.
        public static float Clear(Vector3 at, float yaw, float pitch, float dist, float height)
        {
            var side = Quaternion.Euler(0, yaw, 0) * Vector3.right; var ahead = Quaternion.Euler(0, yaw, 0) * Vector3.forward; int m = 0;
            for (int x = -2; x <= 2; x++) for (int z = -1; z <= 1; z++) { if (x == 0 && z == 0) continue; var p = at + side * x * 2.3f + ahead * z * 2.8f; float y = at.y; if (Physics.Raycast(p + Vector3.up * 2.4f, Vector3.down, out var g, 6, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) y = Mathf.Max(y - 2, g.point.y); around[m++] = new Vector3(p.x, y + .6f, p.z); }
            float best = pitch, cost = 99;
            for (float p = pitch; p < 60 || cost >= 3 && p < 78; p += 4)   // steeper than 60 only where a hillside would hide the player otherwise
            {
                var q = Quaternion.Euler(p, yaw, 0); var cam = at + Vector3.up * height - q * Vector3.forward * dist; float c = (p - pitch) / 39 * (p > 37 ? 2.4f : 1.3f); if (c >= cost) break;   // buildings in the way fade, so tilting is the last resort
                foreach (var o in body) { var from = at + Vector3.up * o.y + side * o.x; var d = cam + Vector3.down * 1.4f - from; /* room for the tall grass on a bank */ int n = Physics.RaycastNonAlloc(from, d.normalized, land, d.magnitude, See, QueryTriggerInteraction.Ignore); for (int k = 0; k < n; k++) { var h = land[k].collider; if (h is TerrainCollider || h.name == "Far ground" || h.name == "Keep solid" && o.y < .9f) { c += o.y > .9f ? 3 : .8f; break; } } }
                { int n = Physics.RaycastNonAlloc(cam + Vector3.up * 30, Vector3.down, land, 32.2f, See, QueryTriggerInteraction.Ignore); for (int k = 0; k < n; k++) if (land[k].collider is TerrainCollider) { c += 1.1f; break; } }   // the lens would lie in the grass of a bank
                for (int i = 0; i < m; i++) if (Physics.Linecast(around[i], cam, See, QueryTriggerInteraction.Ignore)) c += .45f / m;
                if (c < cost - .001f) { cost = c; best = p; }
            }
            return best;
        }
        static readonly Vector3[] around = new Vector3[16];
        void OnDestroy() => Veil.Clear();
        void Place()
        {
            var at = focus; float y = yaw, p = pitch + lift, d = Reach; if (Script.HasValue) (at, y, p, d) = Script.Value; d *= Lens(cam); foreach (var b in blur) { b.focusDistance.value = d + .3f; b.aperture.value = Settings.Aperture * (Script.HasValue ? 2.4f : 1); } var q = Quaternion.Euler(p, y, 0); var off = Vector3.zero; if (shake > .01f) { off = q * (Vector3)(Random.insideUnitCircle * shake * .35f); shake = Mathf.Lerp(shake, 0, Dt * 9); }
            transform.SetPositionAndRotation(at + Vector3.up * height - q * Vector3.forward * d + off, q);
        }
    }
}
