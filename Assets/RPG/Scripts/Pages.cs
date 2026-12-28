using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// The illustrated pages of the menu: what to do next, the bag, skills, quests and beasts.
    public static partial class Menus
    {
        public const int GearTab = 2, TalentTab = 4;
        // ---------------------------------------------------------------- picking from pictures
        /// Moves a choice over cells that are already drawn, with keys, a controller or the mouse.
        class Cells
        {
            public int at, cols = 1, top, turn; public readonly List<RectTransform> cells = new List<RectTransform>(); float rep; Vector3 mouse = Input.mousePosition;
            /// 1: chosen. -1: leave. 2: a page was turned. 0: nothing yet.
            public int Step(int n)
            {
                int h = Axis("Horizontal"), v = Axis("Vertical"); bool go = false; if (h == 0 && v == 0) rep = 0; else if (rep == 0) { go = true; rep = .3f; } else if ((rep -= Time.unscaledDeltaTime) <= 0) { go = true; rep = .12f; }
                if (go && n > 0) { if (v != 0) { int t = at - v * cols; if (t >= 0 && t < n) at = t; else if (v < 0 && at / cols < (n - 1) / cols) at = n - 1; } else if (cols > 1) at = Mathf.Clamp(at + h, 0, n - 1); }
                bool over = false, moved = Input.mousePosition != mouse || Input.GetMouseButtonDown(0); mouse = Input.mousePosition; for (int i = 0; i < cells.Count && top * cols + i < n; i++) if (RectTransformUtility.RectangleContainsScreenPoint(cells[i], Input.mousePosition)) { over = true; if (moved) at = top * cols + i; }
                if (Input.mouseScrollDelta.y != 0 && n > 0) at = Mathf.Clamp(at - (int)Mathf.Sign(Input.mouseScrollDelta.y) * cols, 0, n - 1); if (UI.TestPick >= 0) { if (n > 0) { at = Mathf.Min(UI.TestPick, n - 1); UI.TestConfirm = true; } UI.TestPick = -1; }
                at = Mathf.Clamp(at, 0, Mathf.Max(0, n - 1)); int rows = Mathf.Max(1, cells.Count / cols); top = Mathf.Clamp(top, at / cols - rows + 1, at / cols); top = Mathf.Max(0, top); int p = UI.Page2; if (p != 0) { turn = p; return 2; } if (n > 0 && (UI.Confirm || over && UI.Click)) return 1; return UI.Cancel ? -1 : 0;
            }
        }
        static readonly Color Warm = new Color(1, .7f, .28f, .75f), Wash = new Color(1, .74f, .36f, .42f);
        static TMP_Text Fit(TMP_Text t, float least) { t.enableAutoSizing = true; t.fontSizeMax = t.fontSize; t.fontSizeMin = least; return t; }
        static TMP_Text One(TMP_Text t, float least) { t.enableWordWrapping = false; return Fit(t, least); }
        static void Hint(Transform pg, string keys, string pad) => UI.Label(pg, UI.K(keys, pad), 25, new Rect(440, 968, 1200, 36), TextAlignmentOptions.TopLeft, UI.Dim);
        /// A picture in a wooden slot with light behind it.
        static void Shown(Transform box, Sprite s, Rect a, bool dark = false) { UI.Block(box, new Rect(a.x - a.width * .35f, a.y - a.height * .35f, a.width * 1.7f, a.height * 1.7f), new Color(1, .74f, .34f, .55f), "glow"); var f = UI.Panel(box, a, true); var p = UI.Picture(f, s, new Rect(a.width * .13f, a.height * .13f, a.width * .74f, a.height * .74f)); if (dark) p.color = new Color(0, 0, 0, .8f); }
        /// Small framed facts in rows of three: a picture, a number and a word. Gives back the height used.
        static float Facts(Transform box, float x, float y, List<(string icon, string big, string small)> l) { for (int i = 0; i < l.Count; i++) { float cx = x + i % 3 * 212, cy = y + i / 3 * 72; UI.Block(box, new Rect(cx, cy, 200, 64), new Color(.45f, .28f, .14f, .13f), "bar", 12); UI.Picture(box, UI.Icon(l[i].icon), new Rect(cx + 10, cy + 11, 42, 42)); One(UI.Label(box, l[i].big, 28, new Rect(cx + 62, cy + 3, 132, 36)), 17); One(UI.Label(box, l[i].small, 20, new Rect(cx + 62, cy + 36, 132, 26), TextAlignmentOptions.TopLeft, UI.Dim), 14); } return (l.Count + 2) / 3 * 72; }
        static int SlotOf(ItemDef d) => d.kind == ItemKind.Weapon ? 0 : d.kind == ItemKind.Armor ? 1 : d.kind == ItemKind.Charm ? 2 : -1;
        static string Sort(ItemDef d) => d.kind == ItemKind.Key ? "Quest item" : d.kind == ItemKind.Consumable ? d.boon != null ? "A good meal" : "To eat or drink" : d.kind == ItemKind.Armor ? "Armour" : d.kind == ItemKind.Weapon ? Armoury.Of(d).name : d.kind.ToString();

        // ---------------------------------------------------------------- one thing, looked at closely
        static void ItemCard(RectTransform box, ItemDef d, int price, string act)
        {
            Shown(box, UI.Icon(d.id), new Rect(48, 36, 136, 136)); One(UI.Title(box, d.name, 36, new Rect(214, 38, 450, 56)), 22); UI.Label(box, Sort(d) + (S.Count(d.id) > 0 ? $", you have {S.Count(d.id)}" : ""), 25, new Rect(216, 94, 450, 38), TextAlignmentOptions.TopLeft, UI.Dim); if (price > 0) { UI.Picture(box, UI.Icon("gold"), new Rect(214, 132, 34, 34)); UI.Label(box, price.ToString(), 28, new Rect(256, 130, 200, 40), TextAlignmentOptions.TopLeft, UI.Gold); }
            UI.Divider(box, 36, 194, 638); Fit(UI.Label(box, d.desc, 27, new Rect(44, 216, 624, 72)), 19); float y = 298; var l = new List<(string, string, string)>(); void A(string icon, int v, string n) { if (v != 0) l.Add((icon, (v > 0 ? "+" : "") + v, n)); } int slot = SlotOf(d);
            if (slot == 0) l.Add(("e_" + d.element, Blow(d.element), "Kind of blow")); A("potion", d.hp, d.kind == ItemKind.Consumable ? "Health back" : "Health"); A("ether", d.sp, d.kind == ItemKind.Consumable ? "SP back" : "SP"); A("sword1", d.atk, "Attack"); A("staff2", d.mag, "Magic"); A("armor2", d.def, "Defence"); A("charm1", d.spd, "Speed"); if (d.revive) l.Add(("revive", "Revives", "A fallen friend")); if (!string.IsNullOrEmpty(d.boon)) l.Add(("stew", GameData.Boon(d.boon).name, "For a few minutes")); if (Temper.Uses(d.id)) { UI.Picture(box, UI.Icon("sword2"), new Rect(44, y, 44, 44)); Fit(UI.Label(box, "A smith can use this to make a weapon stronger.", 25, new Rect(102, y + 6, 560, 40)), 17); y += 58; } if (d.kind != ItemKind.Key) y += Facts(box, 40, y, l) + 8;
            if (d.kind == ItemKind.Key)
            {
                var q = GameData.Quests.FirstOrDefault(o => S.Active(o.id) && (o.start == d.id || o.goals.Any(g => g.goal == Goal.Collect && g.target == d.id))); if (q != null) { UI.Label(box, "Somebody is waiting for this", 23, new Rect(44, y, 600, 36), TextAlignmentOptions.TopLeft, UI.Dim); UI.Portrait(box, SpriteBank.Face(GameData.Npcs[q.turnIn].sprite), new Rect(44, y + 40, 92, 98)); UI.Title(box, GameData.Npcs[q.turnIn].name, 29, new Rect(158, y + 50, 500, 44)); UI.Label(box, q.title, 25, new Rect(158, y + 92, 500, 38)); }
            }
            else
            {
                UI.Label(box, slot >= 0 ? "Who could use it" : "The party", 23, new Rect(44, y, 600, 34), TextAlignmentOptions.TopLeft, UI.Dim); y += 36; foreach (var m in S.party)
                {
                    bool can = slot < 0 || GameState.CanEquip(m, d); if (!can && slot == 0 && S.Party(d.onlyFor) != null) continue; var r = UI.Node("Hero", box); UI.Put(r, new Rect(44, y, 624, 58)); r.gameObject.AddComponent<Sheet>(); if (!can) r.gameObject.AddComponent<CanvasGroup>().alpha = .38f; UI.Portrait(r, SpriteBank.Face(m.Def.sprite), new Rect(0, 0, 52, 56)); UI.Label(r, m.Def.name, 26, new Rect(66, 9, 130, 40));
                    if (slot < 0) { UI.Bar(r, new Rect(200, 12, 250, 14), (float)m.hp / m.MaxHp, new Color(.42f, .74f, .38f)); UI.Bar(r, new Rect(200, 34, 250, 14), (float)m.sp / Mathf.Max(1, m.MaxSp), new Color(.36f, .56f, .92f)); UI.Label(r, $"{m.hp}/{m.MaxHp}", 22, new Rect(464, 0, 160, 30)); UI.Label(r, $"{m.sp}/{m.MaxSp}", 22, new Rect(464, 26, 160, 30)); }
                    else One(UI.Label(r, !can ? "Not for " + m.Def.name : Worn(m, slot) == d.id ? "Wearing it" : Better(Numbers(m), With(m, slot, d.id)), 26, new Rect(200, 9, 420, 40)), 17); y += 62; if (slot == 0 && can) Kind(box, d, y + 6);
                }
            }
            if (act != null) UI.Label(box, UI.K("Enter", "A") + "  " + act, 25, new Rect(44, 744, 624, 38), TextAlignmentOptions.TopLeft, UI.Gold);
        }

        // ---------------------------------------------------------------- the bag
        static readonly (string name, string icon, ItemKind? kind)[] Pockets = { ("Everything", "t_items", null), ("To eat and drink", "potion", ItemKind.Consumable), ("Weapons", "sword1", ItemKind.Weapon), ("Armour", "armor2", ItemKind.Armor), ("Charms", "charm1", ItemKind.Charm), ("Quest items", "letter", ItemKind.Key) };
        static IEnumerator Items()
        {
            int bag = 0; var c = new Cells { cols = 6 }; while (true)
            {
                var pg = Frame("Items", true, 1); Hint(pg, "Enter  Use or put on        T  Heal everyone        Q and R  Another pocket", "A  Use or put on        Y  Heal everyone        LB and RB  Another pocket"); var left = UI.Panel(pg, List); c.cells.Clear(); var tabs = new List<RectTransform>(); var all = S.items.Select(i => GameData.Items[i.id]).Where(d => Pockets[bag].kind == null || d.kind == Pockets[bag].kind).OrderBy(d => d.kind == ItemKind.Consumable ? 0 : d.kind == ItemKind.Key ? 5 : (int)d.kind + 1).ThenBy(d => d.price).ToList();
                for (int i = 0; i < Pockets.Length; i++) { var r = UI.Node("Pocket", left); UI.Put(r, new Rect(38 + i * 78, 22, 70, 70)); if (i == bag) UI.Block(r, new Rect(-16, -16, 102, 102), Warm, "glow"); var f = UI.Panel(r, new Rect(0, 0, 70, 70), true); var pic = UI.Picture(f, UI.Icon(Pockets[i].icon), new Rect(14, 14, 42, 42)); if (i != bag) pic.color = new Color(1, 1, 1, .5f); tabs.Add(r); }
                UI.Title(left, Pockets[bag].name, 32, new Rect(40, 104, 420, 50)); UI.Label(left, all.Count == 1 ? "1 thing" : all.Count + " things", 24, new Rect(400, 112, 244, 36), TextAlignmentOptions.TopRight, UI.Dim);
                var glow = new List<Image>(); var pics = new List<Image>(); var many = new List<TMP_Text>(); var dots = new List<Image>(); for (int i = 0; i < 36; i++) { var r = UI.Node("Cell", left); UI.Put(r, new Rect(36 + i % 6 * 102, 160 + i / 6 * 101, 96, 96)); r.gameObject.AddComponent<Sheet>(); glow.Add(UI.Block(r, new Rect(-20, -20, 136, 136), Warm, "glow")); var f = UI.Panel(r, new Rect(0, 0, 96, 96), true); pics.Add(UI.Picture(f, null, new Rect(18, 14, 60, 60))); many.Add(UI.Label(r, "", 23, new Rect(30, 63, 56, 30), TextAlignmentOptions.TopRight)); dots.Add(Dot(r, 72, -6)); c.cells.Add(r); }
                RectTransform card = null; int shown = -1, got = 0; yield return null; while (pg)
                {
                    got = c.Step(all.Count); for (int i = 0; i < tabs.Count; i++) if (RectTransformUtility.RectangleContainsScreenPoint(tabs[i], Input.mousePosition) && UI.Click) { bag = i; c.at = 0; got = 3; } if (got == 0 && UI.TakeBack) { string done = HealAll(); UI.Toast(done, "potion"); Sound.Play(done.StartsWith("Used") ? "potion" : "cancel", .7f); got = 3; } if (got != 0) break;
                    int key = c.at + c.top * 1000; if (key != shown)
                    {
                        if (shown >= 0) Sound.Play("move", .5f); shown = key; for (int i = 0; i < 36; i++) { int k = c.top * 6 + i; var d = k < all.Count ? all[k] : null; glow[i].enabled = d != null && k == c.at; pics[i].sprite = d == null ? null : UI.Icon(d.id); pics[i].enabled = pics[i].sprite; dots[i].enabled = d != null && S.news.Contains(d.id); many[i].text = d != null && S.Count(d.id) > 1 ? S.Count(d.id).ToString() : ""; c.cells[i].localScale = Vector3.one * (glow[i].enabled ? 1.05f : 1); c.cells[i].GetComponentsInChildren<Image>().First(m => m.name == "Panel").color = d == null ? new Color(1, 1, 1, .45f) : Color.white; }
                        if (all.Count > 0) S.news.Remove(all[c.at].id); if (card) Object.Destroy(card.parent.gameObject); card = UI.Panel(pg, Side); if (all.Count == 0) UI.Label(card, bag == 5 ? "Things people ask you for are kept here." : "Nothing here yet. Shops, chests and beaten foes will fill it.", 27, new Rect(44, 60, 620, 120), TextAlignmentOptions.TopLeft, UI.Dim); else ItemCard(card, all[c.at], SellPrice(all[c.at]), all[c.at].kind == ItemKind.Key || all[c.at].kind == ItemKind.Material ? null : SlotOf(all[c.at]) >= 0 ? "Put it on" : "Use it");
                    }
                    yield return null;
                }
                if (!pg) yield break; if (got == 1 && (all[c.at].kind == ItemKind.Key || all[c.at].kind == ItemKind.Material)) got = 0; Object.Destroy(pg.gameObject); if (got < 0) { Sound.Play("cancel", .7f); yield break; } if (got == 2) { bag = (bag + c.turn + Pockets.Length) % Pockets.Length; c.at = 0; } if (got >= 2) Sound.Play("move", .6f); if (got != 1) continue; Sound.Play("confirm", .6f); var it = all[c.at];
                if (it.kind == ItemKind.Consumable) { yield return PickMember("Use on whom?", m => GameState.CanUse(it, m)); if (UI.Choice >= 0 && S.Use(it.id, S.party[UI.Choice])) Sound.Play("potion"); }
                else { yield return PickMember("Who puts it on?", m => GameState.CanEquip(m, it)); if (UI.Choice >= 0 && S.Equip(S.party[UI.Choice], it.id)) Sound.Play("equip"); }
            }
        }

        // ---------------------------------------------------------------- skills
        static IEnumerator Skills()
        {
            var who = S.party.FirstOrDefault(m => m.id == S.leader) ?? S.party[0]; string[] keys = UI.Pad ? new[] { "LB and X", "LB and Y", "LB and B", "LB and A" }.Select(Pads.Words).ToArray() : new[] { Keys.Name(Act.Skill1), Keys.Name(Act.Skill2), Keys.Name(Act.Skill3), Keys.Name(Act.Skill4) }; var c = new Cells(); while (true)
            {
                var all = who.Def.skills.Select(s => GameData.Skills[s]).ToList(); if (who.Art != null) all.Add(who.Art); var pg = Frame(who.Def.name + "'s skills", true, 3); bool heals = all.Any(s => s.heal && s.level <= who.level); Hint(pg, (heals ? "Enter  Heal from here        " : "") + (S.party.Count > 1 ? "Q and R  Another hero" : ""), (heals ? "A  Heal from here        " : "") + (S.party.Count > 1 ? "LB and RB  Another hero" : "")); var left = UI.Panel(pg, List); c.cells.Clear(); var wash = new List<Image>(); var tabs = new List<RectTransform>();
                UI.Title(left, who.Def.name, 38, new Rect(38, 20, 330, 54)); UI.Label(left, $"{who.Def.role}, level {who.level}", 25, new Rect(40, 72, 330, 38), TextAlignmentOptions.TopLeft, UI.Dim); for (int i = 0; i < S.party.Count && S.party.Count > 1; i++) { var r = UI.Node("Hero", left); UI.Put(r, new Rect(642 - (S.party.Count - i) * 78, 24, 72, 76)); var m = S.party[i]; if (m == who) UI.Block(r, new Rect(-14, -14, 100, 104), Warm, "glow"); UI.Portrait(r, SpriteBank.Face(m.Def.sprite), new Rect(0, 0, 72, 76)); if (m != who) UI.Block(r, new Rect(6, 6, 60, 64), new Color(.3f, .2f, .13f, .45f)); tabs.Add(r); }
                float high = all.Count > 4 ? 130 : 160; for (int i = 0; i < all.Count; i++)
                {
                    var s = all[i]; bool open = s.level <= who.level; var r = UI.Node("Skill", left); UI.Put(r, new Rect(26, 122 + i * high, 628, high - 8)); r.gameObject.AddComponent<Sheet>(); wash.Add(UI.Block(r, new Rect(0, 0, 628, high - 8), Wash, "brush")); var inner = UI.Node("In", r); UI.Put(inner, new Rect(0, (high - 128) / 2, 628, 120)); if (!open) inner.gameObject.AddComponent<CanvasGroup>().alpha = .5f; var f = UI.Panel(inner, new Rect(16, 10, 100, 100), true); UI.Picture(f, UI.Icon(s.art ? s.icon : "s_" + s.id), new Rect(16, 16, 68, 68)); One(UI.Title(inner, s.name, 31, new Rect(136, 8, 330, 48)), 20);
                    string cap = s.art ? UI.K("V", "LB and stick") : keys[Mathf.Min(i, 3)]; float w = Mathf.Max(46, 24 + cap.Length * 12); UI.Key(inner, cap, new Rect(606 - w, 12, w, 44), 23); if (open) Lesson.Facts(inner, who, s, 136, 62); else { UI.Picture(inner, UI.Icon("m_lock"), new Rect(136, 58, 42, 42)); UI.Label(inner, $"Learned at level {s.level}", 26, new Rect(188, 62, 400, 40)); } c.cells.Add(r);
                }
                RectTransform box = null; int shown = -1, got = 0; yield return null; while (pg)
                {
                    got = c.Step(all.Count); for (int i = 0; i < tabs.Count; i++) if (S.party[i] != who && RectTransformUtility.RectangleContainsScreenPoint(tabs[i], Input.mousePosition) && UI.Click) { who = S.party[i]; c.at = 0; got = 3; } if (got != 0) break; if (c.at != shown)
                    {
                        if (shown >= 0) Sound.Play("move", .5f); shown = c.at; for (int i = 0; i < wash.Count; i++) wash[i].enabled = i == shown; if (box) Object.Destroy(box.parent.gameObject); box = UI.Panel(pg, Side); var s = all[shown]; Shown(box, UI.Icon(s.art ? s.icon : "s_" + s.id), new Rect(48, 40, 150, 150)); One(UI.Title(box, s.name, 38, new Rect(228, 56, 440, 58)), 22); string cap = s.art ? UI.K("V", "LB and stick") : keys[Mathf.Min(shown, 3)]; float w = Mathf.Max(46, 24 + cap.Length * 12); UI.Key(box, cap, new Rect(228, 122, w, 46), 24); UI.Label(box, "in a fight", 25, new Rect(242 + w, 128, 300, 38), TextAlignmentOptions.TopLeft, UI.Dim); UI.Divider(box, 36, 216, 638); Fit(UI.Label(box, s.desc, 29, new Rect(44, 244, 624, 116)), 20);
                        var l = new List<(string, string, string)>(); if (!s.heal && s.power > 0) l.Add(("e_" + s.element, Blow(s.element), "Kind of blow")); l.Add(("ether", who.Cost(s) + " SP", "Cost")); l.Add(("t/I_Clock", $"{who.Cooldown(s):0.#} s", "Rest between")); if (s.heal) l.Add(("potion", "+" + who.Healing(s), "Health back")); Facts(box, 40, 372, l);
                        if (!s.heal && s.power > 0) { var foes = GameData.Enemies.Values.Where(e => S.Tally("kill_" + e.id) > 0 && e.weak.Contains(s.element)).OrderByDescending(e => S.Tally("kill_" + e.id)).Take(5).ToList(); UI.Label(box, foes.Count > 0 ? "Good against" : "You have not met anything that is weak to this yet.", 24, new Rect(44, 540, 624, 36), TextAlignmentOptions.TopLeft, UI.Dim); for (int i = 0; i < foes.Count; i++) { var f = UI.Panel(box, new Rect(44 + i * 124, 580, 112, 112), true); var p = UI.Picture(f, SpriteBank.Monster(foes[i].sprite), new Rect(14, 14, 84, 84)); if (foes[i].tint != default) p.color = foes[i].tint; One(UI.Label(box, foes[i].name.Split(',')[0], 19, new Rect(40 + i * 124, 696, 120, 28), TextAlignmentOptions.Top, UI.Dim), 12); } }
                        else if (s.heal) UI.Label(box, UI.K("Enter", "A") + "  Use it from here", 25, new Rect(44, 744, 624, 38), TextAlignmentOptions.TopLeft, UI.Gold);
                    }
                    yield return null;
                }
                if (!pg) yield break; Object.Destroy(pg.gameObject); if (got < 0) { Sound.Play("cancel", .7f); yield break; } if (got == 2) { if (S.party.Count > 1) { turned = c.turn; who = Next(who); c.at = 0; Sound.Play("move", .6f); } continue; } if (got == 3) { Sound.Play("move", .6f); continue; }
                var sk = all[c.at]; if (!sk.heal || sk.level > who.level) continue; if (Game.I.Fighting) { Sound.Play("cancel", .5f); UI.Toast("Not in the middle of a fight. Use the skill key for that."); continue; } if (sk.target == Target.AllAllies && S.party.All(m => m.hp <= 0 || m.hp >= m.MaxHp)) { Sound.Play("cancel", .5f); UI.Toast("Everybody is well"); continue; } if (who.sp < who.Cost(sk) || who.hp <= 0) { Sound.Play("cancel", .5f); UI.Toast(who.hp <= 0 ? who.Def.name + " needs help first" : "Not enough SP"); continue; }
                int pow = who.Healing(sk); if (sk.target == Target.AllAllies) { who.sp -= who.Cost(sk); foreach (var m in S.party.Where(m => m.hp > 0)) { m.hp += pow; m.Clamp(); } Sound.Play("heal"); } else { yield return PickMember("Heal whom?", m => m.hp > 0 && m.hp < m.MaxHp); if (UI.Choice >= 0) { who.sp -= who.Cost(sk); var m = S.party[UI.Choice]; m.hp += pow; m.Clamp(); Sound.Play("heal"); } } GameState.Notify();
            }
        }

        // ---------------------------------------------------------------- quests
        static void QuestCard(RectTransform box, QuestDef q)
        {
            bool done = S.Done(q.id), ready = S.Ready(q); UI.Portrait(box, SpriteBank.Face(GameData.Npcs[q.giver].sprite), new Rect(44, 34, 124, 132)); One(UI.Title(box, q.title, 36, new Rect(194, 36, 470, 56)), 20); UI.Label(box, (q.main ? "Main story" : "Side quest") + ", from " + GameData.Npcs[q.giver].name, 25, new Rect(196, 90, 470, 38), TextAlignmentOptions.TopLeft, UI.Dim); if (!done) UI.Label(box, Ahead.Fits(q), 25, new Rect(196, 126, 470, 38)); else UI.Label(box, "<color=#9FE8A0>Complete</color>", 26, new Rect(196, 126, 470, 38));
            UI.Divider(box, 36, 184, 638); Fit(UI.Label(box, q.summary, 27, new Rect(44, 208, 624, 100)), 19); float y = 318; for (int i = 0; i < q.goals.Length; i++)
            {
                int n = done ? q.goals[i].count : S.Progress(q, i), of = q.goals[i].count; bool got = n >= of; UI.Block(box, new Rect(46, y + 3, 32, 32), got ? new Color(.36f, .6f, .27f) : new Color(.3f, .19f, .12f, .32f), "disc"); if (!got) UI.Block(box, new Rect(51, y + 8, 22, 22), new Color(.93f, .85f, .68f), "disc"); One(UI.Label(box, q.goals[i].text, 27, new Rect(94, y, of > 1 ? 450 : 570, 40)), 18); if (of > 1) { UI.Label(box, $"{n}/{of}", 27, new Rect(550, y, 114, 40), TextAlignmentOptions.TopRight, UI.Gold); UI.Bar(box, new Rect(94, y + 40, 570, 13), (float)n / of, new Color(.88f, .62f, .24f)); y += 18; } y += 50;
            }
            if (ready && !done) { UI.Portrait(box, SpriteBank.Face(GameData.Npcs[q.turnIn].sprite), new Rect(44, y + 4, 60, 64)); UI.Label(box, $"<color=#9FE8A0>Go back to {GameData.Npcs[q.turnIn].name}</color>", 28, new Rect(122, y + 18, 540, 42)); y += 76; }
            y = Mathf.Max(y + 14, 560); UI.Label(box, done ? "You were given" : "Reward", 24, new Rect(44, y, 300, 34), TextAlignmentOptions.TopLeft, UI.Dim); y += 38; var l = new List<(Sprite s, string t)> { (UI.Icon("gold"), q.gold.ToString()), (UI.Icon("t_skills"), q.xp + " XP") }; if (q.recruit != null) l.Add((SpriteBank.Face(GameData.Members[q.recruit].sprite), "Joins you")); foreach (var g in q.items.GroupBy(i => i)) l.Add((UI.Icon(g.Key), g.Count() > 1 ? "x" + g.Count() : GameData.Items[g.Key].name));
            float gap = Mathf.Min(122, 624f / l.Count); for (int i = 0; i < l.Count; i++) { var f = UI.Panel(box, new Rect(44 + i * gap + (gap - 84) / 2 - 8, y, 84, 84), true); UI.Picture(f, l[i].s, new Rect(14, 14, 56, 56)); One(UI.Label(box, l[i].t, 21, new Rect(38 + i * gap, y + 88, gap - 4, 30), TextAlignmentOptions.Top), 12); }
        }
        static IEnumerator Quests()
        {
            var qs = GameData.Quests.Where(q => S.Q(q.id) != null).OrderBy(q => S.Done(q.id)).ThenBy(q => !q.main).ThenBy(Ahead.Suits).ToList(); var pg = Frame("Quests", true, 5); UI.Label(pg, $"{S.quests.Count(q => q.done)} of {GameData.Quests.Length} finished", 26, new Rect(1100, 94, 750, 34), TextAlignmentOptions.TopRight, UI.Dim); RectTransform box = null; if (qs.Count == 0) { box = UI.Panel(pg, Side); UI.Label(box, "People with an ! over their head have something for you to do. A gold one is the story.", 27, new Rect(44, 60, 620, 120), TextAlignmentOptions.TopLeft, UI.Dim); }
            int from = 0; Hint(pg, "Enter  Follow this quest on the map", "A  Follow this quest on the map");
            while (true)
            {
                yield return UI.Choose(qs.Select(q => new Option(q.title, S.Done(q.id) ? "Done" : q == S.Tracked() ? "Following" : S.Ready(q) ? "Ready" : "Level " + Ahead.Suits(q), true, S.Done(q.id) ? "t_save" : S.Ready(q) ? "m_turn" : q.main ? "m_main" : "m_side")).Concat(S.contracts.Count > 0 ? S.contracts.Select(c => new Option(Board.Head(c), Board.Done(c) ? "Collect" : $"{S.Progress(c)}/{c.need}", true, "m_board")).Prepend(new Option("From the notice boards") { header = true }) : new Option[0]).ToList(), List, true, i =>
                {
                    if (i == qs.Count) return; if (box) Object.Destroy(box.parent.gameObject); box = UI.Panel(pg, Side); if (i < qs.Count) { QuestCard(box, qs[i]); return; } var c = S.contracts[i - qs.Count - 1]; Shown(box, SpriteBank.Monster(GameData.Enemies[c.foe].sprite), new Rect(48, 40, 150, 150)); One(UI.Title(box, Board.Head(c), 34, new Rect(228, 62, 440, 56)), 18); UI.Label(box, "Notice board", 25, new Rect(230, 118, 440, 38), TextAlignmentOptions.TopLeft, UI.Dim); UI.Divider(box, 36, 216, 638); UI.Bar(box, new Rect(44, 254, 520, 16), (float)S.Progress(c) / c.need, new Color(.88f, .62f, .24f)); UI.Label(box, $"{S.Progress(c)}/{c.need}", 27, new Rect(574, 242, 94, 40), TextAlignmentOptions.TopRight, UI.Gold); Fit(UI.Label(box, Board.Text(c), 27, new Rect(44, 300, 624, 400)), 18);
                }, null, from, pg);
                if (UI.Choice < 0) break; from = UI.Choice; if (from < qs.Count && S.Active(qs[from].id)) { S.follow = qs[from].id; Guide.Errand = null; GameState.Notify(); Sound.Play("quest", .5f); }
            }
            Object.Destroy(pg.gameObject);
        }

        // ---------------------------------------------------------------- beasts
        static IEnumerator Bestiary()
        {
            var es = GameData.Enemies.Values.OrderBy(e => e.boss).ToList(); bool Met(EnemyDef e) => S.Tally("kill_" + e.id) > 0; var pg = Frame("Bestiary", true, 7); UI.Label(pg, $"{es.Count(Met)} of {es.Count} met", 26, new Rect(1100, 90, 750, 34), TextAlignmentOptions.TopRight, UI.Dim); Hint(pg, "Arrows or mouse  Look at another", "Left stick  Look at another"); var left = UI.Panel(pg, List); var c = new Cells { cols = 5 }; var glow = new List<Image>(); var pics = new List<Image>(); RectTransform box = null; int shown = -1;
            for (int i = 0; i < 30; i++) { var r = UI.Node("Cell", left); UI.Put(r, new Rect(38 + i % 5 * 122, 24 + i / 5 * 124, 116, 116)); glow.Add(UI.Block(r, new Rect(-24, -24, 164, 164), Warm, "glow")); var f = UI.Panel(r, new Rect(0, 0, 116, 116), true); pics.Add(UI.Picture(f, null, new Rect(15, 15, 86, 86))); c.cells.Add(r); } yield return null;
            while (pg)
            {
                int got = c.Step(es.Count); if (got < 0) break; int key = c.at + c.top * 1000; if (key != shown)
                {
                    if (shown >= 0) Sound.Play("move", .5f); shown = key; for (int i = 0; i < 30; i++) { int k = c.top * 5 + i; var o = k < es.Count ? es[k] : null; c.cells[i].gameObject.SetActive(o != null); if (o == null) continue; glow[i].enabled = k == c.at; pics[i].sprite = SpriteBank.Monster(o.sprite); pics[i].enabled = pics[i].sprite; pics[i].color = Met(o) ? o.tint == default ? Color.white : o.tint : new Color(.12f, .08f, .06f, .55f); }
                    if (box) Object.Destroy(box.parent.gameObject); box = UI.Panel(pg, Side); var e = es[c.at]; bool met = Met(e); UI.Block(box, new Rect(150, 6, 410, 320), new Color(1, .8f, .45f, .5f), "glow"); UI.Block(box, new Rect(220, 262, 270, 40), new Color(.25f, .15f, .08f, .45f), "glow"); var pic = UI.Picture(box, SpriteBank.Monster(e.sprite), new Rect(180, 28, 350, 258)); pic.color = met ? e.tint == default ? Color.white : e.tint : new Color(0, 0, 0, .8f); One(UI.Title(box, met ? e.name : "Not met yet", 36, new Rect(40, 302, 630, 54), TextAlignmentOptions.Top), 22); UI.Divider(box, 36, 360, 638);
                    if (!met) { UI.Label(box, "Beat one to learn about it.", 27, new Rect(44, 392, 624, 40), TextAlignmentOptions.Top, UI.Dim); yield return null; continue; } UI.Label(box, "Weak to", 24, new Rect(44, 384, 130, 36), TextAlignmentOptions.TopLeft, UI.Dim); for (int i = 0; i < e.weak.Length; i++) { UI.Picture(box, UI.Icon("e_" + e.weak[i]), new Rect(160 + i * 170, 378, 46, 46)); One(UI.Label(box, Blow(e.weak[i]), 26, new Rect(212 + i * 170, 383, 116, 38)), 16); }
                    Facts(box, 40, 438, new List<(string, string, string)> { ("potion", Rules.Health(e).ToString(), "Health"), ("armor2", e.shield.ToString(), "Guard"), ("sword1", S.Tally("kill_" + e.id).ToString(), "Beaten") }); if (e.drop != null) { var f = UI.Panel(box, new Rect(44, 524, 84, 84), true); UI.Picture(f, UI.Icon(e.drop), new Rect(14, 14, 56, 56)); UI.Label(box, "Sometimes carries", 22, new Rect(146, 530, 480, 32), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(box, GameData.Items[e.drop].name, 28, new Rect(146, 560, 480, 42)); } if (e.place != null) { UI.Picture(box, UI.Icon("t_map"), new Rect(48, 620, 40, 40)); UI.Label(box, e.place, 26, new Rect(104, 622, 560, 40)); }
                    string tip = FieldEnemy.Advice(e); if (tip != null) { UI.Picture(box, UI.Icon("t_skills"), new Rect(48, 678, 40, 40)); One(UI.Label(box, FieldEnemy.Kinds.ContainsKey(e.special ?? "") && !e.boss ? "Watch for: " + e.special : "Watch for", 22, new Rect(104, 670, 566, 30), TextAlignmentOptions.TopLeft, UI.Dim), 16); UI.Label(box, tip, 22, new Rect(104, 698, 566, 60)); }
                }
                yield return null;
            }
            Sound.Play("cancel", .7f); if (pg) Object.Destroy(pg.gameObject);
        }

        // ---------------------------------------------------------------- what to do next
        /// Opens on the story, with everything that would help beside it. True when the menu should close and the arrows take over.
        static bool sent; static int open = -1;
        static IEnumerator WhatNext()
        {
            sent = false; open = -1; var story = Ahead.Next(); var help = Ahead.Stronger(); var q = Ahead.Story; var pg = Frame("What next", true, 0); Hint(pg, "Enter  Do this now", "A  Do this now"); var left = UI.Panel(pg, List); var right = UI.Panel(pg, Side); var c = new Cells(); var wash = new List<Image>();
            One(UI.Title(left, Tale.Now == 6 ? "The story" : $"{Tale.Now}  {Tale.Here.name}", 34, new Rect(40, 20, 350, 54)), 22); Tale.Row(left, 400, 28, 32); var r = UI.Node("Story", left); UI.Put(r, new Rect(26, 78, 628, 238)); r.gameObject.AddComponent<Sheet>(); wash.Add(UI.Block(r, new Rect(0, 0, 628, 238), Wash, "bar", 12)); c.cells.Add(r); var fr = UI.Panel(r, new Rect(20, 20, 132, 140), true); UI.Picture(fr, story.face ? story.face : UI.Icon(story.icon), new Rect(12, 12, 108, 116)); One(UI.Title(r, story.title, 33, new Rect(176, 16, 436, 50)), 20); Fit(UI.Label(r, story.text, 27, new Rect(176, 68, 436, 92)), 18);
            if (q != null) { int n = Ahead.Suits(q), me = Ahead.Level; UI.Label(r, n <= me + 1 ? "<color=#9FE8A0>You are ready for this</color>" : $"<color=#F0B06A>Suits level {n}. You are level {me}</color>", 26, new Rect(24, 170, 590, 38)); UI.Bar(r, new Rect(24, 210, 580, 14), Mathf.Min(1, (float)me / n), n <= me + 1 ? new Color(.42f, .72f, .36f) : new Color(.9f, .6f, .24f)); }
            UI.Divider(left, 36, 330, 608); UI.Label(left, "Fighting and finished quests give everyone XP. Each level brings a talent point.", 23, new Rect(42, 354, 600, 64), TextAlignmentOptions.TopLeft, UI.Dim); for (int i = 0; i < S.party.Count; i++) { var m = S.party[i]; float y = 426 + i * 90; UI.Portrait(left, SpriteBank.Face(m.Def.sprite), new Rect(42, y, 74, 78)); UI.Label(left, $"{m.Def.name}, level {m.level}", 27, new Rect(134, y + 4, 320, 40)); UI.Bar(left, new Rect(136, y + 48, 500, 14), (float)m.xp / m.NextXp, new Color(.66f, .5f, .86f)); UI.Label(left, $"{m.NextXp - m.xp} XP to level {m.level + 1}", 22, new Rect(380, y + 10, 256, 32), TextAlignmentOptions.TopRight, UI.Dim); }
            UI.Title(right, "Ways to get stronger", 34, new Rect(40, 20, 620, 54)); for (int i = 0; i < help.Count; i++) { var h = help[i]; var b = UI.Node("Way", right); UI.Put(b, new Rect(26, 78 + i * 99, 658, 95)); b.gameObject.AddComponent<Sheet>(); wash.Add(UI.Block(b, new Rect(0, 0, 658, 95), Wash, "bar", 12)); c.cells.Add(b); var f = UI.Panel(b, new Rect(14, 8, 78, 78), true); UI.Picture(f, h.face ? h.face : UI.Icon(h.icon), new Rect(11, 11, 56, 56)); One(UI.Title(b, h.title, 27, new Rect(110, 10, 536, 42)), 17); One(UI.Label(b, h.text, 23, new Rect(110, 50, 540, 36)), 18); }
            int shown = -1; yield return null; while (pg)
            {
                int got = c.Step(help.Count + 1); if (got < 0) { Sound.Play("cancel", .7f); break; } if (c.at != shown) { if (shown >= 0) Sound.Play("move", .5f); shown = c.at; for (int i = 0; i < wash.Count; i++) wash[i].enabled = i == shown; }
                if (got == 1) { var s = c.at == 0 ? story : help[c.at - 1]; if (s.menu >= 0) { open = s.menu; Sound.Play("page", .5f); break; } if (s.go != null) { sent = true; Sound.Play("quest", .6f); s.go(); break; } Sound.Play("cancel", .4f); } yield return null;
            }
            if (pg) Object.Destroy(pg.gameObject);
        }
    }
}
