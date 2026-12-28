using UnityEngine;

namespace RPG
{
    /// One of the three mirrors round the high court, see StairGuard.
    public class StairGuardMirror : MonoBehaviour, IInteractable
    {
        public Transform head; [HideInInspector] public StairGuard guard; [HideInInspector] public float ready;
        public string Prompt => guard.Lit ? "The light is on him" : ready > 0 ? $"This mirror is cooling: {Mathf.CeilToInt(ready)}" : "Turn the light on him"; public Vector3 Position => transform.position; public bool Usable => Game.I != null && guard && guard.Fighting;
        void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public void Interact() { if (guard.Lit || ready > 0) { Sound.Play("cancel", .5f); return; } guard.Turn(this); }
    }
}
