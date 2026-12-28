using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// A piece of the moor that lies in the dark until the light on it is lit. Ordinary light does nothing to it. What lives in there is quick and hard to hurt until a lantern shines on it.
    public class HollinDark : MonoBehaviour
    {
        public string flag, quest; public float r = 24; public GameObject veil; public static readonly List<HollinDark> All = new List<HollinDark>(); float wash = -1; bool shown;
        /// Every hole in the dark just now: where, and how wide. The lamps that stay come first.
        public static readonly List<Vector4> Lights = new List<Vector4>(); static int stay; static readonly Vector4[] sent = new Vector4[8]; static readonly List<Vector4> near = new List<Vector4>(); static Vector3 mid; static readonly System.Comparison<Vector4> Closer = (a, b) => (Flat(a, mid) - a.w).CompareTo(Flat(b, mid) - b.w); static readonly int Pool = Shader.PropertyToID("_HollinPool"), Pools = Shader.PropertyToID("_HollinPools");
        public bool Gone => Game.I && Game.I.State != null && (!string.IsNullOrEmpty(flag) && Game.I.State.Flag(flag) || !string.IsNullOrEmpty(quest) && Game.I.State.Flag(quest));
        void OnEnable() { All.Add(this); if (veil) veil.SetActive(false); if (Gone) wash = r + 6; } void OnDisable() { All.Remove(this); if (All.Count == 0) { Lights.Clear(); stay = 0; Shader.SetGlobalInt(Pools, 0); } }
        void Update()
        {
            if (Gone) { if (wash < 0) wash = 5; wash = Mathf.MoveTowards(wash, r + 6, Time.deltaTime * 9); } else { wash = -1; if (!shown) { shown = true; if (veil) veil.SetActive(true); } } if (shown && wash >= r + 6) { shown = false; if (veil) veil.SetActive(false); }
            if (All.Count > 0 && All[0] == this) Gather();
        }
        static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
        static void Gather()
        {
            Lights.Clear(); foreach (var d in All) if (d.wash > 0) Lights.Add(new Vector4(d.transform.position.x, 0, d.transform.position.z, Mathf.Min(d.wash, d.r))); stay = Lights.Count; if (HollinLamp.I) HollinLamp.I.Shine(Lights); if (!CameraRig.I) return;
            mid = PlayerController.I ? PlayerController.I.transform.position : CameraRig.I.transform.position; near.Clear(); near.AddRange(Lights); near.Sort(Closer); int n = Mathf.Min(8, near.Count); for (int i = 0; i < n; i++) sent[i] = near[i]; Shader.SetGlobalVectorArray(Pool, sent); Shader.SetGlobalInt(Pools, n);
        }
        /// Whether some of the dark is left within this far of its edge.
        public static bool Close(Vector3 p, float by) { foreach (var d in All) if (!d.Gone && Flat(d.transform.position, p) < d.r + by) return true; return false; }
        /// How deep in the dark a place is, from 0 to 1. The lanterns people carry do not count.
        public static float Deep(Vector3 p) { float k = 0; foreach (var d in All) if (d.wash < 0) k = Mathf.Max(k, Mathf.InverseLerp(d.r, d.r - 3, Flat(d.transform.position, p))); for (int i = 0; i < stay && k > 0 && i < Lights.Count; i++) k = Mathf.Min(k, Mathf.InverseLerp(Lights[i].w - 1.5f, Lights[i].w + .5f, Flat(Lights[i], p))); return k; }
        /// True where nothing shines, not even a lantern.
        public static bool Shade(Vector3 p) { if (All.Count == 0 || Deep(p) < .5f) return false; for (int i = stay; i < Lights.Count; i++) if (Flat(Lights[i], p) < Lights[i].w) return false; return true; }

        // ---------------------------------------------------------------- what the dark does to those who live in it. FieldEnemy asks
        static float told;
        public static float Pace(Vector3 p) => All.Count == 0 || Deep(p) < .5f ? 1 : Shade(p) ? 1.25f : .82f;
        /// Blows go wide in the dark, and land well on anything that stands near the Eighth Ember.
        public static int Soak(Vector3 p, float high, int n)
        {
            if (Shade(p)) { if (Time.time - told > .5f) { told = Time.time; CombatHud.Say(p + Vector3.up * high * .6f, "Too dark", new Color(.72f, .66f, .95f), .8f); } return Mathf.Max(1, n * 3 / 10); } return Ember(p) ? Mathf.RoundToInt(n * 1.12f) : n;
        }
        public static bool Ember(Vector3 p) { foreach (var h in Combat.Heroes) if (h && h.Alive && h.M != null && h.M.charm == "charm_eighth" && Flat(h.transform.position, p) < 6) return true; return false; }
        public static void Look(SpriteRenderer s, Vector3 p, float high, float dt)
        {
            if (All.Count == 0 || !s.enabled || !Shade(p)) { if (Random.value < dt * 3 && s.enabled && Ember(p)) Sparks.Emit(p + Vector3.up * high * Random.Range(.2f, .8f), new Color(1, .72f, .3f), 1, .6f, .1f); return; }
            s.color = new Color(.07f, .06f, .13f); if (Random.value > dt * 24 || !Camera.main) return; var side = Camera.main.transform.right * high * .07f; foreach (int e in new[] { -1, 1 }) Sparks.Emit(p + Vector3.up * high * .72f + side * e, new Color(1, .62f, .2f), 1, .02f, .13f, .12f);
        }
    }
}
