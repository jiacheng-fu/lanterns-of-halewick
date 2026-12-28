using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

namespace RPG
{
    /// The ways of fighting that set one creature apart from another. Each gives a clear warning and has an answer.
    public partial class FieldEnemy
    {
        bool Special(float far)
        {
            switch (def.style)
            {
                case "burst": return true; case "leap": return far > 3 || Random.value < .25f; case "burrow": return far > 3.2f || Random.value < .35f; case "orbit": case "guard": case null: return false;
                case "mend": return Hurt() && Random.value < .7f; case "blink": return Random.value < .45f; case "lob": return Random.value < .4f; default: return false;
            }
        }
        FieldEnemy Hurt() => Combat.Foes.Where(f => f && f.Alive && f != this && f.hp < f.maxHp * .75f && Vector3.Distance(f.transform.position, transform.position) < 11).OrderBy(f => (float)f.hp / f.maxHp).FirstOrDefault();
        Color Shot => def.shot == default ? new Color(.7f, .4f, 1) : def.shot;
        static Vector3 Ground(Vector3 p, float r = 2) => NavMesh.SamplePosition(p, out var h, r, NavMesh.AllAreas) ? h.position : p;

        IEnumerator Trick(Hero hero, Vector3 d)
        {
            switch (def.style)
            {
                case "leap":
                    {   // crouches, then comes down where you stood
                        Turn(d); if (def.id == "horror" && Random.value < .4f) { yield return Howl(); break; } var at = Ground(hero.transform.position); GroundMark m = null; float r = 1.35f + Radius * .6f; m = GroundMark.Circle(at, r, .95f, this, () => { Land(m, def.special == "Cheap Shot" || def.special == "Boarding Leap" ? def.specialPower : 1.2f); Fx.Play("dust", m.At + Vector3.up * .2f, r * .9f, null, 0, false, false, 15); CameraRig.Kick(.12f); Sound.Any("hit", 3, .45f); });
                        yield return Windup(.5f); Sound.Cry(def.voice, .35f, .2f); var from = transform.position; for (float t = 0; t < .43f;) { if (!Combat.Paused) { t += Time.deltaTime; float k = Mathf.Clamp01(t / .43f); lift = Mathf.Sin(k * Mathf.PI) * 2.1f; if (agent.isOnNavMesh) agent.Move((at - from) * Mathf.Min(Time.deltaTime / .43f, 1)); } yield return null; } lift = 0; yield return Wait(.3f); break;
                    }
                case "burrow":
                    {   // goes under and follows as a line of dust; keep moving
                        for (float t = 0; t < .35f;) { if (!Combat.Paused) t += Time.deltaTime; lift = -Tall * Mathf.Min(1, t / .35f); yield return null; } lift = 0;
                        Hidden = true; sr.enabled = false; float puff = 0; for (float t = 0; t < 1.5f && hero;) { if (!Combat.Paused) { float dt = Time.deltaTime; t += dt; var to = Combat.Flat(hero.transform.position - transform.position); if (to.magnitude < .5f) break; if (agent.isOnNavMesh) agent.Move(to.normalized * Mathf.Min(to.magnitude, 6.2f * dt)); if ((puff -= dt) < 0) { puff = .09f; Fx.Play("dust", transform.position + Vector3.up * .1f, .55f, null, 0, false, false, 16); } } yield return null; }
                        GroundMark m = null; m = GroundMark.Circle(transform.position, 1.7f, .7f, this, () => { Land(m, 1.25f); Fx.Play("dust", m.At + Vector3.up * .3f, 1.5f, null, 0, false, false, 14); Combat.Burst(m.At + Vector3.up * .3f, new Color(.6f, .45f, .3f), 18, 5, .24f); CameraRig.Kick(.16f); Sound.Any("hit", 3, .5f); });
                        yield return Wait(.68f); Up(); for (float t = 0; t < .16f; t += Time.deltaTime) { lift = Mathf.Sin(t / .16f * Mathf.PI) * .7f; yield return null; } lift = 0; yield return Wait(.45f); break;
                    }
                case "blink":
                    {   // gone, then behind you with a ring of shots
                        Combat.Burst(transform.position + Vector3.up * Tall * .5f, Shot, 16, 3, .2f); Sound.Play("spell", .35f, .15f); Hidden = true; sr.enabled = false; yield return Wait(.45f); if (!hero) { Up(); break; }
                        for (int i = 0; i < 8; i++) { var p = Ground(hero.transform.position + Quaternion.Euler(0, Random.Range(0, 360), 0) * Vector3.forward * Random.Range(4.2f, 6), 1); if (!Combat.Clear(hero.transform.position, p)) continue; agent.Warp(p); break; }
                        Up(); Combat.Burst(transform.position + Vector3.up * Tall * .5f, Shot, 16, 3, .2f); Turn(hero.transform.position - transform.position); yield return Windup(.65f); Sound.Play("magic", .55f); for (int i = 0; i < 8; i++) Shoot(Quaternion.Euler(0, i * 45 + 22, 0) * d, .7f, Shot, 6.5f); yield return Wait(.35f); break;
                    }
                case "lob":
                    {   // seeds, ink and spores that lie where they fall for a while
                        if (def.special != null) CombatHud.Say(transform.position + Vector3.up * Tall, def.special, new Color(1, .8f, .6f)); int n = def.champ ? 4 : def.id == "wyrm" ? 3 : 2; for (int i = 0; i < n && hero; i++) { var at = Ground(hero.transform.position + (i == 0 ? Vector3.zero : new Vector3(Random.Range(-3.4f, 3.4f), 0, Random.Range(-3.4f, 3.4f)))); GroundMark m = null; m = GroundMark.Circle(at, 1.6f, 1.05f, this, () => { Land(m, .9f); Fx.Play("darkburst", m.At + Vector3.up * .5f, 1, Color.Lerp(Color.white, Shot, .6f), 0, false, false, 17); if (def.trait != "Ember") Hazard.Leave(m.At, 1.6f, 3.2f, def, .28f, Shot); Sound.Any("hit", 3, .3f); }); yield return Windup(.28f); } yield return Wait(.6f); break;
                    }
                case "mend":
                    {   // break its guard or bring it down before it finishes
                        var ill = Hurt(); if (!ill) break; CombatHud.Say(transform.position + Vector3.up * Tall, "Mending song", new Color(.7f, 1, .6f)); Fx.Play("rune", transform.position + Vector3.up * .08f, 1.2f, new Color(.6f, 1, .5f), 0, false, true, 9); yield return Windup(1.1f); if (ill && ill.Alive) { ill.Mend(Mathf.RoundToInt(ill.maxHp * .22f)); if (ill.shield < ill.def.shield) ill.shield++; Sound.Play("heal", .5f); } break;
                    }
                case "burst":
                    {   // swells up; get clear, or stop it first
                        if (Combat.Flat(hero.transform.position - transform.position).magnitude > 2.4f) { yield return Dash(d, 1.8f, .3f); yield return Wait(.1f); if (Combat.Flat(hero.transform.position - transform.position).magnitude > 2.4f) break; }
                        GroundMark m = null; Sound.Cry(def.voice, .7f, .05f, 1.1f, "bite"); m = GroundMark.Circle(transform.position, 2.1f, 1.05f, this, () => { Land(m, 1.5f); if (Voiced) Sound.Cry(def.voice, .6f, .1f, 1, "die"); Combat.Burst(m.At + Vector3.up * .5f, Shot, 40, 6, .26f); CameraRig.Kick(.2f); Sound.Play("break", .5f); Blown(); Died?.Invoke(); Fade(); }); for (float t = 0; t < 1.2f;) { if (!Combat.Paused) t += Time.deltaTime; float k = 1 + t * .9f + Mathf.Sin(t * 40) * .06f; sr.transform.localScale = Vector3.one * baseScale * k; yield return null; } break;
                    }
            }
        }
        /// Bolts that come down in a ring, with a safe middle.
        IEnumerator Forks(Hero hero)
        {
            CombatHud.Say(transform.position + Vector3.up * Tall, "Storm call", new Color(.8f, .75f, 1)); Sound.Play("spell", .5f); var mid = hero.transform.position; for (int i = 0; i < 6; i++) { var at = Ground(mid + Quaternion.Euler(0, i * 60, 0) * Vector3.forward * 2.7f); GroundMark m = null; m = GroundMark.Circle(at, 1.35f, 1.15f, this, () => { Land(m, 1); Fx.Play("pillar", m.At, 1, new Color(.8f, .8f, 1), 0, false, false, 18); Combat.Burst(m.At + Vector3.up * .4f, new Color(.7f, .7f, 1), 10, 5, .2f); }); } yield return Windup(.8f); yield return Wait(.5f);
        }
        IEnumerator Howl() { CombatHud.Say(transform.position + Vector3.up * Tall, "Howl", new Color(.8f, .7f, 1)); Sound.Cry(def.voice, .8f); GroundMark m = null; float r = Radius + 3; m = GroundMark.Circle(transform.position, r, 1, this, () => { Land(m, 1.1f); for (int i = 0; i < 8; i++) Fx.Play("dust", m.At + Quaternion.Euler(0, i * 45, 0) * Vector3.forward * r * .7f + Vector3.up * .3f, 1, null, 0, false, false, 13); CameraRig.Kick(.3f); }); yield return Windup(1); foreach (var f in Combat.Foes) if (f && f != this && Vector3.Distance(f.transform.position, transform.position) < 14) f.Engaged = true; }
        public void Rouse() => Engaged = true;
        void Up() { Hidden = false; sr.enabled = true; sr.transform.localScale = Vector3.one * baseScale; }

        /// A nest mother sends out her young, a few at a time, for as long as she stands.
        void Brood(float dt)
        {
            young.RemoveAll(y => !y || !y.Alive); if ((brooding += dt) < (young.Count == 0 ? 2.5f : 6) || young.Count >= 4) return; brooding = 0; var e = GameData.Fit(brood, def.tier).Copy(); e.small = true; e.hp = Mathf.Max(1, e.hp / 3); e.height *= .72f; e.xp = Mathf.Max(1, e.xp / 5); e.gold = Mathf.Max(1, e.gold / 6); e.dropChance = 0; e.shield = 1;
            for (int i = 0; i < 2; i++) { var y = Combat.Spawn(e, transform.position + Quaternion.Euler(0, Random.Range(0, 360), 0) * Vector3.forward * (Radius + 1.4f), home); if (!y) continue; y.Engaged = true; y.Power = .6f; young.Add(y); Fx.Play("dust", y.transform.position + Vector3.up * .3f, .8f, null, 0, false, false, 16); } Sound.Cry(def.voice, .6f, .1f); jolt = 1;
        }
        void Split()
        {
            var e = def.Copy(); e.small = true; e.champ = false; e.trait = null; e.name = "Small " + GameData.Enemies[def.id].name; e.hp = Mathf.Max(8, def.hp / 4); e.height = def.height * .66f; e.xp = Mathf.Max(1, def.xp / 5); e.gold = Mathf.Max(1, def.gold / 5); e.dropChance = 0; e.shield = 1;
            for (int i = 0; i < 2; i++) { var y = Combat.Spawn(e, transform.position + Quaternion.Euler(0, i * 180 + Random.Range(0, 90), 0) * Vector3.forward * 1.1f, home); if (y) { y.Engaged = true; y.wait = .8f; y.Power = .7f; } }
        }
        /// Keeps its distance and its purse, and is gone if you dawdle.
        void Escape(float dt)
        {
            var hero = Combat.NearestHero(transform.position); float dist = hero ? Combat.Flat(hero.transform.position - transform.position).magnitude : 99; if (!Engaged || flee == 0) { if (!Engaged && dist > 9) { agent.isStopped = false; agent.speed = 1.6f; if ((wait -= dt) < 0) { wait = Random.Range(2f, 4); var c = Random.insideUnitCircle * 6; agent.SetDestination(Ground(spot + new Vector3(c.x, 0, c.y))); } if (agent.velocity.sqrMagnitude > .05f) Turn(agent.velocity); return; } Engaged = true; flee = 24; CombatHud.Say(transform.position + Vector3.up * Tall, "Mine! All mine!", UI.Gold); Sound.Cry(def.voice, .6f, .1f); }
            if (dist < 16 && Time.time - snarled > 2.6f) { snarled = Time.time + Random.value; Sound.Cry(def.voice, .4f, .1f, 1, "bite"); }   // it jeers as it runs, so it can be followed by ear
            flee -= dt; if (Random.value < dt * 5) Sparks.Emit(transform.position + Vector3.up * .5f, UI.Gold, 1, 1.5f, .16f); if (flee < 0 || dist > 34) { CombatHud.Say(transform.position + Vector3.up * Tall, "Gone!", UI.Dim); Fade(); return; }
            agent.isStopped = false; agent.speed = 5.5f; Turn(agent.velocity); if ((wait -= dt) > 0 && agent.hasPath && agent.remainingDistance > 1) return; wait = .7f; Vector3 best = transform.position; float score = -99; var away = hero ? Combat.Flat(transform.position - hero.transform.position).normalized : Vector3.forward;
            for (int i = 0; i < 12; i++) { var p = transform.position + Quaternion.Euler(0, Random.Range(-110, 110), 0) * away * Random.Range(5f, 11); if (!NavMesh.SamplePosition(p, out var h, 1.5f, NavMesh.AllAreas) || !Combat.Clear(transform.position, h.position)) continue; float v = hero ? (h.position - hero.transform.position).magnitude : 0; if (NavMesh.FindClosestEdge(h.position, out var e, NavMesh.AllAreas)) v += Mathf.Min(3, e.distance); if (v > score) { score = v; best = h.position; } } agent.SetDestination(best);
        }
    }

    /// Ground that burns, stings or freezes for a few seconds after an attack.
    public class Hazard : MonoBehaviour
    {
        float left, tick, radius, power; EnemyDef by; Color c; Renderer disc; Color base0;
        public static void Leave(Vector3 at, float radius, float time, EnemyDef by, float power, Color c)
        {
            foreach (var o in FindObjectsOfType<Hazard>()) if ((o.transform.position - at).sqrMagnitude < 1) { o.left = Mathf.Max(o.left, time); return; }
            var g = new GameObject("Hazard"); var h = g.AddComponent<Hazard>(); h.left = time; h.radius = radius; h.by = by; h.power = power; h.c = c; g.transform.position = at + Vector3.up * .02f; h.disc = GroundMark.Disc(g.transform, new Color(c.r, c.g, c.b, .34f)); h.base0 = h.disc.material.color; h.disc.transform.localScale = Vector3.one * radius * 2;
        }
        void Update()
        {
            if (Combat.Paused) return; float dt = Time.deltaTime; left -= dt; if (left <= 0) { Destroy(gameObject); return; } disc.material.color = new Color(base0.r, base0.g, base0.b, base0.a * Mathf.Clamp01(left)); if (Random.value < dt * 16) { var o = Random.insideUnitCircle * radius * .9f; Sparks.Emit(transform.position + new Vector3(o.x, .15f, o.y), c, 1, 1.1f, .2f, .7f); }
            if ((tick -= dt) > 0) return; tick = .7f; foreach (var a in Combat.Heroes.ToList()) if (a && a.Alive && a.Leader && Combat.Flat(a.transform.position - transform.position).magnitude < radius) a.Hurt(Rules.FoeHit(by, a.M, power, Combat.I.Shelter), transform.position, true);
        }
    }
}
