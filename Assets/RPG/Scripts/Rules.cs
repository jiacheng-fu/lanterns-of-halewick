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
            Mathf.Max(1, Mathf.RoundToInt(Raw(Mathf.Max(d.atk, d.mag), m.Defense, power) * (1 - guard) * Difficulty * Random.Range(.92f, 1.08f)));
        public static float Difficulty => new[] { .7f, 1.35f, 1.95f }[Settings.Challenge.Value];
        /// Bosses are fought for a minute or more, so they need far more health than the value used to rank them.
        static readonly System.Collections.Generic.Dictionary<string, float> Long = new System.Collections.Generic.Dictionary<string, float> { { "drowned", 8 }, { "crow", 9 }, { "golem", 9 }, { "warlord", 7.5f }, { "kraken", 11 }, { "witch", 7.2f }, { "reddrake", 6 }, { "demon", 5.4f }, { "dragon", 4.6f } };
        public static int Health(EnemyDef d) => Mathf.RoundToInt(d.hp * (d.boss ? Long.TryGetValue(d.id, out var k) ? k : 5 : 2.1f));
    }
}
