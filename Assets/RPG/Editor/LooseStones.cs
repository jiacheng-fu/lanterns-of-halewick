using System.Linq; using UnityEngine;

/// A stone lies where a stone can lie.
public static partial class WorldBuilder
{
    /// Could something this wide lie here? Not on a slope over 35 degrees, and not with an edge in the air.
    static bool Lies(float x, float z, float half) { var s = ter.terrainData.size; if (ter.terrainData.GetSteepness(x / s.x, z / s.z) > 35) return false; float y = Y(x, z); for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4; if (Y(x + Mathf.Sin(a) * half, z + Mathf.Cos(a) * half) < y - half * .75f - .06f) return false; } return true; }
    /// Takes away the scattered stones that hang on a cliff or stand out over the edge of one. Crags are bigger than this and are let into the rock.
    static void Grounded(Region r) { int n = 0; foreach (var t in scenery.Cast<Transform>().Where(t => t.name.StartsWith("Rock")).ToArray()) { var q = t.GetComponentInChildren<Renderer>(); if (!q) continue; var b = q.bounds; float half = Mathf.Max(b.extents.x, b.extents.z); if (half > 1.9f) continue; if (Lies(b.center.x, b.center.z, half * .8f)) continue; Object.DestroyImmediate(t.gameObject); n++; } Debug.Log($"[RPG] {r.id}: {n} stones that hung on a slope are gone"); }
}
