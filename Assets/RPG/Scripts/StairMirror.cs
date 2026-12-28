using System.Linq;
using UnityEngine;

namespace RPG
{
    /// A bronze mirror on a post. It has three or four notches, and each turn moves it to the next one. StairBeam works out where the light goes.
    public class StairMirror : MonoBehaviour, IInteractable
    {
        public Transform head; public Transform[] aims; public int at; [HideInInspector] public StairBeam beam; float turned = -9;
        public Transform Aim => aims[at]; public string Prompt => beam.Live && beam.Reaches(this) ? "Turn the mirror" : "Turn the mirror (no light on it yet)"; public Vector3 Position => transform.position; public bool Usable => Game.I != null && beam && !beam.Lit;
        void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public void Interact() { if (Time.time - turned < .2f) return; turned = Time.time; at = (at + 1) % aims.Length; Sound.Play("move", .8f, 0, .7f); beam.Trace(true); }
        /// Turns to the side that throws light from one place to the other.
        public void Face(Vector3? from, bool now) { var d = (Aim.position - head.position).normalized; if (from is Vector3 f) d = (d + (f - head.position).normalized).normalized; d.y *= .35f; if (d.sqrMagnitude < .01f) d = Vector3.forward; want = Quaternion.LookRotation(d); if (now) head.rotation = want; }
        Quaternion want = Quaternion.identity; void Update() => head.rotation = Quaternion.RotateTowards(head.rotation, want, 420 * Time.deltaTime);
    }
}
