using System.Collections;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RPG
{
    public partial class FieldEnemy
    {
        // ---------------------------------------------------------------- honey
        Honey bait, bored; float patience, squabble, fooled = -99, felt; public static FieldEnemy Baited;
        /// The one great foe that has a sweet tooth. The others have their minds on you.
        public bool Sweet => def.id == "crabtree"; public bool Wary => Time.time - fooled < 13; static readonly System.Collections.Generic.HashSet<string> dead = new System.Collections.Generic.HashSet<string> { "v_sister", "v_glassbell", "v_drownedhand", "v_weedwife", "v_oldguard", "v_reader", "v_gloom", "v_reaper", "v_drownwreck", "v_shade", "v_skeleton", "v_eye", "v_cultist", "v_jack", "v_drowned", "v_imp", "v_witch", "v_wisp", "v_bogman", "v_gorgon", "v_hood" }; bool Tasteless => def.voice == "m_shade" || def.voice != null && dead.Contains(def.voice) || def.id.Contains("golem") || def.id == "skeleton" || def.id == "idol" || def.style == "thief";
        /// Harmless: it stays where it is until there is something to eat. Snapped: a bramble has had it.
        [System.NonSerialized] public bool Meek, Snapped; public bool Baitable => !def.rooted && (Boss ? Sweet : !Tasteless);
        /// On its way into a bramble, or about to be: friends leave it be from the moment the pot is thrown until it is caught.
        public bool Nibbling => bait ? bait.trap && bait.trap.Set : !Boss && Baitable && Honey.Meant(transform.position, bored);
        /// Goes for honey if there is any about. Every blow takes a little off its patience; a great foe that was caught once is careful for a while.
        bool Lured(float dt) { if (Tempted(dt)) return true; if (!Meek) return false; agent.isStopped = true; Engaged = false; return true; }
        bool Tempted(float dt)
        {
            if (bait && (!bait.Down || patience <= 0)) { if (patience <= 0) bored = bait; bait = null; }
            if (!bait) { if (Honey.All.Count == 0 || def.rooted || Boss && (!Sweet || Wary) || !Boss && Tasteless) return false; var h = Honey.Best(transform.position, Honey.Smell + (Boss ? 9 : 0)); if (!h || h == bored) return false; bait = h; patience = 6; felt = hurtAt; squabble = .8f; CombatHud.Say(transform.position + Vector3.up * Tall, Boss ? "...Is that SWEET?" : "?", new Color(1, .8f, .3f)); if (Boss) Sound.Cry(def.voice, .6f, .1f); }
            if (!Boss && hurtAt > felt) { patience -= .9f; felt = hurtAt; } var to = Combat.Flat(bait.At - transform.position); Turn(to); agent.isStopped = false; agent.speed = Speed * 1.25f; if (to.magnitude > Mathf.Min(Radius + 1.6f, 2.2f + Radius * .5f)) { patience -= dt * .5f; Seek(bait.At); return true; }
            agent.isStopped = true; patience -= dt; bob += dt * 3; bait.Licked(dt); if (Random.value < dt * 8) Sparks.Emit(transform.position + Vector3.up * .4f + to.normalized * Radius, new Color(1, .75f, .25f), 1, 1.2f, .15f);
            if (!Boss && (squabble -= dt) < 0) { squabble = 1.2f; var o = Combat.Foes.FirstOrDefault(f => f && f != this && f.Alive && !f.Boss && f.bait == bait && Combat.Flat(f.transform.position - transform.position).magnitude < 3.6f); if (o) { struck = Time.time; aim = Combat.Flat(o.transform.position - transform.position).normalized; int n = Mathf.Max(1, o.maxHp / (o.def.champ ? 40 : 16)); o.Nick(n); CombatHud.Number(o.transform.position + Vector3.up * o.Tall, n, new Color(1, .8f, .4f), .8f); Claw(aim, 1, 1, Color.white); if (Random.value < .5f) CombatHud.Say(transform.position + Vector3.up * Tall, "Mine!", new Color(1, .8f, .3f)); } }
            return true;
        }
        /// The bramble shuts: guard gone, and nowhere to go for a while.
        public void Snared(float part)
        {
            if (!Alive || Boss && Broken) return; Snapped = true; fooled = Time.time; Engaged = true; bait = null; int n = Mathf.Max(1, Mathf.RoundToInt(maxHp * (Boss ? .02f : def.champ ? part * .4f : part))); hp = Mathf.Max(1, hp - n); shield = 0; Break(); broken = Boss ? 7.5f : part < .12f ? 3 : 4.5f; CombatHud.Number(transform.position + Vector3.up * Tall * .8f, n, new Color(.7f, 1, .4f), 1.3f); if (Boss) Shout("STUCK!");
        }

        // ---------------------------------------------------------------- the crab tree
        /// Roots come up wherever you have just been, one after the other, and stay. Keep walking, and not back over your own steps. Then it is out of breath.
        IEnumerator Trodden(float q)
        {
            Shout("GET OFF THE GRASS"); jolt = 1; yield return Windup(.5f * q); int n = fury ? 12 : 9; for (int i = 0; i < n; i++)
            {
                var hero = Combat.NearestHero(transform.position); if (!hero) break; Turn(To(hero)); Ring(hero.transform.position, 1.35f, .95f * q, .75f, true); Fx.Play("dust", Ground(hero.transform.position) + Vector3.up * .1f, .8f, null, 0, false, false, 15); if (i % 3 == 2) CameraRig.Kick(.08f); yield return Wait(.27f * q);
            }
            yield return Wait(1f * q); Shout("...Hff."); yield return Wait(1.5f);
        }
        /// Old bark turns most of a blow aside until something holds the tree still.
        int Bark(int n) { if (!Sweet || Broken) return n; if (Random.value < .12f) CombatHud.Say(transform.position + Vector3.up * Tall * .6f, "Bark", new Color(.85f, .75f, .55f), .75f); return Mathf.Max(1, Mathf.RoundToInt(n * .3f)); }
    }
}
