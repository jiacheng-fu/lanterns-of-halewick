using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Everything the game needs to know about one of the later lands, in one place. Each has a file of its own (LandHollin.cs and so on);
    /// the tables of the older lands take these on at their ends. Fields hold plain values only: whatever makes items, foes, people or quests belongs in the methods.
    public abstract class Land
    {
        /// In order of tier: the first of them is tier 8.
        public static readonly Land[] All = { new LandTangle(), new LandStrand(), new LandStair(), new LandHollin() }; public const int First = 8;
        public static Land Of(string scene) { foreach (var l in All) if (l.Id == scene) return l; return null; }
        public static Land At(int tier) => tier >= First && tier < First + All.Length ? All[tier - First] : null;
        public int Tier => First + System.Array.IndexOf(All, this);

        // ---------------------------------------------------------------- what it is
        public abstract string Id { get; }                 // the scene
        public abstract string Title { get; }              // as on the map and the gates
        public abstract string About { get; }              // one line for the map
        public virtual string Wilds => Title.Replace("The ", "the ");   // in the middle of a sentence
        public virtual string Battle => "battle";          // music in fights: Resources/Music. The calm tune is set by the scene
        public virtual string Dress => "port";             // whose clothes are worn: a cut of its own, made by Tools/make_region_folk.py
        public virtual string Cuts => null;                // which figures wear it, like "F-001 M-003": see Looks in Nerve.cs. Needed when Dress is new
        public virtual string[] Players => null;           // children who want a game (with portraits). Needed when Dress is new
        public virtual string[] Stranded => null;          // travellers in trouble (with portraits). Needed when Dress is new
        public virtual (string birds, string ground, string air, string night) Wildlife => ("crow", "", "", "");
        public virtual string[][] Talk => null;            // what people say to each other in the street
        public virtual string Lead => "Adult-M-001";       // who plays music outside its inn or fire

        // ---------------------------------------------------------------- how hard it is, and who lives there
        public abstract (float hp, float atk, float def, float xp, float gold, float spd) Level { get; }   // a common enemy here
        public abstract int Purse { get; }                 // gold in a common prize
        public abstract string[][] Foes { get; }           // groups met by day
        public abstract string[][] Nights { get; }         // only after dark
        public abstract string[][] Camps { get; }          // round a fire, the first one leads
        public abstract (string mother, string young, string name) Nest { get; }
        public abstract (string foe, string trait, string name, int level, float tough) Legend { get; }
        public abstract (string foe, string trait, string name)[] Wanted { get; }

        // ---------------------------------------------------------------- content. Called once, when the game data is made
        public virtual IEnumerable<ItemDef> Items() { yield break; }
        public virtual IEnumerable<EnemyDef> Enemies() { yield break; }   // bosses too. The land's tier is filled in for common foes
        public virtual IEnumerable<QuestDef> Quests() { yield break; }
        public virtual IEnumerable<NpcDef> Npcs() { yield break; }
        public virtual IEnumerable<FishDef> Fish() { yield break; }
        public virtual Dictionary<string, string> Wears => null;          // person, or person@scene, to the sheet they wear here
        public virtual Dictionary<string, int> Suits => null;             // quest to the level it suits
        public virtual Dictionary<string, (string who, string line)[]> Remarks => null;   // said by the party when a quest is handed in
        public virtual Dictionary<string, (string who, string line)[]> Before => null;    // said by the party in front of a boss, two lines at most
        public virtual Dictionary<string, (string quest, string line)[]> Since => null;   // what people say after a quest is done. New people, or more lines for old ones
        public virtual IEnumerable<(string id, System.Func<GameState, bool> when, (string who, string line)[] says)> Banter() { yield break; }   // on the road here
        public virtual IEnumerable<Lesson.Card> Lessons() { yield break; }   // the card for what can only be done here: page = false, group = 3. Ask for it with Lesson.Want(id)
        /// A quest of this land was handed in: a scene to play, if any.
        public virtual System.Collections.IEnumerator After(string quest) => null;

        // ---------------------------------------------------------------- short ways to write it
        protected static Objective Speak(string npc, string t) => new Objective { goal = Goal.Talk, target = npc, text = t };
        protected static Objective Kill(string e, int n, string t) => new Objective { goal = Goal.Kill, target = e, count = n, text = t };
        protected static Objective Get(string i, int n, string t) => new Objective { goal = Goal.Collect, target = i, count = n, text = t };
        protected static NpcDef N(string id, string n, string spr, params string[] l) => new NpcDef { id = id, name = n, sprite = spr, lines = l };
        protected static NpcDef Shop(string id, string n, string spr, string[] stock, params string[] l) => new NpcDef { id = id, name = n, sprite = spr, shop = stock, lines = l };
        protected static Element[] W(params Element[] e) => e;
        protected static Color C(float r, float g, float b, float a = 1) => new Color(r, g, b, a);
    }
}
