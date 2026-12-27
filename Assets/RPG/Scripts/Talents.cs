using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// One step on a hero's tree. Fx names an effect that Member, Hero, Rules or Combat asks for with Perk.
    public class TalentDef
    {
        public string id, who, name, desc, icon; public int branch, row; public string art; public (string fx, float v)[] fx;
        public int Cost => new[] { 1, 1, 1, 2, 2 }[row]; public string Before => row == 0 ? null : who + branch + (row - 1);
    }

    public static partial class GameData
    {
        /// The three paths of each hero, left to right.
        public static readonly Dictionary<string, string[]> Paths = new Dictionary<string, string[]> { { "rowan", new[] { "Blade", "Shield", "Captain" } }, { "lyra", new[] { "Ember", "Frost", "Study" } }, { "tobin", new[] { "Bow", "Knife", "Hunter" } }, { "elise", new[] { "Mending", "Daylight", "Lantern" } } };
        static Dictionary<string, TalentDef> talents; public static Dictionary<string, TalentDef> Talents => talents ?? (talents = Tree().ToDictionary(t => t.id));   // built on first use, as it needs the abilities
        static IEnumerable<TalentDef> Tree()
        {
            string who = ""; int branch = 0, row = 0; TalentDef T(string icon, string name, string desc, params (string, float)[] fx) => new TalentDef { id = who + branch + row, who = who, branch = branch, row = row++, icon = icon, name = name, desc = desc, fx = fx }; TalentDef A(string id) => new TalentDef { id = who + branch + row, who = who, branch = branch, row = row++, art = id, icon = Arts[id].icon.Substring(2), name = Arts[id].name, desc = Arts[id].desc, fx = new (string, float)[0] }; void B(string w, int b) { who = w; branch = b; row = 0; }

            B("rowan", 0);
            yield return T("S_Sword10", "Keen Edge", "Ordinary sword swings do 12% more damage.", ("basic", .12f));
            yield return T("S_Sword06", "Long Reach", "Every swing reaches further, and Harbour Sweep covers a wider ring.", ("reach", .5f), ("area_sweep", .3f));
            yield return T("S_Magic08", "Heavy Finish", "The third swing of a combo does 40% more damage.", ("finish", .4f));
            yield return T("S_Water03", "The Seventh Wave", "Breaking Tide strikes twice more before it is done.", ("hits_tide", 2));
            yield return A("moon");
            B("rowan", 1);
            yield return T("A_Armour01", "Thick Skin", "12% more health.", ("hp", .12f));
            yield return T("E_Metal04", "Planted Feet", "Rowan takes 8% less damage.", ("guard", .08f));
            yield return T("E_Wood02", "Dig In", "Below 40% health, Rowan takes a quarter less damage.", ("guardlow", .25f));
            yield return T("E_Gold01", "Not Today", "Once in every fight, a blow that would drop Rowan leaves him standing.", ("stand", 1));
            yield return A("wall");
            B("rowan", 2);
            yield return T("A_Shoes02", "Quick Feet", "Rowan can dodge again 20% sooner.", ("dodge", .2f));
            yield return T("S_Dagger05", "Answer Back", "Counters after a perfect dodge hit much harder, and there is more time to land one.", ("counter", .5f), ("riposte", .6f));
            yield return T("S_Thunder03", "Loud Voice", "Rally lasts 10 seconds longer.", ("long_rally", 10));
            yield return T("S_Buff08", "Shoulder to Shoulder", "While Rowan stands, the whole party does 8% more damage.", ("party_might", .08f));
            yield return A("all");

            B("lyra", 0);
            yield return T("S_Fire03", "Warm Hands", "Fire skills do 12% more damage.", ("elem_Fire", .12f));
            yield return T("S_Fire01", "Kindling", "Foes hit by a fire skill keep burning for three seconds.", ("burn", .4f));
            yield return T("S_Fire02", "Spreading Fire", "Wildfire covers more ground and does 15% more damage.", ("area_blaze", .3f), ("pow_blaze", .15f));
            yield return T("S_Axe01", "Second Sun", "Fireball bursts where it lands and scorches everything close by.", ("burst_fire", .6f));
            yield return A("star");
            B("lyra", 1);
            yield return T("S_Ice03", "Cold Hands", "Ice skills do 12% more damage.", ("elem_Ice", .12f));
            yield return T("S_Ice02", "Frostbite", "Ice skills slow a foe down for three seconds. Bosses feel it less.", ("chill", 3));
            yield return T("S_Ice04", "Brittle", "Lyra does 20% more damage to foes whose guard is broken.", ("broken", .2f));
            yield return T("S_Ice09", "Three of a Kind", "Icicle flies as three. The outer two do half the damage.", ("fan_ice", .5f));
            yield return A("cage");
            B("lyra", 2);
            yield return T("Ac_Necklace07", "Deep Well", "25% more SP.", ("sp", .25f));
            yield return T("S_Shadow15", "Margin Notes", "Skills cost 15% less SP.", ("thrift", .15f));
            yield return T("I_Clock", "Quick Study", "Skills are ready again 15% sooner.", ("cool", .15f));
            yield return T("S_Magic02", "Full Circle", "Lyra gets 8 SP back whenever she fells a foe.", ("killsp", 8));
            yield return A("chain");

            B("tobin", 0);
            yield return T("S_Bow09", "Steady Hands", "Ordinary arrows do 12% more damage.", ("basic", .12f));
            yield return T("S_Bow08", "Third Arrow", "Double Shot looses one arrow more.", ("hits_dshot", 1));
            yield return T("S_Bow06", "Cloudburst", "Arrow Rain falls a third time.", ("hits_rain", 1));
            yield return T("S_Bow13", "Heartseeker", "True Aim does 35% more damage.", ("pow_snipe", .35f));
            yield return A("fan");
            B("tobin", 1);
            yield return T("S_Shadow14", "Sharp Eye", "Critical hits come more often, one in seven.", ("crit", .1f));
            yield return T("S_Dagger03", "Cold Open", "Tobin does 30% more damage to foes that are barely scratched.", ("opener", .3f));
            yield return T("S_Dagger04", "Both Hands", "Hidden Knife strikes a second time.", ("hits_stab", 1));
            yield return T("S_Poison02", "Dirty Trick", "Critical hits do twice the damage, not half again.", ("critdmg", .5f));
            yield return A("dash");
            B("tobin", 2);
            yield return T("A_Shoes01", "Soft Boots", "Tobin can dodge again 20% sooner.", ("dodge", .2f));
            yield return T("S_Magic06", "Know the Beast", "Tobin does 15% more damage when he strikes a weakness.", ("weak", .15f));
            yield return T("I_C_Meat", "Trail Rations", "4% of the damage Tobin does comes back to him as health.", ("leech", .04f));
            yield return T("S_Sword07", "Clean Kill", "Felling a foe gives Tobin 5 SP and a little health.", ("killsp", 5), ("killhp", .06f));
            yield return A("snare");

            B("elise", 0);
            yield return T("S_Holy03", "Gentle Hands", "Healing skills mend 15% more.", ("heal", .15f));
            yield return T("Ac_Necklace08", "Short Prayers", "Skills cost 15% less SP.", ("thrift", .15f));
            yield return T("S_Holy01", "Slow Mending", "While Elise stands, everyone heals a little all through a fight.", ("party_regen", .005f));
            yield return T("S_Holy05", "Get Up", "Mending Light also puts the fallen back on their feet.", ("raise", 1));
            yield return A("kind");
            B("elise", 1);
            yield return T("S_Light02", "Clear Light", "Light skills do 15% more damage.", ("elem_Light", .15f));
            yield return T("S_Light01", "Kind Light", "A fifth of the damage from Elise's ordinary attacks heals whoever is hurt worst.", ("smite", .2f));
            yield return T("S_Axe03", "Dazzle", "Luminance always wears down a foe's guard, weakness or not.", ("chip_holy", 1));
            yield return T("S_Thunder02", "Daybreak", "Luminance bursts where it lands and burns everything close by.", ("burst_holy", .6f));
            yield return A("dawn");
            B("elise", 2);
            yield return T("A_Clothing02", "Warm Coat", "12% more health.", ("hp", .12f));
            yield return T("S_Fire06", "Long Wick", "Lantern Ward lasts 10 seconds longer.", ("long_ward", 10));
            yield return T("E_Gold02", "Thick Glass", "Lantern Ward keeps out more of the harm.", ("pow_ward", .12f));
            yield return T("Ac_Necklace03", "The Light Stays On", "While Elise stands, the whole party takes 10% less damage.", ("party_guard", .1f));
            yield return A("lamp");
        }
        /// For the content test: every step has a picture, and every path has five.
        public static IEnumerable<string> TalentGaps()
        {
            foreach (var m in Members.Keys) for (int b = 0; b < 3; b++) if (Talents.Values.Count(t => t.who == m && t.branch == b) != 5) yield return $"path {b} of {m} is not five steps";
            foreach (var t in Talents.Values) { if (!Resources.Load<Texture2D>("Icons/t/" + t.icon)) yield return "talent icon " + t.icon; foreach (var f in t.fx) { int i = f.fx.IndexOf('_'); string k = i < 0 ? "" : f.fx.Substring(i + 1), h = i < 0 ? f.fx : f.fx.Substring(0, i); if (new[] { "hits", "pow", "area", "burst", "fan", "chip", "long" }.Contains(h) && !Members[t.who].skills.Contains(k)) yield return $"{t.name}: {t.who} has no skill {k}"; } }
        }
    }

    public partial class Member
    {
        public List<string> talents = new List<string>(); public string art;
        /// The path ability this hero carries, or null.
        public SkillDef Art => !string.IsNullOrEmpty(art) && GameData.Arts.TryGetValue(art, out var s) ? s : null;
        /// One point for every level after the first, so an old save has all of its points waiting.
        public int Points => Mathf.Max(0, level - 1 - (talents ?? (talents = new List<string>())).Sum(t => GameData.Talents.TryGetValue(t, out var d) ? d.Cost : 0));
        public bool Has(TalentDef t) => talents != null && talents.Contains(t.id);
        public bool Open(TalentDef t) => t.Before == null || talents.Contains(t.Before);
        public bool CanLearn(TalentDef t) => t.who == id && !Has(t) && Open(t) && Points >= t.Cost;
        public bool Learn(TalentDef t) { if (!CanLearn(t)) return false; int h = MaxHp, s = MaxSp; talents.Add(t.id); if (hp > 0) hp += MaxHp - h; sp += MaxSp - s; Clamp(); if (t.art != null && Art == null) art = t.art; return true; }
        /// Only the last step of a path can be taken back. The points come back with it.
        public bool Last(TalentDef t) => Has(t) && !talents.Contains(t.who + t.branch + (t.row + 1));
        public bool Forget(TalentDef t) { if (!Last(t)) return false; talents.Remove(t.id); Clamp(); if (t.art != null && t.art == art) art = talents.Select(x => GameData.Talents[x].art).FirstOrDefault(x => x != null); return true; }
        /// How much of an effect this hero has, from everything learned.
        public float Perk(string fx) { if (talents == null) return 0; float v = 0; for (int i = 0; i < talents.Count; i++) if (GameData.Talents.TryGetValue(talents[i], out var t)) foreach (var f in t.fx) if (f.fx == fx) v += f.v; return v; }
        /// Effects that reach the whole party while the one who has them stands.
        public static float Shared(string fx) { float v = 0; if (Game.I && Game.I.State != null) foreach (var m in Game.I.State.party) if (m.hp > 0) v += m.Perk(fx); return v; }
        public int Cost(SkillDef s) => Mathf.Max(1, Mathf.RoundToInt(s.cost * (1 - Perk("thrift"))));
        /// Speed is how soon you are ready again: for the next swing, and for the next skill.
        public float Tempo => Mathf.Clamp(1 - (Spd - 8) * .006f, .82f, 1);
        public float Cooldown(SkillDef s) => (s.wait > 0 ? s.wait : 1.5f + s.cost * .28f) * Tempo * (1 - Perk("cool"));
        public int Healing(SkillDef s) => Mathf.RoundToInt((Mag * s.power + 14) * (1 + Perk("heal")));
        [System.NonSerialized] public bool stood;
        /// Damage after everything this hero knows about not being hurt. May leave them on one health.
        public int Soften(int n)
        {
            float k = 1 - Perk("guard") - Shared("party_guard"); if (hp < MaxHp * .4f) k -= Perk("guardlow"); n = Mathf.Max(1, Mathf.RoundToInt(n * k)); if (n >= hp && hp > 1 && !stood && Perk("stand") > 0) { stood = true; n = hp - 1; } return n;
        }
        /// Spends every point down the paths in turn. Used by tests and by the button on the page.
        public void Spread(int first = 0) { for (int k = 0; k < 3; k++) for (int r = 0; r < 5; r++) Learn(GameData.Talents[id + (first + k) % 3 + r]); }
    }

    /// What a skill leaves behind on a foe.
    public partial class FieldEnemy
    {
        float cold, blaze, blazeT; int ember; Hero lit;
        float Chilled => cold > 0 ? Boss ? .82f : .6f : 1;
        public void Chill(float t) { if (Alive) cold = t; }
        public void Ignite(int total, Hero by) { if (!Alive || Hidden) return; ember = Mathf.Max(1, total / 6); blaze = 3; blazeT = .5f; lit = by; }
        void Ail(float dt)
        {
            if (cold > 0) { cold -= dt; if (Random.value < dt * 6) Sparks.Emit(transform.position + Vector3.up * Random.Range(.2f, Tall), new Color(.6f, .88f, 1), 1, .4f, .16f); }
            if (blaze <= 0) return; blaze -= dt; if (Random.value < dt * 12) Sparks.Emit(transform.position + Vector3.up * Random.Range(.2f, Tall), new Color(1, .5f, .15f), 1, 1.1f, .18f); if ((blazeT -= dt) > 0 || Hidden) return; blazeT = .5f;
            hp = Mathf.Max(0, hp - ember); CombatHud.Number(transform.position + Vector3.up * (Tall * .75f + .3f), ember, new Color(1, .6f, .25f), .7f); if (!Alive) { if (lit) lit.Felled(); Die(); }
        }
    }
}
