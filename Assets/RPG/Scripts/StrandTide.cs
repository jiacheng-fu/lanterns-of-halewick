using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// The tide on the Long Strand. The old bells call it in and send it out. At ebb the bar to the chapel, the ship's hold and the cave under the cliffs are open;
    /// at flood the same ground is closed, and there is a bell on either side of it, so nobody is ever shut in. Without a word from anybody it is ebb.
    public class StrandTide : MonoBehaviour
    {
        public static StrandTide I; public Transform sea; public float low = 4, high = 5.15f; public Transform wet; public GameObject kelp, unaBelow, unaAbove; NavMeshObstacle[] shut; float level, surge = -99; bool moving; RectTransform sign; UnityEngine.UI.Image pic; TMPro.TMP_Text word; Nudge kelpHint;
        /// The first time you come it is high water, so that there is something to ask for. Tests of other things begin at ebb.
        public static bool? First; static GameState S => Game.I.State; public static bool In => Game.I != null && S.Flag("strand_flood"); public bool Moving => moving; bool above;
        void OnEnable() { I = this; GameState.Changed += Look; } void OnDisable() { if (I == this) I = null; GameState.Changed -= Look; if (sign) Destroy(sign.gameObject); }
        void Start() { if ((First ?? !Application.isBatchMode) && !S.Flag("strand_met")) { S.SetFlag("strand_met"); S.SetFlag("strand_flood"); } shut = wet.GetComponentsInChildren<NavMeshObstacle>(true); level = In ? high : low; foreach (var o in shut) o.enabled = In; Set(); above = S.Active("l4"); Look(); if (In) StartCoroutine(Ashore()); kelpHint = Nudge.For(gameObject, "tidekelp", "The sea brings the kelp, she said. I think it's waiting to be asked.", "Ring the bell to bring the tide in, then ring it out again. The kelp stays on the sand.", () => S.Flag("strand_kelp"), 999); }
        void Set() { var p = sea.position; p.y = surge > -90 ? surge : level; sea.position = p; }
        void Look()
        {
            if (Game.I == null) return; if (S.Active("l4")) above = true; if (kelp && kelp.activeSelf != S.Flag("strand_kelp")) kelp.SetActive(S.Flag("strand_kelp")); if (unaAbove && unaAbove.activeSelf != above) unaAbove.SetActive(above); if (unaBelow && unaBelow.activeSelf == above) unaBelow.SetActive(!above);
            foreach (var q in new[] { "l2", "l4" }) if (S.Active(q) && !S.Flag("strand_turn_" + q)) { S.SetFlag("strand_turn_" + q); if (!In) StartCoroutine(Alone()); }
        }
        /// Twice it comes in without being asked, so that you learn to ask it.
        IEnumerator Alone() { yield return null; while (Combat.Paused || Game.I.Fighting || moving || Wading(PlayerController.I.transform.position)) yield return null; if (!In) { Turn(); UI.Toast("The tide has come in. Ring a tide bell to send it out", "tide_in"); } }
        public bool Wading(Vector3 p) => p.y < high && shut.Any(o => { var q = o.transform.InverseTransformPoint(p); return Mathf.Abs(q.x) < o.size.x / 2 + .5f && Mathf.Abs(q.z) < o.size.z / 2 + .5f; });
        public void Turn() { if (!moving) StartCoroutine(Run()); }
        IEnumerator Run()
        {
            moving = true; if (In) S.flags.Remove("strand_flood"); else S.SetFlag("strand_flood"); bool flood = In; Sound.Play("magic", .35f, .1f, .6f); int n = 0; float from = level, to = flood ? high : low; if (flood) { S.Count("strand_tides", 1); foreach (var o in shut) { o.enabled = true; if (++n % 12 == 0) yield return null; } StartCoroutine(Ashore()); }
            for (float t = 0; t < 1; t += Time.deltaTime / 3.4f) { level = Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, t)); Set(); yield return null; } level = to; Set(); if (!flood) foreach (var o in shut) { o.enabled = false; if (++n % 12 == 0) yield return null; }
            if (flood && S.Active("l1")) S.SetFlag("strand_kelp"); moving = false; GameState.Notify();
        }
        /// Whoever is still down there walks out of it: friends to you, everybody else to the nearest dry sand.
        IEnumerator Ashore() { for (int i = 0; i < 6; i++) yield return null; foreach (var a in FindObjectsOfType<NavMeshAgent>()) { if (!Wading(a.transform.position)) continue; if (Zone.Snap(a.transform.position, 14, out var on) && !Wading(on) || PlayerController.I && a.gameObject == PlayerController.I.gameObject && (Zone.Snap(a.transform.position, 30, out on) || Zone.Snap(a.transform.position, 60, out on)) && !Wading(on)) a.Warp(on); else if (PlayerController.I && a.gameObject != PlayerController.I.gameObject && a.GetComponent<Hero>()) a.Warp(PlayerController.I.transform.position); } }
        void Update()
        {
            Sign(); if (kelpHint && !S.Active("l1")) kelpHint.Progress();
        }
        /// High or low water, beside the small map.
        void Sign()
        {
            if (!sign) { var map = UI.Hud ? UI.Hud.Find("Small map") : null; if (!map) return; sign = UI.Node("Tide sign", map); sign.anchorMin = sign.anchorMax = new Vector2(0, 1); sign.pivot = Vector2.one; sign.anchoredPosition = new Vector2(16, -2); sign.sizeDelta = new Vector2(92, 92); pic = UI.Picture(sign, UI.Icon("tide_in"), new Rect(20, 0, 52, 52)); word = UI.Label(sign, "", 20, new Rect(-20, 52, 132, 30), TMPro.TextAlignmentOptions.Center); UI.Shadow(word); }
            string t = In ? "High water" : "Low water"; if (word.text != t) { word.text = t; pic.sprite = UI.Icon(In ? "tide_in" : "tide_out"); }
        }
        /// For the Lodger, who has a bell of its own: the sea comes up over the cove and goes down again.
        public IEnumerator Surge(float top, float up, float hold, float down) { float a = level; for (float t = 0; t < up + hold + down;) { if (!Combat.Paused) t += Time.deltaTime; surge = t < up ? Mathf.Lerp(a, top, Mathf.SmoothStep(0, 1, t / up)) : t < up + hold ? top : Mathf.Lerp(top, a, Mathf.SmoothStep(0, 1, (t - up - hold) / down)); Set(); yield return null; } surge = -99; Set(); }
    }
}
