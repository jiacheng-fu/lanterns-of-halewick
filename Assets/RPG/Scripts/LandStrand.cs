using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Sands that narrow into dunes, and dunes that climb into cliffs, on the way north. Kelp burners live here, and a ship that never left.
    public class LandStrand : Land
    {
        public override string Id => "LongStrand"; public override string Title => "The Long Strand"; public override string About => "Sands that narrow into dunes, and dunes that climb into cliffs. A ship ran aground here thirty winters ago and is still arriving.";
        public override string Battle => "battle_strand"; public override string Dress => "strand"; public override string Cuts => "F-001 F-003 F-006 M-002 M-005 M-006 M-009";
        public override string[] Players => new[] { "Child-F-001~strand5", "Child-M-001~strand5", "Child-F-002~strand5", "Child-M-002~strand5" }; public override string[] Stranded => new[] { "Adult-M-009~strand5", "Adult-F-001~strand5" };
        public override (string birds, string ground, string air, string night) Wildlife => ("gull gull crow", "crab sandhare", "butterfly2", "crab hare"); public override string Lead => "Adult-M-002~strand1";
        public override string[][] Talk => new[]
        {
            new[] { "Wind's in the west.", "It's always in the west.", "Then why does the smoke follow me?" }, new[] { "What does kelp smell of?", "Money.", "Not to my wife." }, new[] { "Tide's coming in.", "It said that yesterday." }, new[] { "Found a boot on the sands.", "Just the one?", "I've got the other from March." },
        };

        // ---------------------------------------------------------------- who lives there
        public override (float hp, float atk, float def, float xp, float gold, float spd) Level => (560, 52, 16, 100, 52, 12); public override int Purse => 125;
        public override string[][] Foes => new[] { new[] { "weedback", "weedback" }, new[] { "hopper", "hopper", "hopper" }, new[] { "blackback", "blackback" }, new[] { "weedback", "hopper", "hopper" }, new[] { "glassbell", "glassbell" }, new[] { "wrackman" }, new[] { "wrackman", "blackback" }, new[] { "glassbell", "weedback" }, new[] { "blackback", "hopper", "hopper" } };
        public override string[][] Nights => new[] { new[] { "drownedhand", "drownedhand" }, new[] { "weedwife", "glassbell" }, new[] { "drownedhand", "weedwife" }, new[] { "wrackman", "glassbell", "glassbell" } };
        public override string[][] Camps => new[] { new[] { "wrecker", "wrecker", "hopper" }, new[] { "wrecker", "wrecker", "wrecker" } };
        public override (string mother, string young, string name) Nest => ("blackback", "blackback", "Great-Aunt Skerry");
        public override (string foe, string trait, string name, int level, float tough) Legend => ("weedback", "Stoneclad", "The Reef That Got Up", 12, 11);
        public override (string foe, string trait, string name)[] Wanted => new[] { ("blackback", "Swift", "The Lunch Thief"), ("wrackman", "Storm", "Old High Water"), ("glassbell", "Ember", "Forty Fathom Meg") };
        static EnemyDef Foe(string id, string n, int hp, int atk, int mag, int def, int spd, int sh, int xp, int gold, Element[] weak, string drop, float ch, string sp, float high, string voice, string style, Color shot = default, bool flies = false) =>
            new EnemyDef { id = id, name = n, sprite = id, hp = hp, atk = atk, mag = mag, def = def, spd = spd, shield = sh, xp = xp, gold = gold, weak = weak, drop = drop, dropChance = ch, special = sp, specialPower = 1.4f, height = high, voice = voice, style = style, shot = shot, flies = flies };
        public override IEnumerable<EnemyDef> Enemies()
        {
            yield return Foe("weedback", "Weedback", 600, 50, 14, 24, 7, 5, 104, 54, W(Element.Staff, Element.Fire, Element.Ice), "w_shell", .5f, "Snap", 1.3f, "v_weedback", "guard");
            yield return Foe("hopper", "Strand Hopper", 380, 48, 14, 12, 17, 3, 78, 40, W(Element.Fire, Element.Dagger, Element.Bow), "w_shell", .3f, "Long Jump", 1.05f, "v_hopper", "leap");
            yield return Foe("blackback", "Blackback", 440, 52, 20, 13, 18, 3, 92, 50, W(Element.Bow, Element.Ice), "feather", .5f, "Lunch!", 1.35f, "v_blackback", "orbit", C(.9f, .95f, 1), true);
            yield return Foe("glassbell", "Glass Bell", 470, 38, 52, 14, 8, 4, 100, 54, W(Element.Fire, Element.Staff, Element.Dark), "jelly", .6f, "Sting Rain", 1.6f, "v_glassbell", "lob", C(.55f, .95f, .95f), true);
            yield return Foe("wrackman", "Wrack Man", 900, 57, 24, 18, 8, 4, 132, 68, W(Element.Fire, Element.Light, Element.Sword), "herb", .6f, "Undertow", 1.8f, "v_wrackman", "burrow", C(.6f, .7f, .35f));
            yield return Foe("drownedhand", "Drowned Hand", 780, 58, 30, 17, 9, 4, 126, 66, W(Element.Light, Element.Fire, Element.Sword), "bone", .6f, "Heave", 1.75f, "v_drownedhand", "leap", C(.6f, .9f, .95f));
            yield return Foe("weedwife", "Weed Wife", 600, 44, 58, 15, 13, 4, 122, 66, W(Element.Fire, Element.Light, Element.Bow), "ether", .4f, "Come In, The Water's Lovely", 1.95f, "v_weedwife", "blink", C(.55f, 1, .75f), true);
            yield return Foe("wrecker", "Wrecker", 560, 54, 18, 16, 14, 4, 108, 74, W(Element.Staff, Element.Fire, Element.Bow), "hipotion", .25f, "False Light", 1.6f, "v_wrecker", "leap", C(1, .8f, .4f));
            yield return new EnemyDef { id = "lodger", name = "The Lodger", sprite = "lodger", hp = 5600, atk = 68, mag = 44, def = 28, spd = 9, shield = 8, xp = 760, gold = 780, weak = W(Element.Staff, Element.Fire, Element.Light), drop = "charm_bell", dropChance = 1, special = "Slam the Door", specialPower = 1.2f, specialAll = true, boss = true, height = 3.7f, voice = "v_lodger", shot = C(.95f, .8f, .55f), summon = "hopper" };
        }

        // ---------------------------------------------------------------- things
        public override IEnumerable<ItemDef> Items()
        {
            yield return new ItemDef { id = "logpage", name = "Log Page", kind = ItemKind.Key, desc = "Salt-stained, in a square, careful hand." };
            yield return new ItemDef { id = "charm_bell", name = "The Ship's Bell", kind = ItemKind.Charm, price = 0, def = 5, spd = 2, desc = "Defence +5, Speed +2. A perfect dodge rings it: a wave knocks back every foe near you, slows them and wears down their guard." };
            yield return new ItemDef { id = "strandkelp", name = "Wet Kelp", kind = ItemKind.Key, desc = "An armful of it. It drips down your sleeve." };
            yield return new ItemDef { id = "lampwick", name = "Keeper's Wick", kind = ItemKind.Key, desc = "Dry, in waxed paper, tied with a very neat knot." };
        }
        public override IEnumerable<FishDef> Fish()
        {
            var here = new[] { Id }; yield return new FishDef { id = "f_dab", name = "Sand Dab", zones = here, min = 18, max = 40, hard = .35f, price = 20 }; yield return new FishDef { id = "f_bass", name = "Surf Bass", zones = here, min = 40, max = 95, hard = .6f, price = 48 }; yield return new FishDef { id = "f_gar", name = "Moonlit Garfish", zones = here, min = 50, max = 90, hard = .75f, night = true, price = 95 };
        }

        // ---------------------------------------------------------------- people
        public override IEnumerable<NpcDef> Npcs()
        {
            yield return N("burner", "Kerra, Head Burner", "Adult-F-006~strand3", "Kelp comes in on the storm, dries on the wall, burns in the pit. What's left is ash, and the ash goes to the glass makers.", "Every great lamp in the country has some of this beach in it. Nobody writes to say thank you.", "The lamp on the head? It's not one of your old great ones. The harbours built it, for the rocks, and sent somebody to keep it. Her first winter, a ship came ashore. No captain has landed here since. We don't talk about it.", "Stand upwind. No, the other upwind.");
            yield return N("burner2", "Hew", "Adult-M-006~strand3", "I turn it. All night. If it goes out we've got wet kelp, and if it flares we've got no kelp.", "I dream about raking. Then I wake up, and it's raking.");
            yield return Shop("shrimper", "Davy the Shrimper", "Adult-M-002~strand3", new[] { "potion", "hipotion", "ether", "tonic", "revive", "c_chowder", "w_shell" }, "Shrimp, or things people left on the beach. The second lot's more use to you.", "I've a net, a stool and a good pair of legs. That's the whole trade.", "My pots are out on the bank. High water, no shrimp. Low water, shrimp. There's the bell.");
            yield return N("kidstrand", "Shrimp", "Child-F-002~strand3", "I'm called Shrimp because Da is a shrimper. If he'd been a whaler I'd have been cross.", "I ran round the wreck forty times. There's a hole at the back where the good room was.", "Una gives me toffee if I don't ask about the candle.", "Nobody goes up to the lamp house. There's ninety-four stairs. I got to nine.");
            yield return N("wreckuna", "Old Una", "Old-F-001~strand4", "She's called The Good Intention. She came in one night in winter, thirty years ago, right up the sand.", "I keep her swept. It's the least I can do. No, I mean that. It's the least.");
            yield return N("unahead", "Old Una", "Old-F-001~strand4", "There's only the one chair. I've been sitting on the step. It seemed better manners.");
            yield return N("birdcounter", "Linnet, Counter of Birds", "Adult-F-003~strand4", "Two hundred and six. Two hundred and seven. Please don't wave your arms.", "I send the Guild a number every month. They've never once asked what it's a number of.");
        }
        public override Dictionary<string, (string quest, string line)[]> Since => new Dictionary<string, (string, string)[]>
        {
            { "burner", new[] { ("l1", "Six good loads this week, and all of them stayed where I put them."), ("l3", "Una came down for supper and read us that page. Nobody ate much."), ("l4", "We take it in turns now, going up with the oil. I went Tuesday. I said thank you to a wall. Felt better.") } }, { "burner2", new[] { ("l1", "I slept four hours. In a row! I counted afterwards."), ("l4", "I wash that lamp glass now. First time I ever saw my own ash with a light in it.") } },
            { "kidstrand", new[] { ("l3", "Una told me about the candle. ALL about the candle. I still got the toffee."), ("l4", "I went up all ninety-four! There's a cup up there with M on it. Una says to leave it.") } }, { "wreckuna", new[] { ("l2", "I've read them so often I can hear him. He sounds tired, poor man."), ("l3", "I light the candle every night now. It works, you see. I never knew it worked."), ("l4", "I go up on Sundays. They take turns, the other days, and I see to the candle. Two lights. That's how it's done.") } },
            { "oldsalt", new[] { ("l4", "The north head's lit. I steered by that lamp a hundred times. They say she used to wave. I never once looked up.") } }, { "chapel1", new[] { ("l4", "I light a third one now, for the keeper on the north head. They say she did dreadful things. I light it anyway.") } },
            { "mayor", new[] { ("l4", "The north head is lit again. I've put it in the harbour book, under her name. I wrote it out in full."), ("m5", "What are you still doing here? The fog's off the inlet and your gran is up. Go home, Rowan. We'll keep the lights on.") } }, { "keeper", new[] { ("l4", "There's a lamp on the north head again. I waved at it. A lamp needs waving at.") } }, { "birdcounter", new[] { ("l3", "I saw a ship's cabin walk down the beach once. I put it under Other.") } },
        };

        public override IEnumerable<Lesson.Card> Lessons() { yield return new Lesson.Card { id = "tide", group = 3, icon = "charm_bell", title = "Tide bells", text = "Ring one and the sea comes in. Ring it again and the sea goes out.\nAt <color=#FFD680>low water</color> you can walk to places that were under the sea.", more = "This is on the Long Strand. Beside the small map you can see whether it is high or low water. There is always a bell on your side of the water, so you cannot be shut in.", rows = new[] { ("charm_bell", "E", "A", "Ring the bell") } }; }

        // ---------------------------------------------------------------- quests
        public override Dictionary<string, int> Suits => new Dictionary<string, int> { { "l1", 11 }, { "l2", 11 }, { "l3", 12 }, { "l4", 12 } };
        public override IEnumerable<QuestDef> Quests()
        {
            yield return new QuestDef { id = "l1", title = "Ash for Glass", giver = "burner", turnIn = "burner", gold = 620, xp = 520, items = new[] { "hipotion", "tonic" },
                summary = "Smokewrack burns kelp for the ash that lamp glass is made of. The sea brings the kelp if you ask it: ring a tide bell to bring the sea in, ring it again to send it out, and pick up what it leaves on the sand. Four armfuls. Weedbacks want it too, so drive off four.",
                goals = new[] { Get("strandkelp", 4, "Ring the tide in and out, then gather wet kelp"), Kill("weedback", 4, "Drive off Weedbacks") },
                offer = new[] { "You're the lamp people. Good. Do you know what lamp glass is made of? Sand, and what's in that pit. No kelp, no ash. No ash, no glass. No glass, and you're carrying a candle about in the wind.", "The sea brings it, if you ask. See the bell on the beach? One ring and the tide comes in. One more and it goes out, and there's your kelp. Don't ask me how. Whoever put up the great lamps put up the bells as well, and they never left a note.", "And the crabs put it on and leave. They think it suits them. Four armfuls, please, and four fewer crabs." },
                progress = new[] { "Bell, wait, bell. Then along the edge of the sand. If it's heavy and it drips on your boots, that's kelp.", "Weedbacks are the big ones with my kelp on. Wait till they've finished snapping, then hit them." },
                complete = new[] { "That's a full wall. And it's stayed full. I went and looked twice.", "Take this. And next time you light one of those great lamps, look at the glass. That's us, that is. We even did the one on the north head, back when we were speaking to it." } };
            yield return new QuestDef { id = "l2", title = "The Good Intention", giver = "wreckuna", turnIn = "wreckuna", gold = 480, xp = 480, items = new[] { "ether", "hipotion" },
                summary = "A ship ran ashore under the lamp on the north head, thirty years ago. Everybody blamed the keeper. Old Una blames herself. The wind has scattered three pages of the log: in the ship, in the drowned chapel across the sand bar, and by the pool behind the dunes. Ring a tide bell for low water to reach the ship and the chapel.",
                goals = new[] { Get("logpage", 3, "Find pages of the ship's log") },
                offer = new[] { "Everybody will tell you it was the lamp. A new keeper up on the head, first winter, and a ship comes ashore right under her light. So she let it go out. That's what they said, and nobody ever climbed the stairs again.", "I never told them. I put a candle in the chapel window that night, to bring my brother home. He was home already. He'd come by the road. And a captain will steer for a light, dear. Any light.", "The log's come loose. Three pages. One's in the ship. One blew across the sand bar to the old chapel, and you'll want the tide out for that. One went inland, as far as the dune pool. I'd like to know which of us it was." },
                progress = new[] { "In the ship, in the chapel across the sand bar, and by the pool behind the dunes. If the sea's in the way, ring it out." },
                complete = new[] { "\"Third day. The rudder is gone. We go where we are pushed.\" ... I never knew that.", "\"Fourth day. Four feet of water in the hold. The men are singing, so it must be bad.\"", "\"Fifth night. All rock, and no way in. Then the mate shouts that there is a...\" And there it stops. There's a page missing. It'll be in his cabin, and his cabin isn't here." } };
            yield return new QuestDef { id = "l3", requires = "l2", title = "The Lodger", giver = "wreckuna", turnIn = "wreckuna", gold = 1200, xp = 820, items = new[] { "elixir", "armor4" },
                summary = "The captain's cabin broke off the wreck, and something moved in. It lives in the cove under the cliffs now, with the last page of the log and the ship's bell. It has learned what the bell does. Evict it.",
                goals = new[] { Kill("lodger", 1, "Evict the Lodger") },
                offer = new[] { "The cabin didn't sink. It left. I saw it go up the beach one morning with legs under it, and I thought, well, Una, that's you finished.", "It's a crab. A hermit crab, only somebody forgot to tell it when to stop. It's under the cliffs, north, where the arch is. The page will be in the captain's desk, if there's a desk.", "It has the ship's bell too. It rings it. I've heard it at night, and I've seen what the water does." },
                progress = new[] { "North, down the side path under the cliffs. When it rings the bell, look for the dry places and stand in one. The sea never goes out the way it came in." },
                complete = new[] { "Read it to me. I haven't got my... just read it.", "\"There are TWO lights. A high one on the head, and it shows us the rock. A low one in a window, and under it the only soft sand on this coast. Between the two there is a way in. I am steering for it.\"", "\"Whoever keeps the high lamp has not let it dip all night, in this wind. If we live, I will climb up there and thank them.\" ... He never did. He was three weeks in a bed, and then he took the coach.", "Nineteen men. Nineteen, and not one of them drowned. It never went out. Thirty years, and we never spoke to her, and it never went out." } };
            yield return new QuestDef { id = "l4", requires = "l3", title = "The North Head", giver = "wreckuna", turnIn = "unahead", gold = 900, xp = 700, items = new[] { "elixir", "tonic", "revive" },
                summary = "Morwen kept the lamp on the north head for thirty years, and nobody climbed the stairs to thank her. Una is climbing them now. Fetch a wick from the cave where the keeper's oil used to come ashore (ring the bell there for low water), and meet her at the lamp house.",
                goals = new[] { Get("lampwick", 1, "Find a wick in the sea cave, at low water") },
                offer = new[] { "Her name was Morwen. I had to ask my own brother. Thirty years I've lived under her light, and I had to ask.", "I'm going up there. Don't look at my knees. Somebody has to read her that page, even if there's only a chair to read it to.", "Her oil came in by boat, at the cave under the cliffs, past where your lodger was. There might be a wick left. Mind the tide, and bring it up to me. I shall be on the stairs. For some time." },
                progress = new[] { "The cave under the cliffs, at low water. There's a bell by the path. Then up to the lamp house on the head." },
                complete = new[] { "Ninety-four. I counted them. She must have counted them every day.", "Give me the wick. No, I'll do it. You hold the page.", "\"Whoever keeps the high lamp has not let it dip all night.\" ... There. That's been said, now. That's been said out loud, in the right place." } };
        }
        /// The lamp on the head burns again. Whether she can still see it depends on when you came.
        public override System.Collections.IEnumerator After(string quest)
        {
            if (quest != "l4") yield break; var s = Game.I.State; var una = GameData.Npcs["unahead"]; Sound.Play("quest", .8f); yield return new WaitForSecondsRealtime(.8f);
            yield return UI.Say(una.name, SpriteBank.Face(una.sprite), s.Done("m4") ? new[] { "You were there, weren't you? When she...", "Then it's late. It's very late. But I'd sooner be late than not come." } : new[] { "They say she's gone bad, and wears red, and puts out the lights. I dare say.", "You can see this lamp from the Whisperwood, on a clear night. So she'll see it. Wherever she's got to." });
            yield return UI.Say("Rowan", SpriteBank.Face(GameData.Members["rowan"].sprite), s.Done("m4") ? new[] { "She told me nobody ever came up. I didn't know what to say to her. This, I think. I should have said this." } : new[] { "A woman in red put my gran's lamp out. Gran won't wake up. I came all this way to be angry with her.", "I still am. But if I find her, I'll tell her who lit this one." }); UI.Toast("Morwen's lamp is burning on the north head", "m_light");
        }
        public override Dictionary<string, (string who, string line)[]> Remarks => new Dictionary<string, (string, string)[]>
        {
            { "l1", new[] { ("lyra", "So it goes sea, bell, wall, pit, glass, lamp. I'm never complaining about polishing again."), ("tobin", "You've never polished anything.") } },
            { "l2", new[] { ("elise", "One of them blamed herself for thirty years, and everybody else blamed the other one."), ("tobin", "And nobody asked the ship.") } },
            { "l3", new[] { ("elise", "Nobody ever told her. She thought they hated her."), ("rowan", "They did. That's the bad part. They were just wrong.") } },
        };
        public override Dictionary<string, (string who, string line)[]> Before => new Dictionary<string, (string, string)[]> { { "l3", new[] { ("tobin", "We are going to fight a house."), ("lyra", "A cabin, Tobin. Let's not make it bigger than it is.") } } };
        public override IEnumerable<(string id, System.Func<GameState, bool> when, (string who, string line)[] says)> Banter()
        {
            yield return ("strandhead", s => !s.Done("l4"), new[] { ("rowan", "There's a lamp house up on that head. You could see its light from my window. It went dark two years ago."), ("elise", "Who kept it?"), ("rowan", "I never asked.") });
            yield return ("strand", null, new[] { ("tobin", "I like this road. You can see everything coming."), ("lyra", "And everything can see you."), ("tobin", "I liked this road.") });
            yield return ("strandcandle", s => s.Done("l2") && !s.Done("l3"), new[] { ("elise", "I've sat with people who were sure it was their fault."), ("rowan", "Was it?"), ("elise", "Hardly ever.") });
            yield return ("strandcup", s => s.Done("l3") && !s.Done("l4") && s.Q("m4") != null, new[] { ("rowan", "Gran gave her supper, the night she came. Lentil soup. She ate all of it."), ("lyra", "Thirty years, and that was the first time anybody asked her in."), ("rowan", "I keep thinking we should have done it sooner.") });
            yield return ("strandhome", s => s.Done("l4"), new[] { ("rowan", "Gran put a lamp in our window every night. I never asked who it was for."), ("tobin", "Whoever needed it, I should think.") });
        }
    }
}
