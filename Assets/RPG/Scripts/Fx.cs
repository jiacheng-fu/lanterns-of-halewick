using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Plays the pixel-art move effects (Resources/Fx, drawn by Tools/make_battle_art.py). One sprite each, gone after its last frame.
    public class Fx : MonoBehaviour
    {
        static readonly Dictionary<string, Sprite[]> art = new Dictionary<string, Sprite[]>(); static Material bright, plain; SpriteRenderer sr; Sprite[] frames; float t, fps, wait, roll, fade = -1, life; bool flat, loop; Transform follow; Vector3 off; Vector3? fall; Vector3 from; System.Action landed; Color color;
        public static Sprite[] Art(string name)
        {
            if (art.TryGetValue(name, out var a) && a[0]) return a; Texture2D tex = null; int n = 0; for (int i = 1; i <= 8 && !tex; i++) { tex = Resources.Load<Texture2D>($"Fx/{name}_{i}"); n = i; } if (!tex) { Debug.LogError("Missing effect " + name); return null; }
            bool floor = name == "flame" || name == "icespike" || name == "pillar" || name == "heal" || name == "rally" || name == "ward" || name == "dome"; int w = tex.width / n; a = new Sprite[n]; for (int i = 0; i < n; i++) a[i] = Sprite.Create(tex, new Rect(i * w, 0, w, tex.height), new Vector2(.5f, floor ? 0 : .5f), SpriteBank.PixelsPerUnit, 0, SpriteMeshType.FullRect); return art[name] = a;
        }
        static Material Mat(bool glow) { ref var m = ref plain; if (glow) m = ref bright; if (!m) m = new Material(Shader.Find("Sprites/Default")) { color = glow ? new Color(1.08f, 1.08f, 1.08f, 1) : Color.white }; return m; }
        static Fx Make(string name, Vector3 at, float size, bool glow) { var g = new GameObject("Fx " + name, typeof(SpriteRenderer)); g.transform.position = at; g.transform.localScale = Vector3.one * size; var f = g.AddComponent<Fx>(); f.sr = g.GetComponent<SpriteRenderer>(); f.sr.sharedMaterial = Mat(glow); f.sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return f; }

        /// roll turns it on the screen, flat lays it on the ground, wait starts it later.
        public static Fx Play(string name, Vector3 at, float size = 1, Color? tint = null, float roll = 0, bool flip = false, bool flat = false, float fps = 20, float wait = 0, Transform follow = null, bool loop = false)
        {
            var a = Art(name); if (a == null) return null; var f = Make(name, at, size, name != "dust" && name != "arrow"); f.frames = a; f.fps = fps; f.wait = wait; f.roll = roll; f.flat = flat; f.loop = loop; f.follow = follow; if (follow) f.off = at - follow.position; f.color = tint ?? Color.white; f.sr.color = f.color; f.sr.flipY = flip; f.sr.enabled = wait <= 0; f.sr.sprite = a[0]; f.Place(); return f;
        }
        /// Something falling from the sky, such as an arrow.
        public static void Drop(string name, Vector3 from, Vector3 to, float time, float wait, System.Action landed) { var f = Play(name, from, 1.2f, null, 0, false, false, 1, wait, null, true); if (!f) return; f.fall = to; f.from = from; f.life = time; f.landed = landed; f.roll = Angle(to - from, true); f.Place(); }
        /// A fading copy of a figure, left behind by quick moves.
        public static void Echo(SpriteRenderer of, Color c, float time = .28f) { if (!of || !of.sprite) return; var f = Make("echo", of.transform.position, 1, true); f.transform.rotation = of.transform.rotation; f.transform.localScale = of.transform.lossyScale; f.sr.sprite = of.sprite; f.sr.flipX = of.flipX; f.color = c; f.sr.color = c; f.fade = f.life = time; }
        /// The way a direction on the ground points on the screen, in degrees.
        public static float Angle(Vector3 d, bool withHeight = false) { var c = Camera.main; if (!c) return 0; var t = c.transform; if (!withHeight) { d.y = 0; var ahead = t.forward; ahead.y = 0; return Mathf.Atan2(Vector3.Dot(d, ahead.normalized) * .7f, Vector3.Dot(d, t.right)) * Mathf.Rad2Deg; } return Mathf.Atan2(Vector3.Dot(d, t.up), Vector3.Dot(d, t.right)) * Mathf.Rad2Deg; }

        void Place() { var c = Camera.main; if (!c || fade >= 0) return; if (flat) transform.rotation = Quaternion.Euler(90, c.transform.eulerAngles.y + roll, 0); else transform.rotation = c.transform.rotation * Quaternion.Euler(0, 0, roll); }
        void Update()
        {
            if (Combat.Paused && fade < 0 && !Game.I) return; float dt = Time.deltaTime; if (fade >= 0) { fade -= dt; if (fade <= 0) { Destroy(gameObject); return; } sr.color = new Color(color.r, color.g, color.b, color.a * fade / life); return; }
            if (wait > 0) { if ((wait -= dt) > 0) return; sr.enabled = true; } t += dt; if (follow) transform.position = follow.position + off; Place();
            if (fall.HasValue) { float k = t / life; transform.position = Vector3.Lerp(from, fall.Value, k); if (k >= 1) { landed?.Invoke(); Destroy(gameObject); } return; }
            int i = (int)(t * fps); if (i >= frames.Length) { if (!loop) { Destroy(gameObject); return; } i %= frames.Length; } sr.sprite = frames[i];
        }
    }
}
