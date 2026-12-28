using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Chest, herb or lost object. Each has a unique flag so it is only taken once.
    public class Pickup : MonoBehaviour, IInteractable
    {
        public string flag, item, needsQuest, label = "Open"; public int count = 1, gold; public bool vanish = true;
        bool Taken => Game.I.State.Flag(flag);
        public string Prompt => label; public Vector3 Position => transform.position;
        /// Not in the middle of a boss fight: a second try puts the bag back as it was.
        public bool Usable => Game.I != null && !Taken && !(Combat.I && Combat.I.Boss) && (string.IsNullOrEmpty(needsQuest) || Game.I.State.Active(needsQuest));
        void OnEnable() { PlayerController.Interactables.Add(this); GameState.Changed += Refresh; }
        void Start() => Refresh();
        void OnDisable() { PlayerController.Interactables.Remove(this); GameState.Changed -= Refresh; }
        void Refresh() { if (Game.I != null && vanish) foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = !Taken && (string.IsNullOrEmpty(needsQuest) || Game.I.State.Active(needsQuest)); }
        public void Interact()
        {
            var s = Game.I.State; s.SetFlag(flag); var m = new List<string>();
            if (!string.IsNullOrEmpty(item)) { s.Add(item, count); m.Add($"Found {GameData.Items[item].name}{(count > 1 ? " x" + count : "")}!"); }
            if (Armoury.Extra(flag) is string more) { s.Add(more); m.Add($"Found {GameData.Items[more].name}!"); }
            if (gold > 0) { s.gold += gold; m.Add($"Found {gold} gold!"); }
            GameState.Notify(); Sound.Play(gold > 0 ? "coin" : "open", .8f); foreach (var t in m) UI.Toast(t, m.Count > 1 && t == m[m.Count - 1] && gold <= 0 ? Armoury.Extra(flag) : item);
        }
    }
}
