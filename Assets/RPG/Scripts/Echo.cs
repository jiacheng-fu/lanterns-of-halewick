using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Once the coast is safe, the great foes that are gone have left their shapes behind in the dark. Each can be fought again where it fell, always as strong as the party is,
    /// and three times deeper. They leave what a forge needs, so the last steps of a weapon are won by fighting and not by hunting small things.
    /// Those who found peace, or who still live there, have no shadow.
    public static class Echo
    {
        public static readonly Dictionary<string, (string foe, string says)> Shapes = new Dictionary<string, (string, string)>
        {
            { "e2", ("rusk", "The road is empty. The shadow on it is still holding out a hand for ten gold.") }, { "g3", ("crow", "No bird, and the rafters creak all the same.") }, { "m3", ("warlord", "Goblin boots have worn a ring in the grass here. Something is still walking it.") },
            { "s6", ("golem", "The moss is growing back in the shape of him.") }, { "c4", ("kraken", "The wreck lifts a little, and settles. There is nothing under it but the dark.") }, { "n4", ("mirelord", "The water is black, and flat, and it is looking at you.") },
            { "l3", ("lodger", "There is no cabin in the cove. There is a shadow of one, with a bell.") }, { "d4", ("sunwyrm", "Sand runs uphill between the pillars. Nothing is pushing it.") }, { "f3", ("reddrake", "The black rock is cold now. The shape lying on it is not.") },
            { "m5", ("demon", "The circle was scrubbed out. The dark in the middle of it stayed.") }, { "f4", ("dragon", "The stars go out one by one, in the shape of a wing.") }
        };
        public static readonly string[] Names = { "", "A shadow", "A deeper shadow", "The whole of the dark" };
        public const string Charm = "charm_shade", Best = "charm_dawn"; public const int Some = 6, Rest = 20;
        static GameState S => Game.I.State;
        /// The deepest it has been beaten at, 0 to 3.
        public static int Depth(string quest) => S.Tally("echo_" + quest);
        public static bool Known => S.Done("m5"); public static bool Stirs(string quest) => quest != null && Shapes.ContainsKey(quest) && Known && S.Done(quest);
        /// Whether it is there today. A beaten one comes back after most of a day.
        public static bool Waiting(string quest) => Stirs(quest) && S.Fresh("echo_" + quest, Rest);
        public static int Beaten => Shapes.Keys.Count(q => Depth(q) > 0); public static int Deepest => Shapes.Keys.Count(q => Depth(q) >= 3);
        public static string Name(string quest) => GameData.Enemies[Shapes[quest].foe].name.Split(',')[0];

        // ---------------------------------------------------------------- as strong as you are
        static (float def, float hp) Hide(int lv) { var r = GameData.Members["rowan"]; var (d, h) = lv < 5 ? (4, 0) : lv < 9 ? (10, 20) : lv < 13 ? (18, 50) : lv < 18 ? (28, 90) : (36, 130); return (r.def + r.gDef * (lv - 1) + d, r.hp + r.gHp * (lv - 1) + h); }
        static readonly float[] Tough = { 1, 1, 1.18f, 1.4f }, Hard = { 1, 1.1f, 1.5f, 2 };
        /// The same foe, grown or shrunk so that its blows take the same part of a hero's health at this level as they did at the level it was made for.
        public static EnemyDef Make(string quest, int depth, int lv)
        {
            var from = GameData.Enemies[Shapes[quest].foe]; int n = Ahead.Suits(GameData.Quest(quest)); var e = from.Copy(); var (d0, h0) = Hide(n); var (d1, h1) = Hide(lv); float top = Mathf.Max(from.atk, from.mag), hurts = Mathf.Max(top * .25f, top * 2.1f - d0 * 1.05f) / h0 * h1, now = (hurts + d1 * 1.05f) / 2.1f * 1, k = now / top;
            e.name = "The shadow of " + from.name.Split(',')[0]; e.atk = Mathf.RoundToInt(from.atk * k); e.mag = Mathf.RoundToInt(from.mag * k); e.def = Mathf.Max(from.def / 2, Mathf.RoundToInt(from.def + 1.6f * (lv - n))); e.hp = Mathf.RoundToInt(from.hp * Mathf.Pow(lv / (float)n, 1.85f) * Tough[depth]); e.spd = from.spd + (depth - 1) * 2;
            e.shield = from.shield + (depth - 1); e.drop = null; e.xp = Mathf.RoundToInt(lv * (32 + 14 * depth)); e.gold = Mathf.RoundToInt(lv * (34 + 16 * depth)); e.tint = Shade; return e;
        }
        public static float Force(int depth) => Hard[Mathf.Clamp(depth, 0, 3)];
        public static readonly Color Shade = new Color(.3f, .25f, .5f);

        // ---------------------------------------------------------------- the meeting
        public static IEnumerator Meet(BossSpot spot)
        {
            string q = spot.quest; int had = Depth(q); yield return UI.Say(null, null, new[] { Shapes[q].says }); Lesson.Want("echo"); var o = new List<Option>(); for (int d = 1; d <= Mathf.Min(3, had + 1); d++) o.Add(new Option(Names[d], d <= had ? "Beaten" : "New", true, "m_echo")); o.Add(new Option("Leave it alone"));
            yield return UI.Choose(o, new Rect(1010, 660 - o.Count * 62, 700, 24 + o.Count * 62), true, null, null, Mathf.Min(had, 2)); if (UI.Choice < 0 || UI.Choice >= o.Count - 1) yield break; spot.Begin(UI.Choice + 1);
        }
        /// What is left when it goes out: things for the forge, and something more the first time at each depth.
        public static void Won(string q, int depth)
        {
            int had = Depth(q), all = Beaten; S.Stamp("echo_" + q); S.Count("echoes", 1); void Give(string id, int n) { S.Add(id, n); UI.Toast($"Found {GameData.Items[id].name}{(n > 1 ? " x" + n : "")}", id); }
            Give("core", 1 + depth); Give("scale", depth); if (depth > 1) Give("feather", depth); if (depth > had) { S.Best("echo_" + q, depth); if (depth == 1) Give("elixir", 1); else if (depth == 2) Give("tonic", 2); else { Give("elixir", 2); Give("revive", 2); } }
            if (all < Some && Beaten >= Some) Give(Charm, 1); if (depth == 3 && had < 3 && Deepest == Shapes.Count) Give(Best, 1); UI.Toast(depth > had ? $"{Names[depth]} of {Name(q)} is put out. {Beaten} of {Shapes.Count}" : $"The shadow of {Name(q)} is put out", "m_echo"); GameState.Notify();
        }

        // ---------------------------------------------------------------- finding them
        /// One that is waiting now, the least beaten and nearest to its size first.
        public static (string quest, Atlas.Spot at)? Next() { if (!Known) return null; foreach (var q in Shapes.Keys.Where(Waiting).OrderBy(Depth).ThenBy(q => Ahead.Suits(GameData.Quest(q)))) { var o = Atlas.I.spots.FirstOrDefault(p => p.kind == "boss" && p.id == q); if (o != null) return (q, o); } return null; }
        public static string Page() => !Known ? "" : "Great foes leave a shape in the dark where they fell. It is always as strong as you are, and it leaves things a forge needs. A day after you put one out, it is back.\n\n" + string.Join("\n", Shapes.Keys.Where(q => S.Done(q)).Select(q => { int d = Depth(q); var o = Atlas.I.spots.FirstOrDefault(p => p.kind == "boss" && p.id == q); return $"{Name(q)}   <color=#FFD680>{d}/3</color>  <color=#8A8078>{(o != null ? Atlas.Name(o.scene) : "")}{(Waiting(q) ? "" : ", resting")}</color>"; }));
    }
}
