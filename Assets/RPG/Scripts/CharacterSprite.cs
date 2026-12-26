using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Billboard character. Set Velocity and it picks the row and plays the walk cycle.
    [ExecuteAlways, RequireComponent(typeof(SpriteRenderer))]
    public class CharacterSprite : MonoBehaviour
    {
        public string sheet = "Fighter-M-01"; public Material material;
        public Vector3 Velocity { get; set; }
        SpriteRenderer sr; string loaded; float clock; int row = 2;
        static readonly int[] cycle = { 0, 1, 2, 1 };

        void OnEnable() { sr = GetComponent<SpriteRenderer>(); sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; sr.receiveShadows = true; loaded = null; Apply(1); }
        void Apply(int frame)
        {
            if (material != null && sr.sharedMaterial != material) sr.sharedMaterial = material;
            sr.sprite = SpriteBank.Walk(sheet)[row * 3 + frame]; loaded = sheet;
        }
        public void Face(Vector3 dir)
        {
            var cam = Camera.main; if (cam == null || dir.sqrMagnitude < 1e-4f) return;
            float x = Vector3.Dot(dir, cam.transform.right);
            var f = cam.transform.forward; f.y = 0; float y = Vector3.Dot(dir, f.normalized);
            row = Mathf.Abs(x) > Mathf.Abs(y) * 1.05f ? (x > 0 ? 1 : 3) : (y > 0 ? 0 : 2);
        }
        void LateUpdate()
        {
            var cam = Camera.main; if (cam != null) transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0);
            if (!Application.isPlaying) { if (loaded != sheet) Apply(1); return; }
            float speed = new Vector2(Velocity.x, Velocity.z).magnitude;
            if (speed > .15f) { Face(Velocity); clock += Time.deltaTime * Mathf.Clamp(speed * 1.7f, 4, 13); Apply(cycle[(int)clock % 4]); }
            else { clock = 0; Apply(1); }
        }
    }
}
