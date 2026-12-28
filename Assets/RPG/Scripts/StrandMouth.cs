using UnityEngine;

namespace RPG
{
    /// Where high water closes a way. It says so, and what to do.
    public class StrandMouth : MonoBehaviour, IInteractable
    {
        public string what = "The way", loot, quest; Nudge hint; void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public string Prompt => what + " is under water. Ring a tide bell"; public Vector3 Position => transform.position; public bool Usable => Game.I != null && !Game.I.Fighting && StrandTide.In;
        public void Interact() { Sound.Play("cancel", .6f); UI.Toast("Under water. Ring a tide bell to send the sea out", "tide_in"); hint.Failed(); }
        void Start() => hint = Nudge.For(gameObject, "tide_" + loot, "There's sand under all that. If the sea would just move over.", "Ring a tide bell. When the sea has gone out, we can walk across.", () => Game.I.State.Flag(loot));
        void Update() { if (!StrandTide.In || !string.IsNullOrEmpty(quest) && !Game.I.State.Active(quest)) hint.Progress(); }
    }
}
