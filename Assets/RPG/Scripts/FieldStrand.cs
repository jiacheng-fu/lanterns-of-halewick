using System.Collections;
using System.Linq;
using UnityEngine;

namespace RPG
{
    public partial class FieldEnemy
    {
        int rung; float soaked = 99; static bool shown;
        /// A party far below its level hardly dents the shell, and every turn the cold of the sea takes more out of them than the last.
        IEnumerator Lodge(Hero hero, float q) { float gulf = BossSpot.Now && BossSpot.Now.Depth > 0 ? 1 : Rules.Gulf; ward = 1 / (gulf * gulf); if (gulf > 1 && rung > 0) Undertide(); return rung++ % 2 == 0 ? HighWater(hero, q) : BothClaws(hero, q); }
        void Undertide() { foreach (var h in Combat.Heroes.Where(h => h && h.Alive).ToList()) h.Hurt(Mathf.CeilToInt(h.M.MaxHp * .42f * (Rules.Gulf - 1) * (1 + rung * .3f) / (h.Leader ? 1 : .45f)), h.transform.position + Vector3.back, true); if (PlayerController.I) CombatHud.Say(PlayerController.I.transform.position + Vector3.up * 2.2f, "The sea is too cold for you", new Color(.6f, .82f, .95f), 1.3f); }
        /// Both claws close on you from the sides, one strip of ground after another. A strip that has been hit is safe: step out into it, then get clear of the door.
        IEnumerator BothClaws(Hero hero, float q)
        {
            Shout("Both claws"); for (int k = 0; k < (fury ? 2 : 1); k++)
            {
                hero = Combat.NearestHero(transform.position); if (!hero) break; var d = aim = To(hero); Turn(d); float a = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; float len = Mathf.Clamp(Combat.Flat(hero.transform.position - transform.position).magnitude + 4, 9, 13);
                foreach (float w in new[] { 58f, 35, 12 }) { foreach (int s in new[] { -1, 1 }) Beam(transform.position, Way(a + s * w), len, w < 20 ? 2.6f : 3.2f, (w > 50 ? 1.05f : .95f) * q, w < 20 ? 1.15f : .9f); yield return Windup((w > 50 ? .62f : .5f) * q); } yield return Wait(.5f * q);
            }
            Shout("Slam"); Ring(transform.position, Radius + 2.4f, .95f * q, 1.2f); yield return Windup(.95f * q); CameraRig.Kick(.4f); yield return Wait(1.2f);
        }
        /// It rings the ship's bell and the sea comes over the cove, all but a few dry places. Then the water goes out, and it takes other ground with it than it came by.
        IEnumerator HighWater(Hero hero, float q)
        {
            Shout("It rings the bell"); Sound.Play("quest", .6f, 0, .62f); jolt = 1; if (!shown || soaked > 0) { shown = true; UI.Toast("The tide is coming in. Stand where the ground is not red: that stays dry", "tide_in"); } soaked = 0; yield return Windup(.5f * q); var c = transform.position; const float Wide = 2.6f, Out = 11; int n = fury ? 3 : 2; for (int k = 0; k < n; k++)
            {
                hero = Combat.NearestHero(transform.position); if (!hero) break; bool ebb = k % 2 == 1; float time = (k == 0 ? 1.55f : 1.35f) * Mathf.Lerp(1, q, .5f); int near = Mathf.RoundToInt((hero.transform.position.z - c.z) / Wide); var dry = new float?[9]; for (int i = 0; i < 9; i += 1) if ((i + k) % 3 == 0) dry[i] = c.x + Random.Range(-6.5f, 6.5f);
                { int i = Mathf.Clamp(near + 4 + (Random.value < .5f ? 1 : -1), 0, 8); dry[i] = Mathf.Clamp(hero.transform.position.x + (Random.value < .5f ? 1 : -1) * Random.Range(1.6f, 2.8f), c.x - 8, c.x + 8); }   // always one within reach of you
                for (int i = 0; i < 9; i++) { float z = c.z + (i - 4) * Wide; if (dry[i] is float x) { Wash(x + 1.7f, c.x + Out, z, Wide, time, ebb); Wash(c.x - Out, x - 1.7f, z, Wide, time, ebb); } else Wash(c.x - Out, c.x + Out, z, Wide, time, ebb); }
                if (StrandTide.I) StartCoroutine(StrandTide.I.Surge(c.y + .34f, time, .15f, .8f)); Shout(ebb ? "And out" : "The tide comes in"); yield return Wait(time); Sound.Play("magic", .6f); CameraRig.Kick(.35f); yield return Wait(.35f);
            }
            Shout("Its door is full of water"); yield return Wait(2.2f);
        }
        void Wash(float from, float to, float z, float wide, float time, bool ebb) { if (to - from < .8f) return; var at = Ground(new Vector3(ebb ? from : to, transform.position.y, z), 1.2f); at.x = ebb ? from : to; at.z = z; GroundMark m = null; m = GroundMark.Line(at, ebb ? Vector3.right : Vector3.left, to - from, wide - .1f, time, this, () => { if (Combat.Heroes.Any(h => h && h.Leader && h.Alive && m.Covers(h.transform.position))) soaked++; Land(m, .95f); for (float x = from + 1; x < to; x += 3.4f) Combat.Burst(new Vector3(x, transform.position.y + .4f, z), new Color(.75f, .95f, 1), 5, 3.4f, .22f); }); }
        /// Knocked off its feet by the ship's bell: a great one only slows down.
        public void Swept(Vector3 from) { if (!Alive || Hidden) return; Chill(3); Chip(); if (!Boss && agent.isOnNavMesh) { agent.Move(Combat.Flat(transform.position - from).normalized * 2.4f); wait = Mathf.Max(wait, 1.4f); } }
    }
    public partial class Hero
    {
        static float rang = -99;
        /// The Ship's Bell: a perfect dodge calls a small tide of your own.
        void Undertow() { if (M.charm != "charm_bell" || Time.time - rang < 4) return; rang = Time.time; Sound.Play("quest", .5f, 0, .7f); Fx.Play("wave", transform.position + Vector3.up * .5f, 2, new Color(.7f, .95f, 1), 0, false, false, 16); Combat.Burst(transform.position + Vector3.up * .3f, new Color(.75f, .95f, 1), 34, 7, .24f); CombatHud.Say(transform.position + Vector3.up * 1.5f, "Undertow!", new Color(.6f, .9f, 1), 1.1f); foreach (var f in Combat.Foes.ToList()) if (f && Combat.Flat(f.transform.position - transform.position).magnitude - f.Radius < 5.5f) f.Swept(transform.position); }
    }
}
