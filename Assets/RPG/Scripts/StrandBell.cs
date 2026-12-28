using UnityEngine;

namespace RPG
{
    /// A tide bell: a post, a beam and a bell from some ship or other. The sea does what it says, which nobody here finds odd.
    public class StrandBell : MonoBehaviour, IInteractable
    {
        public Transform bell; float swing; void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public string Prompt => StrandTide.In ? "Ring the tide bell: low water" : "Ring the tide bell: high water"; public Vector3 Position => transform.position; public bool Usable => Game.I != null && !Game.I.Fighting && StrandTide.I && !StrandTide.I.Moving;
        public void Interact()
        {
            swing = 1; Sound.Play("quest", .55f, 0, .62f); bool out_ = StrandTide.In; StrandTide.I.Turn(); CombatHud.Say(transform.position + Vector3.up * 1.4f, out_ ? "The sea goes out" : "The sea comes in", new Color(.75f, .93f, 1), 1);
        }
        void Update() { if (Game.I && PlayerController.I && !Combat.Paused && Time.frameCount % 15 == 0 && Combat.Flat(PlayerController.I.transform.position - transform.position).magnitude < 6) Lesson.Want("tide"); if (swing <= 0 || !bell) return; swing = Mathf.Max(0, swing - Time.deltaTime * .3f); bell.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 8) * 34 * swing); }
    }
}
