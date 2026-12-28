using UnityEngine;

namespace RPG
{
    /// What is different in the Tanglewood once something has happened: its children are there from then on, or only until then. A guest moves here instead.
    public class TangleChange : MonoBehaviour
    {
        public string quest, flag; public bool until; public Npc guest; bool shown = true, moved;
        bool Now => Game.I != null && (string.IsNullOrEmpty(quest) || Game.I.State.Done(quest)) && (string.IsNullOrEmpty(flag) || Game.I.State.Flag(flag));
        void Start() => Look(); void Update() => Look();
        void Look() { bool now = Now; if (guest && now && !moved) { moved = true; guest.Settle(transform.position); } bool on = now != until; if (on == shown) return; shown = on; foreach (Transform t in transform) t.gameObject.SetActive(on); }
    }
}
