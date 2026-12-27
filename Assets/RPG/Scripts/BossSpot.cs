using System.Collections;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Visible boss. Appears while its quest is active, and the fight happens right where it stands.
    public class BossSpot : MonoBehaviour, IInteractable
    {
        public string quest, flag; public string[] group; public string[] taunt; public string speaker; FieldEnemy boss;
        public string Prompt => "Challenge " + speaker; public Vector3 Position => transform.position; bool Here => Game.I != null && (string.IsNullOrEmpty(quest) || Game.I.State.Active(quest)) && !Game.I.State.Flag(flag);
        public bool Usable => Here && !boss;
        void OnEnable() { PlayerController.Interactables.Add(this); GameState.Changed += Refresh; } void Start() => Refresh(); void OnDisable() { PlayerController.Interactables.Remove(this); GameState.Changed -= Refresh; }
        void Refresh() { foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = Usable; }
        void LateUpdate()
        {
            if (Camera.main) transform.rotation = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0); var p = PlayerController.I;
            if (boss && boss.Alive && p && Vector3.Distance(p.transform.position, transform.position) > 45) { foreach (var f in Combat.Foes.ToList()) if (f) Destroy(f.gameObject); boss = null; Refresh(); }   // ran away: the boss waits again
        }
        public void Interact() => Game.I.Run(Go());
        IEnumerator Go() { yield return UI.Say(speaker, null, taunt); yield return Conversation.Voices(quest, true); Begin(); }
        public void Begin()
        {
            foreach (var f in Combat.Foes.ToList()) if (f) Destroy(f.gameObject); int n = 0;
            foreach (var id in group) { bool b = GameData.Enemies[id].boss; var e = Combat.Spawn(id, transform.position + (b ? Vector3.zero : Quaternion.Euler(0, 180 * n++, 0) * Vector3.right * 4), null, b); if (b) { boss = e; boss.Died = () => { Game.I.State.SetFlag(flag); GameState.Notify(); }; } }
            Refresh(); CameraRig.Kick(.4f); if (boss) Sound.Play(boss.def.voice, 1);
        }
    }
}
