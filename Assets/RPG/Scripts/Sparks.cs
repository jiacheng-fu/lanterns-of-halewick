using UnityEngine;

namespace RPG
{
    /// One shared particle system for hits, magic, healing and fireworks.
    public class Sparks : MonoBehaviour
    {
        static ParticleSystem ps; static Material soft; public static Material Soft => soft ? soft : soft = new Material(Shader.Find("Sprites/Default")) { mainTexture = Resources.Load<Texture2D>("UI/glow") };
        static ParticleSystem Get()
        {
            if (ps) return ps; var g = new GameObject("Sparks"); DontDestroyOnLoad(g); ps = g.AddComponent<ParticleSystem>(); var m = ps.main; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 3000; m.playOnAwake = false; m.gravityModifier = .8f; var e = ps.emission; e.enabled = false; var s = ps.shape; s.enabled = false;
            var c = ps.colorOverLifetime; c.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.9f, .5f), new GradientAlphaKey(0, 1) }); c.color = gr;
            var z = ps.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, .3f)); var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = Soft; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return ps;
        }
        public static void Emit(Vector3 p, Color c, int n, float speed, float size, float life = .5f)
        { var s = Get(); for (int i = 0; i < n; i++) s.Emit(new ParticleSystem.EmitParams { position = p, velocity = Random.onUnitSphere * speed * Random.Range(.4f, 1) + Vector3.up * speed * .3f, startColor = c * 1.4f, startSize = size * Random.Range(.7f, 1.6f), startLifetime = life * Random.Range(.6f, 1.2f) }, 1); }
    }
}
