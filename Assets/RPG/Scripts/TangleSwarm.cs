using UnityEngine;

namespace RPG
{
    /// A swarm that left home because nobody told it the news. It follows honey, and where there is an empty skep close by it moves in.
    public class TangleSwarm : MonoBehaviour, IInteractable
    {
        public string flag; public Transform skep; public string[] told; Vector3 home; float lost; bool shown = true, going; const string Quest = "tw2";
        bool Here => Game.I != null && Game.I.State.Active(Quest) && !Game.I.State.Flag(flag); public string Prompt => "Listen to the bees"; public Vector3 Position => transform.position; public bool Usable => Here && !going && !Game.I.Fighting;
        Nudge help; static readonly System.Collections.Generic.List<TangleSwarm> all = new System.Collections.Generic.List<TangleSwarm>(); public static bool Any(Vector3 at, float r) => all.Exists(s => s.Here && !s.going && Combat.Flat(s.transform.position - at).magnitude < r);
        /// Bees close by that still want leading, and the hive they should be led to.
        public static TangleSwarm Near(Vector3 at, float r) { TangleSwarm best = null; foreach (var s in all) if (s.Here && !s.going && s.skep && Combat.Flat(s.transform.position - at).magnitude < r) { r = Combat.Flat(s.transform.position - at).magnitude; best = s; } return best; }
        void Awake() => home = transform.position; void OnEnable() { all.Add(this); PlayerController.Interactables.Add(this); } void OnDisable() { all.Remove(this); PlayerController.Interactables.Remove(this); }
        public void Interact() => Game.I.Run(UI.Say("The swarm", null, new[] { Honey.Best(transform.position, 14) ? "They have noticed the honey." : "They hum, low and hurt, like people who have not been told something. They would follow honey anywhere. There is an empty skep a little way off, with its door open." }));
        void Update()
        {
            if (Here != shown) { shown = Here; foreach (Transform c in transform) c.gameObject.SetActive(shown); } if (!shown || Combat.Paused || going) return; if (!help) help = Nudge.For(gameObject, flag, "They keep leaning towards the honey on your belt.", "Throw honey between the bees and the empty skep, and again until they are home.", () => !Here); float dt = Time.deltaTime; var h = Honey.Best(transform.position, 14); if (h) { lost = 0; if (Combat.Flat(h.At - transform.position).magnitude > .3f) help.Progress(); Go(h.At, dt); }
            else if (Combat.Flat(transform.position - home).magnitude > .1f && (lost += dt) > 25) Go(home, dt);
            if (skep && Combat.Flat(skep.position - transform.position).magnitude < 3.2f) StartCoroutine(In());
        }
        void Go(Vector3 to, float dt) { var p = Vector3.MoveTowards(transform.position, new Vector3(to.x, transform.position.y, to.z), 3.4f * dt); if (UnityEngine.AI.NavMesh.SamplePosition(p, out var on, 4, UnityEngine.AI.NavMesh.AllAreas)) p.y = Mathf.Lerp(p.y, on.position.y, dt * 4); transform.position = p; }
        /// Kept by the game itself, so that walking out through a gate does not lose it.
        static System.Collections.IEnumerator Tell(string[] what) { while (!Game.I.InWorld || Game.I.Busy || Game.I.Fighting || Game.I.InCutscene) yield return null; Game.I.Run(UI.Say(null, null, what)); }
        System.Collections.IEnumerator In()
        {
            going = true; var a = transform.position; for (float t = 0; t < 1.1f; t += Time.deltaTime) { transform.position = Vector3.Lerp(a, skep.position, t / 1.1f); transform.localScale = Vector3.one * (1 - t); yield return null; }
            var s = Game.I.State; s.SetFlag(flag); s.Add("swarm"); Sound.Play("quest", .6f); Combat.Burst(skep.position + Vector3.up * .7f, UI.Gold, 24, 3, .18f); UI.Toast("The swarm has moved in", "swarm"); Game.I.StartCoroutine(Tell(told)); foreach (Transform c in transform) c.gameObject.SetActive(false); shown = false; transform.localScale = Vector3.one; going = false;
        }
    }
}
