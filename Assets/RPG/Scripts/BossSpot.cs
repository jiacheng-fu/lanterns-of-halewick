using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Visible boss. Only appears while its quest is active.
    public class BossSpot : MonoBehaviour, IInteractable
    {
        public string quest, flag; public string[] group; public string[] taunt; public string speaker;
        public string Prompt => "Challenge " + speaker; public Vector3 Position => transform.position;
        public bool Usable => Game.I != null && Game.I.State.Active(quest) && !Game.I.State.Flag(flag);
        void OnEnable() { PlayerController.Interactables.Add(this); GameState.Changed += Refresh; }
        void Start() => Refresh();
        void OnDisable() { PlayerController.Interactables.Remove(this); GameState.Changed -= Refresh; }
        void Refresh() { foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = Usable; }
        void LateUpdate() { if (Camera.main) transform.rotation = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0); }
        public void Interact() => Game.I.Run(Go());
        IEnumerator Go() { yield return UI.Say(speaker, null, taunt); Game.I.StartBattle(group, flag); }
    }
}
