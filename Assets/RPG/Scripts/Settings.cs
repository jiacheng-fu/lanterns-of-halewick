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
        }
        static string Bar(int v) => v == 0 ? "Off" : v * 10 + "%";
        static Func<int, string> Names(params string[] n) => v => n[Mathf.Clamp(v, 0, n.Length - 1)];
        static Entry E(string key, string name, string help, int min, int max, int normal, Func<int, string> show) => new Entry { key = key, name = name, help = help, min = min, max = max, normal = normal, show = show };

        public static readonly Entry Master = E("master", "Master volume", "Loudness of everything.", 0, 10, 8, Bar), Music = E("music", "Music", "Loudness of the music.", 0, 10, 6, Bar), Sfx = E("sfx", "Sound effects", "Battle, menu and footstep sounds.", 0, 10, 8, Bar), Ambience = E("ambience", "Ambience", "Waves, birds and wind.", 0, 10, 6, Bar);
        public static readonly Entry Fullscreen = E("fullscreen", "Display", "Full screen or a window.", 0, 1, 1, Names("Window", "Full screen")), Quality = E("quality", "Graphics", "Lower this if the game runs slowly.", 0, 2, 2, Names("Low", "Medium", "High")), Vsync = E("vsync", "V-sync", "Stops screen tearing.", 0, 1, 1, Names("Off", "On")), Blur = E("blur", "Depth blur", "Softens the far and near distance, like a miniature.", 0, 2, 1, Names("Off", "Soft", "Strong")), Zoom = E("zoom", "Camera distance", "How much of the world you can see.", 0, 3, 1, Names("Near", "Normal", "Far", "Very far")), Shake = E("shake", "Screen shake", "Shakes and pauses the view on heavy hits.", 0, 1, 1, Names("Off", "On"));
        public static readonly Entry TextSpeed = E("text", "Text speed", "How fast people talk.", 0, 3, 1, Names("Slow", "Normal", "Fast", "Instant")), Challenge = E("challenge", "Difficulty", "How hard enemies hit.", 0, 2, 1, Names("Relaxed", "Normal", "Hard")), Hud = E("hud", "Screen display", "Health, skills, quest and gold fade away while nothing is happening, and return when they matter. The map always stays.", 0, 1, 1, Names("Always shown", "Fades when calm")), Run = E("run", "Always run", "Move at a run. Hold Shift to walk.", 0, 1, 0, Names("Off", "On")), Time = E("time", "Day and night", "Let time pass, or keep it daytime.", 0, 1, 1, Names("Always day", "Time passes")), Auto = E("auto", "Autosave", "Saves when you reach a new place, when a quest moves on and every two minutes.", 0, 1, 1, Names("Off", "On")), Map = E("map", "Small map", "A map in the corner of the screen. M opens the full map.", 0, 1, 1, Names("Off", "On"));
        public static readonly (string title, Entry[] rows)[] Pages = { ("Sound", new[] { Master, Music, Sfx, Ambience }), ("Picture", new[] { Fullscreen, Quality, Vsync, Blur, Zoom, Shake }), ("Play", new[] { Challenge, TextSpeed, Run, Time, Auto, Map, Hud }) };
        public static IEnumerable<Entry> All => Pages.SelectMany(p => p.rows);

        public static float Aperture => Blur.Value == 2 ? 1.3f : 2.2f;
        public static float CharsPerSecond => new[] { 32f, 58f, 110f, 99999f }[TextSpeed.Value];
        public static float CameraScale => new[] { .82f, 1f, 1.25f, 1.55f }[Zoom.Value];
        public static float Volume(Entry e) => Mathf.Pow(e.Value / 10f, 1.6f) * Mathf.Pow(Master.Value / 10f, 1.6f);

        public static void Reset() { foreach (var e in All) { PlayerPrefs.DeleteKey("rpg." + e.key); e.Forget(); } Apply(); }
        public static void Apply()
        {
            QualitySettings.vSyncCount = Vsync.Value; Application.targetFrameRate = Vsync.Value == 1 ? -1 : 144; int q = Quality.Value;
            QualitySettings.shadowDistance = new[] { 44, 60, 80 }[q]; QualitySettings.shadowCascades = new[] { 1, 2, 4 }[q]; QualitySettings.shadowResolution = new[] { ShadowResolution.Medium, ShadowResolution.High, ShadowResolution.VeryHigh }[q]; QualitySettings.lodBias = new[] { .8f, 1.3f, 2f }[q];
            if (!Application.isEditor && !Application.isBatchMode)
            {
                bool full = Fullscreen.Value == 1; if (Screen.fullScreen != full) { if (full) Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow); else Screen.SetResolution(Display.main.systemWidth * 3 / 4, Display.main.systemHeight * 3 / 4, FullScreenMode.Windowed); }
            }
            Look(); if (Sound.I) Sound.I.Refresh();
        }
        /// Applies picture options to the effects of the scene that is open.
        public static void Look()
        {
            foreach (var v in UnityEngine.Object.FindObjectsOfType<PostProcessVolume>())
            {
                var p = v.profile;   // a private copy, so the asset on disk is never changed
                if (p.TryGetSettings<DepthOfField>(out var d)) { d.enabled.value = Blur.Value > 0 && Quality.Value > 0; d.aperture.value = Aperture; }
                if (p.TryGetSettings<AmbientOcclusion>(out var a)) a.enabled.value = Quality.Value > 0;
            }
        }
    }
}
