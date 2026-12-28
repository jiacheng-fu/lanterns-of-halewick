using RPG; using UnityEngine;

/// Ground that has been rained on for long enough has no sharp edges left.
public static partial class WorldBuilder
{
    /// Rounds the narrow ridges and the rims of banks, which half a metre of terrain grid can only draw as a row of teeth. Real cliffs, and all that leave() names, stay as they are.
    static void Eased(Region r, System.Func<Vector2, bool> leave)
    {
        var td = ter.terrainData; int N = td.heightmapResolution, n = 0; float top = td.size.y, most = 0; var h = td.GetHeights(0, 0, N, N);
        for (int pass = 0; pass < 2; pass++)
        {
            var near = Blur(h, 1, 4); var soft = Blur(h, 2, 2); var w = new float[N, N];
            for (int j = 3; j < N - 3; j++) for (int i = 3; i < N - 3; i++)
                {
                    float up = (h[j, i] - near[j, i]) * top; if (up < .06f || leave(P2(i * r.w / (N - 1f), j * r.l / (N - 1f)))) continue; float lo = 99, hi = -99; for (int b = -3; b < 4; b += 3) for (int a = -3; a < 4; a += 3) { float q = h[j + b, i + a] * top; lo = Mathf.Min(lo, q); hi = Mathf.Max(hi, q); }
                    w[j, i] = Mathf.InverseLerp(.06f, .2f, up) * Mathf.InverseLerp(4, 3, hi - lo);
                }
            w = Blur(w, 1, 2); for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float k = Mathf.Clamp01(w[j, i] * 1.6f); if (k < .01f) continue; float to = Mathf.Lerp(h[j, i], soft[j, i], k); most = Mathf.Max(most, Mathf.Abs(to - h[j, i]) * top); h[j, i] = to; n++; }
        }
        td.SetHeights(0, 0, h); Physics.SyncTransforms();
        // where the rock has gone from the shape of the ground it must go from its colour too
        int A = td.alphamapResolution; var am = td.GetAlphamaps(0, 0, A, A); for (int j = 0; j < A; j++) for (int i = 0; i < A; i++) { float u = i / (A - 1f), v = j / (A - 1f); if (am[j, i, 2] < .01f || leave(P2(u * r.w, v * r.l))) continue; float k = am[j, i, 2] * Mathf.InverseLerp(33, 26, td.GetSteepness(u, v)); am[j, i, 2] -= k; am[j, i, 0] += k; } td.SetAlphamaps(0, 0, am);
        Debug.Log($"[RPG] {r.id}: ridges rounded at {n} points, {most:0.00} m at most");
    }
}
