using System.IO; using UnityEngine;
/// The heights of the lands in RPG_ONLY as plain numbers, to be looked at from above.
public static class HeightDump
{
    public static void All() { foreach (var s in System.Environment.GetEnvironmentVariable("RPG_ONLY").Split(',')) { Scout.Open(s); var td = Object.FindObjectOfType<Terrain>().terrainData; int n = td.heightmapResolution; var h = td.GetHeights(0, 0, n, n); using var w = new BinaryWriter(File.Create(System.Environment.GetEnvironmentVariable("RPG_OUT") + "/h_" + s + ".bin")); w.Write(n); w.Write(td.size.x); w.Write(td.size.z); w.Write(td.size.y); for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) w.Write(h[j, i]); Debug.Log("[RPG] heights of " + s); } }
}
