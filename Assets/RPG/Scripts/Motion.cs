using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG
{
    /// Keeps the in-between pictures of everybody in view (see Gait). They are drawn on demand, one direction of one gait at a time and never more than a moment's work in a frame; until then the plain walk sheet stands in. What the last place needed is thrown away in the next.
    public static class Motion
    {
        class Book { public Color32[] art; public readonly Sprite[][] pages = new Sprite[Gait.Sets * 4][]; public readonly Texture2D[] sheets = new Texture2D[Gait.Sets * 4]; public float used; }
        static readonly Dictionary<string, Book> books = new Dictionary<string, Book>(); static readonly List<string> old = new List<string>(); static readonly Vector2 feet = new Vector2(.5f, 0);
        static readonly Stopwatch watch = new Stopwatch(); static int frame = -1; static double spent; static float sweep = -1; static bool off;
        /// How long drawing may take in one frame, in milliseconds. At least one page is always drawn.
        public static double Budget = 1.5; public static int Drawn { get; private set; } public static double Total { get; private set; } public static double Worst { get; private set; } public static long Bytes { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot() { books.Clear(); Bytes = 0; Drawn = 0; Total = Worst = 0; off = SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null; SceneManager.sceneLoaded -= Loaded; SceneManager.sceneLoaded += Loaded; }
        static void Loaded(Scene s, LoadSceneMode m) => sweep = Time.unscaledTime + 12;

        /// The pictures of one gait in one direction, or null while they are not drawn yet.
        public static Sprite[] Get(string sheet, int set, int row)
        {
            if (off) return null; if (!books.TryGetValue(sheet, out var b)) books[sheet] = b = new Book(); b.used = Time.unscaledTime; int k = set * 4 + row; var p = b.pages[k]; if (p != null && p[0]) return p;
            if (frame != Time.frameCount) { frame = Time.frameCount; spent = 0; if (sweep > 0 && Time.unscaledTime > sweep) Sweep(); } if (spent > 0 && spent + (b.art == null ? .7 : .3) > Budget) return null;
            watch.Restart(); if (b.art == null) b.art = Read(sheet); int n = Gait.Size[set], w = n * Gait.W; var px = Scratch(w * Gait.H); for (int i = 0; i < n; i++) Gait.Draw(b.art, sheet, row, set, i, px, i * Gait.W, w);
            for (int y = 0; y < Gait.H / 2; y++) { int a = y * w, z = (Gait.H - 1 - y) * w; System.Array.Copy(px, a, line, 0, w); System.Array.Copy(px, z, px, a, w); System.Array.Copy(line, 0, px, z, w); }
            var t = new Texture2D(w, Gait.H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = sheet, hideFlags = HideFlags.DontSave }; t.SetPixels32(px); t.Apply(false, true); p = new Sprite[n]; for (int i = 0; i < n; i++) p[i] = Sprite.Create(t, new Rect(i * Gait.W, 0, Gait.W, Gait.H), feet, SpriteBank.PixelsPerUnit, 0, SpriteMeshType.FullRect);
            b.pages[k] = p; b.sheets[k] = t; Bytes += w * Gait.H * 4; watch.Stop(); double ms = watch.Elapsed.TotalMilliseconds; spent += ms; Drawn++; Total += ms; if (ms > Worst) Worst = ms; return p;
        }
        /// One picture for somebody who walks: phase counts rounds of two steps.
        public static Sprite Step(string sheet, int set, int row, float phase) { var p = Get(sheet, set, row); if (p != null) return p[(int)(Mathf.Repeat(phase, 1) * p.Length) % p.Length]; return SpriteBank.Walk(sheet)[row * 3 + plain[(int)(Mathf.Repeat(phase, 1) * 4) & 3]]; }
        /// The ground covered in this frame, as measured. Where that cannot be a step (somebody was put somewhere else, or is carried) it is what the speed says.
        public static float Covered(float measured, float meant) => measured > 14 * Time.deltaTime ? meant : Mathf.Max(measured, meant * .15f);
        static readonly int[] plain = { 0, 1, 2, 1 }; static readonly Color32[] line = new Color32[Gait.W * 20]; static readonly Dictionary<int, Color32[]> scratch = new Dictionary<int, Color32[]>();
        static Color32[] Scratch(int n) { if (!scratch.TryGetValue(n, out var a)) scratch[n] = a = new Color32[n]; return a; }

        /// The pixels of a walk sheet, first row at the top. The sheets themselves live only on the graphics chip, so they are read back from there.
        static Color32[] Read(string sheet)
        {
            var t = SpriteBank.Walk(sheet)[0].texture; int w = t.width, h = t.height; Color32[] a; if (t.isReadable) a = t.GetPixels32(); else
            {
                var was = RenderTexture.active; var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, QualitySettings.activeColorSpace == ColorSpace.Linear ? RenderTextureReadWrite.sRGB : RenderTextureReadWrite.Linear); Graphics.Blit(t, rt); RenderTexture.active = rt; var c = new Texture2D(w, h, TextureFormat.RGBA32, false); c.ReadPixels(new Rect(0, 0, w, h), 0, 0, false); a = c.GetPixels32(); RenderTexture.active = was; RenderTexture.ReleaseTemporary(rt); Object.Destroy(c);
            }
            var o = new Color32[w * h]; for (int y = 0; y < h; y++) System.Array.Copy(a, (h - 1 - y) * w, o, y * w, w); return o;
        }
        static void Sweep()
        {
            sweep = -1; old.Clear(); foreach (var k in books) if (Time.unscaledTime - k.Value.used > 11) old.Add(k.Key);
            foreach (var n in old) { var b = books[n]; for (int i = 0; i < b.pages.Length; i++) { if (b.pages[i] != null) foreach (var s in b.pages[i]) Object.Destroy(s); if (b.sheets[i]) { Bytes -= b.sheets[i].width * b.sheets[i].height * 4; Object.Destroy(b.sheets[i]); } } books.Remove(n); }
        }
    }
}
