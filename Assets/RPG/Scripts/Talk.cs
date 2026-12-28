using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace RPG
{
    /// Small comforts of conversation: every line can be read again, holding the key hurries people along, and everybody has a voice of their own.
    public static class Talk
    {
        static readonly List<(string who, string line)> said = new List<(string, string)>(); static GameState of; static float held; static int frame;
        public static IReadOnlyList<(string who, string line)> Said => said;
        public static void Heard(string who, string line)
        {
            if (Game.I && of != Game.I.State) { of = Game.I.State; said.Clear(); } if (said.Count > 0 && said[said.Count - 1].line == line) return; said.Add((who ?? "", line)); if (said.Count > 80) said.RemoveAt(0);
        }
        /// How high somebody speaks. It comes from the name, so it never changes; children speak higher and the old lower.
        public static float Voice(string who, Sprite face)
        {
            if (string.IsNullOrEmpty(who)) return 1; int n = 17; foreach (char c in who) n = n * 31 + c & 0xffff; float v = .86f + n % 100 * .0032f; string s = face ? face.texture ? face.texture.name : face.name : ""; return s.StartsWith("Child") ? v * 1.28f : s.StartsWith("Old") ? v * .88f : v;
        }
        /// True once the key has been down for a while. The press that started the talk does not count.
        public static bool Hurry
        {
            get
            {
                if (frame == Time.frameCount) return held > .5f; bool gap = Time.frameCount - frame > 3; frame = Time.frameCount;
                bool down = TestHold || Keys.Held(Act.Use) || Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Return) || Input.GetKey(KeyCode.Space) || Pads.Held(KeyCode.JoystickButton0) || Input.GetMouseButton(0); held = down && !gap ? held + Time.unscaledDeltaTime : 0; return held > .5f;
            }
        }
        public static bool TestHold, TestLog;
        public static bool Asked { get { if (TestLog) { TestLog = false; return true; } return said.Count > 1 && (Input.GetKeyDown(KeyCode.L) || Input.GetKeyDown(KeyCode.PageUp) || Pads.Down(KeyCode.JoystickButton3)); } }

        /// Everything that was said, the newest at the bottom.
        public static IEnumerator Show()
        {
            var pg = UI.Page("Said"); UI.Backdrop(pg, .62f); var g = pg.gameObject.AddComponent<CanvasGroup>(); var box = UI.Panel(pg, new Rect(380, 110, 1160, 850)); var r = UI.Ribbon(pg, new Rect(680, 64, 560, 84)); UI.Shadow(UI.Title(r, "What was said", 34, new Rect(0, 15, 560, 50), TextAlignmentOptions.Center, UI.Cream)); Sound.Play("page", .5f);
            UI.Shadow(UI.Label(pg, UI.K("Up and Down  Look back        Esc  Close", "Left stick  Look back        B  Close"), 24, new Rect(460, 984, 1000, 40), TextAlignmentOptions.Center, new Color(1, 1, 1, .85f))); if (said.Count == 0) UI.Label(box, "Nobody has said anything yet. Go and talk to someone.", 28, new Rect(60, 80, 1040, 60), TextAlignmentOptions.TopLeft, UI.Dim);
            var view = UI.Node("View", box); UI.Put(view, new Rect(40, 56, 1080, 764)); view.gameObject.AddComponent<UnityEngine.UI.RectMask2D>(); var roll = UI.Node("Roll", view); UI.Put(roll, new Rect(0, 0, 1080, 10)); roll.gameObject.AddComponent<Sheet>(); float y = 6; string last = null;
            foreach (var (who, line) in said) { if (who != last) { if (last != null) y += 14; if (who.Length > 0) { UI.Title(roll, who, 26, new Rect(20, y, 900, 40)); y += 40; } last = who; } var t = UI.Label(roll, line, 26, new Rect(who.Length > 0 ? 44 : 20, y, 1000, 40)); float h = t.GetPreferredValues(line, 1000, 0).y; t.rectTransform.sizeDelta = new Vector2(1000, h + 4); y += h + 8; }
            float most = Mathf.Max(0, y - 764), at = most, to = most; if (most > 0) { var rail = UI.Block(box, new Rect(1128, 60, 8, 756), new Color(.45f, .28f, .14f, .2f), "pill", 4); rail.pixelsPerUnitMultiplier = 2; }
            var knob = most > 0 ? UI.Block(box, new Rect(1126, 60, 12, 756 * 764 / y), new Color(.6f, .3f, .16f, .8f), "pill", 6) : null; for (float e = 0; pg; e += Time.unscaledDeltaTime)
            {
                g.alpha = Mathf.Clamp01(e * 6); to = Mathf.Clamp(to - Pads.Axis("Vertical") * 1100 * Time.unscaledDeltaTime - Input.mouseScrollDelta.y * 90, 0, most); at = Mathf.Lerp(at, to, 1 - Mathf.Exp(-16 * Time.unscaledDeltaTime)); roll.anchoredPosition = new Vector2(0, at); if (knob) knob.rectTransform.anchoredPosition = new Vector2(1126, -60 - (756 - 756 * 764 / y) * at / most);
                if (e > .15f && (UI.Cancel || UI.Confirm || Input.GetKeyDown(KeyCode.L) || UI.TakeBack)) break; yield return null;
            }
            Sound.Play("cancel", .5f); if (pg) Object.Destroy(pg.gameObject);
        }
    }
}
