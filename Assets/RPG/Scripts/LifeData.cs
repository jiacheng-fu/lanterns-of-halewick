using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    public class FishDef { public string id, name; public string[] zones; public int min, max; public float hard; public bool night; public int price; }
    public class Recipe { public string id; public (string item, int n)[] needs; }
    public class BoonDef { public string id, name, line; public Color color; }

    /// What fills the country between the stories: wandering creatures, camps and nests, fish, wild food, meals and blessings.
    public static partial class GameData
    {
        static ItemDef Meal(string id, string n, int price, string d, int hp, int sp, string boon) => new ItemDef { id = id, name = n, price = price, desc = d, kind = ItemKind.Consumable, hp = hp, sp = sp, boon = boon };

        public static readonly FishDef[] Fish =
        {
            F("f_herring", "Silver Herring", 14, 18, 34, .25f, false, "game", "Saltcove"), F("f_mackerel", "Harbour Mackerel", 24, 25, 52, .45f, false, "game", "Saltcove"), F("f_moon", "Moon Bream", 70, 30, 66, .75f, true, "game", "Saltcove"),
            F("f_snapper", "Coral Snapper", 40, 28, 70, .6f, false, "Saltcove"), F("f_ray", "Sand Ray", 52, 40, 95, .7f, false, "Saltcove"),
            F("f_perch", "Mossy Perch", 16, 14, 38, .3f, false, "Whisperwood", "Greenhollow", "Fenmere"), F("f_tench", "Golden Tench", 46, 24, 58, .65f, false, "Whisperwood", "Greenhollow"), F("f_carp", "Pond Carp", 22, 30, 78, .4f, false, "Greenhollow", "Suncleft"),
            F("f_catfish", "Oasis Catfish", 38, 45, 120, .6f, true, "Suncleft"), F("f_sunscale", "Sunscale", 64, 20, 44, .8f, false, "Suncleft"),
            F("f_eel", "Fen Eel", 34, 50, 110, .55f, false, "Fenmere"), F("f_pike", "Reed Pike", 44, 48, 118, .7f, false, "Fenmere", "Whisperwood"), F("f_lantern", "Lantern Fish", 88, 12, 30, .85f, true, "Fenmere", "Whisperwood"),
            F("f_char", "Ice Char", 36, 26, 64, .55f, false, "Frostpeak"),
        };
        static FishDef F(string id, string n, int price, int min, int max, float hard, bool night, params string[] zones) => new FishDef { id = id, name = n, price = price, min = min, max = max, hard = hard, night = night, zones = zones };

        /// "fish" stands for any fish at all.
        public static readonly Recipe[] Recipes =
        {
            new Recipe { id = "c_fish", needs = new[] { ("fish", 1) } }, new Recipe { id = "c_skewer", needs = new[] { ("cap", 1), ("w_carrot", 1), ("w_nut", 1) } }, new Recipe { id = "c_chowder", needs = new[] { ("fish", 2), ("w_carrot", 1), ("cap", 1) } },
            new Recipe { id = "c_pie", needs = new[] { ("w_berry", 3), ("w_nut", 1) } }, new Recipe { id = "c_tea", needs = new[] { ("herb", 1), ("w_berry", 1) } }, new Recipe { id = "c_cake", needs = new[] { ("w_date", 2), ("w_nut", 1) } },
        };

        public static readonly BoonDef[] Boons =
        {
            new BoonDef { id = "might", name = "Might", line = "Your blows land harder.", color = new Color(1, .5f, .35f) }, new BoonDef { id = "ward", name = "Shelter", line = "You take less harm.", color = new Color(.55f, .8f, 1) }, new BoonDef { id = "haste", name = "Swiftness", line = "Your feet are light.", color = new Color(.7f, 1, .7f) },
            new BoonDef { id = "fortune", name = "Fortune", line = "More gold, and better finds.", color = new Color(1, .85f, .4f) }, new BoonDef { id = "wisdom", name = "Wisdom", line = "You learn more from every fight.", color = new Color(.8f, .65f, 1) }, new BoonDef { id = "vigour", name = "Vigour", line = "Your wounds close by themselves.", color = new Color(.55f, 1, .7f) },
        };
        public static BoonDef Boon(string id) => Boons.First(b => b.id == id);

        // ---------------------------------------------------------------- creatures
        /// What a common enemy of each kind of country is like. Creatures that turn up in several places are fitted to it.
        static readonly (float hp, float atk, float def, float xp, float gold, float spd)[] Level = { (62, 14, 4, 16, 10, 8), (150, 26, 8, 25, 19, 10), (420, 47, 15, 85, 42, 12), (165, 28, 8, 28, 21, 10), (330, 41, 14, 60, 38, 11), (560, 64, 18, 130, 68, 15), (640, 51, 16, 90, 58, 14), (520, 45, 14, 72, 42, 11) };
        /// The same creature as it is found in another part of the country.
        public static EnemyDef Fit(string id, int tier)
        {
            var e = Enemies[id]; if (e.tier < 0 || e.tier == tier || tier < 0 || tier >= Level.Length) return e; var a = Level[e.tier]; var b = Level[tier]; var c = e.Copy(); int S(int v, float x, float y) => Mathf.Max(1, Mathf.RoundToInt(v * y / x));
            c.hp = S(e.hp, a.hp, b.hp); c.atk = S(e.atk, a.atk, b.atk); c.mag = S(e.mag, a.atk, b.atk); c.def = S(e.def, a.def, b.def); c.xp = S(e.xp, a.xp, b.xp); c.gold = S(e.gold, a.gold, b.gold); c.tier = tier; return c;
        }
        public static readonly string[] Traits = { "Swift", "Stoneclad", "Ember", "Splitting", "Bloodfed", "Storm" };
        public static Color TraitColor(string t) => t == "Swift" ? new Color(.6f, 1, .8f) : t == "Stoneclad" ? new Color(.75f, .75f, .85f) : t == "Ember" ? new Color(1, .62f, .42f) : t == "Splitting" ? new Color(.75f, 1, .5f) : t == "Bloodfed" ? new Color(1, .5f, .55f) : new Color(.78f, .68f, 1);
        /// A leader among its kind: larger, tougher, richer, and with a trick of its own.
        public static EnemyDef Champion(EnemyDef e, string trait, string name = null, float tough = 3)
        {
            var c = e.Copy(); c.champ = true; c.trait = trait; c.name = name ?? $"{trait} {e.name}"; c.hp = Mathf.RoundToInt(e.hp * tough * (trait == "Splitting" ? .8f : 1)); c.atk = Mathf.RoundToInt(e.atk * 1.12f); c.mag = Mathf.RoundToInt(e.mag * 1.12f); c.shield = e.shield + (trait == "Stoneclad" ? 4 : 2); c.height = Mathf.Min(3.4f, e.height * 1.4f); c.xp = e.xp * 4; c.gold = e.gold * 4; c.dropChance = 1;
            if (trait == "Swift") c.spd = e.spd + 8; if (trait == "Stoneclad") c.def = Mathf.RoundToInt(e.def * 1.5f + 2); c.tint = (e.tint == default ? Color.white : e.tint) * TraitColor(trait); return c;
        }

        /// One old beast in each kind of country, met by chance and not soon again.
        public static readonly (string foe, string trait, string name, int level, float tough)[] Legends = { ("slime", "Splitting", "The Duke of Puddles", 3, 9), ("spider", "Swift", "Long Agnes", 5, 22), ("skeleton", "Bloodfed", "Sir Nobody", 8, 10), ("jack", "Ember", "The Harvest King", 6, 30), ("octo", "Storm", "Nine Arms", 8, 18), ("icegolem", "Stoneclad", "The Hill That Walks", 12, 9), ("scorpion", "Bloodfed", "The Amber Queen", 10, 14), ("bogman", "Storm", "Drowned Jack", 9, 12) };
        public static EnemyDef Legend(int tier) { var l = Legends[tier]; var e = Champion(Fit(l.foe, tier), l.trait, l.name, l.tough); e.height = Mathf.Min(4.2f, e.height * 1.3f); e.shield += 2; e.xp *= 2; e.gold *= 2; return e; }

        /// Seen only after dark, by kind of country.
        public static readonly string[][][] Nights =
        {
            new[] { new[] { "shade" }, new[] { "shade", "wasp" } }, new[] { new[] { "shade", "shade" }, new[] { "shade", "spider" } }, new[] { new[] { "horror" }, new[] { "hood", "shade" }, new[] { "shade", "skeleton", "skeleton" } }, new[] { new[] { "shade", "shade" }, new[] { "jack", "shade", "jack" } },
            new[] { new[] { "shade", "shade" }, new[] { "horror" } }, new[] { new[] { "horror" }, new[] { "shade", "shade", "imp" } }, new[] { new[] { "shade", "shade" }, new[] { "horror" } }, new[] { new[] { "wisp", "wisp", "wisp" }, new[] { "shade", "bogman" }, new[] { "horror" } },
        };
        /// Who sits round the fire in a camp. The first one leads.
        public static readonly string[][][] Camps =
        {
            new[] { new[] { "robber", "puff", "robber" } }, new[] { new[] { "shaman", "goblin", "goblin", "goblin" }, new[] { "robber", "robber", "stump" } }, new[] { new[] { "hood", "skeleton", "skeleton", "cultist" }, new[] { "knight", "goblin", "goblin", "shaman" } }, new[] { new[] { "robber", "robber", "robber" }, new[] { "robber", "goblin", "jack" } },
            new[] { new[] { "corsair", "corsair", "corsair" }, new[] { "corsair", "octo", "corsair" } }, new[] { new[] { "harpy", "imp", "imp" }, new[] { "wyrm", "imp", "imp" } }, new[] { new[] { "brigand", "brigand", "brigand" }, new[] { "brigand", "viper", "brigand" } }, new[] { new[] { "bogman", "bogling", "bogling", "bogling" }, new[] { "hood", "mudling", "bogling" } },
        };
        /// The mother of a nest, the young she calls, and what people call her.
        public static readonly (string mother, string young, string name)[] Nests = { ("mushroom", "puff", "Old Mother Redcap"), ("spider", "spider", "The Broodmother"), ("eye", "eye", "The Many-Eyed"), ("jack", "sprout", "Mother Gourd"), ("octo", "octo", "The Tide Brood"), ("icegolem", "imp", "The Rime Heart"), ("scorpion", "scorpion", "The Well Matron"), ("leech", "leech", "The Bloated One") };
        /// Beasts with a price on their heads.
        public static readonly (string foe, string trait, string name)[][] Wanted =
        {
            new[] { ("slime", "Splitting", "Old Jellyback"), ("wasp", "Swift", "The Tax Collector"), ("robber", "Swift", "Light-Fingered Nan") }, new[] { ("goblin", "Bloodfed", "Grin the Biter"), ("spider", "Swift", "Eightpenny"), ("snapper", "Ember", "The Hungry Rose") }, new[] { ("skeleton", "Stoneclad", "The Late Sergeant"), ("cultist", "Storm", "Brother Ashmouth"), ("knight", "Stoneclad", "Sir Dented") },
            new[] { ("jack", "Ember", "Lantern Tom"), ("robber", "Bloodfed", "Red Kerchief"), ("sporeling", "Splitting", "Uncle Damp") }, new[] { ("serpent", "Storm", "The Undertaker"), ("corsair", "Swift", "Quick Marrow"), ("octo", "Bloodfed", "Eight-Handed Jim") }, new[] { ("drake", "Storm", "Whitewing"), ("harpy", "Swift", "The Widow of the Pass"), ("icegolem", "Stoneclad", "Grandfather Glacier") },
            new[] { ("stalker", "Bloodfed", "The Noon Shadow"), ("brigand", "Ember", "Cinder Hassan"), ("viper", "Swift", "Needlework") }, new[] { ("bogman", "Stoneclad", "The First Peatcutter"), ("wisp", "Storm", "Aunt Candle"), ("mudling", "Splitting", "Lord Puddle") },
        };
        public static readonly string[] Lands = { "the hills and the outer wood", "the deep Whisperwood", "the old ruins", "Greenhollow", "the Saltcove shore", "the Frostpeak slopes", "the Suncleft dunes", "the Fenmere" };

        static void Life()
        {
            void I(ItemDef i) => Items[i.id] = i; foreach (var f in Fish) I(Mat(f.id, f.name, f.price, "A fresh catch. Cook it over a fire, or sell it."));
            I(Mat("w_berry", "Brambleberries", 6, "Sweet, sharp and staining.")); I(Mat("w_nut", "Hazelnuts", 6, "The squirrels will want a word.")); I(Mat("w_carrot", "Wild Carrot", 7, "Crooked and honest.")); I(Mat("w_date", "Desert Dates", 12, "Sticky enough to mend a boot.")); I(Mat("w_ore", "Iron Ore", 38, "Smiths always want more.")); I(Mat("w_quartz", "Frost Quartz", 60, "Hums in the cold.")); I(Mat("w_shell", "Banded Shell", 16, "Hold it to your ear. It is mostly gossip."));
            I(Mat("oldmap", "Torn Treasure Map", 0, "Somebody marked a spot, then thought better of coming back. The cross is on your map.", ItemKind.Key));
            I(Meal("c_fish", "Grilled Fish", 40, "Crisp skin, a little smoke. Restores 140 HP.", 140, 0, "vigour")); I(Meal("c_skewer", "Forager's Skewer", 45, "Whatever the hedge had. Restores 90 HP and 15 SP.", 90, 15, "might")); I(Meal("c_chowder", "Harbour Chowder", 90, "Thick enough to stand a spoon in. Restores 240 HP and 20 SP.", 240, 20, "ward")); I(Meal("c_pie", "Bramble Pie", 50, "Best eaten running. Restores 110 HP.", 110, 0, "haste")); I(Meal("c_tea", "Moonherb Tea", 60, "Clears the head. Restores 45 SP.", 0, 45, "wisdom")); I(Meal("c_cake", "Date Cake", 70, "They say it is lucky. Restores 130 HP and 10 SP.", 130, 10, "fortune"));

            void E(EnemyDef e, int tier, string walk, float height, string voice, string style, Color shot = default, float fill = 1, float foot = 0) { e.tier = tier; e.walk = walk; e.height = height; e.voice = voice; e.style = style; e.shot = shot; e.fill = fill; e.foot = foot; Enemies[e.id] = e; } Color C(float r, float g, float b) => new Color(r, g, b);
            E(Foe("puff", "Hopping Puff", "@Poprigunchik-01", 34, 15, 8, 2, 12, 1, 11, 7, W(Element.Bow, Element.Fire, Element.Sword), "w_berry", .3f), 0, "Poprigunchik-01", .62f, "m_slime", "burst", C(1, .8f, .9f), .4f, .04f);
            E(Foe("robber", "Masked Robber", "@Mask-M-01", 96, 17, 6, 5, 12, 3, 24, 24, W(Element.Staff, Element.Ice, Element.Sword), "potion", .35f, "Cheap Shot", 1.4f), 0, "Mask-M-01", 1.6f, "m_goblin", "leap", C(.9f, .3f, .35f));
            E(Foe("shade", "Lost Shade", "@Cultist-01", 66, 8, 15, 3, 12, 2, 22, 13, W(Element.Light, Element.Fire), "ether", .2f, "Cold Hands", 1.3f), 0, "Cultist-01", 1.6f, "m_shade", "blink", C(.55f, .65f, 1)); Enemies["shade"].tint = new Color(.62f, .7f, 1.05f, .82f);
            E(Foe("snapper", "Snapdragon", "@Flower-01", 190, 28, 14, 8, 6, 3, 30, 20, W(Element.Fire, Element.Sword), "herb", .4f, "Snap Shut", 1.5f), 1, "Flower-01", 1.75f, "m_beast", "lob", C(.85f, .35f, .6f)); Enemies["snapper"].rooted = true;
            E(Foe("stump", "Walking Stump", "@Shrump-01", 175, 27, 6, 11, 8, 3, 28, 18, W(Element.Fire, Element.Staff), "w_nut", .6f), 1, "Shrump-01", .85f, "m_giant", "burrow", C(.7f, .5f, .3f), .46f);
            E(Foe("sprout", "Grass Sprite", "@GrassSpirit-01", 120, 12, 25, 6, 11, 2, 22, 15, W(Element.Fire, Element.Ice), "herb", .35f, "Thistle Rain", 1.2f), 3, "GrassSpirit-01", 1.15f, "m_slime", "mend", C(.7f, 1, .4f), .82f);
            E(Foe("hood", "Hooded Watcher", "@Cultist-01", 400, 20, 49, 13, 13, 3, 92, 50, W(Element.Light, Element.Sword), "ether", .45f, "Blue Flame", 1.5f), 2, "Cultist-01", 1.7f, "m_shade", "blink", C(.4f, .7f, 1));
            E(Foe("corsair", "Corsair", "@Pirate-F-01", 380, 44, 14, 13, 14, 3, 70, 56, W(Element.Staff, Element.Fire, Element.Bow), "hipotion", .25f, "Boarding Leap", 1.4f), 4, "Pirate-F-01", 1.6f, "m_goblin", "leap", C(1, .7f, .3f));
            E(Foe("horror", "Night Horror", "horror", 900, 56, 30, 16, 11, 5, 190, 90, W(Element.Light, Element.Fire, Element.Bow), "core", .4f, "Howl", 1.4f, true), 2, null, 2.4f, "m_giant", "leap", C(.6f, .4f, 1));
            E(Foe("wyrm", "Storm Wyrm", "wyrm", 900, 60, 66, 21, 14, 4, 230, 130, W(Element.Ice, Element.Bow, Element.Staff), "scale", .5f, "Forked Sky", 1.3f, true), 5, null, 2.5f, "m_beast", "lob", C(.7f, .85f, 1));
            E(Foe("thief", "Purse Goblin", "goblin", 130, 14, 6, 6, 18, 2, 30, 160, W(Element.Bow, Element.Ice), "oldmap", .5f), 0, null, 1.2f, "m_goblin", "thief"); Enemies["thief"].tint = C(1.25f, 1.05f, .5f);
            void Way(string style, params string[] ids) { foreach (var i in ids) Enemies[i].style = style; }
            Way("orbit", "wasp"); Way("leap", "spider", "goblin", "stalker"); Way("mend", "shaman"); Way("guard", "knight", "mudling"); Way("lob", "jack", "octo", "mushroom"); Way("blink", "cultist", "wisp"); Way("burrow", "scorpion", "leech"); Enemies["slime"].split = true;
            void Place(string where, params string[] ids) { foreach (var i in ids) Enemies[i].place = where; } Place("Camps by the road", "robber"); Place("Anywhere, after dark", "shade", "horror"); Place("The Whisperwood", "puff", "snapper", "stump"); Place("Greenhollow", "sprout"); Place("The old ruins", "hood"); Place("Saltcove", "corsair"); Place("Frostpeak", "wyrm"); Place("Wherever you have gold", "thief");
            void More(int tier, params string[][] g) => Encounters[tier] = Encounters[tier].Concat(g).ToArray();
            More(0, new[] { "puff", "puff" }, new[] { "slime", "slime", "puff" }); More(1, new[] { "snapper", "wasp" }, new[] { "stump", "stump" }, new[] { "goblin", "goblin", "stump" }); More(2, new[] { "hood", "skeleton" }, new[] { "hood", "eye" }); More(3, new[] { "sprout", "jack" }, new[] { "snapper", "sprout" }, new[] { "puff", "puff", "sprout" }); More(4, new[] { "corsair", "corsair" }, new[] { "octo", "corsair" }); More(5, new[] { "wyrm" }, new[] { "imp", "imp", "harpy" }); More(6, new[] { "scorpion", "scorpion", "scorpion" }, new[] { "brigand", "viper" }); More(7, new[] { "stump", "bogling" }, new[] { "snapper", "leech" });
        }
    }
}
