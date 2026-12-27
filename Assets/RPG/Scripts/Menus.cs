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
        static GameState S => Game.I.State; static readonly Rect Nav = new Rect(70, 150, 350, 640), List = new Rect(440, 150, 680, 790), Side = new Rect(1140, 150, 710, 790), Wide = new Rect(440, 150, 1410, 790);
        static readonly (string name, string icon)[] Tabs = { ("Items", "t_items"), ("Equipment", "t_equip"), ("Skills", "t_skills"), ("Talents", "t/Ac_Medal01"), ("Quests", "t_quests"), ("Journal", "book"), ("Bestiary", "t_beasts"), ("Controls", "t_map"), ("Settings", "t_settings"), ("Save", "t_save"), ("Quit to title", "t_title") };

        // ---------------------------------------------------------------- frame shared by every page
        static RectTransform Frame(string title, bool nav = true, int tab = -1, bool two = true)
        {
            var pg = UI.Page("Menu page"); UI.Backdrop(pg); UI.Title(pg, title, 54, new Rect(74, 54, 900, 76)); UI.Shadow(pg.GetComponentsInChildren<TMP_Text>().Last()); UI.Open(pg, nav ? new Rect(440, 146, 1410, 800) : new Rect(255, 146, 1410, 800), two ? 1130 : 0); if (!nav) return pg;
            var h = UI.Label(pg, $"{Game.I.PlaceName}     {(Game.I.Zone && Game.I.Zone.outdoors ? DayNight.Clock : "Indoors")}", 26, new Rect(1100, 54, 750, 40), TextAlignmentOptions.TopRight, new Color(1, 1, 1, .85f)); UI.Shadow(h); var f = UI.Glass(pg, new Rect(70, 816, 340, 130)); UI.Picture(f, UI.Icon("gold"), new Rect(26, 22, 40, 40)); UI.Label(f, S.gold.ToString(), 32, new Rect(78, 20, 240, 44), TextAlignmentOptions.TopLeft, UI.Gold); UI.Label(f, $"Played {(int)(S.playTime / 3600)} h {(int)(S.playTime / 60) % 60:00} min", 24, new Rect(30, 74, 300, 36), TextAlignmentOptions.TopLeft, UI.Dim);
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
        }

        // ---------------------------------------------------------------- main
        public static IEnumerator Main()
        {
            int at = 0; Sound.Play("open", .7f);
            while (true)
            {
                var pg = Frame("Party", true, -1, false); DrawParty(pg); var o = Tabs.Select(t => new Option(t.name, t.name == "Talents" && S.party.Any(m => m.Points > 0) ? S.party.Sum(m => m.Points).ToString() : null, true, t.icon)).ToArray(); o[9].on = !Game.I.Fighting; yield return UI.Choose(o, Nav, true, null, null, at, pg); int pick = UI.Choice; if (pg) Object.Destroy(pg.gameObject); if (pick < 0) { Sound.Play("page", .5f); yield break; } at = pick; Sound.Play("page", .5f);
                switch (pick)
                {
                    case 0: yield return Items(); break; case 1: yield return Equipment(); break; case 2: yield return Skills(); break; case 3: yield return Talents(); break; case 4: yield return Quests(); break; case 5: yield return Journal(); break; case 6: yield return Bestiary(); break; case 7: yield return Controls(); break; case 8: yield return SettingsPage(true); break;
                    case 9: Game.I.Save(); Sound.Play("quest", .7f); UI.Toast("Game saved", "t_save"); break;
                    case 10: var q = UI.Page("Quit"); UI.Backdrop(q); yield return UI.Choose(new[] { new Option("Keep playing"), new Option("Save and quit", null, !Game.I.Fighting), new Option("Quit without saving") }, new Rect(660, 400, 600, 270), true, null, "Leave the game?", 0, q); int c = UI.Choice; Object.Destroy(q.gameObject); if (c == 1) Game.I.Save(); if (c >= 1) { Game.I.ToTitle(); yield break; } break;
                }
            }
        }
        static void DrawParty(Transform pg)
        {
            int k = 0; foreach (var m in S.party)
            {
                var b = UI.Panel(pg, new Rect(462, 158 + 194 * k, 1366, 190)); if (k++ > 0) UI.Divider(b, 40, -8, 1286); UI.Portrait(b, SpriteBank.Face(m.Def.sprite), new Rect(22, 18, 146, 154)); bool lead = m.id == S.leader; UI.Title(b, m.Def.name, 36, new Rect(196, 22, 400, 50)); UI.Label(b, m.Def.role + (lead ? "   <color=#FFD680>Leading</color>" : ""), 25, new Rect(198, 72, 400, 36), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(b, $"Level {m.level}", 27, new Rect(198, 108, 200, 38)); UI.Bar(b, new Rect(198, 150, 270, 12), (float)m.xp / m.NextXp, new Color(.8f, .65f, 1)); UI.Label(b, $"{m.NextXp - m.xp} XP to go", 21, new Rect(300, 114, 170, 32), TextAlignmentOptions.TopRight, UI.Dim);
                UI.Label(b, "HP", 26, new Rect(520, 34, 60, 36), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(b, $"{m.hp} / {m.MaxHp}", 26, new Rect(620, 34, 260, 36), TextAlignmentOptions.TopRight); UI.Bar(b, new Rect(520, 70, 360, 20), (float)m.hp / m.MaxHp, new Color(.42f, .82f, .42f)); UI.Label(b, "SP", 26, new Rect(520, 102, 60, 36), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(b, $"{m.sp} / {m.MaxSp}", 26, new Rect(620, 102, 260, 36), TextAlignmentOptions.TopRight); UI.Bar(b, new Rect(520, 138, 360, 20), (float)m.sp / m.MaxSp, new Color(.4f, .62f, .97f));
                var st = new[] { ("Attack", m.Atk), ("Magic", m.Mag), ("Defence", m.Defense), ("Speed", m.Spd) }; for (int i = 0; i < 4; i++) { UI.Label(b, st[i].Item1, 25, new Rect(915, 28 + i * 35, 140, 34), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(b, st[i].Item2.ToString(), 26, new Rect(985, 27 + i * 35, 95, 34), TextAlignmentOptions.TopRight); }
                var gear = new[] { m.weapon, m.armor, m.charm }; for (int i = 0; i < 3; i++) { var f = UI.Panel(b, new Rect(1118 + i * 76, 58, 72, 72), true); UI.Picture(f, UI.Icon(gear[i]), new Rect(13, 13, 46, 46)); }
            }
        }
        static IEnumerator PickMember(string title, System.Func<Member, bool> ok)
        { var pg = UI.Page("Who"); UI.Backdrop(pg, .4f); yield return UI.Choose(S.party.Select(m => new Option(m.Def.name, $"HP {m.hp}/{m.MaxHp}   SP {m.sp}/{m.MaxSp}", ok(m))).ToList(), new Rect(610, 360, 700, 330), true, null, title, 0, pg); if (pg) Object.Destroy(pg.gameObject); }

        // ---------------------------------------------------------------- pages
        static IEnumerator Items()
        {
            int at = 0; while (true)
            {
                var pg = Frame("Items", true, 0); var info = new Info(pg, Side); var row = new List<ItemDef>(); var o = new List<Option>(); info.Show(null, "", "", "");
                foreach (var (kind, name) in new[] { (ItemKind.Consumable, "To use"), (ItemKind.Weapon, "Weapons"), (ItemKind.Armor, "Armour"), (ItemKind.Charm, "Charms"), (ItemKind.Key, "Quest items") })
                {
                    var some = S.items.Select(i => GameData.Items[i.id]).Where(d => d.kind == kind).OrderBy(d => d.name).ToList(); if (some.Count == 0) continue; row.Add(null); o.Add(new Option(name) { header = true }); foreach (var d in some) { row.Add(d); o.Add(new Option(d.name, "x" + S.Count(d.id), true, d.id)); }
                }
                yield return UI.Choose(o, List, true, i => { var d = row[i]; if (d == null) return; bool gear = d.kind == ItemKind.Weapon || d.kind == ItemKind.Armor || d.kind == ItemKind.Charm; info.Show(d.id, d.name, d.kind == ItemKind.Key ? "Quest item" : d.kind == ItemKind.Armor ? "Armour" : d.kind.ToString(), $"{d.desc}\n\n{Stats(d)}" + (d.price > 0 ? $"\n\n<color=#8FA3C8>Sells for {SellPrice(d)} gold</color>" : "") + (d.kind == ItemKind.Key ? "" : $"\n\n<color=#FFD680>{UI.K("Enter", "A")}</color>  <color=#A9ACB8>{(gear ? "Equip" : "Use")}</color>")); }, null, at, pg);
                int pick = UI.Choice; if (pg) Object.Destroy(pg.gameObject); if (pick < 0) yield break; at = pick; var it = row[pick]; if (it == null || it.kind == ItemKind.Key) continue;
                if (it.kind == ItemKind.Consumable) { yield return PickMember("Use on whom?", m => GameState.CanUse(it, m)); if (UI.Choice >= 0 && S.Use(it.id, S.party[UI.Choice])) Sound.Play("potion"); }
                else { yield return PickMember("Who puts it on?", m => GameState.CanEquip(m, it)); if (UI.Choice >= 0 && S.Equip(S.party[UI.Choice], it.id)) Sound.Play("equip"); }
            }
        }
        /// Lets a page about one hero change to the next with left and right. The page is then drawn again.
        static int turned; static bool Flip() { if (S.party.Count < 2) return false; int d = UI.Turn; if (d == 0) return false; turned = d; Sound.Play("move", .6f); return true; }
        static Member Next(Member m) => S.party[(S.party.IndexOf(m) + turned + S.party.Count) % S.party.Count];
        static void FlipHint(Transform pg) { if (S.party.Count > 1) UI.Label(pg, UI.K("A and D", "LB and RB") + "  Another hero", 25, new Rect(440, 968, 700, 36), TextAlignmentOptions.TopLeft, UI.Dim); }
        static IEnumerator Equipment()
        {
            while (true)
            {
                yield return PickMember("Equip whom?", m => true); if (UI.Choice < 0) yield break; var who = S.party[UI.Choice]; int at = 0;
                while (true)
                {
                    string N(string g) => string.IsNullOrEmpty(g) ? "None" : GameData.Items[g].name; string Now() => $"HP  {who.MaxHp}\nSP  {who.MaxSp}\nAttack  {who.Atk}\nMagic  {who.Mag}\nDefence  {who.Defense}\nSpeed  {who.Spd}"; var worn = new[] { who.weapon, who.armor, who.charm };
                    var pg = Frame(who.Def.name + "'s equipment", true, 1); FlipHint(pg); var info = new Info(pg, Side); yield return UI.Choose(new[] { new Option("Weapon", N(who.weapon), true, who.weapon ?? "sword1"), new Option("Armour", N(who.armor), true, who.armor ?? "armor1"), new Option("Charm", N(who.charm), true, string.IsNullOrEmpty(who.charm) ? "charm1" : who.charm) }, List, true, i => info.Show(worn[i], N(worn[i]), "Worn now", (string.IsNullOrEmpty(worn[i]) ? "" : GameData.Items[worn[i]].desc + "\n\n") + Now()), null, at, pg, Flip);
                    int slot = UI.Choice; if (pg) Object.Destroy(pg.gameObject); if (slot == -2) { who = Next(who); continue; } if (slot < 0) break; at = slot; var kind = slot == 0 ? ItemKind.Weapon : slot == 1 ? ItemKind.Armor : ItemKind.Charm; var fit = S.items.Select(i => GameData.Items[i.id]).Where(i => i.kind == kind && GameState.CanEquip(who, i)).ToList(); var old = string.IsNullOrEmpty(worn[slot]) ? new ItemDef() : GameData.Items[worn[slot]];
                    string Diff(string n, int a, int b, int cur) => a == b ? $"{n}  {cur}" : $"{n}  {cur}  <color={(b > a ? "#9FE8A0" : "#F08A7A")}>{cur + b - a}</color>";
                    pg = Frame("Choose " + (kind == ItemKind.Armor ? "armour" : kind.ToString().ToLower()), true, 1); info = new Info(pg, Side); if (fit.Count == 0) info.Show(null, "", "", "Buy more from the shops in town."); yield return UI.Choose(fit.Select(i => new Option(i.name, "x" + S.Count(i.id), true, i.id)).ToList(), List, true, i => { var d = fit[i]; info.Show(d.id, d.name, "In your bag", d.desc + "\n\n" + string.Join("\n", Diff("HP", old.hp, d.hp, who.MaxHp), Diff("SP", old.sp, d.sp, who.MaxSp), Diff("Attack", old.atk, d.atk, who.Atk), Diff("Magic", old.mag, d.mag, who.Mag), Diff("Defence", old.def, d.def, who.Defense), Diff("Speed", old.spd, d.spd, who.Spd))); }, null, 0, pg); if (UI.Choice >= 0 && S.Equip(who, fit[UI.Choice].id)) Sound.Play("equip"); if (pg) Object.Destroy(pg.gameObject);
                }
            }
        }
        static IEnumerator Skills()
        {
            yield return PickMember("Whose skills?", m => true); if (UI.Choice < 0) yield break; var who = S.party[UI.Choice]; int at = 0; string[] keys = UI.Pad ? new[] { "LB and X", "LB and Y", "LB and B", "LB and A" } : new[] { "Q", "R", "F", "C" };
            while (true)
            {
                var all = who.Def.skills.Select(s => GameData.Skills[s]).ToList(); var pg = Frame(who.Def.name + "'s skills", true, 2); FlipHint(pg); var info = new Info(pg, Side); yield return UI.Choose(all.Select(s => new Option(s.name, s.level <= who.level ? who.Cost(s) + " SP" : "Level " + s.level, s.level <= who.level, "s_" + s.id)).ToList(), List, true, i => info.Show("s_" + all[i].id, all[i].name, $"Press {keys[i]} in the field", all[i].desc + (all[i].heal || all[i].power == 0 ? "" : $"\n\nElement  {all[i].element}") + $"\nCost  {who.Cost(all[i])} SP\nCooldown  {who.Cooldown(all[i]):0.#} seconds" + (all[i].level > who.level ? $"\n\n<color=#F0B06A>Learned at level {all[i].level}</color>" : all[i].heal ? "\n\n<color=#8FA3C8>Can also be used from this menu.</color>" : "")), null, at, pg, Flip);
                Object.Destroy(pg.gameObject); if (UI.Choice == -2) { who = Next(who); at = 0; continue; } if (UI.Choice < 0) break; at = UI.Choice; var sk = all[at]; if (!sk.heal || who.sp < who.Cost(sk) || who.hp <= 0) { if (sk.heal) { Sound.Play("cancel", .5f); UI.Toast(who.hp <= 0 ? who.Def.name + " needs help first" : "Not enough SP"); } continue; } int pow = who.Healing(sk); if (sk.target == Target.AllAllies) { who.sp -= who.Cost(sk); foreach (var m in S.party.Where(m => m.hp > 0)) { m.hp += pow; m.Clamp(); } Sound.Play("heal"); } else { yield return PickMember("Heal whom?", m => m.hp > 0 && m.hp < m.MaxHp); if (UI.Choice >= 0) { who.sp -= who.Cost(sk); var m = S.party[UI.Choice]; m.hp += pow; m.Clamp(); Sound.Play("heal"); } } GameState.Notify();
            }
        }
        static IEnumerator Quests()
        {
            var qs = GameData.Quests.Where(q => S.Q(q.id) != null).OrderBy(q => S.Done(q.id)).ThenBy(q => !q.main).ToList(); var pg = Frame("Quests", true, 4); UI.Label(pg, $"{S.quests.Count(q => q.done)} of {GameData.Quests.Length} finished", 26, new Rect(1100, 90, 750, 34), TextAlignmentOptions.TopRight, UI.Dim); var info = new Info(pg, Side); if (qs.Count == 0) info.Show("t_quests", "No quests yet", "", "People with an ! over their head have something for you to do.");
            int from = 0; UI.Label(pg, UI.K("Enter", "A") + "  Follow this quest on the map", 25, new Rect(440, 968, 700, 36), TextAlignmentOptions.TopLeft, UI.Dim);
            while (true)
            {
                yield return UI.Choose(qs.Select(q => new Option(q.title, S.Done(q.id) ? "Done" : q == S.Tracked() ? "Following" : S.Ready(q) ? "Ready" : q.main ? "Story" : "", true, S.Done(q.id) ? "t_save" : "t_quests")).Concat(S.contracts.Count > 0 ? S.contracts.Select(c => new Option(Board.Head(c), Board.Done(c) ? "Collect" : $"{S.Progress(c)}/{c.need}", true, "t_beasts")).Prepend(new Option("From the notice boards") { header = true }) : new Option[0]).ToList(), List, true, i => { if (i >= qs.Count) { if (i > qs.Count) { var c = S.contracts[i - qs.Count - 1]; info.Show("t_beasts", Board.Head(c), "Notice board", Board.Text(c)); } return; } var q = qs[i]; info.Show("t_quests", q.title, (q.main ? "Main story" : "Side quest") + ", from " + GameData.Npcs[q.giver].name, q.summary + "\n\n" + (S.Done(q.id) ? "<color=#9FE8A0>Complete</color>" : string.Join("\n", q.goals.Select((o, g) => $"{o.text}   <color=#FFD680>{S.Progress(q, g)}/{o.count}</color>")) + (S.Ready(q) ? $"\n\n<color=#9FE8A0>Return to {GameData.Npcs[q.turnIn].name}</color>" : "") + $"\n\n<color=#8FA3C8>Reward  {q.gold} gold, {q.xp} XP{(q.items.Length > 0 ? ", " + string.Join(", ", q.items.GroupBy(x => x).Select(x => GameData.Items[x.Key].name + (x.Count() > 1 ? " x" + x.Count() : ""))) : "")}</color>")); }, null, from, pg);
                if (UI.Choice < 0) break; from = UI.Choice; if (from < qs.Count && S.Active(qs[from].id)) { S.follow = qs[from].id; GameState.Notify(); Sound.Play("quest", .5f); }
            }
            Object.Destroy(pg.gameObject);
        }
        /// Everything that is not a quest: what has been found, caught and won.
        static readonly string[] Wilds = { "the Whisperwood, near the gate", "the middle of the Whisperwood", "the deep Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere" };
        static IEnumerator Journal()
        {
            string Dots(string a, string b) => $"{a}   <color=#FFD680>{b}</color>"; int shrines = Atlas.I.spots.Count(o => o.kind == "shrine"), caught = GameData.Fish.Count(f => S.Tally("fish_" + f.id) > 0); string Land(string s) => s == "game" ? "Port Halewick" : Atlas.Name(s); var lands = Atlas.I.sheets.Where(a => a.scene != "World").Select(a => a.scene).ToList();
            string Places(string kind) => string.Join("\n", lands.Select(s => (s, n: S.flags.Count(f => f.StartsWith($"seen_{s}_{kind}")))).Where(x => x.n > 0).Select(x => Dots(Land(x.s), x.n.ToString())).DefaultIfEmpty("None found yet.")); string Best(string k, string unit) => S.Tally(k) > 0 ? S.Tally(k) + unit : "-";
            var rows = new (string icon, string name, string count, string text)[] {
                ("m_fish", "Fish", $"{caught}/{GameData.Fish.Length}", string.Join("\n", GameData.Fish.Select(f => S.Tally("fish_" + f.id) > 0 ? $"{f.name}   <color=#FFD680>{S.Tally("cm_" + f.id)} cm</color>" : $"<color=#8A8078>Not caught yet: {string.Join(", ", f.zones.Select(Land))}{(f.night ? ", after dark" : "")}</color>"))),
                ("m_shrine", "Wayside shrines", $"{S.Tally("shrines")}/{shrines}", "Each saint gives a blessing. Visit them all to walk the pilgrims' road.\n\n" + string.Join("\n", lands.Select(s => (s, all: Atlas.I.spots.Count(o => o.kind == "shrine" && o.scene == s), n: Atlas.I.spots.Count(o => o.kind == "shrine" && o.scene == s && S.Flag("prayed_" + o.id)))).Where(x => x.all > 0).Select(x => Dots(Land(x.s), $"{x.n}/{x.all}")))),
                ("m_camp", "Camps cleared", S.Tally("camps").ToString(), "Beat everyone round the fire and the strongbox is yours. They come back in a day or two.\n\nFound so far\n" + Places("camp")), ("m_nest", "Nests broken", S.Tally("nests").ToString(), "The mother does not move, and she calls her young.\n\nFound so far\n" + Places("nest")),
                ("m_trial", "Stone trials", S.Tally("trials").ToString(), "Three waves inside the ring. Finish within a minute for a better prize.\n\nFound so far\n" + Places("trial")), ("m_rescue", "Travellers helped", S.Tally("rescues").ToString(), "They keep their cart open for half a day afterwards."), ("t_beasts", "Named beasts", $"{GameData.Legends.Where((l, i) => S.Tally("legendwon_" + i) > 0).Count()}/{GameData.Legends.Length}", "They are old, large and seldom seen. When the birds go quiet, look about you.\n\n" + string.Join("\n", GameData.Legends.Select((l, i) => S.Tally("legendwon_" + i) > 0 ? l.name : $"<color=#8A8078>Not met yet: {Wilds[i]}</color>"))), ("m_board", "Notices paid", S.Tally("contracts").ToString(), "Notice boards stand near the inns. The work on them changes every day."),
                ("oldmap", "Torn maps dug", $"{S.Tally("dug")}/{Atlas.I.spots.Count(o => o.kind == "cache")}", string.IsNullOrEmpty(S.hunt) ? "Strong creatures sometimes carry one." : "A cross is marked in " + Land(Atlas.I.spots.FirstOrDefault(o => o.id == S.hunt)?.scene ?? "game") + "."), ("m_fire", "Meals cooked", S.Tally("cooked").ToString(), "Any open fire will do. A good meal helps for some minutes.\n\n" + string.Join("\n", GameData.Recipes.Select(r => Dots(GameData.Items[r.id].name, GameData.Boon(GameData.Items[r.id].boon).name)))),
                ("m_range", "Archery", Best("archery", "/50"), "Five arrows at the butts, in most towns.\n\n" + Dots("Best score", Best("archery", ""))), ("m_dice", "Three Lanterns", S.Tally("dicewon").ToString(), "The dice game in the taverns.\n\n" + Dots("Won", S.Tally("dicewon").ToString()) + "\n" + Dots("Lost", S.Tally("dicelost").ToString())), ("t_save", "Street games", (S.Tally("seek") + S.Tally("purses")).ToString(), Dots("Hide and seek won", S.Tally("seek").ToString()) + "\n" + Dots("Best time left", Best("seektime", " s")) + "\n" + Dots("Pickpockets caught", S.Tally("purses").ToString()) + "\n\nChildren play near the notice boards by day."), ("w_berry", "Things gathered", S.Tally("foraged").ToString(), "Berries, nuts, shells and stones grow back within a day.") };
            var pg = Frame("Journal", true, 5); var info = new Info(pg, Side); int at = 0; while (true) { yield return UI.Choose(rows.Select(r => new Option(r.name, r.count, true, r.icon)).ToList(), List, true, i => info.Show(rows[i].icon, rows[i].name, rows[i].count, rows[i].text), null, at, pg); if (UI.Choice < 0) break; at = UI.Choice; } Object.Destroy(pg.gameObject);
        }
        static IEnumerator Bestiary()
        {
            var es = GameData.Enemies.Values.ToList(); var pg = Frame("Bestiary", true, 6); UI.Label(pg, $"{es.Count(e => S.Tally("kill_" + e.id) > 0)} of {es.Count} met", 26, new Rect(1100, 90, 750, 34), TextAlignmentOptions.TopRight, UI.Dim); var box = UI.Panel(pg, Side); var pic = UI.Picture(box, null, new Rect(130, 40, 450, 330)); var name = UI.Title(box, "", 36, new Rect(40, 392, 630, 52), TextAlignmentOptions.Center); UI.Divider(box, 40, 446, 630); var text = UI.Label(box, "", 27, new Rect(50, 480, 610, 280)); var w = Enumerable.Range(0, 5).Select(i => UI.Picture(box, null, new Rect(200 + i * 50, 476, 42, 42))).ToArray();
            while (true)
            {
                yield return UI.Choose(es.Select(e => { int k = S.Tally("kill_" + e.id); return new Option(k > 0 ? e.name : "Unknown", k > 0 ? k.ToString() : "", true); }).ToList(), List, true, i => { var e = es[i]; bool met = S.Tally("kill_" + e.id) > 0; pic.sprite = SpriteBank.Monster(e.sprite); pic.enabled = pic.sprite; pic.color = met ? e.tint == default ? Color.white : e.tint : new Color(0, 0, 0, .8f); name.text = met ? e.name : "Not met yet"; for (int j = 0; j < 5; j++) { w[j].enabled = met && j < e.weak.Length; if (w[j].enabled) w[j].sprite = UI.Icon("e_" + e.weak[j]); } text.text = met ? $"Weak to\n\nHealth  {Rules.Health(e)}\nGuard  {e.shield}\nDrops  {(e.drop != null ? GameData.Items[e.drop].name : "Nothing")}{(e.place != null ? "\nFound in  " + e.place : "")}" : "Defeat one to learn about it."; }, null, 0, pg); if (UI.Choice < 0) break;
            }
            Object.Destroy(pg.gameObject);
        }
        static IEnumerator Controls()
        {
            var pg = Frame("Controls", true, 7, false); var b = UI.Panel(pg, Wide); var rows = new[] { ("", "Keyboard and mouse", "Controller"), ("Move", "W A S D", "Left stick"), ("Run", "Shift", "RB"), ("Attack", "Left click or J, hold to combo", "X, hold to combo"), ("Dodge roll", "Space", "B"), ("Skills", "Q   R   F   C", "Hold LB, then X  Y  B  A"), ("Path ability", "V", "Hold LB, press the right stick"), ("Swap hero", "1   2   3   4", "Press the right stick"), ("Healing item", "H", "LB and RB"), ("Talk, open, enter", "E", "A"), ("Show the way to your quest", "G", "Press the left stick"), ("Map", "M", "Back"), ("Menu", "Tab or Esc", "Start") };
            for (int i = 0; i < rows.Length; i++) { float y = 22 + i * 41; UI.Label(b, rows[i].Item1, 27, new Rect(60, y, 400, 42), TextAlignmentOptions.TopLeft, UI.Gold); UI.Label(b, rows[i].Item2, i == 0 ? 24 : 27, new Rect(470, y, 480, 42), TextAlignmentOptions.TopLeft, i == 0 ? UI.Dim : UI.Cream); UI.Label(b, rows[i].Item3, i == 0 ? 24 : 27, new Rect(960, y, 420, 42), TextAlignmentOptions.TopLeft, i == 0 ? UI.Dim : UI.Cream); }
            UI.Divider(b, 50, 560, 1310); UI.Label(b, "Red shapes on the ground show where an attack will land. Roll out of them.\nHits an enemy is weak to chip its guard. At zero it breaks: it is stunned and takes far more damage.\nHitting enemies restores SP. A dodge at the last moment opens a counter.", 28, new Rect(60, 592, 1290, 180)).lineSpacing = 10; yield return null; while (!UI.Cancel && !UI.Confirm) yield return null; Sound.Play("cancel", .7f); if (pg) Object.Destroy(pg.gameObject);
        }
        public static IEnumerator SettingsPage(bool inGame)
        {
            int at = 1; while (true)
            {
                var pg = Frame("Settings", inGame, inGame ? 8 : -1, false); var box = inGame ? Wide : new Rect(255, 150, 1410, 790); var o = new List<Option>(); var help = new List<string>();
                foreach (var (title, rows) in Settings.Pages) { o.Add(new Option(title) { header = true }); help.Add(""); foreach (var e in rows) { var x = e; o.Add(new Option(x.name, x.Text) { adjust = d => { int span = x.max - x.min + 1; x.Value = x.max > 4 ? x.Value + d : x.min + (x.Value - x.min + d + span) % span; return x.Text; } }); help.Add(x.help); } }
                o.Add(new Option("Restore defaults")); help.Add("Puts every setting back to how it started."); var b = UI.Panel(pg, box); var tip = UI.Label(b, "", 27, new Rect(900, 70, 450, 300)); tip.lineSpacing = 8; UI.Title(b, "About this setting", 26, new Rect(900, 28, 460, 40)); UI.Label(b, "Left and right change a value.", 23, new Rect(900, 720, 460, 36), TextAlignmentOptions.TopLeft, UI.Dim);
                yield return UI.Choose(o, new Rect(box.x + 10, box.y + 6, 850, 780), true, i => { if (i < help.Count) tip.text = help[i]; }, null, at, pg, null, true); int c = UI.Choice; if (pg) Object.Destroy(pg.gameObject); PlayerPrefs.Save(); if (c < 0) yield break; at = c; Settings.Reset(); UI.Toast("Settings restored");
            }
        }

        // ---------------------------------------------------------------- shops
        public static int SellPrice(ItemDef i) => i.price / 2;
        public static IEnumerator Shop(NpcDef n)
        {
            int mode = 0; while (true)
            {
                var pick = UI.Page("Shop"); yield return UI.Choose(new[] { new Option("Buy", null, true, "gold"), new Option("Sell", null, true, "t_items"), new Option("Leave", null, true, "t_title") }, new Rect(1290, 480, 380, 196), true, null, null, mode, pick); mode = UI.Choice; if (pick) Object.Destroy(pick.gameObject); if (mode != 0 && mode != 1) yield break; int at = 0;
                while (true)
                {
                    var stock = mode == 0 ? n.shop.Select(i => GameData.Items[i]).ToList() : S.items.Select(i => GameData.Items[i.id]).Where(i => i.kind != ItemKind.Key && i.price > 0).ToList(); var pg = UI.Page("Shop page"); UI.Backdrop(pg); UI.Title(pg, n.name, 52, new Rect(174, 54, 1100, 76)); UI.Shadow(pg.GetComponentsInChildren<TMP_Text>().Last()); UI.Open(pg, new Rect(170, 146, 1580, 800), 1040); UI.Picture(pg, UI.Icon("gold"), new Rect(1500, 70, 44, 44)); UI.Label(pg, S.gold.ToString(), 36, new Rect(1556, 68, 220, 50), TextAlignmentOptions.TopLeft, UI.Gold); var info = new Info(pg, new Rect(1050, 150, 700, 790));
                    yield return UI.Choose(stock.Select(i => new Option(i.name, (mode == 0 ? i.price : SellPrice(i)).ToString(), mode == 1 || S.gold >= i.price, i.id)).ToList(), new Rect(170, 150, 860, 790), true, i =>
                    {
                        var d = stock[i]; string cmp = ""; if (d.kind == ItemKind.Weapon || d.kind == ItemKind.Armor) foreach (var m in S.party.Where(m => GameState.CanEquip(m, d))) { var id = d.kind == ItemKind.Weapon ? m.weapon : m.armor; var w = string.IsNullOrEmpty(id) ? new ItemDef() : GameData.Items[id]; int v = d.atk + d.mag + d.def - w.atk - w.mag - w.def; cmp += $"\n{m.Def.name}  {(id == d.id ? "<color=#8FA3C8>wearing it</color>" : v > 0 ? $"<color=#9FE8A0>better by {v}</color>" : v < 0 ? $"<color=#F08A7A>worse by {-v}</color>" : "same")}"; }
                        info.Show(d.id, d.name, $"You own {S.Count(d.id)}", $"{d.desc}\n\n{Stats(d)}\n{cmp}");
                    }, null, at, pg);
                    int c = UI.Choice; if (pg) Object.Destroy(pg.gameObject); if (c < 0) break; at = c; var it = stock[at]; if (mode == 0) { if (S.gold >= it.price) { S.gold -= it.price; S.Add(it.id); Sound.Play("buy"); UI.Toast("Bought " + it.name, it.id); } } else if (S.Remove(it.id)) { S.gold += SellPrice(it); Sound.Play("coin"); UI.Toast("Sold " + it.name, it.id); }
                }
            }
        }
    }
}
