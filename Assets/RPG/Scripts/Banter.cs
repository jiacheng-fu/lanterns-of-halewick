using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RPG
{
    /// What friends say to each other on the road. It shows in a corner, never stops you, and is said once.
    public static class Banter
    {
        class Bit { public string id, scene; public System.Func<GameState, bool> when; public (string who, string line)[] says; }
        static bool Night => DayNight.IsNight;
        static Bit[] bits => bits_ ??= bits0.Concat(Land.All.SelectMany(l => l.Banter().Select(b => new Bit { id = b.id, scene = l.Id, when = b.when, says = b.says }))).ToArray(); static Bit[] bits_;
        static readonly Bit[] bits0 =
        {
            new Bit { id = "wood", scene = "Whisperwood", says = new[] { ("lyra", "Stay close. This is where I'm least likely to burn you by accident."), ("rowan", "Least likely?") } },
            new Bit { id = "oil", scene = "Whisperwood", when = s => s.Done("m2") && !s.Done("m3"), says = new[] { ("lyra", "Who steals lamp oil and leaves the silver?"), ("rowan", "Somebody who likes the dark.") } },
            new Bit { id = "gran", scene = "game", when = s => s.Done("m1") && s.Party("lyra") != null, says = new[] { ("lyra", "What's she like? Your gran?"), ("rowan", "She once told a storm to wait outside. It did.") } },
            new Bit { id = "seven", scene = "game", when = s => s.Done("m3") && !s.Done("m3b"), says = new[] { ("rowan", "Seven lights. I've only ever kept the one."), ("lyra", "How hard can six more be? Don't answer that.") } },
            new Bit { id = "farm", scene = "Greenhollow", when = s => !s.Done("g3"), says = new[] { ("rowan", "There should be a lamp in this valley. Gran had a drawing of it, hung up in a barn."), ("tobin", "The barn with the enormous crow on it? That barn?") } },
            new Bit { id = "cove", scene = "Saltcove", when = s => !s.Done("c3"), says = new[] { ("rowan", "That tower's dark. It shouldn't be. Not on a coast like this."), ("elise", "Then somebody up there is having a very long night.") } },
            new Bit { id = "fen", scene = "Fenmere", when = s => !s.Done("n1"), says = new[] { ("elise", "So many lights out on the water."), ("rowan", "None of them are warm. A real one, you can feel from here.") } },
            new Bit { id = "sand", scene = "Suncleft", says = new[] { ("tobin", "Who builds a lamp in a desert?"), ("rowan", "Somebody who was thinking about more than ships.") } },
            new Bit { id = "snow", scene = "Frostpeak", says = new[] { ("lyra", "I can't feel my hands. I can't feel my SPELLS."), ("rowan", "There's a fire up here that never goes out. Come on.") } },
            new Bit { id = "rock", when = s => s.Done("i1") && Night && !s.Done("m5"), scene = "game", says = new[] { ("rowan", "Look at it turn. It's the same as ours, stair for stair."), ("elise", "You'll light yours too. I know it.") } },
            new Bit { id = "elise", when = s => s.Party("elise") != null && !s.Done("m5"), says = new[] { ("elise", "I've read about sleep like your gran's. It isn't an illness. It's more like work."), ("rowan", "She'd like that. She never could sit still.") } },
            new Bit { id = "tobin", when = s => s.Party("tobin") != null, says = new[] { ("tobin", "For the record, I came for the money."), ("rowan", "There isn't any money."), ("tobin", "I've noticed.") } },
            new Bit { id = "two", when = s => Tale.Burning >= 2 && !s.Done("m4"), says = new[] { ("rowan", "I dreamed about her again. The woman in red. She was counting."), ("lyra", "Counting what?"), ("rowan", "Us, I think.") } },
            new Bit { id = "four", when = s => Tale.Burning >= 4 && !s.Done("m4"), says = new[] { ("elise", "People leave their shutters open now. Have you noticed?"), ("tobin", "I have. I can see what they're having for supper.") } },
            new Bit { id = "ruins", scene = "Whisperwood", when = s => s.Active("m4"), says = new[] { ("rowan", "She sat at our table. She said the soup was good."), ("elise", "What will you say to her?"), ("rowan", "I'll ask her why. Then we'll see.") } },
            new Bit { id = "last", scene = "Whisperwood", when = s => s.Active("m5"), says = new[] { ("lyra", "Your gran's been holding that shut? On her own? Asleep?"), ("rowan", "I told you about the storm.") } },
            new Bit { id = "after", scene = "game", when = s => s.Done("m5"), says = new[] { ("lyra", "So. The world's saved. Now what?"), ("rowan", "Now I buy a fish. She was quite clear about it.") } },
        };
        static RectTransform box; static CanvasGroup g; static TMP_Text name, text; static Image face; static Bit now; static int at; static float t, rest = 20; static readonly HashSet<string> asked = new HashSet<string>(); static GameState of;
        public static string Said => now != null ? now.id : "";
        public static IEnumerable<string> Gaps() => bits.SelectMany(b => b.says).Select(x => x.who).Distinct().Where(w => !GameData.Members.ContainsKey(w)).Select(w => "no friend " + w);
        public static void Rush() => rest = 0;
        /// One line said right now by a friend, or by Rowan when alone. False while somebody else is speaking.
        public static bool Speak(string id, string line, string who = null) { if (now != null) return false; var s = Game.I.State; if (who == null || s.Party(who) == null) who = s.party.Count > 1 ? s.party[Random.Range(1, s.party.Count)].id : s.party[0].id; now = new Bit { id = id, says = new[] { (who, line) } }; at = 0; Show(); return true; }
        static bool Fits(Bit b, GameState s) => !s.Flag("said_" + b.id) && (b.scene == null || b.scene == SceneManager.GetActiveScene().name) && b.says.All(x => s.Party(x.who) != null) && (b.when == null || b.when(s));
        public static void Tick(float calm)
        {
            var s = Game.I.State; if (of != s) { of = s; now = null; rest = 20; } if (now == null) { if (box && g.alpha > 0) g.alpha = Mathf.Max(0, g.alpha - Time.unscaledDeltaTime * 3); if ((rest -= Time.unscaledDeltaTime) > 0 || calm < 4 || s.party.Count < 2 || !Game.I.Zone.outdoors || Coach.Line != "") return; rest = 1.5f; now = bits.FirstOrDefault(b => Fits(b, s)); if (now == null) return; s.SetFlag("said_" + now.id); at = 0; Show(); }
            t -= Time.unscaledDeltaTime; g.alpha = Mathf.MoveTowards(g.alpha, t > .3f ? 1 : 0, Time.unscaledDeltaTime * 4); if (t > 0) return; if (++at < now.says.Length) Show(); else { now = null; rest = 75; }
        }
        static void Show()
        {
            if (!box) { var inner = UI.Glass(UI.Hud, new Rect(0, 0, 640, 132)); box = (RectTransform)inner.parent; box.name = "Banter"; box.anchorMin = box.anchorMax = box.pivot = Vector2.zero; box.anchoredPosition = new Vector2(40, 74); g = box.gameObject.AddComponent<CanvasGroup>(); g.blocksRaycasts = false; g.alpha = 0; var f = UI.Panel(inner, new Rect(16, 16, 94, 100), true); face = UI.Picture(f, null, new Rect(9, 9, 76, 82)); name = UI.Title(inner, "", 25, new Rect(130, 14, 480, 38)); text = UI.Label(inner, "", 25, new Rect(130, 48, 486, 72)); text.enableAutoSizing = true; text.fontSizeMin = 18; text.fontSizeMax = 26; }
            var (who, line) = now.says[at]; var m = GameData.Members[who]; face.sprite = SpriteBank.Face(m.sprite); face.enabled = true; name.text = m.name; text.text = line; t = 2.2f + line.Length * .055f;
        }
    }
}
