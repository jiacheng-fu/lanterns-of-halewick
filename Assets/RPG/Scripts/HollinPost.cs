using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// An old stone post with a place for a lantern. Stand the light in it and stay close until it takes. What it gives back is something Gran gave away.
    public class HollinPost : Pickup, IInteractable
    {
        public string title; /// Who comes to put it out: one group after another.
        public string[] waves; [TextArea] public string[] memory; public float time = 9, big = 24; public GameObject fire, cold; Renderer ring; public static readonly List<HollinPost> All = new List<HollinPost>(); void Awake() => All.Add(this); public float Wide { get; private set; } bool busy; float away; readonly List<FieldEnemy> mine = new List<FieldEnemy>(); float next;
        bool Lit => Game.I.State.Flag(flag); public new bool Usable => base.Usable && !busy && HollinLamp.I; public new string Prompt => HollinLamp.Carried ? label : "Needs a flame from the great lamp";
        string IInteractable.Prompt => Prompt; bool IInteractable.Usable => Usable; void IInteractable.Interact() => Interact();
        public new void Interact()
        {
            if (!HollinLamp.Carried) { Game.I.Run(UI.Say(title, null, new[] { "A stone post with a hollow in it, the size of a lantern. It needs a flame from the great lamp. Gran keeps that, up at the lighthouse on the Point." })); return; } if (Usable) StartCoroutine(Hold());
        }
        void Update() { if ((next -= Time.unscaledDeltaTime) > 0 || !Game.I || Game.I.State == null) return; next = .4f; bool on = busy || Lit; if (fire && fire.activeSelf != on) fire.SetActive(on); bool blue = !on && (string.IsNullOrEmpty(needsQuest) || Game.I.State.Active(needsQuest)); if (cold && cold.activeSelf != blue) cold.SetActive(blue); }
        IEnumerator Hold()
        {
            busy = true; var lamp = HollinLamp.I; lamp.Stand = this; next = 0; Sound.Play("open", .6f); Wide = 7; float k = 0; int wave = 0; mine.Clear(); if (waves.Length > 0) CombatHud.Say(transform.position + Vector3.up * 2.2f, "Stay by the light", UI.Gold, 1.2f); if (!ring) { ring = GroundMark.Disc(transform, new Color(1, .78f, .36f, .4f)); ring.transform.localPosition = Vector3.up * .12f; } ring.enabled = true;
            while (k < 1)
            {
                yield return null; if (Combat.Paused) continue; var p = PlayerController.I; if (!p) yield break; float dt = Time.deltaTime, far = Combat.Flat(p.transform.position - transform.position).magnitude; if (far > 20 || Game.I.State.party.All(m => m.hp <= 0)) { Stop(lamp); yield break; }   // left, or lost: it can be tried again
                mine.RemoveAll(f => !f || !f.Alive); if (wave < waves.Length && k >= .04f + .82f * wave / waves.Length && mine.Count < 3) Come(waves[wave++].Split(',')); bool close = far < Wide + 1.5f; if (!close && (away -= dt) < 0) { away = 5; CombatHud.Say(p.transform.position + Vector3.up * 1.5f, "Stay by the light", UI.Gold, 1.1f); } if (close) k += dt / time * (mine.Count > 0 ? .4f : 1); Wide = Mathf.Lerp(7, 10, k); ring.transform.localScale = Vector3.one * Wide * 2 * k;
            }
            var s = Game.I.State; s.SetFlag(flag); bool home = item == "glim" && s.Done("h15"); if (!home) s.Add(item, count);   // she is not waiting for it any more: it goes on her shelf by itself
            Stop(lamp); Sound.Play("quest", .8f); CameraRig.Kick(.15f); Combat.Burst(transform.position + Vector3.up * 1.6f, new Color(1, .8f, .42f), 50, 7, .24f); foreach (var f in Combat.Foes.ToList()) if (f && f.Alive && !f.Boss && Combat.Flat(f.transform.position - transform.position).magnitude < big) f.Fade(); GameState.Notify();
            for (float t = 0; t < 2.2f; t += Time.deltaTime) yield return null; while (Game.I.Busy) yield return null; if (memory.Length > 0) Game.I.Run(UI.Say(title, null, flag == "hl_south" && s.Done("l4") ? new[] { "Far down the coast there is a lamp on the north head, where it was dark for so long.", "You lift the lantern before you set it down. One long, two short. Are you there.", "For a while there is nothing. Then, very slowly, by somebody who has had to look it up in a book: two long. I'm here." } : home ? memory.Append("From the Point you can see her window. Somebody has just put something on the shelf.").ToArray() : memory));
        }
        void Stop(HollinLamp lamp) { busy = false; if (lamp) lamp.Stand = null; if (ring) ring.enabled = false; next = 0; mine.Clear(); }
        void OnDestroy() { All.Remove(this); if (HollinLamp.I && HollinLamp.I.Stand == this) HollinLamp.I.Stand = null; }
        void Come(string[] ids)
        {
            float a = Random.Range(0, 360f); int n = 0; foreach (var id in ids) for (int i = 0; i < 16; i++) { var at = transform.position + Quaternion.Euler(0, a + n * 100 + i * 41, 0) * Vector3.forward * (10.5f - i * .25f); if (!Zone.Snap(at, 2, out var on) || Mathf.Abs(on.y - transform.position.y) > 4 || !Zone.Reachable(PlayerController.I.transform.position, on)) continue; var f = Combat.Spawn(id, on, null); if (f) { f.Rouse(); f.Sworn = true; mine.Add(f); } n++; break; }
            Sound.Play("m_beast", .5f); CombatHud.Say(transform.position + Vector3.up * 2.2f, "Something wants it out", new Color(1, .7f, .4f), 1.1f);
        }
    }
}
