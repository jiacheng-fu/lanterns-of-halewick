using UnityEngine;

namespace RPG
{
    /// Leads to another scene when used. Can be locked until a quest is done.
    public class Door : MonoBehaviour, IInteractable
    {
        public string scene, spawn, label = "Enter", needs, locked = "It's locked."; public Vector3 Position => transform.position; public string Prompt => label; public bool Usable => Game.I != null && !Game.I.Fighting;
        void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public void Interact() { if (!string.IsNullOrEmpty(needs) && !Game.I.State.Done(needs)) { Sound.Play("cancel"); Game.I.Run(UI.Say(null, null, new[] { locked })); return; } Sound.Play("door"); Game.I.Travel(scene, spawn); }
    }
}
