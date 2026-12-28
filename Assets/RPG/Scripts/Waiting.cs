using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace RPG
{
    /// While the next place loads: a small lantern and one line worth knowing, instead of a black picture. A quick load shows nothing at all.
    public static class Waiting
    {
        public static float After = .45f; static readonly List<string> told = new List<string>(); static GameState S => Game.I.State;
        static IEnumerable<string> Lines()
        {
            bool four = S.party.Count > 1, wood = S.Done("m2");
            yield return $"Lost? {Name(Act.Guide, "L3")} shows the way to your quest for a few seconds.";
            yield return "Roll at the very last moment and your next hit is a counter, worth far more.";
            yield return "The small signs under an enemy's health are what it is weak to. Use them to break its guard.";
            yield return "Stone lanterns carry you between each other, once you have lit them.";
            yield return "Notice boards pay for work that nobody else wanted.";
            yield return "Shrines leave you a blessing for a while. It costs nothing but the detour.";
            yield return "Cook at a camp fire and the meal lasts well into the next fight.";
            yield return "A foe at your heels? A door or a gate is a perfectly good answer.";
            yield return "Click a mark on the map to be shown the way to it.";
            yield return "Every fish has its own water, and some of them only bite at night.";
            yield return "A gold ring on the ground is a door you can go through, even behind a house.";
            if (four) yield return "You can become any of your friends at any moment, even in the middle of a swing.";
            if (four) yield return "If a friend falls, stand beside them for a few seconds and they get up.";
            if (wood) yield return "A smith can make the weapon you already like stronger.";
            if (wood) yield return "Two weapons of one hero can fight nothing alike. Try the odd ones.";
            if (wood) yield return "A camp of monsters stays quiet for a while once you have cleared it.";
            if (S.party.Any(m => m.level >= 5)) yield return "Talent points can be taken back and spent again whenever you like.";
            if (S.Done("m5")) yield return "Some of what you have beaten left a shadow behind. It has been practising.";
        }
        static string Name(Act a, string pad) => UI.Pad ? UI.K("", pad) : Keys.Name(a);
        static string Pick() { var all = Lines().ToList(); var left = all.Where(l => !told.Contains(l)).ToList(); if (left.Count == 0) { told.Clear(); left = all; } var one = left[UnityEngine.Random.Range(0, left.Count)]; told.Add(one); return one; }

        public static IEnumerator For(AsyncOperation load)
        {
            float t = 0; RectTransform card = null; CanvasGroup g = null; UnityEngine.UI.Image glow = null; string line = null;
            while (!load.isDone)
            {
                t += Mathf.Min(Time.unscaledDeltaTime, .1f);
                if (!card && t > After && UI.Curtain.alpha > .98f)
                {
                    card = UI.Node("Waiting", UI.Curtain.transform); card.anchorMin = card.anchorMax = card.pivot = new Vector2(.5f, .5f); card.sizeDelta = new Vector2(1920, 1080); g = card.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0; line = line ?? Pick();
                    glow = UI.Block(card, new Rect(840, 380, 240, 240), new Color(1, .7f, .3f, .3f), "glow"); UI.Picture(card, UI.Icon("m_light"), new Rect(916, 456, 88, 88)); var l = UI.Label(card, line, 28, new Rect(460, 600, 1000, 90), TextAlignmentOptions.Top, new Color(.93f, .88f, .76f)); l.lineSpacing = 6; Shown = line;
                }
                if (card) { g.alpha = Mathf.MoveTowards(g.alpha, 1, Mathf.Min(Time.unscaledDeltaTime, .05f) * 4); glow.color = new Color(1, .7f, .3f, .24f + .1f * Mathf.PerlinNoise(Time.unscaledTime * 2.4f, 3)); }
                yield return null;
            }
            if (card) Game.I.StartCoroutine(Leave(card));
        }
        /// It goes with the black picture it lies on.
        static IEnumerator Leave(RectTransform card) { float t = 0; while (card && UI.Curtain.alpha > .01f && t < 20) { t += Time.unscaledDeltaTime; yield return null; } if (card) UnityEngine.Object.Destroy(card.gameObject); }
        public static string Shown { get; private set; }
    }
}
