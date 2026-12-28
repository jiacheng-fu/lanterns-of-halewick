using System.Collections;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Visible boss. Appears while its quest is active, and the fight happens right where it stands.
    public class BossSpot : MonoBehaviour, IInteractable
    {
        public string quest, flag; public string[] group; public string[] taunt; public string speaker; public static BossSpot Now; System.Collections.Generic.List<ItemStack> bag; System.Collections.Generic.List<(string id, string weapon, string armor, string charm)> worn; FieldEnemy boss; MonsterSprite body;
        public string Prompt => shade ? "Face the shadow of " + speaker : "Challenge " + speaker; bool shade; float look; /// How deep the shadow in this fight is, or 0 for the foe itself.
        public int Depth { get; private set; } public Vector3 Position => transform.position; bool Here => Game.I != null && (string.IsNullOrEmpty(quest) || Game.I.State.Active(quest)) && !Game.I.State.Flag(flag);
        public bool Usable => (Here || shade) && !boss;
        void OnEnable() { PlayerController.Interactables.Add(this); GameState.Changed += Refresh; } void Start() { body = GetComponentInChildren<MonsterSprite>(); int n = 0; if (body && group != null) foreach (var id in group) if (!GameData.Enemies[id].boss) body.Follower(id, transform.position + Quaternion.Euler(0, 180 * n++ + 90 - 180, 0) * Vector3.forward * 3.6f + Vector3.forward * 1.2f); Refresh(); } void OnDisable() { PlayerController.Interactables.Remove(this); GameState.Changed -= Refresh; }
        void Refresh() { shade = Game.I != null && Game.I.State != null && Echo.Waiting(quest) && !Here; if (body) body.Shade = shade; foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = Usable; if (body) foreach (var m in body.mates) if (m) m.GetComponent<SpriteRenderer>().enabled = Usable && !shade; }
        void LateUpdate()
        {
            if (Camera.main) transform.rotation = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0); var p = PlayerController.I; if ((look -= Time.deltaTime) < 0) { look = .8f; bool was = shade; if (was != (Echo.Waiting(quest) && !Here)) Refresh(); }
            if (shade && !boss && p && Random.value < Time.deltaTime * 9 && Vector3.Distance(p.transform.position, transform.position) < 34) Sparks.Emit(transform.position + new Vector3(Random.Range(-1.4f, 1.4f), Random.Range(.1f, 2.6f), .2f), new Color(.5f, .36f, 1), 1, .7f, .13f, 1.4f);
            if (boss && boss.Alive && p && Vector3.Distance(p.transform.position, transform.position) > 45) { foreach (var f in Combat.Foes.ToList()) if (f) Destroy(f.gameObject); boss = null; if (body) { foreach (var m in body.mates) m.Reset_(); body.Reset_(); } Refresh(); }   // ran away: the boss waits again
        }
        public void Interact() => Game.I.Run(shade ? Echo.Meet(this) : Go());
        IEnumerator Go()
        {
            var q = string.IsNullOrEmpty(quest) ? null : GameData.Quest(quest); if (q != null && Lesson.On && Ahead.Steep(q)) { yield return UI.Say(null, null, new[] { $"This fight suits level {Ahead.Suits(q)}. You are level {Ahead.Level}. {(Ahead.Suits(q) - Ahead.Level > 5 ? "One blow would finish you. " : "")}The menu has a page called What next, with ways to get stronger." }); yield return UI.Choose(new[] { new Option("Come back later"), new Option("Fight anyway") }, new Rect(1090, 620, 600, 130)); if (UI.Choice != 1) yield break; }
            var s = Game.I.State; if (Lesson.On && Hungry(s))
            {   // nobody should walk into the hardest fight so far on their last legs because they forgot to eat
                yield return UI.Choose(new[] { new Option("Eat first", "from the bag", true, PlayerController.QuickHeal(s)), new Option("Fight now"), new Option("Not yet") }, new Rect(1090, 560, 600, 130), title: "You are hurt already"); if (UI.Choice != 0 && UI.Choice != 1) yield break;
                if (UI.Choice == 0) { foreach (var m in s.party) for (int i = 0; i < 40 && m.hp < m.MaxHp * .85f && PlayerController.QuickHeal(s) is string food; i++) if (!s.Use(food, m)) break; Sound.Play("potion", .8f); foreach (var h in Combat.Heroes) if (h && h.Alive) Combat.Burst(h.transform.position + Vector3.up * .6f, new Color(.5f, 1, .55f), 16, 2.2f, .16f); }
            }
            yield return UI.Say(speaker, null, Tale.Taunt(quest) ?? taunt); yield return Conversation.Voices(quest, true); Begin(); }
        static bool Hungry(GameState s) => PlayerController.QuickHeal(s) != null && s.party.Any(m => m.hp < m.MaxHp * .65f);
        /// After a defeat: everyone is on their feet a little way off, with what was in the bag before the fight.
        public void Again() { var s = Game.I.State; if (bag != null) s.items = bag; if (worn != null) foreach (var w in worn) { var m = s.Party(w.id); if (m != null) (m.weapon, m.armor, m.charm) = (w.weapon, w.armor, w.charm); } foreach (var m in s.party) m.Restore(); boss = null; if (body) { foreach (var m in body.mates) m.Reset_(); body.Reset_(); } Refresh(); var p = PlayerController.I; p.Party(); for (int i = 0; i < 12; i++) { var at = transform.position + Quaternion.Euler(0, i * 30, 0) * Vector3.forward * 9; if (Zone.Snap(at, 2, out var on) && Combat.Clear(transform.position, on)) { p.Warp(on); break; } } GameState.Notify(); }
        public void Begin(int depth = 0)
        {
            Now = this; Depth = depth; worn = Game.I.State.party.Select(m => (m.id, m.weapon, m.armor, m.charm)).ToList(); bag = Game.I.State.items.Select(i => new ItemStack { id = i.id, count = i.count }).ToList();
            foreach (var f in Combat.Foes.ToList()) if (f) Destroy(f.gameObject); int n = 0, few = Game.I.State.party.Count, escort = few > 2 ? 9 : few - 1;   // two heroes never face three
            if (depth > 0)
            {
                Fx.Play("darkburst", transform.position + Vector3.up * 1.4f, 2.6f, new Color(.5f, .4f, .9f), 0, false, false, 14); boss = Combat.Spawn(Echo.Make(quest, depth, Ahead.Level), transform.position, null, true); if (boss) boss.Died = () => Echo.Won(quest, depth);
            }
            else foreach (var id in group) { bool b = GameData.Enemies[id].boss; if (!b && escort-- <= 0) continue; var e = Combat.Spawn(id, b ? transform.position : body && n < body.mates.Count ? body.mates[n++].At : transform.position + Quaternion.Euler(0, 180 * n++, 0) * Vector3.right * 4, null, b); if (b) { boss = e; Tale.Weaken(e, quest); boss.Died = () => { Game.I.State.SetFlag(flag); GameState.Notify(); }; } }
            Refresh(); CameraRig.Kick(.4f); if (boss) Sound.Cry(boss.def.voice, 1); if (depth == 0 && Rules.Mercy < 1) UI.Toast($"{speaker} is still sore from last time, and hits less hard", "m_goal_fight");
        }
    }
}
