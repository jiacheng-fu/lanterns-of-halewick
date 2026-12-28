using UnityEngine;

namespace RPG
{
    /// The captain's sea chest, wedged under the deck beams. It has to swim down.
    public class StrandChest : MonoBehaviour, IInteractable
    {
        public Pickup loot; public Vector3 high; Vector3 low; bool Down => Game.I.State.Flag("strand_floated"); float y;
        void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public string Prompt => StrandTide.In ? "The sea chest is coming down" : "Too high to reach. Ring the tide bell: it will float down"; public Vector3 Position => low; public bool Usable => Game.I != null && !Down;
        Nudge hint; void Start() { hint = Nudge.For(gameObject, "tide_chest", "Barrels float. Chests float. I'm only saying.", "Ring the tide in, and the chest will float down. Then ring it out and open it.", () => Down); low = loot.transform.position; loot.enabled = Down; y = Down ? low.y : high.y; Put(); }
        void Put() { var p = Vector3.Lerp(low, high, Mathf.InverseLerp(low.y, high.y, y)); p.y = y; loot.transform.position = p; }
        public void Interact() { Sound.Play("cancel", .6f); UI.Toast("Out of reach. High water would lift it down", "tide_in"); }
        void Update()
        {
            if (Game.I == null || !StrandTide.I) return; var s = Game.I.State; float sea = StrandTide.I.sea.position.y; if (!Down) { if (!s.Flag("strand_seen")) hint.Progress(); if (!StrandTide.In && !s.Flag("strand_seen") && PlayerController.I && Combat.Flat(PlayerController.I.transform.position - low).magnitude < 5) s.SetFlag("strand_seen"); if (s.Flag("strand_seen") && StrandTide.In && !StrandTide.I.Moving) { s.SetFlag("strand_floated"); GameState.Notify(); } return; }
            float to = Mathf.Max(low.y, StrandTide.In ? sea - .1f + Mathf.Sin(Time.time * 1.7f) * .05f : sea); if (Mathf.Abs(to - y) > .002f) { y = Mathf.MoveTowards(y, to, Time.deltaTime * 1.4f); Put(); } bool can = y < low.y + .15f && !StrandTide.In; if (loot.enabled != can) loot.enabled = can;
        }
    }
}
