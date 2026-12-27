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
        public static int FoeHit(EnemyDef d, Member m, float power, float guard) =>
            Mathf.Max(1, Mathf.RoundToInt(Raw(Mathf.Max(d.atk, d.mag), m.Defense, power) * (1 - guard) * Difficulty * (1 + .2f * Company) * (d.boss ? 1.2f : 1) * Random.Range(.92f, 1.08f)));
        public static float Difficulty => new[] { .7f, 1.35f, 1.95f }[Settings.Challenge.Value];
        /// Bosses are fought for a minute or more, so they need far more health than the value used to rank them.
        static readonly System.Collections.Generic.Dictionary<string, float> Long = new System.Collections.Generic.Dictionary<string, float> { { "drowned", 16 }, { "crow", 10 }, { "golem", 11 }, { "warlord", 9 }, { "kraken", 13.5f }, { "witch", 9.5f }, { "reddrake", 7.5f }, { "demon", 6 }, { "dragon", 5.2f }, { "rusk", 11 }, { "sunwyrm", 8 }, { "mirelord", 8.5f } };
        public static int Health(EnemyDef d) => Mathf.RoundToInt(d.hp * (d.boss ? Long.TryGetValue(d.id, out var k) ? k : 5 : 2.1f + .36f * Company));
        /// Friends at your side. Foes stand longer and hit harder against a full party.
        static int Company => Game.I && Game.I.State != null ? Mathf.Clamp(Game.I.State.party.Count - 1, 0, 3) : 0;
    }
}
