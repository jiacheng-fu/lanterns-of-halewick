using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// A city cut into the red rock, and nobody left to climb it.
    public class LandStair : Land
    {
        public override string Id => "RedStair"; public override string Title => "The Red Stair"; public override string About => "A city cut into the red rock, and nobody left to climb it.";
        public override string Battle => "battle_stair"; public override string Dress => "stair"; public override string Cuts => "F-002 F-003 F-006 M-001 M-002 M-003 M-006 M-009";
        public override string[] Players => new[] { "Child-F-002~stair5", "Child-M-001~stair5", "Child-M-b~stair5", "Child-F-001d~stair5" }; public override string[] Stranded => new[] { "Adult-M-009~stair5", "Adult-F-006d~stair5" };
        public override IEnumerable<Lesson.Card> Lessons()
        {
            yield return new Lesson.Card { id = "mirror", group = 3, icon = "stairglass", title = "Mirrors and lenses", text = "Turn a mirror to move the light. When it falls on a dark lens, the lens stays lit and something opens.", more = "A mirror moves one notch each time and comes round to where it began, so nothing can go wrong. The light may need more than one mirror. A dark lens is always black glass in a bronze ring.", rows = new[] { ("stairglass", "E", "A", "Turn the mirror one notch") } };
        }
        public override (string birds, string ground, string air, string night) Wildlife => ("crow", "lizard lizard sandhare", "", "sandhare");
        public override string[][] Talk => new[] { new[] { "How many steps today?", "All of them.", "And tomorrow?", "All of them." }, new[] { "I measured the big door.", "And?", "It is a big door." }, new[] { "Did you hear something?", "In an empty city?", "That's why I asked." } };
        public override string Lead => "Adult-M-002d~stair5";
        public override (float hp, float atk, float def, float xp, float gold, float spd) Level => (700, 60, 18, 135, 72, 13);
        public override int Purse => 165;
        public override string[][] Foes => new[] { new[] { "basker", "basker" }, new[] { "gilt", "gilt", "gilt" }, new[] { "sentinel" }, new[] { "oldguard", "oldguard" }, new[] { "reader", "oldguard" }, new[] { "gilt", "basker" }, new[] { "sentinel", "reader" }, new[] { "oldguard", "gilt" } };
        public override string[][] Nights => new[] { new[] { "gloom" }, new[] { "nightclaw", "nightclaw" }, new[] { "gloom", "oldguard" } };
        public override string[][] Camps => new[] { new[] { "oldguard", "oldguard", "reader" }, new[] { "sentinel", "reader", "reader" }, new[] { "oldguard", "gilt", "gilt", "oldguard" } };
        public override (string mother, string young, string name) Nest => ("basker", "basker", "The Warm Stone");
        public override (string foe, string trait, string name, int level, float tough) Legend => ("sentinel", "Stoneclad", "The Four Hundredth Step", 14, 10);
        public override (string foe, string trait, string name)[] Wanted => new[] { ("oldguard", "Bloodfed", "Corporal Rib"), ("gilt", "Swift", "Goldsmith"), ("reader", "Storm", "The Loud Librarian") };

        public override IEnumerable<ItemDef> Items()
        {
            yield return new ItemDef { id = "stairkey", name = "The Builders' Tally", kind = ItemKind.Key, desc = "A clay tablet out of the fountain. Eight names, eight lamps, and a drawing of a coast you know very well." };
            yield return new ItemDef { id = "rubbing", name = "Wall Rubbing", kind = ItemKind.Key, desc = "Charcoal on paper, taken from a carved wall. Mostly it shows people carrying things upstairs." };
            yield return new ItemDef { id = "stairglass", name = "The Porter's Glass", kind = ItemKind.Charm, price = 0, desc = "A hand mirror that remembers the sun. Dodge at the last moment and it flashes: every enemy near you is dazzled and loses some of its guard. Max HP +40, Defence +6.", def = 6, hp = 40 };
        }

        static EnemyDef F(string id, string name, int hp, int atk, int mag, int def, int spd, int shield, int xp, int gold, Element[] weak, string drop, float chance, float high, string voice, string style, string special = null, float power = 0, bool all = false, Color shot = default) =>
            new EnemyDef { id = id, name = name, sprite = id, hp = hp, atk = atk, mag = mag, def = def, spd = spd, shield = shield, xp = xp, gold = gold, weak = weak, drop = drop, dropChance = chance, height = high, voice = voice, style = style, special = special, specialPower = power, specialAll = all, shot = shot };
        public override IEnumerable<EnemyDef> Enemies()
        {
            yield return F("basker", "Red Basker", 760, 62, 30, 18, 14, 3, 132, 70, W(Element.Ice, Element.Bow), "scale", .35f, 1.45f, "v_basker", "leap", "Hot Breath", 1.4f, false, C(1, .6f, .3f));
            yield return F("gilt", "Gilt Spinner", 560, 57, 24, 14, 17, 3, 112, 66, W(Element.Fire, Element.Staff), "chitin", .5f, 1.15f, "v_gilt", "leap");
            yield return F("oldguard", "Old Guard", 820, 64, 24, 17, 13, 4, 140, 74, W(Element.Staff, Element.Light), "bone", .5f, 1.85f, "v_oldguard", null, "Changing of the Guard", 1.4f);
            yield return F("sentinel", "Stair Sentinel", 1250, 67, 26, 27, 9, 5, 176, 94, W(Element.Staff, Element.Ice), "core", .5f, 2.2f, "v_sentinel", "guard", "Stone Answer", 1.3f, true, C(1, .75f, .55f));
            yield return F("reader", "Dust Reader", 620, 40, 62, 14, 12, 3, 142, 80, W(Element.Light, Element.Dagger), "ether", .4f, 1.75f, "v_reader", "blink", "Long Passage", 1.4f, false, C(1, .85f, .5f));
            yield return F("gloom", "Long Shadow", 980, 68, 62, 15, 15, 4, 184, 98, W(Element.Light, Element.Fire), "ether", .5f, 2.2f, "v_gloom", "blink", "Cold Hand", 1.5f, false, C(.45f, .6f, 1));
            yield return F("nightclaw", "Blue Nightclaw", 940, 69, 26, 25, 11, 4, 170, 90, W(Element.Staff, Element.Fire), "chitin", .7f, 1.8f, "v_nightclaw", "burrow");
            var b = F("porter", "Ombur, the Last Porter", 11500, 90, 72, 30, 13, 9, 1500, 1800, W(Element.Light, Element.Staff, Element.Ice), "elixir", 1, 3.9f, "v_porter", null, "Toll of the Stair", 1.25f, true, C(1, .55f, .4f)); b.boss = true; yield return b;
        }

        public override IEnumerable<NpcDef> Npcs()
        {
            yield return N("rscholar", "Odalys the Scholar", "Old-F-001d~stair3", "There are a great many steps, and I have fallen down most of them. In the name of learning.", "Nobody conquered this place. Look at the doors: not one is broken. They locked up behind them.");
            yield return N("rcopyist", "Benedek the Copyist", "Adult-M-003~stair3", "I draw what is on the walls. Odalys says what it means. Then we argue until supper.", "It's all mirrors and lenses up there. They didn't carry lamps about. They carried the light.");
            yield return Shop("rwater", "Murad the Water Carrier", "Adult-M-006d~stair3", new[] { "potion", "hipotion", "ether", "tonic", "revive", "c_skewer", "c_chowder", "elixir", "armor4", "charm7", "charm8" }, "Water is free. Carrying it here is not. Everything else I sell to pay for the camel.", "Uphill, full. Downhill, empty. One day I'd like to try it the other way round.");
            yield return N("rcarrier", "Zahra, Who Carries the Other Half", "Adult-F-006~stair3", "My brother carries half the water and all of the conversation.", "There was a river here once. Go and look at the hole in the gorge. It didn't dry up. It went in.");
            yield return N("rboy", "Kazimir", "Child-M-002~stair3", "Turn that mirror! When the light hits the black glass, things open. Grandmother Odalys says the whole city works like that.", "I counted the steps! There are four hundred and twelve. Or four hundred and eleven. I'll go again.", "There's a cow-man at the top. A big one. He said good evening.");
        }

        public override IEnumerable<QuestDef> Quests()
        {
            yield return new QuestDef { id = "r1", requires = "d4", title = "A Thousand Years Dry", giver = "rscholar", turnIn = "rscholar", gold = 900, xp = 760, items = new[] { "elixir", "hipotion", "hipotion" },
                summary = "Light still comes down from the old sun-glass in the lower court. Turn the two mirrors by the fountain, a notch at a time, until it falls on the dark lens on top. Then see what the water brings up.",
                goals = new[] { Get("stairkey", 1, "Turn the two mirrors until the light reaches the fountain") },
                offer = new[] { "You walked up from Amberwell? On purpose? Sit down. No, not there, that's a king.", "This city ran on light. There's a glass on the wall of the lower court that has been throwing a beam at nothing since before there were books. Below it are two mirrors, and on the fountain there's a lens, stone dark.", "The mirrors turn. I've heard them turn. I'm seventy-one, and they are next to a lot of spiders." },
                progress = new[] { "Turn a mirror and watch where the light goes. There are only three notches, so you can't break it. I asked. Well, I assumed." },
                complete = new[] { "Running water! Do you know how long it is since anyone heard that in here? Neither do I, and it's my job to know.", "And this is a builders' tally. Look. Eight names, eight lamps, and a coastline. That's Halewick. That's your Rock. They drew your lights before anybody had built them.", "So it was them. All eight, from one drawing. I'd like to know what they were so afraid of." } };
            yield return new QuestDef { id = "r2", requires = "r1", title = "People Carrying Things Upstairs", giver = "rcopyist", turnIn = "rcopyist", gold = 1100, xp = 900, items = new[] { "ether", "ether", "tonic" },
                summary = "Two walls in the city are shut behind doors with a dark lens over them, one in the east court and one north of the great cistern. The third is by the hole in the gorge. Send the light to both lenses and take a rubbing of each wall.",
                goals = new[] { Get("rubbing", 3, "Take rubbings: the east court, the cistern, the gorge") },
                offer = new[] { "The fountain passes the light on! It's shining into the east court now. And the crown over the great door has woken up, and that one is pointing at the cistern.", "There are two doors with a lens over them. No handle, no hinge. I think you know what they want. Behind them is the end of the story, and I've been drawing the beginning for six years.", "The third wall is down in the gorge, by the hole. That one's open. I just don't like the hole." },
                progress = new[] { "East court, cistern, gorge. If the light goes into bare rock, turn the last mirror it touched. If it goes nowhere at all, start from the beginning. That's also how I draw." },
                complete = new[] { "Here is the river, going down a hole. Look at the teeth. And no, that isn't your wyrm from Amberwell. She emptied a few wells. This drank the river, and then it looked round for more.", "And here they find out that it stops when there's light on the stair. So they build all this. I'd been calling it a palace for six years. It's a watchtower. The very first one.", "But the thing is as long as the coast, and one stair is not. So eight families each take a lamp. Seven build a great light. The eighth walks to the last headland in the north, where you can see the other seven, and stays there, and hands it down. What was it your gran does, Rowan? ...Sit down. No, that's a king. There." } };
            yield return new QuestDef { id = "r3", requires = "r2", title = "The Last Porter", giver = "rscholar", turnIn = "rscholar", gold = 2400, xp = 1500, items = new[] { "stairglass", "elixir" },
                summary = "Ombur was told to keep the great door until everybody was back. That was a thousand years ago. He waits in the high court, east of the middle stair, and only light can touch him. Three mirrors stand round the court.",
                goals = new[] { Kill("porter", 1, "Relieve Ombur, the Last Porter") },
                offer = new[] { "The boy says there's a cow-man at the top who says good evening. The wall says there was a porter. I'd like both of those to be wrong.", "It's on the lintel. \"Ombur keeps the door until the last of us is home.\" They lit their lights and stayed with them, and nobody ever came back to tell him.", "He won't take your word for it. A porter hands over his post to somebody who can hold it. And he's been in the dark so long that it has got into him. Use the mirrors." },
                progress = new[] { "The high court, east of the middle stair. Turn a mirror on him before you hit him. When he lifts the spear, look at the ground: he always leaves one step dark, and that's the one to stand on." },
                complete = new[] { "He put the spear down? Just like that?", "A thousand years, and what he wanted was for someone to say that they got there. All eight of them.", "And he gave you his glass. He used it to look down the road, to see if they were coming. Keep it. You came." } };
        }

        public override Dictionary<string, int> Suits => new Dictionary<string, int> { { "r1", 13 }, { "r2", 13 }, { "r3", 14 } };
        public override Dictionary<string, (string who, string line)[]> Remarks => new Dictionary<string, (string, string)[]>
        {
            { "r1", new[] { ("tobin", "A thousand years dry, and it only wanted a bit of sun."), ("lyra", "Light that keeps. I've read about it. The book said it was a figure of speech.") } },
            { "r2", new[] { ("elise", "So that's your family, Rowan. On the wall, carrying things upstairs."), ("rowan", "All those stairs. I used to ask Gran who would build a tower like that. People who were homesick, it turns out.") } },
            { "r3", new[] { ("elise", "I told him about the harbour, and the bells. He asked if the bread was good."), ("tobin", "I said it was all right. I should have said it was the best bread in the world.") } },
        };
        public override Dictionary<string, (string who, string line)[]> Before => new Dictionary<string, (string, string)[]> { { "r3", new[] { ("lyra", "He's waited a thousand years for somebody to come up that road. I wish it wasn't to hit him."), ("rowan", "I'll tell him we came to take over the watch. It's even true.") } } };
        public override Dictionary<string, (string quest, string line)[]> Since => new Dictionary<string, (string, string)[]>
        {
            { "storyteller", new[] { ("r3", "So the porter's real. I've been giving him two heads. I shall have to apologise to forty children.") } },
            { "lampwright", new[] { ("r2", "Eight families, and one of them walked all the way here with this lamp. And then they built THOSE stairs. You'd think they'd had enough.") } },
            { "t23", new[] { ("r2", "Eight families, and every one of them put the lamp up before the roof. Lights first. I've been saying so for years. I'd like that written down.") } },
            { "watermaster", new[] { ("r1", "Water, in the red canyon? Nobody has had a turn there in a thousand years. I'll have to draw up a list.") } },
            { "rscholar", new[] { ("r1", "I've moved my chair next to the fountain. I tell Benedek it's for the echo."), ("m5", "So it's gone. The very thing they lit the first lamp against. I told the king. He took it well."), ("r3", "Go up at dusk and look at the doors. There's a lamp in every one. I counted, and then I had to sit on a king.") } },
            { "rcopyist", new[] { ("r2", "I've drawn it out large. Eight roads, eight lamps. I put a small figure on the last one, with a kettle.") } },
            { "rwater", new[] { ("r1", "Running water, forty steps from my tent. I've carried water up here for six years. I'm fine. I'm fine.") } },
            { "rcarrier", new[] { ("r1", "Have you seen my brother's face? I'm going to remember it all my life."), ("m5", "I went back to the hole. I dropped a stone in. For the first time, I heard it land.") } },
            { "rboy", new[] { ("r3", "The cow-man counted them too. It's four hundred and twelve. He says the last one is the hardest.") } },
        };
        /// When Ombur's watch is over, it depends on whether the sleeper is still there.
        public override System.Collections.IEnumerator After(string quest)
        {
            if (quest != "r3") yield break; bool over = Game.I.State.Done("m5"); yield return new WaitForSeconds(.4f); yield return UI.Say("Odalys the Scholar", SpriteBank.Face(GameData.Npcs["rscholar"].sprite), over
                ? new[] { "One more thing. He asked me what they were all still watching for. I had to tell him: nothing. It's finished. Your lot finished it.", "He was quiet for a long time. Then he said, \"Then I should like to see the sea.\" He'll go in the morning. He says that every evening." }
                : Game.I.State.Done("m4") ? new[] { "One more thing. He asked me if it's still asleep. I had to tell him no. He put his hand on the rock, and he said, \"I know. It is leaning on a door.\"", "I don't know what that means. You do, by the look of you. Go." } : new[] { "One more thing. He asked me if it's still asleep. I said I thought so. He put his hand on the rock, and he said, \"Not very.\"", "You have your great lights to see to. I would see to them soon." });
        }
        public override IEnumerable<(string id, System.Func<GameState, bool> when, (string who, string line)[] says)> Banter()
        {
            yield return ("stairs", s => s.Party("tobin") != null, new[] { ("tobin", "Who builds a whole city on a staircase?"), ("rowan", "Somebody who wanted to see a very long way.") });
            yield return ("doors", s => s.Party("elise") != null && !s.Done("r2"), new[] { ("elise", "All the doors are shut. Properly shut, the way you do it before a journey."), ("rowan", "Then they meant to come back.") });
            yield return ("moor", s => s.Party("lyra") != null && s.Done("m5"), new[] { ("lyra", "I can smell the sea. And wet grass. Rowan, are you all right?"), ("rowan", "That's what home smells like. I'd forgotten that it smelled of anything.") });
        }
    }
}
