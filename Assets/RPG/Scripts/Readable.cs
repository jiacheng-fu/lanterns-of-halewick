using UnityEngine;

namespace RPG
{
    /// Books, notices and curious objects. Each use shows the next text.
    public class Readable : MonoBehaviour, IInteractable
    {
        public string label = "Read", heading; [TextArea] public string[] pages; int at; public string Prompt => label; public Vector3 Position => transform.position; public bool Usable => Game.I != null && !(Combat.I && Combat.I.Boss);
        void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public void Interact() { Sound.Play("page"); Game.I.Run(UI.Say(heading, null, new[] { pages[at++ % pages.Length] })); }
    }
}
