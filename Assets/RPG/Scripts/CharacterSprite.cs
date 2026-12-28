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
        [System.NonSerialized] public bool Talks;   // in a conversation: hands and head move with the words
        /// For attacks: shows this picture of the Rest set (Gait.Guard, Gait.Reel, ...) until the time is up.
        public void Hold(int picture, float time) { held = picture; hold = time; }
        /// How far the cycle has come, in rounds of two steps, and how many metres one round covers just now. The tests compare it with the ground.
        public float Rounds => clock; public float Stride => Gait.Stride(gait, small); public bool Going { get; private set; } public int Gaiting => gait;
        public void Reload() { if (!sr) sr = GetComponent<SpriteRenderer>(); small = Gait.Small(sheet); Apply(1); }
        UnityEngine.AI.NavMeshAgent feet; bool walks; static readonly RaycastHit[] under = new RaycastHit[12]; SpriteRenderer sr; string loaded; float clock, idle, phase, glance, stand; int row = 2;

        public static readonly HashSet<CharacterSprite> All = new HashSet<CharacterSprite>(); void OnDisable() => All.Remove(this);
        void OnEnable() { All.Add(this); body = transform.parent; sr = GetComponent<SpriteRenderer>(); sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; sr.receiveShadows = true; loaded = null; phase = Random.value * 6; glance = Random.Range(2f, 7f); small = Gait.Small(sheet); seen = row; age = 0; fall = -1; lid = Random.Range(.5f, 5); Apply(1); }
        void Apply(int frame)
        {
            if (!sr) return; if (material != null && sr.sharedMaterial != material) sr.sharedMaterial = material;
            var acts = Pose >= 0 ? SpriteBank.Acts(sheet) : null; sr.sprite = acts != null ? acts[row * SpriteBank.Poses + Pose] : SpriteBank.Walk(sheet)[row * 3 + frame]; loaded = sheet;
        }
        public void Face(Vector3 dir)
        {
            var cam = Camera.main; if (cam == null || dir.sqrMagnitude < 1e-4f) return;
            float x = Vector3.Dot(dir, cam.transform.right);
            var f = cam.transform.forward; f.y = 0; float y = Vector3.Dot(dir, f.normalized), ax = Mathf.Abs(x), ay = Mathf.Abs(y);
            bool across = Going && row >= 0 ? (row & 1) == 1 ? ax > ay * .85f : ax > ay * 1.18f : ax > ay * 1.05f;   // on a slant they keep the side they show, so nobody flickers
            int to = across ? (x > 0 ? 1 : 3) : (y > 0 ? 0 : 2); if (to != row) idle = 0; row = to;
        }
        void LateUpdate()
        {
            var cam = Camera.main; float tall = CameraRig.Tall(cam, transform.position); if (!Application.isPlaying) { if (cam != null) transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, Lying ? 90 : 0); transform.localScale = new Vector3(Lying ? tall : 1, Lying ? 1 : tall, 1); if (loaded != sheet) Apply(1); return; }
            Stand(); if (sr.sharedMaterial != material && material != null) sr.sharedMaterial = material; float dt = Time.deltaTime; age += dt; if (loaded != sheet) { loaded = sheet; small = Gait.Small(sheet); }
            if (fall < 0 || age < .12f) fall = Lying ? 1 : 0; else fall = Mathf.MoveTowards(fall, Lying ? 1 : 0, dt * (Lying ? 2.6f : 2.2f)); float down = Mathf.Clamp01((fall - .35f) / .65f); down *= down;   // first the knees give way, then they go over
            if (cam != null) transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, down * 90); float speed = new Vector2(Velocity.x, Velocity.z).magnitude; var shape = Shape;
            if (fall > 0) { Going = false; seen = row; Show(Gait.Rest, down > .5f ? Gait.Blink : fall < .2f ? Gait.Reel : down > 0 ? Gait.Reel : Gait.Crouch); }
            else if (Pose >= 0 && SpriteBank.Acts(sheet) != null) { Going = false; seen = row; fade = 0; Apply(1); if (speed > .15f) Face(Velocity); }
            else { var at = body ? body.position : transform.position; covered = new Vector2(at.x - spot.x, at.z - spot.z).magnitude; Move(speed, dt, ref shape); }
            spot = body ? body.position : transform.position;
            transform.localScale = new Vector3(shape.x * Mathf.Lerp(1, tall, down), shape.y * Mathf.Lerp(tall, 1, down), 1);
        }

        // ---------------------------------------------------------------- the picture that fits what they are doing
        int gait, seen = 2, held = -1, last, was; bool small, asked; Transform body; Vector3 spot; float covered, age, fall = -1, turn, fade, hold, lid, shut, talk, begin, roll; Hero hero; static readonly int[] Words = { Gait.TalkA, Gait.Stand, Gait.TalkB, Gait.Nod, Gait.TalkA, Gait.Sink, Gait.TalkB, Gait.Stand, Gait.Up, Gait.TalkA };
        void Show(int set, int i) { var p = Motion.Get(sheet, set, seen); sr.sprite = p != null ? p[i] : SpriteBank.Walk(sheet)[seen * 3 + (set < Gait.Rest ? i < 2 || i > 6 ? 0 : i > 2 && i < 6 ? 2 : 1 : 1)]; }
        void Move(float speed, float dt, ref Vector2 shape)
        {
            if (!asked) { asked = true; hero = GetComponentInParent<Hero>(); } if (hero && hero.Dodging) { if (roll <= 0) Face(Velocity); seen = row; roll += dt; shape = Vector2.one; Going = false; Show(Gait.Roll, Mathf.Min(7, (int)(roll / .34f * 8))); fade = .09f; last = Gait.Land; return; } roll = 0;
            if (hold > 0) { hold -= dt; seen = row; Going = false; Show(Gait.Rest, held); return; }
            bool go = speed > (Going ? .1f : .15f); if (go) { idle = 0; Face(Velocity); }
            if (seen != row)
            {   // the head goes first, then the rest follows. Right about goes by way of the side
                turn += dt; int by = (row - seen + 4) & 3; bool back = by == 3 || by == 2 && phase < 3; if (turn < .045f) { if (go) Advance(speed, dt); Show(Gait.Rest, back ? Gait.HeadLast : Gait.HeadNext); return; }
                turn = 0; seen = (seen + (back ? 3 : 1)) & 3;
            }
            else turn = 0;
            if (go)
            {
                if (!Going) { Going = true; clock = .22f; begin = speed > 2 ? .04f : .07f; } gait = Pick(speed); Advance(speed, dt); if (begin > 0) { begin -= dt; Show(Gait.Rest, Gait.Off); return; }
                int i = (int)(clock * 8) & 7; Show(gait, i); if (gait == Gait.Run && hero && i != was && (i & 3) == 0) Sparks.Emit(transform.position + Vector3.up * .06f, new Color(.72f, .66f, .54f, .7f), 2, .7f, .16f); was = i; return;
            }
            if (Going) { Going = false; fade = gait == Gait.Walk ? .08f : .2f; last = gait == Gait.Walk ? Gait.Sink : Gait.Skid; } if (fade > 0) { fade -= dt; Show(Gait.Rest, last == Gait.Skid && fade < .09f ? Gait.Land : last); return; }
            Rest(dt, ref shape);
        }
        void Advance(float speed, float dt) { clock += Motion.Covered(covered, speed * dt) / Gait.Stride(gait, small); if (clock > 4096) clock -= 4096; }
        int Pick(float v) { float k = small ? .85f : 1, a = (gait >= Gait.Trot ? 2.4f : 2.8f) * k, b = (gait == Gait.Run ? 5.2f : 5.7f) * k; return v < a ? Gait.Walk : v < b ? Gait.Trot : Gait.Run; }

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
        /// Standing still: breathe, blink, look about, shift the weight. Everybody has their own pace and their own habit.
        void Rest(float dt, ref Vector2 shape)
        {
            idle += dt; int pic; float t = Time.time + phase * 7, breath = t % (2.9f + phase * .22f) / (2.9f + phase * .22f); pic = breath < .42f ? Gait.Stand : breath < .5f ? Gait.Sink : breath < .9f ? Gait.Out : Gait.Sink;
            bool ready = hero && Combat.I && Combat.I.Active, calm = !(Game.I && Game.I.Busy); if (ready) pic = (t * 1.3f) % 1 < .5f ? Gait.Guard : Gait.GuardOut;
            else if (Talks || talk > 0) { talk -= dt; pic = Words[(int)(t * 4.6f) % Words.Length]; }
            else if (Glances && calm || hero)
            {
                float gap = glance + (hero ? 5 : 1.5f), at = idle % (gap + 2.4f) - gap; int habit = (int)(phase * 97 + (int)(idle / (gap + 2.4f)) * 3) % 5;
                if (at >= 0) { if (habit < 2) pic = at < 1 ? Gait.HeadNext : at < 1.25f ? pic : at < 2.2f ? Gait.HeadLast : pic; else if (habit == 2) pic = at < 1.9f ? phase > 3 ? Gait.Left : Gait.Right : pic; else if (habit == 3) pic = at < .25f || at > .5f && at < .75f ? Gait.Nod : pic; else pic = at < .3f ? Gait.Up : at < .5f ? Gait.Land : pic; }
            }
            if ((lid -= dt) < 0) { shut = .12f; lid = Random.value < .2f ? .28f : Random.Range(1.8f, 5.5f); } if (shut > 0) { shut -= dt; if (pic == Gait.Stand) pic = Gait.Blink; else if (pic == Gait.Out) pic = Gait.BlinkOut; }
            // ducking, trembling and tapping along are drawn too, not squeezed
            if (Shape.y < .93f) { pic = Gait.Crouch; shape = new Vector2(1, Shape.y < .7f ? Shape.y / .86f : 1); if (Mathf.Abs(Shape.x - 1) > .008f && Shape.x < 1.03f && (int)(t * 13) % 2 == 0) shape.x = 1.04f; } else if (Mathf.Abs(Shape.y - 1) < .06f && Mathf.Abs(Shape.x - 1) < .03f) { if (Shape.y > 1.012f) pic = Gait.Up; else if (Shape.y < .988f) pic = Gait.Sink; shape = Vector2.one; }
            Show(Gait.Rest, pic);
        }
        /// Somebody at this place says something: whoever stands there speaks with their hands.
        public static void Speak(Vector3 at, float time = 1.3f)
        {
            CharacterSprite who = null; float best = .7f; foreach (var c in All) { if (!c) continue; var d = c.transform.position - at; if (d.y > 1 || d.y < -2.4f) continue; d.y = 0; float m = d.sqrMagnitude; if (m < best) { best = m; who = c; } } if (who) who.talk = time;
        }
    }
}
