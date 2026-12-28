using UnityEngine;

namespace RPG
{
    /// The haze where the sea meets the sky. One ring for the whole game, and only outdoors, where there is mist to join on to.
    public static class Horizon
    {
        static Mesh ring;
        public static void Raise(Transform under)
        {
            if (!RenderSettings.fog || !RenderSettings.skybox) return; var s = Shader.Find("RPG/Horizon"); if (!s) return;
            const int n = 24; const float top = .2f, dip = -.35f; var v = new Vector3[(n + 1) * 3]; var u = new Vector2[v.Length]; var t = new int[n * 12];
            for (int i = 0; i <= n; i++) { float a = i * Mathf.PI * 2 / n; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); for (int k = 0; k < 3; k++) { v[i * 3 + k] = d + Vector3.up * (k == 0 ? dip : k == 1 ? 0 : top); u[i * 3 + k] = new Vector2(0, k == 2 ? 1 : 0); } }
            for (int i = 0; i < n; i++) for (int k = 0; k < 2; k++) { int q = i * 3 + k, w = (i * 2 + k) * 6; t[w] = q; t[w + 1] = q + 1; t[w + 2] = q + 3; t[w + 3] = q + 3; t[w + 4] = q + 1; t[w + 5] = q + 4; }
            var m = ring ? ring : ring = new Mesh { name = "Horizon", vertices = v, uv = u, triangles = t, bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f) }; var g = new GameObject("Horizon haze") { layer = 4 }; g.transform.SetParent(under, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = new Material(s); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; g.AddComponent<Shed>().what = r.sharedMaterial;
        }
    }
}
