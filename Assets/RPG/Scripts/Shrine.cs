using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// A wayside shrine. One blessing at a time.
    public class Shrine : Attraction
    {
        public string boon = "might", saint = "Saint Orla"; public override string Prompt => "Pray at the shrine of " + saint; public override bool Waiting => !S.Flag("prayed_" + id);
        public override void Interact() => Game.I.Run(Pray());
        System.Collections.IEnumerator Pray()
        {
            Face(transform.position); var b = GameData.Boon(boon); int cost = 15 + 5 * Tier(transform.position); bool first = !S.Flag("prayed_" + id); yield return UI.Say("Shrine of " + saint, null, new[] { first ? $"Wax, dried flowers and a worn step. Travellers ask {saint} for {b.name.ToLower()}." : $"The candles you left are still burning. {b.line}" });
            yield return UI.Choose(new[] { new Option("Light a candle", cost.ToString(), S.gold >= cost, "gold"), new Option("Walk on") }, new Rect(1090, 620, 600, 130)); if (UI.Choice != 0) yield break;
            S.gold -= cost; S.Bless(boon, "shrine", 600); Sound.Play("buff", .8f); var p = PlayerController.I.transform.position; Fx.Play("pillar", p, 1.2f, b.color, 0, false, false, 14); Combat.Burst(p + Vector3.up, b.color, 30, 3, .2f); UI.Toast($"{b.name} for a while. {b.line}", "s_holy");
            if (first) { S.SetFlag("prayed_" + id); int n = S.Total("shrines") + 1; S.Count("shrines", 1); int xp = 30 + 30 * Tier(transform.position); foreach (var m in S.party) m.GainXp(xp); UI.Toast($"Shrine {n} of {Atlas.I.spots.Count(o => o.kind == "shrine")} on the pilgrims' road. +{xp} XP", "t_map"); if (n == Atlas.I.spots.Count(o => o.kind == "shrine")) { S.Add("elixir", 3); S.gold += 1000; UI.Toast("You have walked the whole pilgrims' road. +1000 gold, 3 Star Cordials", "elixir"); } }
        }
    }
}
