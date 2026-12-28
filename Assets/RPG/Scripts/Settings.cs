using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace RPG
{
    /// Player options. Stored separately from save games.
    public static class Settings
    {
        public class Entry
        {
            public string key, name, help; public int min, max, normal; public Func<int, string> show; int? cache;
            public int Value { get => cache ?? (cache = Mathf.Clamp(PlayerPrefs.GetInt("rpg." + key, normal), min, max)).Value; set { cache = Mathf.Clamp(value, min, max); PlayerPrefs.SetInt("rpg." + key, cache.Value); Apply(); } }
            public string Text => show(Value);
            public void Forget() => cache = null;
            /// Changes it for this run only, for tests.
            public void Pretend(int v) => cache = Mathf.Clamp(v, min, max);
        }
        static string Bar(int v) => v == 0 ? "Off" : v * 10 + "%";
        static Func<int, string> Names(params string[] n) => v => n[Mathf.Clamp(v, 0, n.Length - 1)];
        static Entry E(string key, string name, string help, int min, int max, int normal, Func<int, string> show) => new Entry { key = key, name = name, help = help, min = min, max = max, normal = normal, show = show };

        public static readonly Entry Master = E("master", "Master volume", "Loudness of everything.", 0, 10, 8, Bar), Music = E("music", "Music", "Loudness of the music.", 0, 10, 6, Bar), Sfx = E("sfx", "Sound effects", "Battle, menu and footstep sounds.", 0, 10, 8, Bar), Ambience = E("ambience", "Ambience", "Waves, birds and wind.", 0, 10, 6, Bar);
        public static readonly Entry Fullscreen = E("fullscreen", "Display", "Full screen or a window.", 0, 1, 1, Names("Window", "Full screen")), Quality = E("graphics", "Graphics", "Shadows, blur, glow and fine detail. The first time you play, this is set to suit your computer. Lower it if the game runs slowly.", 0, 3, 3, Names("Very low", "Low", "Medium", "High")), Scale = E("scale", "World sharpness", "How finely the world is drawn. Automatic lowers it when the game cannot keep up. Text always stays sharp.", 0, 4, 0, Names("Automatic", "50%", "65%", "80%", "Full")), Cap = E("cap", "Frame rate", "A lower limit keeps a laptop cooler and its battery going for longer.", 0, 2, 0, Names("Like the screen", "At most 60", "At most 30")), Vsync = E("vsync", "V-sync", "Stops screen tearing.", 0, 1, 1, Names("Off", "On")), Blur = E("blur", "Depth blur", "Softens the far and near distance, like a miniature.", 0, 2, 1, Names("Off", "Soft", "Strong")), Zoom = E("zoom", "Camera distance", "How much of the world you can see.", 0, 3, 1, Names("Near", "Normal", "Far", "Very far")), Shake = E("shake", "Screen shake", "Shakes and pauses the view on heavy hits.", 0, 1, 1, Names("Off", "On"));
        public static readonly Entry TextSpeed = E("text", "Text speed", "How fast people talk.", 0, 3, 1, Names("Slow", "Normal", "Fast", "Instant")), Challenge = E("challenge", "Difficulty", "How hard enemies hit.", 0, 2, 1, Names("Relaxed", "Normal", "Hard")), Hud = E("hud", "Screen display", "Health, skills, quest and gold fade away while nothing is happening, and return when they matter. The map always stays.", 0, 1, 1, Names("Always shown", "Fades when calm")), Run = E("run", "Always run", "Move at a run. Hold Shift to walk.", 0, 1, 0, Names("Off", "On")), Time = E("time", "Day and night", "Let time pass, or keep it daytime.", 0, 1, 1, Names("Always day", "Time passes")), Auto = E("auto", "Autosave", "Saves when you reach a new place, when a quest moves on and every two minutes.", 0, 1, 1, Names("Off", "On")), Map = E("map", "Small map", "A map in the corner of the screen. M opens the full map.", 0, 1, 1, Names("Off", "On"));
        public static readonly (string title, Entry[] rows)[] Pages = { ("Sound", new[] { Master, Music, Sfx, Ambience }), ("Picture", new[] { Fullscreen, Quality, Scale, Cap, Vsync, Blur, Zoom, Shake }), ("Play", new[] { Challenge, Coach.Hints, TextSpeed, Run, Time, Auto, Map, Hud }), ("Comfort", Comfort.Rows) };
        public static IEnumerable<Entry> All => Pages.SelectMany(p => p.rows);

        // ---------------------------------------------------------------- fitting the computer
        /// The most and the fewest lines the world is drawn with when the size is automatic.
        public static float Lines => new[] { 480f, 720f, 900f, 99999f }[Quality.Value]; public static float LeastLines => new[] { 288f, 450f, 600f, 720f }[Quality.Value]; public static float FixedScale => new[] { 1, .5f, .65f, .8f, 1 }[Scale.Value];
        static int Hertz => Mathf.Clamp(Screen.currentResolution.refreshRate, 30, 360);
        /// The frame rate the automatic size aims for.
        public static float Wanted => Cap.Value == 2 ? 30 : Mathf.Min(Quality.Value == 0 ? 40 : 60, QualitySettings.vSyncCount > 1 ? Hertz / QualitySettings.vSyncCount : Hertz);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Fit() { if (Application.isEditor) return; Quality.normal = Guess(SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize, SystemInfo.systemMemorySize, SystemInfo.processorCount); if (!Application.isBatchMode) Quality.normal = Mathf.Min(Quality.normal, PlayerPrefs.GetInt("rpg.fits", 3)); Quality.Forget(); Cap.normal = Quality.normal < 3 || SystemInfo.batteryStatus != BatteryStatus.Unknown ? 1 : 0; Cap.Forget(); Debug.Log($"[RPG] {SystemInfo.graphicsDeviceName}, {SystemInfo.graphicsMemorySize} MB: graphics start at {Quality.Text}"); }
        /// Which graphics suit a chip: 0 very low, 1 low, 2 medium, 3 high. Built-in ones report the computer's own memory as theirs, in any amount, so only the name tells them from a real card. Checked against real names by GuessTest.
        public static int Guess(string gpu, int vram, int ram, int threads)
        {
            int best = Chip(gpu, vram, threads); if (ram > 0 && ram < 5000 || threads <= 2) best = 0; else if (ram > 0 && ram < 7000 || threads <= 4) best = Mathf.Min(best, vram >= 5500 ? 2 : 1); return best;   // an old processor or little memory holds a good card back
        }
        static int Chip(string gpu, int vram, int threads)
        {
            string g = gpu.ToLowerInvariant().Replace("(r)", "").Replace("(tm)", "").Replace("  ", " "); bool Any(params string[] l) => l.Any(g.Contains); int some = threads >= 8 ? 2 : 1; bool small = vram > 0 && vram < 2500;
            if (Any("llvmpipe", "softpipe", "lavapipe", "software", "basic render", "swiftshader")) return 0;
            if (Any("nvidia", "geforce", "quadro")) return Any("gt 4", "gt 5", "gt 6", "gt 7", "gts ", "geforce 8", "geforce 9", "quadro nvs") || vram > 0 && vram < 1400 ? 0 : Any(" mx", "940m", "930m", "920m", "gt 10", "gtx 4", "gtx 5", "gtx 6", "gtx 7", "gtx 8", "gtx 95") || small ? 1 : vram < 4500 ? 2 : 3;
            if (g.Contains("apple")) return Any("pro", "max", "ultra", "m3", "m4", "m5") ? 3 : 2;
            if (g.Contains("intel")) return Any("arc b", "arc a5", "arc a7") ? 3 : Any("arc", "iris xe", "xe graphics", "140v", "130v", "140t", "intel graphics") ? 2 : Any("iris", "uhd", "hd graphics 5", "hd graphics 6") ? 1 : 0;
            if (Any("radeon", "amd", "ati "))
            {
                bool card = Any("radeon rx ", "radeon pro ", "firepro") && !(g.Contains("rx vega ") && !Any("vega 56", "vega 64")); if (card) return small ? 1 : vram < 4500 ? 2 : 3;
                if (System.Text.RegularExpressions.Regex.IsMatch(g, @"\b([678][4-9]0m|80[456]0s)\b") || Any("phoenix", "hawk", "strix", "krackan", "gfx1103", "gfx115", "rembrandt", "van gogh", "vangogh")) return 2;
                if (Any("raphael", "mendocino", "gfx1036", "gfx1037", "renoir", "cezanne", "lucienne", "barcelo", "raven", "picasso", "vega", "610m")) return 1; if (Any("hd 5", "hd 6", "hd 7", "hd 8", " r2 ", " r3 ", " r4 ", " r5 ", "stoney", "carrizo", "kaveri", "mullins")) return 0; return some;
            }
            return some;
        }
        /// Even the smallest picture is too slow: go down a step, unless the player chose this one.
        public static void TooSlow(float fps) { if (PlayerPrefs.HasKey("rpg." + Quality.key) || Quality.Value == 0 || fps > Wanted * .75f) return; PlayerPrefs.SetInt("rpg.fits", Quality.normal = Quality.Value - 1); Quality.Forget(); Apply(); UI.Toast($"Graphics set to {Quality.Text} to keep things smooth. You can change this in Settings"); }

        public static float Aperture => (Blur.Value == 2 ? 1.3f : 2.2f) / Sharpness.Scale;   // the lens blurs a smaller picture more, so it is stopped down to match
        public static float CharsPerSecond => new[] { 32f, 58f, 110f, 99999f }[TextSpeed.Value];
        public static float CameraScale => new[] { .82f, 1f, 1.25f, 1.55f }[Zoom.Value];
        public static float Volume(Entry e) => Mathf.Pow(e.Value / 10f, 1.6f) * Mathf.Pow(Master.Value / 10f, 1.6f);

        public static void Reset() { foreach (var e in All) { PlayerPrefs.DeleteKey("rpg." + e.key); e.Forget(); } PlayerPrefs.DeleteKey("rpg.fits"); Apply(); }
        public static void Apply()
        {
            int most = new[] { 0, 60, 30 }[Cap.Value]; QualitySettings.vSyncCount = Vsync.Value == 0 ? 0 : most == 0 ? 1 : Mathf.Clamp(Mathf.RoundToInt((float)Hertz / most), 1, 4); Application.targetFrameRate = Vsync.Value == 1 ? -1 : most == 0 ? 144 : most; int q = Quality.Value; Sharpness.Reset();
            QualitySettings.shadowDistance = new[] { 40, 44, 60, 80 }[q]; QualitySettings.shadowCascades = new[] { 1, 1, 2, 4 }[q]; QualitySettings.shadowResolution = new[] { ShadowResolution.Low, ShadowResolution.Medium, ShadowResolution.High, ShadowResolution.VeryHigh }[q]; QualitySettings.shadows = q == 0 ? ShadowQuality.HardOnly : ShadowQuality.All; QualitySettings.globalTextureMipmapLimit = q == 0 ? 1 : 0; QualitySettings.lodBias = new[] { .6f, .8f, 1.3f, 2f }[q]; Thrift.Refresh();
            if (!Application.isEditor && !Application.isBatchMode)
            {
                bool full = Fullscreen.Value == 1; if (Screen.fullScreen != full) { if (full) Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow); else Screen.SetResolution(Display.main.systemWidth * 3 / 4, Display.main.systemHeight * 3 / 4, FullScreenMode.Windowed); }
            }
            Look(); if (Sound.I) Sound.I.Refresh();
        }
        /// Applies picture options to the effects of the scene that is open.
        public static void Look()
        {
            foreach (var l in UnityEngine.Object.FindObjectsOfType<PostProcessLayer>()) { l.antialiasingMode = Quality.Value == 0 ? PostProcessLayer.Antialiasing.None : Quality.Value == 1 ? PostProcessLayer.Antialiasing.FastApproximateAntialiasing : PostProcessLayer.Antialiasing.SubpixelMorphologicalAntialiasing; l.fastApproximateAntialiasing.fastMode = true; }
            foreach (var v in UnityEngine.Object.FindObjectsOfType<PostProcessVolume>())
            {
                var p = v.profile;   // a private copy, so the asset on disk is never changed
                if (p.TryGetSettings<DepthOfField>(out var d)) { d.enabled.value = Blur.Value > 0 && Quality.Value > 0; d.aperture.value = Aperture; d.kernelSize.value = Quality.Value == 3 ? KernelSize.Large : Quality.Value == 2 ? KernelSize.Medium : KernelSize.Small; }
                if (p.TryGetSettings<AmbientOcclusion>(out var a)) a.enabled.value = Quality.Value > 2; if (p.TryGetSettings<Bloom>(out var b)) { b.enabled.value = Quality.Value > 0; b.fastMode.value = Quality.Value == 1; b.fastMode.overrideState = true; }
            }
        }
    }
}
