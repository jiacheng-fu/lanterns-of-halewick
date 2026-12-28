using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// Three saved games. The first is the file every version has used, under its old name; the others lie beside it.
    public static class Slots
    {
        public const int Count = 3; public static int Picked;
        static GameState[] read; static string When(int slot) { var t = GameState.Written(slot); if (!t.HasValue) return ""; var d = DateTime.Now - t.Value; return d.TotalMinutes < 2 ? "just now" : d.TotalMinutes < 60 ? (int)d.TotalMinutes + " minutes ago" : d.TotalHours < 24 && t.Value.Date == DateTime.Now.Date ? "today, " + t.Value.ToString("HH:mm") : d.TotalDays < 2 ? "yesterday, " + t.Value.ToString("HH:mm") : t.Value.ToString("d MMM yyyy"); }
        public static string Played(GameState s) => $"{(int)(s.playTime / 3600)}:{(int)(s.playTime / 60) % 60:00}";
        /// The game that was saved last.
        public static int Newest { get { int best = 0; DateTime at = default; for (int i = 1; i <= Count; i++) { var t = GameState.Written(i); if (t.HasValue && (best == 0 || t.Value > at)) { best = i; at = t.Value; } } return best; } }
        public static int Used => Enumerable.Range(1, Count).Count(i => GameState.Written(i).HasValue);
        static void Read() { read = new GameState[Count + 1]; for (int i = 1; i <= Count; i++) read[i] = GameState.Load(i); }

        static void Card(Transform pg, RectTransform r, GameState s, int slot)
        {
            if (s == null) { bool bad = GameState.Written(slot).HasValue; UI.Title(r, bad ? "Cannot be read" : "An empty page", 36, new Rect(330, 58, 700, 54), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(r, bad ? "The file is damaged. A new game can take its place." : "A new story can start here.", 26, new Rect(332, 112, 700, 40), TextAlignmentOptions.TopLeft, UI.Dim); UI.Block(r, new Rect(40, 24, 262, 152), new Color(.45f, .28f, .14f, .14f), "bar", 12); return; }
            string land = s.zone == "Interiors" ? "game" : s.zone; var art = Atlas.Art(land); var f = UI.Panel(r, new Rect(36, 20, 270, 160), true); if (art) { var q = UI.Node("Map", f); UI.Put(q, new Rect(10, 10, 250, 140)); var im = q.gameObject.AddComponent<RawImage>(); im.texture = art; im.raycastTarget = false; var sh = Atlas.Of(land); float u = .5f, v = .5f; if (sh != null && s.zone != "Interiors" && s.hasPos) { u = Mathf.InverseLerp(sh.x, sh.x + sh.w, s.pos.x); v = Mathf.InverseLerp(sh.z, sh.z + sh.h, s.pos.z); u = 1 - u; v = 1 - v; } const float w = .36f; float h = w * 140 / 250f * art.width / art.height; im.uvRect = new Rect(Mathf.Clamp(u - w / 2, 0, 1 - w), Mathf.Clamp(v - h / 2, 0, 1 - h), w, h); }
            UI.Title(r, s.zone == "Interiors" ? "Port Halewick" : Atlas.Name(s.zone), 34, new Rect(330, 20, 440, 52)); int ch = Tale.Chapter(s); UI.Label(r, ch == 6 ? "After the story" : $"Chapter {ch}, {Tale.Parts[ch - 1].name}", 25, new Rect(332, 68, 470, 38)).enableWordWrapping = false; UI.Picture(r, UI.Skin("m_light"), new Rect(328, 106, 36, 36)); UI.Label(r, $"{Tale.Lamps.Count(l => s.Done(l.quest))} of 7 lights", 24, new Rect(370, 110, 220, 36), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(r, $"Played {Played(s)}", 24, new Rect(560, 110, 240, 36), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(r, "Saved " + When(slot), 22, new Rect(332, 146, 500, 34), TextAlignmentOptions.TopLeft, UI.Dim);
            for (int i = 0; i < s.party.Count; i++) { var m = s.party[i]; float x = 1160 - (s.party.Count - i) * 100; UI.Portrait(r, SpriteBank.Face(m.Def.sprite), new Rect(x, 38, 88, 94)); UI.Label(r, "Lv " + m.level, 21, new Rect(x, 136, 88, 32), TextAlignmentOptions.Center, UI.Dim); }
        }
        /// Shows the three games as pages of a book. Picked is the one chosen, or 0. fresh: looking for a place for a new game.
        public static IEnumerator Choose(bool fresh)
        {
            Picked = 0; int at = fresh ? Enumerable.Range(1, Count).FirstOrDefault(i => !GameState.Written(i).HasValue) : Newest; if (at == 0) at = Newest; at = Mathf.Max(0, at - 1);
            while (true)
            {
                Read(); var pg = UI.Page("Saved games"); UI.Backdrop(pg, .6f); UI.Title(pg, fresh ? "Where shall the new story go?" : "Which story?", 50, new Rect(364, 60, 1200, 76)); UI.Shadow(pg.GetComponentsInChildren<TMP_Text>().Last()); UI.Shadow(UI.Label(pg, fresh ? UI.K("Enter  Choose        Esc  Back", "A  Choose        B  Back") : UI.K("Enter  Choose        T  Erase        Esc  Back", "A  Choose        Y  Erase        B  Back"), 25, new Rect(370, 938, 1200, 40), TextAlignmentOptions.TopLeft, new Color(1, 1, 1, .8f)));
                var box = UI.Panel(pg, new Rect(360, 150, 1200, 760)); var wash = new List<Image>(); var rows = new List<RectTransform>(); for (int i = 0; i < Count; i++) { var r = UI.Node("Game", box); UI.Put(r, new Rect(10, 28 + i * 236, 1180, 200)); r.gameObject.AddComponent<Sheet>(); wash.Add(UI.Block(r, new Rect(0, -6, 1180, 212), new Color(1, .74f, .36f, .5f), "brush")); Card(pg, r, read[i + 1], i + 1); if (i > 0) UI.Divider(box, 50, 14 + i * 236, 1100); rows.Add(r); }
                float rep = 0; int shown = -1, act = 0; var mouse = Input.mousePosition; yield return null; while (pg && act == 0)
                {
                    float v = Pads.Axis("Vertical"); if (Mathf.Abs(v) < .4f) rep = 0; else if ((rep -= Time.unscaledDeltaTime) <= 0) { rep = rep < -.5f || shown < 0 ? .3f : .3f; at = (at + (v > 0 ? Count - 1 : 1)) % Count; }
                    bool over = false; for (int i = 0; i < Count; i++) if (RectTransformUtility.RectangleContainsScreenPoint(rows[i], Input.mousePosition)) { over = true; if (Input.mousePosition != mouse || Input.GetMouseButtonDown(0)) at = i; } mouse = Input.mousePosition; if (UI.TestPick >= 0) { at = Mathf.Min(UI.TestPick, Count - 1); UI.TestPick = -1; UI.TestConfirm = true; }
                    if (at != shown) { if (shown >= 0) Sound.Play("move", .5f); shown = at; for (int i = 0; i < Count; i++) wash[i].enabled = i == at; } if (UI.Confirm || over && UI.Click) act = 1; else if (UI.Cancel) act = -1; else if (!fresh && UI.TakeBack && GameState.Written(at + 1).HasValue) act = 2; else yield return null;
                }
                if (!pg) yield break; if (act == -1) { Sound.Play("cancel", .7f); UnityEngine.Object.Destroy(pg.gameObject); yield break; }
                if (act == 1 && !fresh && read[at + 1] == null) { Sound.Play("cancel", .5f); UnityEngine.Object.Destroy(pg.gameObject); continue; }
                if (act == 2 || act == 1 && fresh && GameState.Written(at + 1).HasValue)
                {
                    yield return UI.Choose(new[] { new Option("Go back"), new Option(act == 2 ? "Erase it" : "Start over here") }, new Rect(610, 420, 700, 220), true, null, act == 2 ? "Erase this game for good?" : "This old game will be replaced once the new one saves.", 0, pg); bool sure = UI.Choice == 1; if (pg) UnityEngine.Object.Destroy(pg.gameObject); if (act == 2 && sure) { GameState.Erase(at + 1); Sound.Play("break", .5f); if (Used == 0) yield break; } if (act == 2 || !sure) continue;
                }
                else { Sound.Play("confirm", .7f); UnityEngine.Object.Destroy(pg.gameObject); } Picked = at + 1; yield break;
            }
        }
    }
}
