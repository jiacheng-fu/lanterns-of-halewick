using System.Linq;
using TMPro;
using UnityEngine;

namespace RPG
{
    /// Says that a pot of honey can be thrown, with the key and how many are left, while there is something about that would come for it; and shows on the ground where it would land.
    public class HoneyCue : MonoBehaviour
    {
        public static HoneyCue I; public string Line { get; private set; } = ""; public bool Ring => ring && ring.enabled; RectTransform box; CanvasGroup g; TMP_Text key, text; RectTransform cap; Renderer ring; float fight, look; string want = "", wanted; int keys = -1;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Begin() { if (I) return; var g = new GameObject("Honey cue"); DontDestroyOnLoad(g); I = g.AddComponent<HoneyCue>(); }
        static GameState S => Game.I.State;
        /// What to say just now, or nothing. Keys come first in square brackets.
        string Now(Hero me)
        {
            var at = me.transform.position; int n = S.Count(Honey.Pot); var hole = Bramble.All.Where(b => b && !b.Own).OrderBy(b => (b.transform.position - at).sqrMagnitude).FirstOrDefault(); bool near = hole && Combat.Flat(hole.transform.position - at).magnitude < 13; var boss = Combat.I.Boss; string left = n > 0 ? $"Throw honey   <color=#FFC25A>{n} left</color>" : null; bool makes;
            if (boss) { if (!boss.Sweet || boss.Broken || boss.Wary || Time.time - Honey.Last < 8 && Time.time - Honey.Last >= 0 && Honey.Last > 0) return ""; makes = Bramble.All.Any(b => b && b.Set); if (makes && n == 0) return "No honey pots left. There is a shelf of them by the gap in the wall"; }
            else
            {
                bool beast = Combat.Foes.Any(f => f && f.Alive && !f.Broken && f.Baitable && Combat.Flat(f.transform.position - at).magnitude < 15), bees = TangleSwarm.Any(at, 13); int foes = Combat.Foes.Count(f => f && f.Alive && f.Engaged && f.Baitable);
                makes = bees || beast && near || foes > 1 && fight < 6; if (makes && n == 0) return bees || near ? "No honey pots left. There are more on the shelf in Skepley, or cook some over a fire" : ""; if (beast && near && !bees && !hole.Set) return "The bramble is growing back";
            }
            return makes ? "[]" + left : "";
        }
        void Update()
        {
            var p = PlayerController.I; bool on = Game.I && Game.I.InWorld && !Game.I.Busy && !Game.I.InCutscene && p && p.Hero && p.Hero.M != null && p.Hero.Alive && Honey.Known && !Boat.Current; fight = on && Game.I.Fighting ? fight + Time.deltaTime : 0; if (on && (look -= Time.deltaTime) < 0) { look = .15f; want = Now(p.Hero); } if (!on) want = "";
            if (want != wanted || Keys.Version != keys) { wanted = want; keys = Keys.Version; Line = want.Replace("[]", Keys.Name(Act.Bait) + "  "); } bool throws = want.StartsWith("[]") && Honey.Cooling == 0; if (throws && !ring) { ring = GroundMark.Disc(null, Color.white); ring.gameObject.name = "Honey aim"; ring.transform.rotation = Quaternion.Euler(90, 0, 0); } if (ring) { ring.enabled = throws; if (throws) { var to = Honey.Aim(p.Hero, p.Throwing, out var hole); float beat = 1 + Mathf.Sin(Time.time * 5) * .04f; ring.transform.position = to + Vector3.up * .1f; ring.transform.localScale = Vector3.one * (hole ? 4.6f : 1.7f) * beat; ring.material.color = hole ? new Color(.75f, 1, .3f, .75f) : new Color(1, .75f, .25f, .5f); } }
            if (!box) { if (want == "" || !UI.Hud) return; Make(); } if (want != "") Lay(); g.alpha = Mathf.MoveTowards(g.alpha, want == "" ? 0 : Honey.Cooling > 0 ? .55f : 1, Time.unscaledDeltaTime * 5); if (box.gameObject.activeSelf != g.alpha > 0) box.gameObject.SetActive(g.alpha > 0);
        }
        void OnDestroy() { if (ring) Destroy(ring.gameObject); }
        string laid; void Lay()
        {
            string k = UI.K(Keys.Name(Act.Bait), "LB + Back"), all = want + k; if (laid == all) return; laid = all; box.gameObject.SetActive(true); bool keyed = want.StartsWith("[]"); cap.gameObject.SetActive(keyed); float x = 30; if (keyed) { key.text = k; float w = Mathf.Max(48, key.GetPreferredValues(k).x + 26); UI.Put(cap, new Rect(x, 12, w, 46)); UI.Put(key.rectTransform, new Rect(0, 2, w, 34)); x += w + 12; }
            text.text = want.Replace("[]", ""); float t = text.GetPreferredValues(text.text, 3000, 0).x; UI.Put(text.rectTransform, new Rect(x, 15, t + 20, 44)); box.sizeDelta = new Vector2(x + t + 26, 70);
        }
        void Make() { var inner = UI.Glass(UI.Hud, new Rect(0, 0, 500, 70)); box = (RectTransform)inner.parent; box.name = "Honey line"; box.anchorMin = box.anchorMax = box.pivot = new Vector2(.5f, 0); box.anchoredPosition = new Vector2(0, 268); g = box.gameObject.AddComponent<CanvasGroup>(); g.blocksRaycasts = false; key = UI.Key(inner, "B", new Rect(30, 12, 48, 46), 25); cap = (RectTransform)key.transform.parent; text = UI.Label(inner, "", 27, new Rect(90, 15, 500, 44)); text.enableWordWrapping = false; laid = null; }
    }
}
