using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Billboard character. Set Velocity and it picks the row and plays the walk cycle.
    [ExecuteAlways, RequireComponent(typeof(SpriteRenderer))]
    public class CharacterSprite : MonoBehaviour
    {
        public string sheet = "Fighter-M-01"; public Material material;
        public Vector3 Velocity { get; set; } public bool Lying, Glances; [System.NonSerialized] public int Pose = -1; public int Row => row; [System.NonSerialized] public Vector2 Shape = Vector2.one;
        public void Reload() { if (!sr) sr = GetComponent<SpriteRenderer>(); Apply(1); }
        UnityEngine.AI.NavMeshAgent feet; bool walks; static readonly RaycastHit[] under = new RaycastHit[12]; SpriteRenderer sr; string loaded; float clock, idle, phase, glance, stand; int row = 2, home = 2;
        static readonly int[] cycle = { 0, 1, 2, 1 };

        public static readonly HashSet<CharacterSprite> All = new HashSet<CharacterSprite>(); void OnDisable() => All.Remove(this);
        void OnEnable() { All.Add(this); sr = GetComponent<SpriteRenderer>(); sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; sr.receiveShadows = true; loaded = null; phase = Random.value * 6; glance = Random.Range(2f, 7f); Apply(1); }
        void Apply(int frame)
        {
            if (!sr) return; if (material != null && sr.sharedMaterial != material) sr.sharedMaterial = material;
            var acts = Pose >= 0 ? SpriteBank.Acts(sheet) : null; sr.sprite = acts != null ? acts[row * SpriteBank.Poses + Pose] : SpriteBank.Walk(sheet)[row * 3 + frame]; loaded = sheet;
        }
        public void Face(Vector3 dir)
        {
            idle = 0;
            var cam = Camera.main; if (cam == null || dir.sqrMagnitude < 1e-4f) return;
            float x = Vector3.Dot(dir, cam.transform.right);
            var f = cam.transform.forward; f.y = 0; float y = Vector3.Dot(dir, f.normalized);
            row = Mathf.Abs(x) > Mathf.Abs(y) * 1.05f ? (x > 0 ? 1 : 3) : (y > 0 ? 0 : 2);
        }
        void LateUpdate()
        {
            var cam = Camera.main; if (cam != null) transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, Lying ? 90 : 0);
            float tall = CameraRig.Tall(cam, transform.position), up = Lying ? 1 : tall, across = Lying ? tall : 1; if (!Application.isPlaying) { transform.localScale = new Vector3(across, up, 1); if (loaded != sheet) Apply(1); return; }
            Stand(); float speed = new Vector2(Velocity.x, Velocity.z).magnitude;
            if (speed > .15f) { idle = 0; Face(Velocity); clock += Time.deltaTime * Mathf.Clamp(speed * 1.7f, 4, 13); Apply(cycle[(int)clock % 4]); }
            else { clock = 0; Rest(); }
            float puff = speed > .15f || Lying ? 0 : (Mathf.Sin((Time.time + phase) * 2.7f) + .35f * Mathf.Sin((Time.time + phase) * 1.1f)) * .024f;   // breathing
            transform.localScale = new Vector3(Shape.x * (1 - puff * .6f) * across, Shape.y * (1 + puff) * up, 1);
        }
        /// The walking map is coarser than steps and kerbs, so feet are put on the ground that is really there.
        void Stand()
        {
            if (!walks) { walks = true; feet = GetComponentInParent<UnityEngine.AI.NavMeshAgent>(); } if (!feet || !feet.enabled || !feet.isOnNavMesh) return;
            if ((Time.frameCount + (int)(phase * 100)) % 5 == 0)
            {
                var at = feet.transform.position; float best = -99; int n = Physics.RaycastNonAlloc(at + Vector3.up * .6f, Vector3.down, under, 1.1f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n; i++) if (under[i].point.y > best && under[i].normal.y > .6f && !under[i].collider.GetComponentInParent<UnityEngine.AI.NavMeshAgent>()) best = under[i].point.y;
                stand = best < -90 ? 0 : Mathf.Clamp(feet.baseOffset + best - at.y, -.35f, .35f);
            }
            feet.baseOffset = Mathf.Abs(feet.baseOffset - stand) < .01f ? feet.baseOffset : Mathf.Lerp(feet.baseOffset, stand, 1 - Mathf.Exp(-12 * Time.deltaTime));
        }
        /// Standing still: breathe, and townspeople look about or shift their weight now and then.
        void Rest()
        {
            if (idle == 0) home = row; idle += Time.deltaTime; int frame = 1; if (Glances && !Lying && !(Game.I && Game.I.Busy))
            {
                float t = idle % (glance + 2.4f) - glance; if (t < 0) { if (row != home && t > -glance + .1f) row = home; }
                else if (phase > 3) row = t < 1.1f ? (home + 1) % 4 : t < 2.1f ? (home + 3) % 4 : home;   // look one way, then the other
                else frame = t < .35f ? 0 : t < .7f ? 1 : t < 1.05f ? 2 : 1;                               // shuffle the feet
            }
            Apply(frame);
        }
    }
}
