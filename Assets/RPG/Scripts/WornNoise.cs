using UnityEngine;

namespace RPG
{
    /// The random numbers behind the wear on walls and ground (Worn.cginc), kept in a small picture so the graphics chip only has to look them up.
    public static class WornNoise
    {
        static Texture2D t, cloud;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        static void Make()
        {
            const int n = 256; if (!t) { t = new Texture2D(n, n, TextureFormat.R8, false, true) { name = "Worn noise", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave }; var b = new byte[n * n]; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) b[y * n + x] = (byte)Mathf.RoundToInt(Hash(x, y) * 255); t.SetPixelData(b, 0); t.Apply(false, true); }
            if (!cloud)
            {
                const int c = 1024, per = 8; var grid = new float[n * n]; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) grid[y * n + x] = Hash(x, y); var sum = new float[c * c]; var at = new int[c]; var to = new int[c]; var k = new float[c];
                foreach (var (rate, amount, off) in new[] { (1, .52f, 0), (2, .3f, 8), (4, .18f, 3) })
                {
                    for (int i = 0; i < c; i++) { float p = (i + .5f) / per * rate; int f = (int)p; k[i] = p - f; k[i] = k[i] * k[i] * (3 - 2 * k[i]); int all = c / per * rate; at[i] = (f + off) % n; to[i] = ((f + 1) % all + off) % n; }
                    for (int y = 0; y < c; y++) { int a = at[y] * n, b = to[y] * n, o = y * c; float ky = k[y]; for (int x = 0; x < c; x++) { int l = at[x], r = to[x]; float kx = k[x], u = grid[a + l], v = grid[b + l]; u += (grid[a + r] - u) * kx; v += (grid[b + r] - v) * kx; sum[o + x] += (u + (v - u) * ky) * amount; } }
                }
                var bytes = new byte[c * c]; for (int i = 0; i < bytes.Length; i++) bytes[i] = (byte)(sum[i] * 255 + .5f); cloud = new Texture2D(c, c, TextureFormat.R8, false, true) { name = "Worn clouds", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave }; cloud.SetPixelData(bytes, 0); cloud.Apply(false, true);
            }
            Shader.SetGlobalTexture("_WornNoise", t); Shader.SetGlobalTexture("_WornCloud", cloud);
        }
        static float Frac(float v) => v - Mathf.Floor(v);
        static float Hash(float x, float y) { float a = Frac(x * .1031f), b = Frac(y * .1030f), c = Frac(x * .0973f), d = a * (b + 33.33f) + b * (c + 33.33f) + c * (a + 33.33f); a += d; b += d; c += d; return Frac((a + b) * c); }
    }
}
