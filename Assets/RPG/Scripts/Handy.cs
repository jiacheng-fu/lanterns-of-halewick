using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// Small jobs of the menu done with one press: the best gear, everybody healed, and what a shop may take off your hands.
    public static partial class Menus
    {
        /// Set by tests in place of left and right in a shop.
        public static float TestTurn;
        /// The mark on something nobody has looked at yet.
        static Image Dot(Transform p, float x, float y) { var g = UI.Block(p, new Rect(x, y, 26, 26), new Color(.93f, .85f, .68f), "disc"); UI.Block(g.transform, new Rect(4, 4, 18, 18), new Color(.8f, .2f, .12f), "disc").gameObject.AddComponent<Follow>().lead = g; g.enabled = false; return g; }
        class Follow : MonoBehaviour { public Image lead; Image me; void LateUpdate() { if (!me) me = GetComponent<Image>(); me.enabled = lead && lead.enabled; } }
        /// Dresses a hero in whatever helps most out of the bag. Gives back how many things changed; with look, nothing is changed.
        public static int Best(Member m, bool look = false)
        {
            int n = 0; for (int slot = 0; slot < 3; slot++) { string best = null; int most = 0; foreach (var i in S.items) { var d = GameData.Items[i.id]; if (SlotOf(d) != slot || !GameState.CanEquip(m, d) || !Armoury.Same(m, d)) continue; int g = Ahead.Gain(m, slot, d.id); if (g > most) { most = g; best = d.id; } } if (best == null || look && most <= 3) continue; if (!look) S.Equip(m, best); n++; } return n;
        }
        /// Uses up as little as will do: the smallest thing that fills the gap, the weakest hero first. Meals that bless and things that wake the fallen are kept.
        public static string HealAll()
        {
            int used = 0; for (int guard = 0; guard < 60; guard++)
            {
                var m = S.party.Where(x => x.hp > 0 && x.hp < x.MaxHp * .85f).OrderBy(x => (float)x.hp / x.MaxHp).FirstOrDefault(); if (m == null) break; int gap = m.MaxHp - m.hp; var food = S.items.Select(i => GameData.Items[i.id]).Where(d => d.kind == ItemKind.Consumable && d.hp > 0 && !d.revive && string.IsNullOrEmpty(d.boon)).ToList(); if (food.Count == 0) break;
                var pick = food.Where(d => d.hp >= gap).OrderBy(d => d.price).FirstOrDefault() ?? food.OrderByDescending(d => d.hp).First(); if (!S.Use(pick.id, m)) break; used++;
            }
            if (used > 0) return $"Used {used} {(used == 1 ? "thing" : "things")} to heal"; return S.party.All(x => x.hp <= 0 || x.hp >= x.MaxHp * .85f) ? "Everybody is well enough" : "Nothing left to heal with";
        }
        /// Trophies that no quest and no recipe has a use for. Eight of each kind a smith can use are kept back.
        public static List<(ItemDef d, int n)> Trinkets()
        {
            var keep = new HashSet<string>(GameData.Recipes.SelectMany(r => r.needs.Select(k => k.item))) { Honey.Pot }; foreach (var q in GameData.Quests) if (!S.Done(q.id)) foreach (var g in q.goals) if (g.goal == Goal.Collect) keep.Add(g.target);
            return S.items.Select(i => (d: GameData.Items[i.id], n: Temper.Uses(i.id) ? i.count - 8 : i.count)).Where(t => t.n > 0 && t.d.kind == ItemKind.Material && t.d.price > 0 && !keep.Contains(t.d.id) && !GameData.Fish.Any(f => f.id == t.d.id)).ToList();
        }
    }
}
