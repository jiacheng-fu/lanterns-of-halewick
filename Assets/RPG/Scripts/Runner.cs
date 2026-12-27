using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// A pickpocket on the run. Quick at first, but tires; touch them and they give up.
    public class Runner : Attraction
    {
        public Vector3 from; public CharacterSprite crier; NavMeshAgent feet; CharacterSprite body; float age, think, talk = 2, gone; bool caught; public bool Caught => caught;
        static readonly string[] Taunts = { "Too slow!", "Mind the cobbles!", "Not today!", "It's only a purse!" }, Puffs = { "Oh, my knees...", "Huff... huff...", "Can we... talk?" };
        public override string Prompt => ""; public override bool Usable => false; public override string Badge => "m_goal_fight"; public override void Interact() { }
        void Awake() { id = Region + "_runner"; kind = "runner"; }
        void Start() { body = Happenings.Person("Body", new[] { "Mask-M-01", "Ranger-M-01", "Adult-M-009" }[Random.Range(0, 3)], transform.position, transform.parent, out feet, 5); S.SetFlag("seen_" + id); }
        float Pace => age < 1.8f ? PlayerController.I.Quick * 1.2f : Mathf.Lerp(PlayerController.I.Quick * .92f, PlayerController.I.Quick * .55f, Mathf.InverseLerp(9, 26, age));
        protected override void Update()
        {
            if (!feet) return; transform.position = feet.transform.position; bool hold = Game.I.Busy; feet.isStopped = hold; body.Velocity = hold ? Vector3.zero : feet.velocity; if (hold || caught) return; float dt = Time.deltaTime; age += dt; think -= dt; feet.speed = Pace; var me = PlayerController.I.transform.position; float d = Combat.Flat(me - transform.position).magnitude;
            if (d < 1.3f && Mathf.Abs(me.y - transform.position.y) < 1.6f) { caught = true; Game.I.Run(Stop()); return; }
            if (age > 70 || d > 48 || Game.I.Fighting) { if ((gone += dt) > 1.5f) { UI.Toast("The pickpocket got away"); Away(); } return; } gone = 0;
            if ((talk -= dt) < 0 && d < 16) { talk = Random.Range(4, 7f); CombatHud.Say(transform.position + Vector3.up * 1.1f, age > 18 ? Puffs[Random.Range(0, Puffs.Length)] : Taunts[Random.Range(0, Taunts.Length)], new Color(1, .9f, .75f), .85f); if (Random.value < .4f) Sparks.Emit(transform.position + Vector3.up * .6f, UI.Gold, 3, 1.5f, .14f); }
            if (think > 0 && (feet.hasPath && feet.remainingDistance > 1.5f || feet.pathPending)) return; think = d < 5 ? .8f : 1.6f; Vector3 best = default; float top = -999;
            for (int i = 0; i < 24; i++) { var o = Random.insideUnitCircle.normalized * Random.Range(8, 20f); if (!Crowd.Roomy(transform.position + new Vector3(o.x, 0, o.y), 2, .25f, out var p) || !Crowd.Town(p) || Portal.Near(p, 9) || i < 16 && Vector3.Dot(Combat.Flat(p - transform.position).normalized, Combat.Flat(transform.position - me).normalized) < .1f || !Zone.Reachable(transform.position, p)) continue; float score = (p - me).magnitude + 1.4f * Vector3.Dot((p - transform.position).normalized, (transform.position - me).normalized) * 9; if (score > top) { top = score; best = p; } } if (top > -999) feet.SetDestination(best);
        }
        IEnumerator Stop()
        {
            feet.isStopped = true; Sound.Play("break", .5f); Face(transform.position); body.Face(PlayerController.I.transform.position - transform.position); Combat.Burst(transform.position + Vector3.up * .8f, UI.Gold, 18, 3, .16f); int t = Tier(transform.position);
            yield return UI.Say("Pickpocket", SpriteBank.Face(body.sheet), new[] { "All right, all right! You run like somebody owes you money.", "Here. It's mostly buttons." });
            yield return UI.Choose(new[] { new Option("Give the purse back"), new Option("Keep it yourself") }, new Rect(1090, 620, 600, 130), false, null, "The purse is heavier than buttons."); S.Count("purses", 1);
            if (UI.Choice == 1) { int g = Gold(t, 3.4f); S.gold += g; Sound.Play("coin", .8f); UI.Toast($"You keep {g} gold. Nobody saw.", "gold"); } else { S.Bless("fortune", "thanks", 300); Prize(t, 1, "A grateful owner gives you"); UI.Toast("Word gets round. " + GameData.Boon("fortune").line, "t_save"); if (crier) CombatHud.Say(crier.transform.position + Vector3.up * 1.1f, "Bless you!", new Color(1, .95f, .8f)); }
            GameState.Notify(); Away();
        }
        void Away() { if (body) Fx.Play("dust", feet.transform.position + Vector3.up * .3f, 1, null, 0, false, false, 14); if (feet) Destroy(feet.gameObject); Destroy(gameObject); }
    }
}
