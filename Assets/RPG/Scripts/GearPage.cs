using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// The equipment page: the hero in the middle of what they wear, their numbers as bars, and everything in the bag that fits.
    public static partial class Menus
    {
        static readonly (string name, string icon)[] StatNames = { ("Health", "potion"), ("SP", "ether"), ("Attack", "sword1"), ("Magic", "staff2"), ("Defence", "armor2"), ("Speed", "charm1") };
        internal static int[] Numbers(Member m) => new[] { m.MaxHp, m.MaxSp, m.Atk, m.Mag, m.Defense, m.Spd };
        static string Worn(Member m, int slot) => slot == 0 ? m.weapon : slot == 1 ? m.armor : m.charm;
        /// What the numbers would be with something else in a slot.
        internal static int[] With(Member m, int slot, string id) { string old = Worn(m, slot); void Put(string g) { if (slot == 0) m.weapon = g; else if (slot == 1) m.armor = g; else m.charm = g; } Put(id); var n = Numbers(m); Put(old); return n; }
        static string Better(int[] now, int[] then)
        {
            var p = new List<string>(); string[] nick = { "HP", "SP", "Atk", "Mag", "Def", "Spd" }; for (int i = 0; i < 6; i++) if (then[i] != now[i]) p.Add($"<color={(then[i] > now[i] ? "#9FE8A0" : "#F08A7A")}>{(then[i] > now[i] ? "+" : "")}{then[i] - now[i]} {nick[i]}</color>"); return p.Count == 0 ? "The same" : string.Join("  ", p);
        }
        static string Blow(Element e) => Armoury.Blow(e);
        static IEnumerator Equipment()
        {
            var who = S.party.FirstOrDefault(m => m.id == S.leader) ?? S.party[0]; int slot = 0, at = 0; bool inBag = false; string[] kinds = { "Weapon", "Armour", "Charm" }; var kind = new[] { ItemKind.Weapon, ItemKind.Armor, ItemKind.Charm }; const int Rows = 6;
            while (true)
            {
                var pg = Frame("Equipment", true, 2); UI.Label(pg, UI.K("Enter  Change        T  Put on the best        " + (S.party.Count > 1 ? "Q and R  Another hero" : ""), "A  Change        Y  Put on the best        " + (S.party.Count > 1 ? "LB and RB  Another hero" : "")), 25, new Rect(440, 968, 900, 36), TextAlignmentOptions.TopLeft, UI.Dim);
                var left = UI.Panel(pg, List); var right = UI.Panel(pg, Side); bool redraw = false; var now = Numbers(who); var spots = new List<RectTransform>(); var tabs = new List<RectTransform>();

                // the hero and the three things they wear
                UI.Title(left, who.Def.name, 44, new Rect(38, 18, 330, 62)); UI.Label(left, $"{who.Def.role}, level {who.level}", 26, new Rect(40, 76, 330, 40), TextAlignmentOptions.TopLeft, UI.Dim); int others = S.party.Count; for (int i = 0; i < others && others > 1; i++) { var r = UI.Node("Hero", left); UI.Put(r, new Rect(642 - (others - i) * 78, 24, 72, 76)); var m = S.party[i]; if (m == who) UI.Block(r, new Rect(-14, -14, 100, 104), new Color(1, .68f, .24f, .7f), "glow"); UI.Portrait(r, SpriteBank.Face(m.Def.sprite), new Rect(0, 0, 72, 76)); if (m != who) UI.Block(r, new Rect(6, 6, 60, 64), new Color(.3f, .2f, .13f, .45f)); tabs.Add(r); }
                UI.Block(left, new Rect(8, 112, 262, 300), new Color(1, .8f, .45f, .5f), "glow"); UI.Block(left, new Rect(62, 352, 154, 36), new Color(.25f, .15f, .08f, .4f), "glow"); var walk = SpriteBank.Walk(who.Def.sprite); var figure = UI.Picture(left, walk[7], new Rect(56, 128, 166, 250));
                for (int i = 0; i < 3; i++)
                {
                    string g = Worn(who, i); var r = UI.Node("Slot", left); UI.Put(r, new Rect(262, 122 + i * 94, 384, 88)); spots.Add(r); r.gameObject.AddComponent<Sheet>(); UI.Block(r, new Rect(0, 0, 384, 88), Color.clear, "brush"); var f = UI.Panel(r, new Rect(8, 6, 76, 76), true); var pic = UI.Picture(f, UI.Icon(string.IsNullOrEmpty(g) ? new[] { "sword1", "armor1", "charm1" }[i] : g), new Rect(13, 13, 50, 50)); if (string.IsNullOrEmpty(g)) pic.color = new Color(0, 0, 0, .35f);
                    UI.Label(r, kinds[i], 21, new Rect(100, 8, 270, 32), TextAlignmentOptions.TopLeft, UI.Dim); var n = UI.Label(r, string.IsNullOrEmpty(g) ? "Nothing yet" : GameData.Items[g].name, 28, new Rect(100, 36, 274, 44)); n.enableAutoSizing = true; n.fontSizeMin = 20; n.fontSizeMax = 30; n.enableWordWrapping = false;
                }
                UI.Divider(left, 36, 416, 608);

                // the numbers, each as a bar with room for a change
                var peers = GameData.Members.Keys.Select(k => Member.Create(k, who.level)).ToList();   // the bars compare with what every hero has at this level, so they show who is good at what
                float[] full = new float[6]; for (int i = 0; i < 6; i++) { int most = now[i]; foreach (var m in S.party) most = Mathf.Max(most, Numbers(m)[i]); foreach (var m in peers) most = Mathf.Max(most, Numbers(m)[i]); foreach (var it in S.items) { var d = GameData.Items[it.id]; for (int k = 0; k < 3; k++) if (d.kind == kind[k] && GameState.CanEquip(who, d)) most = Mathf.Max(most, With(who, k, d.id)[i]); } full[i] = most * 1.08f; }
                var solid = new Image[6]; var change = new Image[6]; var value = new TMP_Text[6]; var delta = new TMP_Text[6];
                for (int i = 0; i < 6; i++)
                {
                    float y = 444 + i * 54; UI.Picture(left, UI.Icon(StatNames[i].icon), new Rect(42, y, 38, 38)); UI.Label(left, StatNames[i].name, 27, new Rect(92, y + 2, 150, 40)); value[i] = UI.Label(left, now[i].ToString(), 29, new Rect(196, y, 92, 42), TextAlignmentOptions.TopRight); change[i] = UI.Bar(left, new Rect(308, y + 11, 236, 18), now[i] / full[i], Color.clear); solid[i] = UI.Bar(left, new Rect(308, y + 11, 236, 18), now[i] / full[i], new[] { new Color(.42f, .72f, .36f), new Color(.34f, .54f, .86f), new Color(.82f, .4f, .24f), new Color(.62f, .42f, .8f), new Color(.72f, .6f, .34f), new Color(.32f, .66f, .64f) }[i]); solid[i].transform.parent.parent.GetComponent<Image>().color = Color.clear; delta[i] = UI.Label(left, "", 27, new Rect(552, y + 1, 96, 42), TextAlignmentOptions.TopLeft);
                }

                // the bag
                var bag = new List<ItemDef>(); var row = new List<(RectTransform r, Image bg, Image icon, TMP_Text name, TMP_Text note, TMP_Text tag)>(); var head = UI.Title(right, "", 34, new Rect(40, 18, 620, 54)); var none = UI.Label(right, "", 27, new Rect(44, 104, 620, 120), TextAlignmentOptions.TopLeft, UI.Dim); var more = UI.Label(right, "", 20, new Rect(40, 536, 630, 30), TextAlignmentOptions.TopRight, UI.Dim);
                for (int i = 0; i < Rows; i++) { var r = UI.Node("Row", right); UI.Put(r, new Rect(28, 82 + i * 76, 654, 72)); r.gameObject.AddComponent<Sheet>(); var bg = UI.Block(r, new Rect(0, 0, 654, 72), Color.clear, "brush"); var f = UI.Panel(r, new Rect(12, 5, 62, 62), true); var ic = UI.Picture(f, null, new Rect(10, 10, 42, 42)); row.Add((r, bg, ic, UI.Label(r, "", 28, new Rect(90, 4, 430, 40)), UI.Label(r, "", 22, new Rect(90, 38, 540, 32)), UI.Label(r, "", 23, new Rect(420, 8, 192, 34), TextAlignmentOptions.TopRight, UI.Gold))); }
                UI.Divider(right, 36, 566, 638); var name = UI.Title(right, "", 32, new Rect(44, 588, 460, 50)); var hit = UI.Picture(right, null, new Rect(520, 590, 40, 40)); var hits = UI.Label(right, "", 25, new Rect(568, 594, 120, 36)); var desc = UI.Label(right, "", 26, new Rect(44, 640, 624, 70)); desc.enableAutoSizing = true; desc.fontSizeMin = 20; desc.fontSizeMax = 28; var gives = UI.Label(right, "", 26, new Rect(44, 716, 624, 44)); gives.enableAutoSizing = true; gives.fontSizeMin = 18; gives.fontSizeMax = 28;

                void Fill() { bag.Clear(); string g = Worn(who, slot); if (!string.IsNullOrEmpty(g)) bag.Add(GameData.Items[g]); bag.AddRange(S.items.Select(i => GameData.Items[i.id]).Where(d => d.kind == kind[slot] && GameState.CanEquip(who, d) && d.id != g).OrderByDescending(d => d.price)); }
                RectTransform kin = null; int shown = -1; var mouse = Input.mousePosition; Fill(); at = Mathf.Clamp(at, 0, Mathf.Max(0, bag.Count - 1)); yield return null;
                void Tell()
                {
                    Fill(); int off = Mathf.Clamp(at - Rows + 1, 0, Mathf.Max(0, bag.Count - Rows)); head.text = slot == 0 ? $"Weapons for {who.Def.name}" : slot == 1 ? "Armour" : "Charms"; string g = Worn(who, slot); none.rectTransform.anchoredPosition = new Vector2(44, -(104 + bag.Count * 76)); none.text = bag.Count > (string.IsNullOrEmpty(g) ? 0 : 1) ? "" : "Nothing else in your bag fits here. Shops sell more, and so do travellers you have helped."; more.text = bag.Count > Rows ? $"{at + 1} of {bag.Count}" : "";
                    for (int i = 0; i < Rows; i++)
                    {
                        bool any = off + i < bag.Count; row[i].r.gameObject.SetActive(any); if (!any) continue; var d = bag[off + i]; bool sel = inBag && off + i == at, worn = d.id == g; row[i].bg.color = sel ? new Color(.58f, .2f, .13f, .94f) : Color.clear; row[i].icon.sprite = UI.Icon(d.id); row[i].icon.enabled = row[i].icon.sprite; row[i].name.text = d.name; row[i].name.color = sel ? new Color(1, .96f, .87f) : UI.Inked(UI.Cream); row[i].tag.text = worn ? "Worn" : S.news.Contains(d.id) ? "New" : S.Count(d.id) > 1 ? "x" + S.Count(d.id) : ""; if (sel) S.news.Remove(d.id); row[i].tag.color = sel ? new Color(1, .87f, .6f) : UI.Inked(UI.Gold);
                        string note = (slot == 0 ? Armoury.Of(d).name + "     " : "") + (worn ? "" : Better(now, With(who, slot, d.id))); row[i].note.text = sel ? System.Text.RegularExpressions.Regex.Replace(note, "<.*?>", "") : note; row[i].note.color = sel ? new Color(1, .9f, .75f) : UI.Inked(UI.Dim);
                    }
                    for (int i = 0; i < 3; i++) { var bg = spots[i].GetComponentInChildren<Image>(); bool sel = i == slot; bg.color = sel ? inBag ? new Color(.58f, .2f, .13f, .4f) : new Color(.58f, .2f, .13f, .94f) : Color.clear; var t = spots[i].GetComponentsInChildren<TMP_Text>(); t[0].color = sel && !inBag ? new Color(1, .87f, .6f) : UI.Inked(UI.Dim); t[1].color = sel && !inBag ? new Color(1, .96f, .87f) : UI.Inked(UI.Cream); }
                    var it = inBag ? at < bag.Count ? bag[at] : null : string.IsNullOrEmpty(g) ? null : GameData.Items[g]; name.text = it?.name ?? ""; desc.text = it?.desc ?? ""; hit.sprite = it != null && slot == 0 ? UI.Icon("e_" + it.element) : null; hit.enabled = hit.sprite; hits.text = hit.enabled ? Blow(it.element) : ""; gives.text = it == null || slot == 0 ? "" : Stats(it).Replace("\n", "     "); if (kin) Object.Destroy(kin.gameObject); kin = it != null && slot == 0 ? Marks(right, Armoury.Of(it), Armoury.Of(who), 44, 638) : null; UI.Put(desc.rectTransform, new Rect(44, kin ? 678 : 640, 624, kin ? 88 : 70)); desc.fontSizeMin = kin ? 18 : 20; if (kin) desc.text = $"{it.desc}\n<color=#7A5A3C>{Armoury.Line(it)}</color>";
                    var then = inBag && it != null ? With(who, slot, it.id) : now; for (int i = 0; i < 6; i++) { int d = then[i] - now[i]; UI.SetBar(change[i], Mathf.Max(then[i], now[i]) / full[i]); change[i].color = d > 0 ? new Color(.62f, .95f, .45f) : d < 0 ? new Color(.92f, .34f, .26f) : Color.clear; UI.SetBar(solid[i], Mathf.Min(then[i], now[i]) / full[i]); value[i].text = then[i].ToString(); delta[i].text = d == 0 ? "" : $"<color={(d > 0 ? "#9FE8A0" : "#F08A7A")}>{(d > 0 ? "+" : "")}{d}</color>"; }
                }
                while (pg && !redraw)
                {
                    int key = slot * 100 + at + (inBag ? 1000 : 0); if (key != shown) { if (shown >= 0) Sound.Play("move", .5f); shown = key; Tell(); } figure.sprite = walk[6 + new[] { 0, 1, 2, 1 }[(int)(Time.unscaledTime * 3.4f) % 4]];
                    int h = Axis("Horizontal"), v = Axis("Vertical"); if (h == 0 && v == 0) held = 0; else if ((held -= Time.unscaledDeltaTime) <= 0) { held = held < -.5f || held == 0 ? .3f : .13f; if (v != 0) { if (inBag) at = Mathf.Clamp(at - v, 0, Mathf.Max(0, bag.Count - 1)); else { slot = (slot - v + 3) % 3; at = 0; } } else if (h > 0 && !inBag && bag.Count > 0) { inBag = true; at = 0; } else if (h < 0) inBag = false; }
                    bool over = false; int off = Mathf.Clamp(at - Rows + 1, 0, Mathf.Max(0, bag.Count - Rows)); bool moved = Input.mousePosition != mouse || Input.GetMouseButtonDown(0); mouse = Input.mousePosition; bool Under(RectTransform r) => RectTransformUtility.RectangleContainsScreenPoint(r, Input.mousePosition);
                    for (int i = 0; i < 3; i++) if (Under(spots[i])) { over = true; if (moved && (slot != i || inBag)) { slot = i; at = 0; inBag = false; } } for (int i = 0; i < Rows; i++) if (row[i].r.gameObject.activeSelf && Under(row[i].r)) { over = true; if (moved) { inBag = true; at = off + i; } } if (Input.mouseScrollDelta.y != 0 && inBag) at = Mathf.Clamp(at - (int)Mathf.Sign(Input.mouseScrollDelta.y), 0, bag.Count - 1);
                    if (UI.TestPick >= 0) { if (inBag) at = Mathf.Min(UI.TestPick, bag.Count - 1); else slot = Mathf.Min(UI.TestPick, 2); UI.TestPick = -1; UI.TestConfirm = true; Tell(); } int turn = S.party.Count > 1 ? UI.Page2 : 0; for (int i = 0; i < tabs.Count; i++) if (Under(tabs[i]) && S.party[i] != who && UI.Click) { who = S.party[i]; at = 0; inBag = false; redraw = true; Sound.Play("move", .6f); }
                    if (redraw) break; if (turn != 0) { turned = turn; who = Next(who); at = 0; inBag = false; Sound.Play("move", .6f); redraw = true; }
                    else if (UI.Confirm || over && UI.Click) { if (!inBag) { if (bag.Count > 0) { inBag = true; at = bag.Count > 1 && !string.IsNullOrEmpty(Worn(who, slot)) ? 1 : 0; Sound.Play("confirm", .6f); } else Sound.Play("cancel", .5f); } else if (at < bag.Count && bag[at].id != Worn(who, slot) && S.Equip(who, bag[at].id)) { Sound.Play("equip"); at = 0; inBag = false; redraw = true; } else inBag = false; }
                    else if (UI.TakeBack) { int n = Best(who); UI.Toast(n > 0 ? $"{who.Def.name} put on {n} better {(n == 1 ? "thing" : "things")}" : $"{who.Def.name} already wears the best there is", "t_equip"); Sound.Play(n > 0 ? "equip" : "cancel", .8f); if (n > 0) { at = 0; inBag = false; redraw = true; } }
                    else if (UI.Cancel) { Sound.Play("cancel", .7f); if (inBag) inBag = false; else { Object.Destroy(pg.gameObject); yield break; } }
                    if (!redraw) yield return null;
                }
                if (!pg) yield break; Object.Destroy(pg.gameObject);
            }
        }
        /// The cards that explained something once, to read again.
        static IEnumerator Lessons()
        {
            var known = Lesson.Known.ToList(); var pg = Frame("Lessons", true, 6); RectTransform box = null; yield return UI.Choose(known.Select(c => new Option(c.title, null, true, c.icon)).ToList(), List, true, i => { if (box) Object.Destroy(box.parent.gameObject); box = UI.Panel(pg, Side); Lesson.Draw(box, known[i], Side.width); }, null, 0, pg); if (pg) Object.Destroy(pg.gameObject);
        }
    }
}
