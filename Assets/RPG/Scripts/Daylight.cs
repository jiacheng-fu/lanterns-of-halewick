using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Light that falls into rooms follows the clock outside: gold by day, red at dusk, faint and blue at night.
    public class Daylight : MonoBehaviour
    {
        static readonly int Tint = Shader.PropertyToID("_RayTint"); Light[] lights; float[] power; Color[] own; float next;
        static readonly (float h, Color c)[] keys = { (0, new Color(.1f, .16f, .4f)), (5, new Color(.1f, .16f, .4f)), (6.5f, new Color(.95f, .55f, .36f)), (9, new Color(1, .84f, .56f)), (13, new Color(1.05f, .93f, .7f)), (16.5f, new Color(1.1f, .78f, .42f)), (18.7f, new Color(.95f, .42f, .2f)), (20.3f, new Color(.1f, .16f, .4f)), (24, new Color(.1f, .16f, .4f)) };
        public static Color At(float h) { int i = 1; while (i < keys.Length - 1 && keys[i].h < h) i++; return Color.Lerp(keys[i - 1].c, keys[i].c, Mathf.InverseLerp(keys[i - 1].h, keys[i].h, h)); }
        void Awake() { lights = GetComponentsInChildren<Light>().Where(l => l.name == "Daylight").ToArray(); power = lights.Select(l => l.intensity).ToArray(); own = lights.Select(l => l.color).ToArray(); Show(DayNight.Hour); }
        public static Color Show(float h) { var c = At(h); Shader.SetGlobalVector(Tint, new Vector4(c.r, c.g, c.b, 1)); return c; }
        void Update() { if ((next -= Time.unscaledDeltaTime) > 0) return; next = .5f; var c = Show(DayNight.Hour); float m = c.maxColorComponent; for (int i = 0; i < lights.Length; i++) { lights[i].intensity = power[i] * m; lights[i].color = own[i] * (c / m); } }
    }
}
