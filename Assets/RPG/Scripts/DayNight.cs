using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Moves the sun, sky colours and lamps through the day. One game day lasts 24 minutes.
    public class DayNight : MonoBehaviour
    {
        public static DayNight I; public Light sun; public Transform lamps; public static float? Force;   // cutscenes can hold a fixed hour
        Color sunC, sky, mid, low, fog; float power, pitch, yaw, hard; Material box; Color boxC; float boxE; Light[] lit; float[] glow; ParticleSystem[] night; static readonly int Dir = Shader.PropertyToID("_SunDir"), Beam = Shader.PropertyToID("_SunBeam");
        struct Key { public float h, sun, pitch, lamp, amb; public Color tint, air; public Key(float h, float sun, float pitch, float lamp, float amb, Color tint, Color air) { this.h = h; this.sun = sun; this.pitch = pitch; this.lamp = lamp; this.amb = amb; this.tint = tint; this.air = air; } }
        static readonly Color Day = Color.white, Moon = new Color(.42f, .55f, .95f), NightAir = new Color(.3f, .41f, .73f), Gold = new Color(1, .77f, .56f), GoldAir = new Color(.84f, .8f, .96f), Late = new Color(1, .86f, .68f), LateAir = new Color(.94f, .9f, .94f);
        static readonly Key[] keys =
        {
            new Key(0, 1.15f, 46, 2.3f, 1f, Moon, NightAir), new Key(5, 1.15f, 40, 2.3f, 1f, Moon, NightAir), new Key(6.5f, .85f, 20, 1.3f, .95f, Gold, GoldAir), new Key(8.5f, 1, 32, .5f, 1, Day, Day),
            new Key(12, 1.06f, 46, .4f, 1.05f, Day, Day), new Key(15.5f, 1.04f, 34, .6f, .96f, Late, LateAir), new Key(18.5f, .95f, 19, 1.6f, .92f, Gold, GoldAir), new Key(20.5f, 1.15f, 34, 2.3f, 1f, Moon, NightAir), new Key(24, 1.15f, 46, 2.3f, 1f, Moon, NightAir)
        };
        public static float Hour => Force ?? (Settings.Time.Value == 0 ? 13 : Game.I ? Game.I.State.hour : 13);
        public static bool IsNight => Hour < 6 || Hour > 19.8f;
        public static string Clock { get { float h = Hour; return h < 5.5f ? "Night" : h < 8 ? "Dawn" : h < 11.5f ? "Morning" : h < 14 ? "Midday" : h < 17.5f ? "Afternoon" : h < 20 ? "Dusk" : "Night"; } }
        /// How much more light the night gets in a land with dark ground and leaves overhead, so that the way can still be seen.
        static float Deep => Attraction.Region == "Tanglewood" ? .45f : Attraction.Region == "Whisperwood" || Attraction.Region == "Hollin" ? .18f : 0;
        void Awake()
        {
            I = this; sunC = sun.color; power = sun.intensity; yaw = sun.transform.eulerAngles.y; hard = sun.shadowStrength; sky = RenderSettings.ambientSkyColor; mid = RenderSettings.ambientEquatorColor; low = RenderSettings.ambientGroundColor; fog = RenderSettings.fogColor;
            if (RenderSettings.skybox) { box = RenderSettings.skybox = new Material(RenderSettings.skybox); boxC = box.HasProperty("_Tint") ? box.GetColor("_Tint") : Color.gray; boxE = box.HasProperty("_Exposure") ? box.GetFloat("_Exposure") : 1; }
            lit = lamps ? lamps.GetComponentsInChildren<Light>() : new Light[0]; glow = lit.Select(l => l.intensity).ToArray(); night = GetComponentsInChildren<ParticleSystem>(true).Where(p => p.name.StartsWith("Night")).ToArray();
        }
        void Start() { if (sun) Shafts.Make(transform, 90); }
        void Update()
        {
            if (Game.I && !Game.I.Busy) { if (Settings.Time.Value == 1) Game.I.State.Pass(Time.deltaTime / 60); else Game.I.State.age += Time.deltaTime / 60; } Show(Hour);
        }
        public void Show(float h)
        {
            int i = 1; while (i < keys.Length - 1 && keys[i].h < h) i++; var a = keys[i - 1]; var b = keys[i]; float t = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a.h, b.h, h)); float amb = Mathf.Lerp(a.amb, b.amb, t); var air = Color.Lerp(a.air, b.air, t);
            sun.intensity = power * Mathf.Lerp(a.sun, b.sun, t); float moon = Mathf.InverseLerp(.8f, .3f, air.r); float slant = Mathf.InverseLerp(36, 20, Mathf.Lerp(a.pitch, b.pitch, t)); /* a low sun does not get in under the trees either */ amb *= 1 + Mathf.Max(moon, slant * .9f) * Deep; sun.color = Color.Lerp(sunC, Color.white, moon * .85f) * Color.Lerp(a.tint, b.tint, t); sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(a.pitch, b.pitch, t), yaw + (h - 12) * 2.2f, 0); sun.transform.position = new Vector3(Time.time * .5f, 0, Time.time * .3f);   // cloud and leaf shadows drift with the wind
            // under rain the sun is a grey light from everywhere, with hardly a shadow
            float wet = Shower.Wet * (Shower.Snow ? .6f : 1), lit01 = 1 - moon; sun.shadowStrength = hard * (1 - .6f * wet); if (wet > 0) { sun.intensity *= 1 - wet * (.2f + .14f * lit01); float top = sun.color.maxColorComponent; sun.color = Color.Lerp(sun.color, new Color(.9f, .95f, 1) * top, wet * .75f); air = Color.Lerp(air, air * Color.Lerp(new Color(.9f, .95f, 1), new Color(1.16f, 1.05f, .88f), lit01), wet); amb *= 1 + .3f * wet * lit01; }
            float low01 = Mathf.InverseLerp(50, 18, sun.transform.eulerAngles.x); Shader.SetGlobalVector(Dir, sun.transform.forward); Shader.SetGlobalColor(Beam, (Vector4)sun.color.linear * (sun.intensity * (1 - .9f * wet) * (air.b > air.r * 1.5f ? .02f : .035f + .085f * low01)));
            Color A(Color c) => c * air * amb + c * (.12f * amb); RenderSettings.ambientSkyColor = A(sky); RenderSettings.ambientEquatorColor = A(mid); RenderSettings.ambientGroundColor = A(low); RenderSettings.fogColor = fog * air * Mathf.Lerp(.55f, 1, amb);
            if (box) { if (box.HasProperty("_Tint")) box.SetColor("_Tint", boxC * Color.Lerp(Color.white, air, .8f)); if (box.HasProperty("_Exposure")) box.SetFloat("_Exposure", boxE * Mathf.Lerp(.05f, 1, 1 - Mathf.InverseLerp(.95f, .4f, air.r))); }
            float lamp = Mathf.Lerp(a.lamp, b.lamp, t); for (int k = 0; k < lit.Length; k++) if (lit[k]) lit[k].intensity = glow[k] * lamp * (1 + .06f * Mathf.Sin(Time.time * 7 + k * 1.7f));
            Shader.SetGlobalFloat("_Night", Mathf.InverseLerp(.7f, 2, lamp)); bool dark = h < 5.6f || h > 19.6f; foreach (var p in night) { var e = p.emission; if (e.enabled != dark) e.enabled = dark; }
        }
    }
}
