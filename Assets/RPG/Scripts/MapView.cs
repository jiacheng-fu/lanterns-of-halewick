using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RPG
{
    /// The small map in the corner and the full map on M. Both are turned to match the camera, so up on the map is up on the screen.
    public static class MapView
    {
        const float Size = 232, Metres = 78; static RectTransform box, face; static RawImage pic; static readonly List<Image> pool = new List<Image>(); static int used; static Image me; static string shown; static TMP_Text keyT; static float next; static readonly List<(Vector3 at, Sprite s, Color c, float size)> fixedMarks = new List<(Vector3, Sprite, Color, float)>();
        static readonly Color Gold = new Color(1, .8f, .25f), Blue = new Color(.5f, .85f, 1), Exit = new Color(.75f, 1, .7f);
        public static float Bottom => box && box.gameObject.activeSelf ? Size + 38 : 0;

        // ---------------------------------------------------------------- small shapes, drawn once
        static readonly Dictionary<string, Sprite> made = new Dictionary<string, Sprite>();
        static Sprite Make(string n, Func<float, float, float> inside)
        {   // inside: distance into the shape, in units of half the picture; the rim is drawn dark
            if (made.TryGetValue(n, out var s) && s) return s; const int N = 64; var t = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) { float d = inside((i + .5f) / N * 2 - 1, (j + .5f) / N * 2 - 1); float a = Mathf.Clamp01(d * 18), w = Mathf.Clamp01((d - .13f) * 18); t.SetPixel(i, j, new Color(w, w, w, a)); } t.Apply(); return made[n] = Sprite.Create(t, new Rect(0, 0, N, N), Vector2.one / 2, 64);
        }
        static Sprite Dot => Make("dot", (x, y) => .8f - Mathf.Sqrt(x * x + y * y)); static Sprite Diamond => Make("diamond", (x, y) => (.95f - Mathf.Abs(x) - Mathf.Abs(y)) * .7f);
        static Sprite Dart => Make("dart", (x, y) => Mathf.Min((.9f - y - Mathf.Abs(x) * 2.1f) * .43f, y + .8f - (.55f - Mathf.Abs(x)) * .7f));
        public static Sprite Chevron => Make("chevron", (x, y) => { float v = y + Mathf.Abs(x) * .9f; return Mathf.Min(Mathf.Min(.75f - v, v + .02f) * .75f, .85f - Mathf.Abs(x)) + .06f; });

        static Vector2 Uv(Atlas.Sheet m, Vector3 p) => new Vector2((m.x + m.w - p.x) / m.w, (m.z + m.h - p.z) / m.h);

        // ---------------------------------------------------------------- corner map
        public static void Build(Transform hud)
        {
            face = UI.Panel(hud, new Rect(0, 0, Size + 16, Size + 16)); box = (RectTransform)face.parent; box.name = "Small map"; box.anchorMin = box.anchorMax = box.pivot = Vector2.one; box.anchoredPosition = new Vector2(-28, -24);
            var r = UI.Node("Ground", face); UI.Put(r, new Rect(8, 8, Size, Size)); pic = r.gameObject.AddComponent<RawImage>(); pic.raycastTarget = false; r.gameObject.AddComponent<RectMask2D>(); me = Mark(r); me.transform.SetParent(face, true); keyT = UI.Label(face, "M", 20, new Rect(Size - 18, Size - 22, 60, 28), TextAlignmentOptions.TopLeft, UI.Gold); UI.Shadow(keyT);
        }
        static Image Mark(Transform p) { var n = UI.Node("Mark", p); n.anchorMin = n.anchorMax = Vector2.zero; n.pivot = Vector2.one / 2; var i = n.gameObject.AddComponent<Image>(); i.raycastTarget = false; return i; }
        static void Place(Image i, Vector2 at, Sprite s, Color c, float size, float turn = 0) { var r = i.rectTransform; r.anchoredPosition = at; r.sizeDelta = Vector2.one * size; r.localEulerAngles = new Vector3(0, 0, turn); i.sprite = s; i.color = c; if (!i.enabled) i.enabled = true; }
        static float Turn(Vector3 f) => Mathf.Atan2(-f.z, -f.x) * Mathf.Rad2Deg - 90;

        /// People with something to say, ways out and the boat. The followed goal is drawn apart from these.
        static void Gather(List<(Vector3 at, Sprite s, Color c, float size)> l)
        {
            l.Clear(); string scene = SceneManager.GetActiveScene().name; var s = Game.I.State; foreach (var w in Atlas.I.spots) if (w.scene == scene && w.kind == "way") l.Add((w.pos, Dot, w.id == "Interiors" ? new Color(1, .93f, .8f) : Exit, w.id == "Interiors" ? 11 : 17));
            var b = UnityEngine.Object.FindObjectOfType<Boat>(); if (b && !b.Sailing) l.Add((b.transform.position, Dot, new Color(.85f, .6f, .35f), 15));
            foreach (var n in UnityEngine.Object.FindObjectsOfType<Npc>()) { if (s.party.Any(m => m.id == n.id)) continue; var q = GameData.Quests.FirstOrDefault(x => x.giver == n.id && s.Available(x)); if (q != null) l.Add((n.transform.position, Diamond, q.main ? Gold : Blue, 17)); }
        }
        public static void Tick()
        {
            string scene = SceneManager.GetActiveScene().name; var m = Atlas.Of(scene); var p = PlayerController.I; bool on = m != null && p && Settings.Map.Value == 1; if (box.gameObject.activeSelf != on) box.gameObject.SetActive(on); if (!on) return; if (keyT.text != UI.K("M", "Back")) { keyT.text = UI.K("M", "Back"); keyT.rectTransform.anchoredPosition = new Vector2(Size - (UI.Pad ? 42 : 18), 22 - Size); } if (shown != scene) { shown = scene; pic.texture = Atlas.Art(scene); next = 0; }
            if ((next -= Time.unscaledDeltaTime) < 0) { next = .5f; Gather(fixedMarks); }
            var at = p.transform.position; var c = Uv(m, at); float w = Metres / m.w, h = Metres / m.h; pic.uvRect = new Rect(c.x - w / 2, c.y - h / 2, w, h); used = 0;
            Vector2 Local(Vector3 q) => new Vector2(at.x - q.x, at.z - q.z) * (Size / Metres) + Vector2.one * Size / 2; bool In(Vector2 v, float e) => v.x > e && v.y > e && v.x < Size - e && v.y < Size - e;
            Image Next() { if (used == pool.Count) pool.Add(Mark(pic.transform)); return pool[used++]; }
            for (float d = 5; d < Mathf.Min(Guide.Length, 75); d += 4.5f) { var v = Local(Guide.Along(d, out _)); if (In(v, 2)) Place(Next(), v, Dot, new Color(1, .85f, .4f, .9f), 7); }
            foreach (var f in fixedMarks) { var v = Local(f.at); if (In(v, 4)) Place(Next(), v, f.s, f.c, f.size); }
            if (Guide.Target.HasValue)
            {
                var v = Local(Guide.Target.Value); if (In(v, 12)) Place(Next(), v, Diamond, Gold, 24 + Mathf.Sin(Time.unscaledTime * 5) * 3);
                else { var o = v - Vector2.one * Size / 2; o *= (Size / 2 - 14) / Mathf.Max(Mathf.Abs(o.x), Mathf.Abs(o.y)); Place(Next(), o + Vector2.one * Size / 2, Dart, Gold, 26, Mathf.Atan2(o.y, o.x) * Mathf.Rad2Deg - 90); }
            }
            for (int i = used; i < pool.Count; i++) if (pool[i].enabled) pool[i].enabled = false; Place(me, Vector2.one * (Size / 2 + 8), Dart, Color.white, 26, Turn(p.Hero.Facing));
        }

        // ---------------------------------------------------------------- full map
        public static IEnumerator Full()
        {
            string scene = SceneManager.GetActiveScene().name; var m = Atlas.Of(scene); if (m == null) { UI.Toast("There is no map in here", "t_map"); Sound.Play("cancel", .5f); yield break; } Sound.Play("page", .6f); Guide.Plan();
            // a tall place fills the width and scrolls, so its names stay readable
            const float Wide = 1290, High = 880; var pg = UI.Page("Map"); UI.Backdrop(pg, .72f); UI.Title(pg, Atlas.Name(scene), 48, new Rect(74, 40, 900, 66)); UI.Divider(pg, 70, 100, 900); float k = Mathf.Min(Wide / m.w, High * 1.9f / m.h), w = m.w * k, h = m.h * k, seen = Mathf.Min(h, High);
            var fr = UI.Panel(pg, new Rect(60 + (1300 - w) / 2, 130, w + 20, seen + 20)); var frame = UI.Node("View", fr); UI.Put(frame, new Rect(10, 10, w, seen)); frame.gameObject.AddComponent<RectMask2D>(); var r = UI.Node("Ground", frame); UI.Put(r, new Rect(0, 0, w, h)); var im = r.gameObject.AddComponent<RawImage>(); im.texture = Atlas.Art(scene); im.raycastTarget = false;
            Vector2 At(Vector3 p) => Vector2.Scale(Uv(m, p), new Vector2(w, h));
            if (Guide.Zone != null) { var z = Mark(r); z.sprite = null; z.color = new Color(1, .8f, .25f, .16f); var lo = At(Guide.Zone.pos + Guide.Zone.size / 2); var hi = At(Guide.Zone.pos - Guide.Zone.size / 2); z.rectTransform.anchoredPosition = (lo + hi) / 2; z.rectTransform.sizeDelta = hi - lo; }
            for (float d = 4; d < Guide.Length; d += 4) Place(Mark(r), At(Guide.Along(d, out _)), Dot, new Color(1, .85f, .4f), 13);
            var l = new List<(Vector3 at, Sprite s, Color c, float size)>(); Gather(l); foreach (var f in l) Place(Mark(r), At(f.at), f.s, f.c, f.size * 1.25f);
            // names go beside their mark, wherever there is room; one that fits nowhere is left out
            var taken = l.Select(f => { var v = At(f.at); return new Rect(v.x - 10, v.y - 10, 20, 20); }).ToList();
            foreach (var o in Atlas.I.spots.Where(o => o.kind == "way" && o.scene == scene).OrderBy(o => o.id == "Interiors"))
            {
                var v = At(o.pos); bool far = o.id != "Interiors"; string text = far ? Atlas.Name(o.id) : System.Text.RegularExpressions.Regex.Replace(o.label, "^Enter (the )?", ""); if (text.Length == 0) continue; text = char.ToUpper(text[0]) + text.Substring(1);
                var t = UI.Label(r, text, far ? 25 : 20, new Rect(0, 0, 400, 32), TextAlignmentOptions.Center, far ? Exit : UI.Cream); UI.Shadow(t); float tw = t.preferredWidth + 6, th = far ? 32 : 26; var q0 = t.rectTransform; q0.anchorMin = q0.anchorMax = Vector2.zero; q0.pivot = Vector2.one / 2; q0.sizeDelta = new Vector2(tw + 10, th); bool put = false;
                foreach (var off in new[] { new Vector2(tw / 2 + 15, 0), new Vector2(-tw / 2 - 15, 0), new Vector2(0, 26), new Vector2(0, -26), new Vector2(tw / 2 + 12, 22), new Vector2(tw / 2 + 12, -22), new Vector2(-tw / 2 - 12, 22), new Vector2(-tw / 2 - 12, -22), new Vector2(0, 48), new Vector2(0, -48) })
                { var c = v + off; var box = new Rect(c.x - tw / 2, c.y - th / 2, tw, th); if (box.xMin < 4 || box.xMax > w - 4 || box.yMin < 4 || box.yMax > h - 4 || taken.Any(x => x.Overlaps(box))) continue; taken.Add(box); q0.anchoredPosition = c; put = true; break; }
                if (!put) t.gameObject.SetActive(false);
            }
            Image goal = null; if (Guide.Target.HasValue) { goal = Mark(r); Place(goal, At(Guide.Target.Value), Diamond, Gold, 34); } var pl = PlayerController.I; Place(Mark(r), At(pl.transform.position), Dart, Color.white, 38, Turn(pl.Hero.Facing));
            var side = UI.Panel(pg, new Rect(1400, 130, 450, 900)); var q = Game.I.State.Tracked(); UI.Title(side, "Following", 28, new Rect(34, 30, 380, 40)); UI.Label(side, UI.Objective(out string head), 26, new Rect(34, 122, 390, 170)); UI.Label(side, head, 28, new Rect(34, 78, 390, 44), TextAlignmentOptions.TopLeft, UI.Gold); if (Guide.Hint.Length > 0) UI.Label(side, Guide.Hint, 24, new Rect(34, 230, 390, 60), TextAlignmentOptions.TopLeft, Blue); UI.Divider(side, 30, 300, 390);
            var rows = new[] { (Dart, Color.white, "You"), (Diamond, Gold, "Your quest leads here"), (Diamond, Blue, "Someone needs help"), (Dot, Exit, "Road to another place"), (Dot, new Color(1, .93f, .8f), "Door"), (Dot, new Color(.85f, .6f, .35f), "Rowing boat") }; for (int i = 0; i < rows.Length; i++) { var x = Mark(side); x.rectTransform.anchorMin = x.rectTransform.anchorMax = new Vector2(0, 1); Place(x, new Vector2(54, -356 - i * 50), rows[i].Item1, rows[i].Item2, 28); UI.Label(side, rows[i].Item3, 25, new Rect(86, 338 + i * 50, 340, 40)); }
            UI.Divider(side, 30, 650, 390); UI.Label(side, "Choose which quest to follow under Quests in the menu.\n\n" + (h > seen ? UI.K("Up and Down", "Left stick") + "  Scroll\n" : "") + UI.K("M or Esc", "B") + "  Close", 23, new Rect(34, 684, 385, 190), TextAlignmentOptions.TopLeft, UI.Dim);
            float down = Mathf.Clamp(h - At(pl.transform.position).y - seen / 2, 0, h - seen); void Slide() => r.anchoredPosition = new Vector2(0, down); Slide();
            yield return null; while (!UI.Cancel && !UI.Confirm && !UI.MapKey) { if (goal) goal.rectTransform.sizeDelta = Vector2.one * (34 + Mathf.Sin(Time.unscaledTime * 5) * 5); if (h > seen) { down = Mathf.Clamp(down - Input.GetAxisRaw("Vertical") * 900 * Time.unscaledDeltaTime - Input.mouseScrollDelta.y * 70, 0, h - seen); Slide(); } yield return null; } Sound.Play("page", .5f); if (pg) UnityEngine.Object.Destroy(pg.gameObject);
        }
    }
}
