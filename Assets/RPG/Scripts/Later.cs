using System.Collections.Generic;
using System.Linq;

namespace RPG
{
    public static partial class GameData
    {
        /// Takes the later lands into the tables of the older ones.
        static void Later()
        {
            var all = Land.All; Level = Level.Concat(all.Select(l => l.Level)).ToArray(); Encounters = Encounters.Concat(all.Select(l => l.Foes)).ToArray(); Nights = Nights.Concat(all.Select(l => l.Nights)).ToArray(); Camps = Camps.Concat(all.Select(l => l.Camps)).ToArray();
            Nests = Nests.Concat(all.Select(l => l.Nest)).ToArray(); Legends = Legends.Concat(all.Select(l => l.Legend)).ToArray(); Wanted = Wanted.Concat(all.Select(l => l.Wanted)).ToArray(); Lands = Lands.Concat(all.Select(l => l.Wilds)).ToArray();
            Fish = Fish.Concat(all.SelectMany(l => l.Fish())).ToArray(); Quests = Quests.Concat(all.SelectMany(l => l.Quests())).ToArray();
            foreach (var l in all)
            {
                foreach (var f in l.Fish()) Items[f.id] = Mat(f.id, f.name, f.price, "A fresh catch. Cook it over a fire, or sell it."); foreach (var i in l.Items()) Items[i.id] = i;
                foreach (var e in l.Enemies()) { if (!e.boss && e.tier < 0) e.tier = l.Tier; if (string.IsNullOrEmpty(e.place)) e.place = l.Title; Enemies[e.id] = e; }
                foreach (var n in l.Npcs()) Npcs[n.id] = n; if (l.Wears != null) foreach (var w in l.Wears) dressed[w.Key] = w.Value; if (l.Players != null) Players[l.Dress] = l.Players; if (l.Stranded != null) Stranded[l.Dress] = l.Stranded;
                if (l.Remarks != null) foreach (var r in l.Remarks) Remarks[r.Key] = r.Value; if (l.Before != null) foreach (var r in l.Before) Before[r.Key] = r.Value; if (l.Since != null) foreach (var r in l.Since) Since[r.Key] = Since.TryGetValue(r.Key, out var old) ? old.Concat(r.Value).ToArray() : r.Value;
            }
        }
    }
}
