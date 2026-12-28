using System.Collections.Generic;
using System.Linq;

namespace RPG
{
    /// What friends say at the turning points, and how people talk once something has changed.
    public static partial class GameData
    {
        /// Said by whoever is in the party when a quest is handed in.
        static readonly Dictionary<string, (string who, string line)[]> Remarks = new Dictionary<string, (string, string)[]>
        {
            { "m2", new[] { ("elise", "They were thin, did you see? Somebody is feeding them orders and not much else."), ("tobin", "Their arrows had matching feathers. Somebody is buying those for them."), ("lyra", "Goblins with a plan. That's worse than goblins.") } },
            { "m3", new[] { ("lyra", "I've seen that sigil. It was in a book I was told not to open. I only opened it a bit."), ("elise", "My order has a prayer against the Rite. I always thought it was about bad weather."), ("tobin", "Red Lady, he said. So there's a lady. And she's red.") } },
            { "m4", new[] { ("elise", "She was smiling at the end. I keep thinking about that."), ("lyra", "Then we lit the fuse. All right. We can put it out, too."), ("tobin", "I'd like to say I have a plan. I have eleven arrows.") } },
            { "m5", new[] { ("lyra", "Nobody is ever going to make me practise by the water again."), ("tobin", "I'll be telling this one for years. In my version I'm taller."), ("elise", "Listen. The whole town is breathing out.") } },
            { "s7", new[] { ("elise", "I said their names, the ones I could read. It seemed only right.") } },
            { "i2", new[] { ("tobin", "Forty years looking for that light. And we nearly hit him with a boat."), ("elise", "Did you see his hands? He was still holding a rope.") } },
            { "c4", new[] { ("lyra", "I would like it noted that I set the sea on fire. A bit of it.") } },
            { "d4", new[] { ("elise", "She was only thirsty. I hope somewhere she isn't."), ("lyra", "Sand. In my book. In my OTHER book.") } },
            { "n4", new[] { ("tobin", "He just wanted something that sang to him. I know bards like that.") } },
            { "f4", new[] { ("elise", "It's warmer already. Can you feel it?"), ("tobin", "A dragon. We should have a sign painted."), ("lyra", "I'm never complaining about slimes again.") } },
        };
        /// Said just before a great fight.
        static readonly Dictionary<string, (string who, string line)[]> Before = new Dictionary<string, (string, string)[]>
        {
            { "m3", new[] { ("lyra", "He's going to run at us. I'd like not to be where he's running."), ("tobin", "Big target. I like a big target.") } },
            { "m4", new[] { ("elise", "She isn't afraid of us. Why isn't she afraid?"), ("lyra", "Stay out of the red parts. I can hear them humming.") } },
            { "m5", new[] { ("elise", "Whatever happens, I'm glad it was this road."), ("tobin", "If anyone asks, I was never frightened."), ("lyra", "It called us a small flame. Let's show it what those do.") } },
            { "f4", new[] { ("lyra", "I have enough fire for this. I think. Probably."), ("tobin", "I've just remembered I left something at the bottom of the mountain.") } },
            { "c4", new[] { ("tobin", "How many arms is that? No, don't tell me.") } },
            { "d4", new[] { ("lyra", "The ground is listening. Walk softly. Or don't, I suppose we came to wake her.") } },
        };
        public static IEnumerable<(string name, string sprite, string line)> Voices(string quest, bool before, IEnumerable<string> party, int most = 2)
        { if (!(before ? Before : Remarks).TryGetValue(quest, out var l)) yield break; int n = 0; foreach (var (who, line) in l) if (n < most && party.Contains(who)) { n++; yield return (Members[who].name, Members[who].sprite, line); } }

        /// What people say once a quest is done. The last one that has come true counts.
        static readonly Dictionary<string, (string quest, string line)[]> Since = new Dictionary<string, (string, string)[]>
        {
            { "edric", new[] { ("m3", "I said to Maren, that one can swing it. I say that about everyone. But I said it."), ("i1", "Look at that light turn. I'd forgotten what the water looks like at night."), ("m5", "I met you off the boat, you know. I've told everyone. Twice. Now go and see her. Up the inlet, and take a fish.") } },
            { "guard", new[] { ("s6", "They've put a bench where the stone thing stood. I sit on it. On purpose."), ("m5", "Keep your blade sheathed inside the walls. You've earned the rest.") } },
            { "priest", new[] { ("s7", "I left the chapel door open last night. For the first time in years, nobody knocked."), ("m5", "I lit every candle I own. Then I had to borrow some.") } },
            { "cook", new[] { ("s4", "Taste this. No, taste it. It has only moved once."), ("m5", "Free stew for heroes. For ever. I'll know if you skip a bowl.") } },
            { "bram", new[] { ("s5", "Forty-one years I've had that net now."), ("c5", "I'm taking the morning boat to Saltcove. Do I look all right? Don't answer.") } },
            { "nerys", new[] { ("c5", "He came. He brought a fish. Forty years, and he brought a fish.") } },
            { "noble", new[] { ("c2", "Everyone has asked about the pearls. I have told them about the sharks. There were sharks, weren't there?") } },
            { "ivo", new[] { ("e3", "They're singing up there. You can't hear it. You can sort of feel it."), ("m5", "Now you know what a lantern is for. My grandfather would have liked you.") } },
            { "tilda", new[] { ("e1", "Barley's up, Redcaps are down. I could get used to it."), ("e2", "No toll, no Redcaps, and the cow is unbearable about it."), ("m5", "Halewick has walls. We have Tilda. And for a while there, we had you.") } },
            { "farmer", new[] { ("g1", "All three in the field, and I've counted them twice. Didn't nod off once."), ("g3", "Birds in the hedge this morning. Small ones. The right size.") } },
            { "fern", new[] { ("g3", "I'm planting pumpkins again. I'm going to be very polite to them.") } },
            { "alder", new[] { ("g5", "The pie won. I made it, I judged it, but still.") } },
            { "fisher", new[] { ("c1", "Full nets all week. The tide brought my hat back, too. We've made up."), ("c4", "It's quiet out there now. The north road's open again, too. There's kelp burners up that way. Follow your nose, then hold it.") } },
            { "keeper", new[] { ("c3", "It turns, and I count the ships home. Eleven last night."), ("c4", "The lamp was here before the harbour, did you know? I think I see now what it was for.") } },
            { "lampwright", new[] { ("i1", "I sit and watch it go round. It's better than sleeping."), ("i2", "I leave a chair out in the yard. He won't need it. But still.") } },
            { "hermit", new[] { ("f1", "The woodpile's mine again. Sit. The tea is nearly brown."), ("f4", "I counted the stars last night. I lost my place and started again. I don't mind.") } },
            { "courier", new[] { ("f2", "He got his birthday card. He wrote back. I'm carrying it now, inside my coat.") } },
            { "sigrun", new[] { ("f5", "The pile's up to the eaves. We've started complaining about the heat."), ("f4", "First thaw anyone here has seen. The children don't know what to do with a puddle.") } },
            { "oldfrost", new[] { ("f4", "The dragon was here before the village. Now it's just the village. We'll try to be polite about that, too.") } },
            { "lookout", new[] { ("f4", "Nothing walking, nothing flying. I might have to take up knitting.") } },
            { "watermaster", new[] { ("d1", "Clear water, right down to the last garden. Now I only have to fix the shares."), ("d4", "The wells are so full they echo. I've had to learn what to do with 'enough'.") } },
            { "dunemayor", new[] { ("d4", "The children have named the new pool after you. They spell it wrong. I'd leave it.") } },
            { "mapmaker", new[] { ("d2", "People walk all the way round it now. I say, go on, step on it. It's a floor."), ("d4", "I've drawn something in the empty ring at last. A full cup. That only leaves the road north of it. They say it turns into stairs.") } },
            { "lampkeeper", new[] { ("n1", "The dark out there is just dark now. You have no idea how nice that is."), ("n4", "I hear it from here. My brother used to ring that bell.") } },
            { "ferryman", new[] { ("n2", "You've walked further in this village than I have. I've checked."), ("n4", "I was lost in the fog last night for as long as it takes to hear one bell.") } },
            { "peatboss", new[] { ("n3", "Dug all morning and found nobody. Best day's work in a year.") } },
            { "fenmayor", new[] { ("n2", "Everyone came. We argued until midnight. It was wonderful."), ("n4", "Eleven hundred posts, a lot of water, and a bell. We're nearly a city.") } },
            { "registrar", new[] { ("h1", "New notices are on the board. Old complaints are in the fire."), ("h3", "I've had to write a new top notice. I just put 'well done'.") } },
            { "hunter", new[] { ("m5", "Every beast has something it hates. I think that one hated you."), ("f4", "I've hunted sixty years. I've put my bow over the door. Tell me about the wings again.") } },
            { "mask", new[] { ("m2", "Roll at the last moment and the world slows. Strike then. The next blow wears down any guard."), ("m5", "I wore red, until last year. I came to watch the lights go out. I stayed to tell you where to stand.") } },
            { "dancer", new[] { ("m5", "The trees by the ruins are standing up straight. I went and looked.") } },
            { "bard", new[] { ("m3", "Verse two has a warlord in it now. I've made him bigger."), ("m5", "The ballad's finished. It has nineteen verses, and you're only late for one.") } },
            { "kid1", new[] { ("m5", "I'm going to be a knight. I've decided. Gulls can't have swords.") } },
            { "kid2", new[] { ("m3", "Pip DID see a goblin. I said sorry. He's been awful about it.") } },
            { "t3", new[] { ("m3", "The market's back! I'd forgotten how loud a turnip seller can be."), ("m5", "I sold out by noon. People buy more when the ground keeps still.") } },
            { "t5", new[] { ("m5", "The ruins don't glow any more. Now they're just old. I like them better.") } },
            { "t9", new[] { ("m5", "The harbourmaster slept till ten. Nobody dared to wake her.") } },
            { "t12", new[] { ("m2", "The road's open, and Wren's boat is never in. That's how you know things are well.") } },
            { "t18", new[] { ("m5", "It wasn't singing and it wasn't wind. They're speaking again. Mostly to say 'I told you'.") } },
            { "t20", new[] { ("m5", "Quiet shift. A properly quiet one. I hardly know what to do with my face.") } },
            { "t23", new[] { ("m4", "I've looked it up. Every old light on this coast is older than the town beside it. Lights first, houses after. Somebody was in a hurry."), ("m5", "They weren't built to guide ships at all, were they? They were built to keep something asleep. I shall need a bigger book.") } },
            { "t25", new[] { ("m3", "Selling turnips. Actually selling them! The road's a marvel.") } },
            { "halfguest", new[] { ("e2", "No goblins, no tolls. I've sold every turnip. I don't know who I am any more.") } },
            { "scout", new[] { ("m3", "The camp's empty past the second bend. It's bones after that. Still turn round."), ("m5", "You can walk the whole wood now. I did. I didn't run once.") } },
            { "char1", new[] { ("m3", "Can't hear a goblin for miles. There's smoke over the old forest, though, up the north road. Small, tidy smoke. Goblins don't do tidy.") } },
            { "pick2", new[] { ("f4", "The mountain's stopped shaking. Now they look at us when it's quiet.") } },
            { "diver", new[] { ("i2", "The bell on the bottom has stopped. Whoever was ringing it must have gone home.") } },
            { "hand2", new[] { ("g3", "Not one jack all week. I went out at dusk just because I could.") } },
            { "eelwife", new[] { ("n4", "The eels are back. They look as surprised as I am.") } },
            { "reedcutter", new[] { ("n4", "Green right down to the root. I could cut a palace.") } },
        };
        public static string Later(string npc, System.Func<string, bool> done, System.Func<string, int> when = null) => Since.TryGetValue(npc, out var l) ? (when == null ? l : l.OrderBy(x => when(x.quest)).ToArray()).LastOrDefault(x => done(x.quest)).line : null;
        /// For the content test: every person, friend and quest named here.
        public static IEnumerable<string> StoryGaps()
        {
            foreach (var p in Since) { if (!Npcs.ContainsKey(p.Key)) yield return "no person " + p.Key; foreach (var x in p.Value) if (!Quests.Any(q => q.id == x.quest)) yield return "no quest " + x.quest; }
            foreach (var d in new[] { Remarks, Before }) foreach (var p in d) { if (!Quests.Any(q => q.id == p.Key)) yield return "no quest " + p.Key; foreach (var x in p.Value) if (!Members.ContainsKey(x.who)) yield return "no friend " + x.who; }
            foreach (var g in Npcs.Values.GroupBy(n => n.name.Split(' ', ',')[0]).Where(g => g.Count() > 1 && char.IsUpper(g.Key[0]) && !Common.Contains(g.Key))) yield return "two people called " + g.Key;
        }
        static readonly HashSet<string> Common = new HashSet<string> { "Old", "A", "Townsfolk", "Dockhand", "Shopper", "Gossip", "Gate", "Villager", "Farmhand", "Amberwell", "Heronwade", "Hunter", "Mother", "Little", "Young", "Gardener", "The", "Captain", "Lady", "Father", "Brother", "Quiet", "Net", "Guild", "Travelling", "Grandfather", "Sailor" };
    }
}
