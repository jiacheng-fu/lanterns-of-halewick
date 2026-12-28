using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// What the party picks up, as a short list at the side. Several of one thing are counted together, and nothing has to wait for its turn.
    public static class Feed
    {
        class Line { public string what, icon; public int n; public float age, x = 60, y; public RectTransform r; public CanvasGroup g; public TMP_Text text, count; public Image pop; }
        const float Stay = 4.2f, Step = 60; const int Most = 5; static readonly List<Line> lines = new List<Line>(); static RectTransform box;
        public static int Count => lines.Count; public static string Text { get { var s = ""; foreach (var l in lines) s += l.what + " x" + l.n + "; "; return s; } }
        /// Takes a message away from the banner at the top if it only says that something was found.
        public static bool Take(string s, string icon)
        {
            if (s == null || !s.StartsWith("Found ") || Comfort.Feed.Value == 0 || !Game.I || !Game.I.InWorld) return false; s = s.Substring(6).TrimEnd('!', '.'); int n = 1, at = s.LastIndexOf(" x"); if (at > 0 && int.TryParse(s.Substring(at + 2), out int k)) { n = k; s = s.Substring(0, at); }
            if (s.EndsWith(" gold") && int.TryParse(s.Substring(0, s.Length - 5), out int coins)) { n = coins; s = "gold"; icon = "gold"; } Add(s, icon, n); return true;
        }
        public static void Add(string what, string icon, int n = 1)
        {
            foreach (var l in lines) if (l.what == what && l.age < Stay - .3f) { l.n += n; l.age = Mathf.Min(l.age, .3f); if (l.text) Write(l); if (l.pop) l.pop.color = new Color(1, .8f, .4f, .8f); return; }
            lines.Add(new Line { what = what, icon = icon, n = n });
        }
        static void Write(Line l) { l.text.text = l.what == "gold" ? $"{l.n} gold" : l.what; l.count.text = l.what != "gold" && l.n > 1 ? "x" + l.n : ""; float w = 78 + l.text.preferredWidth + (l.count.text.Length > 0 ? l.count.preferredWidth + 14 : 0) + (Better(l) ? 108 : 0) + 24; l.r.sizeDelta = new Vector2(w, 54); l.count.rectTransform.anchoredPosition = new Vector2(78 + l.text.preferredWidth + 14, -11); }
        static bool Better(Line l) => l.icon != null && GameData.Items.TryGetValue(l.icon, out var d) && Ahead.Gain(d) > 3;
        static void Draw(Line l)
        {
            l.r = (RectTransform)UI.Glass(box, new Rect(0, 0, 300, 54)).parent; l.r.anchorMin = l.r.anchorMax = l.r.pivot = new Vector2(1, 0); l.g = l.r.gameObject.AddComponent<CanvasGroup>(); l.g.blocksRaycasts = false; l.pop = UI.Block(l.r, new Rect(2, -10, 74, 74), new Color(1, .8f, .4f, .8f), "glow"); UI.Picture(l.r, UI.Icon(l.icon), new Rect(18, 6, 42, 42));
            l.text = UI.Label(l.r, "", 25, new Rect(72, 10, 460, 38)); l.text.enableWordWrapping = false; l.count = UI.Label(l.r, "", 25, new Rect(72, 11, 90, 38), TextAlignmentOptions.TopLeft, UI.Gold); if (Better(l)) { var b = UI.Label(l.r, "Better", 21, new Rect(0, 0, 90, 32), TextAlignmentOptions.TopRight, new Color(.62f, .91f, .63f)); var q = b.rectTransform; q.anchorMin = q.anchorMax = q.pivot = Vector2.one; q.anchoredPosition = new Vector2(-24, -13); } Write(l);
        }
        public static void Clear() { foreach (var l in lines) if (l.r) Object.Destroy(l.r.gameObject); lines.Clear(); }
        /// Only runs while the play screen is showing, so nothing is missed behind a menu or a talk.
        public static void Tick()
        {
            if (!box) { box = UI.Node("Found", UI.Hud); UI.Stretch(box); } float dt = Time.unscaledDeltaTime; for (int i = 0; i < Mathf.Min(lines.Count, Most); i++)
            {
                var l = lines[i]; float y = i * Step; if (!l.r) { Draw(l); l.y = y; } l.age += dt * (lines.Count > Most ? 2.5f : 1); l.x = Mathf.Lerp(l.x, 0, 1 - Mathf.Exp(-12 * dt)); l.y = Mathf.Lerp(l.y, y, 1 - Mathf.Exp(-10 * dt)); l.r.anchoredPosition = new Vector2(-28 + l.x, 196 + l.y); l.g.alpha = Mathf.Clamp01(Mathf.Min(l.age * 6, (Stay - l.age) * 2.5f)); var c = l.pop.color; c.a = Mathf.MoveTowards(c.a, .22f, dt * 1.2f); l.pop.color = c; if (l.age > Stay) { Object.Destroy(l.r.gameObject); lines.RemoveAt(i--); }
            }
        }
    }
}
