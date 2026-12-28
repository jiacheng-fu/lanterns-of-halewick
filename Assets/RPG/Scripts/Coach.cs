using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace RPG
{
    /// Teaches by doing: one short line at a time, at the moment it is needed, and only until you have done the thing it asks for.
    /// The first steps come in order. After that it speaks up only when something plainly goes wrong, and less and less often.
    public static class Coach
    {
        /// Square brackets in a line become key caps.
        class Tip { public string id; public int times = 1; public float gap = 60, most = 12; public bool fight, slow; public System.Func<bool> when, done; public System.Func<string> say; }
        public static readonly Settings.Entry Hints = new Settings.Entry { key = "hints", name = "Hints", help = "Short advice when something is new or going wrong. The menu keeps it all under How to play.", min = 0, max = 1, normal = 1, show = v => v == 0 ? "Off" : "On" };
        static RectTransform box; static CanvasGroup g; static readonly List<TMP_Text> inks = new List<TMP_Text>(); static string now = "", nowId = ""; static float over; static Vector3? from; static float went; static GameState of;
        static GameState S => Game.I.State; public static string Line => System.Text.RegularExpressions.Regex.Replace(now, "[\\[\\]]", ""); static string K(string k, string pad) => "[" + Key(k, pad) + "]";
        /// What a key is called on this keyboard or controller, after any change the player made.
        public static string Key(string k, string pad) => UI.Pad ? UI.K(k, pad) : string.Join(" ", k.Split(' ').Select(Keys.Now));
        /// Puts the colour the player chose for danger into a text that says red.
        public static string Tint(string s) { string c = Comfort.Shapes.Split(' ')[0]; return c == "Red" ? s : System.Text.RegularExpressions.Regex.Replace(System.Text.RegularExpressions.Regex.Replace(s, "\\bRed\\b", c), "\\bred\\b", c.ToLower()); }
        public static void Hide() { Slow(false); if (box) box.gameObject.SetActive(false); }

        // ---------------------------------------------------------------- what the player has been seen to do
        static Hero lead; static float fight, chip, cast, low, since, best, walked, held; static int hp, guards, meals, hurts; static string where; static int rolls; static float stay; static float swung; static bool lost, rolling, swinging, fighting, down, broken, listening, slow; static Vector3 at; static readonly Dictionary<string, float> last = new Dictionary<string, float>();
        static int Did(string what) => S.Tally("did_" + what); static void Do(string what) => S.Count("did_" + what, 1); static int Told(string id) => S.Tally("told_" + id);
        static void Look()
        {
            float dt = Time.unscaledDeltaTime; var p = PlayerController.I; lead = p ? p.Hero : null; if (of != S) { of = S; from = null; went = 0; hp = -1; meals = -1; hurts = 0; fight = stay = 0; rolls = 0; best = 1e9f; walked = 0; last.Clear(); nowId = now = ""; } if (!lead || lead.M == null) return;
            if (!listening) { listening = true; Hero.Used += (h, s) => { if (h && h.Leader && Game.I) { Do("cast"); cast = Time.unscaledTime; } }; }
            string scene = Game.I.Zone.id; if (scene != where) { where = scene; best = 1e9f; walked = 0; }
            if (!S.Done("m2") && S.hour > 19.2f && S.hour < 24) S.hour = 19.2f;   // the first evening is a long one: nobody learns to fight in the dark
            bool f = Game.I.Fighting; if (f && !fighting) { if (fight == 0) { Do("fight"); rolls = 0; } chip = cast = Time.unscaledTime; } fighting = f; fight = f ? fight + dt : Mathf.Max(0, fight - dt * 4);
            if (lead.Dodging && !rolling && (f || Practice.I && Practice.I.Running)) { Do("roll"); rolls++; hurts = 0; } rolling = lead.Dodging; if (lead.Busy && f && (!swinging || (swung += dt) > .6f)) { Do("swing"); swung = 0; } swinging = lead.Busy;
            int h0 = lead.M.hp; if (f && hp > 0 && h0 < hp && h0 > 0) hurts++; hp = h0; low = h0 > 0 && h0 < lead.M.MaxHp * .35f ? low + dt : 0;
            int m0 = PlayerController.Quick_.Sum(i => S.Count(i)); if (meals > m0 && low > 0) Do("eat"); meals = m0;
            int g0 = Combat.Foes.Where(x => x && x.Alive && x.Engaged).Sum(x => x.shield); if (g0 < guards) chip = Time.unscaledTime; guards = g0; bool b0 = Combat.Foes.Any(x => x && x.Alive && x.Broken); if (b0 && !broken) Do("break"); broken = b0;
            down = f && S.party.Any(m => m.hp <= 0) && S.party.Count > 1; bool gone = S.party.All(m => m.hp <= 0); if (gone && !lost) { S.SetFlag("fell"); foreach (var t in tips) if (t.fight && t.id != "swing" && t.id != "cast" && t.id != "roll") S.Count("told_" + t.id, -Told(t.id)); } lost = gone;   // whoever has just lost may be told again
            // whether the way is getting any shorter
            var step = Combat.Flat(p.transform.position - at).magnitude; at = p.transform.position; if (step < 3 && !f) walked += step; if (!Guide.Target.HasValue || Guide.Showing || Guide.Length < best - 4 || Guide.Length > best + 200) { best = Guide.Target.HasValue ? Guide.Length : 1e9f; walked = 0; }
        }
        static GroundMark Coming => lead ? GroundMark.All.Where(m => m && m.Left > .05f && m.Covers(lead.transform.position)).OrderBy(m => m.Left).FirstOrDefault() : null;
        static string First(out SkillDef s) { s = null; var k = lead.M.Def.skills; string[] key = { K("Q", "LB + X"), K("R", "LB + Y"), K("F", "LB + B"), K("C", "LB + A") }; for (int i = 0; i < 4 && i < k.Length; i++) { var d = GameData.Skills[k[i]]; if (lead.CanCast(d) && d.power > 0 && !d.heal) { s = d; return key[i]; } } return ""; }
        /// What somebody here could use that these foes are weak to, as an instruction.
        static string Fitting()
        {
            var foe = Combat.Foes.Where(f => f && f.Alive && f.Engaged && !f.Broken && f.shield > 0).OrderBy(f => Combat.Flat(f.transform.position - lead.transform.position).sqrMagnitude).FirstOrDefault(); if (!foe) return null; string name = foe.def.name.Split(',')[0]; string[] key = { K("Q", "LB + X"), K("R", "LB + Y"), K("F", "LB + B"), K("C", "LB + A") };
            foreach (var m in S.party.OrderBy(m => m.id != S.leader)) { if (m.hp <= 0) continue; bool me = m.id == S.leader; string swap = me ? "" : (UI.Pad ? "[Right stick]" : "[" + (S.party.IndexOf(m) + 1) + "]") + " to become " + m.Def.name + ", then "; var own = string.IsNullOrEmpty(m.weapon) ? m.Def.weapon : GameData.Items[m.weapon].element; if (foe.def.weak.Contains(own) && !me) return $"This is slow work. {m.Def.name}'s weapon hurts it more: {swap}attack."; if (foe.def.weak.Contains(own)) return null; for (int i = 0; i < 4 && i < m.Def.skills.Length; i++) { var s = GameData.Skills[m.Def.skills[i]]; if (s.level <= m.level && s.power > 0 && !s.heal && foe.def.weak.Contains(s.element)) return $"This is slow work. It is weak to {s.name}: {swap}{key[i]}"; } }
            return null;
        }

        static readonly Tip[] tips =
        {
            // the first fights, a step at a time
            new Tip { id = "roll", fight = true, slow = true, times = 3, gap = 6, most = 9, when = () => Did("roll") < 2 && Coming && Coming.Left < .5f, done = () => rolling || !Coming, say = () => $"The red is where it will hit. Roll out of it: {K("Space", "B")}" },
            new Tip { id = "swing", fight = true, times = 3, gap = 20, when = () => Did("swing") < 3, done = () => Did("swing") >= 3, say = () => $"{K("Left click", "X")} to attack. {Armoury.How}." },
            new Tip { id = "eat", fight = true, times = 5, gap = 20, most = 9, when = () => low > (Did("eat") > 2 ? 6 : .5f) && PlayerController.QuickHeal(S) != null, done = () => low == 0, say = () => $"You are badly hurt. {K("H", "LB + RB")} eats a {GameData.Items[PlayerController.QuickHeal(S) ?? "potion"].name}." },
            new Tip { id = "down", fight = true, times = 4, gap = 40, when = () => down && Alive, done = () => !down, say = () => $"{S.party.First(m => m.hp <= 0).Def.name} is down. Stand close by for a moment to help." },
            new Tip { id = "cast", fight = true, times = 3, gap = 40, most = 14, when = () => Did("cast") == 0 && Did("swing") > 4 && !Coming && lead.M.sp >= lead.M.MaxSp * .6f && First(out _) != "", done = () => Did("cast") > 0, say = () => { string k = First(out var s); return s == null ? "" : $"{k} is {s.name}, a stronger blow. It uses up some of your blue bar."; } },
            new Tip { id = "wear", fight = true, times = 3, gap = 25, most = 9, when = () => S.Flag("lesson_break") && Did("break") == 0 && Near is FieldEnemy n && n.shield > 0 && n.shield < n.def.shield, done = () => broken || !(Near is FieldEnemy n) || n.shield <= 0, say = () => Near is FieldEnemy n ? $"Its guard is down to {n.shield}. Keep hitting: at 0 it breaks." : "" },
            // only when it is going badly
            new Tip { id = "broken", fight = true, times = 3, gap = 30, most = 4, when = () => broken && Did("break") < 4, done = () => !broken, say = () => "Its guard is broken! It cannot move, and every hit hurts far more. Now!" },
            new Tip { id = "hurts", fight = true, times = 4, gap = 50, most = 9, when = () => hurts >= 3, done = () => hurts < 3, say = () => $"Red on the ground means it will hit there. {K("Space", "B")} rolls you clear, and nothing can touch you while you roll." },
            new Tip { id = "guard", fight = true, times = 4, gap = 70, most = 10, when = () => fight > 16 && Time.unscaledTime - chip > 14 && Fitting() != null, done = () => Time.unscaledTime - chip < 3, say = () => Fitting() ?? "" },
            new Tip { id = "full", fight = true, times = 2, gap = 200, most = 9, when = () => fight > 14 && Did("cast") < 15 && Time.unscaledTime - cast > 25 && lead.M.sp >= lead.M.MaxSp * .95f && First(out _) != "", done = () => Time.unscaledTime - cast < 3, say = () => { string k = First(out var s); return s == null ? "" : $"The blue bar is full. {k} for {s.name}."; } },
            // between fights
            new Tip { id = "fell", times = 2, gap = 60, most = 16, when = () => S.Flag("fell") && !S.party.Any(m => m.hp <= 0), done = () => { if (S.party.Any(m => m.hp <= 0)) return true; return false; }, say = () => $"Falling costs a little gold and nothing else. {K("Tab", "Start")} opens What next, with ways to get stronger." },
            new Tip { id = "ready", times = 4, gap = 20, most = 12, when = () => PlayerController.I.Focus is BossSpot && (Hurt || S.party.Any(m => m.Points > 0)), done = () => !(PlayerController.I.Focus is BossSpot), say = () => Hurt ? $"This will be a hard fight, and you are hurt. {K("H", "LB + RB")} first." : $"This will be a hard fight. You have talent points to spend: {K("Tab", "Start")}, then Talents." },
            new Tip { id = "patch", times = 4, gap = 60, most = 9, when = () => Hurt && Did("eat") < 4, done = () => !Hurt, say = () => $"Before the next fight: {K("H", "LB + RB")} eats a {GameData.Items[PlayerController.QuickHeal(S) ?? "potion"].name}." },
            new Tip { id = "tired", times = 3, gap = 240, when = () => low > 4 && PlayerController.QuickHeal(S) == null, done = () => low == 0, say = () => "You are badly hurt, with nothing left to eat. Rest at an inn or a campfire, or buy grapes from a grocer." },
            new Tip { id = "lost", times = 4, gap = 200, when = () => Guide.Length > 20 && (walked > 200 || walked > 90 && Guide.Length > best + 15), done = () => Guide.Showing || walked < 20, say = () => $"Lost? {K("G", "L3")} and arrows show the way." },
            new Tip { id = "row", times = 2, gap = 30, most = 16, when = () => Boat.Current, done = () => !Boat.Current, say = () => $"{K("W A S D", "Left stick")} to row. Beside a shore, {K("E", "A")} to step out." },
            new Tip { id = "night", most = 9, when = () => DayNight.IsNight && Game.I.Zone.outdoors && Game.I.Zone.id != "game", done = () => false, say = () => "It is dark, and stranger things are about. Sleep at an inn or a campfire if you would rather wait for morning." },
            new Tip { id = "rain", most = 8, when = () => Shower.Wet > .5f && !Shower.Snow && !Game.I.Fighting, done = () => false, say = () => "Rain. Fish bite sooner in it, and people go indoors until it passes." },
        };
        static bool Hurt => lead.M.hp < lead.M.MaxHp * .5f && PlayerController.QuickHeal(S) != null;
        static bool Alive => lead && lead.Alive;
        static FieldEnemy Near => lead ? Combat.Foes.Where(f => f && f.Alive && f.Engaged && !f.Broken).OrderBy(f => Combat.Flat(f.transform.position - lead.transform.position).sqrMagnitude).FirstOrDefault() : null;

        /// Why the party most likely fell, and one thing to do about it, on the page that says so. It goes when a button is pressed.
        public static System.Collections.IEnumerator Fell(Transform page)
        {
            S.Count("told_fell", 2); string food = PlayerController.QuickHeal(S), why, icon; var foes = Combat.Foes.Where(f => f && f.Engaged).ToList(); int n = food == null ? 0 : S.Count(food); bool alone = S.party.Count == 1 && !S.Done("s1");
            if (n > 0) { icon = food; why = $"You still had {n} {GameData.Items[food].name}{(n > 1 ? "s" : "")}. {Key("H", "LB + RB")} eats one, even in the middle of a fight."; }
            else if (rolls == 0) { icon = "charm1"; why = Tint($"You never rolled. When the ground turns red, {Key("Space", "B")} takes you out of the way."); }
            else if (alone) { icon = "t_skills"; why = "You were alone. Lyra, in the square at Halewick, would go with you."; }
            else if (food == null) { icon = "potion"; why = "You had nothing left to eat. A grocer sells grapes, and a few of them go a long way."; }
            else { icon = "m_goal"; why = "Getting stronger first may help."; }
            var box = UI.Panel(page, new Rect(460, 560, 1000, 172)); UI.Picture(box, UI.Icon(icon), new Rect(36, 28, 52, 52)); var a = UI.Label(box, why, 28, new Rect(108, 32, 860, 48)); var b = UI.Label(box, $"You will wake at the inn, rested. {Key("Tab", "Start")} and then What next shows how to get stronger.", 26, new Rect(108, 92, 860, 48), TextAlignmentOptions.TopLeft, UI.Dim); foreach (var t in new[] { a, b }) { t.enableWordWrapping = false; t.enableAutoSizing = true; t.fontSizeMin = 17; t.fontSizeMax = t.fontSize; }
            UI.Label(page, UI.K("E  Continue", "A  Continue").Replace("E ", Key("E", "A") + " "), 25, new Rect(660, 968, 600, 40), TextAlignmentOptions.Center, new Color(1, 1, 1, .85f)); UI.TestConfirm = false; for (float t = 0; t < 20 && !(t > .8f && (UI.Confirm || UI.Cancel || UI.Click)); t += Time.unscaledDeltaTime) yield return null;
        }

        /// The next of the first steps, or null.
        static string Want()
        {
            var p = PlayerController.I; if (!p) return null;
            if (!S.Flag("c_walk")) { if (from.HasValue) went += Combat.Flat(p.transform.position - from.Value).magnitude; from = p.transform.position; if (went > 3.5f || S.Q("m1") != null) S.SetFlag("c_walk"); else return $"{K("W A S D", "Left stick")} to walk. Hold {K("Shift", "RB")} to run."; }
            if (!S.Flag("c_talk")) { if (S.Q("m1") != null) S.SetFlag("c_talk"); else return $"Gran's friend Edric is by the boats, with a gold ! over his head. Walk up and press {K("E", "A")}"; }
            if (!S.Flag("c_way")) { if (Guide.Showing || S.Done("m1") || stay > 25) S.SetFlag("c_way"); else if (Guide.Length > 6 && (stay += Time.unscaledDeltaTime) > 0) return $"Not sure where to go? {K("G", "L3")} and arrows show the way."; }
            if (S.Active("m2") && !S.Flag("c_lyra") && !Guide.Pin.HasValue && Game.I.Zone.id == "game") { if (S.Q("s1") != null || S.Party("lyra") != null || (stay += Time.unscaledDeltaTime) > 45) S.SetFlag("c_lyra"); else return "Lyra is close by in the square. Two are safer than one in the forest."; }
            return null;
        }
        static Tip cur; static float shown;
        static bool Ready(Tip t) => t.times > Told(t.id) && (!last.TryGetValue(t.id, out var l) || Time.unscaledTime - l > t.gap) && t.when();
        /// Called every frame that nothing else has the screen.
        public static void Tick()
        {
            if (Practice.I && Practice.I.Running) { Look(); cur = null; Slow(false); Show("", ""); return; } Look(); if (Hints.Value == 0 || !lead || lead.M == null || Combat.Bot) { Slow(false); Show("", ""); return; } bool f = Game.I.Fighting; float t0 = Time.unscaledTime;
            if (cur != null && (cur.done() || t0 - shown > cur.most || cur.fight != f && cur.id != "eat")) { last[cur.id] = t0; cur = null; }
            var first = tips[0]; if (f && cur != first && Ready(first)) { cur = first; shown = t0; S.Count("told_roll", 1); }   // a blow does not wait its turn
            var food = tips[2]; if (f && cur != null && cur != first && cur != food && Ready(food)) { last[cur.id] = t0; cur = food; shown = t0; S.Count("told_eat", 1); }   // nor does a hero who is about to fall
            if (cur == null) { cur = tips.FirstOrDefault(t => (t.fight == f || t.id == "eat") && Ready(t)); if (cur != null) { shown = t0; S.Count("told_" + cur.id, 1); } }
            Slow(cur != null && cur.slow); if (cur != null) Show(cur.id, Tint(cur.say())); else if (!f) { string w = Want(); Show(w == null ? "" : "step" + w.Substring(0, 6), w ?? ""); } else Show("", "");
        }
        /// Time all but stops while the first blows are about to land, so there is time to read and to roll.
        static void Slow(bool on) { if (on && Time.timeScale == 1) { slow = true; Time.timeScale = .05f; } else if (!on && slow) { slow = false; if (Time.timeScale < .5f) Time.timeScale = 1; } }

        // ---------------------------------------------------------------- the line on the screen
        static void Show(string id, string want)
        {
            if (!box) { if (want == "") return; Make(); }
            if (id != nowId) { if (nowId != "" && over <= 0 && now != "") { over = id == "roll" || id == "eat" || !fighting && tips.Any(t => t.fight && t.id == nowId) ? 0 : .7f; if (over > 0) { Sound.Play("confirm", .4f); foreach (var t in inks) t.color = new Color(.65f, .95f, .6f); } } if ((over -= Time.unscaledDeltaTime) <= 0) { nowId = id; now = want; over = 0; g.alpha = 0; if (now != "") Lay(); } }
            else { over = 0; if (want != now) { now = want; if (now != "") Lay(); } }
            box.anchoredPosition = new Vector2(0, UI.Also ? 236 : 184);   // over the second prompt, not on it
            if (box.gameObject.activeSelf != (now != "")) box.gameObject.SetActive(now != ""); g.alpha = Mathf.MoveTowards(g.alpha, now != "" && !Arrival.Showing ? 1 : 0, Time.unscaledDeltaTime * 5);
        }
        static void Lay()
        {
            box.gameObject.SetActive(true);   // letters have no width while they are switched off
            var inner = box.GetChild(0); foreach (Transform c in inner) Object.Destroy(c.gameObject); inks.Clear(); float x = 34; int i = 0; foreach (var part in now.Split('[', ']'))
            {
                bool key = i++ % 2 == 1; if (part.Length == 0) continue; if (key) { var cap = UI.Key(inner, part, new Rect(x, 14, 48, 46), 25); float w = Mathf.Max(48, cap.GetPreferredValues(part).x + 26); UI.Put((RectTransform)cap.transform.parent, new Rect(x, 14, w, 46)); UI.Put(cap.rectTransform, new Rect(0, 2, w, 34)); x += w + 10; }
                else { string s = part.Trim(); if (s.Length == 0) continue; if (s[0] == '.' || s[0] == ',' || s[0] == ':') x -= 6; var t = UI.Label(inner, s, 28, new Rect(x, 17, 1700, 44)); t.enableWordWrapping = false; inks.Add(t); x += t.GetPreferredValues(s, 3000, 0).x + 10; }
            }
            box.sizeDelta = new Vector2(x + 24, 74); box.localScale = Vector3.one * Mathf.Min(1, 1190 / (x + 24));   // a long line stays between the party's bars and the skills
        }
        static void Make() { var inner = UI.Glass(UI.Hud, new Rect(0, 0, 600, 74)); box = (RectTransform)inner.parent; box.name = "Coach"; box.anchorMin = box.anchorMax = box.pivot = new Vector2(.5f, 0); box.anchoredPosition = new Vector2(0, 184); g = box.gameObject.AddComponent<CanvasGroup>(); g.blocksRaycasts = false; nowId = now = ""; }
    }
}
