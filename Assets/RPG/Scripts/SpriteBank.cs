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
        public static Sprite Face(string n) => Single("Faces/" + n);
        public static Sprite Monster(string n) => Single("Monsters/" + n);
        static Sprite Single(string path)
        {
            if (single.TryGetValue(path, out var s) && s != null) return s;
            var t = Resources.Load<Texture2D>(path); if (t == null) return null;
            return single[path] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, 0), PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }
    }
}
