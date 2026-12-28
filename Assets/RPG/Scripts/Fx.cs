using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Plays the pixel-art move effects (Resources/Fx, drawn by Tools/make_battle_art.py). One sprite each, gone after its last frame.
    public class Fx : MonoBehaviour
    {
        static readonly Dictionary<string, Sprite[]> art = new Dictionary<string, Sprite[]>(); static Material bright, plain, floorMat; Vector3 up = Vector3.up; SpriteRenderer sr; Sprite[] frames; float t, fps, wait, roll, fade = -1, life; bool flat, loop; Transform follow; Vector3 off; Vector3? fall; Vector3 from; System.Action landed; Color color;
        /// Grows up out of the ground, so its place is its foot.
        public static bool Stands(string name) => name.StartsWith("flame") || name.StartsWith("icespike") || name == "pillar" || name == "heal" || name == "rally" || name == "ward" || name == "dome" || name == "bulwark" || name == "banner" || name == "crater" || name == "cage" || name == "bramble" || name == "rain" || name == "dawn";
        public static Sprite[] Art(string name)
        {
            if (art.TryGetValue(name, out var a) && a[0]) return a; if (FineFx.Art(name) is Sprite[] fine) return art[name] = fine; Texture2D tex = null; int n = 0; for (int i = 1; i <= 8 && !tex; i++) { tex = Resources.Load<Texture2D>($"Fx/{name}_{i}"); n = i; } if (!tex) { Debug.LogError("Missing effect " + name); return null; }
            bool floor = Stands(name); int w = tex.width / n; a = new Sprite[n]; for (int i = 0; i < n; i++) a[i] = Sprite.Create(tex, new Rect(i * w, 0, w, tex.height), new Vector2(.5f, floor ? 0 : .5f), name == "wave" ? 40 : SpriteBank.PixelsPerUnit, 0, SpriteMeshType.FullRect); return art[name] = a;
        }
        static Material Mat(bool glow) { ref var m = ref plain; if (glow) m = ref bright; if (!m) m = new Material(Shader.Find("Sprites/Default")) { color = glow ? new Color(1.08f, 1.08f, 1.08f, 1) : Color.white }; return m; }
        static Fx Make(string name, Vector3 at, float size, bool glow) { var g = new GameObject("Fx " + name, typeof(SpriteRenderer)); g.transform.position = at; g.transform.localScale = Vector3.one * size; var f = g.AddComponent<Fx>(); f.sr = g.GetComponent<SpriteRenderer>(); f.sr.sharedMaterial = Mat(glow); f.sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return f; }

        /// roll turns it on the screen, flat lays it on the ground, wait starts it later.
        public static Fx Play(string name, Vector3 at, float size = 1, Color? tint = null, float roll = 0, bool flip = false, bool flat = false, float fps = 20, float wait = 0, Transform follow = null, bool loop = false)
        {
            string kind = name; name = FineFx.Vary(name); fps *= FineFx.Pace(name); var a = Art(name); if (a == null) return null; var f = Make(name, at, size, name != "dust" && name != "arrow"); f.frames = a; f.fps = fps; f.wait = wait; f.roll = roll; f.flat = flat; if (flat) { if (!floorMat) floorMat = new Material(Shader.Find("RPG/GroundMark")) { color = Color.white }; f.sr.sharedMaterial = floorMat; f.up = Slope(at, a[0].bounds.extents.x * size * .7f); } f.loop = loop; f.follow = follow; if (follow) f.off = at - follow.position; f.color = tint ?? Color.white; f.sr.color = f.color; f.sr.flipY = flip; if (roll == 0 && FineFx.Turns(name)) f.sr.flipX = Random.value < .5f; f.kind = loop ? null : kind; if (wait <= 0) f.Speak(); f.sr.enabled = wait <= 0; f.sr.sprite = a[0]; f.Place(); return f;
        }
        /// Something falling from the sky, such as an arrow.
        public static void Drop(string name, Vector3 from, Vector3 to, float time, float wait, System.Action landed, float size = 1.2f, float fps = 1, Color? tint = null) { var f = Play(name, from, size, tint, 0, false, false, fps, wait, null, true); if (!f) return; f.fall = to; f.from = from; f.life = time; f.landed = landed; f.roll = Angle(to - from, true); f.Place(); }
        /// Stretched from one place to another, such as lightning.
        public static void Between(string name, Vector3 a, Vector3 b, float thick = 1, Color? tint = null, float wait = 0) { var c = Camera.main; if (!c) return; var d = b - a; float len = new Vector2(Vector3.Dot(d, c.transform.right), Vector3.Dot(d, c.transform.up)).magnitude; var f = Play(name, (a + b) / 2, 1, tint, Angle(d, true), false, false, 18, wait); if (f) f.transform.localScale = new Vector3(Mathf.Max(.2f, len / f.frames[0].bounds.size.x), thick, 1); }
        public static void Ghost(SpriteRenderer of, Vector3 at, Color c, float time) { if (!of || !of.sprite) return; var f = Make("echo", at, 1, true); f.transform.rotation = of.transform.rotation; f.transform.localScale = of.transform.lossyScale; f.sr.sprite = of.sprite; f.sr.flipX = of.flipX; f.color = c; f.sr.color = c; f.fade = f.life = time; }
        /// A fading copy of a figure, left behind by quick moves.
        public static void Echo(SpriteRenderer of, Color c, float time = .28f) { if (!of || !of.sprite) return; var f = Make("echo", of.transform.position, 1, true); f.transform.rotation = of.transform.rotation; f.transform.localScale = of.transform.lossyScale; f.sr.sprite = of.sprite; f.sr.flipX = of.flipX; f.color = c; f.sr.color = c; f.fade = f.life = time; }
        /// The way a direction on the ground points on the screen, in degrees.
        public static float Angle(Vector3 d, bool withHeight = false) { var c = Camera.main; if (!c) return 0; var t = c.transform; if (!withHeight) { d.y = 0; var ahead = t.forward; ahead.y = 0; return Mathf.Atan2(Vector3.Dot(d, ahead.normalized) * .7f, Vector3.Dot(d, t.right)) * Mathf.Rad2Deg; } return Mathf.Atan2(Vector3.Dot(d, t.up), Vector3.Dot(d, t.right)) * Mathf.Rad2Deg; }

        /// The lie of the land under something of this size.
        static Vector3 Slope(Vector3 at, float r)
        {
            float H(float x, float z) => Physics.Raycast(at + new Vector3(x, 2.5f, z), Vector3.down, out var h, 5, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) ? h.point.y : at.y; r = Mathf.Clamp(r, .4f, 3); return new Vector3((H(-r, 0) - H(r, 0)) / (2 * r), 1, (H(0, -r) - H(0, r)) / (2 * r)).normalized;
        }
        string kind; void Speak() { if (kind != null) FineFx.Speak(kind, transform.position, transform.localScale.y); }
        void Place() { var c = Camera.main; if (!c || fade >= 0) return; if (flat) transform.rotation = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(90, c.transform.eulerAngles.y + roll, 0); else transform.rotation = c.transform.rotation * Quaternion.Euler(0, 0, roll); }
        void Update()
        {
            if (Combat.Paused && fade < 0 && !Game.I) return; float dt = Time.deltaTime; if (fade >= 0) { fade -= dt; if (fade <= 0) { Destroy(gameObject); return; } sr.color = new Color(color.r, color.g, color.b, color.a * fade / life); return; }
            if (wait > 0) { if ((wait -= dt) > 0) return; sr.enabled = true; Speak(); } t += dt; if (follow) transform.position = follow.position + off; Place();
            if (fall.HasValue) { float k = t / life; transform.position = Vector3.Lerp(from, fall.Value, k); if (k >= 1) { landed?.Invoke(); Destroy(gameObject); } return; }
            int i = (int)(t * fps); if (i >= frames.Length) { if (!loop) { Destroy(gameObject); return; } i %= frames.Length; } sr.sprite = frames[i];
        }
    }
}
