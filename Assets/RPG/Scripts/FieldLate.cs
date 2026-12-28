using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RPG
{
    /// The second halves of the last two great fights. Both are about light: one throws it, the other cannot keep it down. The rest of them are in FieldPhases.cs.
    public partial class FieldEnemy
    {
        GroundMark refuge; BossProp golden; float mood; readonly List<Hero> struckBy = new List<Hero>(); static Vector3 warmAt = Vector3.one * 9999;
        /// Busy with a blow that leaves only one place to stand, so nothing else may land there.
        public bool Shading => acting && refuge;
        static Hero Lead(Vector3 near) => PlayerController.I && PlayerController.I.Hero.Alive ? PlayerController.I.Hero : Combat.NearestHero(near);

        // ---------------------------------------------------------------- Ombur
        /// He turns his shield to the glass and throws the light back, once right round the court. It goes everywhere but into his own shadow. With no mirror on him he strikes the light himself.
        IEnumerator LongShadow(float q)
        {
            const float Wide = 1.6f, Long = 8.6f, Far = 12, Turn_ = .55f; bool sheltered = false; float last = 999; for (int k = 0; k < (fury ? 2 : 1); k++)
            {
                var h = Lead(transform.position); if (!h) break; var me = transform.position; float where = Bearing(h.transform.position - me); int way = Random.value < .5f ? 1 : -1; var glass = StairGuard.I ? StairGuard.I.Glass : null;
                // the shadow falls away from the mirror. Without one it falls to the side of you, never right behind him, where nobody could be in time
                float to = glass.HasValue ? Bearing(me - glass.Value) : where + 95 * way, best = to; for (int i = 0; i < 24; i++) { float a = to + (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2) * 15; if (last < 900 && Mathf.Abs(Mathf.DeltaAngle(a, last)) < 60 || Mathf.Abs(Mathf.DeltaAngle(a, where)) < 35) continue; var end = me + Way(a) * (Long - 1.5f); if (Combat.Flat(Ground(end, 1) - end).magnitude < .7f && Combat.Clear(me, end)) { best = a; break; } }
                last = best; var d = Way(best); var dark = new List<Vector3>(); for (float r = Radius * .7f; r < Long - Wide * .6f; r += .5f) dark.Add(me + d * r); float off = 99; foreach (var p in dark) off = Mathf.Min(off, Combat.Flat(p - h.transform.position).magnitude);
                aim = -d; Turn(aim); Shout(k > 0 ? "\"And once more.\"" : glass.HasValue ? "\"Too bright. You may have it back.\"" : "\"Mind your eyes.\""); Sound.Play("spell", .8f, 0, .8f); float time = Mathf.Clamp(1.5f + off / 3.4f, 2.1f, 3.5f) * Mathf.Lerp(1, q, .3f) + Turn_; mood = Random.value; var m = refuge = GroundMark.Shade(Ground(me), Far, dark, Wide, d, Long, time, this, new Color(.02f, .09f, .34f)); CombatHud.Say(me + d * (Long * .55f) + Vector3.up * .4f, "Shade", new Color(.6f, .8f, 1), Mathf.Min(1.6f, time));
                for (float t = 0; t < time - Turn_;) { if (!Combat.Paused) { t += Time.deltaTime; drawn = Mathf.Clamp01(t / (time - Turn_)); if (Random.value < Time.deltaTime * 40) Sparks.Emit(transform.position - d * Radius + new Vector3(Random.Range(-.5f, .5f), Random.Range(.3f, .75f) * Tall, .2f), new Color(1, .93f, .65f), 1, 1.6f, .2f); } yield return null; }
                // the light starts at one edge of the shadow and stops at the other
                drawn = -1; struck = Time.time; CameraRig.Kick(.35f); Sound.Play("fx_light", .9f, 0, .7f); Fx.Play("pillar", transform.position - d * Radius, 1.5f, new Color(1, .95f, .7f), 0, false, false, 16); var beam = BossProp.Plate(Ground(me), .01f, Color.clear, this, 3); GroundMark.Fan(beam.transform, Far, way, new Color(1, .95f, .7f, .95f)); struckBy.Clear(); const float Edge = 14; float from = best + way * Edge; bool Safe(Vector3 p) { foreach (var c in dark) if (Combat.Flat(c - p).magnitude < Wide) return true; return false; }
                for (float t = 0; t < Turn_;)
                {
                    if (!Combat.Paused)
                    {
                        t += Time.deltaTime; float gone = Mathf.Clamp01(t / Turn_) * (360 - Edge * 2), now = from + way * gone; if (beam) beam.transform.rotation = Quaternion.Euler(0, now, 0); var lit = Way(now); for (int i = 0; i < 3; i++) Sparks.Emit(me + lit * Random.Range(2, Far) + Vector3.up * Random.Range(.2f, 1.4f), new Color(1, .94f, .7f), 1, 3, .24f);
                        for (int i = Combat.Heroes.Count - 1; i >= 0; i--) { var one = Combat.Heroes[i]; if (!one || !one.Alive || struckBy.Contains(one)) continue; var o = Combat.Flat(one.transform.position - me); if (Mathf.Repeat((Bearing(o) - from) * way, 360) > gone && t < Turn_) continue; struckBy.Add(one); if (o.magnitude < Far && !Safe(one.transform.position)) { Fx.Play("dawn", one.transform.position, .7f, null, 0, false, false, 18); one.Hurt(Rules.FoeHit(def, one.M, 1.2f * Power, Combat.I.Shelter), me); } }
                    }
                    yield return null;
                }
                if (beam) Destroy(beam.gameObject); if (m) Destroy(m.gameObject); refuge = null; sheltered = h && h.Alive && Safe(h.transform.position); yield return Wait(.35f);
            }
            if (sheltered) { Foiled("\"Well stood.\""); yield return Wait(2.1f); } else yield return Wait(1.5f);
        }
        static float Bearing(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;

        // ---------------------------------------------------------------- the Douter
        /// It has swallowed more light than it can hold. Six lights come up: five cold ones, which burst, and one that is still warm, with a ring round it.
        IEnumerator Hiccups(float q)
        {
            const float R = 4.8f, Burst = 3, Warm = 1.7f; bool caught = false; Shout("Hic"); for (float t = 0; t < .5f * q;) { if (!Combat.Paused) { t += Time.deltaTime; jolt = Mathf.Max(jolt, .6f); drawn = .5f; } yield return null; } for (int k = 0; k < (fury ? 2 : 1); k++)
            {
                var h = Lead(transform.position); if (!h) break; var c = Ground(h.transform.position); float a = Random.Range(0, 360f); bool Good(Vector3 want, out Vector3 at) { at = Ground(want, 1); return Combat.Flat(at - want).magnitude < .9f && Combat.Clear(c, at); }
                // never where the last one was, not under its own feet, and not where a standing stone would hide it from you
                var eye = Camera.main ? Camera.main.transform.position : c + Vector3.up * 20;
                Vector3 gold = c; bool room = false; for (int i = 0; i < 30 && !room; i++) { a += 43; if (!Good(c + Way(a) * R, out gold) || Combat.Flat(gold - transform.position).magnitude < Radius + 2 || Combat.Flat(gold - warmAt).magnitude < 4) continue; room = true; foreach (var s in HollinStone.All) if (Combat.Flat(s.transform.position - gold).magnitude < 1.6f) room = false; if (i < 20 && Physics.Linecast(gold + Vector3.up * .5f, eye, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) room = false; } if (!room) gold = c; warmAt = gold; mood = Random.value;
                var cold = new List<Vector3>(); if (room) cold.Add(c); for (int i = room ? 1 : 0; i < 6; i++) if (Good(c + Way(a + i * 60) * R, out var at)) cold.Add(at); var mouth = transform.position + Vector3.up * Tall * .55f; var lights = new List<BossProp>();
                for (int i = 0; i <= cold.Count; i++)
                {
                    bool warm = i == cold.Count; var at = warm ? gold : cold[i]; var p = BossProp.Plate(mouth, .01f, Color.clear, this, 9); p.shine = warm ? 2.8f : 1.5f; var f = Fx.Play(warm ? "lantern" : "orb", mouth, warm ? .42f : 1.35f, warm ? Color.white : new Color(.45f, 1, 1), warm ? 0 : -90, false, false, 8, 0, null, true); if (f) f.transform.SetParent(p.transform, true); p.Throw(mouth, Float(at, c, -50) + Vector3.up * .9f, .5f, 1.6f); lights.Add(p); struck = Time.time; Sound.Play(warm ? "fx_chime" : "magic", .4f, .1f, warm ? 1 : .7f); yield return Wait(.07f);
                }
                yield return Wait(.5f);
                // once a little way round, so that you see which is which before you have to go anywhere
                for (float t = 0; t < 1;) { if (!Combat.Paused) { t += Time.deltaTime; float turn = -50 * (1 - Mathf.SmoothStep(0, 1, t)); for (int i = 0; i < lights.Count; i++) if (lights[i]) lights[i].transform.position = Float(i == cold.Count ? gold : cold[i], c, turn) + Vector3.up * (.9f + .12f * Mathf.Sin(t * 9 + i)); } yield return null; }
                float time = 2.1f * Mathf.Lerp(1, q, .4f); golden = lights[cold.Count]; var ring = BossProp.Plate(gold, 1.5f, new Color(1, .82f, .35f, .5f), this, 9); var halo = Fx.Play("halo", gold + Vector3.up * .14f, Warm / 3.85f * 1.1f, new Color(1, .95f, .7f), 0, false, true, 8, 0, null, true); if (halo) halo.transform.SetParent(ring.transform, true); CombatHud.Say(gold + Vector3.up * 1.7f, "Still warm", UI.Gold, 1.5f); Sound.Play("fx_light", .5f);
                for (int i = 0; i < cold.Count; i++) { int n = i; GroundMark m = null; m = GroundMark.Circle(cold[i], Burst, time, this, () => { if (n == 0) Pop(cold, Burst); Splash(m.At, .9f, 2.2f, 15); for (int s = 0; s < 6; s++) Fx.Play("darkburst", m.At + Way(s * 60) * 1.8f + Vector3.up * .5f, .9f, new Color(.55f, .95f, 1), 0, false, false, 17); Combat.Burst(m.At + Vector3.up * .7f, new Color(.5f, .9f, 1), 10, 6, .22f); }); }
                bool near = false; for (float t = 0; t < time;) { if (!Combat.Paused) { t += Time.deltaTime; drawn = Mathf.Clamp01(t / time) * .8f; if (!near && h && h.Alive && Combat.Flat(h.transform.position - gold).magnitude < Warm) { near = true; Combat.Burst(gold + Vector3.up * .9f, UI.Gold, 14, 3, .18f); if (h.Leader && HollinLamp.I && HollinLamp.I.Out) HollinLamp.I.Relit(PlayerController.I); else Sound.Play("fx_chime", .5f, 0, 1.2f); } } yield return null; }
                drawn = -1; struck = Time.time; caught = h && h.Alive && Combat.Flat(h.transform.position - gold).magnitude < Warm + .3f; golden = null; foreach (var p in lights) if (p) Destroy(p.gameObject); if (ring) Destroy(ring.gameObject); Combat.Burst(gold + Vector3.up * .9f, UI.Gold, 16, 4, .2f); yield return Wait(.6f);
            }
            drawn = -1; if (caught) { Foiled("It wanted that one"); yield return Wait(2.1f); } else yield return Wait(1.5f);
        }
        static Vector3 Float(Vector3 at, Vector3 mid, float turn) => mid + Quaternion.Euler(0, turn, 0) * (at - mid);
        /// They all go at once, and nobody is hit by more than one.
        void Pop(List<Vector3> cold, float r)
        {
            CameraRig.Kick(.4f); Sound.Play("fx_boom", .6f, 0, 1.2f); for (int i = Combat.Heroes.Count - 1; i >= 0; i--) { var h = Combat.Heroes[i]; if (!h || !h.Alive) continue; foreach (var c in cold) if (Combat.Flat(h.transform.position - c).magnitude < r) { h.Hurt(Rules.FoeHit(def, h.M, .95f * Power, Combat.I.Shelter), c); break; } }
        }
        /// For the computer: where the one good place is, and how close is close enough.
        bool Haven(Vector3 me, out Vector3 to, out float near) { near = .9f; to = me; if (golden) { to = golden.At; near = 1.1f; return mood < Combat.BotSkill; } return refuge && refuge.Shelter(me, out to) && mood < Combat.BotSkill; }
    }
}
