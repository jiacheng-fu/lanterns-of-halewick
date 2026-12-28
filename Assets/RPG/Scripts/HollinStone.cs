using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// One of the four low stones in the old ring. It burns from the day the candle is lit; the Douter can put it out, and your lantern can light it again.
    public class HollinStone : MonoBehaviour, IInteractable
    {
        public GameObject fire, cold; public static readonly List<HollinStone> All = new List<HollinStone>(); public const float Wide = 2.7f; bool lit = true; float warm, next; bool fought;
        static bool On => Game.I && Game.I.State != null && Game.I.State.Done("h13"); static bool Fight => Combat.I && Combat.I.Boss && Combat.I.Boss.def.id == "douter";
        public bool Burning => lit; public bool Shining => lit && On && !Game.I.State.Flag("boss_douter"); void OnEnable() { All.Add(this); PlayerController.Interactables.Add(this); } void OnDisable() { All.Remove(this); PlayerController.Interactables.Remove(this); }
        public string Prompt => lit ? "Light your lantern at the stone" : "Light the stone from your lantern"; public Vector3 Position => transform.position; public bool Usable => Fight && HollinLamp.I && HollinLamp.I.Out == lit; public void Interact() { if (lit) HollinLamp.I.Relit(PlayerController.I); else Light(true); }
        public void Light(bool on) { if (lit != on) { Combat.Burst(transform.position + Vector3.up * 1.2f, on ? new Color(1, .76f, .36f) : new Color(.3f, .26f, .4f), 18, 3, .2f); if (on) Sound.Play("spell", .4f); } lit = on; warm = 0; Show(); }
        public void Warm(float dt) { warm += dt; if (Random.value < dt * 14) Sparks.Emit(transform.position + Vector3.up * 1.1f, new Color(1, .7f, .3f), 1, 1, .14f); if (warm > .7f) Light(true); }
        void Show() { bool on = lit && On; if (fire && fire.activeSelf != on) fire.SetActive(on); if (cold && cold.activeSelf != (!lit && On)) cold.SetActive(!lit && On); }
        void Update() { if ((next -= Time.deltaTime) > 0) return; next = .4f; if (Fight) fought = true; else if (fought) { fought = false; lit = true; } Show(); }
    }
}
