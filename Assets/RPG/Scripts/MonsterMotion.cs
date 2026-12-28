using System.Collections;
using UnityEngine;

namespace RPG
{
    /// How a monster in a fight looks from one picture to the next: steps that keep up with the ground, drawing back, the blow and coming back from it, being knocked about, falling and crumbling away.
    public partial class FieldEnemy
    {
        float stride = -1, cap = -1, going, turning, dazed; bool moving, faced, facedKnown; int seen = -1; Vector3 knock, trod; int trodAt; bool shoved; public int Shoved { get; private set; } static readonly int[] Daze = { 1, 0, 2, 0 };
        /// Metres one round of steps covers, and how many rounds it has walked. The tests compare them with the ground.
        public float Stride { get { if (stride < 0) stride = def.walk != null ? Gait.Stride(Gait.Walk, false) * baseScale : SpriteBank.Pace(def.sprite) / SpriteBank.PixelsPerUnit * baseScale; return Mathf.Max(.3f, stride); } } public float Rounds => going; public bool Walks => moving;
        float Beat => 1 / Mathf.Sqrt(Mathf.Max(.6f, Tall / 1.6f));
        bool Step(float dt)
        {
            var at = transform.position; float far = new Vector2(at.x - trod.x, at.z - trod.z).magnitude, v = agent.velocity.magnitude; trod = at; if (shoved || trodAt != Time.frameCount - 1) { far = v * dt; Shoved = Time.frameCount; } shoved = false; trodAt = Time.frameCount;   // knocked back or in the air: that is no step
            if (dt > 0 && far < 14 * dt) v = Mathf.Max(v, far / dt); bool go = v > (moving ? .22f : .3f);
            if (go && !moving) going = 0; moving = go; if (go) going += Motion.Covered(far, v * dt) / Stride; return go;
        }
        /// Tall thin ones may not lean far, or they look as if they were falling over. Ten degrees with what is drawn in the picture.
        float Upright(float l) { if (cap < 0) { var s = moves != null ? SpriteBank.Monster(def.sprite) : null; cap = !Alive ? 90 : def.walk != null ? 10 : s && s.rect.height > s.rect.width * 1.2f ? 5 : 90; } return Alive ? Mathf.Clamp(l, -cap, cap) : l; }
        /// Knocked back along the blow, and forward again.
        void Flung(Vector3 push, bool heavy) { shoved = true; if (!Straw) knock = Vector3.ClampMagnitude(push, 1) * (heavy ? .3f : .16f) / Mathf.Max(1, Tall * .45f); }
        Vector3 Recoil(float dt) { if (dt > 0) knock *= Mathf.Exp(-11 * dt); return knock; }

        /// The picture for a monster with a sheet of its own.
        Sprite Picture(float dt)
        {
            bool go = Step(dt); float now = Time.time, own = GetInstanceID() % 13 * .37f + 90; int s;
            if (facedKnown && sr.flipX != faced) { turning += dt; if (turning < .07f && !acting) { sr.flipX = faced; return moves[SpriteBank.Struck + 2]; } } turning = 0; faced = sr.flipX; facedKnown = true;   // shifts its weight before it turns round
            float since = now - struck, hurt = now - hurtAt;
            if (Broken) s = SpriteBank.Struck + Daze[(int)((now + own) * 3.4f) & 3];
            else if (acting && drawn >= 0) s = SpriteBank.Draw + (drawn < .16f ? 0 : drawn < .4f ? 1 : drawn < .72f ? 2 : (int)(now * 15) % 2 + 2);
            else if (since < .24f) s = SpriteBank.Strike + (since < .05f ? 0 : since < .16f ? 1 : 2);
            else if (since < .42f && !go) s = SpriteBank.Back + (since < .33f ? 0 : 1);
            else if (hurt < .24f) s = SpriteBank.Struck + (hurt < .05f ? 0 : hurt < .16f ? 1 : 2);
            else if (acting && !go) s = SpriteBank.Cry + Mathf.Min(3, (int)(Mathf.PingPong((now + own) * 5, 3) + .5f));
            else if (go && !def.flies) s = SpriteBank.Go + ((int)(going * 8) & 7);
            else s = (go ? SpriteBank.Go : SpriteBank.Stand) + ((int)((now + own) * (def.flies ? 14.5f : 7) * Beat) & 7);
            return moves[s];
        }
        /// The picture for one that is drawn like a person, with four sides.
        Sprite Walker(float dt)
        {
            bool go = Step(dt) || lift > 0; float now = Time.time, since = now - struck, own = GetInstanceID() % 13 * .37f + 90; if (seen < 0) seen = row; string w = def.walk; int pic = -1;
            if (seen != row && !acting) { turning += dt; int by = (row - seen + 4) & 3; if (turning < .05f) return Rest(w, by == 3 ? Gait.HeadLast : Gait.HeadNext); turning = 0; seen = (seen + (by == 3 ? 3 : 1)) & 3; } else { turning = 0; seen = row; }
            if (Broken) pic = (int)((now + own) * 3) % 2 == 0 ? Gait.Crouch : Gait.Reel; else if (acting && drawn >= 0) pic = drawn < .25f ? Gait.Guard : drawn < .7f ? Gait.Skid : (int)(now * 15) % 2 == 0 ? Gait.Reel : Gait.Skid; else if (since < .1f) pic = Gait.Off; else if (since < .24f) pic = Gait.Land; else if (now - hurtAt < .2f) pic = Gait.Reel;
            if (pic >= 0) return Rest(w, pic); if (def.rooted) return Motion.Step(w, Gait.Walk, seen, (now + own) * .7f);
            if (go) return Motion.Step(w, agent.velocity.magnitude > 3 * baseScale ? Gait.Trot : Gait.Walk, seen, going * (agent.velocity.magnitude > 3 * baseScale ? Gait.Stride(Gait.Walk, false) / Gait.Stride(Gait.Trot, false) : 1));
            float b = (now + own) * .4f % 1; return Rest(w, Engaged ? b * 3 % 1 < .5f ? Gait.Guard : Gait.GuardOut : b < .45f ? Gait.Stand : b < .52f ? Gait.Sink : b < .93f ? Gait.Out : Gait.Sink);
        }
        Sprite Rest(string w, int i) { var p = Motion.Get(w, Gait.Rest, seen); return p != null ? p[i] : SpriteBank.Walk(w)[seen * 3 + 1]; }

        /// It goes down where it stood, lies there for a moment and crumbles away.
        IEnumerator Fall()
        {
            bool legs = moves == null || SpriteBank.Legged(def.sprite) || !def.flies && cap == 5, big = Tall > 2.4f; var still = moves != null ? SpriteBank.Monster(def.sprite) : null; bool wide = still && still.rect.width > still.rect.height * 1.12f; float time = (big ? .55f : .36f) * (Boss ? 1.5f : 1), rest = Boss ? .7f : .22f, back = legs ? wide ? -9 : big ? -34 : -64 : 0, from = lean, high = lift + (def.flies ? .7f : 0), low = spriteHome.y - (def.flies ? .7f : 0); var tint = def.tint == default ? Color.white : def.tint; bool dust = false; sr.transform.localScale = Vector3.one * baseScale;
            for (float t = 0; t < time + rest; t += Time.deltaTime)
            {
                float k = Mathf.Clamp01(t / time), g = k * k; lean = Mathf.Lerp(from, back, g); sr.color = t < .06f ? new Color(2.2f, 2.2f, 2.2f) : tint; sr.sprite = moves != null ? moves[SpriteBank.Fall + Mathf.Min(3, (int)(k * 4))] : Rest(def.walk, k < .4f ? Gait.Reel : k < .7f ? Gait.Crouch : Gait.Blink); if (moves == null) seen = row;
                sr.transform.localPosition = Recoil(Time.deltaTime) + Vector3.up * (low + high * (1 - g) + (k < 1 ? 0 : Mathf.Max(0, Mathf.Sin((t - time) * 24)) * Mathf.Max(0, .06f - (t - time) * .5f)));
                if (k >= 1 && !dust) { dust = true; Fx.Play("dust", transform.position + Vector3.up * .15f, Mathf.Clamp(Tall * .55f, .5f, 2.4f), null, 0, false, false, 15); if (big) CameraRig.Kick(.12f); }
                if (Boss && Random.value < .3f) Combat.Burst(transform.position + Vector3.up * Random.Range(0, Tall * .7f), new Color(1, .8f, .5f), 5, 4, .25f); yield return null;
            }
            Fx.Play("darkburst", transform.position + Vector3.up * Tall * .2f, Mathf.Clamp(Tall * .4f, .5f, 2.4f), new Color(1, 1, 1, .8f), 0, false, false, 17); float gone = Boss ? .6f : .3f; for (float t = 0; t < gone; t += Time.deltaTime) { float k = t / gone; if (moves != null) sr.sprite = moves[SpriteBank.Gone + Mathf.Min(3, (int)(k * 4))]; else sr.enabled = (int)(t * 26) % 2 == 0; if (Random.value < .5f) Sparks.Emit(transform.position + new Vector3(Random.Range(-.4f, .4f) * Tall, Random.Range(.05f, .4f) * Tall, 0), new Color(.75f, .6f, 1), 1, .9f, .14f); yield return null; }
            Destroy(gameObject);
        }
    }
}
