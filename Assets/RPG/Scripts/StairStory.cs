using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Something to look at or somebody to talk to that has different things to say before and after the thing under the hills is gone.
    public class StairStory : MonoBehaviour, IInteractable
    {
        public string label, heading; [TextArea] public string[] before, after; int at; public string Prompt => label; public Vector3 Position => transform.position; public bool Usable => Game.I != null;
        void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public void Interact() { var p = Game.I.State.Done("m5") && after.Length > 0 ? after : before; Sound.Play("page", .7f); Game.I.Run(UI.Say(heading, null, new[] { p[at++ % p.Length] })); }
    }
}
