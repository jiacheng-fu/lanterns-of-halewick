using System.Collections.Generic; using System.IO; using System.Linq; using UnityEditor; using UnityEngine;

/// One hand for all the ground: where the first map and the old wood still lay on the shiny photographed ground of the bought city, this puts down painted ground of the same colour, like that of every other land.
public static partial class WorldBuilder
{
    /// The road through the wood: dark earth, trodden, with small stones and a leaf here and there.
    static Texture2D WoodTrackT => Tex("woodtrack", 256, (x, y) =>
    {
        float k = 1.08f - .34f / 2 + .34f * (.45f * TN(x, y, 6, 256, 211) + .35f * TN(x, y, 17, 256, 212) + .2f * TN(x, y, 43, 256, 213)) + .1f * (H(x, y, 214) - .5f); var c = Mul(C(.385f, .325f, .245f), Mathf.Round(k * 18) / 18 * Pebbles(x, y, 215, .6f, .74f, 1.24f, 16) * Pebbles(x, y, 216, .3f, .72f, 1.3f, 32));
        for (int b = y / 32 - 1; b <= y / 32 + 1; b++) for (int a = x / 32 - 1; a <= x / 32 + 1; a++) { int p = (a + 8) % 8, q = (b + 8) % 8; if (H(p, q, 217) > .34f) continue; float dx = x - (a + .2f + .6f * H(p, q, 218)) * 32, dy = y - (b + .2f + .6f * H(p, q, 219)) * 32, t = H(p, q, 220) * 6.28f, u = dx * Mathf.Cos(t) + dy * Mathf.Sin(t), v = dy * Mathf.Cos(t) - dx * Mathf.Sin(t); if (Mathf.Abs(u) < 3.4f && Mathf.Abs(v) < 1.7f * (1 - Mathf.Abs(u) / 3.6f)) return Mul(H(p, q, 221) > .5f ? C(.5f, .33f, .14f) : C(.36f, .37f, .15f), v > 0 ? 1.12f : .84f); }
        return c;
    });
    static Texture2D WoodGrassT => Soil("woodgrass", C(.292f, .335f, .115f), .5f, .1f, (x, y) => Blade(x, y, 231), 230); static Texture2D PortGrassT => Soil("portgrass", C(.345f, .345f, .125f), .5f, .1f, (x, y) => Blade(x, y, 241), 240); static Texture2D PortTrackT => Soil("porttrack", C(.4f, .335f, .25f), .32f, .11f, (x, y) => Pebbles(x, y, 251, .5f, .76f, 1.22f, 16), 250);
    /// The floor of the old ruins: worn grey flags of every size, moss in the joints.
    static Texture2D RuinT => Tex("ruinPave", 512, (x, y) =>
    {
        int row = 0, y0 = 0; while (true)
        {
            int h = 32 + (int)(H(row, 1, 261) * 3.99f) * 8; if (y0 + h > 480) h = 512 - y0; if (y >= y0 + h) { y0 += h; row++; continue; } int u = (x + (int)(H(row, 2, 261) * 60)) % 512, x0 = 0, i = 0; while (true)
            {
                int w = 34 + (int)(H(i, row, 262) * 3.99f) * 11; if (x0 + w > 476) w = 512 - x0; if (u >= x0 + w) { x0 += w; i++; continue; } float cx = Mathf.Min(u - x0, x0 + w - 1 - u), cy = Mathf.Min(y - y0, y0 + h - 1 - y), edge = Mathf.Min(cx, cy) - Mathf.Max(0, 5 - cx - cy) * .5f + 3.2f * TN(x, y, 64, 512, 263) - 1.2f, moss = TN(x, y, 14, 512, 264);
                if (edge < 1.5f) return Mul(moss > .45f ? C(.22f, .235f, .13f) : C(.2f, .19f, .16f), .84f + .3f * H(x, y, 265)); var c = Color.Lerp(new[] { C(.4f, .39f, .37f), C(.36f, .34f, .33f), C(.43f, .4f, .35f), C(.33f, .34f, .31f) }[(int)(H(i, row, 266) * 3.99f)], C(.38f, .36f, .33f), .3f); if (moss > .7f && edge < 7) c = C(.29f, .3f, .19f); float crack = Mathf.Abs(TN(x, y, 16, 512, 268) - .5f);
                return Mul(c, (edge < 3 ? y - y0 < h / 2 ? .8f : 1.14f : 1) * Mathf.Round((.86f + .14f * H(i, row, 267) + .2f * TN(x, y, 30, 512, 269) + .05f * (H(x, y, 270) - .5f)) * 20) / 20 * (crack < .012f && H(i, row, 271) > .62f ? .72f : 1));
            }
        }
    });
    /// Ripe wheat: straw with a heavy ear on it, in place of green grass dyed yellow.
    static Texture2D WheatStem => Stems("wheat", dot => { for (int s = 0; s < 11; s++) { float x0 = 8 + s * 4.6f, lean = 3 + H(s, 1, 281) * 9, high = 38 + H(s, 2, 281) * 22, dry = .84f + .3f * H(s, 3, 281); for (float k = 0; k < 1; k += .012f) if (k < .74f) dot(x0 + lean * k * k, k * high, .75f, Mul(C(.62f, .56f, .27f), (.5f + .55f * k) * dry)); for (int g = 0; g < 8; g++) { float k = .72f + g * .036f; dot(x0 + lean * k * k + (g % 2 == 0 ? -.9f : .9f), k * high, g == 7 ? 1 : 1.45f, Mul(g % 2 == 0 ? C(.71f, .58f, .34f) : C(.59f, .46f, .25f), dry)); } } });
    /// The stonework of the bought city with half of its hardness taken out: every joint less black, every stone less bright, so it stands beside the painted houses. The copy is made from the bought picture and stays on this computer (Assets/Softened is not in the repository).
    const string SoftDir = "Assets/Softened/"; static readonly Dictionary<string, Texture2D> mellow = new Dictionary<string, Texture2D>();
    static Texture2D Mellow(Texture2D from)
    {
        if (mellow.TryGetValue(from.name, out var had) && had) return had; string p = SoftDir + from.name + ".png"; var done = AssetDatabase.LoadAssetAtPath<Texture2D>(p); if (done) return mellow[from.name] = done; Directory.CreateDirectory(SoftDir); int w = from.width, h = from.height; Color[] Px(int a, int b) { var rt = RenderTexture.GetTemporary(a, b, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); from.filterMode = FilterMode.Bilinear; Graphics.Blit(from, rt); var t = new Texture2D(a, b, TextureFormat.RGBA32, false); var old = RenderTexture.active; RenderTexture.active = rt; t.ReadPixels(new Rect(0, 0, a, b), 0, 0); RenderTexture.active = old; RenderTexture.ReleaseTemporary(rt); var c = t.GetPixels(); Object.DestroyImmediate(t); return c; }
        var px = Px(w, h); const int cell = 32; int gw = w / cell, gh = h / cell; var mean = new Vector4[gw * gh]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) mean[y / cell * gw + x / cell] += (Vector4)px[y * w + x] / (cell * cell);
        System.Threading.Tasks.Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { float u = Mathf.Clamp((x + .5f) / cell - .5f, 0, gw - 1.001f), v = Mathf.Clamp((y + .5f) / cell - .5f, 0, gh - 1.001f); int a = (int)u, b = (int)v; u -= a; v -= b; var m = Vector4.Lerp(Vector4.Lerp(mean[b * gw + a], mean[b * gw + a + 1], u), Vector4.Lerp(mean[(b + 1) * gw + a], mean[(b + 1) * gw + a + 1], u), v); var c = px[y * w + x]; float l = .3f * c.r + .59f * c.g + .11f * c.b, ml = .3f * m.x + .59f * m.y + .11f * m.z, to = Mathf.Lerp(l, ml, l < ml ? .48f : .34f), k = to / Mathf.Max(l, .02f); if (l < .02f) c = new Color(m.x, m.y, m.z) * (to / Mathf.Max(ml, .02f)); else c = new Color(c.r * k, c.g * k, c.b * k); px[y * w + x] = new Color(c.r, c.g, c.b, px[y * w + x].a); } });
        var o = new Texture2D(w, h, TextureFormat.RGBA32, false); o.SetPixels(px); File.WriteAllBytes(p, o.EncodeToPNG()); Object.DestroyImmediate(o); AssetDatabase.ImportAsset(p); var i = (TextureImporter)AssetImporter.GetAtPath(p); i.maxTextureSize = 2048; i.wrapMode = TextureWrapMode.Repeat; i.anisoLevel = 4; i.mipmapEnabled = true; i.textureCompression = TextureImporterCompression.CompressedHQ; i.SaveAndReimport(); return mellow[from.name] = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    }
    static int Softened()
    {
        int n = 0; var own = new Dictionary<Material, Material>(); foreach (var r in Object.FindObjectsOfType<MeshRenderer>(true))
        {
            var ms = r.sharedMaterials; bool any = false; for (int i = 0; i < ms.Length; i++)
            {
                var m = ms[i]; if (!m || !(m.HasProperty("_MainTex") && m.mainTexture is Texture2D t) || t.name != "Houses1" && t.name != "Houses2" || AssetDatabase.GetAssetPath(t).StartsWith(SoftDir)) continue; string path = AssetDatabase.GetAssetPath(m); if (path == "") continue; if (!own.TryGetValue(m, out var s))
                {
                    var tex = Mellow(t); if (path.StartsWith("Assets/RPG/") || path.StartsWith(SoftDir)) s = m; else { string to = SoftDir + m.name + ".mat"; s = AssetDatabase.LoadAssetAtPath<Material>(to); if (!s) { s = new Material(m); AssetDatabase.CreateAsset(s, to); } s.shader = m.shader; s.CopyPropertiesFromMaterial(m); } s.mainTexture = tex; if (s.HasProperty("_BumpScale")) s.SetFloat("_BumpScale", .55f); EditorUtility.SetDirty(s); own[m] = s; n++;
                }
                if (s != m) { ms[i] = s; any = true; }
            }
            if (any) r.sharedMaterials = ms;
        }
        return n;
    }
    /// The bought boulders were drawn bare and smooth in the green lands, while those of the desert and the peaks had wear on them. One stone for all: lichen, grime and moss from the same wear as the walls and cliffs.
    static int Boulders()
    {
        string p = TexDir + "Worn Rocks.mat"; Material own = null; int n = 0; foreach (var r in Object.FindObjectsOfType<MeshRenderer>(true))
        {
            var ms = r.sharedMaterials; bool any = false; for (int i = 0; i < ms.Length; i++)
            {
                var m = ms[i]; if (!m || m.name != "Rocks" || !AssetDatabase.GetAssetPath(m).StartsWith("Assets/Top-Down city")) continue;
                if (!own) { own = AssetDatabase.LoadAssetAtPath<Material>(p); if (!own) { own = new Material(m); AssetDatabase.CreateAsset(own, p); } own.CopyPropertiesFromMaterial(m); own.shader = Shader.Find("RPG/Worn"); own.mainTexture = m.mainTexture; own.SetTexture("_BumpMap", m.GetTexture("_BumpMap")); own.SetFloat("_BumpScale", .8f); own.SetFloat("_Glossiness", .04f); own.SetFloat("_Wear", 1.25f); own.color = new Color(1.02f, 1, .97f); own.enableInstancing = true; EditorUtility.SetDirty(own); }
                ms[i] = own; any = true;
            }
            if (any) { r.sharedMaterials = ms; n++; }
        }
        return n;
    }
    static readonly Dictionary<string, Texture2D> repainted = new Dictionary<string, Texture2D>();
    static void Repaint()
    {
        int n = 0; foreach (var t in Terrain.activeTerrains)
        {
            var td = t.terrainData; bool wood = td.name == "Whisperwood"; var ls = td.terrainLayers; for (int i = 0; i < ls.Length; i++)
            {
                var l = ls[i]; if (!l || !l.diffuseTexture || !AssetDatabase.GetAssetPath(l.diffuseTexture).StartsWith("Assets/Top-Down city")) continue; string from = l.diffuseTexture.name, key = from + wood; if (!repainted.TryGetValue(key, out var tex) || !tex) tex = repainted[key] = from == "Ground2" ? wood ? WoodTrackT : PortTrackT : from == "Ground3" ? wood ? WoodGrassT : PortGrassT : from == "Ground5" || from == "Ground1" && wood ? RuinT : from == "Ground1" ? AssetDatabase.LoadAssetAtPath<Texture2D>(Vil + "PortPave.png") : CliffT; if (!tex) continue;
                if (!AssetDatabase.GetAssetPath(l).StartsWith("Assets/RPG/")) { string to = $"Assets/RPG/World/{td.name}{from}.terrainlayer"; var c = AssetDatabase.LoadAssetAtPath<TerrainLayer>(to); if (!c) { c = new TerrainLayer(); AssetDatabase.CreateAsset(c, to); } l = ls[i] = c; }
                l.diffuseTexture = tex; l.normalMapTexture = null; l.maskMapTexture = null; l.tileOffset = Vector2.zero; l.tileSize = Vector2.one * Wide(tex, 5); l.diffuseRemapMin = Vector4.zero; l.diffuseRemapMax = Vector4.one; l.metallic = Laid(tex) ? 1 : 0; l.smoothness = Sheer(tex) ? 1 : 0; EditorUtility.SetDirty(l); n++;
            }
            td.terrainLayers = ls; EditorUtility.SetDirty(td);
        }
        n += Softened(); int bare = Boulders(); if (bare > 0) Debug.Log($"[RPG] {bare} boulders of {Here} given wear"); if (n > 0) Debug.Log($"[RPG] repainted {n} grounds of {Here}");
    }
}
