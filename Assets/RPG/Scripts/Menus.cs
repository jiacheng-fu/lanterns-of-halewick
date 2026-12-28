using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace RPG
{
    /// Pause menu, settings, shops and everything reached from them.
    public static partial class Menus
    {
        static GameState S => Game.I.State; static readonly Rect Nav = new Rect(70, 150, 350, 662), List = new Rect(440, 150, 680, 790), Side = new Rect(1140, 150, 710, 790), Wide = new Rect(440, 150, 1410, 790);
        static readonly (string name, string icon)[] Tabs = { ("What next", "m_goal"), ("Items", "t_items"), ("Equipment", "t_equip"), ("Skills", "t_skills"), ("Talents", "t/Ac_Medal01"), ("Quests", "t_quests"), ("Journal", "book"), ("Bestiary", "t_beasts"), ("How to play", "t_map"), ("Settings", "t_settings"), ("Save", "t_save"), ("Quit to title", "t_title") };

        // ---------------------------------------------------------------- frame shared by every page
        static RectTransform Frame(string title, bool nav = true, int tab = -1, bool two = true)
        {
            var pg = UI.Page("Menu page"); UI.Backdrop(pg); UI.Title(pg, title, 54, new Rect(74, 54, 900, 76)); UI.Shadow(pg.GetComponentsInChildren<TMP_Text>().Last()); UI.Open(pg, nav ? new Rect(440, 146, 1410, 800) : new Rect(255, 146, 1410, 800), two ? 1130 : 0); if (!nav) return pg;
            var h = UI.Label(pg, $"{Game.I.PlaceName}     {(Game.I.Zone && Game.I.Zone.outdoors ? DayNight.Clock : "Indoors")}", 26, new Rect(1100, 54, 750, 40), TextAlignmentOptions.TopRight, new Color(1, 1, 1, .85f)); UI.Shadow(h); var f = UI.Glass(pg, new Rect(70, 832, 340, 122)); UI.Picture(f, UI.Icon("gold"), new Rect(26, 22, 40, 40)); UI.Label(f, S.gold.ToString(), 32, new Rect(78, 20, 240, 44), TextAlignmentOptions.TopLeft, UI.Gold); UI.Label(f, $"Played {(int)(S.playTime / 3600)} h {(int)(S.playTime / 60) % 60:00} min", 24, new Rect(30, 74, 300, 36), TextAlignmentOptions.TopLeft, UI.Dim);
            UI.Label(pg, UI.K("Enter  Choose        Esc  Back", "A  Choose        B  Back"), 23, new Rect(74, 968, 900, 36), TextAlignmentOptions.TopLeft, UI.Dim); if (tab >= 0) { var n = UI.Panel(pg, Nav); for (int i = 0; i < Tabs.Length; i++) { if (i == tab) UI.Block(n, new Rect(24, 20 + i * 52, 302, 48), new Color(.72f, .3f, .17f, .92f), "brush"); UI.Picture(n, UI.Icon(Tabs[i].icon), new Rect(58, 25 + i * 52, 38, 38)).color = i == tab ? Color.white : new Color(1, 1, 1, .55f); UI.Label(n, Tabs[i].name, 28, new Rect(104, 26 + i * 52, 230, 40), TextAlignmentOptions.TopLeft, i == tab ? UI.Cream : new Color(.8f, .74f, .67f)); } }
            return pg;
        }
        static string Stats(ItemDef i)
        {
            var p = new List<string>(); void A(string n, int v) { if (v != 0) p.Add($"{n}  <color=#9FE8A0>{(v > 0 ? "+" : "")}{v}</color>"); } if (i.kind != ItemKind.Consumable) { A("HP", i.hp); A("SP", i.sp); } A("Attack", i.atk); A("Magic", i.mag); A("Defence", i.def); A("Speed", i.spd); if (i.onlyFor != null) p.Add($"<color=#8FA3C8>Only for {GameData.Members[i.onlyFor].name}</color>"); return string.Join("\n", p);
        }
        class Info
        {
            public RectTransform box; UnityEngine.UI.Image icon; TMP_Text head, sub, text; public Info(Transform pg, Rect r) { box = UI.Panel(pg, r); var f = UI.Panel(box, new Rect(36, 36, 116, 116), true); icon = UI.Picture(f, null, new Rect(20, 20, 76, 76)); head = UI.Title(box, "", 34, new Rect(176, 44, r.width - 200, 54)); sub = UI.Label(box, "", 25, new Rect(178, 96, r.width - 200, 40), TextAlignmentOptions.TopLeft, UI.Dim); UI.Divider(box, 36, 172, r.width - 72); text = UI.Label(box, "", 28, new Rect(42, 206, r.width - 84, r.height - 230)); text.lineSpacing = 8; text.enableAutoSizing = true; text.fontSizeMin = 19; text.fontSizeMax = 28; }
            public void Show(string ic, string h, string s, string t) { icon.sprite = UI.Icon(ic); icon.enabled = icon.sprite; head.text = h; sub.text = s; text.text = t; }
            RectTransform told; /// The first entry of the journal is a page of its own.
            public void Story(bool on) { if (!told) { if (!on) return; told = UI.Node("Story", box); UI.Put(told, new Rect(0, 0, box.rect.width, box.rect.height)); RPG.Tale.Draw(told); } foreach (Transform c in box) c.gameObject.SetActive(c == told ? on : !on); }
        }

        // ---------------------------------------------------------------- main
        public static IEnumerator Main()
        {
            int at = 0; Sound.Play("open", .7f);
            while (true)
            {
                var pg = Frame("Your party", true, -1, false); DrawParty(pg); var o = Tabs.Select(t => new Option(t.name, t.name == "Talents" && S.party.Any(m => m.Points > 0) ? S.party.Sum(m => m.Points).ToString() : t.name == "Items" && S.news.Count > 0 ? S.news.Count + " new" : t.name == "Equipment" && S.party.Any(m => Best(m, true) > 0) ? "<color=#9FE8A0>+</color>" : null, true, t.icon)).ToArray(); o[10].on = !Game.I.Fighting; yield return UI.Choose(o, Nav, true, null, null, at, pg); int pick = UI.Choice; if (pg) Object.Destroy(pg.gameObject); if (pick < 0) { Sound.Play("page", .5f); yield break; } at = pick; Sound.Play("page", .5f);
                switch (pick)
                {
                    case 0: yield return WhatNext(); if (sent) yield break; if (open == GearTab) yield return Equipment(); else if (open == TalentTab) yield return Talents(); break; case 1: yield return Items(); break; case 2: yield return Equipment(); break; case 3: yield return Skills(); break; case 4: yield return Talents(); break; case 5: yield return Quests(); break; case 6: yield return Journal(); break; case 7: yield return Bestiary(); break; case 8: yield return HowTo(); break; case 9: yield return SettingsPage(true); break;
                    case 10: Game.I.Save(); Sound.Play("quest", .7f); UI.Toast("Game saved", "t_save"); break;
                    case 11: var q = UI.Page("Quit"); UI.Backdrop(q); yield return UI.Choose(new[] { new Option("Keep playing"), new Option("Save and quit", null, !Game.I.Fighting), new Option("Quit without saving") }, new Rect(610, 400, 700, 270), true, null, "Leave the game?\n<size=70%>" + Game.LastSaved + "</size>", 0, q); int c = UI.Choice; Object.Destroy(q.gameObject); if (c == 1) Game.I.Save(); if (c >= 1) { Game.I.ToTitle(); yield break; } break;
                }
            }
        }
        static void DrawParty(Transform pg)
        {
            int k = 0; foreach (var m in S.party)
            {
                var b = UI.Panel(pg, new Rect(462, 158 + 194 * k, 1366, 190)); if (k++ > 0) UI.Divider(b, 40, -8, 1286); UI.Portrait(b, SpriteBank.Face(m.Def.sprite), new Rect(22, 18, 146, 154)); bool lead = m.id == S.leader; UI.Title(b, m.Def.name, 36, new Rect(196, 22, 400, 50)); UI.Label(b, m.Def.role + (lead ? "   <color=#FFD680>Leading</color>" : ""), 25, new Rect(198, 72, 400, 36), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(b, $"Level {m.level}", 27, new Rect(198, 108, 200, 38)); UI.Bar(b, new Rect(198, 150, 270, 12), (float)m.xp / m.NextXp, new Color(.8f, .65f, 1)); UI.Label(b, $"{m.NextXp - m.xp} XP to go", 21, new Rect(300, 114, 170, 32), TextAlignmentOptions.TopRight, UI.Dim);
                UI.Label(b, "HP", 26, new Rect(520, 34, 60, 36), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(b, $"{m.hp} / {m.MaxHp}", 26, new Rect(620, 34, 260, 36), TextAlignmentOptions.TopRight); UI.Bar(b, new Rect(520, 70, 360, 20), (float)m.hp / m.MaxHp, new Color(.42f, .82f, .42f)); UI.Label(b, "SP", 26, new Rect(520, 102, 60, 36), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(b, $"{m.sp} / {m.MaxSp}", 26, new Rect(620, 102, 260, 36), TextAlignmentOptions.TopRight); UI.Bar(b, new Rect(520, 138, 360, 20), (float)m.sp / m.MaxSp, new Color(.4f, .62f, .97f));
                var st = Numbers(m); for (int i = 2; i < 6; i++) { float x = 912 + (i - 2) % 2 * 100, y = 30 + (i - 2) / 2 * 70; UI.Block(b, new Rect(x, y, 94, 62), new Color(.45f, .28f, .14f, .13f), "bar", 12); UI.Picture(b, UI.Icon(StatNames[i].icon), new Rect(x + 6, y + 5, 30, 30)); UI.Label(b, st[i].ToString(), 27, new Rect(x + 34, y + 1, 54, 36), TextAlignmentOptions.TopRight); UI.Label(b, StatNames[i].name, 18, new Rect(x + 2, y + 34, 86, 26), TextAlignmentOptions.TopRight, UI.Dim); } if (m.Points > 0) { UI.Picture(b, UI.Icon("t/Ac_Medal01"), new Rect(1120, 138, 32, 32)); UI.Label(b, m.Points == 1 ? "1 talent point" : m.Points + " talent points", 22, new Rect(1158, 140, 200, 32), TextAlignmentOptions.TopLeft, UI.Gold); }
                var gear = new[] { m.weapon, m.armor, m.charm }; for (int i = 0; i < 3; i++) { var f = UI.Panel(b, new Rect(1118 + i * 76, 58, 72, 72), true); UI.Picture(f, UI.Icon(gear[i]), new Rect(13, 13, 46, 46)); }
            }
            if (S.party.Count < 3) Coming(pg, 158 + 194 * S.party.Count + 26, 3 - S.party.Count);
        }
        /// Room is left while the party is small: what the story wants next, and the best things to do about it.
        static void Coming(Transform pg, float y, int more)
        {
            void Line(Ahead.Step s, float at, bool big) { var b = UI.Panel(pg, new Rect(462, at, 1366, 118)); var f = UI.Panel(b, new Rect(36, 14, 84, 84), true); UI.Picture(f, s.face ? s.face : UI.Icon(s.icon), new Rect(12, 12, 60, 60)); UI.Title(b, s.title, big ? 32 : 28, new Rect(146, 16, 1100, 46)); var l = UI.Label(b, s.text.Replace("\n", ". "), 25, new Rect(148, 60, 1140, 38), TextAlignmentOptions.TopLeft, UI.Dim); l.enableWordWrapping = false; l.enableAutoSizing = true; l.fontSizeMin = 17; l.fontSizeMax = 26; }
            var sheet = UI.Panel(pg, new Rect(462, y - 22, 1366, 60)); UI.Divider(sheet, 40, 0, 1286); UI.Label(sheet, "What comes next", 24, new Rect(42, 18, 600, 36), TextAlignmentOptions.TopLeft, UI.Dim); Line(Ahead.Next(), y + 34, true); int i = 1; foreach (var s in Ahead.Stronger(more)) Line(s, y + 34 + 118 * i++, false);
        }
        static IEnumerator PickMember(string title, System.Func<Member, bool> ok)
        { var pg = UI.Page("Who"); UI.Backdrop(pg, .4f); yield return UI.Choose(S.party.Select(m => new Option(m.Def.name, $"HP {m.hp}/{m.MaxHp}   SP {m.sp}/{m.MaxSp}", ok(m))).ToList(), new Rect(610, 360, 700, 330), true, null, title, 0, pg); if (pg) Object.Destroy(pg.gameObject); }

        // ---------------------------------------------------------------- pages
        /// Lets a page about one hero change to the next with left and right. The page is then drawn again.
        static int turned; static bool Flip() { if (S.party.Count < 2) return false; int d = UI.Turn; if (d == 0) return false; turned = d; Sound.Play("move", .6f); return true; }
        static Member Next(Member m) => S.party[(S.party.IndexOf(m) + turned + S.party.Count) % S.party.Count];
        static void FlipHint(Transform pg) { if (S.party.Count > 1) UI.Label(pg, UI.K("A and D", "LB and RB") + "  Another hero", 25, new Rect(440, 968, 700, 36), TextAlignmentOptions.TopLeft, UI.Dim); }
        /// Everything that is not a quest: what has been found, caught and won.
        static readonly string[] Wilds = new[] { "the Whisperwood, near the gate", "the middle of the Whisperwood", "the deep Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere" }.Concat(Land.All.Select(l => l.Title)).ToArray();
        static IEnumerator Journal()
        {
            string Dots(string a, string b) => $"{a}   <color=#FFD680>{b}</color>"; int shrines = Atlas.I.spots.Count(o => o.kind == "shrine"), caught = GameData.Fish.Count(f => S.Tally("fish_" + f.id) > 0); string Land(string s) => s == "game" ? "Port Halewick" : Atlas.Name(s); var lands = Atlas.I.sheets.Where(a => a.scene != "World").Select(a => a.scene).ToList();
            string Places(string kind) => string.Join("\n", lands.Select(s => (s, n: S.flags.Count(f => f.StartsWith($"seen_{s}_{kind}")))).Where(x => x.n > 0).Select(x => Dots(Land(x.s), x.n.ToString())).DefaultIfEmpty("None found yet.")); string Best(string k, string unit) => S.Tally(k) > 0 ? S.Tally(k) + unit : "-";
            var rows = new (string icon, string name, string count, string text)[] {
                ("m_main", "The story so far", $"{Tale.Now}/6", ""),
                ("t_skills", "Lessons", $"{Lesson.Known.Count()}/{Lesson.All}", "How fighting, weaknesses, talents and the rest of it work.\n\n" + (Lesson.Known.Any() ? $"<color=#FFD680>{UI.K("Enter", "A")}</color>  Read them again" : "They are kept here once you have met them.")),
                ("m_fish", "Fish", $"{caught}/{GameData.Fish.Length}", string.Join("\n", GameData.Fish.Select(f => S.Tally("fish_" + f.id) > 0 ? $"{f.name}   <color=#FFD680>{S.Tally("cm_" + f.id)} cm</color>" : $"<color=#8A8078>Not caught yet: {string.Join(", ", f.zones.Select(Land))}{(f.night ? ", after dark" : "")}</color>"))),
                ("m_shrine", "Wayside shrines", $"{S.Tally("shrines")}/{shrines}", "Each saint gives a blessing. Visit them all to walk the pilgrims' road.\n\n" + string.Join("\n", lands.Select(s => (s, all: Atlas.I.spots.Count(o => o.kind == "shrine" && o.scene == s), n: Atlas.I.spots.Count(o => o.kind == "shrine" && o.scene == s && S.Flag("prayed_" + o.id)))).Where(x => x.all > 0).Select(x => Dots(Land(x.s), $"{x.n}/{x.all}")))),
                ("m_camp", "Camps cleared", S.Tally("camps").ToString(), "Beat everyone round the fire and the strongbox is yours. They come back in a day or two.\n\nFound so far\n" + Places("camp")), ("m_nest", "Nests broken", S.Tally("nests").ToString(), "The mother does not move, and she calls her young.\n\nFound so far\n" + Places("nest")),
                ("m_trial", "Stone trials", S.Tally("trials").ToString(), "Three waves inside the ring. Finish within a minute for a better prize.\n\nFound so far\n" + Places("trial")), ("m_rescue", "Travellers helped", S.Tally("rescues").ToString(), "They keep their cart open for half a day afterwards."), ("t_beasts", "Named beasts", $"{GameData.Legends.Where((l, i) => S.Tally("legendwon_" + i) > 0).Count()}/{GameData.Legends.Length}", "They are old, large and seldom seen. When the birds go quiet, look about you.\n\n" + string.Join("\n", GameData.Legends.Select((l, i) => S.Tally("legendwon_" + i) > 0 ? l.name : $"<color=#8A8078>Not met yet: {Wilds[i]}</color>"))), ("m_board", "Notices paid", S.Tally("contracts").ToString(), "Notice boards stand near the inns. The work on them changes every day."),
                ("m_echo", "Shadows", Echo.Known ? $"{Echo.Beaten}/{Echo.Shapes.Count}" : "-", Echo.Known ? Echo.Page() : "Nothing is known of these yet."), ("oldmap", "Torn maps dug", $"{S.Tally("dug")}/{Atlas.I.spots.Count(o => o.kind == "cache")}", string.IsNullOrEmpty(S.hunt) ? "Strong creatures sometimes carry one." : "A cross is marked in " + Land(Atlas.I.spots.FirstOrDefault(o => o.id == S.hunt)?.scene ?? "game") + "."), ("m_fire", "Meals cooked", S.Tally("cooked").ToString(), "Any open fire will do. A good meal helps for some minutes.\n\n" + string.Join("\n", GameData.Recipes.Where(r => !string.IsNullOrEmpty(GameData.Items[r.id].boon)).Select(r => Dots(GameData.Items[r.id].name, GameData.Boon(GameData.Items[r.id].boon).name)))),
                ("m_range", "Archery", Best("archery", "/50"), "Five arrows at the butts, in most towns.\n\n" + Dots("Best score", Best("archery", ""))), ("m_dice", "Three Lanterns", S.Tally("dicewon").ToString(), "The dice game in the taverns.\n\n" + Dots("Won", S.Tally("dicewon").ToString()) + "\n" + Dots("Lost", S.Tally("dicelost").ToString())), ("t_save", "Street games", (S.Tally("seek") + S.Tally("purses")).ToString(), Dots("Hide and seek won", S.Tally("seek").ToString()) + "\n" + Dots("Best time left", Best("seektime", " s")) + "\n" + Dots("Pickpockets caught", S.Tally("purses").ToString()) + "\n\nChildren play near the notice boards by day."), ("w_berry", "Things gathered", S.Tally("foraged").ToString(), "Berries, nuts, shells and stones grow back within a day."), ("m_pet", "Animal friends", $"{Animal.Kinds.Count(k => S.Tally("pet_" + k) > 0)}/{Animal.Kinds.Length}", "They ask for nothing, except the pig. A dog that has been made a fuss of comes along for a while.\n\n" + string.Join("\n", Animal.Kinds.Select(k => S.Tally("pet_" + k) > 0 ? Dots(char.ToUpper(k[0]) + k.Substring(1), S.Tally("pet_" + k) == 1 ? "once" : S.Tally("pet_" + k) + " times") : "<color=#8A8078>" + char.ToUpper(k[0]) + k.Substring(1) + ": not yet</color>"))), ("t_quests", "What was said", Talk.Said.Count.ToString(), $"<color=#FFD680>{UI.K("Enter", "A")}</color>  Read what people told you since you started playing.") };
            int at = 0; while (true) { var pg = Frame("Journal", true, 6); var info = new Info(pg, Side); yield return UI.Choose(rows.Select(r => new Option(r.name, r.count, true, r.icon)).ToList(), List, true, i => { info.Show(rows[i].icon, rows[i].name, rows[i].count, rows[i].text); info.Story(i == 0); }, null, at, pg); if (pg) Object.Destroy(pg.gameObject); if (UI.Choice < 0) break; at = UI.Choice; if (at == 1 && Lesson.Known.Any()) { Sound.Play("page", .5f); yield return Lessons(); } if (at == rows.Length - 1) yield return Talk.Show(); }
        }
        public static IEnumerator SettingsPage(bool inGame)
        {
            int at = 1; while (true)
            {
                var pg = Frame("Settings", inGame, inGame ? 9 : -1, false); var box = inGame ? Wide : new Rect(255, 150, 1410, 790); var o = new List<Option>(); var help = new List<string>();
                foreach (var (title, rows) in Settings.Pages) { o.Add(new Option(title) { header = true }); help.Add(""); foreach (var e in rows) { var x = e; o.Add(new Option(x.name, x.Text) { adjust = d => { int span = x.max - x.min + 1; x.Value = x.max > 4 ? x.Value + d : x.min + (x.Value - x.min + d + span) % span; return x.Text; } }); help.Add(x.help); } }
                o.Add(new Option("Restore defaults")); help.Add("Puts every setting back to how it started."); var b = UI.Panel(pg, box); var tip = UI.Label(b, "", 27, new Rect(900, 70, 450, 300)); tip.lineSpacing = 8; UI.Title(b, "About this setting", 26, new Rect(900, 28, 460, 40)); UI.Label(b, "Left and right change a value.", 23, new Rect(900, 720, 460, 36), TextAlignmentOptions.TopLeft, UI.Dim);
                yield return UI.Choose(o, new Rect(box.x + 10, box.y + 6, 850, 780), true, i => { if (i < help.Count) tip.text = help[i]; }, null, at, pg, null, true); int c = UI.Choice; if (pg) Object.Destroy(pg.gameObject); PlayerPrefs.Save(); if (c < 0) yield break; at = c; Settings.Reset(); UI.Toast("Settings restored");
            }
        }

        // ---------------------------------------------------------------- shops
        public static int SellPrice(ItemDef i) => i.price / 2;
        public static IEnumerator Shop(NpcDef n)
        {
            int mode = 0; bool forge = Temper.Forges.ContainsKey(n.id); if (forge) Lesson.Want("temper"); while (true)
            {
                var pick = UI.Page("Shop"); var ask = new List<Option> { new Option("Buy", null, true, "gold"), new Option("Sell", null, true, "t_items"), new Option("Leave", null, true, "t_title") }; if (forge) ask.Insert(2, new Option("Make a weapon stronger", null, true, "sword2")); yield return UI.Choose(ask, new Rect(forge ? 1210 : 1290, 480, forge ? 460 : 380, forge ? 256 : 196), true, null, null, mode, pick); mode = UI.Choice; if (pick) Object.Destroy(pick.gameObject); if (forge && mode == 2) { yield return Strengthen(n); continue; } if (mode != 0 && mode != 1) yield break; int at = 0;
                while (true)
                {
                    var stock = mode == 0 ? n.shop.Select(i => GameData.Items[i]).ToList() : S.items.Select(i => GameData.Items[i.id]).Where(i => i.kind != ItemKind.Key && i.price > 0).ToList(); var pg = UI.Page("Shop page"); UI.Backdrop(pg); UI.Title(pg, n.name, 52, new Rect(174, 54, 1100, 76)); UI.Shadow(pg.GetComponentsInChildren<TMP_Text>().Last()); UI.Open(pg, new Rect(170, 146, 1580, 800), 1040); UI.Picture(pg, UI.Icon("gold"), new Rect(1500, 70, 44, 44)); UI.Label(pg, S.gold.ToString(), 36, new Rect(1556, 68, 220, 50), TextAlignmentOptions.TopLeft, UI.Gold); RectTransform card = null; int many = 1, on = 0; float turn = 0; bool junk = false; var trash = Trinkets(); UI.Shadow(UI.Label(pg, mode == 0 ? UI.K("Enter  Buy        Left and Right  How many        Esc  Back", "A  Buy        Stick left and right  How many        B  Back") : UI.K("Enter  Sell        Left and Right  How many        T  Sell trinkets        Esc  Back", "A  Sell        Stick left and right  How many        Y  Sell trinkets        B  Back"), 25, new Rect(174, 966, 1500, 40), TextAlignmentOptions.TopLeft, new Color(1, 1, 1, .8f)));
                    int Most(ItemDef i) => mode == 1 ? S.Count(i.id) : i.price > 0 && SlotOf(i) < 0 ? Mathf.Clamp(S.gold / i.price, 1, 20) : 1; string Act(ItemDef i) => mode == 1 ? many > 1 ? $"Sell {many} for {many * SellPrice(i)}" : "Sell one" : S.gold < i.price ? null : many > 1 ? $"Buy {many} for {many * i.price}" : "Buy one"; void Card(int i) { if (card) Object.Destroy(card.parent.gameObject); card = UI.Panel(pg, new Rect(1050, 150, 700, 790)); string act = Act(stock[i]); ItemCard(card, stock[i], mode == 0 ? stock[i].price : SellPrice(stock[i]), act); if (act != null && Most(stock[i]) > 1) UI.Label(card, $"<  {many} of {Most(stock[i])}  >", 25, new Rect(400, 744, 268, 38), TextAlignmentOptions.TopRight, UI.Dim); }
                    yield return UI.Choose(stock.Select(i => new Option(i.name + (mode == 0 && Ahead.Gain(i) > 3 ? "   <size=80%><color=#9FE8A0>Better</color></size>" : ""), (mode == 0 ? i.price : SellPrice(i)).ToString(), mode == 1 || S.gold >= i.price, i.id)).ToList(), new Rect(170, 150, 860, 790), true, i =>
                    {
                        on = i; many = 1; Card(i);
                    }, null, at, pg, () =>
                    {
                        if (stock.Count == 0) return false; float x = Pads.Axis("Horizontal") + TestTurn; TestTurn = 0; if (Mathf.Abs(x) < .4f) turn = 0; else if ((turn -= Time.unscaledDeltaTime) <= 0) { turn = turn < -.5f || turn == 0 ? .3f : .09f; int n = Mathf.Clamp(many + (x > 0 ? 1 : -1), 1, Most(stock[on])); if (n != many) { many = n; Sound.Play("move", .5f); Card(on); } }
                        return junk = mode == 1 && UI.TakeBack;
                    });
                    int c = UI.Choice; if (junk) { at = 0; if (trash.Count == 0) { UI.Toast("Nothing here that you will not want later"); Sound.Play("cancel", .5f); if (pg) Object.Destroy(pg.gameObject); continue; } int sum = trash.Sum(t => t.n * SellPrice(t.d)), all = trash.Sum(t => t.n); yield return UI.Choose(new[] { new Option("Sell them", sum + " gold"), new Option("Keep them") }, new Rect(560, 380, 800, 220), true, null, $"{all} trinkets that nobody asks for: {string.Join(", ", trash.Take(4).Select(t => t.d.name))}{(trash.Count > 4 ? " and more" : "")}", 0, pg); if (UI.Choice == 0) { foreach (var t in trash) S.Remove(t.d.id, t.n); S.gold += sum; GameState.Notify(); Sound.Play("coin"); UI.Toast($"Sold {all} trinkets for {sum} gold", "gold"); } if (pg) Object.Destroy(pg.gameObject); continue; }
                    if (pg) Object.Destroy(pg.gameObject); if (c < 0) break; at = c; var it = stock[at]; many = Mathf.Clamp(many, 1, Most(it)); string some = many > 1 ? $" x{many}" : ""; if (mode == 0) { if (S.gold >= it.price * many) { S.gold -= it.price * many; S.Add(it.id, many); Sound.Play("buy"); UI.Toast("Bought " + it.name + some, it.id); } } else if (S.Remove(it.id, many)) { S.gold += SellPrice(it) * many; Sound.Play("coin"); UI.Toast("Sold " + it.name + some, it.id); }
                }
            }
        }
    }
}
