using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Wandering animal. Kept to a believable size next to people (a person is 1.6 units tall).
    [ExecuteAlways]
    public class Animal : MonoBehaviour, IInteractable
    {
        public string kind = "cow", sheet = "cow"; public float wander = 6; SpriteRenderer sr; NavMeshAgent agent; Vector3 home; float wait, clock, hop, idle, phase, tilt; int row = 1; bool flee; static readonly Dictionary<string, Sprite[]> bank = new Dictionary<string, Sprite[]>();
        static float Ppu(string k) => k == "cow" ? 35 : k == "sheep" ? 40 : k == "pig" ? 41 : k == "dog" ? 36 : k == "cat" ? 48 : k == "camel" ? 27 : 58; static string Line(string k) => k == "cow" ? "The cow considers you, then the grass. The grass wins." : k == "sheep" ? "Baa. Very soft." : k == "pig" ? "The pig leans on your leg. You nearly fall over." : k == "dog" ? "Good dog. The very best dog." : k == "cat" ? "The cat permits one pat. No more." : k == "camel" ? "The camel chews, and thinks less of you." : "Bok bok.";
        public string questItem, needsQuest, flag; public string Prompt => string.IsNullOrEmpty(needsQuest) ? "Pet the " + kind : "Lead the " + kind + " home"; public Vector3 Position => transform.position; bool Gone => Game.I && !string.IsNullOrEmpty(flag) && Game.I.State.Flag(flag); public bool Usable => Application.isPlaying && Game.I && !Gone && (string.IsNullOrEmpty(needsQuest) || Game.I.State.Active(needsQuest));
        public static Sprite[] Sheet(string n, string kind) { if (bank.TryGetValue(n, out var s) && s[0]) return s; var t = Resources.Load<Texture2D>("Animals/" + n); s = new Sprite[16]; int w = t.width / 4, h = t.height / 4; for (int r = 0; r < 4; r++) for (int c = 0; c < 4; c++) s[r * 4 + c] = Sprite.Create(t, new Rect(c * w, t.height - (r + 1) * h, w, h), new Vector2(.5f, 0), Ppu(kind), 0, SpriteMeshType.FullRect); return bank[n] = s; }
        void OnEnable() { sr = GetComponentInChildren<SpriteRenderer>(); if (!sr) return; sr.sprite = Sheet(sheet, kind)[row * 4]; if (Application.isPlaying) PlayerController.Interactables.Add(this); } void OnDisable() => PlayerController.Interactables.Remove(this);
        void Start() { if (!Application.isPlaying) return; agent = GetComponent<NavMeshAgent>(); agent.updateRotation = false; home = transform.position; wait = Random.Range(0, 5f); if (Gone) gameObject.SetActive(false); }
        public void Interact() { if (!string.IsNullOrEmpty(needsQuest)) { Game.I.State.SetFlag(flag); Game.I.State.Add(questItem); Sound.Play("quest", .7f); UI.Toast($"The {kind} trots off home", questItem); gameObject.SetActive(false); return; } hop = .4f; Sound.Play("move", .5f, .3f); Combat.Burst(transform.position + Vector3.up * .8f, new Color(1, .5f, .6f), 6, 1.2f, .16f); CombatHud.Say(transform.position, Line(kind), UI.Cream, .85f); Game.I.State.Count("pet_" + kind, 1); }
        /// Standing still: breathe, graze or peck, and look around.
        void Rest()
        {
            if (phase == 0) phase = Random.Range(1f, 9f); if (idle == 0 && row != 1 && row != 3) row = Random.value < .5f ? 1 : 3; idle += Time.deltaTime; float t = (idle + phase) % 7, side = row == 1 ? -1 : row == 3 ? 1 : 0, want = 0; bool bird = kind == "chicken";
            if (bird && t < 2.2f) want = Mathf.Max(0, Mathf.Sin(t * 13)) * 26 * side; else if ((kind == "cow" || kind == "sheep" || kind == "pig" || kind == "camel") && t < 3.6f) want = (5 + Mathf.Sin(t * 5) * 2.5f) * side; else if ((kind == "dog" || kind == "cat") && t < 1.6f) want = Mathf.Sin(t * 16) * 2.5f;
            tilt = Mathf.Lerp(tilt, want, Time.deltaTime * (bird ? 25 : 5)); if (t > 6.9f && Random.value < .12f) row = row == 1 ? 3 : 1;
        }
        void LateUpdate()
        {
            var cam = Camera.main; if (!sr || !cam) return; float tall = CameraRig.Tall(cam, transform.position); sr.transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0); sr.transform.localScale = new Vector3(1, tall, 1); if (!Application.isPlaying || !agent || !agent.isOnNavMesh) return; bool stop = Game.I && Game.I.Busy; agent.isStopped = stop; if (stop) return; hop -= Time.deltaTime; sr.transform.localPosition = Vector3.up * (hop > 0 ? Mathf.Abs(Mathf.Sin(hop * 16)) * .15f : 0);
            var v = agent.velocity; if (v.magnitude > .1f) { float x = Vector3.Dot(v, cam.transform.right); var f = cam.transform.forward; f.y = 0; float y = Vector3.Dot(v, f.normalized); row = Mathf.Abs(x) > Mathf.Abs(y) * .8f ? x > 0 ? 1 : 3 : y > 0 ? 0 : 2; clock += Time.deltaTime * (3 + v.magnitude * 2.4f); } else { clock = 0; Rest(); } if (v.magnitude > .1f) { idle = 0; tilt = 0; } sr.transform.rotation *= Quaternion.Euler(0, 0, tilt); sr.sprite = Sheet(sheet, kind)[row * 4 + (int)clock % 4]; float puff = clock > 0 ? 0 : Mathf.Sin((Time.time + phase) * (kind == "cow" || kind == "camel" ? 1.8f : 3)) * .022f; sr.transform.localScale = new Vector3(1 - puff * .5f, (1 + puff) * tall, 1);
            var p = PlayerController.I; if (kind == "chicken" && p && !p.Still && Vector3.Distance(p.transform.position, transform.position) < 1.8f && !flee) { flee = true; agent.speed = 4; var d = Combat.Flat(transform.position - p.transform.position).normalized; if (NavMesh.SamplePosition(transform.position + d * 3.5f, out var q, 2, NavMesh.AllAreas)) agent.SetDestination(q.position); wait = 1.5f; }
            if ((wait -= Time.deltaTime) > 0) return; flee = false; agent.speed = kind == "dog" ? 2.2f : .9f; wait = Random.Range(3f, 9f); var c = Random.insideUnitCircle * wander; if (NavMesh.SamplePosition(home + new Vector3(c.x, 0, c.y), out var h, 1.5f, NavMesh.AllAreas)) agent.SetDestination(h.position);
        }
    }
}
