using UnityEngine;

namespace RPG
{
    /// Filled pots that the goblins leave about, so nobody has to go without.
    public class HoneyShelf : MonoBehaviour, IInteractable
    {
        public const int Full = 5; public string Prompt => Game.I.State.Count(Honey.Pot) >= Full ? $"Honey pots. You have {Game.I.State.Count(Honey.Pot)}, plenty" : "Take honey pots"; public Vector3 Position => transform.position; public bool Usable => Honey.Known;
        void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public void Interact() { var s = Game.I.State; int n = Full - s.Count(Honey.Pot); if (n <= 0) { Sound.Play("cancel", .4f); return; } s.Add(Honey.Pot, n); Sound.Play("wood3", .6f); UI.Toast($"Took {n} honey pot{(n > 1 ? "s" : "")}", Honey.Pot); }
    }
}
