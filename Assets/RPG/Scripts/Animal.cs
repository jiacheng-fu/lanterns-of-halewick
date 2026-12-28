using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Wandering animal. Kept to a believable size next to people (a person is 1.6 units tall).
    [ExecuteAlways]
    public class Animal : MonoBehaviour, IInteractable
    {
        public string kind = "cow", sheet = "cow"; public float wander = 6; SpriteRenderer sr; NavMeshAgent agent; Vector3 home; float wait, clock, hop, idle; int row = 1; bool flee; static readonly Dictionary<string, Sprite[]> bank = new Dictionary<string, Sprite[]>();
        static float Ppu(string k) => k == "cow" ? 29.41f : k == "sheep" ? 30.3f : k == "pig" ? 30.3f : k == "dog" ? 30.3f : k == "cat" ? 34.48f : k == "camel" ? 27 : 38.46f; /* about as fine as the people: Tools/unify_sprites.py */ public static readonly string[] Kinds = { "dog", "cat", "sheep", "cow", "pig", "chicken", "camel" }; static readonly Dictionary<string, string[]> Lines = new Dictionary<string, string[]> {
            { "cow", new[] { "The cow considers you, then the grass. The grass wins.", "A long, warm, grassy breath, right in the face.", "She lets you. She was not using that side anyway." } },
            { "sheep", new[] { "Baa. Very soft.", "Your hand disappears up to the wrist.", "It smells of rain and biscuits." } },
            { "pig", new[] { "The pig leans on your leg. You nearly fall over.", "A grunt. It might be your name.", "It looks past you, at your bag. It knows." } },
            { "dog", new[] { "Good dog. The very best dog.", "The tail goes so hard the rest of the dog goes with it.", "A paw on your boot. You live here now.", "It has something to show you. It has forgotten what." } },
            { "cat", new[] { "The cat permits one pat. No more.", "A slow blink. That is high praise.", "It purrs, and looks somewhere else, so nobody will know.", "Three pats. The fourth was a mistake." } },
            { "camel", new[] { "The camel chews, and thinks less of you.", "It hums. Nobody has ever found out why.", "It lowers its head an inch. An honour." } },
            { "chicken", new[] { "Bok bok.", "Bok? Bok.", "It weighs nothing at all. It is mostly opinion." } } };
        static string Line(string k) { if (!Lines.TryGetValue(k, out var l)) return "Bok bok."; int i = Game.I.State.Tally("pet_" + k); return l[i % l.Length]; }
        float fond; bool Fond => Time.time < fond && Game.I && !Game.I.Fighting && (transform.position - home).sqrMagnitude < 45 * 45;   // a dog that has been made much of comes along for a while
        public string questItem, needsQuest, flag; public string Prompt => string.IsNullOrEmpty(needsQuest) ? "Pet the " + kind : "Lead the " + kind + " home"; public Vector3 Position => transform.position; bool Gone => Game.I && !string.IsNullOrEmpty(flag) && Game.I.State.Flag(flag); public bool Usable => Application.isPlaying && Game.I && !Gone && !(Fond && wait < 2.5f) && (string.IsNullOrEmpty(needsQuest) || Game.I.State.Active(needsQuest));
        public static Sprite[] Sheet(string n, string kind) { if (bank.TryGetValue(n, out var s) && s[0]) return s; var t = Resources.Load<Texture2D>("Animals/" + n); s = new Sprite[16]; int w = t.width / 4, h = t.height / 4; for (int r = 0; r < 4; r++) for (int c = 0; c < 4; c++) s[r * 4 + c] = Sprite.Create(t, new Rect(c * w, t.height - (r + 1) * h, w, h), new Vector2(.5f, 0), Ppu(kind), 0, SpriteMeshType.FullRect); return bank[n] = s; }
        void OnEnable() { sr = GetComponentInChildren<SpriteRenderer>(); if (!sr) return; sr.sprite = Sheet(sheet, kind)[row * 4]; if (Application.isPlaying) PlayerController.Interactables.Add(this); } void OnDisable() => PlayerController.Interactables.Remove(this);
        void Start() { if (!Application.isPlaying) return; agent = GetComponent<NavMeshAgent>(); agent.updateRotation = false; home = transform.position; wait = Random.Range(0, 5f); if (Gone) gameObject.SetActive(false); }
        public void Interact() { if (!string.IsNullOrEmpty(needsQuest)) { Game.I.State.SetFlag(flag); Game.I.State.Add(questItem); Sound.Play("quest", .7f); UI.Toast($"The {kind} trots off home", questItem); gameObject.SetActive(false); return; } hop = .4f; if (kind == "dog" || kind == "sheep") Sound.Play("c_" + kind + Random.Range(1, 3), .3f, .12f); else Sound.Play("move", .5f, .3f); Combat.Burst(transform.position + Vector3.up * .8f, new Color(1, .5f, .6f), 6, 1.2f, .16f); CombatHud.Say(transform.position + Vector3.up * 1.7f, Line(kind), UI.Cream, .85f); Game.I.State.Count("pet_" + kind, 1);
            var cam = Camera.main; var p = PlayerController.I; if (cam && p) row = Vector3.Dot(p.transform.position - transform.position, cam.transform.right) > 0 ? 1 : 3; if (agent && agent.isOnNavMesh) { agent.ResetPath(); agent.velocity = Vector3.zero; } wait = kind == "chicken" ? 1 : 4; idle = 1; act = kind == "dog" ? Wag : kind == "cat" ? Sit : Look; beat = -1; left = 0; if (kind == "dog") fond = Time.time + 40; }
        /// Moving pictures (Tools/make_animal_moves.py): for each direction 8 walking, 8 running and 8 at rest: stand, breathe, tail, tail further, head going down or sitting down, down, the same chewing or wagging, looking up. Null if there are none.
        static readonly Dictionary<string, Sprite[]> moving = new Dictionary<string, Sprite[]>(); static Dictionary<string, Vector2> strides;
        public static Sprite[] Moves(string n, string kind)
        {
            if (moving.TryGetValue(n, out var s) && (s == null || s[0])) return s; var t = Resources.Load<Texture2D>("Animals/Moves/" + n); if (!t) return moving[n] = null; s = new Sprite[96]; int w = t.width / 8, h = t.height / 12;
            for (int i = 0; i < 96; i++) s[i] = Sprite.Create(t, new Rect(i % 8 * w, t.height - (i / 8 + 1) * h, w, h), new Vector2(.5f, 0), Ppu(kind), 0, SpriteMeshType.FullRect); return moving[n] = s;
        }
        /// Metres of ground in one round of its steps: walking and running.
        public static Vector2 Strides(string kind)
        {
            if (strides == null) { strides = new Dictionary<string, Vector2>(); var c = System.Globalization.CultureInfo.InvariantCulture; foreach (var l in Resources.Load<TextAsset>("Animals/Moves/strides").text.Split('\n')) { var p = l.Trim().Split(' '); if (p.Length > 2) strides[p[0]] = new Vector2(float.Parse(p[1], c), float.Parse(p[2], c)); } } return strides.TryGetValue(kind, out var v) ? v : new Vector2(.6f, 1.6f);
        }
        static float Amble(string k) => k == "cow" ? .75f : k == "camel" ? .95f : k == "chicken" ? .55f : k == "dog" ? 1.05f : k == "cat" ? .8f : .7f;
        /// What it does while it stands about, as rest pictures (0 to 7), each held for so many hundredths of a second.
        static readonly int[] Breathe = { 0, 70, 1, 80, 0, 60, 1, 80 }, Flick = { 2, 9, 3, 12, 2, 8, 0, 14, 2, 8, 3, 13, 2, 9, 0, 30 }, Look = { 7, 90, 0, 30, 7, 70 }, Graze = { 4, 16, 5, 34, 6, 26, 5, 30, 6, 26, 5, 36, 6, 24, 5, 30, 6, 28, 5, 44, 6, 26, 5, 30, 6, 30, 4, 18, 0, 40, 1, 60 }, Peck = { 4, 7, 5, 8, 6, 8, 5, 8, 4, 7, 0, 26, 4, 6, 5, 8, 6, 9, 5, 7, 6, 8, 4, 7, 7, 55, 0, 20 }, Sit = { 4, 12, 5, 80, 6, 16, 5, 90, 6, 14, 5, 16, 6, 14, 5, 95, 6, 16, 5, 85, 6, 16, 5, 60, 4, 14, 0, 40 }, Wag = { 2, 9, 3, 9, 2, 9, 0, 9, 2, 9, 3, 9, 2, 9, 0, 9 };
        int[] act; int beat; float left, turning, rounds; Vector3 trod; int shown = -1; bool running; public float Rounds => rounds; public bool Running => running; public int Row => shown;
        int Resting(float dt)
        {
            if (act == null) { act = Breathe; beat = Random.Range(0, 4); left = Random.value; }
            if ((left -= dt) <= 0)
            {
                if (++beat * 2 >= act.Length)
                {
                    beat = 0; float r = Random.value; bool bird = kind == "chicken", pet = kind == "dog" || kind == "cat"; var pl = PlayerController.I; bool near = pl && (pl.transform.position - transform.position).sqrMagnitude < 9;
                    act = act != Breathe && r < .5f ? Breathe : bird ? r < .75f ? Peck : Look : pet ? kind == "dog" && near && r < .7f ? Wag : r < .5f ? Sit : r < .75f ? Flick : r < .88f ? Look : Breathe : r < .66f ? Graze : r < .84f ? Flick : Look;
                    if (Random.value < .16f && act != Sit) row = row == 1 ? 3 : row == 3 ? 1 : Random.value < .5f ? 1 : 3;
                }
                left = act[beat * 2 + 1] * .01f * Random.Range(.8f, 1.25f);
            }
            return 16 + act[beat * 2];
        }
        /// The picture for this moment. It turns by way of the side in between, and its feet keep step with the ground.
        void Picture(Vector3 v, float dt)
        {
            var m = Moves(sheet, kind); float pace = v.magnitude; int at;
            if (pace > .08f) { running = pace > Amble(kind) * (running ? 1.5f : 1.8f); var st = Strides(kind); rounds += Motion.Covered(new Vector2(transform.position.x - trod.x, transform.position.z - trod.z).magnitude, pace * dt) / (running ? st.y : st.x); at = (running ? 8 : 0) + ((int)(rounds * 8) & 7); act = null; }
            else { running = false; if (idle == 0 && row != 1 && row != 3 && Random.value < .7f) row = Random.value < .5f ? 1 : 3; idle += dt; at = Resting(dt); }
            trod = transform.position; if (pace > .08f) idle = 0; if (shown < 0) shown = row; if (shown != row && (turning -= dt) <= 0) { shown = ((shown - row) & 3) == 2 ? (shown & 1) == 1 ? 2 : 1 : row; turning = .09f; } sr.sprite = m[shown * 24 + at];
        }
        void LateUpdate()
        {
            var cam = Camera.main; if (!sr || !cam) return; float tall = CameraRig.Tall(cam, transform.position); sr.transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0); sr.transform.localScale = new Vector3(1, tall, 1); if (!Application.isPlaying || !agent || !agent.isOnNavMesh) return; bool stop = Game.I && Game.I.Busy; agent.isStopped = stop; hop -= Time.deltaTime; sr.transform.localPosition = Vector3.up * (hop > 0 ? Mathf.Abs(Mathf.Sin(hop * 16)) * .15f : 0);
            var v = stop ? Vector3.zero : agent.velocity; if (v.magnitude > .1f) { float x = Vector3.Dot(v, cam.transform.right); var f = cam.transform.forward; f.y = 0; float y = Vector3.Dot(v, f.normalized); bool side = row == 1 || row == 3; row = Mathf.Abs(x) > Mathf.Abs(y) * (side ? .65f : .95f) ? x > 0 ? 1 : 3 : y > 0 ? 0 : 2; }
            if (Moves(sheet, kind) != null) Picture(v, Time.deltaTime); else { clock = v.magnitude > .1f ? clock + Time.deltaTime * (3 + v.magnitude * 2.4f) : 0; sr.sprite = Sheet(sheet, kind)[row * 4 + (int)clock % 4]; } if (stop) return;
            var p = PlayerController.I; if (kind == "chicken" && p && !p.Still && Vector3.Distance(p.transform.position, transform.position) < 1.8f && !flee) { flee = true; agent.speed = 3; var d = Combat.Flat(transform.position - p.transform.position).normalized; if (NavMesh.SamplePosition(transform.position + d * 3.5f, out var q, 2, NavMesh.AllAreas)) agent.SetDestination(q.position); wait = 1.5f; }
            if (p && Fond && wait < 2.5f)
            {
                var to = p.transform.position; float far = Vector3.Distance(to, transform.position); if (far > 16) fond = 0; else if (far > 2.6f && (wait -= Time.deltaTime) < 0) { wait = .25f; agent.speed = far > 5 ? 5.4f : 3; var by = to + Combat.Flat(transform.position - to).normalized * 1.5f; if (NavMesh.SamplePosition(by, out var s, 1, NavMesh.AllAreas)) agent.SetDestination(s.position); } return;
            }
            if ((wait -= Time.deltaTime) > 0) return; flee = false; agent.speed = kind == "dog" && Random.value < .4f ? 2.6f : Amble(kind); wait = Random.Range(3f, 9f); var c = Random.insideUnitCircle * wander; if (NavMesh.SamplePosition(home + new Vector3(c.x, 0, c.y), out var h, 1.5f, NavMesh.AllAreas)) agent.SetDestination(h.position);
        }
    }
}
