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
        public string special, summon, voice = "m_beast", place; public float specialPower, height = 1.5f; public bool specialAll, boss, flies, facesLeft; public UnityEngine.Color tint, shot;
    }

    public enum Goal { Talk, Kill, Collect }
    public class Objective { public Goal goal; public string target; public int count = 1; public string text; }

    public class QuestDef
    {
        public string id, title, summary, giver, turnIn, requires, also, recruit, start;   // start: item handed over with the offer
        public bool main;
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
            Use("bread","Farmhouse Loaf",35,"Still warm. Restores 90 HP.",90),
            Use("elixir","Star Cordial",320,"Restores 400 HP and 60 SP.",400,60),
            Use("tonic","Pine Tonic",130,"Sharp and cold. Restores 60 SP.",0,60),
            Wpn("sword4","Winterbrand",1900,"rowan",Element.Sword,34,8,"Forged where the snow never melts."),
            Wpn("staff4","Comet Staff",1900,"lyra",Element.Staff,9,38,"A sliver of a fallen star."),
            Wpn("bow4","Drakebone Bow",1900,"tobin",Element.Bow,37,6,"It creaks like something breathing."),
            Wpn("mace4","Aurora Mace",1900,"elise",Element.Staff,13,36,"Lights the snow green and gold."),
            Gear("armor4","Scaleweave Coat",1700,ItemKind.Armor,"Shed dragon scale, sewn in rows.",28,90),
            Gear("charm5","Tidepearl",900,ItemKind.Charm,"Max HP +90, Max SP +20.",0,90,20),
            Gear("charm6","Emberheart",1200,ItemKind.Charm,"Attack +12, Magic +12.",0,0,0,0,12,12),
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
            Mat("pumpkinseed","Grinning Seed",20,"It is still smiling."),
            Mat("feather","Black Feather",26,"Drinks the light around it."),
            Mat("tentacle","Curled Tentacle",34,"A delicacy, if you ask the right people."),
            Mat("ice","Everfrost Shard",55,"Will not melt, even by a fire."),
            Mat("scale","Drake Scale",90,"Warm on one side only."),
            Mat("bell","Sheep Bell",0,"Tied on with blue ribbon.",ItemKind.Key),
            Mat("cheese","Greenhollow Wheel",0,"A cheese the size of a cartwheel. Marta is waiting for it.",ItemKind.Key),
            Mat("pearl","Moon Pearl",0,"Pale, and always cool.",ItemKind.Key),
            Mat("lens","Lens Shard",0,"A slice of thick, clear glass. It bends the light even now.",ItemKind.Key),
            Mat("moth","Lantern Moth",0,"It glows like a wick that has just been trimmed.",ItemKind.Key),
            Mat("egg","Speckled Egg",0,"Still warm. Somebody is very proud of it.",ItemKind.Key),
            Mat("map","Water-stained Chart",0,"Half the coast is missing. The other half is mostly thumbprint.",ItemKind.Key),
            Mat("letter","Frozen Letter",0,"The ink never ran. It just froze.",ItemKind.Key),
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
            Foe("jack","Grinning Jack","jack",190,30,22,9,11,3,34,24,W(Element.Fire,Element.Sword),"pumpkinseed",.7f,"Seed Burst",1.1f,true),
            Foe("sporeling","Sporeling","sporeling",130,24,20,8,9,2,24,16,W(Element.Fire,Element.Dagger),"cap",.5f,"Spore Cloud",1f,true),
            Foe("octo","Shore Creeper","octo",330,40,20,14,9,3,58,36,W(Element.Bow,Element.Dagger,Element.Light),"tentacle",.6f),
            Foe("eel","Brine Eel","eel",300,22,42,12,14,3,62,38,W(Element.Fire,Element.Bow),"tentacle",.35f,"Static Coil",1.3f,true),
            Foe("serpent","Tide Serpent","serpent",720,54,34,18,11,4,120,80,W(Element.Fire,Element.Bow,Element.Sword),"hipotion",.4f,"Undertow",1.5f),
            Foe("imp","Rime Imp","imp",460,34,58,16,17,3,115,62,W(Element.Fire,Element.Dagger),"ice",.4f,"Hail Bolt",1.4f),
            Foe("harpy","Gale Harpy","harpy",520,62,26,16,19,3,125,66,W(Element.Bow,Element.Fire),"feather",.6f,"Diving Talon",1.6f),
            Foe("icegolem","Rime Golem","icegolem",1100,74,20,30,6,5,220,120,W(Element.Fire,Element.Staff),"ice",1f,"Ground Slam",1.2f,true),
            Foe("drake","Frost Drake","drake",980,68,60,24,12,5,240,140,W(Element.Fire,Element.Bow,Element.Light),"scale",.6f,"Cold Breath",1.4f,true),
            Foe("crow","Corvane, the Harvest Crow","crow",1500,38,30,14,16,5,240,240,W(Element.Bow,Element.Fire,Element.Light),"charm4",1f,"Murder of Feathers",1.15f,true,true),
            Foe("kraken","Old Hunger","kraken",4600,60,46,22,8,7,620,650,W(Element.Fire,Element.Bow,Element.Light),"charm5",1f,"Drowning Rain",1.2f,true,true),
            Foe("reddrake","Skarn, the Pass Warden","reddrake",9000,84,72,28,14,8,1000,1000,W(Element.Ice,Element.Bow,Element.Light),"charm6",1f,"Falling Embers",1.25f,true,true),
            Foe("dragon","Vharoth, the Last Winter","dragon",24000,112,104,38,17,11,3000,5000,W(Element.Fire,Element.Light,Element.Sword),"elixir",1f,"Sky of Knives",1.3f,true,true),
            Foe("drowned","The Drowned Captain","skeleton",2800,54,44,18,11,6,340,380,W(Element.Light,Element.Fire,Element.Staff),"charm3",1f,"Undertow",1.25f,true,true),
            Foe("rusk","Sir Rusk, the Toll Knight","knight",1300,36,10,16,9,5,190,220,W(Element.Staff,Element.Fire,Element.Ice),"charm2",1f,"Heavy Lunge",1.3f,true,true),
            Foe("warlord","Grukk, Goblin Warlord","warlord",2900,52,14,18,10,6,220,260,W(Element.Bow,Element.Ice,Element.Dagger),"charm4",1f,"Ground Slam",1.25f,true,true),
            Foe("golem","Mossback Sentinel","golem",2500,54,14,24,6,7,300,320,W(Element.Staff,Element.Ice,Element.Fire),"core",1f,"Rockfall",1.3f,true,true),
            Foe("witch","Morwen the Red","witch",6000,32,58,22,15,7,1000,600,W(Element.Sword,Element.Bow,Element.Light),"sigil",1f,"Crimson Rite",1.25f,true,true),
            Foe("demon","Azhural, the Red Harvest","demon",15000,88,70,30,15,9,900,1200,W(Element.Light,Element.Ice,Element.Sword),"revive",1f,"Reaping Arc",1.35f,true,true),
        }.ToDictionary(e => e.id);

        /// How each enemy looks and sounds on the map. Heights are in world units; a person is 1.6.
        static void Look(string id, float height, string voice, UnityEngine.Color shot = default, bool flies = false, bool left = false, string summon = null) { var e = Enemies[id]; e.height = height; e.voice = voice; e.shot = shot; e.flies = flies; e.facesLeft = left; e.summon = summon; }
        static GameData()
        {
            UnityEngine.Color C(float r, float g, float b) => new UnityEngine.Color(r, g, b);
            Look("slime", .85f, "m_slime"); Look("wasp", .95f, "m_bug", flies: true); Look("spider", 1.05f, "m_bug"); Look("mushroom", 1.35f, "m_slime", C(.7f, 1, .4f)); Look("goblin", 1.35f, "m_goblin"); Look("shaman", 1.45f, "m_goblin", C(.6f, 1, .35f)); Look("knight", 1.7f, "m_goblin");
            Look("skeleton", 1.6f, "m_shade"); Look("eye", 1, "m_shade", C(1, .4f, .5f), true); Look("cultist", 1.75f, "m_shade", C(.85f, .3f, 1)); Look("warlord", 2.9f, "m_goblin", C(1, .6f, .3f), summon: "goblin"); Look("golem", 3.6f, "m_giant", C(.7f, .9f, .5f)); Look("witch", 2.3f, "m_shade", C(1, .25f, .35f), summon: "cultist"); Look("demon", 4.4f, "m_beast", C(1, .4f, .15f), summon: "skeleton");
            Look("jack", 1.6f, "m_shade", C(1, .6f, .2f)); Look("sporeling", 1.1f, "m_slime", C(.7f, 1, .4f)); Look("octo", 1.4f, "m_slime"); Look("eel", 1.5f, "m_beast", C(.6f, .9f, 1)); Look("serpent", 2.4f, "m_beast", C(.4f, .8f, 1)); Look("imp", 1.15f, "m_shade", C(.6f, .9f, 1), true); Look("harpy", 1.7f, "m_beast", C(.8f, .9f, 1), true); Look("icegolem", 2.5f, "m_giant", C(.6f, .9f, 1)); Look("drake", 2.3f, "m_beast", C(.6f, .9f, 1));
            Look("drowned", 2.7f, "m_shade", C(.4f, .9f, 1), summon: "octo"); Enemies["drowned"].tint = C(.6f, .95f, 1);
            Look("rusk", 2.5f, "m_goblin", C(1, .6f, .3f), summon: "slime"); Enemies["rusk"].tint = C(1, .72f, .66f);
            Look("crow", 2.6f, "m_beast", C(.45f, .3f, .7f), true, summon: "jack"); Look("kraken", 4.2f, "m_giant", C(.3f, .7f, 1), summon: "octo"); Look("reddrake", 4, "m_beast", C(1, .45f, .15f), summon: "harpy"); Look("dragon", 5.6f, "m_beast", C(.6f, .85f, 1), summon: "drake");
            void Place(string where, params string[] ids) { foreach (var i in ids) Enemies[i].place = where; }
            Place("Lantern Rock", "drowned"); Place("Westfield", "rusk"); Place("The Whisperwood", "slime", "wasp", "spider", "mushroom", "goblin", "shaman", "warlord", "golem"); Place("The old ruins", "knight", "skeleton", "eye", "cultist", "witch", "demon"); Place("Greenhollow", "jack", "sporeling", "crow"); Place("Saltcove", "octo", "eel", "serpent", "kraken"); Place("Frostpeak", "imp", "harpy", "icegolem", "drake", "reddrake", "dragon");
        }

        /// Random encounter groups by zone tier.
        public static readonly string[][][] Encounters =
        {
            new[]{ new[]{"slime","slime"}, new[]{"slime","wasp"}, new[]{"mushroom","slime"}, new[]{"wasp","wasp"}, new[]{"mushroom","mushroom"} },
            new[]{ new[]{"goblin","goblin"}, new[]{"goblin","shaman"}, new[]{"spider","spider"}, new[]{"goblin","mushroom","goblin"}, new[]{"spider","wasp","wasp"} },
            new[]{ new[]{"skeleton","skeleton"}, new[]{"skeleton","eye"}, new[]{"cultist","skeleton"}, new[]{"knight","shaman"}, new[]{"cultist","cultist"} },
            new[]{ new[]{"jack","jack"}, new[]{"jack","wasp"}, new[]{"sporeling","sporeling"}, new[]{"sporeling","jack"}, new[]{"spider","sporeling"} },
            new[]{ new[]{"octo","octo"}, new[]{"octo","eel"}, new[]{"eel","eel"}, new[]{"serpent"}, new[]{"octo","slime","slime"} },
            new[]{ new[]{"imp","imp"}, new[]{"harpy","imp"}, new[]{"icegolem"}, new[]{"drake"}, new[]{"harpy","harpy"}, new[]{"icegolem","imp"} },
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
                offer=new[]{"My scouts found the camp. A brute called Grukk flies a red banner over it.","Watch the ground when he swings, break his guard, and stock up at the shops first."},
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
            new QuestDef{ id="e1", requires="m1", title="Uninvited Harvesters", giver="tilda", turnIn="tilda", gold=90, xp=80, items=new[]{"potion","bread"},
                summary="Redcaps are trampling the fields of Westfield, just outside the town gate. Clear out four.",
                goals=new[]{ Kill("mushroom",4,"Defeat Redcaps in the hills") },
                offer=new[]{"You came out by the town gate? Good, then you've seen our fields. What's left of them.","Redcaps. They come down from the hills in a row, like they've been invited. Four fewer would save the barley."},
                progress=new[]{"The hills are just north of the houses. Follow the lane."},
                complete=new[]{"The barley's standing up again. I'd swear it looks relieved.","You'll find most people here are easier to please than barley. Most."} },
            new QuestDef{ id="e2", requires="e1", title="The Toll Knight", giver="tilda", turnIn="tilda", gold=320, xp=240, items=new[]{"hipotion","charm1"},
                summary="A goblin in stolen plate has taken the old watchtower north of Westfield and charges everyone who passes. Put an end to it.",
                goals=new[]{ Kill("rusk",1,"Defeat Sir Rusk, the Toll Knight") },
                offer=new[]{"There's a goblin up at the old watchtower in a dead man's armour. Calls himself Sir Rusk.","He wants a toll from everyone on the Greenhollow road. Last week he charged a cow.","The armour's good, so don't trade blows with it. Break his guard first."},
                progress=new[]{"The tower stands by the lane to Greenhollow, on the left as you go up."},
                complete=new[]{"He tried to charge you too, didn't he? I can see it on your face.","The road's free again. The cow sends her regards."} },
            new QuestDef{ id="e3", requires="m1", title="Lantern Moths", giver="ivo", turnIn="ivo", gold=150, xp=140, items=new[]{"ether","tonic"},
                summary="Ivo the lantern-maker needs four Lantern Moths. They rest at old places outside the walls of Halewick.",
                goals=new[]{ Get("moth",4,"Catch Lantern Moths outside the walls") },
                offer=new[]{"See the big lantern in the square? My grandfather built it. No oil in it, never was. It's moths.","They leave in autumn and somebody has to ask them back. They like old stones, high places and quiet water.","Four would do it. Cup your hands. They don't mind, they're very polite."},
                progress=new[]{"Try the standing stones, the watchtower, the old chapel, and the cove to the south."},
                complete=new[]{"Oh, there you are, you beauties. Yes. In you go.","Come by the square tonight and look up. That's you, that is. That light's yours."} },
            new QuestDef{ id="g1", title="The Wandering Flock", giver="farmer", turnIn="farmer", gold=110, xp=110, items=new[]{"bread","bread"},
                summary="Three of Odo's sheep slipped the fence. Find them around Greenhollow and send them home.",
                goals=new[]{ Get("bell",3,"Send stray sheep home") },
                offer=new[]{"You there, with the sword! Know anything about sheep?","Three of mine walked off when those pumpkins started grinning. Walk up slow, give them a pat, and they'll trot home."},
                progress=new[]{"Listen for bells. They like long grass and bad ideas."},
                complete=new[]{"All three, and only one of them smug about it. Take some bread, it's this morning's."} },
            new QuestDef{ id="g2", title="Bad Seeds", giver="fern", turnIn="fern", gold=160, xp=170, items=new[]{"ether","hipotion"},
                summary="The pumpkins in the west field have started walking. Fern wants five of them stopped.",
                goals=new[]{ Kill("jack",5,"Defeat Grinning Jacks") },
                offer=new[]{"I planted pumpkins. I got... opinions.","They stand up at dusk and laugh at Papa's hat. Smash five and the rest might get the message."},
                progress=new[]{"They burn well. I checked."},
                complete=new[]{"Quiet at last. But something taught them to walk, and it wasn't me. There's a black shape that sits on the old barn at night."} },
            new QuestDef{ id="g3", requires="g2", title="Corvane", giver="fern", turnIn="farmer", gold=420, xp=300, items=new[]{"armor2","elixir"},
                summary="A giant crow rules the ruined barn at the far end of Greenhollow. Drive it out.",
                goals=new[]{ Kill("crow",1,"Defeat Corvane, the Harvest Crow") },
                offer=new[]{"It's a crow, only it's as tall as the barn door. Granny called it Corvane.","It wakes the fields so it never has to hunt. Please, before harvest."},
                progress=new[]{"The old barn, past the last field. Bring a bow, or a friend with one."},
                complete=new[]{"I watched it go down from the roof. Every bird in the valley started singing. This was my father's coat. It's yours."} },
            new QuestDef{ id="g4", title="A Wheel for Marta", giver="dairy", turnIn="cook", gold=140, xp=90, items=new[]{"stew","stew"}, start="cheese",
                summary="Carry a wheel of Greenhollow cheese to Marta at the market in Port Halewick.",
                goals=new[]{ Get("cheese",1,"Bring the cheese to Marta") },
                offer=new[]{"Marta's been waiting on this wheel since the road closed.","It only rolls downhill, and it only stops for walls. Would you carry it?"},
                progress=new[]{"Marta's down at the market in Halewick."},
                complete=new[]{"Is that... oh, it is. Come here, you beautiful wheel. And you, dear. Mostly the wheel."} },
            new QuestDef{ id="g5", title="Eggs for the Fair", giver="alder", turnIn="alder", gold=130, xp=120, items=new[]{"stew","tonic"},
                summary="Applewick's hens have laid all over the village. Find four eggs before the harvest fair.",
                goals=new[]{ Get("egg",4,"Find eggs around Applewick") },
                offer=new[]{"Welcome to Applewick! The fair is tomorrow, the pie table is empty, and the hens have gone on strike.","They're still laying. They're just hiding them. Four eggs would save my good name."},
                progress=new[]{"Try behind the houses. The hens think we don't know."},
                complete=new[]{"Four! And not one cracked. You've done this before.","Pie's on me tomorrow. Tonight, take this. Marta sent the recipe, so do be careful."} },
            new QuestDef{ id="c5", title="Half a Coast", giver="nerys", turnIn="bram", gold=260, xp=200, items=new[]{"hipotion","hipotion"}, start="map",
                summary="Nerys of Saltcove has kept a chart for its owner for forty years. Take it to Old Bram in Port Halewick.",
                goals=new[]{ Get("map",1,"Bring the chart to Old Bram") },
                offer=new[]{"You're going back to Halewick? Then you can end an argument.","A boy left this chart in my boat, the summer the Marrow sank. He said he'd come back for it. His name was Bram.","I'm not cross. It has only been forty years."},
                progress=new[]{"He'll be near the water. He always was."},
                complete=new[]{"Where did you... Nerys. Nerys kept it?","I drew that coast for her. I was going to show her where the good fishing was. Forty years! I had better go and apologise."} },
            new QuestDef{ id="f5", title="Quiet Rooftops", giver="sigrun", turnIn="sigrun", gold=620, xp=520, items=new[]{"elixir"},
                summary="Imps from the slopes are stealing Cinderhearth's firewood. Drive off six.",
                goals=new[]{ Kill("imp",6,"Defeat imps on Frostpeak") },
                offer=new[]{"You feel that warmth? That's nine families sharing one woodpile, and something is stealing the woodpile.","Ice imps. They don't even burn it. They just like to watch us count. Six fewer would get us through the winter."},
                progress=new[]{"They keep to the slopes above the village. Listen for giggling."},
                complete=new[]{"Everyone slept last night. The whole street. I walked up and down just to hear it.","This has been in my family since the first fire was lit here. We'd like you to have it."} },
            new QuestDef{ id="c1", title="Slippery Customers", giver="fisher", turnIn="fisher", gold=300, xp=320, items=new[]{"tonic"},
                summary="Shore Creepers are cutting the nets at Saltcove. Clear out six.",
                goals=new[]{ Kill("octo",6,"Defeat Shore Creepers") },
                offer=new[]{"Eight arms, and every one of them a thief.","They come up the beach and cut my nets. See off six and I might catch a fish this year."},
                progress=new[]{"Watch the wet sand. If it blinks, hit it."},
                complete=new[]{"First full net in a month! And one boot. Not mine, I still have both."} },
            new QuestDef{ id="c2", requires="m1", title="Pearls for Isolde", giver="noble", turnIn="noble", gold=700, xp=380, items=new[]{"charm3"},
                summary="Lady Isolde wants three Moon Pearls from the tide pools of Saltcove.",
                goals=new[]{ Get("pearl",3,"Collect Moon Pearls") },
                offer=new[]{"I am told the pools at Saltcove hold pearls that glow like the moon.","I require three. One for each ear, and one to be mysterious about."},
                progress=new[]{"Captain Wren sails to Saltcove. Do try not to smell of it afterwards."},
                complete=new[]{"Exquisite. I shall tell everyone I dived for them myself."} },
            new QuestDef{ id="c3", title="Keeper of the Light", giver="keeper", turnIn="keeper", gold=520, xp=460, items=new[]{"sword3"},
                summary="Tide Serpents circle the lighthouse. The keeper needs three gone before she can light the lamp.",
                goals=new[]{ Kill("serpent",3,"Defeat Tide Serpents") },
                offer=new[]{"Forty nights without a light. Ships are going past us blind.","The serpents hate the lamp. They've been waiting on the rocks for me to climb. Three of them."},
                progress=new[]{"Fire scares them. So does a good loud shout, but fire more."},
                complete=new[]{"There. See it turn? Somewhere out there a sailor just breathed out.","A captain left this blade as payment once. I think he'd like you to have it."} },
            new QuestDef{ id="c4", requires="c3", title="Old Hunger", giver="keeper", turnIn="keeper", gold=1100, xp=700, items=new[]{"elixir","armor3"},
                summary="The lamp has shown what the serpents were fleeing. It has come ashore at the wreck.",
                goals=new[]{ Kill("kraken",1,"Defeat Old Hunger") },
                offer=new[]{"The light found something. Out past the wreck. The serpents weren't hunting us. They were hiding.","Sailors call it Old Hunger. It has pulled itself up onto the sand."},
                progress=new[]{"At the wreck, on the north beach. Keep moving when the water falls."},
                complete=new[]{"I heard it go under. The whole sea sighed. You'll drink free in every harbour on this coast."} },
            new QuestDef{ id="f1", title="Cold Hands", giver="hermit", turnIn="hermit", gold=600, xp=650, items=new[]{"tonic","tonic"},
                summary="Rime Golems block the path to Yorun's woodpile. Break four.",
                goals=new[]{ Kill("icegolem",4,"Shatter Rime Golems") },
                offer=new[]{"You climbed up here in THAT coat? Sit. Sit by the fire.","I'd offer tea, but the golems are standing on my woodpile. Four of them. Would you?"},
                progress=new[]{"Fire softens them. Then hit them like a door that owes you money."},
                complete=new[]{"Hah! Tea for everyone. You take it with pine needles, or you don't take it at all."} },
            new QuestDef{ id="f2", title="Letters Never Sent", giver="courier", turnIn="courier", gold=650, xp=600, items=new[]{"armor3"},
                summary="A courier lost three letters in the snow on Frostpeak. Bring them back.",
                goals=new[]{ Get("letter",3,"Find frozen letters") },
                offer=new[]{"Twelve years I've carried the post over this pass. Never lost a letter. Until the harpies.","Three are still up there in the snow. Somebody is waiting for every one of them."},
                progress=new[]{"Look where the snow glows a little. The wax seals catch the light."},
                complete=new[]{"All three. This one's a birthday card. He'll be six by now, but he'll have it."} },
            new QuestDef{ id="f3", requires="f1", title="The Pass Warden", giver="hermit", turnIn="hermit", gold=2200, xp=1300, items=new[]{"elixir","elixir"},
                summary="Skarn the red drake holds the high pass. Nothing crosses without a fight.",
                goals=new[]{ Kill("reddrake",1,"Defeat Skarn, the Pass Warden") },
                offer=new[]{"There's a drake above us. Red as a forge. Skarn, the old folk call him.","He isn't guarding treasure. He's guarding a door. I'd like to know what's behind it before he dies of age."},
                progress=new[]{"The high pass, where the snow turns to ash."},
                complete=new[]{"So he's gone. Then listen, because I only want to say this once.","He kept something asleep up there. If you ever finish your business with that Red Harvest, come and see me."} },
            new QuestDef{ id="f4", requires="f3", also="m5", title="The Last Winter", giver="hermit", turnIn="hermit", gold=8000, xp=4000, items=new[]{"elixir","elixir","elixir"},
                summary="Vharoth has woken on the summit. This is the hardest fight in the land.",
                goals=new[]{ Kill("dragon",1,"Defeat Vharoth, the Last Winter") },
                offer=new[]{"You did it, then. The Red Harvest is over. And the mountain felt it.","Vharoth. The first dragon, and the last winter. It's sitting on the summit, waiting to see who was loud enough to wake it."},
                progress=new[]{"Fire, light and a good blade. And say goodbye to someone first, just in case."},
                complete=new[]{"I saw the clouds open. I've lived here sixty years and I've never seen the stars from this door.","There's nothing left on this mountain to be afraid of. Except my tea."} },
            new QuestDef{ id="i1", requires="m1", title="The Dark Lamp", giver="lampwright", turnIn="lampwright", gold=260, xp=200, items=new[]{"hipotion","ether"},
                summary="The lens of the old lighthouse broke in a storm. Three shards are caught in the flotsam around Lantern Rock. Take the boat from the harbour.",
                goals=new[]{ Get("lens",3,"Find lens shards out at sea") },
                offer=new[]{"You rowed? Nobody rows out here. Nobody has rowed out here in two years.","I'm mending the light. I've got oil, wick and patience. What I haven't got is a lens. It went out of the window in a storm, in three pieces.","They'll have snagged on the driftwood barrels. You can see the glass shine. You've got a boat, so..."},
                progress=new[]{"Look for barrels with a blue glint. One north toward the harbour, two out past the rocks."},
                complete=new[]{"Hold it up. No, higher. Oh, that's lovely. That's all three.","Come back after dark and look up. You did that."} },
            new QuestDef{ id="i2", requires="i1", title="What the Light Kept Away", giver="lampwright", turnIn="lampwright", gold=600, xp=420, items=new[]{"elixir","charm5"},
                summary="The lamp is burning again, and something has walked up out of the sea to put it out.",
                goals=new[]{ Kill("drowned",1,"Defeat the Drowned Captain") },
                offer=new[]{"There's a man in the yard. He's been standing there since the lamp came on. He's dripping.","I don't think he's come for a room."},
                progress=new[]{"He's by the tower. Light hurts him. That's rather the point of us."},
                complete=new[]{"He just looked up at it and stopped. As if he'd finally seen where he was.","Forty years on the rocks. I'll keep it burning. In case there are more of them trying to get home."} },
            new QuestDef{ id="h1", requires="m1", title="Guild Notice: Wasps", giver="registrar", turnIn="registrar", gold=90, xp=70, items=new[]{"potion","potion"},
                summary="The Hunters' Guild pays for six Needle Wasps.",
                goals=new[]{ Kill("wasp",6,"Defeat Needle Wasps") },
                offer=new[]{"Welcome to the Hunters' Guild. We have rules, a kettle, and unpaid invoices.","First notice: Needle Wasps by the forest gate. Six, please. No stingers on the desk."},
                progress=new[]{"Six wasps. The form is very clear."},
                complete=new[]{"Stamped, signed, paid. You're officially a hunter. The hat is extra."} },
            new QuestDef{ id="h2", requires="h1", title="Guild Notice: Evil Eyes", giver="registrar", turnIn="registrar", gold=420, xp=360, items=new[]{"charm1","tonic"},
                summary="The Hunters' Guild pays for five Weeping Eyes from the old ruins.",
                goals=new[]{ Kill("eye",5,"Defeat Weeping Eyes") },
                offer=new[]{"The ruins are watching people. Literally. Five Weeping Eyes, if you'd be so kind."},
                progress=new[]{"Do not make eye contact. That's policy."},
                complete=new[]{"Marvellous. I sleep facing the wall now, but marvellous."} },
            new QuestDef{ id="h3", requires="h2", title="Guild Notice: Drakes", giver="registrar", turnIn="registrar", gold=1600, xp=1100, items=new[]{"armor4"},
                summary="The Guild's highest notice: four Frost Drakes from the slopes of Frostpeak.",
                goals=new[]{ Kill("drake",4,"Defeat Frost Drakes") },
                offer=new[]{"This notice has been on the board since before I was born. Nobody has ever taken it down.","Four Frost Drakes. Frostpeak. I'll put the kettle on for when you get back. If."},
                progress=new[]{"The kettle's still on."},
                complete=new[]{"You're back! I mean, of course you're back. The Guild made this coat for whoever finished that notice. It's been waiting ninety years."} },
        };

        static NpcDef N(string id, string n, string spr, params string[] l) => new NpcDef { id = id, name = n, sprite = spr, lines = l };
        static NpcDef Shop(string id, string n, string spr, string[] stock, params string[] l) => new NpcDef { id = id, name = n, sprite = spr, shop = stock, lines = l };

        public static readonly Dictionary<string, NpcDef> Npcs = new[]
        {
            N("tilda","Tilda, Reeve of Westfield","Adult-F-003","Halewick has walls. We have Tilda. That's what they say, and I'm Tilda."),
            N("ivo","Ivo the Lantern-maker","Old-M-002","A good lantern doesn't chase the dark off. It just gives you somewhere to stand."),
            Shop("pedlar","Saffi the Pedlar","Adult-F-002",new[]{"bread","potion","hipotion","ether","tonic","bow2","mace2"},"Everything on this cart has been to more places than you have."),
            N("ef1","Garth","Adult-M-008","The forest gate is at the end of this road. You can't miss it, it has a roof on."),
            N("ef2","Merrin","Adult-F-001","North lane for Greenhollow, west road for the wood. South is just the sea being quiet."),
            N("ef3","Old Peg","Old-F-001","I can see my house from here. That's the best thing about it."),
            N("efkid1","Jory","Child-M-002","I counted all the crows. There were crow."),
            N("efkid2","Bee","Child-F-001","The big lantern in town is full of moths. Real ones!"),
            N("efhand","Dunstan","Adult-M-003","Straight rows. That's the whole secret. That and the rain."),
            new NpcDef{id="halfhost",name="Mags",sprite="Adult-F-006",inn=true,lines=new[]{"The Halfway House! Halfway to where? Depends how far you were going."}},
            N("halfguest","A Dusty Carter","Adult-M-005","Goblins, tolls, and now moths. I only wanted to sell turnips."),
            N("char1","Bartle, Charcoal Burner","Adult-M-006","You watch a mound for nine days. Take your eyes off it once and you've got a bonfire and no wages.","I hear the goblins before I see them. I smell them before that."),
            Shop("char2","Mossy Nan","Old-F-001",new[]{"potion","hipotion","ether","tonic"},"I sell what the forest gives me and what travellers drop."),
            N("char3","Cinder","Child-M-001","I'm not dirty. I'm camouflaged."),
            N("nettle1","Hob of Nettlecombe","Adult-M-002","My grandfather built this house from the stones in that field. There are still stones in that field."),
            N("nettle2","Bryony","Adult-F-006","We could move to Applewick. Then we'd have neighbours. So."),
            N("nettlekid","Little Rue","Child-F-002","I've named all the sheep. They're all called Gerald."),
            N("rest1","Old Merrin","Old-M-002","Saltcove's too busy for me. They have a street now."),
            N("rest2","Tegen","Adult-F-005","If you find a pearl out there, put it to your ear. Nothing happens, but you'll look very wise."),
            N("restkid","Pasco","Child-M-002","I nearly caught a crab. It nearly caught me."),
            N("pick1","Foreman Brannoc","Adult-M-008","Iron on the left, coal on the right, and you leave the blue stuff alone. The blue stuff hums."),
            N("pick2","Hild the Pick","Fighter-F-01","The mountain shakes and everybody looks at us. We're digging DOWN. Dragons are up."),
            N("pick3","Young Osk","Adult-M-001","My first week. Does it always growl like that?"),
            N("fold1","Aldis of Southfold","Adult-M-004","City folk count sheep to fall asleep. I count them to stay awake."),
            N("fold2","Mother Wen","Old-F-001","Wool, mutton, weather. That's all the news there is out here, and I like it."),
            N("rambler","Ottoline","Ranger-F-01","Best view on this coast is from the standing stones. Worst wind, too."),
            N("angler","Quiet Finn","Adult-M-006","Shh."),
            N("lampwright","Oriel the Lampwright","Adult-F-005","The gulls have names. That one is Trouble. So is that one."),
            N("edric","Old Edric","Old-M-001","There's a rowing boat by the steps. Take it out. The old lighthouse has been dark too long.","The sea gives, the sea takes. Mostly it takes hats."),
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
            N("farmer","Odo","Adult-M-007","Rain on the barley, sun on the hay. I ask for both and get neither."),
            N("fern","Fern","Child-F-002","The chickens have names. Don't ask which one is Dinner."),
            Shop("dairy","Hilde","Adult-F-003",new[]{"bread","stew","potion","hipotion","ether","bow2","armor2"},"Bread's this morning's. The cheese is older than you."),
            N("shepherd","Wat","Adult-M-002","Counting sheep for a living is harder than it sounds. I keep nodding off."),
            N("fisher","Tam","Adult-M-005","The tide took my hat. I'm taking it personally."),
            N("keeper","Ismay, Keeper of the Light","Old-F-001","A light's no use to the one who holds it. That's the whole job."),
            Shop("trader","Corin","Mage-M-01",new[]{"hipotion","ether","tonic","revive","sword3","staff3","bow3","mace3","armor3","charm2"},"Everything here washed up legally."),
            N("beachkid","Mo","Child-M-002","I found a shell that sounds like a cow."),
            N("hermit","Yorun","Snow-M-01","Cold keeps you honest. And slow. Mostly slow."),
            N("courier","Bex","Ranger-F-01","Rain, snow, harpies. The post is the post."),
            Shop("smith2","Dagna","Fighter-F-01",new[]{"hipotion","tonic","elixir","revive","sword4","staff4","bow4","mace4","armor4"},"I forge up here because the cold does half the work."),
            N("registrar","Registrar Penn","Noble-F-03","Notices are on the board. Complaints go in the fire."),
            N("hunter","Old Hunter Garrick","Fighter-F-02","Every beast has something it hates. Find it, and hit it with that."),
            N("grandma","Nan Tilly","Old-F-001","Pip! Nell! Boots off in the house!"),
            // people who sit in taverns and shops
            N("gull1","Old Tam","Old-M-002","This stool has been mine since the old mayor's day. The dent is me."), N("gull2","Weary Singer","Dancer-F-01","Three encores last night. One of them was for the gull."), N("forge1","Greta's Apprentice","Child-M-002","I'm allowed to hold the tongs now. Not near anything hot. But I hold them."), N("arm1","Nervous Recruit","Adult-M-006","Do I look taller in this? The last one made me look like a kettle."), N("chapel1","Quiet Widow","Old-F-001","I light one for the boats. Then one more, for whoever forgot to."),
            N("guild1","Hunter Sela","Ranger-F-01","Rule one: if it glows red, be somewhere else. There is no rule two."), N("guild2","Hunter Bodd","Fighter-M-02","I've mapped every wolf den in the hills. They keep moving. Rude."), N("farm1","Hungry Farmhand","Adult-M-001","One more slice, then the east field. I said that two slices ago."),
            N("apple2","Orchard Hand","Adult-M-008","Up a ladder since dawn. The ground feels strange. Very flat."), N("apple3","Card Player","Adult-F-006","He says he's bluffing. That's the bluff."), N("cod2","Net Mender","Adult-F-005","A good net is mostly holes. So is a good story."), N("cod3","Off-duty Sailor","Pirate-F-01","I can still feel the floor moving. It isn't, is it?"),
            N("mitten2","Snowed-in Pedlar","Adult-M-003","The pass opens tomorrow. It has opened tomorrow for nine days."), N("mitten3","Ice Cutter","Adult-F-001","Sit by the fire long enough and you remember you have toes."), N("half2","Barley Farmer","Old-M-001","Good year for barley. Bad year for conversation about anything else."), N("half3","Road Mender","Adult-M-002","I fix the road, the carts break it, the carts pay me. It's a system."),
            N("guest","A Tired Merchant","Adult-M-004","I came for one night. That was in spring."),
            N("pilgrim","A Pilgrim","Healer-F-01","I walked here from the capital. My feet have written to complain."),
            N("bard","Finnian","Bard-M-01","I'm writing a ballad about you. What rhymes with 'Rowan'?","Everything I sing is true, except the good parts."),
            N("noble","Lady Isolde","Noble-F-01","The capital is dreadful this time of year. And the others."),
            N("dancer","Zara","Dancer-F-01","Forest folk say the trees lean away from the old ruins."),
            N("pirate","Captain Wren","Pirate-F-01","Privateer, not pirate. There's paperwork."),
            N("mask","A Masked Stranger","Mask-M-01","Red on the ground means move. Hit what a foe is weak to, break its guard, then strike with everything."),
            N("kid1","Pip","Child-M-001","I'm going to be a knight! Or a gull."),
            N("kid2","Nell","Child-F-001","Pip says he saw a goblin. Pip also saw a flying cow."),
            N("kid3","Suki","Child-F-002","You can't catch me!"),
            N("t1","Townsfolk","Adult-F-001","Lovely light this evening."),
            N("t2","Townsfolk","Adult-F-002","Mind the edge of the dock."),
            N("t3","Townsfolk","Adult-F-003","The market's quieter since the raids."),
            N("t4","Townsfolk","Adult-M-001","I hauled forty crates today. My back hauled none."),
            N("t5","Townsfolk","Adult-M-002","They say the ruins glow red at night."),
            N("t6","Townsfolk","Adult-M-003","Roll at the last second. That's what my uncle always said. He was a baker."),
            N("t7","Townsfolk","Adult-M-004","Have you tried the stew? Have you survived it?"),
            N("t8","Townsfolk","Adult-M-005","Strong arms, strong ropes, strong tea."),
            N("t9","Townsfolk","Adult-M-008","The harbourmaster never sleeps. I've checked."),
            N("t11","Dockhand","Adult-M-002","Lift with your knees. That's all I know, and it took me ten years."),
            N("t12","Dockhand","Adult-M-004","Wren's boat goes out again once the road is safe."),
            N("t13","Fishmonger","Adult-F-003","Fresh this morning! Looked at me funny, too."),
            N("t14","Shopper","Adult-F-001","I came for one apple. I now own a barrel."),
            N("t15","Shopper","Noble-F-03","The striped awnings are new. Everyone pretends not to like them."),
            N("t16","Shopper","Adult-M-008","If Pia offers you the olives, take the olives."),
            N("t17","Carpenter","Adult-M-005","Half this town is scaffolding. The other half is waiting for scaffolding."),
            N("t18","Gossip","Adult-F-002","She said the ruins sing. He said it's wind. They're not speaking now."),
            N("t19","Gossip","Adult-F-006","Greta once bent a sword over her knee because it was rude."),
            N("t20","Watchman","Fighter-M-02","Quiet shift. I like a quiet shift."),
            N("t21","Watchwoman","Fighter-F-01","The hills have beasts. Hold your blade before you leave the wall."),
            N("t22","Juggler","Clown-01","I can juggle five. I can catch three."),
            N("t23","Scholar","Mage-M-01","The lighthouse is older than the town. Nobody finds that odd but me."),
            N("t24","Grandfather","Old-M-002","My knees say snow. My knees are liars."),
            N("t25","Farmer in town","Adult-M-007","Selling turnips. Trying to, anyway."),
            N("kid4","Bo","Child-M-002","If you stand still long enough, the cats come to you."),
            N("kid5","Ada","Child-F-001","I counted every boat. There's nine. One is sunk, but I still count it."),
            N("alder","Alder, Reeve of Applewick","Adult-M-008","Every house here leans a little. We call it character. The carpenter calls it Tuesday."),
            N("miller","Miller","Adult-M-003","Flour in the hair means honest work. Or a very bad sneeze."),
            N("weaver","Weaver","Adult-F-001","Red for weddings, blue for boats, brown for everyone who can't decide."),
            N("appleboy","Rudd","Child-M-001","I can climb every roof in Applewick. I've only fallen off most of them."),
            N("applegirl","Posy","Child-F-002","The chicken with the mean face is called Mayor."),
            N("oldapple","Granny Pippin","Old-F-001","I planted the first tree. Then the second, to keep it company."),
            N("cartman","Carter","Adult-M-005","The road to Halewick is open again. My knees wish it wasn't."),
            N("gardener","Gardener","Adult-F-006","Talk to the roses. They're better listeners than my brother."),
            new NpcDef{id="applehost",name="Bramley the Innkeeper",sprite="Adult-M-009",inn=true,lines=new[]{"Mind your head. The beam's older than the building. Twenty gold a night."}},
            N("appleguest","Travelling Cook","Adult-F-003","I came to learn the secret of the apple bread. It's apples. I feel so foolish."),
            N("nerys","Nerys","Adult-F-005","The houses are white so the boats can find us. The roofs are blue so the gulls can't."),
            N("netmaker","Netmaker","Adult-F-002","A net is just a lot of holes that agree with each other."),
            Shop("fishwife","Morwenna","Adult-F-004",new[]{"stew","potion","hipotion","ether","tonic","revive"},"Fresh today. Well. Fresh to you."),
            N("oldsalt","Old Salt","Old-M-001","I retired from the sea. It keeps visiting."),
            N("diver","Diver","Pirate-F-01","There's a bell on the bottom of the bay. Some nights it rings."),
            N("saltgirl","Limpet","Child-F-001","That's not my real name. My real name is Lady Limpet."),
            N("painter","House Painter","Adult-M-004","White, white, white, and then on Fridays, white."),
            new NpcDef{id="codhost",name="Jory the Innkeeper",sprite="Adult-M-007",inn=true,lines=new[]{"You'll fall asleep to the waves. You'll wake up to the gulls. Twenty gold."}},
            N("codguest","Shipwrecked Poet","Bard-M-01","I have rhymed 'sea' with 'sea' eleven times. I am very close to something."),
            N("sigrun","Sigrun, Keeper of the Fire","Fighter-F-02","The first fire in Cinderhearth was lit two hundred years ago. It has never gone out. We take turns."),
            N("chopper","Woodchopper","Adult-M-006","Chop wood, carry wood, stack wood, count wood. Swear. Chop wood."),
            N("furrier","Furrier","Adult-F-006","Two pairs of socks. That's the whole secret of the mountain."),
            N("snowkid","Kett","Child-M-002","My snowman is taller than me. I think he's planning something."),
            N("snowkid2","Runa","Child-F-002","If you lick the well, your tongue stays there. Kett knows."),
            N("oldfrost","Grandfather Holm","Old-M-002","The dragon was here before the village. We try to be polite about it."),
            N("lookout","Lookout","Ranger-M-01","If the snow starts walking downhill, run. If it starts flying, run faster."),
            new NpcDef{id="mittenhost",name="Ulla the Innkeeper",sprite="Adult-F-004",inn=true,lines=new[]{"Boots by the fire, blades by the door. Twenty gold, and the blankets are heavy."}},
            N("mittenguest","Half-frozen Scholar","Mage-F-01","I came up to study the ice. The ice, it turns out, was studying me."),
            N("v1","Villager","Adult-M-001","Everyone knows everyone here. It saves on introductions."),
            N("v2","Villager","Adult-F-002","I only came out for bread. That was this morning."),
            N("v3","Villager","Adult-F-006","If you hear shouting, that's just my husband being pleased about something."),
            N("v4","Villager","Adult-M-004","Prices are fair. My face when I hear them is not."),
            N("v5","Villager","Adult-F-003","Best view in the village from up here. You can see who's late."),
            N("v6","Villager","Adult-M-002","The stairs keep me young. My knees disagree."),
            N("v7","Villager","Child-M-001","I'm hiding. If anyone asks, you never saw a barrel with feet."),
            N("v8","Villager","Old-F-001","Come in out of the wind, dear. Or don't, but close the gate."),
            N("woodcutter","Woodcutter","Adult-M-006","I only cut the ones that have already fallen. The others get upset."),
            N("scout","Guild Scout","Ranger-F-01","Goblins past the second bend. Bones past the camp. Turn round past that."),
            N("herbalist","Herbalist","Adult-F-004","Everything here is either medicine or a very bad day."),
            N("hand1","Farmhand","Adult-M-001","These furrows are straight. Say they're straight."),
            N("hand2","Farmhand","Adult-F-005","The jacks don't like the light. Work at noon, that's my trick."),
            N("hand3","Farmhand","Adult-M-003","Best cheese in the valley. Only cheese in the valley."),
            N("kid6","Tansy","Child-F-001","That cow's called Duchess. She knows."),
            N("sailor1","Sailor","Adult-M-002","Three days in port, and the ground still moves."),
            N("sailor2","Sailor","Adult-M-009","I've seen Old Hunger. One arm of it. That was plenty."),
            N("net","Net-mender","Adult-F-002","Over, under, through, swear, repeat."),
            N("sunhat","Holidaymaker","Noble-F-03","They told me it was quiet here. There are tentacles."),
            N("climber","Climber","Fighter-F-02","Everyone asks why I climb it. Nobody asks how my toes are."),
            N("trapper","Trapper","Adult-M-005","Tracks that size, you don't set a trap. You set a table and apologise."),
            N("t10","Townsfolk","Old-F-001","In my day the goblins said please."),
        }.ToDictionary(n => n.id);

        public static QuestDef Quest(string id) => Quests.First(q => q.id == id);
    }
}
