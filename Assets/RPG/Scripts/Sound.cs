using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Music with crossfades, background ambience and one-shot effects. Clips live in Resources/Audio.
    public class Sound : MonoBehaviour
    {
        public static Sound I; AudioSource a, b, amb, fx; string track, scenery; float mix = 1, gullAt; static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>(); static readonly HashSet<string> missing = new HashSet<string>();
        static readonly Dictionary<string, float> last = new Dictionary<string, float>();
        void Awake() { I = this; a = Source(true); b = Source(true); amb = Source(true); fx = Source(false); }
        AudioSource Source(bool loop) { var s = gameObject.AddComponent<AudioSource>(); s.loop = loop; s.playOnAwake = false; s.volume = 0; s.ignoreListenerPause = true; if (!loop) s.volume = 1; return s; }
        static AudioClip Clip(string path)
        {
            if (clips.TryGetValue(path, out var c) && c) return c; c = Resources.Load<AudioClip>("Audio/" + path);
            if (!c && missing.Add(path)) Debug.LogWarning("Missing sound " + path); return clips[path] = c;
        }
        public static string Track => I ? I.track : null;
        /// Fades to another piece of music. Null fades to silence.
        public static void Music(string name)
        {
            if (!I || I.track == name) return; I.track = name; (I.a, I.b) = (I.b, I.a); I.mix = 0; I.a.Stop(); if (string.IsNullOrEmpty(name)) { I.a.clip = null; return; }
            I.a.clip = Clip("Music/" + name); if (I.a.clip) I.a.Play();
        }
        /// Each country fights to a tune of its own, and the port has another for the evening.
        static readonly Dictionary<string, string> battles = new Dictionary<string, string> { { "Whisperwood", "battle_wood" }, { "Greenhollow", "battle_farm" }, { "Saltcove", "battle_coast" }, { "Frostpeak", "battle_snow" }, { "Suncleft", "battle_desert" }, { "Fenmere", "battle_fen" } };
        public static string Battle(Vector3 at) => Attraction.Tier(at) == 2 ? "battle_ruins" : battles.TryGetValue(Attraction.Region, out var b) ? b : "battle"; public static bool Fighting => Track != null && Track.StartsWith("battle");
        public static string Calm(string day) => day == "town" && DayNight.IsNight ? "town_night" : day;
        public static void Ambience(string name) { if (!I || I.scenery == name) return; I.scenery = name; I.amb.Stop(); I.amb.clip = string.IsNullOrEmpty(name) ? null : Clip("Music/amb_" + name); if (I.amb.clip) { I.amb.time = 0; I.amb.Play(); } }
        public static void Play(string name, float vol = 1, float vary = .05f, float pitch = 1)
        {
            if (!I) return; if (last.TryGetValue(name, out var t) && Time.unscaledTime - t < .035f) return; last[name] = Time.unscaledTime; var c = Clip("Sfx/" + name); if (!c) return;
            I.fx.pitch = pitch * Random.Range(1 - vary, 1 + vary); I.fx.PlayOneShot(c, vol * Settings.Volume(Settings.Sfx));
        }
        public static void Any(string stem, int n, float vol = 1) => Play(stem + Random.Range(1, n + 1), vol, .1f);
        public void Refresh() { }
        void Update()
        {
            mix = Mathf.MoveTowards(mix, 1, Time.unscaledDeltaTime / 1.4f); float m = Settings.Volume(Settings.Music); a.volume = m * Mathf.Sqrt(mix); b.volume = m * Mathf.Sqrt(1 - mix); if (mix >= 1 && b.isPlaying) b.Stop();
            amb.volume = Mathf.MoveTowards(amb.volume, Settings.Volume(Settings.Ambience) * (Game.I && Game.I.Fighting ? .2f : .7f), Time.unscaledDeltaTime * .5f);
            if (scenery == "waves" && Time.unscaledTime > gullAt) { if (gullAt > 0 && Clip("Sfx/gull1")) fx.PlayOneShot(Clip(Random.value < .5f ? "Sfx/gull1" : "Sfx/gull4"), .35f * Settings.Volume(Settings.Ambience)); gullAt = Time.unscaledTime + Random.Range(9f, 26f); }
        }
    }
}
