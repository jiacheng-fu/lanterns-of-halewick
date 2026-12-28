using UnityEngine;

namespace RPG
{
    /// The way over the water between the harbour and Hollin Point, for the rowing boat. In the harbour it is a stretch of open water between two lanterns, used from the boat;
    /// at the Point it is the boat itself, tied up at the landing for as long as you have come in it.
    public class Passage : Door
    {
        public const string North = "Row up the inlet to Hollin Point", Home = "Row home to Port Halewick", Away = "boat_north"; static readonly Vector3 Out = Vector3.back;
        public bool afloat; public float half = 8; public Transform hull; ParticleSystem fog; readonly SpriteRenderer[] marks = new SpriteRenderer[3];
        bool Shut => Game.I != null && Game.I.State != null && !string.IsNullOrEmpty(needs) && !Game.I.State.Done(needs);
        /// Whether a way on the map can be taken: nobody can row home in a boat that is somewhere else.
        public static bool Here(Atlas.Spot w, GameState s) => w.label != Home || s.Flag(Away);
        public static bool Water(Atlas.Spot w) => w.label == North || w.label == Home;
        public override Vector3 Position
        {
            get
            {
                var p = PlayerController.I ? PlayerController.I.transform.position : transform.position; var at = transform.position; if (!afloat) return Vector3.MoveTowards(new Vector3(at.x, p.y, at.z), p, 3.2f);
                return new Vector3(Mathf.Clamp(p.x, at.x - half, at.x + half), p.y, p.z < at.z ? p.z : at.z);   // anywhere between the lanterns, or beyond them
            }
        }
        public override string Prompt => label; public override bool Usable => base.Usable && (afloat ? Boat.Current : Game.I.State.Flag(Away));
        public override void Interact()
        {
            if (afloat && Shut) { Sound.Play("cancel"); Game.I.Run(UI.Say(null, null, new[] { locked })); return; }
            if (afloat) Game.I.State.SetFlag(Away); else Game.I.State.flags.Remove(Away); Sound.Any("wood", 1, .8f); Game.I.Travel(scene, spawn);
        }
        void Start()
        {
            if (!afloat) return;
            for (int i = 0; i < marks.Length; i++) { var g = new GameObject("Way out"); g.transform.SetParent(transform, false); g.transform.SetPositionAndRotation(transform.position - Out * (6 - i * 2.4f) + Vector3.up * .16f, Quaternion.LookRotation(Vector3.down, Out)); g.transform.localScale = new Vector3(3, 3.6f, 1); marks[i] = g.AddComponent<SpriteRenderer>(); marks[i].sprite = MapView.Chevron; }
            fog = new GameObject("Black fog").AddComponent<ParticleSystem>(); fog.transform.SetParent(transform, false); fog.transform.localPosition = Out * 9 + Vector3.up * 1.5f; fog.Stop(); var m = fog.main; m.startLifetime = 9; m.startSpeed = 0; m.startSize = new ParticleSystem.MinMaxCurve(7, 13); m.startColor = new Color(.07f, .05f, .1f, .5f); m.startRotation = new ParticleSystem.MinMaxCurve(0, 6.28f); m.maxParticles = 120; m.prewarm = true; m.simulationSpace = ParticleSystemSimulationSpace.World; var e = fog.emission; e.rateOverTime = 11; var s = fog.shape; s.shapeType = ParticleSystemShapeType.Box; s.scale = new Vector3(half * 2 + 26, 4, 9);
            var v = fog.velocityOverLifetime; v.enabled = true; v.x = new ParticleSystem.MinMaxCurve(-.35f, .35f); v.y = new ParticleSystem.MinMaxCurve(0, .1f); v.z = new ParticleSystem.MinMaxCurve(-.1f, .1f); var c = fog.colorOverLifetime; c.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .3f), new GradientAlphaKey(1, .7f), new GradientAlphaKey(0, 1) }); c.color = gr; var r = fog.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = Sparks.Soft; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        void Update()
        {
            if (hull) { bool on = Game.I != null && Game.I.State.Flag(Away); if (hull.gameObject.activeSelf != on) hull.gameObject.SetActive(on); } if (!afloat || !fog || Game.I == null) return;
            if (Shut != fog.isPlaying) { if (Shut) fog.Play(); else fog.Stop(); }
            var p = PlayerController.I; float near = p && Boat.Current ? Mathf.Clamp01((34 - Combat.Flat(p.transform.position - Position).magnitude) / 10) : 0; var c = Shut ? new Color(1, .4f, .3f) : new Color(.8f, 1, .75f); for (int i = 0; i < marks.Length; i++) { c.a = near * (.3f + .5f * Mathf.Clamp01(Mathf.Sin(Time.time * 4 - i * 1.1f))); marks[i].color = c; }
        }
    }
}
