using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Music with crossfades, background ambience and one-shot effects. Clips live in Resources/Audio.
    public class Sound : MonoBehaviour
    {
        public static Sound I; AudioSource a, b, amb, fx; readonly AudioSource[] shots = new AudioSource[12]; int shot; string track, scenery; float mix = 1, gullAt; static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>(); static readonly HashSet<string> missing = new HashSet<string>();
        static readonly Dictionary<string, float> last = new Dictionary<string, float>();
        void Awake() { I = this; a = Source(true); b = Source(true); amb = Source(true); fx = Source(false); for (int i = 0; i < shots.Length; i++) shots[i] = Source(false); }
        AudioSource Source(bool loop) { var s = gameObject.AddComponent<AudioSource>(); s.loop = loop; s.playOnAwake = false; s.volume = 0; s.ignoreListenerPause = true; if (!loop) s.volume = 1; return s; }
        /// Reads the effects from the disk one at a time while nothing much happens, so that the first blow of a fight does not have to wait for its sound.
        System.Collections.IEnumerator Start() { yield return null; foreach (var c in Resources.LoadAll<AudioClip>("Audio/Sfx")) { clips["Sfx/" + c.name] = c; if (c.loadState == AudioDataLoadState.Unloaded) { c.LoadAudioData(); yield return null; yield return null; } } }
        static AudioClip Clip(string path)
        {
            if (clips.TryGetValue(path, out var c) && c) return c; c = Resources.Load<AudioClip>("Audio/" + path);
            if (!c && missing.Add(path)) Debug.LogWarning("Missing sound " + path); return clips[path] = c;
        }
        public static string Track => I ? I.track : null;
        /// Fades to another piece of music. Null fades to silence.
        public static void Music(string name)
        {
            if (!I || I.track == name) return; I.track = name; (I.a, I.b) = (I.b, I.a); I.songB = I.songA; I.songA = name != null && songs.TryGetValue(name, out var k) ? k : 1; I.mix = 0; I.a.Stop(); if (string.IsNullOrEmpty(name)) { I.a.clip = null; return; }
            I.a.clip = Clip("Music/" + name); if (I.a.clip) I.a.Play();
        }
        /// Each country fights to a tune of its own, and the port has another for the evening.
        static readonly Dictionary<string, string> battles = new Dictionary<string, string> { { "Whisperwood", "battle_wood" }, { "Greenhollow", "battle_farm" }, { "Saltcove", "battle_coast" }, { "Frostpeak", "battle_snow" }, { "Suncleft", "battle_desert" }, { "Fenmere", "battle_fen" } };
        public static string Battle(Vector3 at) => Attraction.Tier(at) == 2 ? "battle_ruins" : battles.TryGetValue(Attraction.Region, out var b) ? b : Land.Of(Attraction.Region)?.Battle ?? "battle"; public static bool Fighting => Track != null && Track.StartsWith("battle");
        public static string Calm(string day) => day == "town" && DayNight.IsNight ? "town_night" : day;
        public static void Ambience(string name) { if (!I || I.scenery == name) return; I.scenery = name; I.amb.Stop(); I.amb.clip = string.IsNullOrEmpty(name) ? null : Clip("Music/amb_" + name); if (I.amb.clip) { I.amb.time = 0; I.amb.Play(); } }
        /// Recordings that came much louder than the rest, measured, and what they are turned down to. The waves would otherwise drown the music.
        static readonly Dictionary<string, float> tame = new Dictionary<string, float> { { "coin", .5f }, { "levelup", .42f }, { "heal", .5f }, { "magic", .55f }, { "break", .7f }, { "encounter", .7f }, { "m_giant", .75f }, { "quest", .75f }, { "m_beast", .8f }, { "door", .8f }, { "m_shade", .85f }, { "hit2", .85f }, { "fx_fire2", .65f }, { "v_trilobite_hurt", .5f }, { "v_gilt_bite", .65f }, { "v_wrackman_bite", .65f }, { "v_viper_bite", .65f }, { "w_knives_heavy", .65f }, { "w_knives_hit2", .65f }, { "w_cross_dash", .65f }, { "buff", 1.7f }, { "page", 1.6f }, { "buy", 1.4f } }; const float Waves = .4f;
        /// The songs come from many hands: these bring them to one loudness, a fight a little above a walk.
        static readonly Dictionary<string, float> songs = new Dictionary<string, float> { { "ruins", 1.2f }, { "strand", 1.15f }, { "stair", 1.1f }, { "tangle", 0.84f }, { "boss", 0.94f }, { "battle_strand", 0.9f }, { "battle_tangle", 0.95f }, { "battle_moor", 1.13f }, { "battle_fen", 1.1f }, { "battle_stair", 1.08f }, { "victory", 1.3f } }; float songA = 1, songB = 1;
        public static void Play(string name, float vol = 1, float vary = .05f, float pitch = 1)
        {
            if (!I) return; if (last.TryGetValue(name, out var t) && Time.unscaledTime - t < .035f) return; last[name] = Time.unscaledTime; var c = Clip("Sfx/" + name); if (!c) return;
            if (tame.TryGetValue(name, out var less)) vol *= less; var s = I.shots[I.shot = (I.shot + 1) % I.shots.Length]; for (int i = 0; i < I.shots.Length && s.isPlaying; i++) s = I.shots[I.shot = (I.shot + 1) % I.shots.Length]; s.pitch = pitch * Random.Range(1 - vary, 1 + vary); s.clip = c; s.volume = Mathf.Min(1, vol * Settings.Volume(Settings.Sfx)); s.Play();
        }
        /// The voice of a monster: "call" when it has seen you, "bite" as it strikes, "hurt" and "die". The older ones have a single cry for all of it.
        public static void Cry(string voice, float vol = 1, float vary = .05f, float pitch = 1, string what = "call") { if (voice == null) return; bool own = voice.StartsWith("v_"); Play(own ? voice + "_" + what : voice, vol * (own ? 1.25f : 1), vary, pitch); }
        public static void Any(string stem, int n, float vol = 1) => Play(stem + Random.Range(1, n + 1), vol, .1f);
        public void Refresh() { }
        void Update()
        {
            mix = Mathf.MoveTowards(mix, 1, Time.unscaledDeltaTime / 1.4f); float m = Settings.Volume(Settings.Music); a.volume = Mathf.Min(1, m * songA * Mathf.Sqrt(mix)); b.volume = Mathf.Min(1, m * songB * Mathf.Sqrt(1 - mix)); if (mix >= 1 && b.isPlaying) b.Stop();
            amb.volume = Mathf.MoveTowards(amb.volume, Settings.Volume(Settings.Ambience) * (Game.I && Game.I.Fighting ? .2f : .7f) * Soundscape.Under * (scenery == "waves" ? Waves : 1), Time.unscaledDeltaTime * .5f);
            if (scenery == "waves" && Time.unscaledTime > gullAt) { if (gullAt > 0 && Clip("Sfx/gull1")) fx.PlayOneShot(Clip(Random.value < .5f ? "Sfx/gull1" : "Sfx/gull4"), .35f * Settings.Volume(Settings.Ambience)); gullAt = Time.unscaledTime + Random.Range(9f, 26f); }
        }
    }
}
