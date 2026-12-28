using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Very old broadleaf forest over the walls of a fallen abbey, and in the one clearing that people have kept open, the goblins who walked out on Grukk.
    /// The story: there was red gold in the Whisperwood camp and nothing to eat. A handful of goblins resigned. Old Perrin, the last beekeeper of Skepley, took them in, and died in the winter. They are trying to go on as he did.
    public class LandTangle : Land
    {
        public override string Id => "Tanglewood"; public override string Title => "The Tanglewood"; public override string About => "Old forest and older walls, and somebody is keeping bees.";
        public override string Battle => "battle_tangle"; public override string Dress => "tangle"; public override string Cuts => "F-003 F-004 M-002 M-006 M-009"; public override string Lead => "Adult-M-006";
        public override string[] Players => new[] { "Child-F-002d~tangle5", "Child-M-001~tangle5", "Child-F-b~tangle5", "Child-M-002~tangle5" };
        public override string[] Stranded => new[] { "Adult-M-002d~tangle5", "Adult-F-004~tangle5" };
        public override (string birds, string ground, string air, string night) Wildlife => ("robin bluetit crow", "squirrel rabbit hare", "butterfly1 butterfly2 butterfly3", "rabbit hare");
        public override string[][] Talk => new[]
        {
            new[] { "Don't swat it.", "It's on my nose.", "Then breathe out. Slowly." }, new[] { "Honey's dark this year.", "It's the ivy.", "It's always the ivy." }, new[] { "Did you hear the bell last night?", "There isn't a bell.", "I know." }, new[] { "That root wasn't there yesterday.", "They say that every day.", "And every day it wasn't." }
        };
        public override (float hp, float atk, float def, float xp, float gold, float spd) Level => (290, 37, 12, 52, 33, 11);
        public override int Purse => 90;
        public override string[][] Foes => new[] { new[] { "ramson", "ramson", "ramson" }, new[] { "mossboar" }, new[] { "robberbee", "robberbee" }, new[] { "crosscap", "ramson" }, new[] { "crosscap", "crosscap" }, new[] { "mossboar", "ramson" }, new[] { "robberbee", "crosscap" } };
        public override string[][] Nights => new[] { new[] { "owl", "owl" }, new[] { "sister" }, new[] { "owl", "ramson" }, new[] { "sister", "crosscap" } };
        public override string[][] Camps => new[] { new[] { "robber", "robber" }, new[] { "crosscap", "ramson", "ramson" }, new[] { "crosscap", "crosscap" } };
        public override (string mother, string young, string name) Nest => ("robberqueen", "robberbee", "Her Stickiness");
        public override (string foe, string trait, string name, int level, float tough) Legend => ("mossboar", "Stoneclad", "The Boar of Saint Ambry", 8, 9);
        public override (string foe, string trait, string name)[] Wanted => new[] { ("mossboar", "Swift", "Truffle"), ("crosscap", "Stoneclad", "The Prior"), ("robberbee", "Swift", "Lady Pinchwax") };

        public override IEnumerable<Lesson.Card> Lessons()
        {
            yield return new Lesson.Card { id = "honey", group = 3, icon = "honeypot", title = "Throwing honey", text = "Whatever eats will leave you alone and come to it. In an <color=#FFD680>open bramble</color> it is caught fast, with its guard broken. The ring shows where the pot will land.", rows = new[] { ("honeypot", "B", "LB + Back", "Throw a pot of honey where you point") }, more = "Two beasts at one pot fight over it. Every hit you land takes some of their patience. A bramble needs a while to open again. Ghosts and stones are not hungry, and most great foes have their minds on you.\nMore pots: on the shelf in Skepley, or cooked over any fire from two berries and a nut." };
        }
        public override IEnumerable<ItemDef> Items()
        {
            ItemDef I(string id, string n, int price, ItemKind k, string d) => new ItemDef { id = id, name = n, price = price, kind = k, desc = d };
            yield return I("honeypot", "Goblin Honey", 0, ItemKind.Material, "Berries, nuts and no questions. Throw it, and whatever eats comes to eat it. Two at one pot will fight over it. Better still in a snapping bramble.");
            yield return I("burr", "Bramble Burr", 0, ItemKind.Key, "It let go of the beast. It has not let go of your sleeve."); yield return I("loaf", "A Loaf for Skepley", 0, ItemKind.Key, "Still warm. It smells of a kitchen where people shout kindly.");
            yield return I("rent", "The Rent", 0, ItemKind.Key, "Two beeswax candles, one for each winter. Mudge has tied a thread round them, so they do not get lonely."); yield return I(TangleAltar.Paid, "The Rent, Paid", 0, ItemKind.Key, "The thread the candles were tied with. It smells of honey and smoke.");
            yield return I("swarm", "A Swarm, Told", 0, ItemKind.Key, "They have been told, and they have settled. They weigh less than you would think.");
            yield return I("wax", "Robbed Wax", 20, ItemKind.Material, "Somebody else's comb, chewed twice. Chandlers buy it.");
            var h = I("comb", "Honey in the Comb", 65, ItemKind.Consumable, "Restores 140 HP and 15 SP. Chew it, do not ask."); h.hp = 140; h.sp = 15; yield return h;
            var p = I("pip", "Sour Pip", 900, ItemKind.Charm, "Max HP +60, Defence +6. It disapproves of you."); p.hp = 60; p.def = 6; yield return p;
            var r = I("ambry", "Saint Ambry's Thimble", 900, ItemKind.Charm, "Magic +8, Max SP +20. For sewing up bees, or people."); r.mag = 8; r.sp = 20; yield return r;
        }

        public override IEnumerable<EnemyDef> Enemies()
        {
            EnemyDef F(string id, string n, int hp, int atk, int mag, int def, int spd, int sh, int xp, int gold, Element[] weak, string drop, float ch, string sp, float pw, float tall, string voice, string style, Color shot = default) =>
                new EnemyDef { id = id, name = n, sprite = id, hp = hp, atk = atk, mag = mag, def = def, spd = spd, shield = sh, xp = xp, gold = gold, weak = weak, drop = drop, dropChance = ch, special = sp, specialPower = pw, height = tall, voice = voice, style = style, shot = shot };
            yield return F("ramson", "Rude Ramson", 250, 34, 20, 9, 11, 3, 40, 24, W(Element.Fire, Element.Sword, Element.Ice), "herb", .4f, "Breathe On", 1.4f, 1.25f, "v_ramson", "burst", C(.75f, .95f, .5f));
            yield return F("mossboar", "Moss Boar", 480, 42, 8, 15, 11, 4, 66, 38, W(Element.Bow, Element.Fire), "bone", .5f, "Heavy Lunge", 1.45f, 1.5f, "v_mossboar", "leap");
            yield return F("crosscap", "Cross Cap", 370, 24, 37, 12, 7, 4, 54, 34, W(Element.Fire, Element.Dagger, Element.Light), "cap", .6f, "Spore Cloud", 1.35f, 1.5f, "v_crosscap", "lob", C(1, .5f, .3f));
            var b = F("robberbee", "Robber Bee", 275, 39, 10, 8, 15, 3, 52, 36, W(Element.Bow, Element.Ice, Element.Fire), "wax", .5f, "Venom Dart", 1.4f, 1.55f, "v_robberbee", "orbit", C(1, .75f, .3f)); b.flies = true; yield return b;
            var q = F("robberqueen", "Robber Queen", 760, 44, 26, 15, 10, 5, 130, 95, W(Element.Bow, Element.Ice, Element.Fire), "comb", .9f, "Royal Jelly", 1.4f, 2.9f, "v_robberqueen", "guard", C(1, .75f, .3f)); q.flies = true; q.specialAll = true; yield return q;
            var o = F("owl", "Vesper Owl", 290, 42, 14, 9, 15, 3, 60, 36, W(Element.Bow, Element.Light, Element.Dagger), "feather", .6f, "Diving Talon", 1.5f, 1.5f, "v_owl", "orbit"); o.flies = true; yield return o;
            yield return F("sister", "Last Sister", 440, 20, 43, 11, 9, 4, 82, 52, W(Element.Light, Element.Fire), "ether", .35f, "Hex Bolt", 1.4f, 2.3f, "v_sister", "blink", C(.65f, .95f, .85f));
            var t = F("crabtree", "Old Crabtree", 2500, 50, 30, 19, 7, 9, 420, 440, W(Element.Fire), "pip", 1, "Windfall", 1.15f, 4.6f, "v_crabtree", null, C(.85f, .3f, .25f)); t.boss = true; t.specialAll = true; t.summon = "ramson"; t.place = "The Tanglewood, on the abbey lawn"; yield return t;
        }

        public override IEnumerable<QuestDef> Quests()
        {
            yield return new QuestDef { id = "tw1", requires = "m3", title = "Sticky Fingers", giver = "snick", turnIn = "snick", gold = 240, xp = 300, items = new[] { "comb", "honeypot", "honeypot" }, start = "honeypot",
                summary = "The goblins of Skepley have resigned from fighting. Throw honey into the snapping brambles when beasts come near, and bring Snick three burrs.",
                goals = new[] { Get("burr", 3, "Catch beasts in the snapping bramble") },
                offer = new[] { "No swords! We're NOT those goblins. We resigned.", "Grukk had a sack of red gold and no bread. You can't eat gold. Bodkin tried. So one night some of us took off our boots, because they were Grukk's boots, and we walked until the forest got old.", "A man lived here, with bees. Perrin. He opened the door, he counted us, and he got out a bigger pot. That's all he ever said about it. He died in the winter. So now we're the bee people. I'm the best at it. I've only been stung everywhere.", "But the forest comes for the hives, and we don't fight any more. There's a bramble here that shuts on whatever stops to eat. And everything stops for honey.", "Here, three pots. There's a big wild onion asleep in our road. It's not hurting anybody, but the cart can't get past. Throw the honey in the bramble next to it, and watch. Then bring me three of the burrs." },
                progress = new[] { "Start with the sleepy one in the road. There are more pots on the shelf by the hives.", "The brambles all look the same: open, like a hand, with red berries. Get something to follow you to one, then throw the honey in." },
                complete = new[] { "Three! And you've still got both your arms. Gristle only managed two and a half burrs.", "Keep a few pots by you. When they run out, cook more over any fire: berries, nuts, and no questions. It isn't really honey. The forest can't tell." } };
            yield return new QuestDef { id = "tw2", requires = "tw1", title = "Telling the Bees", giver = "snick", turnIn = "snick", gold = 320, xp = 400, items = new[] { "hipotion", "tonic" },
                summary = "When a beekeeper dies, somebody has to tell the bees. Nobody did, and three swarms left Skepley. Each has an empty straw hive waiting near it (a skep). Throw honey a little way ahead of the bees until they are home, and tell them about Perrin.",
                goals = new[] { Get("swarm", 3, "Lead the lost bees to an empty hive with honey") },
                offer = new[] { "Perrin told us once: when a beekeeper dies, somebody goes round and tells the bees. Politely, hive by hive. Or they take offence.", "We didn't know that was us. Nobody ever tells goblins things, so we didn't think of it. And in the morning three hives were empty.", "They're hanging in the forest, in three lumps, being hurt about it. One by the pond, one in the old church, one down where the big toadstools are. I've put an empty skep near each. That's a hive. It looks like a hat. They'll follow honey, so lead them over, a pot at a time.", "And tell them. Say he's dead, and he was good. You're better at saying things. You've got a face for it." },
                progress = new[] { "Throw the honey between the bees and the skep, then again a bit further. They're not in a hurry. They're sad." },
                complete = new[] { "All three. Listen. No, listen. That noise is them forgiving us.", "Mudge wants you. He has a document. He's been holding it the right way up all morning." } };
            yield return new QuestDef { id = "tw3", requires = "tw2", title = "Keep Off the Grass", giver = "mudge", turnIn = "agnes", gold = 700, xp = 750, items = new[] { "charm3", "elixir" }, start = "rent",
                summary = "Skepley belongs to whoever pays Saint Ambry one candle a year. The altar is past the abbey lawn, and a very old, very sour apple tree will let nobody across. Then show Agnes, in the orchard by the Greenhollow gate, that the rent is paid.",
                goals = new[] { Kill("crabtree", 1, "Defeat Old Crabtree on the abbey lawn"), Get(TangleAltar.Paid, 1, "Light the two candles on the abbey altar") },
                offer = new[] { "I'm Mudge. I'm the mayor. It was me or the pig.", "This is the deed. It was Perrin's. Whoever keeps Skepley pays one candle a year at Saint Ambry's altar, for ever, and then it's theirs. OURS. A goblin with a deed! Only he was ill at the end, so it's two candles behind.", "The altar's across the abbey lawn. The last abbot told an apple tree to keep people off the grass. Then everybody died, and nobody told the tree. Its bark's as thick as Grukk. Swords just annoy it.", "But it's sour. Two hundred years, and nobody ever gave it anything sweet. There are four brambles round that lawn, and you've got honey. Take the candles.", "And then go and tell Agnes, by the Greenhollow gate. She says she'll believe in a goblin that pays rent when she sees one. She says it with a pitchfork." },
                progress = new[] { "Over the stream and through the gap in the wall. Honey in the bramble, tree on the honey, then hit it while it's stuck. It won't fall for it twice in a row, so give it a minute to forget." },
                complete = new[] { "There's a light in the abbey. Two, side by side. I saw them from my ladder. It's been dark over there since my brother took ill.", "Perrin was my brother. He wrote that he had lodgers. He didn't say what sort. And then the letters stopped, and there were goblins in his kitchen, and I thought... Well. I've thought it all winter.", "They buried him by the well. They spelled him wrong. And they paid his rent. So. Paid is paid." } };
            yield return new QuestDef { id = "tw4", requires = "tw3", title = "Bread and Honey", giver = "agnes", turnIn = "mudge", gold = 300, xp = 350, items = new[] { "comb", "comb" }, start = "loaf",
                summary = "Agnes has baked for the goblins of Skepley. Take Mudge the loaf, and tell him that Greenhollow would like to buy honey.",
                goals = new[] { Get("loaf", 1, "Take the loaf to Mudge in Skepley") },
                offer = new[] { "My trees haven't set fruit since his bees went quiet. This week they're humming from top to bottom. I know who I've got to thank for that. One of them is wearing his hat.", "I've baked. It's only bread. Take it to the one who says he's the mayor, and tell him Greenhollow would like to buy honey. With money, if they'll have it.", "And tell him I'm coming to see the grave. I'll leave the pitchfork." },
                progress = new[] { "It's best warm. So go on." },
                complete = new[] { "That's bread. That's bread from a PERSON. Gristle, don't cry on it. It's bread.", "She wants to BUY it? The Red Lady gave us a sack of gold and nobody would sell us a crust. And now somebody wants to give us money, and we've got a crust.", "Sit down. You eat first. That was his rule. We need a new sign, too. The old one says things about goblins." } };
        }

        public override IEnumerable<NpcDef> Npcs()
        {
            yield return N("snick", "Snick, Bee Goblin", "Goblin-Snick", "You talk to them quiet. You move slow. It's the opposite of everything I was ever taught.", "The hat was Perrin's. If I hold my ears down it nearly fits.", "They dance to tell each other where the flowers are. Grukk had a map. It was mostly his face.");
            yield return N("mudge", "Mudge, Mayor", "Goblin-Mudge", "As mayor I've made one law. The law is: soup at six.", "I've been practising a mayor's walk. It's like a goblin's walk, but you go round the puddle.", "We voted. The pig came second.");
            yield return N("brack", "Brack, Retired", "Goblin-Brack", "Third spear on the left, that was me. I had matching feathers. I never once had matching breakfast.", "She came at night, the Red Lady. She paid in coins. We said, could it be bread. She said, buy some. Nobody sells bread to goblins.", "I see your sword. I'm not looking at your sword. I'm very happy with this rake.");
            yield return Shop("gristle", "Gristle, Cook", "Goblin-Gristle", new[] { "comb", "hipotion", "ether", "tonic", "revive" }, "Perrin's recipe says 'a pinch'. A pinch of WHAT, Perrin? So I pinch everything.", "In the camp I cooked for sixty, with no food. You learn a lot about boots.");
            yield return N("dab", "Dab", "Goblin-Dab", "I'm a bee. Bzz. You can't tell, can you?", "I had a wooden sword, but I've planted it. Snick says it might take.");
            yield return N("hazel", "Hazel", "Child-F-002", "Granny Agnes thinks I'm picking nuts. Don't tell her I'm playing with Dab. Dab's a much better goblin than I am.", "Dab bites the crusts OFF and gives me the middle. That's not what monsters do. I checked in a book.");
            yield return N("agnes", "Agnes, Apple Grower", "Old-F-b", "Goblins in my brother's kitchen. I can see the smoke from my ladder. They've even got the smoke wrong.", "No bees, no apples. No apples, no Greenhollow. I'm not saying whose fault it is. I'm holding a pitchfork.");
            yield return N("burdock", "Burdock", "Goblin-Posy", "I stayed for the gold. Then Grukk fell down, and I looked in the sack, and I thought: what's it FOR?", "I walked here with my hands up the whole way. Six miles. My arms are still tired.");
            yield return N("bodkin", "Bodkin", "Goblin-Bodkin", "Yes, I'm the one who ate the coin. It's very funny. It came back worth less.", "I went back to Grukk in the autumn, for the gold. Snick kept my bowl. All winter, with my name on. I haven't said anything about it. I've washed it a lot.");
            yield return N("honeycart", "A Greenhollow Carter", "Adult-M-005", "They gave me a spoon to try it. Then they waited, all of them, holding hands. I've bought nine jars. I don't know what came over me.", "Fair weight, fair price, and the mayor carried it to the cart himself. In his good hat.");
        }
        public override IEnumerable<FishDef> Fish()
        {
            yield return new FishDef { id = "f_abbot", name = "Abbot's Carp", price = 58, min = 40, max = 104, hard = .6f, zones = new[] { "Tanglewood" } };
            yield return new FishDef { id = "f_leaf", name = "Leaf Dace", price = 20, min = 12, max = 30, hard = .3f, zones = new[] { "Tanglewood" } };
        }
        public override Dictionary<string, string> Wears => new Dictionary<string, string> { { "hazel", "Child-F-002~tangle3" }, { "agnes", "Old-F-b~farm3" }, { "honeycart", "Adult-M-005~farm3" } };
        public override Dictionary<string, int> Suits => new Dictionary<string, int> { { "tw1", 6 }, { "tw2", 7 }, { "tw3", 7 }, { "tw4", 7 } };
        public override Dictionary<string, (string who, string line)[]> Before => new Dictionary<string, (string, string)[]>
        {
            { "tw3", new[] { ("tobin", "We're going to fight a tree. About a lawn. For goblins."), ("rowan", "Honey first. And keep moving. It strikes where you've been.") } },
        };
        public override Dictionary<string, (string who, string line)[]> Remarks => new Dictionary<string, (string, string)[]>
        {
            { "tw1", new[] { ("lyra", "I like her. She's been stung everywhere and she's still polite.") } },
            { "tw2", new[] { ("lyra", "I told mine he'd liked them best. Was that all right?"), ("rowan", "I told mine the same.") } },
            { "tw3", new[] { ("tobin", "She thought they'd killed him."), ("rowan", "Nobody told her, either.") } },
            { "tw4", new[] { ("lyra", "That woman in red could have had an army for the price of a bakery."), ("tobin", "Let's not put that about.") } },
        };
        public override Dictionary<string, (string quest, string line)[]> Since => new Dictionary<string, (string, string)[]>
        {
            { "snick", new[] { ("tw2", "I say good morning to them now. All eleven hives. It takes most of the morning."), ("tw4", "The bramble seed goes in last, with tongs. Ask me how I know."), ("m5", "The bees knew before we did. They were singing in the middle of the night.") } },
            { "mudge", new[] { ("tw4", "A woman asked me for directions today. Me! I gave her four different ones, so she'd have a choice."), ("m5", "I hear the Red Lady is done for. I'm not glad. I just hope that somebody made her soup, once.") } },
            { "brack", new[] { ("tw4", "I've been asked to JUDGE. At the apple show. I said I know nothing about apples. They said nor did the last one.") } },
            { "gristle", new[] { ("tw4", "Bread! I've got a crust under my pillow. I don't need it. It's just nice to know.") } },
            { "dab", new[] { ("tw3", "I walked on the abbey grass! All of it! Nobody shouted!"), ("tw4", "Hazel's granny gave me an apple. I'm going to keep it for ever, or until supper.") } },
            { "hazel", new[] { ("tw4", "Granny knew all along. She says nobody picks nuts in a dress.") } },
            { "agnes", new[] { ("tw3", "I've put the pitchfork away. It's behind the door. It's a small step, but it's a step."), ("tw4", "I straightened the letters on his board. Then I put them back the way they had them. He'd have liked them better."), ("m5", "The red thing's gone, they tell me. I've baked. I only bake when I'm pleased, so it took me a while to find the tin.") } },
            { "t10", new[] { ("tw4", "A goblin said please to me on Tuesday. I said to my daughter: there. You see?") } },
            { "t21", new[] { ("tw4", "A goblin came to the gate with a jar of honey and wiped its feet. I've looked through my orders. There's nothing in there about that.") } },
            { "alder", new[] { ("tw4", "There's a goblin on the judges' bench this year. He gave every pie first prize, and asked if he could sit down.") } },
            { "char1", new[] { ("tw4", "There's goblins up in the old forest selling honey. Fair weight, too. I've told nobody. Nobody would believe me.") } },
        };
        public override IEnumerable<(string id, System.Func<GameState, bool> when, (string who, string line)[] says)> Banter()
        {
            yield return ("tanglehats", s => s.Active("tw1"), new[] { ("tobin", "Their hats match. I'm trying to be frightened, and their hats match."), ("rowan", "Gran would like them. She'd feed them till they burst.") });
            yield return ("tanglethin", s => s.Active("tw1"), new[] { ("elise", "They were thin, back in the Whisperwood. I said so."), ("rowan", "You did. I was busy hitting them.") });
            yield return ("tangletell", s => s.Active("tw2"), new[] { ("lyra", "What do you say to a bee?"), ("rowan", "Gran used to talk to the lamp. She said it was only manners."), ("lyra", "So. Good evening, bee.") });
            yield return ("tangle1", null, new[] { ("rowan", "It's so quiet. Even the light's walking on tiptoe."), ("lyra", "That mushroom is taller than me. I don't like being looked down on by soup.") });
            yield return ("tangle2", s => s.Party("elise") != null, new[] { ("elise", "People sang here, five times a day. You can still hear where it went."), ("tobin", "I can hear bees.") });
            yield return ("tangle3", s => s.Party("tobin") != null && s.Done("tw4"), new[] { ("tobin", "I've fought goblins since I could hold a bow. I never once asked if they'd had lunch."), ("rowan", "You can ask them now."), ("tobin", "I did. They made me sit down.") });
        }

        /// The loaf is on the table: what the new sign says is up to you. Then a night's work, and Skepley is a village.
        public override System.Collections.IEnumerator After(string quest)
        {
            if (quest != "tw4") yield break; var s = Game.I.State; var face = SpriteBank.Face("Goblin-Mudge"); yield return UI.Say("Mudge, Mayor", face, new[] { "The new sign. I can do letters, if they're not in a hurry. What should it say?" });
            yield return UI.Choose(new[] { new Option("Skepley. Goblins live here."), new Option("Skepley. Everybody eats.") }, new Rect(1090, 620, 600, 130)); bool all = UI.Choice == 1; s.SetFlag(all ? "tw_everybody" : "tw_goblins"); yield return UI.Say("Mudge, Mayor", face, new[] { all ? "Everybody. That's what HE did. He just never wrote it down." : "On a sign. Where people can see. We've never been on a sign that didn't say 'beware'." });
            yield return UI.Fade(1, .9f); s.Pass(Mathf.Repeat(9 - s.hour, 24)); s.SetFlag("tw_night"); GameState.Notify(); yield return UI.Say(null, null, new[] { "They work all night. There is a great deal of hammering, and one short argument about which way up a door goes. Towards morning a cart comes in from Greenhollow, and then two more goblins, with their hands in the air." }); yield return new WaitForSecondsRealtime(.4f); yield return UI.Fade(0, .9f);
            yield return UI.Say("Snick, Bee Goblin", SpriteBank.Face("Goblin-Snick"), new[] { "This is for you. Thorn honey. I put bramble seed in. Wherever you break a pot now, in any country at all, it grows its own teeth.", "Mind your fingers. Mind everybody's fingers." }); s.Add(Honey.Pot, Mathf.Max(0, 5 - s.Count(Honey.Pot))); UI.Toast("Thorn honey: every pot grows a snapping bramble where it lands", Honey.Pot); Sound.Play("quest", .7f);
        }
    }
}
