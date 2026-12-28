using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// The windy moor at the top of the coast, and the lamp you grew up with. Everything here comes after the end of the story: you go home, and find that something has been putting the lights out.
    public class LandHollin : Land
    {
        public override string Id => "Hollin"; public override string Title => "Hollin Point"; public override string About => "The windy moor at the top of the coast, and the lamp you grew up with.";
        public override string Battle => "battle_moor"; public override string Dress => "moor"; public override string Cuts => "F-003 F-006 F-002 F-004 M-002 M-005 M-003 M-009";
        public override string[] Players => new[] { "Child-F-001~moor5", "Child-M-001~moor5", "Child-F-002d~moor5", "Child-M-002~moor5" }; public override string[] Stranded => new[] { "Adult-M-005~moor5", "Adult-F-006d~moor5" };
        public override (string birds, string ground, string air, string night) Wildlife => ("gull crow crow", "hare hare", "butterfly2", "hare"); public override string Lead => "Adult-F-002~moor1";
        public override string[][] Talk => new[]
        {
            new[] { "Windy.", "It's not windy.", "Then what's holding you up?" }, new[] { "Is that the Hanne boy?", "It was. He's been away." }, new[] { "I lit the lamp twice last night.", "Only twice? You want to move down our end." },
            new[] { "Any catch?", "A cold." }, new[] { "They say he fought the thing under the hills.", "They say he was late for supper, too." }, new[] { "Shut the door.", "It is shut." },
        };

        // ---------------------------------------------------------------- who lives there
        public override (float hp, float atk, float def, float xp, float gold, float spd) Level => (880, 74, 22, 190, 95, 14); public override int Purse => 200;
        public override string[][] Foes => new[] { new[] { "shuck", "shuck" }, new[] { "boar", "boar" }, new[] { "boar" }, new[] { "howler", "howler" }, new[] { "shuck", "shuck", "shuck" }, new[] { "howler", "shuck", "shuck" }, new[] { "boar", "shuck", "shuck" }, new[] { "candlemoth", "candlemoth", "candlemoth" } };
        public override string[][] Nights => new[] { new[] { "reaper", "reaper" }, new[] { "drownwreck", "drownwreck" }, new[] { "reaper", "shuck", "shuck" }, new[] { "drownwreck", "candlemoth", "candlemoth" } };
        public override string[][] Camps => new[] { new[] { "drownwreck", "drownwreck", "shuck", "shuck" }, new[] { "reaper", "drownwreck", "drownwreck" } };
        public override (string mother, string young, string name) Nest => ("candlemoth", "candlemoth", "The Lady of the Lampshade");
        public override (string foe, string trait, string name, int level, float tough) Legend => ("howler", "Storm", "Old Nor'wester", 18, 32);
        public override (string foe, string trait, string name)[] Wanted => new[] { ("boar", "Stoneclad", "The Gatecrasher"), ("shuck", "Swift", "Nobody's Good Boy"), ("reaper", "Bloodfed", "The Late Mister Harl") };
        static EnemyDef Foe(string id, string n, int hp, int atk, int mag, int def, int spd, int sh, int xp, int gold, Element[] weak, string drop, float ch, string sp, float high, string voice, string style, Color shot = default, bool flies = false) =>
            new EnemyDef { id = id, name = n, sprite = id, hp = hp, atk = atk, mag = mag, def = def, spd = spd, shield = sh, xp = xp, gold = gold, weak = weak, drop = drop, dropChance = ch, special = sp, specialPower = 1.4f, height = high, voice = voice, style = style, shot = shot, flies = flies };
        public override IEnumerable<EnemyDef> Enemies()
        {
            yield return Foe("shuck", "Moor Shuck", 760, 72, 24, 18, 19, 3, 160, 80, W(Element.Light, Element.Fire, Element.Bow), "bone", .5f, "Heel", 1.35f, "v_shuck", "leap", C(1, .55f, .2f));
            yield return Foe("boar", "Heather Boar", 1350, 82, 16, 30, 11, 5, 230, 112, W(Element.Dagger, Element.Ice, Element.Staff), "w_nut", .6f, "Straight On", 1.45f, "v_boar", "guard");
            yield return Foe("howler", "Cliff Howler", 840, 76, 40, 19, 18, 4, 190, 96, W(Element.Bow, Element.Ice, Element.Staff), "feather", .5f, "Downdraught", 1.9f, "v_howler", "orbit", C(.8f, .92f, 1), true);
            yield return Foe("reaper", "Barrow Reaper", 980, 84, 60, 20, 12, 4, 225, 115, W(Element.Light, Element.Fire, Element.Sword), "core", .35f, "Harvest Home", 1.95f, "v_reaper", "blink", C(.65f, .75f, .9f), true);
            yield return Foe("drownwreck", "Drowned Wrecker", 1150, 80, 52, 23, 10, 4, 220, 118, W(Element.Light, Element.Fire, Element.Staff), "hipotion", .2f, "This Way, Sailor", 1.9f, "v_drownwreck", "lob", C(.5f, .85f, .95f));
            yield return Foe("candlemoth", "Snuffer Moth", 620, 46, 78, 13, 17, 3, 165, 84, W(Element.Fire, Element.Bow, Element.Sword), "ether", .35f, "Wick Dust", 1.5f, "v_candlemoth", "orbit", C(1, .86f, .5f), true);
            yield return new EnemyDef { id = "douter", name = "The Douter", sprite = "douter", hp = 19500, atk = 100, mag = 86, def = 34, spd = 17, shield = 10, xp = 1600, gold = 2400, weak = W(Element.Light, Element.Fire, Element.Sword), drop = "charm_eighth", dropChance = 1, special = "Falling Soot", specialPower = 1.2f, specialAll = true, boss = true, height = 3.9f, voice = "v_douter", shot = C(1, .62f, .22f), summon = "shuck" };
        }

        // ---------------------------------------------------------------- things
        public override IEnumerable<ItemDef> Items()
        {
            yield return new ItemDef { id = "glim", name = "Something of Gran's", kind = ItemKind.Key, desc = "It came out of the light, and it is warm. She will want it back." };
            yield return new ItemDef { id = "farlight", name = "The Last Light", kind = ItemKind.Key, desc = "The post on the south cliff burns. You can see it from the north head, if there is anybody there to look." };
            yield return new ItemDef { id = "charm_eighth", name = "The Eighth Ember", kind = ItemKind.Charm, price = 0, atk = 8, mag = 8, def = 6, desc = "Attack +8, Magic +8, Defence +6. It shines on whatever comes near you: everyone in the party hits those foes 12% harder." };
        }
        public override IEnumerable<FishDef> Fish()
        {
            var here = new[] { Id }; yield return new FishDef { id = "f_coley", name = "Hollin Coley", zones = here, min = 35, max = 90, hard = .45f, price = 34 }; yield return new FishDef { id = "f_ling", name = "Long Ling", zones = here, min = 60, max = 160, hard = .7f, price = 82 }; yield return new FishDef { id = "f_wolf", name = "Wolf Fish", zones = here, min = 50, max = 120, hard = .82f, night = true, price = 140 };
        }

        public override IEnumerable<Lesson.Card> Lessons()
        {
            yield return new Lesson.Card { id = "hollinlamp", group = 3, icon = "coldwick", title = "Carrying the light", text = "Old stone posts glow <color=#2E6FD0>blue</color> in the dark. Stand your lantern in one and stay close until it catches: the dark there is gone for good.", more = "The flame lasts long enough to walk from one post to the next. If it burns down you are back at the last light, and nothing is lost. What lives in the dark can hardly be hurt there. Bring the light to it.", rows = new[] { ("coldwick", "E", "A", "Stand the lantern in the post") } };
        }
        // ---------------------------------------------------------------- people
        public override IEnumerable<NpcDef> Npcs()
        {
            yield return N("hanne", "Gran", "Old-F-001", "You've got thinner. And taller. That's just stretching.", "The stairs haven't got any shorter while you were out saving everybody.", "Sit down. Not there, that's the cat's. We haven't got a cat. It's still the cat's.");
            yield return N("hpnet", "Ebbe", "Old-M-001~moor3", "Four lamps I've had on that hook. Every morning it's out, and there are tooth marks in the wick. Neat ones. Big.", "It isn't wind. Wind puts a lamp out and goes home. This sits down first. You can see where it sat.");
            yield return Shop("hpsmoke", "Thyra Smokehouse", "Adult-F-004~moor3", new[] { "hipotion", "tonic", "ether", "elixir", "revive", "c_chowder", "f_coley" }, "It had my smokehouse fire last night. The whole fire. It left the fish, which I'd call rude.", "The hearth was licked clean. I've been trying to get it that clean since I was married.");
            yield return N("hpherd", "Sander", "Adult-M-002~moor3", "The dog won't go past the stones. I asked him why, and he looked at me as if I'd asked him to marry it.", "Big black thing. I thought it was one of mine, and I whistled. It turned round, and I stopped whistling.");
            yield return Shop("hpboat", "Marit", "Adult-F-002~moor3", new[] { "sword5", "staff5", "bow5", "mace5", "armor5" }, "Every boat I lose comes back as something else. These came up in the nets, one a winter. I only sell them to people going out there.", "I build one boat a winter. Then somebody sinks it, and I build another. It's steady work.", "Your gran taught my mother to steer by that lamp. Out there, one light is a place. No light is just wet.");
            yield return N("hpwife", "Unn", "Adult-F-006~moor3", "If I peg it out here it's dry by noon, and in Saltcove by one.", "You used to steal my gooseberries. I'm not cross. I've written it down, that's all.");
            yield return N("hpkid1", "Tove", "Child-F-001~moor3", "Did you really fight a harvest? Was it turnips?", "I sleep with the shutters open. If it comes for my candle, I'm going to see it.");
            yield return N("hpkid2", "Nils", "Child-M-001~moor3", "I can hold my breath from the jetty to the inn. Tove says walking doesn't count.", "Gran Hanne says I can be the next keeper, if I stop licking the glass.");
            yield return N("hollinhost", "Berrit", "Adult-F-003~moor3", "The Lamp and Herring. We had both, till Tuesday.", "Sit by the hearth. If it goes out, don't scream. It frightens the fishermen.");
            yield return N("hollinguest", "Halvard", "Adult-M-003~moor3", "I'm a surveyor. I was sent to find out where the road ends. It's just there, by the gooseberries.", "They don't talk about the weather here. There'd be no time for anything else.");
            yield return N("hollin2", "Old Dagny", "Old-F-001d~moor3", "The first of us came over the red hills with a lamp, and set it down on those stones. The tower came after. And something was sitting here in the dark already, waiting to see if we meant it.", "Douter's a word for a candle snuffer. My gran used it for the dog as well. Nobody asked her which came first.");
            yield return N("hollin3", "Harl", "Adult-M-009~moor3", "I'll roll you for it. I don't mind for what.", "My uncle's buried on the moor. He still gets about.");
            yield return N("mcamp1", "Aske", "Adult-M-005~moor3", "Peat for the fires, heather for the thatch, and honey if the bees are in a mood.", "Three houses came down off this moor in my father's time. The view was lovely. You couldn't stand up in it.");
            yield return N("hpmoor1", "Peder", "Adult-M-002d~moor3", "I cut peat along the stones for twenty years, and then for two months I couldn't have told you where they were. They were here.", "I say good morning to all seven. It takes a bit of time. They don't rush you.");
            yield return N("hpmoor2", "Signe", "Adult-F-003d~moor3", "I walk out here every evening. When it went dark I walked round the kitchen. It isn't the same. There's a table.", "Can you see that boat? No, nor can I. But you could, if there was one.");
            yield return N("hpmoor3", "Kari", "Adult-F-004d~moor3", "I bring them heather. They've got plenty, but it isn't about that.", "It's quiet up here again. The good quiet, with larks in.");
            yield return N("hpmoor4", "Finn", "Old-M-001d~moor3", "I'm taking the lanterns back to people. This one's Ebbe's. This one's Ebbe's. That one's Ebbe's as well.", "It put the small ones at the front, did you see? You don't do that if you're only hungry.");
            yield return N("mcamp2", "Rannveig", "Adult-F-002d~moor3", "We hung every pan we had on the wall and banged them, so the bees would know where home was. The bees were fine. It was so WE would.", "Don't run near the hives. Don't walk near them either, if you had fish for lunch.");
        }
        public override Dictionary<string, (string quest, string line)[]> Since => new Dictionary<string, (string, string)[]>
        {
            { "hpnet", new[] { ("h11", "Tell Hanne I've got string if she wants it. String's about all I can do."), ("h14", "My lamp was still lit this morning. I didn't know what to do with it. I blew it out myself, for company.") } },
            { "hpsmoke", new[] { ("h11", "I'm keeping the fire small. If it comes back, it can have a snack."), ("h14", "Fire's in, fish is up, and I've a clean hearth out of it. I'd have paid for that."), ("h15", "I could smell that soup from here. Coley. I stood in the lane a while, just to be sure.") } },
            { "hpherd", new[] { ("h11", "It goes up past the stones at first light. I can show you where. I can show you from here."), ("h14", "The dog's been to the stones and back. Twice. He's very pleased with himself, and I'm letting him have it.") } },
            { "hpboat", new[] { ("h14", "I saw the beam go over the water last night. I'd been standing on the jetty an hour, and I didn't know I was waiting."), ("h15", "You've somewhere to tie up now. Mind you use it.") } },
            { "hpwife", new[] { ("h14", "I hung the washing by lamplight. Just because I could."), ("h15", "The gooseberries are over by the wall. I've crossed it out of the book.") } },
            { "hpkid1", new[] { ("h14", "I saw it! I saw it come down the hill! Well, I saw you come down the hill.") } }, { "hpkid2", new[] { ("h14", "I helped carry oil. I only licked it once.") } },
            { "hollinhost", new[] { ("h14", "The Lamp and Herring. Both, again. First one's on the house, second one's on the herring.") } }, { "hollinguest", new[] { ("h14", "I've finished my survey. It says: road ends here. I've taken a room.") } },
            { "hollin2", new[] { ("h14", "So it's gone. Leave a candle on the stones, now and then. Not for it. For whoever's next.") } }, { "mcamp1", new[] { ("h13", "Two months we lived round one fire, and took turns not to look away from it. And then you walked in with a lantern, as if you were bringing back a cup."), ("h14", "You can see the lamp from up here again. I'd been cutting peat by the smell.") } }, { "mcamp2", new[] { ("h14", "I told the bees. They already knew.") } },
            { "hanne", new[] { ("h14", "I climbed the stairs last night just to sit next to it. I'm allowed. It's my lamp."), ("h15", "Your bed's made. It's always made. Go and see your friends, and come back when you're hungry.") } },
            { "keeper", new[] { ("h14", "There she is, away up, a hair east of north. One long, two short. That's Hanne's hand. She always rushed the short ones.") } }, { "lampwright", new[] { ("h14", "Your tower's answering mine. Same builder, same awful stairs, and now the same light.") } },
            { "ivo", new[] { ("h14", "There's an eighth. You can see the glow from the end of the pier. I held up a jar of moths so they could have a look.") } },
            { "mayor", new[] { ("h15", "You went home. And then you came back, which people don't always. Sit down. Tell me how she is.") } },
            { "cook", new[] { ("h15", "Fish soup, three days running? I'm not worried. I'd only like to know what she puts in it.") } },
            { "edric", new[] { ("h15", "How was she? Did she like the fish? No, don't tell me. She looked at it, and then she looked at you.") } },
        };

        // ---------------------------------------------------------------- quests
        public override Dictionary<string, int> Suits => new Dictionary<string, int> { { "h11", 15 }, { "h12", 16 }, { "h13", 16 }, { "h14", 17 }, { "h15", 17 } };
        public override IEnumerable<QuestDef> Quests()
        {
            yield return new QuestDef { id = "h11", main = true, requires = "m5", title = "Soup's On", giver = "hanne", turnIn = "hanne", gold = 700, xp = 900, items = new[] { "stew", "stew" },
                summary = "Gran is awake and well, but something has bitten the light out of her lamp, and half the moor lies in the dark. Ask three people in Hollin what they have seen: Ebbe, Thyra and Sander.",
                goals = new[] { Speak("hpnet", "Ask Ebbe, who mends the nets"), Speak("hpsmoke", "Ask Thyra at the smokehouse"), Speak("hpherd", "Ask Sander, who has the sheep") },
                offer = new[] { "Wipe your feet. ...Oh, come here, you daft boy. You're all elbows. Who's been feeding you?", "And these will be the friends. Sit, all of you. It's fish soup. It was fish soup yesterday as well, and I'll thank you not to do the sum.", "I lit her again the night I woke, and she went right round, same as ever. Then one night something took a bite out of her. There's still a flame. I sit up with it. But it gets as far as the glass and stops, as if somebody had shut a door on it.", "Ask them down in the hamlet what they've seen, would you, ...", "...Rowan. Rowan, love. It was on the tip of my tongue." },
                progress = new[] { "Ebbe by the boats, Thyra at the smokehouse, and Sander, wherever his sheep are. Eat first. No? Eat after, then." },
                complete = new[] { "Night has stars in. So that's not night, up there. And it has started coming down for the lamps. Sit down, love. I've been putting this off.", "I wasn't asleep. I was standing at the top of my own stairs with a candle, holding a door shut, and that thing under the hills was behind it saying, put it down, you must be tired. I was tired.", "A candle wants feeding, and there was nothing there to feed it with. Only what I had in my head. So I burned that. Small things first. What I paid for the kettle. Then it got colder, and I burned good ones.", "I know I gave away the place where you learned to walk. I can't tell you where it was. It's dark there now. Every one I burned, somewhere went dark, and then something moved in." } };
            yield return new QuestDef { id = "h12", main = true, requires = "h11", title = "Both Hands", giver = "hanne", turnIn = "hanne", gold = 900, xp = 1100, items = new[] { "hipotion", "ether", "ether" },
                summary = "Gran has lit you a lantern from the great lamp. Old stone posts on the moor glow blue in the dark. Stand the lantern in one and stay close until it catches. The first is a few steps from the lighthouse door. Light any three.",
                goals = new[] { Get("glim", 3, "Light the old posts, any three") },
                offer = new[] { "Here. Both hands. It's lit from the big one, so it has been looked at by every ship for sixty years. That's harder to swallow than oil.", "There are stone posts out there, older than the tower. The dark ones glow blue. Stand the lantern in one, and stay by it till it catches. It'll stay lit after that, whatever comes sniffing.", "There's one just down the path from my door. Try that first, where I can see you. After that you can please yourself which way you go.", "If the flame burns down, don't be clever. Come back to the last light and start again. That's all there is to it. That's all there ever was." },
                progress = new[] { "Three posts, whichever you like. Look for the blue. And don't fight things in the dark, love, bring the light to them." },
                complete = new[] { "Don't tell me. Let me... oh. Oh, there it is.", "It's like finding your glasses. They were out on the moor all the time, and I've been walking about bumping into you.", "Put them on the shelf, there's a good boy. Whatever comes back, put it on the shelf where I can see it. I've got used to checking." } };
            yield return new QuestDef { id = "h13", main = true, requires = "h12", title = "What She Gave Away", giver = "hanne", turnIn = "hanne", gold = 1000, xp = 1200, items = new[] { "tonic", "tonic", "elixir" },
                summary = "There are more posts out on the moor, and each gives back something Gran gave away. Light three more, in any order: they glow blue in the dark. When enough of them burn, whatever moved in will have nowhere left but the old stones.",
                goals = new[] { Get("glim", 3, "Light three more posts") },
                offer = new[] { "Three more, and it'll have nowhere left to sit but the old stones. The barrows are the worst. Heatherlaw will be glad of you. Nobody has come down from there in weeks, and I couldn't think who it was I was missing.", "I'll keep the soup on. No, don't look at me like that, I can remember soup." },
                progress = new[] { "Three more posts. Any three. You can have soup in between." },
                complete = new[] { "There. I can see the whole moor from the window, nearly. Now I'll tell you about Morwen, while I've got the light for it.", "She kept the north head for thirty years. We used to wave, lamp to lamp. One long, two short: are you there. Two long: I'm here. I never thought to go round and knock. It was a long way, and I had you.", "Then she stood at my door in that red coat, half frozen, and I gave her soup. She looked at that stair, and she said, does anybody ever climb it? And I said, oh, the boy does. Every night. He brings me half his biscuit.", "I was so proud, love, that I didn't look at her face. I heard the door in the night, and I thought, let her have her walk. That's the last thing I thought.", "That's the one I'd have burned first. I held it out every single night, that supper. It never would take it. It had hers already, you see.", "...Well. What's left out there is at the old stones, where the first fire was. It'll come for a candle. I'll carry it up. No, I will. You take the sword." } };
            yield return new QuestDef { id = "h14", main = true, requires = "h13", title = "The Douter", giver = "hanne", turnIn = "hanne", gold = 2600, xp = 2200, items = new[] { "elixir", "elixir" },
                summary = "The candle is burning on the old stones, and the thing that eats lights has seen it. Take your lantern to the First Fire on the moor and end it. If it bites the flame off your lantern, light it again at one of the four burning stones.",
                goals = new[] { Kill("douter", 1, "Defeat the Douter at the First Fire") },
                offer = new[] { "It's lit. You can see it from the step. In a minute it'll see it too.", "Dagny's gran called it the Douter. That's the thing you put candles out with. It's not what you fought under the hills. That's gone. This is only what comes in behind, when a light goes out, and all it ever wanted was for everybody to go to bed.", "It'll go for your lantern. If that goes out, get to one of the low stones and light it again. And don't bother hitting it in the dark. There's nobody there to hit." },
                progress = new[] { "East, right across the moor, where the stones stand in a ring. Keep your lantern lit. If it goes out, light it at a stone." },
                complete = new[] { "I felt it from here. Every window in Hollin, all at once. Unn screamed. She'll say she didn't.", "And I've got... oh. That was the last one. It had it right at the bottom. The first time you came up those stairs by yourself. You'd brought me half a biscuit. You'd eaten most of the half.", "It asked for your name every night, you know. Every night. I gave it everything else first.", "...Well! Come up. Come on, all of you, up the awful stairs. I'm not doing this one without you." } };
            yield return new QuestDef { id = "h15", main = true, requires = "h14", title = "Bring a Fish", giver = "hanne", turnIn = "hanne", gold = 1200, xp = 1500, items = new[] { "c_chowder", "c_cake" },
                summary = "Gran did ask for a fish: catch a Hollin Coley off the rocks, or buy one from Thyra at the smokehouse. And there is one last post to light, on the cliff that looks south, towards the head where Morwen kept her lamp.",
                goals = new[] { Get("f_coley", 1, "Bring Gran a Hollin Coley"), Get("farlight", 1, "Light the last post, on the cliff that looks south") },
                offer = new[] { "Now then. I wrote you a letter. \"No hurry,\" I said. \"Bring a fish,\" I said. I see a sword. I see a great many muddy boots. I don't see a fish.", "And there's one more post, out on the edge, looking south. You can see the north head from there. She could see us, all those years, and we never once lit one just for her. So light it, would you? It's late. It's still manners." },
                progress = new[] { "Coley, off the rocks. Or Thyra sells them. Nobody will know, love. I will know. And the post on the south cliff." },
                complete = new[] { "I saw it catch. One long, two short.", "She won't see it, love. I know that. But if there's anybody else out there with a lamp and nobody on the stairs, they'll know there's a kettle on.", "Well, look at that. That's a proper coley. Did you catch it yourself? No, don't answer. Sit down. All of you, sit down. It's getting cold, and for once it's only the soup." } };
        }
        public override Dictionary<string, (string who, string line)[]> Remarks => new Dictionary<string, (string, string)[]>
        {
            { "h11", new[] { ("tobin", "She burned it. To keep us all... and she never said."), ("lyra", "She said. She said it right after the soup.") } },
            { "h12", new[] { ("elise", "She laughed at the kettle for a whole minute."), ("rowan", "She used to tell that one every week. I'd stopped listening. I'm listening now.") } },
            { "h13", new[] { ("tobin", "Thirty years. And nobody went round and knocked."), ("rowan", "We could see her lamp from here. We thought that meant she was all right.") } },
            { "h14", new[] { ("tobin", "Two hundred and eleven stairs. I counted them out loud."), ("elise", "We heard, Tobin.") } },
            { "h15", new[] { ("lyra", "Can we stay till tomorrow?"), ("elise", "I think that's what the beds are for.") } },
        };
        public override Dictionary<string, (string who, string line)[]> Before => new Dictionary<string, (string, string)[]>
        {
            { "h14", new[] { ("lyra", "It eats light, and I make light. I'd just like everyone to have thought of that."), ("tobin", "Stand behind me. I'm mostly shadow.") } },
        };
        public override IEnumerable<(string id, System.Func<GameState, bool> when, (string who, string line)[] says)> Banter()
        {
            yield return ("hollin", s => !s.Done("h11"), new[] { ("rowan", "There. That's the Point. That's my window."), ("elise", "You've gone quiet."), ("rowan", "I left it dark. I never looked back, because it was dark.") });
            yield return ("hollinlyra", s => s.Active("h12"), new[] { ("lyra", "I can make light. I make it all the time."), ("rowan", "Try it, then."), ("lyra", "...It just went out. Rudely."), ("rowan", "It has to be one that somebody has looked for.") });
            yield return ("hollinstones", s => s.Active("h12") || s.Active("h13"), new[] { ("lyra", "Did you play up here, when you were small?"), ("rowan", "Every day. You had to be home before the lamp was lit."), ("tobin", "And were you?"), ("rowan", "Gran used to light it early. On purpose.") });
            yield return ("hollintwo", s => s.Done("h13") && !s.Done("h15"), new[] { ("elise", "The same work, the same dark, the same sort of stairs. And one of them became Morwen."), ("rowan", "And one had half a biscuit.") });
            yield return ("hollinafter", s => s.Done("h14"), new[] { ("elise", "You can see it from everywhere."), ("rowan", "That's the idea, yes.") });
            yield return ("hollinend", s => s.Done("h15"), new[] { ("tobin", "So. This is home."), ("rowan", "This is home. You can have the good chair."), ("tobin", "It's got a hole in it."), ("rowan", "It's a good hole.") });
        }
        public override IEnumerator After(string quest) => quest == "h13" ? Kept(Cutscene.HollinCandle()) : quest == "h14" ? Kept(Cutscene.HollinLit()) : quest == "h15" ? Kept(Cutscene.HollinSupper()) : null;
        /// There are more posts than she asks for. Whatever else came back from them is hers too, so that nothing of it stays in the bag.
        static IEnumerator Kept(IEnumerator then) { var s = Game.I.State; int n = s.Count("glim"); if (n > 0) { s.Remove("glim", n); yield return UI.Say("Gran", SpriteBank.Face("Old-F-001"), new[] { n > 1 ? "And those. You lit more than I asked for. On the shelf with them, love, next to the rest." : "And that one. You lit one more than I asked for. On the shelf with it, love, next to the rest." }); } yield return then; }
    }
}
