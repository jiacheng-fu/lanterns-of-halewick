using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// Only in a fight: the rim of the screen glows when the hero is close to falling, and small arrows point at foes outside the picture.
    public static class Edge
    {
        static Image rim; static readonly List<Image> arrows = new List<Image>(); static float glow; static RectTransform box; public static float Glow => glow; public static int Arrows { get; private set; }
        static Sprite Rim()
        {
            const int n = 64; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float u = Mathf.Abs(x - 31.5f) / 31.5f, v = Mathf.Abs(y - 31.5f) / 31.5f, d = Mathf.Pow(Mathf.Pow(u, 5) + Mathf.Pow(v, 5), .2f); t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Pow(Mathf.InverseLerp(.74f, 1.1f, d), 1.8f))); }
            t.Apply(); return Sprite.Create(t, new Rect(0, 0, n, n), Vector2.one / 2);
        }
        public static void Tick(RectTransform world, Hero lead)
        {
            if (!box) { arrows.Clear(); box = UI.Node("Edges", UI.Hud); UI.Stretch(box); box.SetSiblingIndex(0); var r = UI.Node("Rim", box); UI.Stretch(r); rim = r.gameObject.AddComponent<Image>(); rim.sprite = Rim(); rim.raycastTarget = false; }
            bool on = Game.I.Fighting && Comfort.Edges.Value == 1; float hp = lead && lead.M != null ? (float)lead.M.hp / lead.M.MaxHp : 1, want = on && lead.Alive ? Mathf.InverseLerp(.36f, .08f, hp) * .75f + (hp < .3f ? .2f : 0) : 0; glow = Mathf.MoveTowards(glow, want, Time.unscaledDeltaTime * 1.4f); rim.enabled = glow > .01f; if (rim.enabled) rim.color = new Color(.62f, .05f, .05f, glow * .72f * (.78f + .22f * Mathf.Sin(Time.unscaledTime * 4.4f)));
            int n = 0; var cam = Camera.main; if (on && cam) foreach (var f in Combat.Foes)
            {
                if (!f || !f.Alive || f.Hidden || !f.Engaged || n >= 6) continue; var v = cam.WorldToViewportPoint(f.transform.position + Vector3.up * f.Tall * .5f); if (v.z > 0 && v.x > .015f && v.x < .985f && v.y > .02f && v.y < .99f) continue; if (v.z < 0) { v.x = 1 - v.x; v.y = -1; }
                var size = box.rect.size; var d = new Vector2((v.x - .5f) * size.x, (v.y - .5f) * size.y); var half = size / 2 - new Vector2(58, 58); float k = Mathf.Min(half.x / Mathf.Max(1, Mathf.Abs(d.x)), half.y / Mathf.Max(1, Mathf.Abs(d.y))); var at = d * Mathf.Min(1, k); if (n == arrows.Count) { var q = UI.Node("Foe that way", box); q.anchorMin = q.anchorMax = q.pivot = Vector2.one / 2; q.sizeDelta = new Vector2(52, 52); var im = q.gameObject.AddComponent<Image>(); im.sprite = UI.Skin("cursor"); im.raycastTarget = false; arrows.Add(im); }
                var a = arrows[n++]; a.enabled = true; a.rectTransform.anchoredPosition = at; a.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg); bool soon = f.Striking; float far = Combat.Flat(f.transform.position - lead.transform.position).magnitude; a.color = soon ? new Color(1, .42f, .3f, 1) : new Color(1, .93f, .8f, Mathf.Lerp(.95f, .4f, far / 26)); a.rectTransform.localScale = Vector3.one * (soon ? 1.15f + .15f * Mathf.Sin(Time.unscaledTime * 14) : .9f);
            }
            Arrows = n; for (int i = n; i < arrows.Count; i++) arrows[i].enabled = false;
        }
    }
}
