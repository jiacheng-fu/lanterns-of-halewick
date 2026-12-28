using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Damage maths, kept apart from visuals.
    public static class Rules
    {
        public const float BreakBonus = 1.8f, WeakBonus = 1.35f;
        public static float Raw(float stat, float defence, float power) => Mathf.Max(stat * .25f, stat * 2.1f - defence * 1.05f) * power;
        public static int HeroHit(Member m, FieldEnemy e, float power, bool magic, float bonus, bool weak) =>
            Mathf.Max(1, Mathf.RoundToInt(Raw(magic ? m.Mag : m.Atk, e.def.def, power) * (1 + bonus) * (weak ? WeakBonus : 1) * (e.Broken ? BreakBonus : 1) * Random.Range(.92f, 1.08f)));
        public static System.Action<string, float> Told;   // tests listen here
        public static int FoeHit(EnemyDef d, Member m, float power, float guard) { int n = FoeBlow(d, m, power, guard); Told?.Invoke(d.id, (float)n / m.MaxHp); return n; }
        static int FoeBlow(EnemyDef d, Member m, float power, float guard) =>
            Mathf.Max(1, Mathf.RoundToInt(Raw(Mathf.Max(d.atk, d.mag), m.Defense, power) * (1 - guard) * Difficulty * (1 + .2f * Company) * (d.boss ? Bold(d.id) * Gulf * Mercy * (Bite.TryGetValue(d.id, out var b) ? b : 1) * Tune : Combat.I && Combat.I.Boss ? Aides[Company] : 1) * Random.Range(.92f, 1.08f)));
        public static float Difficulty => new[] { .7f, 1.35f, 1.95f }[Settings.Challenge.Value];
        /// Bosses are fought for a minute or more, so they need far more health than the value used to rank them.
        static readonly System.Collections.Generic.Dictionary<string, float> Long = new System.Collections.Generic.Dictionary<string, float> { { "drowned", 16 }, { "crow", 10 }, { "golem", 11 }, { "warlord", 6.4f }, { "kraken", 9.5f }, { "witch", 9.5f }, { "reddrake", 7.5f }, { "demon", 7.5f }, { "dragon", 5.2f }, { "rusk", 16.5f }, { "sunwyrm", 8 }, { "mirelord", 8.5f }, { "lodger", 9.5f }, { "porter", 9 }, { "douter", 7.6f }, { "crabtree", 7.2f } };
        /// How hard each boss hits against the value used to rank it, found by letting players of average skill fight it at the level it suits.
        static readonly System.Collections.Generic.Dictionary<string, float> Bite = new System.Collections.Generic.Dictionary<string, float> { { "crow", .64f }, { "warlord", .6f }, { "golem", 1.15f }, { "kraken", .65f }, { "witch", .55f }, { "reddrake", .5f }, { "demon", 1.2f }, { "dragon", 1f }, { "sunwyrm", .8f }, { "mirelord", .62f }, { "lodger", .9f }, { "drowned", 1.8f }, { "rusk", 2.7f }, { "porter", 1.3f }, { "douter", 1.3f } };
        /// Those who help a boss hit less hard than they would alone, or a small party is worn down by them and not by him.
        static readonly float[] Aides = { .4f, .5f, .42f, .7f };
        /// A foe that has beaten you hits a little less hard the next time, three times over. Not for those who asked for it hard, and not for shadows.
        public static float Mercy { get { var spot = BossSpot.Now; return !spot || spot.Depth > 0 || Game.I == null || !Lesson.On || Settings.Challenge.Value == 2 ? 1 : 1 - .1f * Mathf.Clamp(Game.I.State.Tally("lost_" + spot.quest), 0, 3); } }
        public static float Tune = 1; public static int Falls; public static float Took, Friends, Healed;   // for tests
        /// Fair within two levels of the boss. Below that every missing level counts for more than the last, until one blow is enough.
        public static float Gulf { get { var spot = BossSpot.Now; if (!spot || Game.I == null) return 1; if (spot.Depth > 0) return Echo.Force(spot.Depth); int under = Ahead.Suits(string.IsNullOrEmpty(spot.quest) ? null : GameData.Quest(spot.quest)) - Ahead.Level - 2; return under <= 0 ? 1 : 1 + .35f * Mathf.Pow(under, 1.25f); } }
        /// A boss is made for four. With fewer friends it has less health and hits less hard, so two of you have the same fight as four would.
        static readonly float[] Stout = { .36f, .55f, .9f, 1.4f }, Sturdy = { .44f, .78f, 1.05f, 1.4f }, Fierce = { .52f, .62f, 1.2f, 2f }, Later = { .85f, 1.1f, 1.5f, 2f };
        /// The first great foes go easy on one or two travellers, who may not have met the others yet. The later ones do not.
        static bool Early(string id) => id == "crow" || id == "warlord" || id == "golem" || id == "rusk" || id == "crabtree";
        static float Bold(string id) => (Early(id) ? Fierce : Later)[Company];
        /// The pause a boss leaves after each move, on top of its own. It is the moment to strike, so a small party gets a longer one.
        public static float Breath => Settings.Challenge.Value == 2 ? 0 : (new[] { 1.1f, .8f, .2f, -.35f })[Company] * (Settings.Challenge.Value == 0 ? 1.4f : 1);
        public static int Health(EnemyDef d) => Mathf.RoundToInt(d.hp * (d.boss ? (Long.TryGetValue(d.id, out var k) ? k : 5) * (Early(d.id) ? Stout : Sturdy)[Company] : 2.1f + .36f * Company));
        /// Friends at your side. Foes stand longer and hit harder against a full party.
        public static int Company => Game.I && Game.I.State != null ? Mathf.Clamp(Game.I.State.party.Count - 1, 0, 3) : 0;
    }
}
