using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RPG
{
    /// The one move each great foe is remembered for. All of them warn first, and all of them have an answer.
    public partial class FieldEnemy
    {
        void Ring(Vector3 at, float r, float time, float power, bool lies = false)
        { GroundMark m = null; m = GroundMark.Circle(Ground(at), r, time, this, () => { Land(m, power); Splash(m.At, .6f, r * .7f, 17); Combat.Burst(m.At + Vector3.up * .4f, Shot, 10, 5, .24f); if (lies) Hazard.Leave(m.At, r, 3.5f, def, .28f, Shot); Sound.Any("hit", 3, .3f); }); }
        void Beam(Vector3 from, Vector3 dir, float len, float wide, float time, float power, bool burns = false)
        { GroundMark m = null; m = GroundMark.Line(from, dir, len, wide, time, this, () => { Land(m, power); for (float d = 1; d < len; d += 1.8f) { var p = from + dir * d; Splash(p, .5f, wide * .5f, 18); if (burns && d < len - 2 && (int)(d / 1.8f) % 2 == 1) Hazard.Leave(Ground(p, 1), wide * .55f, 2.6f, def, .25f, Shot); } CameraRig.Kick(.18f); Sound.Any("hit", 3, .4f); }); }
        static Vector3 Way(float degrees) => Quaternion.Euler(0, degrees, 0) * Vector3.forward;
        Vector3 To(Hero h) => h ? Combat.Flat(h.transform.position - transform.position).normalized : aim;
        void Shout(string s) => CombatHud.Say(transform.position + Vector3.up * Tall, s, new Color(1, .8f, .5f));

        public static float SignedAt = -99;
        IEnumerator Signature(Hero hero, float q)
        {
            SignedAt = Time.time; Sound.Cry(def.voice, .7f); switch (def.id)
            {
                case "warlord":   // three charges, one after the other: let him run past
                    Shout("Trample!"); for (int i = 0; i < 3; i++) { hero = Combat.NearestHero(transform.position); if (!hero) break; var d = aim = To(hero); float len = Mathf.Clamp(Combat.Flat(hero.transform.position - transform.position).magnitude + 4, 7, 12); Turn(d); Beam(transform.position, d, len, Radius * 2 + .4f, (i == 0 ? .9f : .62f) * q, 1); yield return Windup((i == 0 ? .9f : .62f) * q); yield return Dash(d, len * .85f, .26f); } yield return Wait(.9f); break;
                case "golem":   // the ground breaks in rings, moving outward: step into the ring that has just broken
                    { Shout("Landslide"); var c = transform.position; Ring(c, Radius + 2.2f, .9f * q, 1.1f); yield return Windup(.9f * q); CameraRig.Kick(.4f); for (int k = 1; k < 3; k++) { int n = 7 + k * 5; float r = Radius + 1.4f + k * 2.9f; for (int i = 0; i < n; i++) Ring(c + Way(i * 360f / n) * r, 1.45f, .75f * q, .9f); yield return Wait(.78f * q); CameraRig.Kick(.3f); } yield return Wait(.8f); break; }
                case "witch":   // a circle drawn round you, open on one side, then the middle
                    { Shout("The circle closes"); var c = hero.transform.position; int gap = Random.Range(0, 10); for (int i = 0; i < 10; i++) if (i != gap && i != (gap + 1) % 10) { Ring(c + Way(i * 36) * 4.1f, 1.3f, 1.5f * q, .9f, true); yield return Wait(.05f); } yield return Windup(.55f * q); Ring(c, 3, 1.15f * q, 1.3f); yield return Windup(1.1f * q); yield return Wait(.8f); break; }
                case "demon":   // rows, like a mown field: stand in the row that has been cut
                    { Shout("The harvest"); var d = To(hero); var side = Vector3.Cross(Vector3.up, d); var c = hero.transform.position - d * 8; for (int k = 0; k < (fury ? 3 : 2); k++) { for (int i = -3; i <= 3; i++) if ((i + k & 1) == 0) Beam(Ground(c + side * i * 2.3f, 3), d, 16, 2.2f, 1.05f * q, 1.1f); yield return Windup(1.08f * q); yield return Wait(.12f); } yield return Wait(.9f); break; }
                case "rusk":   // comes down on you, and asks again
                    Shout("Toll! Toll! Toll!"); for (int i = 0; i < 3; i++) { hero = Combat.NearestHero(transform.position); if (!hero) break; aim = To(hero); yield return Leap(hero.transform.position, 1.9f, 1, .8f * q); } yield return Wait(1.1f); break;
                case "crow":   // goes up, and crosses the ground three times
                    {
                        Shout("The sky goes dark"); for (float t = 0; t < .4f;) { if (!Combat.Paused) t += Time.deltaTime; lift = t / .4f * 5; yield return null; } Hidden = true; sr.enabled = false; for (int i = 0; i < 3; i++)
                        {
                            hero = Combat.NearestHero(transform.position); if (!hero) break; var h = hero.transform.position; for (int k = 0; k < 10; k++) { var p = Ground(h + Way(Random.Range(0, 360)) * 6.5f, 1); if (Combat.Clear(h, p)) { agent.Warp(p); break; } } var d = aim = To(hero); Turn(d); Beam(transform.position, d, 13, 2.7f, .85f * q, 1); yield return Wait(.72f * q); sr.enabled = true; lift = 1; yield return Dash(d, 12, .3f); sr.enabled = false; for (int f = 0; f < 6; f++) Combat.Burst(transform.position + Vector3.up, new Color(.2f, .16f, .3f), 4, 3, .22f);
                        }
                        lift = 0; Up(); yield return Wait(1.1f); break;
                    }
                case "drowned":   // walls of water with one gap in each
                    Shout("The tide comes in"); for (int w = 0; w < (fury ? 3 : 2); w++) { yield return Windup(.75f * q); var d = aim = To(hero); var side = Vector3.Cross(Vector3.up, d); int gap = Random.Range(-1, 2); for (int i = -4; i <= 4; i++) if (i != gap && i != gap + 1) Throw(transform.position + side * i * 1.15f, d, .8f, 6.5f); Sound.Play("magic", .6f); yield return Wait(.55f * q); } yield return Wait(.8f); break;
                case "kraken":   // arms out of the sand from every side
                    Shout("Every arm at once"); for (int i = 0; i < (fury ? 8 : 6); i++) { hero = Combat.NearestHero(transform.position); if (!hero) break; var h = hero.transform.position; var d = Way(i * 137); Beam(Ground(h - d * 4.5f, 3), d, 9, 1.7f, .95f * q, 1); yield return Windup(.36f * q); } yield return Wait(1.3f); break;
                case "reddrake":   // breath swept across, and the ground stays hot
                    { Shout("Furnace"); var d = To(hero); int turnTo = Random.value < .5f ? 1 : -1; for (int i = -2; i <= 2; i++) { var e = aim = Quaternion.Euler(0, i * 24 * turnTo, 0) * d; Beam(transform.position, e, 11, 2.6f, .8f * q, 1, true); yield return Windup(.26f * q); } yield return Wait(1.5f); break; }
                case "dragon":   // eight cold roads, then the eight between them, and ice where you stood
                    { Shout("The last winter"); float a = Random.Range(0, 45f); for (int k = 0; k < (fury ? 3 : 2); k++) { for (int i = 0; i < 8; i++) Beam(transform.position, Way(a + i * 45 + k * 22.5f), 13, 1.8f, 1.2f * q, .72f); if (hero) Ring(hero.transform.position, 1.7f, 1.6f * q, .6f, true); yield return Windup(1.15f * q); CameraRig.Kick(.3f); yield return Wait(.2f); } yield return Wait(1); break; }
                case "sunwyrm":   // under the sand, up beneath you, and glass thrown in all directions
                    {
                        Shout("She hears you"); for (int k = 0; k < 2; k++)
                        {
                            for (float t = 0; t < .35f;) { if (!Combat.Paused) t += Time.deltaTime; lift = -Tall * Mathf.Min(1, t / .35f); yield return null; } lift = 0; Hidden = true; sr.enabled = false; float puff = 0;
                            for (float t = 0; t < 1.5f;) { hero = Combat.NearestHero(transform.position); if (!hero) break; if (!Combat.Paused) { float dt = Time.deltaTime; t += dt; var to = Combat.Flat(hero.transform.position - transform.position); if (to.magnitude < .6f) break; if (agent.isOnNavMesh) agent.Move(to.normalized * Mathf.Min(to.magnitude, 6.6f * dt)); if ((puff -= dt) < 0) { puff = .07f; Fx.Play("dust", transform.position + Vector3.up * .1f, 1, null, 0, false, false, 15); } } yield return null; }
                            Ring(transform.position, 2.9f, .85f * q, 1.2f); yield return Wait(.83f * q); Up(); CameraRig.Kick(.4f); for (int i = 0; i < 10; i++) Throw(transform.position, Way(i * 36 + k * 18), .7f, 7); Sound.Play("magic", .6f); yield return Wait(.5f);
                        }
                        yield return Wait(1); break;
                    }
                case "lodger": yield return Lodge(hero, q); break;   // FieldStrand.cs
                case "porter":   // the stair itself: broad steps of light come down on you one after the other, and one step stays dark each time
                    {
                        Shout("Mind the step"); for (int w = 0; w < (fury ? 3 : 2); w++)
                        {
                            hero = Combat.NearestHero(transform.position); if (!hero) break; var d = aim = To(hero); Turn(d); var side = Vector3.Cross(Vector3.up, d); int dark = Random.Range(1, 5); var from = transform.position + d * (Radius + .4f);
                            for (int i = 0; i < 6; i++) if (i != dark) Beam(Ground(from + d * (i * 2.1f + 1) - side * 8, 3), side, 16, 2, (1.25f + i * .09f) * q, .95f); yield return Windup(1.8f * q); CameraRig.Kick(.3f); yield return Wait(.25f);
                        }
                        if (hero) { aim = To(hero); Turn(aim); Beam(transform.position, aim, 14, 1.7f, .8f * q, 1.15f); yield return Windup(.82f * q); } yield return Wait(1.1f); break;
                    }
                case "douter": yield return Douter(hero, q); break;   // HollinBoss.cs
                case "crabtree": yield return Trodden(q); break;   // see TangleTricks.cs
                case "mirelord":   // the bell: rings of sound, each with the gaps where the last was solid
                    Shout("The bell"); for (int k = 0; k < (fury ? 4 : 3); k++) { yield return Windup(.55f * q); Sound.Play("quest", .5f, .3f); jolt = 1; for (int i = 0; i < 12; i++) Throw(transform.position, Way(i * 30 + k * 15), .75f, 5.5f); if (hero) Ring(hero.transform.position, 1.8f, 1.1f, .8f, true); yield return Wait(.3f * q); } yield return Wait(1.1f); break;
            }
        }
        void Throw(Vector3 from, Vector3 dir, float power, float speed) { var at = transform.position; Projectile.Fire(from + dir * Radius, dir, speed, 16, .42f, Shot, false, false, null, h => h.Hurt(Rules.FoeHit(def, h.M, power * Power, Combat.I.Shelter), at)); }
        IEnumerator Leap(Vector3 to, float r, float power, float time)
        {
            Turn(to - transform.position); var at = Ground(to); Ring(at, r, time, power); yield return Windup(time * .5f); var from = transform.position; float fly = time * .46f; for (float t = 0; t < fly;) { if (!Combat.Paused) { t += Time.deltaTime; lift = Mathf.Sin(Mathf.Clamp01(t / fly) * Mathf.PI) * 2.4f; if (agent.isOnNavMesh) agent.Move((at - from) * Mathf.Min(Time.deltaTime / fly, 1)); } yield return null; }
            lift = 0; CameraRig.Kick(.25f); Fx.Play("dust", transform.position + Vector3.up * .2f, r * .8f, null, 0, false, false, 15); yield return Wait(.22f);
        }
        static readonly System.Collections.Generic.HashSet<string> Signed = new System.Collections.Generic.HashSet<string> { "warlord", "golem", "witch", "demon", "rusk", "crow", "drowned", "kraken", "reddrake", "dragon", "sunwyrm", "mirelord", "lodger", "porter", "douter", "crabtree" };
        /// Any clean counter wears a guard down, whatever the weapon.
        public void Chip() { if (Alive && !Broken && !Hidden && shield > 0 && --shield == 0) Break(); }
    }
}
