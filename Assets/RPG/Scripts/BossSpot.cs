using System.Collections;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Visible boss. Appears while its quest is active, and the fight happens right where it stands.
    public class BossSpot : MonoBehaviour, IInteractable
    {
        public string quest, flag; public string[] group; public string[] taunt; public string speaker; public static BossSpot Now; System.Collections.Generic.List<ItemStack> bag; FieldEnemy boss; MonsterSprite body;
        public string Prompt => "Challenge " + speaker; public Vector3 Position => transform.position; bool Here => Game.I != null && (string.IsNullOrEmpty(quest) || Game.I.State.Active(quest)) && !Game.I.State.Flag(flag);
        public bool Usable => Here && !boss;
        void OnEnable() { PlayerController.Interactables.Add(this); GameState.Changed += Refresh; } void Start() { body = GetComponentInChildren<MonsterSprite>(); int n = 0; if (body && group != null) foreach (var id in group) if (!GameData.Enemies[id].boss) body.Follower(id, transform.position + Quaternion.Euler(0, 180 * n++ + 90 - 180, 0) * Vector3.forward * 3.6f + Vector3.forward * 1.2f); Refresh(); } void OnDisable() { PlayerController.Interactables.Remove(this); GameState.Changed -= Refresh; }
        void Refresh() { foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = Usable; if (body) foreach (var m in body.mates) if (m) m.GetComponent<SpriteRenderer>().enabled = Usable; }
        void LateUpdate()
        {
            if (Camera.main) transform.rotation = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0); var p = PlayerController.I;
            if (boss && boss.Alive && p && Vector3.Distance(p.transform.position, transform.position) > 45) { foreach (var f in Combat.Foes.ToList()) if (f) Destroy(f.gameObject); boss = null; if (body) { foreach (var m in body.mates) m.Reset_(); body.Reset_(); } Refresh(); }   // ran away: the boss waits again
        }
        public void Interact() => Game.I.Run(Go());
        IEnumerator Go()
        {
            var q = string.IsNullOrEmpty(quest) ? null : GameData.Quest(quest); if (q != null && Lesson.On && Ahead.Steep(q)) { yield return UI.Say(null, null, new[] { $"This fight suits level {Ahead.Suits(q)}. You are level {Ahead.Level}. {(Ahead.Suits(q) - Ahead.Level > 5 ? "One blow would finish you. " : "")}The menu has a page called What next, with ways to get stronger." }); yield return UI.Choose(new[] { new Option("Come back later"), new Option("Fight anyway") }, new Rect(1090, 620, 600, 130)); if (UI.Choice != 1) yield break; }
            yield return UI.Say(speaker, null, Tale.Taunt(quest) ?? taunt); yield return Conversation.Voices(quest, true); Begin(); }
        /// After a defeat: everyone is on their feet a little way off, with what was in the bag before the fight.
        public void Again() { var s = Game.I.State; if (bag != null) s.items = bag; foreach (var m in s.party) m.Restore(); boss = null; if (body) { foreach (var m in body.mates) m.Reset_(); body.Reset_(); } Refresh(); var p = PlayerController.I; p.Party(); for (int i = 0; i < 12; i++) { var at = transform.position + Quaternion.Euler(0, i * 30, 0) * Vector3.forward * 9; if (Zone.Snap(at, 2, out var on) && Combat.Clear(transform.position, on)) { p.Warp(on); break; } } GameState.Notify(); }
        public void Begin()
        {
            Now = this; bag = Game.I.State.items.Select(i => new ItemStack { id = i.id, count = i.count }).ToList();
            foreach (var f in Combat.Foes.ToList()) if (f) Destroy(f.gameObject); int n = 0, few = Game.I.State.party.Count, escort = few > 2 ? 9 : few - 1;   // two heroes never face three
            foreach (var id in group) { bool b = GameData.Enemies[id].boss; if (!b && escort-- <= 0) continue; var e = Combat.Spawn(id, b ? transform.position : body && n < body.mates.Count ? body.mates[n++].At : transform.position + Quaternion.Euler(0, 180 * n++, 0) * Vector3.right * 4, null, b); if (b) { boss = e; Tale.Weaken(e, quest); boss.Died = () => { Game.I.State.SetFlag(flag); GameState.Notify(); }; } }
            Refresh(); CameraRig.Kick(.4f); if (boss) Sound.Play(boss.def.voice, 1);
        }
    }
}
