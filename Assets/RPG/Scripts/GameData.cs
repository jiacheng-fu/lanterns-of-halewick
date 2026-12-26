using System.Collections.Generic;
using System.Linq;

namespace RPG
{
    public enum Element { Sword, Bow, Staff, Dagger, Fire, Ice, Light, Dark }
    public enum ItemKind { Consumable, Weapon, Armor, Charm, Material, Key }
    public enum Target { Enemy, AllEnemies, Ally, AllAllies, Self }

    public class ItemDef
    {
        public string id, name, desc; public ItemKind kind; public int price;
        public int hp, sp, atk, mag, def, spd; public bool revive;
        public string onlyFor;                 // member id, or null for anyone
        public Element element;                // damage type for weapons
    }

    public class SkillDef
    {
        public string id, name, desc; public int cost, level; public float power;
        public Element element; public Target target; public bool heal, magic; public int hits = 1;
        public float buffAtk, buffDef;         // buffs last three turns
    }

    public class MemberDef
    {
        public string id, name, role, sprite; public Element weapon;
        public int hp, sp, atk, mag, def, spd; public float gHp, gSp, gAtk, gMag, gDef, gSpd;
        public string[] skills; public string startWeapon, startArmor;
    }

    public class EnemyDef
    {
        public string id, name, sprite; public int hp, atk, mag, def, spd, shield, xp, gold;
        public Element[] weak; public string drop; public float dropChance;
        public string special; public float specialPower; public bool specialAll, boss;
    }

    public enum Goal { Talk, Kill, Collect }
    public class Objective { public Goal goal; public string target; public int count = 1; public string text; }

    public class QuestDef
    {
        public string id, title, summary, giver, turnIn, requires, recruit; public bool main;
        public Objective[] goals; public int gold, xp; public string[] items = new string[0];
        public string[] offer, progress, complete;
    }

    public class NpcDef
    {
        public string id, name, sprite; public string[] lines; public string[] shop; public bool inn;
        public string afterQuest; public string[] afterLines;   // replaces lines once a quest is done
    }

    /// All game content lives here. Add an entry and it shows up in game.
    public static class GameData
    {
        static ItemDef Use(string id, string n, int price, string d, int hp = 0, int sp = 0, bool rev = false) =>
            new ItemDef { id = id, name = n, price = price, desc = d, hp = hp, sp = sp, revive = rev, kind = ItemKind.Consumable };
        static ItemDef Wpn(string id, string n, int price, string who, Element e, int atk, int mag, string d) =>
            new ItemDef { id = id, name = n, price = price, onlyFor = who, element = e, atk = atk, mag = mag, desc = d, kind = ItemKind.Weapon };
        static ItemDef Gear(string id, string n, int price, ItemKind k, string d, int def = 0, int hp = 0, int sp = 0, int spd = 0, int atk = 0, int mag = 0) =>
            new ItemDef { id = id, name = n, price = price, kind = k, desc = d, def = def, hp = hp, sp = sp, spd = spd, atk = atk, mag = mag };
        static ItemDef Mat(string id, string n, int price, string d, ItemKind k = ItemKind.Material) =>
            new ItemDef { id = id, name = n, price = price, desc = d, kind = k };

        public static readonly Dictionary<string, ItemDef> Items = new[]
        {
            Use("potion","Healing Grape",20,"Restores 60 HP.",60),
            Use("hipotion","Healing Bunch",70,"Restores 180 HP.",180),
            Use("ether","Plum of Insight",45,"Restores 25 SP.",0,25),
            Use("revive","Olive of Life",90,"Revives a fallen ally with 80 HP.",80,0,true),
            Use("stew","Harbour Stew",55,"Hearty. Restores 120 HP and 15 SP.",120,15),
            Wpn("sword1","Worn Sword",40,"rowan",Element.Sword,4,0,"Seen better days."),
            Wpn("sword2","Harbourguard Blade",220,"rowan",Element.Sword,11,0,"Standard issue, well balanced."),
            Wpn("sword3","Tidecleaver",620,"rowan",Element.Sword,21,4,"Folded steel with a wave pattern."),
            Wpn("staff1","Ash Staff",40,"lyra",Element.Staff,2,5,"Smells faintly of smoke."),
            Wpn("staff2","Emberwood Staff",240,"lyra",Element.Staff,4,13,"Warm to the touch."),
            Wpn("staff3","Astral Rod",640,"lyra",Element.Staff,6,24,"Stars drift inside the crystal."),
            Wpn("bow1","Hunting Bow",40,"tobin",Element.Bow,5,0,"Simple and reliable."),
            Wpn("bow2","Yew Longbow",230,"tobin",Element.Bow,13,0,"Takes a strong arm to draw."),
            Wpn("bow3","Galewing",630,"tobin",Element.Bow,23,3,"The string hums before a storm."),
            Wpn("mace1","Pilgrim's Rod",40,"elise",Element.Staff,3,4,"Carved with old prayers."),
            Wpn("mace2","Dawn Sceptre",240,"elise",Element.Staff,6,12,"Glows at sunrise."),
            Wpn("mace3","Saint's Beacon",640,"elise",Element.Staff,9,23,"Said to have lit the first lighthouse."),
            Gear("armor1","Traveller's Coat",50,ItemKind.Armor,"Keeps the rain off.",4),
            Gear("armor2","Studded Jerkin",210,ItemKind.Armor,"Tough leather.",10,20),
            Gear("armor3","Mariner's Mail",580,ItemKind.Armor,"Light rings, will not rust.",18,50),
            Gear("charm1","Swift Feather",160,ItemKind.Charm,"Speed +5.",0,0,0,5),
            Gear("charm2","Sailor's Knot",160,ItemKind.Charm,"Max HP +50.",0,50),
            Gear("charm3","Scholar's Ring",260,ItemKind.Charm,"Magic +8, Max SP +12.",0,0,12,0,0,8),
            Gear("charm4","Wolf Fang",260,ItemKind.Charm,"Attack +8.",0,0,0,0,8),
            Mat("jelly","Slime Jelly",12,"Wobbles. Alchemists pay for it."),
            Mat("chitin","Chitin Plate",18,"Shed by something large."),
            Mat("bone","Old Bone",15,"Better not to ask."),
            Mat("ear","Goblin Trinket",22,"Stolen, then stolen back."),
            Mat("core","Stone Core",80,"Heavy, and faintly warm."),
            Mat("herb","Moonherb",10,"Opens only in forest shade.",ItemKind.Key),
            Mat("cap","Redcap Mushroom",10,"Delicious once boiled. Twice.",ItemKind.Key),
            Mat("net","Mended Net",0,"Old Bram's favourite fishing net.",ItemKind.Key),
            Mat("sigil","Crimson Sigil",0,"A cult seal. It pulses like a heart.",ItemKind.Key),
        }.ToDictionary(i => i.id);

        static SkillDef Hit(string id, string n, int lv, int cost, float pow, Element e, bool magic, Target t, string d, int hits = 1) =>
            new SkillDef { id = id, name = n, level = lv, cost = cost, power = pow, element = e, magic = magic, target = t, desc = d, hits = hits };

        public static readonly Dictionary<string, SkillDef> Skills = new[]
        {
            Hit("cross","Cross Slash",1,6,.85f,Element.Sword,false,Target.Enemy,"Two sword strikes on one foe.",2),
            Hit("sweep","Harbour Sweep",3,9,1.1f,Element.Sword,false,Target.AllEnemies,"Sword attack on all foes."),
            new SkillDef{id="rally",name="Rally",level=5,cost=8,target=Target.AllAllies,buffAtk=.3f,desc="Raises the party's damage for 3 turns."},
            Hit("tide","Breaking Tide",8,18,.8f,Element.Sword,false,Target.Enemy,"Four sword strikes on one foe.",4),
            Hit("fire","Fireball",1,7,1.5f,Element.Fire,true,Target.Enemy,"Fire damage to one foe."),
            Hit("ice","Icicle",2,7,1.5f,Element.Ice,true,Target.Enemy,"Ice damage to one foe."),
            Hit("blaze","Wildfire",5,14,1.3f,Element.Fire,true,Target.AllEnemies,"Fire damage to all foes."),
            Hit("bliz","Blizzard",7,16,1.4f,Element.Ice,true,Target.AllEnemies,"Ice damage to all foes."),
            Hit("dshot","Double Shot",1,6,.8f,Element.Bow,false,Target.Enemy,"Two arrows at one foe.",2),
            Hit("stab","Hidden Knife",2,5,1.5f,Element.Dagger,false,Target.Enemy,"Dagger strike on one foe."),
            Hit("rain","Arrow Rain",5,13,.7f,Element.Bow,false,Target.AllEnemies,"Two volleys at all foes.",2),
            Hit("snipe","True Aim",7,16,3.4f,Element.Bow,false,Target.Enemy,"One devastating arrow."),
            new SkillDef{id="heal",name="Mend",level=1,cost=6,power=1.9f,heal=true,magic=true,target=Target.Ally,desc="Heals one ally."},
            Hit("holy","Luminance",1,7,1.4f,Element.Light,true,Target.Enemy,"Light damage to one foe."),
            new SkillDef{id="ward",name="Lantern Ward",level=4,cost=9,target=Target.AllAllies,buffDef=.35f,desc="Party takes less damage for 3 turns."},
            new SkillDef{id="healall",name="Mending Light",level=6,cost=15,power=1.4f,heal=true,magic=true,target=Target.AllAllies,desc="Heals the whole party."},
        }.ToDictionary(s => s.id);

        public static readonly Dictionary<string, MemberDef> Members = new[]
        {
            new MemberDef{id="rowan",name="Rowan",role="Swordsman",sprite="Fighter-M-01",weapon=Element.Sword,hp=130,sp=26,atk=15,mag=6,def=9,spd=10,
                gHp=24,gSp=3,gAtk=3.2f,gMag=.8f,gDef=2,gSpd=1,skills=new[]{"cross","sweep","rally","tide"},startWeapon="sword1",startArmor="armor1"},
            new MemberDef{id="lyra",name="Lyra",role="Mage",sprite="Mage-F-01",weapon=Element.Staff,hp=90,sp=46,atk=7,mag=16,def=6,spd=9,
                gHp=15,gSp=6,gAtk=1,gMag=3.4f,gDef=1.3f,gSpd=1,skills=new[]{"fire","ice","blaze","bliz"},startWeapon="staff1",startArmor="armor1"},
            new MemberDef{id="tobin",name="Tobin",role="Ranger",sprite="Ranger-M-01",weapon=Element.Bow,hp=108,sp=30,atk=14,mag=6,def=7,spd=14,
                gHp=19,gSp=4,gAtk=3,gMag=.7f,gDef=1.6f,gSpd=1.6f,skills=new[]{"dshot","stab","rain","snipe"},startWeapon="bow1",startArmor="armor1"},
            new MemberDef{id="elise",name="Elise",role="Cleric",sprite="Healer-F-01",weapon=Element.Staff,hp=100,sp=42,atk=8,mag=14,def=8,spd=8,
                gHp=18,gSp=5,gAtk=1.2f,gMag=3,gDef=1.7f,gSpd=.9f,skills=new[]{"heal","holy","ward","healall"},startWeapon="mace1",startArmor="armor1"},
        }.ToDictionary(m => m.id);

        static EnemyDef Foe(string id, string n, string spr, int hp, int atk, int mag, int def, int spd, int sh, int xp, int gold, Element[] weak,
            string drop, float ch, string sp = null, float spw = 1.5f, bool all = false, bool boss = false) =>
            new EnemyDef { id = id, name = n, sprite = spr, hp = hp, atk = atk, mag = mag, def = def, spd = spd, shield = sh, xp = xp, gold = gold, weak = weak,
                drop = drop, dropChance = ch, special = sp, specialPower = spw, specialAll = all, boss = boss };
        static Element[] W(params Element[] e) => e;

        public static readonly Dictionary<string, EnemyDef> Enemies = new[]
        {
            Foe("slime","Green Slime","slime",60,13,6,4,5,2,14,9,W(Element.Sword,Element.Fire),"jelly",.7f),
            Foe("wasp","Needle Wasp","wasp",48,15,6,3,15,2,17,10,W(Element.Bow,Element.Ice),"chitin",.4f,"Venom Dart",1.5f),
            Foe("spider","Bristle Spider","spider",150,25,6,8,9,3,22,13,W(Element.Fire,Element.Dagger,Element.Staff),"chitin",.6f),
            Foe("mushroom","Redcap","mushroom",75,15,14,5,4,2,18,9,W(Element.Fire,Element.Sword),"cap",1f,"Spore Cloud",.9f,true),
            Foe("goblin","Goblin Raider","goblin",165,27,6,10,10,3,26,20,W(Element.Sword,Element.Bow,Element.Ice),"ear",.7f),
            Foe("shaman","Goblin Shaman","shaman",140,14,27,8,11,3,30,24,W(Element.Dagger,Element.Bow,Element.Light),"ether",.35f,"Hex Bolt",1.5f),
            Foe("knight","Goblin Knight","knight",480,48,8,20,9,4,90,48,W(Element.Staff,Element.Fire,Element.Ice),"ear",1f,"Heavy Lunge",1.7f),
            Foe("skeleton","Restless Bones","skeleton",420,50,8,14,10,3,75,34,W(Element.Staff,Element.Light,Element.Fire),"bone",.8f),
            Foe("eye","Weeping Eye","eye",340,18,40,12,14,3,80,38,W(Element.Bow,Element.Light),"ether",.3f,"Baleful Gaze",1.4f,true),
            Foe("cultist","Crimson Acolyte","cultist",480,24,48,15,13,4,100,55,W(Element.Sword,Element.Light,Element.Dagger),"ether",.4f,"Dark Flame",1.6f),
            Foe("warlord","Grukk, Goblin Warlord","warlord",2900,52,14,18,10,6,220,260,W(Element.Bow,Element.Ice,Element.Dagger),"charm4",1f,"Ground Slam",1.25f,true,true),
            Foe("golem","Mossback Sentinel","golem",2500,54,14,24,6,7,300,320,W(Element.Staff,Element.Ice,Element.Fire),"core",1f,"Rockfall",1.3f,true,true),
            Foe("witch","Morwen the Red","witch",6000,34,66,22,15,7,1000,600,W(Element.Sword,Element.Bow,Element.Light),"sigil",1f,"Crimson Rite",1.25f,true,true),
            Foe("demon","Azhural, the Red Harvest","demon",15000,88,70,30,15,9,900,1200,W(Element.Light,Element.Ice,Element.Sword),"revive",1f,"Reaping Arc",1.35f,true,true),
        }.ToDictionary(e => e.id);

        /// Random encounter groups by zone tier.
        public static readonly string[][][] Encounters =
        {
            new[]{ new[]{"slime","slime"}, new[]{"slime","wasp"}, new[]{"mushroom","slime"}, new[]{"wasp","wasp"}, new[]{"mushroom","mushroom"} },
            new[]{ new[]{"goblin","goblin"}, new[]{"goblin","shaman"}, new[]{"spider","spider"}, new[]{"goblin","mushroom","goblin"}, new[]{"spider","wasp","wasp"} },
            new[]{ new[]{"skeleton","skeleton"}, new[]{"skeleton","eye"}, new[]{"cultist","skeleton"}, new[]{"knight","shaman"}, new[]{"cultist","cultist"} },
        };

        static Objective Talk(string npc, string t) => new Objective { goal = Goal.Talk, target = npc, text = t };
        static Objective Kill(string e, int n, string t) => new Objective { goal = Goal.Kill, target = e, count = n, text = t };
        static Objective Get(string i, int n, string t) => new Objective { goal = Goal.Collect, target = i, count = n, text = t };

        public static readonly QuestDef[] Quests =
        {
            new QuestDef{ id="m1", main=true, title="A New Shore", giver="edric", turnIn="mayor", gold=60, xp=30, items=new[]{"potion","potion"},
                summary="Old Edric says the harbourmaster is hiring swords. Find Harbourmaster Maren in town.",
                goals=new[]{ Talk("mayor","Speak with Harbourmaster Maren") },
                offer=new[]{"Off the boat with a sword on your hip, eh? Welcome to Port Halewick.","Harbourmaster Maren has been asking after anyone who can swing one of those.","Follow the road up into town. And stay off the water's edge, it's deeper than it looks."},
                progress=new[]{"Maren's in the middle of town. Can't miss the gown."},
                complete=new[]{"You're the one Edric sent? Good. I was starting to think nobody would come.","Here, an advance. I need you standing, not starving."} },
            new QuestDef{ id="m2", main=true, requires="m1", title="Trouble in the Whisperwood", giver="mayor", turnIn="mayor", gold=180, xp=120, items=new[]{"hipotion"},
                summary="Goblins are raiding the forest road. Thin them out, then report to Maren.",
                goals=new[]{ Kill("goblin",4,"Defeat Goblin Raiders") },
                offer=new[]{"Our forest road is closed. Goblins, bold ones, hitting every cart in the Whisperwood.","Take the town gate into the forest and drive off four of the raiders.","And don't go alone. Lyra the mage has been itching for an excuse."},
                progress=new[]{"The Whisperwood is through the town gate. Watch for the raiders deeper in."},
                complete=new[]{"Four fewer. The carts are moving again.","But the survivors talk of a warlord. Goblins don't organise. Someone is feeding them orders."} },
            new QuestDef{ id="m3", main=true, requires="m2", title="The Warlord's Banner", giver="mayor", turnIn="mayor", gold=350, xp=220, items=new[]{"charm2"},
                summary="Grukk the goblin warlord camps in the Whisperwood. End the raids for good.",
                goals=new[]{ Kill("warlord",1,"Defeat Grukk, Goblin Warlord") },
                offer=new[]{"My scouts found the camp. A brute called Grukk flies a red banner over it.","Break his guard before you trade blows, and stock up at the shops first."},
                progress=new[]{"Grukk's camp is deep in the Whisperwood, under the red banner."},
                complete=new[]{"You did it! The whole harbour is talking.","This banner, though. That's no goblin mark. It's a cult sigil. I hoped never to see it again."} },
            new QuestDef{ id="m4", main=true, requires="m3", title="The Robed Shadow", giver="mayor", turnIn="mayor", gold=900, xp=1100, items=new[]{"revive","revive"},
                summary="The Crimson Rite gathers in the ruins beyond the forest. Stop Morwen the Red.",
                goals=new[]{ Kill("witch",1,"Defeat Morwen the Red") },
                offer=new[]{"The Crimson Rite. They tried to wake something under these hills in my grandmother's day.","Their leader, Morwen, is in the old ruins past the goblin camp. Stop her before she finishes."},
                progress=new[]{"The ruins lie at the far end of the Whisperwood. Be careful."},
                complete=new[]{"Morwen is gone? Then why is that sigil still beating?","Oh no. She wasn't leading the rite. She was the last offering."} },
            new QuestDef{ id="m5", main=true, requires="m4", title="The Red Harvest", giver="mayor", turnIn="mayor", gold=2000, xp=1000,
                summary="Azhural has woken in the ruins. Everything ends here.",
                goals=new[]{ Kill("demon",1,"Defeat Azhural, the Red Harvest") },
                offer=new[]{"It's awake. Azhural, the Red Harvest. The ground is shaking all the way to the docks.","There's no army coming. There's you. Whatever you need from this town, take it."},
                progress=new[]{"It waits in the ruins. Go when you're ready, and come back to us."},
                complete=new[]{"The tremors stopped. I watched the sky turn blue again from the pier.","Port Halewick will remember you, every one of you. Now sit down. Drinks are on the harbour, forever."} },

            new QuestDef{ id="s1", title="A Spark of Trouble", giver="lyra", turnIn="lyra", recruit="lyra", gold=40, xp=40,
                summary="Lyra will join you if you can prove yourself against the forest's slimes.",
                goals=new[]{ Kill("slime",3,"Defeat Green Slimes") },
                offer=new[]{"You're heading into the Whisperwood? Take me with you!","Fine, fine. Prove you won't faint first. Clear out three slimes by the gate and I'm yours."},
                progress=new[]{"Three slimes. Try hitting what they're weak to, it cracks their guard."},
                complete=new[]{"Ha! You're covered in jelly. I like you.","Right then. Fire on the left, ice on the right. Let's go."} },
            new QuestDef{ id="s2", title="Moonherb Remedy", giver="elise", turnIn="elise", recruit="elise", gold=60, xp=80, items=new[]{"ether"},
                summary="Elise needs three Moonherbs from the Whisperwood to treat the sick.",
                goals=new[]{ Get("herb",3,"Gather Moonherbs") },
                offer=new[]{"Please, a moment? Half the dockhands are down with fever.","Moonherb would cure them. It glows blue under the forest trees. Could you bring me three?"},
                progress=new[]{"The Moonherbs glow blue. Look beneath the trees in the Whisperwood."},
                complete=new[]{"These are perfect. They'll be on their feet by morning.","You go where people get hurt. That's where I should be too. Let me come with you."} },
            new QuestDef{ id="s3", title="The Ranger's Wager", giver="tobin", turnIn="tobin", recruit="tobin", gold=80, xp=80,
                summary="Tobin bets you can't bring down three Bristle Spiders.",
                goals=new[]{ Kill("spider",3,"Defeat Bristle Spiders") },
                offer=new[]{"Name's Tobin. Best shot in Halewick. Only shot in Halewick, lately.","Wager for you: take down three Bristle Spiders, and I'll carry your bags. And a bow."},
                progress=new[]{"Spiders nest deeper in the wood. They hate fire."},
                complete=new[]{"Three? I lost that bet on purpose, you know.","A deal's a deal. I'll watch your back. From very far away."} },
            new QuestDef{ id="s4", title="Harbour Stew", giver="cook", turnIn="cook", gold=120, xp=70, items=new[]{"stew","stew","stew"},
                summary="Marta the cook wants Redcap mushrooms for her famous stew.",
                goals=new[]{ Get("cap",3,"Collect Redcap Mushrooms") },
                offer=new[]{"No mushrooms, no stew. No stew, no sailors. No sailors, no Marta!","Bring me three Redcaps. Careful, the big ones bite back."},
                progress=new[]{"Redcaps, love. Red. Caps. In the forest."},
                complete=new[]{"Look at the size of them! Take some stew for the road. It's mostly not dangerous."} },
            new QuestDef{ id="s5", title="Old Bram's Net", giver="bram", turnIn="bram", gold=90, xp=60, items=new[]{"charm1"},
                summary="Bram's favourite net has gone missing somewhere around town.",
                goals=new[]{ Get("net",1,"Find Bram's net in town") },
                offer=new[]{"Forty years I've had that net. Forty! And some gull-brained apprentice left it lying about town.","If you spot it, bring it home, would you?"},
                progress=new[]{"It's a net. It's got holes in it. The right kind."},
                complete=new[]{"There's my beauty! Here, I found this feather in a marlin once. Don't ask."} },
            new QuestDef{ id="s6", requires="m2", title="Bounty: Mossback", giver="guard", turnIn="guard", gold=500, xp=260, items=new[]{"armor3"},
                summary="A stone Sentinel blocks an old forest path. The guard has posted a bounty.",
                goals=new[]{ Kill("golem",1,"Defeat the Mossback Sentinel") },
                offer=new[]{"You handle yourself well. Want real work?","There's a stone thing in the Whisperwood, big as a house. It broke my spear. And my arm.","Bounty's five hundred and a mail shirt."},
                progress=new[]{"Slow, but it hits like a falling wall. Staves and spells crack it."},
                complete=new[]{"You actually did it. I had money on the rock. Here, you earned this."} },
            new QuestDef{ id="s7", requires="m3", title="Laid to Rest", giver="priest", turnIn="priest", gold=260, xp=200, items=new[]{"charm3"},
                summary="The dead are walking in the ruins. Give six of them peace.",
                goals=new[]{ Kill("skeleton",6,"Lay Restless Bones to rest") },
                offer=new[]{"Those bones in the ruins were our own people once.","Would you lay six of them to rest? Light and fire are kindest."},
                progress=new[]{"May they sleep soon."},
                complete=new[]{"I heard the bells ring by themselves this morning. Thank you."} },
        };

        static NpcDef N(string id, string n, string spr, params string[] l) => new NpcDef { id = id, name = n, sprite = spr, lines = l };
        static NpcDef Shop(string id, string n, string spr, string[] stock, params string[] l) => new NpcDef { id = id, name = n, sprite = spr, shop = stock, lines = l };

        public static readonly Dictionary<string, NpcDef> Npcs = new[]
        {
            N("edric","Old Edric","Old-M-001","The sea gives, the sea takes. Mostly it takes hats."),
            new NpcDef{id="mayor",name="Harbourmaster Maren",sprite="Noble-F-02",lines=new[]{"Halewick stands because its people do."},afterQuest="m5",afterLines=new[]{"To the heroes of Port Halewick! Stay as long as you like."}},
            N("lyra","Lyra","Mage-F-01","I'm only allowed to practise near water now. Long story."),
            N("elise","Elise","Healer-F-01","Rest, water, and Moonherb. In that order."),
            N("tobin","Tobin","Ranger-M-01","Wind's from the east. That's either useful or it isn't."),
            N("cook","Marta","Adult-F-006","Eat something! You look like a mast with no sail."),
            N("bram","Old Bram","Old-M-002","Fish are honest. They never say they'll call back."),
            N("guard","Sergeant Holt","Fighter-M-02","Keep your blade sheathed inside the walls."),
            N("priest","Father Anselm","Healer-M-01","The lighthouse is a kind of prayer, I think."),
            Shop("smith","Greta the Smith","Adult-F-004",new[]{"sword1","sword2","sword3","staff2","staff3","bow2","bow3","mace2","mace3"},"Steel doesn't lie. Haggling does."),
            Shop("armorer","Osric","Adult-M-006",new[]{"armor1","armor2","armor3","charm1","charm2","charm3","charm4"},"If you can still complain, the armour worked."),
            Shop("grocer","Pia","Adult-F-005",new[]{"potion","hipotion","ether","revive","stew"},"Fresh fruit! Some of it practically brings back the dead."),
            new NpcDef{id="innkeeper",name="Hobb the Innkeeper",sprite="Adult-M-009",inn=true,lines=new[]{"Beds are clean. Mostly. Twenty gold a night."}},
            N("bard","Finnian","Bard-M-01","I'm writing a ballad about you. What rhymes with 'Rowan'?","Everything I sing is true, except the good parts."),
            N("noble","Lady Isolde","Noble-F-01","The capital is dreadful this time of year. And the others."),
            N("dancer","Zara","Dancer-F-01","Forest folk say the trees lean away from the old ruins."),
            N("pirate","Captain Wren","Pirate-F-01","Privateer, not pirate. There's paperwork."),
            N("mask","A Masked Stranger","Mask-M-01","Foes show you their weakness if you listen. Break their guard, then strike with everything."),
            N("kid1","Pip","Child-M-001","I'm going to be a knight! Or a gull."),
            N("kid2","Nell","Child-F-001","Pip says he saw a goblin. Pip also saw a flying cow."),
            N("kid3","Suki","Child-F-002","You can't catch me!"),
            N("t1","Townsfolk","Adult-F-001","Lovely light this evening."),
            N("t2","Townsfolk","Adult-F-002","Mind the edge of the dock."),
            N("t3","Townsfolk","Adult-F-003","The market's quieter since the raids."),
            N("t4","Townsfolk","Adult-M-001","I hauled forty crates today. My back hauled none."),
            N("t5","Townsfolk","Adult-M-002","They say the ruins glow red at night."),
            N("t6","Townsfolk","Adult-M-003","Boost before a big hit. That's what my uncle always said. He was a baker."),
            N("t7","Townsfolk","Adult-M-004","Have you tried the stew? Have you survived it?"),
            N("t8","Townsfolk","Adult-M-005","Strong arms, strong ropes, strong tea."),
            N("t9","Townsfolk","Adult-M-008","The harbourmaster never sleeps. I've checked."),
            N("t10","Townsfolk","Old-F-001","In my day the goblins said please."),
        }.ToDictionary(n => n.id);

        public static QuestDef Quest(string id) => Quests.First(q => q.id == id);
    }
}
