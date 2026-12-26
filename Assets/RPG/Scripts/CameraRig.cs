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
        Vector3 focus; float check, shake, wide = 1; Vector3 last;
        Camera cam; readonly List<DepthOfField> blur = new List<DepthOfField>();
        /// Distances are written for a 32 degree lens. A longer lens stands further back to show the same amount.
        public static float Lens(Camera c) => .28675f / Mathf.Tan(c.fieldOfView * Mathf.Deg2Rad / 2);
        /// Real time, so hit stops do not freeze the camera. Fixed steps while a clip is being filmed.
        static float Dt => Time.captureDeltaTime > 0 ? Time.captureDeltaTime : Time.unscaledDeltaTime;
        void Awake() { I = this; cam = GetComponent<Camera>(); }
        void Start() { foreach (var v in FindObjectsOfType<PostProcessVolume>()) if (v.profile.TryGetSettings<DepthOfField>(out var d)) blur.Add(d); }
        public static void Kick(float n) { if (I && Settings.Shake.Value == 1) I.shake = Mathf.Max(I.shake, n); }
        public void Snap() { if (PlayerController.I) focus = PlayerController.I.transform.position; Place(); check = 0; last = Vector3.one * 99999; }
        void LateUpdate()
        {
            if (PlayerController.I == null) return; var aim = PlayerController.I.transform.position; float w = Boat.Current ? 1.3f : 1; if (Combat.I && Combat.I.Boss) { var b = Combat.I.Boss.transform.position; if (Vector3.Distance(aim, b) < 24) { aim = Vector3.Lerp(aim, b, .28f); w = 1.18f; } } wide = Mathf.Lerp(wide, w, Dt * 2);
            focus = Vector3.Lerp(focus, aim, 1 - Mathf.Exp(-smooth * Dt)); Place();
            bool cut = (transform.position - last).sqrMagnitude > 16; last = transform.position; if (cut) check = 0;   // the picture jumped, so nobody should see a fade
            if ((check -= Dt) <= 0) { check = .1f; Veil.Look(Script?.at ?? focus, cam); } Veil.Step(cut ? 1 : Dt / .4f);
        }
        void OnDestroy() => Veil.Clear();
        void Place()
        {
            var at = focus; float y = yaw, p = pitch, d = Reach; if (Script.HasValue) (at, y, p, d) = Script.Value; d *= Lens(cam); foreach (var b in blur) { b.focusDistance.value = d + .3f; b.aperture.value = Settings.Aperture * (Script.HasValue ? 2.4f : 1); } var q = Quaternion.Euler(p, y, 0); var off = Vector3.zero; if (shake > .01f) { off = q * (Vector3)(Random.insideUnitCircle * shake * .35f); shake = Mathf.Lerp(shake, 0, Dt * 9); }
            transform.SetPositionAndRotation(at + Vector3.up * height - q * Vector3.forward * d + off, q);
        }
    }
}
