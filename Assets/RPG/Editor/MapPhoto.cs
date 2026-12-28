using System.IO; using System.Linq; using System.Threading.Tasks; using RPG; using UnityEditor; using UnityEngine;

/// The map pictures are real shots of the scenes, taken from above by a slightly tilted camera in plain daylight.
public static partial class MapPaint
{
    /// Degrees away from straight down.
    const float Tilt = 24;
    /// The camera stands very far off with a long lens, which is as good as flat but keeps the water working.
    const float Far = 1500;
    /// For a sheet shot in pieces the camera stands so far off that a mountain leans the same way on both sides of every join.
    const float Farther = 9000;
    /// Makes the open scene ready: full detail, clear air, no people, a high soft sun.
    static void Daylight(float reach, Light main = null)
    {
        Shader.SetGlobalFloat("_Night", 0); RenderSettings.fog = false; QualitySettings.lodBias = 100; QualitySettings.shadowDistance = reach; QualitySettings.shadowCascades = 1; QualitySettings.shadowResolution = ShadowResolution.VeryHigh; QualitySettings.shadows = ShadowQuality.All; QualitySettings.pixelLightCount = 4;
        foreach (var s in Object.FindObjectsOfType<SpriteRenderer>()) s.enabled = false; foreach (var p in Object.FindObjectsOfType<ParticleSystemRenderer>()) p.enabled = false; foreach (var r in Object.FindObjectsOfType<MeshRenderer>()) if (r.name == "Halo" || r.GetComponent<TextMesh>()) r.enabled = false;
        foreach (var t in Object.FindObjectsOfType<Terrain>()) { t.basemapDistance = 20000; t.heightmapPixelError = 1; t.detailObjectDistance = 0; t.treeDistance = 2000; t.treeBillboardDistance = 2000; }
        main = main ? main : RenderSettings.sun; foreach (var l in Object.FindObjectsOfType<Light>()) if (l.type != LightType.Directional || main && l != main) l.enabled = false; if (!main) main = Object.FindObjectsOfType<Light>().First(l => l.type == LightType.Directional);
        main.transform.rotation = Quaternion.Euler(50, 218, 0); main.color = new Color(1, .95f, .85f); main.intensity = 1.35f; main.cookie = null; main.shadows = LightShadows.Soft; main.shadowStrength = .72f; main.shadowCustomResolution = 8192; main.shadowBias = .05f; main.shadowNormalBias = .4f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight; RenderSettings.ambientSkyColor = new Color(.62f, .68f, .82f); RenderSettings.ambientEquatorColor = new Color(.56f, .56f, .6f); RenderSettings.ambientGroundColor = new Color(.34f, .32f, .33f);
    }
    /// The shot itself, W by H pixels in light values. Height leans up the page; the ground is put back where it belongs, so marks still fit.
    static Vector3[] Snap(Area a, int tiles = 1)
    {
        float Far = tiles > 1 ? Farther : MapPaint.Far; float tan = Mathf.Tan(Tilt * Mathf.Deg2Rad), cos = Mathf.Cos(Tilt * Mathf.Deg2Rad); var cam = new GameObject("map cam").AddComponent<Camera>(); cam.renderingPath = RenderingPath.DeferredShading; cam.allowHDR = true; cam.allowMSAA = false; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(a.look.far.x * .5f, a.look.far.y * .5f, a.look.far.z * .5f); var look = new Vector3(0, -cos, -Mathf.Sin(Tilt * Mathf.Deg2Rad)); cam.transform.SetPositionAndRotation(new Vector3(a.x0 + a.w / 2, 0, a.z0 + a.h / 2) - look * Far, Quaternion.LookRotation(look, Vector3.back)); cam.nearClipPlane = Far - 500; cam.farClipPlane = Far + 500;
        float sea = Object.FindObjectsOfType<MeshRenderer>().Where(r => (r.name == "Water" || r.name == "Plane") && r.bounds.size.x > 20).Select(r => r.bounds.max.y).DefaultIfEmpty(-99).Max(); var up = Soft(a.height.Select((y, i) => a.wet[i] ? Mathf.Max(y, sea) : y).ToArray(), a.gw, a.gh, 5); float room = Mathf.Max(12, up.Max() + 2) * tan; int tall = Mathf.RoundToInt((a.h + 2 * room) * a.px); var px = new Color[a.W * tall];
        // a very large sheet is shot in pieces, so nothing leans away from the middle
        for (int ty = 0; ty < tiles; ty++) for (int tx = 0; tx < tiles; tx++)
            {
                int l = a.W * tx / tiles, w = a.W * (tx + 1) / tiles - l, d = tall * ty / tiles, h = tall * (ty + 1) / tiles - d; float mx = a.x0 + a.w - (l + w / 2f) / a.px, mz = a.z0 + a.h + room - (d + h / 2f) / a.px; cam.transform.position = new Vector3(mx, 0, mz) - look * Far; cam.fieldOfView = 2 * Mathf.Atan(h / a.px / 2 * cos / Far) * Mathf.Rad2Deg; cam.aspect = w / (h * cos);
                var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear); cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGBAHalf, false, true); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); RenderTexture.active = null; var part = t.GetPixels(); for (int y = 0; y < h; y++) System.Array.Copy(part, y * w, px, (d + y) * a.W + l, w); Object.DestroyImmediate(t); cam.targetTexture = null; Object.DestroyImmediate(rt);
            }
        Object.DestroyImmediate(cam.gameObject);
        var o = new Vector3[a.W * a.H]; float per = 1 / (a.px * a.cell);
        Parallel.For(0, a.H, y => { for (int x = 0; x < a.W; x++) { float q = y + (Get(up, a, (x + .5f) * per, (y + .5f) * per) * tan + room) * a.px; int j = Mathf.Clamp((int)q, 0, tall - 2); float f = Mathf.Clamp01(q - j); var c = Color.LerpUnclamped(px[j * a.W + x], px[(j + 1) * a.W + x], f); o[y * a.W + x] = C(c.r, c.g, c.b); } }); return o;
    }
    static readonly Vector3 Page = C(.87f, .79f, .63f);
    static float Film(float v) { v = Mathf.Max(0, v); v = v < .6f ? v : .6f + .4f * (1 - Mathf.Exp(-(v - .6f) / .4f)); return Mathf.LinearToGammaSpace(v); }
    /// Halves the shot, brings it to screen colours and darkens the rim a little.
    static void Print(Area a, Vector3[] c, string file)
    {
        int W = a.W, w = W / 2, h = a.H / 2; var lum = c.Where((_, i) => i % 97 == 0).Select(q => q.x * .3f + q.y * .59f + q.z * .11f).OrderBy(v => v).ToArray(); float gain = a.gain = (a.scene == "Frostpeak" ? .52f : .3f) / Mathf.Max(.02f, lum[lum.Length * 6 / 10]); gain = Mathf.Clamp(gain, .6f, a.scene == "Saltcove" ? 1.3f : 2.6f); a.gain = gain; float deep = a.expo != null ? 3 : 1; float per = 1 / (a.px * a.cell); var off = Soft(Away(i => a.walk[i] > .5f || a.wet[i], a.gw, a.gh), a.gw, a.gh, 3); var blot = new float[a.gw * a.gh]; for (int j = 0; j < a.gh; j++) for (int i = 0; i < a.gw; i++) blot[j * a.gw + i] = Mathf.PerlinNoise(i * .05f + 3, j * .05f + 9) - .5f; var o = new Color[w * h]; Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { int n = y * 2 * W + x * 2; float gn = a.expo != null ? Get(a.expo, a, (x * 2 + 1) * per, (y * 2 + 1) * per) : gain; Vector3 q = Vector3.zero; foreach (int m in new[] { n, n + 1, n + W, n + W + 1 }) q += C(Film(c[m].x * gn), Film(c[m].y * gn), Film(c[m].z * gn)); q /= 4; float g = q.x * .3f + q.y * .59f + q.z * .11f; q = Vector3.LerpUnclamped(C(g, g, g), q, a.expo != null ? .9f : 1.05f); q = Vector3.Scale(q, C(1.03f, 1, .95f)); float rim = Mathf.Min(Mathf.Min(x, w - x), Mathf.Min(y, h - y)) * 2 / a.px, u = (x * 2 + 1) * per, v = (y * 2 + 1) * per, b = Get(blot, a, u, v); q = Vector3.Lerp(q, Page * (.94f + .1f * g), Mathf.Max(1 - Step(3 * deep, 15 * deep, rim + b * 9 * deep), (deep > 1 ? 0 : .5f) * Step(14, 44, Get(off, a, u, v) * a.cell + b * 10))); o[y * w + x] = new Color(q.x, q.y, q.z, 1); } });
        var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.SetPixels(o); File.WriteAllBytes(file, t.EncodeToJPG(93)); Object.DestroyImmediate(t); Debug.Log($"[RPG] map shot: {file} {w}x{h} gain {gain:0.00}");
    }
}
