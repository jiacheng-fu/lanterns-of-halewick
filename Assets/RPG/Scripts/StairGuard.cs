using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// The high court. Ombur is as dark as the inside of the rock, and nothing does him much harm until light falls on him. Three mirrors stand round the court:
    /// turn one and it follows him for a while, then it has to cool before it can be used again. So you fight your way from one to the next.
    public class StairGuard : MonoBehaviour
    {
        public string quest = "r3"; public Transform source; public StairGuardMirror[] mirrors; public const float Holds = 9, Cools = 7, Dark = .3f, Bright = 1.25f; StairBeam.Ray2 ray; readonly List<Vector3> way = new List<Vector3>();
        FieldEnemy foe; StairGuardMirror on; float left, bot, said, idle, sweep, press, lasted; public bool Lit => on && left > 0; public static StairGuard I; /* the mirror that shines on him now */ public Vector3? Glass => Lit ? on.head.position : (Vector3?)null; public bool Fighting => foe && foe.Alive;
        void Start() { I = this; ray = new StairBeam.Ray2(transform, .5f); foreach (var m in mirrors) m.guard = this; }
        void Update()
        {
            if (!foe || !foe.Alive) { foe = BossSpot.Now && BossSpot.Now.quest == quest ? Combat.Foes.FirstOrDefault(f => f && f.Alive && f.Boss) : null; if (foe) { bot = 3; lasted = 0; said = Time.time; foe.Struck += (by, broken) => { if (!Lit && !broken && Time.time - said > 2.6f) { said = Time.time; CombatHud.Say(foe.transform.position + Vector3.up * foe.Tall * .7f, "Too dark", new Color(.7f, .72f, .9f), 1); } }; UI.Toast("Your blows slide off him. Turn a mirror and put him in the light"); idle = 17; foreach (var m in mirrors) m.ready = 0; } else { if (on) Out(); return; } }
            if (Combat.Paused) return; float dt = Time.deltaTime; foreach (var m in mirrors) if (m != on) m.ready -= dt; foe.ward = (Lit || foe.Broken ? Bright : Dark) / Rules.Gulf;   // a party far below his level hardly marks him, even in the light
             if (Lit) idle = 0; else if ((idle += dt) > 20) { idle = 0; var at = mirrors.Where(m => m.ready <= 0).OrderBy(m => (m.transform.position - PlayerController.I.transform.position).sqrMagnitude).FirstOrDefault(); if (at) { CombatHud.Say(at.head.position + Vector3.up, "This mirror!", UI.Gold, 1.2f); CombatHud.Cue(UI.K("E", "A"), "Turn a mirror on him", 3); } }
            // the stair is kept clear: he brings a step down on whoever lies there, and on friends who stand too long to help
            Hero down = null; foreach (var h in Combat.Heroes) if (h && !h.Alive) { down = h; break; } if (!down) sweep = 2; else if (foe.Shading) sweep = Mathf.Max(sweep, 1.2f); else if (!foe.Broken && (sweep -= dt) < 0) { sweep = 3.6f; foe.Sweep(down.transform.position); }
            // too far below his level, and the dark itself wears you down: it says so, it grows heavier with time, and only his light stops it
            lasted += dt; if (Rules.Gulf > 1 && !Lit && !foe.Broken) { if ((press -= dt) < 0) { press = 2; foreach (var h in Combat.Heroes.Where(h => h && h.Alive).ToList()) h.Hurt(Mathf.CeilToInt(h.M.MaxHp * .2f * (Rules.Gulf - 1) * (1 + lasted / 30) / (h.Leader ? 1 : .45f)), h.transform.position + Vector3.back, true); CombatHud.Say(PlayerController.I.transform.position + Vector3.up * 2.2f, "The dark is too heavy for you", new Color(.7f, .72f, .9f), 1.3f); } } else press = Mathf.Max(press, 1.5f);
            if (Lit) { left -= dt; way.Clear(); way.Add(source.position); way.Add(on.head.position); way.Add(foe.transform.position + Vector3.up * foe.Tall * .55f); ray.Draw(way, foe.Hidden ? .4f : Mathf.Clamp01(left * 2)); on.head.rotation = Quaternion.LookRotation(((way[0] - way[1]).normalized + (way[2] - way[1]).normalized).normalized); if (left <= 0) Out(); }
            else if (Combat.Bot && (bot -= dt) < 0) { var p = PlayerController.I.transform.position; var m = mirrors.Where(x => x.ready <= 0).OrderBy(x => (x.transform.position - p).sqrMagnitude).FirstOrDefault(); if (m) { Turn(m); bot = Mathf.Lerp(9, 2.5f, Combat.BotSkill); } }   // the computer has to run there as well, so it is made to wait
        }
        public void Turn(StairGuardMirror m) { on = m; left = Holds; Sound.Play("spell", .7f, 0, 1.3f); CameraRig.Kick(.15f); Combat.Burst(foe.transform.position + Vector3.up * foe.Tall * .5f, UI.Gold, 26, 5, .24f); CombatHud.Say(foe.transform.position + Vector3.up * foe.Tall, "In the light!", UI.Gold, 1.3f); foe.Chip(); }
        void Out() { if (on) on.ready = Cools; on = null; left = 0; way.Clear(); ray.Draw(way, 0); if (foe) foe.ward = Dark / Rules.Gulf; }
    }
    public partial class FieldEnemy
    {
        /// How much of a blow gets through. Below one while something shields it.
        [System.NonSerialized] public float ward = 1;
        /// A step comes down on this spot. The mark is there long enough to walk out of.
        public void Sweep(Vector3 at) { if (!Alive || Hidden) return; CombatHud.Say(transform.position + Vector3.up * Tall, "Keep the stair clear", UI.Gold, 1.4f); Ring(at, 2.6f, 1.2f, .8f); }
        /// Light in the eyes: whatever it was doing is over, and for a while it only stands there. Great foes lose a piece of their guard and nothing else.
        public void Dazzle(float time) { if (!Alive || Hidden) return; Chip(); if (Boss || Straw || Broken) return; if (act != null) StopCoroutine(act); acting = false; drawn = -1; lift = 0; sr.transform.localScale = Vector3.one * baseScale; stagger = Mathf.Max(stagger, time); CombatHud.Say(transform.position + Vector3.up * Tall, "Dazzled", new Color(1, .95f, .7f), .9f); }
    }
    /// The Porter's Glass, a charm: whoever wears it and dodges at the last moment throws light at everything round them.
    public static class StairGlass
    {
        const string Id = "stairglass"; const float Reach = 5.5f, Rest = 5; static float last = -99;
        public static void Flash(Hero h) { if (h.M.charm != Id || Time.time - last < Rest && Time.time >= last) return; last = Time.time; var at = h.transform.position; Fx.Play("pillar", at, 1.8f, new Color(1, .95f, .7f), 0, false, false, 16); Combat.Burst(at + Vector3.up, new Color(1, .95f, .7f), 40, 8, .2f); Sound.Play("magic", .6f, 0, 1.4f); foreach (var f in Combat.Foes.ToList()) if (f && f.Alive && Combat.Flat(f.transform.position - at).magnitude < Reach + f.Radius) f.Dazzle(1.8f); }
    }
}
