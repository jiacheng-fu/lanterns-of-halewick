using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RPG
{
    /// The thread that holds the game together: which chapter it is, the seven great lights, what has happened so far, and the woman in red.
    public static partial class Tale
    {
        static GameState S => Game.I.State;
        // ---------------------------------------------------------------- the seven great lights
        public class Lamp { public string quest, land, name, scene, line; }
        /// One great light in every land. A light burns again when its quest is done.
        public static readonly Lamp[] Lamps =
        {
            new Lamp { quest = "e3", land = "Port Halewick", scene = "game", name = "The Great Lantern", line = "The moths are home, and the whole square is gold again." },
            new Lamp { quest = "i1", land = "Lantern Rock", scene = "game", name = "The Rock Light", line = "The beam goes round once, slowly, as if it is trying to remember how." },
            new Lamp { quest = "g3", land = "Greenhollow", scene = "Greenhollow", name = "The Harvest Lamp", line = "It had hung in the old barn all along, under a very large crow." },
            new Lamp { quest = "c3", land = "Saltcove", scene = "Saltcove", name = "The Cove Light", line = "Far out at sea, somebody rings a ship's bell and does not stop." },
            new Lamp { quest = "n1", land = "Fenmere", scene = "Fenmere", name = "The Reed Fire", line = "With the false lights gone, you can see the true one from everywhere." },
            new Lamp { quest = "d1", land = "Suncleft", scene = "Suncleft", name = "The Well Lamp", line = "The water rises, the lamp floats up out of the mud, and it catches." },
            new Lamp { quest = "f5", land = "Frostpeak", scene = "Frostpeak", name = "The First Hearth", line = "Nine families bring one log each. The fire goes up like a flag." },
        };
        public const int Enough = 4; public static bool Lit(Lamp l) => S.Done(l.quest); public static int Burning => Lamps.Count(Lit); public static bool IsLamp(string quest) => Lamps.Any(l => l.quest == quest);
        /// The quest that brings the next great light closer: one under way, or else the gentlest one left.
        public static QuestDef Step(GameState s)
        {
            QuestDef Now(Lamp l) { var q = GameData.Quest(l.quest); while (s.Q(q.id) == null && !s.Available(q) && q.requires != null) q = GameData.Quest(q.requires); return q; }
            var left = Lamps.Where(l => !s.Done(l.quest)).Select(Now).Where(q => !s.Done(q.id)).ToList(); return left.OrderBy(q => s.Active(q.id) ? 0 : 1).ThenBy(Ahead.Suits).FirstOrDefault();
        }
        /// What to do about it, in a few words.
        public static string StepText(GameState s) { var q = Step(s); if (q == null) return ""; var l = Lamps.First(x => { var d = GameData.Quest(x.quest); return d == q || d.requires == q.id; }); return s.Active(q.id) ? $"{l.land}: {(s.Ready(q) ? "go back to " + Short(q.turnIn) : q.title)}" : $"{l.land}: see {Short(q.giver)}"; }
        static string Short(string npc) => GameData.Npcs[npc].name.Split(',')[0];
        /// The seven lights as a row of small lanterns, lit or dark.
        public static void Row(Transform p, float x, float y, float s, float gap = 1.15f, int hide = -1)
        { for (int i = 0; i < Lamps.Length; i++) { bool on = Lit(Lamps[i]) && i != hide; var a = new Rect(x + i * s * gap, y, s, s); if (on) UI.Block(p, new Rect(a.x - s * .45f, a.y - s * .45f, s * 1.9f, s * 1.9f), new Color(1, .72f, .3f, .6f), "glow"); UI.Picture(p, UI.Skin(on ? "m_light" : "m_light0"), a).color = on ? new Color(1, .93f, .78f) : new Color(1, 1, 1, .55f); } }

        // ---------------------------------------------------------------- chapters
        public class Part { public string name, stake, past; }
        public static readonly Part[] Parts =
        {
            new Part { name = "The Cold Lamp", stake = "Find out why the lights are going out, and wake Gran.", past = "You keep the lamp at Hollin Point with your gran, Hanne. A woman in red asked for a bed one night. By morning the lamp was cold, and Gran has slept ever since. You came to Port Halewick, where Gran had a friend, to find out who the woman is." },
            new Part { name = "The Red Banner", stake = "Somebody pays goblins to steal lamp oil. Find out who.", past = "The goblins in the Whisperwood were robbing carts for one thing only: lamp oil. Somebody with a lot of gold wants this coast dark. Their warlord, Grukk, knows who." },
            new Part { name = "The Seven Lights", stake = "Light the great lights again, before the sleeper wakes.", past = "Grukk flew the sign of the Crimson Rite. Long ago, seven great lights were built along this coast to keep something asleep under the hills. The Rite has put them out, one by one. Maren asked you to light them again." },
            new Part { name = "The Woman in Red", stake = "Now you can see where she is. Stop her.", past = "With the lights burning, a red glow showed over the old ruins in the Whisperwood. That is where the woman in red is. Her name is Morwen, and she once kept a lamp herself." },
            new Part { name = "The Eighth Light", stake = "It is awake, and Gran is still holding on. End it.", past = "Morwen gave herself to the thing under the hills, and it woke. It is called Azhural, the Red Harvest. Gran was never just asleep. All this time she has been holding it back, on her own, in her dreams." },
            new Part { name = "Home", stake = "The coast is safe. The rest of the road is yours.", past = "Azhural is gone, and the lights are burning. Gran is awake at Hollin Point, and she has written: lamp's lit, soup's on, bring a fish. It is time to go home." },
        };
        public static int Chapter(GameState s) => s.Done("m5") ? 6 : s.Done("m4") ? 5 : s.Done("m3b") ? 4 : s.Done("m3") ? 3 : s.Done("m2") ? 2 : 1;
        public static int Now => Chapter(S); public static Part Here => Now == 6 && S.Done("h15") ? Settled : Parts[Now - 1]; static readonly Part Settled = new Part { name = "Home", stake = "You live here now. The rest of the road is still yours.", past = "You went home. The lamp at Hollin Point is lit, a post burns for the north head, and your bed is made. The rest of the coast is still there, whenever you like." }; public static string Heading => (Now == 6 ? "After the story" : "Chapter " + new[] { "one", "two", "three", "four", "five" }[Now - 1]);
        /// Saves from before there were seven lights: whoever has gone past that point has it behind them.
        public static void Mend(GameState s)
        {
            Armoury.Owed(s, false);
            if (s.Active("e3")) { int have = s.Count("moth"); for (int i = 1; i <= 4; i++) if (s.Flag("moth" + i) && have-- <= 0) s.flags.Remove("moth" + i); }   // a moth lost in a fight that was tried again flies back
            if ((s.Q("m4") != null || s.Q("m5") != null) && s.Q("m3b") == null) s.quests.Add(new QuestState { id = "m3b", progress = new[] { Enough }, done = true });
            for (int i = 1; i <= Chapter(s); i++) s.SetFlag("chapter_" + i); foreach (var l in Lamps) if (s.Done(l.quest)) s.SetFlag("lamp_" + l.quest); if (s.Q("m1") != null) foreach (var f in new[] { "c_walk", "c_talk" }) s.SetFlag(f); if (s.Done("m1")) s.SetFlag("c_way");
        }
        /// A new chapter opens: its name, large, and what is at stake.
        public static IEnumerator Card(int n)
        {
            S.SetFlag("chapter_" + n); var pg = UI.Node("Chapter", UI.Top.parent); UI.Stretch(pg); var back = pg.gameObject.AddComponent<Image>(); back.color = new Color(.02f, .02f, .04f, 1); var mid = UI.Node("Middle", pg); mid.anchorMin = mid.anchorMax = mid.pivot = new Vector2(.5f, .5f); mid.sizeDelta = new Vector2(1500, 620); var g = pg.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0; var p = Parts[n - 1];
            UI.Block(mid, new Rect(350, -20, 800, 420), new Color(.9f, .5f, .2f, .22f), "glow"); UI.Picture(mid, UI.Skin("m_light"), new Rect(690, 40, 120, 120)); UI.Label(mid, n == 6 ? "After the story" : "Chapter " + new[] { "one", "two", "three", "four", "five" }[n - 1], 30, new Rect(0, 176, 1500, 46), TextAlignmentOptions.Center, new Color(.95f, .87f, .72f)); var t = UI.Title(mid, p.name, 84, new Rect(0, 222, 1500, 116), TextAlignmentOptions.Center, new Color(1, .93f, .74f)); UI.Divider(mid, 500, 352, 500); UI.Label(mid, p.stake, 34, new Rect(150, 392, 1200, 60), TextAlignmentOptions.Center, new Color(1, 1, 1, .9f)); if (n >= 3 && n < 6) Row(mid, 750 - 7 * 56 * .575f, 490, 56);
            Sound.Play("quest", .7f); const float all = 4.6f; UI.TestConfirm = false; for (float e = 0; e < all; e += Time.unscaledDeltaTime) { g.alpha = Mathf.Clamp01(Mathf.Min(e * 1.6f, (all - e) * 1.4f)); t.characterSpacing = Mathf.Lerp(-2, 6, 1 - Mathf.Pow(1 - Mathf.Clamp01(e / 2.4f), 3)); if (e > .8f && (UI.Confirm || UI.Cancel || UI.Click)) e = Mathf.Max(e, all - .5f); yield return null; }
            Object.Destroy(pg.gameObject);
        }
        /// After a quest is handed in: a great light, the end of a chapter, or nothing.
        public static IEnumerator After(string quest)
        {
            foreach (var l in Land.All) { var own = l.After(quest); if (own != null) yield return own; }
            if (IsLamp(quest)) yield return Kindled(Lamps.First(l => l.quest == quest)); int n = Now; if (S.Flag("chapter_" + n) || !(quest == "m2" || quest == "m3" || quest == "m3b" || quest == "m4")) yield break;
            yield return Cutscene.Between(n - 1); yield return Card(n);
        }

        // ---------------------------------------------------------------- a light comes back
        /// She is counting too.
        static readonly string[] Dreams =
        {
            "That night you dream of a red hood outside your window. It does not come in. It is counting.",
            "You dream of her again. \"What a busy little keeper,\" she says.",
            "\"Light them all, if you like,\" she says in the dream. \"I kept a lamp too, once. Nobody ever climbed the stairs to thank me.\"",
            "In the dream Gran is awake. She is leaning on a door with all her weight. She says: \"Hurry up, love.\"",
        };
        static IEnumerator Kindled(Lamp l)
        {
            if (S.Flag("lamp_" + l.quest)) yield break; S.SetFlag("lamp_" + l.quest); int n = Burning, at = System.Array.IndexOf(Lamps, l); var pg = UI.Node("Kindled", UI.Top.parent); UI.Stretch(pg); pg.gameObject.AddComponent<Image>().color = new Color(.02f, .02f, .05f, .93f); var g = pg.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0; var mid = UI.Node("Middle", pg); mid.anchorMin = mid.anchorMax = mid.pivot = new Vector2(.5f, .5f); mid.sizeDelta = new Vector2(1500, 640);
            const float s = 116, gap = 1.3f; float left = 750 - (6 * gap + 1) * s / 2; Row(mid, left, 90, s, gap, at); UI.Label(mid, l.land, 30, new Rect(0, 270, 1500, 46), TextAlignmentOptions.Center, new Color(.95f, .87f, .72f)); UI.Title(mid, l.name + " burns again", 62, new Rect(0, 312, 1500, 90), TextAlignmentOptions.Center, new Color(1, .93f, .74f)); UI.Label(mid, l.line, 31, new Rect(150, 412, 1200, 56), TextAlignmentOptions.Center, new Color(1, 1, 1, .92f)); int xp = Bonus(n); string gain = $"{n} of {Lamps.Length} great lights.   Everyone gets {xp} XP"; UI.Label(mid, gain, 27, new Rect(0, 496, 1500, 44), TextAlignmentOptions.Center, UI.Gold);
            var a = new Rect(left + at * s * gap, 90, s, s); var glow = UI.Block(mid, new Rect(a.x - s, a.y - s, s * 3, s * 3), new Color(1, .75f, .35f, 0), "glow"); var on = UI.Picture(mid, UI.Skin("m_light"), a); on.color = new Color(1, .93f, .78f, 0); bool rang = false; float all = 6.5f; UI.TestConfirm = false;
            for (float e = 0; e < all; e += Time.unscaledDeltaTime) { g.alpha = Mathf.Clamp01(Mathf.Min(e * 2, (all - e) * 2)); float k = Mathf.Clamp01((e - .9f) * 1.4f); if (k > 0 && !rang) { rang = true; Sound.Play("levelup", .8f); } on.color = new Color(1, .93f, .78f, k); glow.color = new Color(1, .75f, .35f, k * (.6f + .35f * Mathf.Exp(-(e - .9f) * 1.6f) + .05f * Mathf.Sin(e * 7))); if (e > 1.8f && (UI.Confirm || UI.Cancel || UI.Click)) e = Mathf.Max(e, all - .5f); yield return null; }
            int ups = 0; foreach (var m in S.party) if (m.GainXp(xp) > 0) ups++; GameState.Notify(); if (ups > 0) UI.Toast(ups == S.party.Count ? "Everyone is a level stronger" : "Somebody is a level stronger", "t_skills"); if (n == Lamps.Length && !S.Done("m5")) { Object.Destroy(pg.gameObject); yield return Cutscene.Pages("All seven are burning.", "And far up the coast, for a moment, so is an eighth. Hollin Point. Then it is gone again."); yield break; }
            if (n <= Dreams.Length && !S.Done("m4")) { var after = Cutscene.Pages(Dreams[n - 1]); Object.Destroy(pg.gameObject); yield return after; } else Object.Destroy(pg.gameObject);
        }
        static int Bonus(int n) => n <= 1 ? 100 : n == 2 ? 200 : n == 3 ? 320 : n == 4 ? 460 : 600;

        // ---------------------------------------------------------------- the story so far
        public static string Aim() { string b = UI.Objective(out string h); return h.Length == 0 ? "The world is open. Help people, hunt beasts, see every corner of it." : h == b ? h : h + ": " + b.Replace("\n", ", "); }
        /// Shown when a saved game is opened again.
        public static IEnumerator Recap()
        {
            var pg = UI.Page("Recap"); UI.Backdrop(pg, .62f); var g = pg.gameObject.AddComponent<CanvasGroup>(); var box = UI.Panel(pg, new Rect(410, 190, 1100, 700)); var r = UI.Ribbon(pg, new Rect(680, 144, 560, 84)); UI.Shadow(UI.Title(r, "The story so far", 34, new Rect(0, 15, 560, 50), TextAlignmentOptions.Center, UI.Cream)); UI.Label(box, Heading, 27, new Rect(60, 64, 980, 40), TextAlignmentOptions.Center, UI.Dim); UI.Title(box, Here.name, 48, new Rect(60, 98, 980, 70), TextAlignmentOptions.Center); UI.Divider(box, 60, 176, 980);
            int n = Now; string text = n > 1 && n < 6 ? Parts[n - 2].past.Split('.')[0] + ".\n" + Here.past : Here.past; var t = UI.Label(box, text, 29, new Rect(64, 206, 972, 250)); t.enableAutoSizing = true; t.fontSizeMin = 20; t.fontSizeMax = 30; t.lineSpacing = 6; t.paragraphSpacing = 14; UI.Label(box, $"{Burning} of 7 great lights burning", 25, new Rect(64, 470, 420, 40), TextAlignmentOptions.TopLeft, UI.Dim); Row(box, 560, 462, 54); UI.Divider(box, 60, 536, 980); UI.Label(box, "Now", 25, new Rect(64, 566, 200, 36), TextAlignmentOptions.TopLeft, UI.Dim); var a = UI.Title(box, Aim(), 30, new Rect(64, 598, 972, 80)); a.enableAutoSizing = true; a.fontSizeMin = 20; a.fontSizeMax = 31;
            UI.Label(pg, UI.K("E  Continue", "A  Continue"), 25, new Rect(660, 920, 600, 40), TextAlignmentOptions.Center, new Color(1, 1, 1, .85f)); Sound.Play("page", .6f); UI.TestConfirm = false; for (float e = 0; pg; e += Time.unscaledDeltaTime) { g.alpha = Mathf.Clamp01(e * 4); if (e > .4f && (UI.Confirm || UI.Cancel || UI.Click)) break; yield return null; } if (pg) Object.Destroy(pg.gameObject);
        }
        /// The page in the journal: every chapter up to now.
        public static void Draw(Transform box)
        {
            UI.Title(box, "The story so far", 36, new Rect(44, 34, 620, 54)); Row(box, 44, 96, 44, 1.2f); UI.Label(box, $"{Burning} of 7 lit", 24, new Rect(430, 102, 236, 36), TextAlignmentOptions.TopRight, UI.Dim); UI.Divider(box, 36, 158, 638); int n = Now, from = Mathf.Max(1, n - 2); var l = new List<string>(); for (int i = from; i <= n; i++) l.Add($"<color=#FFD680>{(i == 6 ? "" : i + "  ")}{Parts[i - 1].name}</color>\n{Parts[i - 1].past}"); var t = UI.Label(box, string.Join("\n\n", l), 25, new Rect(44, 184, 624, 480)); t.enableAutoSizing = true; t.fontSizeMin = 16; t.fontSizeMax = 26; t.lineSpacing = 4; UI.Divider(box, 36, 674, 638); var a = UI.Label(box, "<color=#FFD680>Now</color>   " + Aim(), 25, new Rect(44, 698, 624, 76)); a.enableAutoSizing = true; a.fontSizeMin = 17; a.fontSizeMax = 26;
        }
        /// What the great ones say when you stand in front of them.
        public static string[] Taunt(string quest)
        {
            int n = Burning; if (quest == "m3") return new[] { "You come to MY camp? With THAT little sword?", "Red Lady pays good gold for lamp oil. All the oil! Grukk not ask why. Grukk not stupid!" };
            if (quest == "m4") return new[] { "The keeper from Hollin Point. Your gran made me soup, you know. Lentil.", S.Done("l4") ? "Somebody lit the lamp on the north head. I can see it from here. Thirty winters I waited for one person to climb those stairs, and now you do. NOW." : "I kept a lamp once. Thirty winters on my own, and nobody ever climbed the stairs to say thank you. Then something under the hills did.", n >= 7 ? "Seven lights. All seven! You really are good at this. It is a pity it only needs one more thing." : "You have been so busy with your little lights. It is a pity it only needs one more thing." };
            if (quest == "m5") return new[] { "SHE GAVE HERSELF GLADLY. THE OLD WOMAN AT THE POINT WILL NOT LET GO.", "WHAT WILL YOU GIVE, SMALL FLAME?" }; return null;
        }
        /// The more great lights burn, the weaker the Red Harvest is.
        public static void Weaken(FieldEnemy boss, string quest) { if (quest != "m5" || !boss) return; int n = Burning; if (n == 0) return; boss.maxHp = Mathf.RoundToInt(boss.maxHp * (1 - .035f * n)); boss.hp = boss.maxHp; UI.Toast($"It turns away from the coast. {n} great lights hold it back", "m_light"); }

        // ---------------------------------------------------------------- things that happen on the road
        static float calm; static GameState of;
        public static bool On => Lesson.On;
        public static void Tick()
        {
            if (!Game.I.InWorld || Game.I.Busy || Game.I.InCutscene || Game.I.Fighting) { calm = 0; if (Game.I.Busy || Game.I.InCutscene || !Game.I.InWorld) Coach.Hide(); return; } if (of != S) { of = S; calm = 0; } calm += Time.unscaledDeltaTime; if (!On) return; if (Cheer.Up) return; Coach.Tick(); Banter.Tick(calm);
            if (calm > 1.4f && S.Active("s1") && S.Ready(GameData.Quest("s1")) && SceneManager.GetActiveScene().name == "Whisperwood" && !Boat.Current) Game.I.Run(Cutscene.LyraJoins());
        }
    }
}
