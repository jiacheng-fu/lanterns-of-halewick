using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RPG
{
    /// One small trick each for creatures that used to do nothing but bite. See FieldSpecials for the others: same rules, a name first, a mark on the ground, and a way out.
    public partial class FieldEnemy
    {
        IEnumerator Tricks(string kind, Hero hero, Vector3 d, float far)
        {
            float p = def.specialPower, some = p * .7f; switch (kind)
            {
                case "bone":   // throws its own arm. It goes out, turns, and comes back the same way
                    {
                        yield return Windup(.6f); if (!hero) break; d = To(hero); Turn(d); float len = Mathf.Clamp(far + 3, 6, 9); var from = transform.position; var arm = BossProp.Put("bonearm", from + d * .6f, .75f, this, 3, false); arm.spin = 900; arm.Throw(from + d * .6f + Vector3.up * .5f, from + d * len + Vector3.up * .5f, .55f, 0); Sound.Any("swing", 3, .5f); Mark(from, d, len, .55f, some); yield return Wait(.55f); if (!arm) break; Mark(from, d, len, .75f, p); yield return Wait(.2f); if (!arm) break; arm.Throw(from + d * len + Vector3.up * .5f, from + d * .3f + Vector3.up * .5f, .55f, 0); yield return Wait(.55f); if (arm) arm.left = 0; CombatHud.Say(transform.position + Vector3.up * Tall, "Click", new Color(.9f, .9f, .85f), .8f); yield return Wait(.3f); break;
                    }
                case "slide":   // on its belly, and the ground stays slippery and foul behind it
                    {
                        float len = Mathf.Clamp(far + 2.5f, 5, 8); var from = transform.position; Mark(from, d, len, .75f, p); yield return Windup(.75f); yield return Dash(d, len * .9f, .32f); for (float k = 1.2f; k < len; k += 1.9f) Hazard.Leave(Ground(from + d * k, 1), .95f, 2.6f, def, .22f, new Color(.45f, .4f, .2f)); yield return Wait(.5f); break;
                    }
                case "gang":   // all of them at once, from wherever they stand
                    {
                        int n = 0; foreach (var f in Combat.Foes) if (f && f != this && n < 2 && f.Alive && !f.acting && !f.Broken && f.stagger <= 0 && f.def.id == def.id && hero && Combat.Flat(f.transform.position - hero.transform.position).magnitude < 6) { n++; f.act = f.StartCoroutine(f.Join(hero, some)); } yield return Lunge(hero, n == 0 ? p : some); break;
                    }
                case "nip":   // runs past you and bites, twice, and is gone again before you turn round
                    for (int i = 0; i < 2 && hero; i++) { d = To(hero); d = Quaternion.Euler(0, i == 0 ? 9 : -9, 0) * d; Turn(d); float len = Mathf.Clamp(Combat.Flat(hero.transform.position - transform.position).magnitude + 3, 5, 8); float t = i == 0 ? .7f : .55f; Mark(transform.position, d, len, t, i == 0 ? some : p); yield return Windup(t); yield return Dash(d, len * .95f, .24f); yield return Wait(.15f); } yield return Wait(.45f); break;
                case "vanish":   // white on white. The snow shows where it will come down
                    {
                        var was = def.tint; Fx.Play("dust", transform.position + Vector3.up * .4f, 1.1f, null, 0, false, false, 14); for (float t = 0; t < .9f;) { if (!Combat.Paused) { t += Time.deltaTime; faint = Mathf.Lerp(1, .16f, t / .4f); if (hero && agent.isOnNavMesh) { var o = Combat.Flat(hero.transform.position - transform.position); agent.Move(Quaternion.Euler(0, 82, 0) * o.normalized * 4.2f * Time.deltaTime); } if (Random.value < Time.deltaTime * 14) Sparks.Emit(transform.position + Vector3.up * .1f, Color.white, 1, 1, .14f); } yield return null; }
                        if (hero) { struck = -9; yield return Leap(hero.transform.position, 1.75f, p, .95f); } faint = 1; yield return Wait(.45f); break;
                    }
                case "spin":   // shuts its shell and goes round the corners
                    {
                        var a = transform.position; Shout("Shuts"); yield return Windup(.35f); for (int i = 0; i < 3 && hero; i++) { d = i == 0 ? To(hero) : Quaternion.Euler(0, Random.Range(-16f, 16), 0) * To(hero); Turn(d); float len = 5.6f; if (UnityEngine.AI.NavMesh.Raycast(transform.position, transform.position + d * len, out var stop, -1)) len = Mathf.Max(1.5f, stop.distance); Mark(transform.position, d, len, .62f, i == 0 ? p : some); yield return Windup(.62f); drawn = .1f; for (float t = 0; t < .34f;) { if (!Combat.Paused) { t += Time.deltaTime; if (agent.isOnNavMesh) agent.Move(d * len / .34f * Time.deltaTime); sr.flipX = (int)(t * 24) % 2 == 0; if (Random.value < Time.deltaTime * 24) Fx.Play("dust", transform.position + Vector3.up * .15f, .6f, null, 0, false, false, 16); } yield return null; } drawn = -1; }
                        stagger = Mathf.Max(stagger, 1.1f); CombatHud.Say(transform.position + Vector3.up * Tall, "Dizzy", new Color(.8f, .9f, 1), .9f); break;
                    }
                case "lead":   // one arrow at you, and one at where you will be
                    {
                        yield return Windup(.6f); if (!hero) break; d = To(hero); Turn(d); Arrow(d, some); yield return Wait(.12f); struck = -9; yield return Windup(.55f); if (!hero) break; var to = hero.transform.position + (hero.Leader && PlayerController.I ? PlayerController.I.Drift : Vector3.zero) * .55f; Arrow(Combat.Flat(to - transform.position).normalized, p); yield return Wait(.4f); break;
                    }
                case "sting":   // claws in front, and the tail over the top, behind you
                    {
                        Strike(d, Mathf.Clamp(far + .7f, Radius + 2, 4.5f), 2.1f, .75f, some);   /* the claws reach for where you are, as the tail does: a fixed reach left a safe spot between the two */ var back = Ground(transform.position + d * (Mathf.Min(far, 3) + 2), 1); Ring(back, 1.35f, 1.25f, p, true); yield return Windup(.75f); yield return Windup(.5f); break;
                    }
                case "supper":   // whatever it bites off, it keeps
                    {
                        float len = Mathf.Clamp(far + .8f, Radius + 1.8f, 4.5f); bool bit = false; GroundMark m = null; m = GroundMark.Line(transform.position, d, len, 1.4f, .8f, this, () => { foreach (var h in Combat.Heroes) if (h && h.Alive && !h.Dodging && m.Covers(h.transform.position)) bit = true; Land(m, p); Claw(d, len * .6f, 1.1f, new Color(1, .3f, .3f)); Sound.Play("m_slime", .5f, .1f, .8f); }); yield return Windup(.8f); yield return Dash(d, len * .5f, .14f); if (bit) { Mend(maxHp / 6); CombatHud.Say(transform.position + Vector3.up * Tall, "Slurp", new Color(1, .6f, .6f), .9f); } yield return Wait(.35f); break;
                    }
            }
        }
        /// How much of it can be seen.
        float faint = 1; void Veiled() { if (!acting) faint = 1; if (faint < 1) { var c = sr.color; c.a *= faint; sr.color = c; } }
        void Mark(Vector3 from, Vector3 dir, float len, float time, float power) { GroundMark m = null; m = GroundMark.Line(from, dir, len, Radius + 1, time, this, () => { Land(m, power); Sound.Any("swing", 3, .35f); }); }
        void Arrow(Vector3 dir, float power) { var at = transform.position; Sound.Play("swoosh", .5f, .1f); Projectile.Fire(at + dir * Radius, dir, 12, 15, .35f, Shot, true, false, null, h => h.Hurt(Rules.FoeHit(def, h.M, power * Power, Combat.I.Shelter), at)); }
        IEnumerator Lunge(Hero hero, float power) { var d = aim = To(hero); Turn(d); float far = hero ? Combat.Flat(hero.transform.position - transform.position).magnitude : 2, len = Mathf.Clamp(far + 1, Radius + 2, 6.5f); Mark(transform.position, d, len, .85f, power); yield return Windup(.85f); yield return Dash(d, len * .6f, .16f); yield return Wait(.3f); }
        IEnumerator Join(Hero hero, float power) { acting = true; agent.ResetPath(); CombatHud.Say(transform.position + Vector3.up * Tall, "Together!", new Color(1, .8f, .6f), .8f); yield return Lunge(hero, power); acting = false; wait = Random.Range(1.4f, 2.4f); }
    }
}
