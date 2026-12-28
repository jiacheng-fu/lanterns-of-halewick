using System.Collections.Generic; using System.Linq; using RPG; using UnityEngine;

/// The later lands as the builder sees them. Each has a file of its own (Hollin.cs and so on); the tables of the older lands take these on at their ends.
public static partial class WorldBuilder
{
    internal class Plot
    {
        public string id; public int w = 220, l = 220; public System.Action build, rooms;                        // rooms: its interiors, added at the end of BuildInside
        public (string title, float x, float z)[] lights; public Site[] sites = new Site[0];                     // waylights, small settlements
        public (int n, Vector3[] avoid, string[] kinds, int homes, (Vector2 at, Vector2 way, string name, Material cloth, bool shut)[] gates) plan;   // set pieces, see Fill.cs
        public string like = "Greenhollow";                                                                     // the older land whose wild flowers and dressing it borrows
        public Bit[][] beds; public Bit[] greens; public string steps = "Grass"; public Style style;             // flowers, leaves, footsteps (Grass, Sand, Rock, Snow, Wood), gatehouses
        public string[] skirt = { "Tree1", "Tree2" }; public string tree = "Tree";                               // what stands on the far hills, and between lands on the country map
        public string hub = "inn"; public Vector2 hubAt;                                                        // where the notice board and the music go
        public (string item, int n)[] forage;                                                                   // what can be picked here; none: as in the older land
        public Vector2[] pins;                                                                                  // where the ring of stones, the three camps and the two nests go, in that order; none: anywhere they fit
        public string from; public Vector2 way;                                                                 // on the country map: joined to this land, which it leaves in this direction
        public Color far, near, leaf, roof; public bool pine;                                                   // colours on the maps
    }
    static Plot[] plots;
    /// In the same order as Land.All.
    internal static Plot[] Plots => plots ??= new[] { TanglePlot, StrandPlot, StairPlot, HollinPlot };
    internal static Plot PlotOf(string id) => Plots.FirstOrDefault(p => p.id == id);
    static (int n, Vector3[] avoid, string[] kinds, int homes, (Vector2 at, Vector2 way, string name, Material cloth, bool shut)[] gates) PlanOf(string id) => PlotOf(id)?.plan ?? Plan[id];
    /// The older land a place borrows from, or itself.
    static string Like(string id) => PlotOf(id)?.like ?? id;
    public static void BuildLands() { foreach (var p in Plots) p.build(); }
    /// Every outdoor scene, for the checks and the maps.
    public static readonly string[] Outdoors = new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere" }.Concat(RPG.Land.All.Select(l => l.Id)).ToArray(), Everywhere = Outdoors.Append("Interiors").ToArray();
}
