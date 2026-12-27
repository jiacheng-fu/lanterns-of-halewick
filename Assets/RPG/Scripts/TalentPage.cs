using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// The talent page: three paths of five steps for one hero, drawn as a tree.
    public static partial class Menus
    {
        static float held; static int Axis(string a) { float v = Input.GetAxisRaw(a); return Mathf.Abs(v) < .5f ? 0 : v > 0 ? 1 : -1; }
        static IEnumerator Talents()
        {
            if (S.party.Count > 1) yield return PickMember("Whose talents?", m => true); else UI.Choice = 0; if (UI.Choice < 0) yield break; var who = S.party[UI.Choice]; int at = 0;
            while (true)
            {
                var pg = Frame(who.Def.name + "'s talents", true, 3); var info = new Info(pg, Side); var tree = UI.Panel(pg, List); int turn = 0; bool redraw = false; var all = GameData.Talents.Values.Where(t => t.who == who.id).ToList(); var spots = new List<RectTransform>();
                UI.Label(pg, UI.K("Enter  Learn        T  Take back        " + (S.party.Count > 1 ? "Q and R  Another hero" : ""), "A  Learn        Y  Take back        " + (S.party.Count > 1 ? "LB and RB  Another hero" : "")), 25, new Rect(440, 968, 900, 36), TextAlignmentOptions.TopLeft, UI.Dim);
                UI.Label(tree, who.Points == 1 ? "1 point to spend" : who.Points + " points to spend", 26, new Rect(30, 20, 620, 38), TextAlignmentOptions.Top, who.Points > 0 ? UI.Gold : UI.Dim);
                for (int b = 0; b < 3; b++)
                {
                    float cx = 118 + b * 222; UI.Title(tree, GameData.Paths[who.id][b], 29, new Rect(cx - 110, 56, 220, 44), TextAlignmentOptions.Top);
                    for (int r = 0; r < 5; r++) { var t = all.First(x => x.branch == b && x.row == r); if (r > 0) { bool lit = who.Has(t); UI.Block(tree, new Rect(cx - 4, 106 + r * 134 - 26, 8, 28), lit ? new Color(.86f, .56f, .2f) : new Color(.42f, .31f, .22f, .45f), "bar", 4); } }
                    for (int r = 0; r < 5; r++)
                    {
                        var t = all.First(x => x.branch == b && x.row == r); bool has = who.Has(t), can = who.CanLearn(t), art = t.art != null; float s = art ? 92 : 80, y = 106 + r * 134 + (art ? -4 : 2); var spot = UI.Node("Step", tree); UI.Put(spot, new Rect(cx - s / 2, y, s, s)); spots.Add(spot);
                        if (has || can) UI.Block(spot, new Rect(-16, -16, s + 32, s + 32), has ? new Color(1, .68f, .24f, .75f) : new Color(1, .95f, .75f, .3f), "glow"); var f = UI.Panel(spot, new Rect(0, 0, s, s), true); var pic = UI.Picture(f, UI.Icon("t/" + t.icon), new Rect(s / 2 - 30, s / 2 - 30, 60, 60)); pic.color = has ? Color.white : can ? new Color(.92f, .9f, .86f, .95f) : new Color(.62f, .58f, .56f, .75f);
                        if (art && has && who.art == t.art) UI.Picture(spot, UI.Icon("m_bead"), new Rect(s - 22, -12, 34, 34)); var n = UI.Label(tree, t.name, 20, new Rect(cx - 108, y + s + 1, 216, 30), TextAlignmentOptions.Top, has ? UI.Gold : can ? UI.Cream : UI.Dim); n.enableAutoSizing = true; n.fontSizeMin = 15; n.fontSizeMax = 20; n.enableWordWrapping = false;
                    }
                }
                var mark = UI.Block(tree, new Rect(0, 0, 108, 108), new Color(.8f, .28f, .14f, 1), "ring"); int shown = -1; var mouse = Input.mousePosition; yield return null;
                void Tell()
                {
                    var t = all.First(x => x.branch == at / 5 && x.row == at % 5); string s = t.desc; if (t.art != null) { var a = GameData.Arts[t.art]; s += (a.power > 0 && a.id != "rain" ? $"\n\nElement  {a.element}" : "\n") + $"\nCost  {who.Cost(a)} SP\nCooldown  {who.Cooldown(a):0.#} seconds\n\n<color=#8FA3C8>Press {UI.K("V", "LB and the right stick")} in the field. One ability is carried at a time.</color>"; }
                    string state = who.Has(t) ? t.art != null ? who.art == t.art ? "<color=#9FE8A0>Learned, and carried now</color> (the gold bead)" : $"<color=#9FE8A0>Learned.</color> {UI.K("Enter", "A")} to carry it" : "<color=#9FE8A0>Learned</color>" : !who.Open(t) ? $"<color=#F0B06A>Learn {GameData.Talents[t.Before].name} first</color>" : $"<color={(who.Points >= t.Cost ? "#FFD680" : "#F08A7A")}>Costs {t.Cost} point{(t.Cost > 1 ? "s" : "")}</color>"; info.Show("t/" + t.icon, t.name, t.art != null ? "New ability" : GameData.Paths[who.id][t.branch] + ", step " + (t.row + 1), s + "\n\n" + state + "\n\n<color=#8FA3C8>A point comes with every level. Points taken back can be spent again.</color>");
                }
                while (pg && !redraw)
                {
                    if (at != shown) { if (shown >= 0) Sound.Play("move", .5f); shown = at; Tell(); var r = spots[at]; mark.rectTransform.anchoredPosition = r.anchoredPosition + new Vector2(r.sizeDelta.x / 2 - 54, 54 - r.sizeDelta.y / 2); } mark.transform.localScale = Vector3.one; mark.color = new Color(.85f, .3f, .14f, .75f + .25f * Mathf.Sin(Time.unscaledTime * 6));
                    int h = Axis("Horizontal"), v = Axis("Vertical"); if (h == 0 && v == 0) held = 0; else if ((held -= Time.unscaledDeltaTime) <= 0) { held = held < -.5f || held == 0 ? .3f : .16f; int b = at / 5, r = at % 5; if (h != 0) b = (b + h + 3) % 3; else r = Mathf.Clamp(r - v, 0, 4); at = b * 5 + r; }
                    bool over = false; for (int i = 0; i < spots.Count; i++) if (RectTransformUtility.RectangleContainsScreenPoint(spots[i], Input.mousePosition)) { over = true; if (Input.mousePosition != mouse || Input.GetMouseButtonDown(0)) at = i; } mouse = Input.mousePosition; if (UI.TestPick >= 0) { at = Mathf.Min(UI.TestPick, 14); UI.TestPick = -1; UI.TestConfirm = true; }
                    var t = all.First(x => x.branch == at / 5 && x.row == at % 5);
                    if (UI.Confirm || over && UI.Click)
                    {
                        if (who.Learn(t)) { Sound.Play("levelup", .6f); redraw = true; } else if (who.Has(t) && t.art != null && who.art != t.art) { who.art = t.art; Sound.Play("equip"); redraw = true; } else if (!who.Has(t)) { Sound.Play("cancel", .5f); UI.Toast(who.Open(t) ? "Not enough points" : "Learn the step before it first"); } GameState.Notify();
                    }
                    else if (UI.TakeBack && who.Has(t)) { if (Game.I.Fighting) UI.Toast("Not in the middle of a fight"); else if (who.Forget(t)) { Sound.Play("page", .7f); redraw = true; GameState.Notify(); } else UI.Toast("Take back the step after it first"); }
                    else if (S.party.Count > 1 && (turn = UI.Page2) != 0) { turned = turn; who = Next(who); at = 0; Sound.Play("move", .6f); redraw = true; }
                    else if (UI.Cancel) { Sound.Play("cancel", .7f); Object.Destroy(pg.gameObject); yield break; }
                    if (!redraw) yield return null;
                }
                if (!pg) yield break; Object.Destroy(pg.gameObject);
            }
        }
    }
}
