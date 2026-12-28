using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// Good moments get a moment: a hero reaching a new level, and a quest that is done.
    public static class Cheer
    {
        static GameState S => Game.I.State; static GameState of; static readonly Dictionary<string, (int level, int[] n)> was = new Dictionary<string, (int, int[])>(); static readonly List<(string id, int from, int[] n)> news = new List<(string, int, int[])>(); static RectTransform card; static CanvasGroup g; static float t, quiet, side; const float Stay = 5.2f;
        /// While this is true no other banner or lesson comes.
        public static bool Up => card || news.Count > 0; public static bool Showing => card; public static string Said = "";
        static readonly string[] nick = { "Health", "SP", "Attack", "Magic", "Defence", "Speed" };
        /// The levels as they are now need no announcing, because something else has just shown them.
        public static void Known() { of = Game.I.State; foreach (var m in S.party) was[m.id] = (m.level, Menus.Numbers(m)); foreach (var m in news.ToList()) if (S.Party(m.id) is Member who && was[m.id].level == who.level) news.Remove(m); }
        /// Notices new levels by itself, whatever they came from.
        static void Look()
        {
            if (of != S) { of = S; was.Clear(); news.Clear(); if (card) Object.Destroy(card.gameObject); card = null; } bool ring = false; foreach (var m in S.party)
            {
                if (was.TryGetValue(m.id, out var w) && m.level == w.level + 1 || was.ContainsKey(m.id) && m.level > w.level && m.level - w.level < 6) { if (!news.Exists(x => x.id == m.id)) news.Add((m.id, w.level, w.n)); ring = true; quiet = 0; var h = Combat.Heroes.FirstOrDefault(x => x && x.id == m.id); if (h && Game.I.InWorld) { Fx.Play("rune", h.transform.position + Vector3.up * .06f, .62f, UI.Gold, 0, false, true, 14); Combat.Burst(h.transform.position + Vector3.up * .8f, UI.Gold, 26, 3.4f, .16f); CombatHud.Say(h.transform.position + Vector3.up * .5f, "Level up!", UI.Gold, 1.25f); } }
                if (!was.ContainsKey(m.id) || w.level != m.level || w.n == null) was[m.id] = (m.level, Menus.Numbers(m));
            }
            if (ring) Sound.Play("levelup", .8f);
        }
        public static void Tick()
        {
            Look(); float dt = Time.unscaledDeltaTime; if (card) { t += dt; float a = Mathf.Clamp01(Mathf.Min(t * 3.5f, (Stay - t) * 2)); g.alpha = a; float k = 1 - Mathf.Clamp01(t * 3); card.anchoredPosition = new Vector2(side, -132 + 26 * k * k); if (Game.I.Fighting) t = Mathf.Max(t, Stay - .5f); if (t > Stay) { Object.Destroy(card.gameObject); card = null; } return; }
            if (news.Count == 0) return; quiet = Game.I.Fighting || Arrival.Showing || Boat.Current ? 0 : quiet + dt; if (quiet > .5f) Draw();   // the card waits until the fight is over and the screen is free
        }
        static void Draw()
        {
            var l = news.Where(x => S.Party(x.id) != null).Take(4).ToList(); news.Clear(); if (l.Count == 0) return; t = 0; Said = string.Join("; ", l.Select(x => $"{x.id} {S.Party(x.id).level}")); const float w = 338, gap = 12; float all = l.Count * w + (l.Count - 1) * gap;
            card = UI.Node("Level up", UI.Hud); card.anchorMin = card.anchorMax = card.pivot = new Vector2(.5f, 1); card.sizeDelta = new Vector2(all, 296); side = Mathf.Min(0, 1412 - 960 - all / 2);   // clear of the quest box on the right
            g = card.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0; g.blocksRaycasts = false; UI.Block(card, new Rect(all / 2 - 460, -90, 920, 330), new Color(1, .7f, .25f, .3f), "glow");
            var r = UI.Ribbon(card, new Rect(all / 2 - 190, 0, 380, 74)); UI.Shadow(UI.Title(r, "Level up", 34, new Rect(0, 9, 380, 48), TextAlignmentOptions.Center, UI.Cream)); int i = 0; foreach (var (id, from, n) in l)
            {
                var m = S.Party(id); var now = Menus.Numbers(m); var b = UI.Glass(card, new Rect(i++ * (w + gap), 62, w, 204)); UI.Portrait(b, SpriteBank.Face(m.Def.sprite), new Rect(18, 26, 88, 96)); UI.Title(b, m.Def.name, 30, new Rect(122, 20, 190, 44)); UI.Label(b, $"Level {from}  <color=#8A8FA0>></color>  <color=#FFD680>{m.level}</color>", 27, new Rect(123, 60, 190, 38));
                var up = Enumerable.Range(0, 6).Where(k => now[k] > n[k]).Select(k => $"<nobr><color=#9FE8A0>+{now[k] - n[k]}</color> {nick[k]}</nobr>").Take(4).ToList(); var s = UI.Label(b, string.Join("   ", up), 20, new Rect(123, 98, 190, 58)); s.enableAutoSizing = true; s.fontSizeMin = 14; s.fontSizeMax = 21; var learnt = m.Def.skills.Select(x => GameData.Skills[x]).FirstOrDefault(k => k.level > from && k.level <= m.level);
                if (learnt != null) { UI.Picture(b, UI.Icon("s_" + learnt.id), new Rect(22, 160, 30, 30)); var q = UI.Label(b, "New: " + learnt.name, 20, new Rect(60, 161, 250, 30), TextAlignmentOptions.TopLeft, UI.Gold); q.enableWordWrapping = false; } else { var q = UI.Label(b, m.Points == 1 ? "A talent point to spend" : $"{m.Points} talent points to spend", 20, new Rect(24, 161, 290, 30), TextAlignmentOptions.TopLeft, UI.Dim); q.enableWordWrapping = false; }
            }
        }

        // ---------------------------------------------------------------- a quest is done
        static int Need(int level) => 40 + level * level * 22;
        /// Pays out a quest and shows what everybody gets for it.
        public static IEnumerator Quest(QuestDef q)
        {
            var before = S.party.Select(m => (m, level: m.level, xp: m.xp)).ToList(); var log = S.Complete(q); if (log.Count == 0) yield break; foreach (var line in log) Talk.Heard(null, line); Known(); Sound.Play("levelup", .8f);
            float h = 366 + before.Count * 92 + (q.recruit != null ? 118 : 0), y0 = 540 - h / 2 + 14; var pg = UI.Page("Reward"); UI.Backdrop(pg, .5f); var fade = pg.gameObject.AddComponent<CanvasGroup>(); fade.alpha = 0; UI.Block(pg, new Rect(260, y0 - 190, 1400, 460), new Color(1, .7f, .3f, .32f), "glow"); var box = UI.Panel(pg, new Rect(470, y0, 980, h)); var r = UI.Ribbon(pg, new Rect(700, y0 - 50, 520, 84)); UI.Shadow(UI.Title(r, q.main ? "Part of the story done" : "Quest complete", 34, new Rect(0, 15, 520, 50), TextAlignmentOptions.Center, UI.Cream));
            UI.Portrait(box, SpriteBank.Face(GameData.Npcs[q.turnIn].sprite), new Rect(50, 56, 118, 126)); var title = UI.Title(box, q.title, 44, new Rect(196, 60, 730, 66)); title.enableAutoSizing = true; title.fontSizeMin = 26; title.fontSizeMax = 46; title.enableWordWrapping = false; UI.Label(box, $"{GameData.Npcs[q.turnIn].name} is grateful", 26, new Rect(198, 122, 700, 40), TextAlignmentOptions.TopLeft, UI.Dim); UI.Divider(box, 50, 200, 880);
            var gifts = new List<(string icon, string text)> { ("gold", q.gold + " gold"), ("t_skills", q.xp + " XP") }; foreach (var i in q.items.GroupBy(i => i)) gifts.Add((i.Key, GameData.Items[i.Key].name + (i.Count() > 1 ? " x" + i.Count() : ""))); var pops = new List<RectTransform>(); float gap = Mathf.Min(230, 880f / gifts.Count); TMP_Text gold = null;
            for (int i = 0; i < gifts.Count; i++) { var one = UI.Node("Gift", box); UI.Put(one, new Rect(50 + i * gap, 222, gap - 10, 72)); one.gameObject.AddComponent<Sheet>(); var f = UI.Panel(one, new Rect(0, 0, 70, 70), true); UI.Picture(f, UI.Icon(gifts[i].icon), new Rect(12, 12, 46, 46)); var n = UI.Label(one, gifts[i].text, 26, new Rect(82, 16, gap - 96, 42)); n.enableAutoSizing = true; n.fontSizeMin = 16; n.fontSizeMax = 28; n.enableWordWrapping = gifts[i].text.Length > 16; if (i == 0) gold = n; one.localScale = Vector3.zero; pops.Add(one); }
            UI.Divider(box, 50, 306, 880); var bars = new List<(Image bar, TMP_Text level, TMP_Text note, Image glow)>(); for (int i = 0; i < before.Count; i++) { float y = 328 + i * 92; var m = before[i].m; var gl = UI.Block(box, new Rect(24, y - 26, 420, 134), new Color(1, .72f, .3f, 0), "glow"); UI.Portrait(box, SpriteBank.Face(m.Def.sprite), new Rect(50, y, 74, 80)); UI.Label(box, m.Def.name, 28, new Rect(146, y + 4, 200, 42)); bars.Add((UI.Bar(box, new Rect(146, y + 50, 560, 16), (float)before[i].xp / Need(before[i].level), new Color(.8f, .65f, 1)), UI.Label(box, "Level " + before[i].level, 26, new Rect(500, y + 6, 206, 40), TextAlignmentOptions.TopRight), UI.Label(box, "+" + q.xp + " XP", 25, new Rect(730, y + 34, 210, 40), TextAlignmentOptions.TopLeft, UI.Dim), gl)); }
            if (q.recruit != null) { float y = 336 + before.Count * 92; var w = GameData.Members[q.recruit]; UI.Block(box, new Rect(10, y - 40, 500, 190), new Color(1, .72f, .3f, .5f), "glow"); UI.Portrait(box, SpriteBank.Face(w.sprite), new Rect(50, y, 92, 98)); UI.Title(box, w.name + " joins you!", 36, new Rect(166, y + 12, 700, 54)); UI.Label(box, w.role, 25, new Rect(168, y + 58, 700, 38), TextAlignmentOptions.TopLeft, UI.Dim); }
            var hint = UI.Label(pg, UI.K("E  Continue", "A  Continue"), 25, new Rect(660, y0 + h + 24, 600, 40), TextAlignmentOptions.Center, new Color(1, 1, 1, .85f)); UI.Shadow(hint); hint.alpha = 0; UI.TestConfirm = false; var rang = new bool[pops.Count + before.Count]; const float Fill = 1.5f; float full = 1.1f + pops.Count * .16f + Fill;
            for (float e = 0; pg; e += Time.unscaledDeltaTime)
            {
                fade.alpha = Mathf.Clamp01(e * 5); float grow = 1 - Mathf.Clamp01(e * 4); pg.localScale = Vector3.one * (1 - .06f * grow * grow); gold.text = Mathf.RoundToInt(q.gold * Mathf.Clamp01((e - .4f) / .8f)) + " gold";
                for (int i = 0; i < pops.Count; i++) { float k = Mathf.Clamp01((e - .35f - i * .16f) * 5); pops[i].localScale = Vector3.one * (k < 1 ? 1.12f * Mathf.Sin(k * Mathf.PI * .55f) : 1); if (k > 0 && !rang[i]) { rang[i] = true; Sound.Play("coin", .4f); } }
                float f = Mathf.SmoothStep(0, 1, Mathf.Clamp01((e - full + Fill) / Fill)); for (int i = 0; i < before.Count; i++)
                {
                    int level = before[i].level, xp = before[i].xp + Mathf.RoundToInt(q.xp * f); while (level < 50 && xp >= Need(level)) xp -= Need(level++); UI.SetBar(bars[i].bar, (float)xp / Need(level)); bool up = level > before[i].level; bars[i].level.text = up ? $"<color=#FFD680>Level {level}!</color>" : "Level " + level; if (up && !rang[pops.Count + i]) { rang[pops.Count + i] = true; bars[i].note.text = "A talent point"; bars[i].note.color = UI.Inked(UI.Gold); Sound.Play("levelup", .6f); } bars[i].glow.color = new Color(1, .72f, .3f, up ? .55f + .1f * Mathf.Sin(e * 5) : 0);
                }
                hint.alpha = Mathf.Clamp01((e - full) * 3) * .85f; if (e > .4f && (UI.Confirm || UI.Cancel || UI.Click)) { if (e < full - .1f) e = full; else break; } yield return null;
            }
            Sound.Play("page", .6f); if (pg) Object.Destroy(pg.gameObject);
        }
    }
}
