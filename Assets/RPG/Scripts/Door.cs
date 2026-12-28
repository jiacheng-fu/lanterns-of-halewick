using UnityEngine;

namespace RPG
{
    /// Leads to another scene when used. Can be locked until a quest is done.
    public class Door : MonoBehaviour, IInteractable
    {
        public string scene, spawn, label = "Enter", needs, locked = "It's locked."; public virtual Vector3 Position => transform.position; public virtual string Prompt => Shut ? shut ??= Place + locked : label; string shut; public virtual bool Usable => Game.I != null && !Game.I.Fighting;
        /// Locked until a quest is done.
        public bool Shut => !string.IsNullOrEmpty(needs) && Game.I != null && Game.I.State != null && !Game.I.State.Done(needs); string Place => label.StartsWith("Enter ") ? char.ToUpper(label[6]) + label.Substring(7) + ". " : "";
        void Start() { if (scene == "Interiors" || label.StartsWith("Enter")) DoorMark.On(this); }   // a boat is not a door
        void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public virtual void Interact() { if (Shut) { Sound.Play("cancel"); Game.I.Run(UI.Say(null, null, new[] { locked })); return; } Sound.Play("door"); Game.I.Travel(scene, spawn); }
    }
}
