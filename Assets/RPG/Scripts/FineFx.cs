using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Finer drawings of every effect made of light, fire or ice (Resources/FxFine, drawn by Tools/make_fine_fx.py and make_fine_light.py): solid things are as coarse as the people, and a sound for each kind of spell. Whatever has no fine drawing keeps the one it had.
    public static class FineFx
    {
        /// How many frames the first drawing of each had: the fine one takes the same time from start to end.
        static readonly Dictionary<string, (int old, int now)> known = new Dictionary<string, (int, int)> { { "flame", (8, 12) }, { "flameb", (8, 12) }, { "fireburst", (8, 12) }, { "darkburst", (7, 12) }, { "smoke", (7, 11) }, { "dust", (6, 10) }, { "icespike", (7, 12) }, { "icespikeb", (7, 12) }, { "pillar", (8, 12) }, { "heal", (8, 12) }, { "hit", (5, 8) }, { "fireball", (4, 6) }, { "orb", (4, 6) }, { "light", (4, 6) }, { "shade", (4, 6) }, { "crater", (8, 12) },
            { "bolt", (5, 5) }, { "bulwark", (8, 8) }, { "chop", (5, 5) }, { "claw", (5, 5) }, { "cleave", (6, 6) }, { "crack", (7, 7) }, { "crescent", (4, 4) }, { "cross", (6, 6) }, { "dawn", (8, 8) }, { "dome", (8, 8) }, { "gust", (8, 8) }, { "halo", (4, 4) }, { "pierce", (5, 5) }, { "rally", (8, 8) }, { "rune", (8, 8) }, { "slash", (6, 6) }, { "spin", (6, 6) }, { "thrust", (4, 4) }, { "toll", (6, 6) }, { "ward", (8, 8) }, { "zip", (3, 3) }, { "cage", (8, 8) }, { "cloud", (4, 4) }, { "meteor", (4, 4) }, { "incense", (7, 7) } };   // these: Tools/make_fine_light.py
        public static bool Has(string name) => known.ContainsKey(name);
        /// Flames and ice come in two shapes, so a row of them is not one stamp repeated.
        public static string Vary(string name) => (name == "flame" || name == "icespike") && Random.value < .5f ? name + "b" : name;
        public static float Pace(string name) => known.TryGetValue(name, out var k) ? (float)k.now / k.old : 1;
        public static bool Turns(string name) => name.StartsWith("flame") || name.StartsWith("icespike") || name == "fireburst" || name == "darkburst" || name == "smoke" || name == "dust" || name == "crater";
        public static Sprite[] Art(string name)
        {
            if (!known.TryGetValue(name, out var k)) return null; var tex = Resources.Load<Texture2D>($"FxFine/{name}_{k.now}"); if (!tex) return null;
            bool floor = Fx.Stands(name); int w = tex.width / k.now; var a = new Sprite[k.now]; for (int i = 0; i < k.now; i++) a[i] = Sprite.Create(tex, new Rect(i * w, 0, w, tex.height), new Vector2(.5f, floor ? 0 : .5f), SpriteBank.PixelsPerUnit * 2, 0, SpriteMeshType.FullRect); return a;
        }

        // ---------------------------------------------------------------- what it sounds like
        static readonly Dictionary<string, (string clip, int n, float vol)> voice = new Dictionary<string, (string, int, float)> { { "flame", ("fx_fire", 2, .42f) }, { "fireburst", ("fx_burst", 2, .6f) }, { "crater", ("fx_boom", 0, .6f) }, { "icespike", ("fx_ice", 2, .5f) }, { "cage", ("fx_branch", 0, .5f) }, { "bramble", ("fx_branch", 0, .5f) }, { "pillar", ("fx_light", 0, .5f) }, { "dawn", ("fx_light", 0, .6f) }, { "rally", ("fx_chime", 0, .4f) }, { "banner", ("fx_chime", 0, .4f) }, { "ward", ("fx_ward", 0, .45f) }, { "dome", ("fx_ward", 0, .5f) }, { "bulwark", ("fx_ward", 0, .5f) }, { "darkburst", ("fx_dark", 0, .5f) }, { "smoke", ("fx_smoke", 0, .35f) }, { "bolt", ("fx_zap", 2, .38f) }, { "gust", ("fx_gust", 0, .5f) }, { "wave", ("fx_splash", 0, .5f) } };
        static readonly Dictionary<string, float> last = new Dictionary<string, float>(); public static int Heard { get; private set; }
        /// Said once when an effect appears. A dozen flames at one stroke are one fire, not twelve, and far away things are faint.
        public static void Speak(string name, Vector3 at, float size)
        {
            if (!voice.TryGetValue(name, out var v)) return; if (last.TryGetValue(name, out var t) && Time.unscaledTime >= t && Time.unscaledTime - t < .11f) return; var p = PlayerController.I; float near = p ? Mathf.InverseLerp(26, 9, (p.transform.position - at).magnitude) : 1; if (near <= 0) return; last[name] = Time.unscaledTime; Heard++;
            Sound.Play(v.n > 0 ? v.clip + Random.Range(1, v.n + 1) : v.clip, v.vol * near, .07f, Mathf.Lerp(1.08f, .88f, Mathf.InverseLerp(.8f, 3, size)));
        }
    }
}
