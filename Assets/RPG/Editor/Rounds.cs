using UnityEditor; using UnityEngine;
/// Every check of the ground in one go, for the lands in RPG_ONLY. The last one ends the program.
public static class Rounds
{
    public static void All() { foreach (var (n, a) in new (string, System.Action)[] { ("clutter", Clutter.All), ("walkable", Walkable.Wild), ("covered", Covered.All), ("sunk", Sunk.All), ("mended", Mended.All), ("footing", Footing.All) }) { try { a(); } catch (System.Exception e) { Debug.Log($"[RPG] FAIL {n}: {e}"); } Debug.Log("[RPG] round done: " + n); } }
}
