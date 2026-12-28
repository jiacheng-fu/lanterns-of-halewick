using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// What a land sounds like behind the music: a bed for the day and another for the night, animals calling now and then, and fires and fountains you hear when you stand by them.
    /// Made for every scene by Game. The older ambience (waves, swamp, forest) goes on under it. See Tools/make_sounds.py.
    public class Soundscape : MonoBehaviour
    {
        /// A call that may be heard between two hours of the day, how loud, and how often against the others.
        class Call { public string clip; public int n; public float from, to, vol, often; public Call(string clip, int n, float from, float to, float vol, float often = 1) { this.clip = clip; this.n = n; this.from = from; this.to = to; this.vol = vol; this.often = often; } public bool Now(float h) => from < to ? h >= from && h < to : h >= from || h < to; }
        class Air { public string day, night; public float dayVol, nightVol, underDay, underNight; public Call[] calls; public Air(string day, float dayVol, string night, float nightVol, float underDay, float underNight, params Call[] calls) { this.day = day; this.night = night; this.dayVol = dayVol; this.nightVol = nightVol; this.underDay = underDay; this.underNight = underNight; this.calls = calls; } }
        static Call Owl => new Call("c_owl", 3, 20.5f, 5, .3f, 1.4f); static Call Cock => new Call("c_rooster", 2, 5.3f, 8.5f, .24f, 2); static Call Dog => new Call("c_dog", 2, 18, 24, .16f, .7f); static Call Sheep => new Call("c_sheep", 2, 6.5f, 20, .22f); static Call Crow => new Call("c_crow", 0, 7, 19, .16f, .6f); static Call Blackbird => new Call("c_blackbird", 0, 5, 20.5f, .24f, 1.3f); static Call Robin => new Call("c_robin", 0, 5, 20, .18f);
        static readonly Dictionary<string, Air> lands = new Dictionary<string, Air>
        {
            { "game", new Air(null, 0, "port_night", .8f, .6f, .38f, Cock, Dog, Robin, new Call("c_owl", 2, 22, 4, .16f, .5f)) },
            { "Saltcove", new Air(null, 0, "coast_night", .9f, .6f, .38f, Dog, new Call("c_nightjar", 0, 21, 4, .12f, .5f)) },
            { "LongStrand", new Air("moor", .6f, "coast_night", 1, .6f, .4f, new Call("c_crow", 0, 7, 19, .12f, .5f), new Call("c_nightjar", 0, 21, 4, .12f, .5f)) },
            { "Hollin", new Air("moor", .9f, "moor", .7f, .4f, .4f, Sheep, new Call("c_raven", 0, 6, 21, .2f), new Call("c_nightjar", 0, 21, 5, .16f), Owl) },
            { "Whisperwood", new Air("wood", 1, "wood_night", 1, 1, .5f, Blackbird, Robin, Crow, new Call("c_woodpecker", 0, 6, 19, .22f), new Call("c_cuckoo", 0, 5.5f, 12, .2f), Owl) },
            { "Tanglewood", new Air("wood", .9f, "wood_night", 1, 1, .5f, Blackbird, Crow, new Call("c_woodpecker", 0, 6, 19, .22f), new Call("c_cuckoo", 0, 5.5f, 12, .2f), Owl) },
            { "Greenhollow", new Air("farm", 1, "farm_night", 1, .8f, .4f, Cock, Sheep, Dog, Blackbird, Crow, new Call("c_cuckoo", 0, 5.5f, 11, .16f, .7f), Owl) },
            { "Frostpeak", new Air("snow", 1, "snow_night", .9f, 1, 1, new Call("c_raven", 0, 7, 19, .22f), new Call("c_wolf", 2, 19.5f, 5.5f, .2f, 1)) },
            { "Suncleft", new Air("desert", 1, "desert_night", 1, 1, 1, new Call("c_hawk", 0, 7, 19, .2f)) },
            { "RedStair", new Air("stair", 1, "desert_night", 1, 1, 1, new Call("c_hawk", 0, 7, 19, .22f), new Call("c_wolf", 2, 21, 4, .1f, .6f)) },
            { "Fenmere", new Air("moor", .5f, "fen_night", 1, 1.4f, .6f, new Call("c_frog", 2, 18.5f, 6.5f, .22f, 1.5f), new Call("c_crow", 0, 7, 19, .14f), new Call("c_nightjar", 0, 21, 4, .14f)) }
        };
        /// How much of the older ambience is left under the bed. Sound asks for it.
        public static float Under { get; private set; } = 1; public static Soundscape I { get; private set; } public static bool Quiet;
        Air air; AudioSource day, night, fire, water, rain, calls; readonly List<Vector3> fires = new List<Vector3>(), waters = new List<Vector3>(); float callAt, look, nearFire, nearWater, dark; public string Heard { get; private set; } = "";
        public static void Enter(Zone z) { Footfall.Forget(); Under = 1; if (z) new GameObject("Soundscape").AddComponent<Soundscape>(); }
        void OnDestroy() { if (I == this) { I = null; Under = 1; } }
        AudioSource Loop(string bed) { if (bed == null) return null; var c = Resources.Load<AudioClip>("Audio/Music/bed_" + bed); if (!c) { Debug.LogWarning("Missing bed " + bed); return null; } var s = gameObject.AddComponent<AudioSource>(); s.clip = c; s.loop = true; s.playOnAwake = false; s.volume = 0; s.spatialBlend = 0; s.priority = 60; return s; }
        void Start()
        {
            I = this; dark = DayNight.IsNight ? 1 : 0; lands.TryGetValue(Attraction.Region, out air); if (air != null) { day = Loop(air.day); night = Loop(air.night); Under = Mathf.Lerp(air.underDay, air.underNight, dark); }
            foreach (var r in FindObjectsOfType<Renderer>()) { var n = r.name; if (r is ParticleSystemRenderer) { if (n == "Fire" || n == "Fire sparks" || n == "Fire core") Add(fires, r.transform.position); } else if (n == "Fountain" || n == "Fountain water" || n == "Keep fountain" || n == "Keep spring") Add(waters, r.bounds.center); }
            foreach (var c in FindObjectsOfType<Campfire>()) Add(fires, c.transform.position); if (fires.Count > 0) fire = Loop("fire"); if (waters.Count > 0) water = Loop("fountain"); calls = gameObject.AddComponent<AudioSource>(); calls.playOnAwake = false; calls.spatialBlend = 0; callAt = Time.time + Random.Range(4f, 9f);
        }
        static void Add(List<Vector3> to, Vector3 p) { foreach (var q in to) if ((q - p).sqrMagnitude < 4) return; to.Add(p); }
        static float Near(List<Vector3> of, Vector3 me, float reach) { float best = reach * reach; for (int i = 0; i < of.Count; i++) best = Mathf.Min(best, (of[i] - me).sqrMagnitude); float k = 1 - Mathf.Sqrt(best) / reach; return k * k; }
        readonly HashSet<AudioSource> on = new HashSet<AudioSource>();
        void Set(AudioSource s, float v, float fade) { if (!s) return; s.volume = Mathf.MoveTowards(s.volume, v, fade); if (s.volume > .002f) { if (on.Add(s)) s.Play(); } else if (v <= 0 && on.Remove(s)) s.Pause(); }   // what cannot be heard is not decoded
        void Update()
        {
            var p = PlayerController.I; float dt = Time.unscaledDeltaTime, v = Settings.Volume(Settings.Ambience) * (Quiet ? 0 : 1), calm = Sound.Fighting || Game.I && Game.I.Fighting ? .3f : 1; dark = Mathf.MoveTowards(dark, DayNight.IsNight ? 1 : 0, dt / 6);
            if ((look -= dt) < 0) { look = .25f; if (p) { nearFire = Near(fires, p.transform.position, 9); nearWater = Near(waters, p.transform.position, 13); } }
            if (Shower.Heard > 0 && !Shower.Snow && !rain) rain = Loop("rain"); Set(rain, Shower.Snow ? 0 : Shower.Heard * v * (Shower.Wet > 0 ? .85f : .3f) * (calm < 1 ? .6f : 1), dt * .4f); Set(fire, nearFire * v * .9f, dt * .8f); Set(water, nearWater * v * .9f, dt * .8f); if (air == null) return;
            Under = Mathf.Lerp(air.underDay, air.underNight, dark); Set(day, air.dayVol * Mathf.Sqrt(1 - dark) * v * calm, dt * .4f); Set(night, air.nightVol * Mathf.Sqrt(dark) * v * calm, dt * .4f);
            if (Time.time < callAt) return; callAt = Time.time + Random.Range(9f, 24f); if (calm < 1 || v <= 0 || calls.isPlaying || Shower.Wet > .4f) return; float h = DayNight.Hour, all = 0; foreach (var c in air.calls) if (c.Now(h)) all += c.often; if (all <= 0) return;
            float pick = Random.value * all; foreach (var c in air.calls) if (c.Now(h) && (pick -= c.often) <= 0) { Heard = c.n > 0 ? c.clip + Random.Range(1, c.n + 1) : c.clip; var clip = Resources.Load<AudioClip>("Audio/Sfx/" + Heard); if (clip) { calls.panStereo = Random.Range(-.8f, .8f); calls.pitch = Random.Range(.94f, 1.05f); calls.PlayOneShot(clip, c.vol * Random.Range(.6f, 1.1f) * v); } return; }
        }
        /// For the tests: every sound the lands ask for, and every hour with nothing to hear.
        public static IEnumerable<string> Wanted() => lands.Values.SelectMany(a => new[] { a.day, a.night }.Where(b => b != null).Select(b => "Music/bed_" + b).Concat(a.calls.SelectMany(c => c.n > 0 ? Enumerable.Range(1, c.n).Select(i => "Sfx/" + c.clip + i) : new[] { "Sfx/" + c.clip }))).Concat(new[] { "Music/bed_fire", "Music/bed_fountain", "Music/bed_rain" }).Distinct();
        public static bool Known(string land) => lands.ContainsKey(land);
        public string State => $"{Attraction.Region} day {(day ? day.volume : 0):0.00} night {(night ? night.volume : 0):0.00} fire {fires.Count} {(fire ? fire.volume : 0):0.00} water {waters.Count} {(water ? water.volume : 0):0.00} last call {Heard}";
    }
}
