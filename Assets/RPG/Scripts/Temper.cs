using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace RPG
{
    /// A smith makes a weapon stronger, a step at a time, for gold and for the things foes leave behind. So the weapon somebody likes stays worth carrying, and trophies are worth keeping.
    /// The steps are kept in the save as tallies, and written into the weapon itself, so every page and every blow knows of them.
    public static class Temper
    {
        /// How far each forge can go.
        public static readonly Dictionary<string, (int top, string word)> Forges = new Dictionary<string, (int, string)>
        {
            { "smith", (2, "Two steps, that's what my fire does. For three you want the smiths in Suncleft or Fenmere.") }, { "dunesmith", (3, "Three steps. For a fourth, ask Dagna, up in Frostpeak.") }, { "fensmith", (3, "Three, if I shout. For a fourth, ask Dagna, up in Frostpeak.") },
            { "smith2", (4, "Four. They say there's a boatbuilder on Hollin Point who can do five.") }, { "hpboat", (5, "Five. After that it's not a weapon any more, it's weather.") }
        };
        static readonly string[][] wants = { new[] { "jelly", "chitin" }, new[] { "chitin", "ear" }, new[] { "bone", "feather" }, new[] { "feather", "ice" }, new[] { "core", "scale" } };
        static readonly Dictionary<string, (string name, int atk, int mag)> plain = new Dictionary<string, (string, int, int)>();
        static GameState S => Game.I.State; public static bool Uses(string item) => wants.Any(w => w.Contains(item));
        public static int Step(string id) => S.Tally("temper_" + id);
        static int Tier(ItemDef d) => d.price < 150 ? 0 : d.price < 450 ? 1 : d.price < 1400 ? 2 : d.price < 3000 ? 3 : 4;
        public static (string item, int n, int gold) Cost(ItemDef d) { int s = Step(d.id); return (wants[Tier(d)][s % 2], 2 + s, Mathf.RoundToInt((30 + d.price * .18f * (s + 1)) / 5) * 5); }
        public static bool Can(ItemDef d) { var c = Cost(d); return S.Count(c.item) >= c.n && S.gold >= c.gold; }
        static int With(int v, int step) => v <= 0 ? v : v + Mathf.Max(step, Mathf.RoundToInt(v * .075f * step));
        /// Writes the steps of this save into the weapons. Called whenever a save is begun or read.
        public static void Sync(GameState s)
        {
            foreach (var d in GameData.Items.Values.Where(i => i.kind == ItemKind.Weapon))
            {
                if (!plain.TryGetValue(d.id, out var p)) plain[d.id] = p = (d.name, d.atk, d.mag); int n = s.Tally("temper_" + d.id); d.name = n > 0 ? $"{p.name} +{n}" : p.name; bool magic = p.mag > p.atk;
                d.atk = !magic || p.atk > 9 ? With(p.atk, n) : p.atk; d.mag = magic || p.mag > 9 ? With(p.mag, n) : p.mag;
            }
        }
        /// What the weapon would be one step on.
        public static (int atk, int mag) Next(ItemDef d) { int n = Step(d.id) + 1; if (!plain.TryGetValue(d.id, out var p)) { Sync(S); p = plain[d.id]; } bool magic = p.mag > p.atk; return (!magic || p.atk > 9 ? With(p.atk, n) : p.atk, magic || p.mag > 9 ? With(p.mag, n) : p.mag); }
        public static bool Do(ItemDef d) { if (!Can(d)) return false; var c = Cost(d); S.Remove(c.item, c.n); S.gold -= c.gold; S.Count("temper_" + d.id, 1); S.Count("tempered", 1); Sync(S); GameState.Notify(); return true; }
        /// Every weapon somebody has: the ones in hand first.
        public static List<ItemDef> Mine() => S.party.Select(m => m.weapon).Where(w => !string.IsNullOrEmpty(w)).Concat(S.items.Select(i => i.id)).Distinct().Select(i => GameData.Items[i]).Where(d => d.kind == ItemKind.Weapon).ToList();
        /// Who leaves such a thing behind, the ones already met first.
        public static string From(string item) { var l = GameData.Enemies.Values.Where(e => e.drop == item && !e.boss).OrderByDescending(e => S.Tally("kill_" + e.id) > 0).ThenBy(e => e.xp).Select(e => e.name).Distinct().Take(3).ToList(); return l.Count == 0 ? "" : l.Count == 1 ? l[0] : string.Join(", ", l.Take(l.Count - 1)) + " or " + l.Last(); }
    }

    public static partial class Menus
    {
        /// The smith's other page: one weapon, what it would become, and what that takes.
        static IEnumerator Strengthen(NpcDef n)
        {
            var (top, word) = Temper.Forges[n.id]; int at = 0; while (true)
            {
                var all = Temper.Mine(); var pg = UI.Page("Forge"); UI.Backdrop(pg); UI.Title(pg, "Make it stronger", 52, new Rect(174, 54, 1100, 76)); UI.Shadow(pg.GetComponentsInChildren<TMP_Text>().Last()); UI.Open(pg, new Rect(170, 146, 1580, 800), 1040); UI.Picture(pg, UI.Icon("gold"), new Rect(1500, 70, 44, 44)); UI.Label(pg, S.gold.ToString(), 36, new Rect(1556, 68, 220, 50), TextAlignmentOptions.TopLeft, UI.Gold); UI.Shadow(UI.Label(pg, UI.K("Enter  Make it stronger        Esc  Back", "A  Make it stronger        B  Back"), 25, new Rect(174, 966, 1500, 40), TextAlignmentOptions.TopLeft, new Color(1, 1, 1, .8f)));
                RectTransform card = null; Member Holder(ItemDef d) => S.party.FirstOrDefault(m => m.weapon == d.id); void Card(int i)
                {
                    if (card) Object.Destroy(card.parent.gameObject); card = UI.Panel(pg, new Rect(1050, 150, 700, 790)); var d = all[i]; int s = Temper.Step(d.id); var who = Holder(d); Shown(card, UI.Icon(d.id), new Rect(48, 36, 136, 136)); One(UI.Title(card, d.name, 36, new Rect(214, 38, 450, 56)), 22); One(UI.Label(card, Sort(d) + (who != null ? ", in " + who.Def.name + "'s hand" : ", in the bag"), 25, new Rect(216, 94, 450, 38), TextAlignmentOptions.TopLeft, UI.Dim), 18);
                    for (int k = 0; k < 5; k++) UI.Block(card, new Rect(218 + k * 40, 142, 32, 14), k < s ? new Color(.93f, .68f, .24f) : new Color(.45f, .28f, .14f, k < top ? .35f : .12f), "bar", 6); UI.Divider(card, 36, 194, 638); float y = 222;
                    UI.Divider(card, 36, 596, 638); UI.Portrait(card, SpriteBank.Face(n.sprite), new Rect(44, 614, 92, 98)); UI.Label(card, word, 25, new Rect(158, 618, 500, 110), TextAlignmentOptions.TopLeft, UI.Dim); if (s >= top) { UI.Label(card, s >= 5 ? "It cannot get any better than this." : "This is as far as this forge goes.", 29, new Rect(44, y, 610, 44)); return; }
                    var (atk, mag) = Temper.Next(d); void Row(string icon, string what, int a, int b) { if (a == b) return; UI.Picture(card, UI.Icon(icon), new Rect(48, y, 48, 48)); UI.Label(card, what, 29, new Rect(112, y + 5, 200, 42)); UI.Label(card, $"{a}  to  <color=#3E8A3E><b>{b}</b></color>", 33, new Rect(330, y + 2, 320, 46)); y += 62; } Row("sword1", "Attack", d.atk, atk); Row("staff2", "Magic", d.mag, mag);
                    var c = Temper.Cost(d); y += 12; UI.Label(card, "What it takes", 23, new Rect(44, y, 600, 34), TextAlignmentOptions.TopLeft, UI.Dim); y += 40; void Need(string icon, string what, int have, int need, string note) { bool ok = have >= need; UI.Block(card, new Rect(40, y, 624, note == "" ? 68 : 104), new Color(.45f, .28f, .14f, .13f), "bar", 12); UI.Picture(card, UI.Icon(icon), new Rect(52, y + 9, 50, 50)); One(UI.Label(card, what, 28, new Rect(116, y + 14, 330, 40)), 18); UI.Label(card, $"<color={(ok ? "#3E8A3E" : "#B0402E")}>{have}</color> / {need}", 28, new Rect(450, y + 14, 200, 40), TextAlignmentOptions.TopRight); if (note != "") One(UI.Label(card, note, 22, new Rect(116, y + 60, 534, 34), TextAlignmentOptions.TopLeft, UI.Dim), 15); y += note == "" ? 78 : 114; }
                    Need(c.item, GameData.Items[c.item].name, S.Count(c.item), c.n, "Left behind by: " + Temper.From(c.item)); Need("gold", "Gold", S.gold, c.gold, ""); if (Temper.Can(d)) UI.Label(card, UI.K("Enter", "A") + "  Make it stronger", 25, new Rect(44, 744, 624, 38), TextAlignmentOptions.TopLeft, UI.Gold);
                }
                yield return UI.Choose(all.Select(d => new Option(d.name + (Holder(d) != null ? $"   <size=80%>({Holder(d).Def.name})</size>" : ""), Temper.Step(d.id) >= top ? "Done" : Temper.Cost(d).gold.ToString(), Temper.Step(d.id) < top && Temper.Can(d), d.id)).ToList(), new Rect(170, 150, 860, 790), true, Card, null, at, pg);
                int pick = UI.Choice; if (pg) Object.Destroy(pg.gameObject); if (pick < 0) yield break; at = pick; var w = all[pick]; if (!Temper.Do(w)) continue; Sound.Play("clang", .8f, .03f, .8f); yield return new WaitForSecondsRealtime(.22f); Sound.Play("clang", .9f, .03f, 1); yield return new WaitForSecondsRealtime(.22f); Sound.Play("ready", .7f); UI.Toast("Now it is " + w.name, w.id);
            }
        }
    }
}
