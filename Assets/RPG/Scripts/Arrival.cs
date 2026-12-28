using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// The name of a place, large and with its emblem, for a moment when you arrive there. A village inside a wider region also says which region.
    public static class Arrival
    {
        const float In = .9f, Hold = 2.1f, Out = 1.1f; static CanvasGroup box; static Image emblem; static TMP_Text name, region; static RectTransform line, left, right; static string here, last; static float t = 99, at = -99;
        public static bool Showing => t < In + Hold + Out; public static string Text => name ? name.text : "";
        public static void Build(Transform hud)
        {
            var r = UI.Node("Arrival", hud); r.anchorMin = r.anchorMax = new Vector2(.5f, 1); r.pivot = new Vector2(.5f, 1); r.sizeDelta = new Vector2(1200, 260); r.anchoredPosition = new Vector2(0, -84); r.localScale = Vector3.one * .74f; box = r.gameObject.AddComponent<CanvasGroup>(); box.blocksRaycasts = box.interactable = false; box.alpha = 0; here = last = null; t = 99;
            var glow = UI.Block(r, new Rect(150, 10, 900, 250), new Color(.03f, .02f, .03f, .5f), "glow"); glow.raycastTarget = false; emblem = UI.Picture(r, null, new Rect(552, 0, 96, 96)); name = UI.Title(r, "", 78, new Rect(0, 92, 1200, 104), TextAlignmentOptions.Center, new Color(1, .93f, .74f)); UI.Shadow(name); region = UI.Label(r, "", 27, new Rect(0, 210, 1200, 40), TextAlignmentOptions.Center, new Color(.95f, .87f, .72f)); UI.Shadow(region);
            line = UI.Node("Lines", r); UI.Put(line, new Rect(600, 48, 0, 0)); RectTransform Side(int s) { var b = UI.Block(line, new Rect(0, 0, 10, 3), new Color(.93f, .76f, .42f, .9f)); var q = b.rectTransform; q.anchorMin = q.anchorMax = Vector2.zero; q.pivot = new Vector2(s < 0 ? 1 : 0, .5f); q.anchoredPosition = new Vector2(s * 62, 0); return q; } left = Side(-1); right = Side(1);
        }
        public static void Tick(string place, Zone z)
        {
            if (!box) return; t += Time.unscaledDeltaTime * (Game.I.Fighting ? 5 : 1); bool calm = z && z.outdoors && !Game.I.Fighting;
            if (calm && place != here && !string.IsNullOrEmpty(place) && !Cheer.Showing)
            {   // walking back and forth over the edge of a village does not say it again
                here = place; if (place != last || Time.unscaledTime - at > 60) { last = place; at = Time.unscaledTime; t = 0; name.text = place; region.text = place != z.title ? z.title : ""; emblem.sprite = UI.Skin("e_" + z.id); emblem.enabled = emblem.sprite; }
            }
            else if (z && !z.outdoors) here = null; if (Game.I.Fighting && t < In + Hold) t = In + Hold;
            float a = Mathf.Clamp01(Mathf.Min(t / In, (In + Hold + Out - t) / Out)); box.alpha = Mathf.SmoothStep(0, 1, a); if (a <= 0) return; float open = 1 - Mathf.Pow(1 - Mathf.Clamp01(t / 1.6f), 3); name.characterSpacing = Mathf.Lerp(-2, 5, open); left.sizeDelta = right.sizeDelta = new Vector2(230 * open, 3);
        }
    }
}
