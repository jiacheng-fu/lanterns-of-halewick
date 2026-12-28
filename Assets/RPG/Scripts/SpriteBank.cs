using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Loads art from Resources and slices walk sheets (3 frames x 4 rows: up, right, down, left).
    public static class SpriteBank
    {
        public const float PixelsPerUnit = 20f;
        static readonly Dictionary<string, Sprite[]> walk = new Dictionary<string, Sprite[]>();
        static readonly Dictionary<string, Sprite> single = new Dictionary<string, Sprite>();

        public static Sprite[] Walk(string name)
        {
            if (walk.TryGetValue(name, out var s) && s[0] != null) return s;
            var t = Resources.Load<Texture2D>("Characters/" + name);
            if (t == null) { Debug.LogError("Missing character sheet " + name); t = Resources.Load<Texture2D>("Characters/Fighter-M-01"); }
            int w = t.width / 3, h = t.height / 4; s = new Sprite[12];
            for (int r = 0; r < 4; r++) for (int c = 0; c < 3; c++)
                s[r * 3 + c] = Sprite.Create(t, new Rect(c * w, t.height - (r + 1) * h, w, h), new Vector2(.5f, 0), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            return walk[name] = s;
        }
        static readonly Dictionary<string, Sprite[]> acts = new Dictionary<string, Sprite[]>(); static Dictionary<string, Vector2[]> hands; public const int Poses = 10;
        /// Fighting poses, 7 for each of the 4 directions: wind up, strike, follow through, raise, aim, hurt, guard. Null for people who never fight.
        public static Sprite[] Acts(string name)
        {
            if (acts.TryGetValue(name, out var s) && (s == null || s[0])) return s; var t = Resources.Load<Texture2D>("Acts/" + name); if (!t) return acts[name] = null; int w = t.width / Poses, h = t.height / 4; s = new Sprite[Poses * 4];
            for (int r = 0; r < 4; r++) for (int c = 0; c < Poses; c++) s[r * Poses + c] = Sprite.Create(t, new Rect(c * w, t.height - (r + 1) * h, w, h), new Vector2(.5f, 0), PixelsPerUnit, 0, SpriteMeshType.FullRect); return acts[name] = s;
        }
        /// Where the weapon hand is in a pose, in metres from the feet.
        public static Vector2 Hand(string name, int row, int pose)
        {
            if (hands == null) { hands = new Dictionary<string, Vector2[]>(); foreach (var l in Resources.Load<TextAsset>("Acts/hands").text.Split('\n')) { var p = l.Trim().Split(' '); if (p.Length < 2) continue; var v = new Vector2[p.Length - 1]; for (int i = 1; i < p.Length; i++) { var q = p[i].Split(','); v[i - 1] = new Vector2(int.Parse(q[0]), int.Parse(q[1])) / PixelsPerUnit; } hands[p[0]] = v; } }
            return hands.TryGetValue(name, out var a) ? a[row * Poses + pose] : new Vector2(.4f, .75f);
        }
        public static Sprite Face(string n) => Single("Faces/" + n);
        public const int Stand = 0, Go = 8, Draw = 16, Strike = 20, Back = 23, Struck = 25, Fall = 28, Gone = 32, Cry = 36, Pictures = 40, Across = 8, Rows = 5; static readonly Dictionary<string, Sprite[]> moves = new Dictionary<string, Sprite[]>();
        /// Moving pictures of a monster: 8 standing, 8 walking, 4 drawing back, 3 striking, 2 coming back from it, 3 being hit, 4 falling, 4 crumbling away, 4 crying out. Null if it has none. The feet are 6 pixels above the bottom.
        public static Sprite[] Moves(string n)
        {
            if (string.IsNullOrEmpty(n)) return null; if (moves.TryGetValue(n, out var s) && (s == null || s[0])) return s; var t = Resources.Load<Texture2D>("Monsters/Moves/" + n); if (!t) return moves[n] = null; int w = t.width / Across, h = t.height / Rows; s = new Sprite[Pictures];
            for (int i = 0; i < Pictures; i++) s[i] = Sprite.Create(t, new Rect(i % Across * w, t.height - (i / Across + 1) * h, w, h), new Vector2(.5f, 6f / h), PixelsPerUnit, 0, SpriteMeshType.FullRect); return moves[n] = s;
        }
        static Dictionary<string, (float pace, bool legs)> paces;
        static (float pace, bool legs) PaceOf(string n)
        {
            if (paces == null) { paces = new Dictionary<string, (float, bool)>(); foreach (var l in Resources.Load<TextAsset>("Monsters/Moves/margins").text.Split('\n')) { var p = l.Trim().Split(' '); if (p.Length > 4) paces[p[0]] = (float.Parse(p[3], System.Globalization.CultureInfo.InvariantCulture), p[4] == "legs"); } } return paces.TryGetValue(n ?? "", out var v) ? v : (30, false);
        }
        /// How many pixels of ground one round of its steps covers.
        public static float Pace(string monster) => PaceOf(monster).pace; public static bool Legged(string monster) => PaceOf(monster).legs;
        public static Sprite Monster(string n) => string.IsNullOrEmpty(n) ? null : n[0] == '@' ? Walk(n.Substring(1))[7] : Single("Monsters/" + n);
        /// Small animals: a strip of frames, all facing right.
        public static Sprite[] Critter(string n)
        {
            string k = "critter/" + n; if (walk.TryGetValue(k, out var s) && s[0]) return s; Texture2D t = null; int c = 0; for (int i = 1; i <= 4 && !t; i++) { t = Resources.Load<Texture2D>($"Critters/{n}_{i}"); c = i; } if (!t) return null;
            s = new Sprite[c]; int w = t.width / c; for (int i = 0; i < c; i++) s[i] = Sprite.Create(t, new Rect(i * w, 0, w, t.height), new Vector2(.5f, 0), 22, 0, SpriteMeshType.FullRect); return walk[k] = s;
        }
        static Sprite Single(string path)
        {
            if (single.TryGetValue(path, out var s) && s != null) return s;
            var t = Resources.Load<Texture2D>(path); if (t == null) return null;
            return single[path] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, 0), PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }
    }
}
