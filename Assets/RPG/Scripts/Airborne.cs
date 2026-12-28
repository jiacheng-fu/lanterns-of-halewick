using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// What drifts in the air of each land: falling leaves, petals, seeds, blown sand and snow. One small particle system that goes where the player goes, no lights and no collisions.
    public class Airborne : MonoBehaviour
    {
        /// cell is the picture in Resources/Fx/air (leaf, petal, seed, grain), rate is how many each second, wind is metres a second.
        class Drift { public int cell; public float rate, size, fall, wind, life, turn; public Color a, b; public Drift(int cell, float rate, float size, float fall, float wind, float life, float turn, Color a, Color b) { this.cell = cell; this.rate = rate; this.size = size; this.fall = fall; this.wind = wind; this.life = life; this.turn = turn; this.a = a; this.b = b; } }
        static Color C(float r, float g, float b, float a = 1) => new Color(r, g, b, a);
        static readonly Dictionary<string, Drift> lands = new Dictionary<string, Drift>
        {
            { "game", new Drift(1, 1.6f, .15f, .55f, .8f, 8, 90, C(1, .82f, .86f), C(1, .95f, .9f)) }, { "Whisperwood", new Drift(0, 3.2f, .2f, .75f, .6f, 8, 120, C(.62f, .72f, .3f), C(.93f, .72f, .3f)) }, { "Tanglewood", new Drift(0, 3.2f, .2f, .75f, .5f, 8, 120, C(.5f, .66f, .32f), C(.86f, .62f, .3f)) }, { "Greenhollow", new Drift(2, 3.4f, .15f, .12f, .9f, 9, 40, C(1, 1, .94f, .9f), C(1, .96f, .8f, .9f)) },
            { "Saltcove", new Drift(2, 1.4f, .12f, .1f, 1.3f, 7, 40, C(1, 1, 1, .8f), C(.94f, .97f, 1, .8f)) }, { "LongStrand", new Drift(3, 9, .06f, .1f, 3.4f, 4, 0, C(.96f, .88f, .7f, .75f), C(.86f, .76f, .56f, .75f)) }, { "Hollin", new Drift(2, 2.6f, .13f, .15f, 1.6f, 7, 60, C(.86f, .76f, .92f, .85f), C(1, .97f, .9f, .85f)) },
            { "Suncleft", new Drift(3, 16, .065f, .12f, 4.2f, 3.6f, 0, C(1, .84f, .56f, .75f), C(.9f, .64f, .4f, .75f)) }, { "RedStair", new Drift(3, 13, .065f, .1f, 4, 3.8f, 0, C(1, .74f, .5f, .75f), C(.86f, .5f, .34f, .75f)) }, { "Frostpeak", new Drift(3, 14, .06f, .35f, 3.2f, 4, 0, C(1, 1, 1, .8f), C(.82f, .9f, 1, .8f)) }, { "Fenmere", new Drift(2, 2.4f, .12f, .06f, .45f, 10, 30, C(.94f, .97f, .84f, .8f), C(.82f, .9f, .72f, .8f)) }
        };
        ParticleSystem ps; Material mat; Drift d; float look; static readonly Color Dusk = new Color(1, .86f, .74f), Moon = new Color(.4f, .5f, .8f);
        public static void Enter(Zone z) { if (z && z.outdoors && lands.TryGetValue(Attraction.Region, out var d)) new GameObject("Airborne").AddComponent<Airborne>().d = d; }
        void Start()
        {
            var tex = Resources.Load<Texture2D>("Fx/air"); if (!tex) { Destroy(gameObject); return; } mat = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex }; ps = gameObject.AddComponent<ParticleSystem>(); ps.Stop(); var m = ps.main; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 220; m.startSpeed = 0; m.startLifetime = new ParticleSystem.MinMaxCurve(d.life * .7f, d.life * 1.2f); m.startSize = new ParticleSystem.MinMaxCurve(d.size, d.size * 1.7f); m.startColor = new ParticleSystem.MinMaxGradient(d.a, d.b); m.startRotation = new ParticleSystem.MinMaxCurve(0, d.turn > 0 ? Mathf.PI * 2 : 0); m.prewarm = false; m.loop = true;
            var e = ps.emission; e.rateOverTime = d.rate * 2.6f; var s = ps.shape; s.shapeType = ParticleSystemShapeType.Box; s.scale = new Vector3(30, 7, 24); var v = ps.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = new ParticleSystem.MinMaxCurve(d.wind * .5f, d.wind); v.y = new ParticleSystem.MinMaxCurve(-d.fall, -d.fall * .5f); v.z = new ParticleSystem.MinMaxCurve(-.25f, .25f);
            if (d.cell != 3) { var n = ps.noise; n.enabled = true; n.strength = .5f; n.frequency = .35f; n.quality = ParticleSystemNoiseQuality.Low; } if (d.turn > 0) { var r = ps.rotationOverLifetime; r.enabled = true; r.z = new ParticleSystem.MinMaxCurve(-d.turn * Mathf.Deg2Rad, d.turn * Mathf.Deg2Rad); }
            var t = ps.textureSheetAnimation; t.enabled = true; t.numTilesX = 4; t.numTilesY = 1; t.frameOverTime = new ParticleSystem.MinMaxCurve(0); t.startFrame = new ParticleSystem.MinMaxCurve(d.cell / 4f + .01f);
            var c = ps.colorOverLifetime; c.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .15f), new GradientAlphaKey(1, .8f), new GradientAlphaKey(0, 1) }); c.color = g;
            var q = GetComponent<ParticleSystemRenderer>(); q.sharedMaterial = mat; q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; q.receiveShadows = false; if (d.cell == 3) { q.renderMode = ParticleSystemRenderMode.Stretch; q.velocityScale = .05f; q.lengthScale = 1.6f; } Follow(); Tint(); ps.Play(); ps.Simulate(d.life * .8f, true, false); ps.Play();
        }
        void OnDestroy() { if (mat) Destroy(mat); }
        void Follow() { var p = PlayerController.I; if (p) transform.position = p.transform.position + new Vector3(-d.wind * d.life * .3f, 3.4f, 1.5f); }
        void Tint() { float h = DayNight.Hour, n = h < 12 ? Mathf.InverseLerp(6.5f, 5, h) : Mathf.InverseLerp(19, 20.5f, h), low = Mathf.Max(Mathf.InverseLerp(9, 6.5f, h), Mathf.InverseLerp(16, 18.5f, h)); mat.color = Color.Lerp(Color.Lerp(Color.white, Dusk, h < 12 ? low : Mathf.InverseLerp(16, 18.5f, h)), Moon, n); }
        void LateUpdate() { if (!ps) return; Follow(); if ((look -= Time.deltaTime) < 0) { look = .5f; Tint(); } }
    }
}
