using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// The families of weapons. None means the first one its owner ever had, so older items and saves need nothing new.
    public enum Arms { None, Sword, Great, Spear, Axes, Staff, Wand, Tome, Bow, Cross, Knives, Rod, Bell, Censer }

    /// How a family of weapons fights. The moves themselves are in Arms.cs.
    public class Family
    {
        public Arms arm; public string id, name, who, icon, line, heavy, hold, card; public bool old, melee, magic;
        public float[] time, pow;                         // the chain of plain attacks: how long each takes and how hard it hits
        public float reach, wind, rest, big;              // how far it hits, how long the heavy blow is gathered, how long it takes, how hard it is
        public float pace = .3f, draw = .45f;             // how fast you walk while striking, and while gathering
        public float stand, far = 8.5f, near = 6, close = 4.8f, shoot = 11;   // where a friend with this weapon likes to stand: beside a foe, or how far off
        public float size = 1, edge; public Vector2 grip = new Vector2(.77f, .25f); public int quick, wide, weight;   // held picture; the three marks on the equipment page, out of 5
    }

    /// Every family, what they are called on the screen, and where the new weapons come from.
    public static class Armoury
    {
        static float[] F(params float[] f) => f;
        public static readonly Family[] All =
        {
            new Family { arm = Arms.Sword, id = "sword", old = true, melee = true, name = "Sword", who = "rowan", icon = "sword1", time = F(.32f, .32f, .5f), pow = F(.72f, .72f, 1.25f), reach = 2.2f, wind = .6f, rest = .46f, big = 2.4f, stand = 1.25f, quick = 4, wide = 3, weight = 3, line = "Two cuts and a leaping blow. Good at everything.", heavy = "Driving Cut", hold = "a step forward, and one great cut" },
            new Family { arm = Arms.Great, id = "great", melee = true, name = "Great sword", who = "rowan", icon = "great1", time = F(.62f, .62f, .92f), pow = F(1.32f, 1.32f, 2.35f), reach = 2.9f, wind = .95f, rest = .62f, big = 3.7f, pace = .22f, draw = .3f, stand = 1.6f, size = 1.55f, grip = new Vector2(.84f, .17f), quick = 1, wide = 5, weight = 5, line = "Slow and very wide. Where a foe is weak to it, it takes 2 off the guard.", heavy = "Earthsplitter", hold = "the ground gives way all round, and small blows do not stop you", card = "Slow, wide and heavy. Every blow catches everyone in front of you, and takes 2 off the guard of a foe that is weak to it. Begin early: you cannot hurry it." },
            new Family { arm = Arms.Spear, id = "spear", melee = true, name = "Spear", who = "rowan", icon = "spear1", time = F(.36f, .36f, .54f), pow = F(.74f, .74f, 1.3f), reach = 3.7f, wind = .6f, rest = .46f, big = 2.35f, pace = .4f, draw = .5f, stand = 2.4f, size = 1.75f, grip = new Vector2(.62f, .37f), quick = 3, wide = 4, weight = 2, line = "Long thrusts through everyone in a line. Hits hardest with its point.", heavy = "Long Run", hold = "a run right through them, and out the other side", card = "It reaches further than most claws. Stay at the end of it: the point hurts more than the shaft, and goes through everyone in the line. It pierces, like an arrow." },
            new Family { arm = Arms.Axes, id = "axes", melee = true, name = "Pair of axes", who = "rowan", icon = "axes1", time = F(.24f, .24f, .24f, .44f), pow = F(.45f, .45f, .45f, .98f), reach = 1.9f, wind = .6f, rest = .6f, big = 2.3f, pace = .5f, draw = .6f, stand = .85f, size = .82f, grip = new Vector2(.8f, .2f), quick = 5, wide = 1, weight = 2, line = "Four quick chops, up close. Each hit in a row makes the next one harder.", heavy = "Whirl", hold = "three turns with both axes out", card = "Four quick chops, right up close. Every hit makes the next one harder, up to a quarter more, for as long as you keep hitting. Stop for two seconds and it is gone." },
            new Family { arm = Arms.Staff, id = "staff", old = true, magic = true, name = "Staff", who = "lyra", icon = "staff1", time = F(.42f, .42f, .42f), pow = F(.6f, .6f, .95f), reach = 13.5f, wind = .65f, rest = .46f, big = 1.8f, quick = 3, wide = 3, weight = 2, line = "Three bolts from far away.", heavy = "Great Orb", hold = "a slow orb that rolls through everyone in its way" },
            new Family { arm = Arms.Wand, id = "wand", magic = true, name = "Wand", who = "lyra", icon = "wand2", time = F(.26f, .26f, .26f, .4f), pow = F(.41f, .41f, .41f, .76f), reach = 9, wind = .55f, rest = .5f, big = 1.75f, pace = .62f, draw = .8f, far = 7, near = 5, close = 3.6f, shoot = 8.6f, size = .62f, grip = new Vector2(.84f, .16f), quick = 5, wide = 2, weight = 1, line = "Four quick sparks from nearer by. You can keep walking.", heavy = "Swarm", hold = "six sparks, one after another", card = "Small sparks, very fast. It does not reach as far as a staff, but you can walk while you cast, so keep moving." },
            new Family { arm = Arms.Tome, id = "tome", magic = true, name = "Tome", who = "lyra", icon = "tome2", time = F(.74f, .74f, .95f), pow = F(1.15f, 1.15f, 1.65f), reach = 11, wind = .85f, rest = .6f, big = 2.1f, pace = .22f, draw = .3f, near = 6.5f, close = 5, shoot = 10.6f, size = .9f, grip = new Vector2(.5f, .1f), quick = 1, wide = 4, weight = 3, line = "Slow. Each page goes off under a foe and catches those beside it.", heavy = "Whole Chapter", hold = "every page at once, over a wide circle", card = "Each page goes off right under a foe and catches everyone beside it. It is slow, so read from behind somebody. Every book hits in its own way: fire, ice or light." },
            new Family { arm = Arms.Bow, id = "bow", old = true, name = "Bow", who = "tobin", icon = "bow1", time = F(.36f, .36f, .36f), pow = F(.6f, .6f, .95f), reach = 13.5f, wind = .65f, rest = .46f, big = 2.15f, quick = 4, wide = 3, weight = 2, line = "Three quick arrows from far away.", heavy = "Full Draw", hold = "one arrow, straight through everyone" },
            new Family { arm = Arms.Cross, id = "cross", name = "Crossbow", who = "tobin", icon = "cross2", time = F(.8f, .8f, 1.1f), pow = F(1.5f, 1.5f, 2.25f), reach = 14, wind = .85f, rest = .62f, big = 2.7f, pace = .3f, draw = .4f, far = 9.5f, near = 7, close = 5, shoot = 12, size = 1.05f, grip = new Vector2(.3f, .5f), quick = 1, wide = 5, weight = 4, line = "Slow bolts that go through everyone in a line.", heavy = "Door Knocker", hold = "a bolt that throws back whoever it passes through", card = "Every bolt goes through everyone in its way, so stand where they line up. It takes its time to load. Use that time to move." },
            new Family { arm = Arms.Knives, id = "knives", name = "Throwing knives", who = "tobin", icon = "knives2", time = F(.24f, .24f, .28f, .46f), pow = F(.44f, .44f, .62f, .93f), reach = 6.5f, wind = .5f, rest = .46f, big = 1.95f, pace = .6f, draw = .7f, far = 5.4f, near = 3.8f, close = 2.2f, shoot = 6, size = .5f, edge = .1f, grip = new Vector2(.8f, .2f), quick = 5, wide = 1, weight = 1, line = "One, one, two, then three at once. Close by, and often a critical hit.", heavy = "Parting Gift", hold = "a leap back, and five knives at once", card = "One, one, two, then three at once. They do not fly far, and the last ones spread, so throw them from close by. They stab like a dagger, and find the soft spot more often than arrows do." },
            new Family { arm = Arms.Rod, id = "rod", old = true, magic = true, name = "Rod", who = "elise", icon = "mace1", time = F(.42f, .42f, .42f), pow = F(.6f, .6f, .95f), reach = 13.5f, wind = .7f, rest = .46f, big = 1.6f, quick = 3, wide = 3, weight = 2, line = "Three lights from far away.", heavy = "Raised Light", hold = "light falls on a foe, and mends everyone a little" },
            new Family { arm = Arms.Bell, id = "bell", melee = true, magic = true, name = "Hand bell", who = "elise", icon = "bell2", time = F(.42f, .42f, .68f), pow = F(.76f, .76f, 1.15f), reach = 2.3f, wind = .75f, rest = .6f, big = 1.8f, pace = .35f, draw = .45f, stand = 1.2f, size = .8f, grip = new Vector2(.86f, .14f), quick = 3, wide = 3, weight = 4, line = "Two knocks and a toll. The toll stuns everyone close by for a moment.", heavy = "Great Toll", hold = "a toll that stuns for longer, all around", card = "It is heavy, and it is loud. Every third blow tolls, and foes close by forget what they were doing. Great foes are too big to stun. It uses Elise's magic, and hits like anything blunt." },
            new Family { arm = Arms.Censer, id = "censer", melee = true, magic = true, name = "Censer", who = "elise", icon = "censer2", time = F(.52f, .52f, .8f), pow = F(.8f, .8f, 1.25f), reach = 3, wind = .7f, rest = .56f, big = .85f, pace = .4f, draw = .55f, stand = 1.7f, size = .85f, grip = new Vector2(.5f, 1), quick = 2, wide = 5, weight = 2, line = "Wide swings on a chain. In a fight its light burns foes and mends friends.", heavy = "Spilled Embers", hold = "embers on the ground that go on burning and mending", card = "In a fight a ring of light goes with whoever carries it. Foes inside it burn, and friends inside it mend, a little at a time. So stand in the middle of things." },
        };
        static readonly Family[] by = Enumerable.Range(0, 14).Select(i => All.FirstOrDefault(f => (int)f.arm == i)).ToArray();
        public static Family Of(Arms a) => by[(int)a];
        public static Family Of(ItemDef d) => d == null || d.kind != ItemKind.Weapon ? null : d.arm != Arms.None ? Of(d.arm) : First(d.onlyFor);
        /// The family a hero carries right now.
        public static Family Of(Member m) => m == null ? by[1] : string.IsNullOrEmpty(m.weapon) ? First(m.id) : Of(GameData.Items[m.weapon]);
        static Family First(string who) => by[(int)(who == "lyra" ? Arms.Staff : who == "tobin" ? Arms.Bow : who == "elise" ? Arms.Rod : Arms.Sword)];
        /// The game never tells somebody to give up the kind of weapon they have chosen: "better" means better of the same kind.
        public static bool Same(Member m, ItemDef d) => d.kind != ItemKind.Weapon || Of(m) == Of(d);

        // ---------------------------------------------------------------- words
        /// How the kinds of blows are called wherever a weakness is shown.
        public static string Blow(Element e) => e == Element.Sword ? "Cutting" : e == Element.Bow ? "Piercing" : e == Element.Staff ? "Blunt" : e == Element.Dagger ? "Stabbing" : e.ToString();
        public static string Named(Element e) => e == Element.Staff ? "blunt weapons" : e == Element.Sword ? "swords and axes" : e == Element.Dagger ? "knives" : e == Element.Bow ? "arrows and spears" : e.ToString().ToLower();
        /// One line for the equipment page and the shops.
        public static string Line(ItemDef d) { var f = Of(d); return f == null ? "" : $"{f.line} <color=#FFD680>Hold:</color> {f.hold}."; }
        public static readonly Settings.Entry Holding = new Settings.Entry { key = "holding", name = "Holding attack", help = "Hold the attack button to gather a heavy blow, or to keep swinging. If it keeps swinging, press twice and hold for the heavy blow.", min = 0, max = 1, normal = 0, show = v => v == 0 ? "Heavy blow" : "Keep swinging" };
        /// What to do for a heavy blow, in the words that go after the button.
        public static string How => Holding.Value == 0 ? "Hold it for a heavy blow" : "Press twice and hold for a heavy blow";
        public static Lesson.Card[] Cards => All.Where(f => !f.old).Select(f => new Lesson.Card { id = "arm_" + f.id, group = 1, icon = f.icon, title = f.name, text = f.card, rows = new[] { (f.icon, "Left click", "X", "Hold it: " + f.hold) } })
            .Prepend(new Lesson.Card { id = "heavy", group = 1, icon = "great1", title = "Heavy blows", text = "Hold the attack button instead of tapping it. A ring grows round your feet. When it <color=#FFD680>flashes</color>, let go.", more = "A heavy blow takes 1 off any guard, weak or not, and goes straight through a shield. Being hit stops you, and so does rolling. Let go too early and it is only a plain blow.\nEvery kind of weapon has its own, and its own quick blow straight out of a roll. In the settings you can choose to keep swinging instead.", rows = new[] { ("sword1", "Left click", "X", "Hold, then let go") } }).ToArray();
        /// Asks for the card of whatever somebody has just taken in hand.
        public static void Teach()
        {
            if (!Game.I) return; var s = Game.I.State; foreach (var m in s.party) { var f = Of(m); if (!f.old) Lesson.Want("arm_" + f.id); } if (s.Tally("did_swing") > 11 && s.Tally("did_heavy") == 0) Lesson.Want("heavy");
        }

        // ---------------------------------------------------------------- things
        static ItemDef W(Arms a, string id, string n, int price, Element e, int atk, int mag, string d, string knack = null) => new ItemDef { id = id, name = n, price = price, onlyFor = Of(a).who, element = e, atk = atk, mag = mag, desc = d, kind = ItemKind.Weapon, arm = a, knack = knack };
        const Element Cut = Element.Sword, Prick = Element.Bow, Blunt = Element.Staff, Stab = Element.Dagger, Glow = Element.Light;
        static IEnumerable<ItemDef> Wares()
        {
            yield return W(Arms.Great, "great1", "Bargeman's Blade", 60, Cut, 4, 0, "Made for ropes as thick as your arm.");
            yield return W(Arms.Great, "greatbar", "Toll Bar", 420, Cut, 14, 0, "It kept the Greenhollow road shut until you came. A foe whose guard is broken takes a fifth more from it.", "breaker");
            yield return W(Arms.Great, "great3", "Dune Splitter", 640, Cut, 21, 2, "The smith who made it needed three friends to carry it out.");
            yield return W(Arms.Great, "great4", "The Long Winter", 1950, Cut, 34, 4, "Nobody hurries with it. Nobody has to.");
            yield return W(Arms.Spear, "spear1", "Boat Hook", 45, Prick, 4, 0, "For boats, mostly.");
            yield return W(Arms.Spear, "spear2", "Watch Pike", 230, Prick, 11, 0, "The harbour guard leans on these. You could also use it.");
            yield return W(Arms.Spear, "spearfork", "Eel Fork", 520, Prick, 16, 3, "Tam's second best, still cold from the tide. Foes it hits move slowly for a moment.", "chill");
            yield return W(Arms.Spear, "spear4", "Frostpeak Lance", 1900, Prick, 34, 6, "The ribbon tells you where the wind is. The rest tells everyone else.");
            yield return W(Arms.Axes, "axes1", "Kindling Pair", 50, Cut, 4, 0, "One for each hand. The logs never stood a chance.");
            yield return W(Arms.Axes, "axescrow", "Crow and Rook", 460, Cut, 13, 0, "Black as their names. The last blow of a row gives back 2 more SP.", "sp");
            yield return W(Arms.Axes, "axes3", "Salt Hatchets", 620, Cut, 21, 0, "White along the edge. That is not frost.");
            yield return W(Arms.Axes, "axes4", "Drift and Thaw", 1900, Cut, 34, 5, "One is always a little warmer than the other.");
            yield return W(Arms.Wand, "wand2", "Hazel Switch", 220, Blunt, 3, 13, "Cut green, in a hurry. It still has a leaf.");
            yield return W(Arms.Wand, "wand3", "Glasspoint", 620, Blunt, 4, 24, "Blown by the same hands as the harbour lamps.");
            yield return W(Arms.Wand, "wandicicle", "Icicle's Cousin", 980, Element.Ice, 5, 27, "It never melts. Its sparks are ice, and slow whatever they hit.", "chill");
            yield return W(Arms.Wand, "wand4", "Comet's Tail", 1900, Blunt, 7, 38, "The rest of it is still up there, going round.");
            yield return W(Arms.Tome, "tome2", "Almanac of Small Fires", 250, Element.Fire, 2, 13, "When to light them, when not to, and what to say afterwards.");
            yield return W(Arms.Tome, "tome3", "A Winter at Sea", 650, Element.Ice, 3, 24, "Mostly weather. The weather gets out.");
            yield return W(Arms.Tome, "tomebuild", "The Builders' Book", 1300, Glow, 5, 31, "How to make a stair that lasts a thousand years. Every page that hits a foe mends the party a little.", "mend");
            yield return W(Arms.Tome, "tome4", "The Last Chapter", 1950, Glow, 6, 38, "Do not read it first.");
            yield return W(Arms.Cross, "cross2", "Customs Crossbow", 250, Prick, 13, 0, "It says CONFISCATED on the side. Three times, in three hands.");
            yield return W(Arms.Cross, "crosstooth", "Old Hunger's Tooth", 760, Prick, 24, 3, "Strung with something you would rather not ask about. Its bolts drag foes towards you.", "pull");
            yield return W(Arms.Cross, "cross3", "Dune Arbalest", 650, Prick, 23, 0, "Made to stop camels. It has never stopped a camel, out of respect.");
            yield return W(Arms.Cross, "cross4", "Drakeward", 1950, Prick, 37, 4, "The bolts are ordinary. The crossbow is not.");
            yield return W(Arms.Knives, "knives2", "Market Set", 220, Stab, 13, 0, "Six for the price of five. The sixth is in Tobin's boot.");
            yield return W(Arms.Knives, "knives3", "Viper's Teeth", 630, Stab, 23, 2, "Do not hold them that way. No, not that way either.");
            yield return W(Arms.Knives, "knivesfive", "Five Regrets", 1000, Stab, 26, 2, "Each has a name on it, and none of the names is his. More hits are critical.", "crit");
            yield return W(Arms.Knives, "knives4", "Snowmelt", 1900, Stab, 37, 5, "They are gone before anyone finds them.");
            yield return W(Arms.Bell, "bell2", "Shepherd's Bell", 230, Blunt, 5, 12, "Sheep come. Everything else goes.");
            yield return W(Arms.Bell, "bellmire", "Grimsel's Little Bell", 900, Blunt, 9, 25, "He kept it beside the big one, for company. Its toll mends everyone near you a little.", "mend");
            yield return W(Arms.Bell, "bell4", "Avalanche Bell", 1900, Blunt, 13, 36, "There is a sign beside it that says not to.");
            yield return W(Arms.Bell, "bellsnuff", "The Douter's Snuffer", 2100, Blunt, 12, 38, "It put out every candle in the parish. Foes stay stunned twice as long.", "stun");
            yield return W(Arms.Censer, "censer2", "Chapel Censer", 240, Glow, 4, 12, "On loan. Nobody has said for how long.");
            yield return W(Arms.Censer, "censer3", "Pilgrim's Ember", 640, Glow, 7, 23, "It was lit once, a long way from here, and carried ever since.");
            yield return W(Arms.Censer, "censerthirst", "The Thirsty Lamp", 860, Glow, 7, 24, "It drinks a little of whatever it burns, and gives it to whoever holds it.", "drink");
            yield return W(Arms.Censer, "censer4", "Northern Light", 1900, Glow, 11, 36, "Green, then gold, then something there is no word for.");
        }
        /// Finished quests that give one of a kind, and the chests that have something more in them than they used to.
        public static readonly Dictionary<string, string> Rewards = new Dictionary<string, string> { { "e2", "greatbar" }, { "g3", "axescrow" }, { "c1", "spearfork" }, { "c4", "crosstooth" }, { "f1", "wandicicle" }, { "n4", "bellmire" }, { "d4", "censerthirst" }, { "l3", "knivesfive" }, { "r3", "tomebuild" }, { "h14", "bellsnuff" } };
        static readonly Dictionary<string, string> chests = new Dictionary<string, string> { { "town1", "axes1" }, { "wood1", "wand2" }, { "wood5", "bell2" }, { "farm1", "spear2" }, { "farm2", "knives2" }, { "coast2", "wand3" }, { "coast5", "axes3" }, { "dune2", "great3" }, { "fen2", "tome3" }, { "stair3", "cross4" }, { "hollin5", "knives4" } };
        static readonly (string shop, string[] more)[] stock =
        {
            ("smith", new[] { "great1", "spear1", "axes1", "spear2", "wand2", "tome2", "cross2", "knives2", "bell2", "censer2" }), ("pedlar", new[] { "wand2", "knives2", "censer2" }), ("dairy", new[] { "cross2", "spear2" }), ("trader", new[] { "axes3", "wand3", "knives3", "censer3" }),
            ("dunesmith", new[] { "great3", "cross3", "tome3", "censer3" }), ("fensmith", new[] { "axes3", "great3", "knives3", "tome3" }), ("smith2", new[] { "great4", "spear4", "axes4", "wand4", "tome4", "cross4", "knives4", "bell4", "censer4" })
        };
        /// Puts the new weapons into the world. Called once, after everything else has been written down.
        public static void Open()
        {
            foreach (var d in Wares()) GameData.Items[d.id] = d; foreach (var (shop, more) in stock) { var n = GameData.Npcs[shop]; n.shop = n.shop.Concat(more).ToArray(); } foreach (var q in GameData.Quests) if (Rewards.TryGetValue(q.id, out var r)) q.items = q.items.Append(r).ToArray();
        }
        /// What else is in a chest.
        public static string Extra(string flag) => flag != null && chests.TryGetValue(flag, out var i) ? i : null;
        /// A save from before these weapons: whoever has already done the deed gets what it pays now, once.
        public static void Owed(GameState s, bool fresh) { if (s.Flag("arms_owed")) return; s.SetFlag("arms_owed"); if (!fresh) foreach (var r in Rewards) if (s.Done(r.Key)) s.Add(r.Value); }
    }
}
