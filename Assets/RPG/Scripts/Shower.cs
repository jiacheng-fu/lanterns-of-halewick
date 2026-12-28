using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Rain that comes and goes over the green lands, and thicker snow over Cinderhearth. One front passes over all of them, so it rains in neighbouring lands at the same time.
    /// Drops and splashes go where the player goes. Everything else asks Wet: the sun, the birds, the people in the streets and the fish.
    public class Shower : MonoBehaviour
    {
        /// How often a front brings rain to each land. The desert and the red city stay dry.
        static readonly Dictionary<string, float> lands = new Dictionary<string, float> { { "game", .2f }, { "Greenhollow", .22f }, { "Whisperwood", .22f }, { "Saltcove", .24f }, { "LongStrand", .24f }, { "Tanglewood", .26f }, { "Hollin", .3f }, { "Frostpeak", .32f }, { "Fenmere", .34f } };
        const float Front = 4, Dry = 14;   // hours of the game: how long a front is over the country, and how long a new game stays dry
        /// For tests and pictures: how hard it rains, whatever the sky has planned.
        public static float? Force;
        /// How hard it rains here, 0 to 1. Nothing under a roof.
        public static float Wet { get; private set; }
        /// The same, heard from indoors too.
        public static float Heard { get; private set; }
        /// How wet the ground is: it takes a while to dry when the rain is over.
        static float damp; static readonly int Damp = Shader.PropertyToID("_Damp"); public static float Soaked => damp;
        public static bool Snow => land == "Frostpeak"; static string land = "";
        static float Roll(uint n) { unchecked { n *= 2654435761; n ^= n >> 15; n *= 2246822519; n ^= n >> 13; } return (n & 0xFFFF) / 65535f; }
        public static float Plan(string where, float age)
        {
            if (age < Dry || !lands.TryGetValue(where, out float often)) return 0; int n = Mathf.FloorToInt(age / Front); float roll = Roll((uint)n + 11), k = age / Front - n; if (roll > often) return 0;
            return Mathf.SmoothStep(0, 1, Mathf.Min(Mathf.InverseLerp(.04f, .16f, k), Mathf.InverseLerp(.94f, .76f, k))) * (.55f + .45f * Roll((uint)n + 977));
        }
        public static void Enter(Zone z)
        {
            Wet = Heard = damp = 0; Shader.SetGlobalFloat(Damp, 0); if (!z) return; if (z.outdoors) land = Attraction.Region; if (!lands.ContainsKey(land)) return; var s = new GameObject("Shower").AddComponent<Shower>(); s.open = z.outdoors; s.Set(s.Target); if (s.open && !Snow && Wet > .1f) { damp = Mathf.Min(1, Wet * 1.4f); Shader.SetGlobalFloat(Damp, damp); }
        }
        bool open; ParticleSystem rain, splash; Material mat; float tint, owed; Color shade = Color.white;
        float Target => Force ?? (Game.I && Game.I.State != null && !DayNight.Force.HasValue ? Plan(land, Game.I.State.age) : 0);
        void Set(float v) { Heard = v; Wet = open ? v : 0; }
        void OnDestroy() { if (mat) Destroy(mat); if (Heard > 0) Wet = Heard = 0; }
        ParticleSystem Make(string name, int max)
        {
            var g = new GameObject(name); g.transform.SetParent(transform, false); var p = g.AddComponent<ParticleSystem>(); p.Stop(); var m = p.main; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = max; m.startSpeed = 0; m.loop = true; m.playOnAwake = false; var q = g.GetComponent<ParticleSystemRenderer>(); q.sharedMaterial = mat; q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; q.receiveShadows = false; return p;
        }
        void Build()
        {
            var tex = Resources.Load<Texture2D>("Fx/rain"); if (!tex) { enabled = false; return; } mat = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex };
            rain = Make("Rain", 700); var m = rain.main; m.startLifetime = new ParticleSystem.MinMaxCurve(.55f, .8f); m.startSize = new ParticleSystem.MinMaxCurve(.017f, .028f); m.startColor = new ParticleSystem.MinMaxGradient(new Color(.78f, .86f, .95f, .22f), new Color(.9f, .95f, 1, .42f)); var s = rain.shape; s.shapeType = ParticleSystemShapeType.Box; s.scale = new Vector3(30, 4, 24);
            var v = rain.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = new ParticleSystem.MinMaxCurve(2.2f, 3f); v.y = new ParticleSystem.MinMaxCurve(-19, -15); v.z = new ParticleSystem.MinMaxCurve(0, 0); var t = rain.textureSheetAnimation; t.enabled = true; t.numTilesX = 4; t.numTilesY = 1; t.frameOverTime = new ParticleSystem.MinMaxCurve(0); t.startFrame = new ParticleSystem.MinMaxCurve(.01f);
            var q = rain.GetComponent<ParticleSystemRenderer>(); q.renderMode = ParticleSystemRenderMode.Stretch; q.velocityScale = .03f; q.lengthScale = 1; var e = rain.emission; e.rateOverTime = 0;
            splash = Make("Splashes", 90); e = splash.emission; e.enabled = false; t = splash.textureSheetAnimation; t.enabled = true; t.numTilesX = 4; t.numTilesY = 1; t.frameOverTime = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, .26f, 1, .99f)); rain.Play(); splash.Play();
        }
        void LateUpdate()
        {
            float dt = Time.deltaTime; Set(Mathf.MoveTowards(Heard, Target, dt / 5)); if (!open || Snow) return; float to = Mathf.Min(1, Wet * 1.4f); if (damp != to) { damp = Mathf.MoveTowards(damp, to, dt / (to > damp ? 14 : 75)); Shader.SetGlobalFloat(Damp, damp); } if (Wet <= 0) { if (rain && rain.particleCount == 0 && rain.isPlaying) { rain.Stop(); splash.Stop(); } return; }
            if (!rain) { Build(); if (!rain) return; } if (!rain.isPlaying) { rain.Play(); splash.Play(); }
            var p = PlayerController.I; if (!p) return; var at = p.transform.position; rain.transform.position = at + new Vector3(-1.4f, 9, 0); float full = Settings.Quality.Value == 0 ? .55f : 1; var e = rain.emission; e.rateOverTime = 960 * Wet * full;
            if ((tint -= dt) < 0) { tint = .5f; shade = Color.Lerp(Color.white, new Color(.5f, .6f, .85f), DayNight.IsNight ? 1 : 0); mat.color = shade; }
            owed = Mathf.Min(owed + 150 * Wet * full * dt, 6); for (; owed >= 1; owed--)
            {
                var o = at + new Vector3(Random.Range(-13f, 13f), 14, Random.Range(-15f, 7f)); if (!Physics.Raycast(o, Vector3.down, out var h, 26, ~(1 << 2), QueryTriggerInteraction.Ignore) || h.normal.y < .55f) continue;
                splash.Emit(new ParticleSystem.EmitParams { position = h.point + Vector3.up * .07f, startSize = Random.Range(.16f, .27f), startLifetime = Random.Range(.2f, .3f), startColor = new Color(.9f, .96f, 1, .5f), velocity = Vector3.zero }, 1);
            }
        }
    }
}
