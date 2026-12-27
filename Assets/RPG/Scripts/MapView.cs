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
        const float Size = 232, Metres = 78; static RectTransform box, face; static RawImage pic; static readonly List<Image> pool = new List<Image>(); static int used, named; static Image me; static readonly List<(Vector3 at, string s)> roads = new List<(Vector3, string)>(); static readonly List<TMP_Text> names = new List<TMP_Text>(); static string shown; static TMP_Text keyT; static float next; static readonly List<(Vector3 at, string s, float size)> fixedMarks = new List<(Vector3, string, float)>();
        static readonly Color Blue = new Color(.5f, .85f, 1);
        public static float Bottom => box && box.gameObject.activeSelf ? Size + 62 : 0;

        // The marks are little enamelled badges, kept with the other interface art.
        const string Bead = "m_bead", You = "m_you", Step = "m_step", Road = "m_road", Door = "m_door", Ferry = "m_boat", Lock = "m_lock";
        static Sprite chevron; public static Sprite Chevron { get { if (!chevron) { var t = Resources.Load<Texture2D>("UI/m_arrow"); chevron = Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one / 2, 118); } return chevron; } }

        static Vector2 Uv(Atlas.Sheet m, Vector3 p) => new Vector2((m.x + m.w - p.x) / m.w, (m.z + m.h - p.z) / m.h);

        // ---------------------------------------------------------------- corner map
        public static void Build(Transform hud)
        {
            box = UI.Node("Small map", hud); box.sizeDelta = Vector2.one * (Size + 16); box.anchorMin = box.anchorMax = box.pivot = Vector2.one; box.anchoredPosition = new Vector2(-34, -32); face = UI.Node("Face", box); UI.Stretch(face); const float Ring = Size * 544 / 456f;
            Image Round(string skin) { var n = UI.Node(skin, face); n.anchorMin = n.anchorMax = n.pivot = Vector2.one / 2; n.sizeDelta = Vector2.one * Ring; var i = n.gameObject.AddComponent<Image>(); i.sprite = UI.Skin(skin); i.raycastTarget = false; return i; }
            var disc = Round("disc"); disc.gameObject.AddComponent<Mask>().showMaskGraphic = false; var r = UI.Node("Ground", disc.transform); r.anchorMin = r.anchorMax = r.pivot = Vector2.one / 2; r.sizeDelta = Vector2.one * Size; pic = r.gameObject.AddComponent<RawImage>(); pic.raycastTarget = false; Round("ring"); me = Mark(face); keyT = UI.Key(face, "M", new Rect(Size - 26, Size - 24, 42, 40), 22);
        }
        static Image Mark(Transform p) { var n = UI.Node("Mark", p); n.anchorMin = n.anchorMax = Vector2.zero; n.pivot = Vector2.one / 2; var i = n.gameObject.AddComponent<Image>(); i.raycastTarget = false; return i; }
        static void Place(Image i, Vector2 at, string s, float size, float turn = 0) { var r = i.rectTransform; r.pivot = new Vector2(.5f, s.StartsWith("m_goal") ? .03f : .5f); r.anchoredPosition = at; r.sizeDelta = Vector2.one * size; r.localEulerAngles = new Vector3(0, 0, turn); i.sprite = UI.Skin(s); if (!i.enabled) i.enabled = true; }
        /// The name of the place a road leads to, beside its mark on the side away from you, and always whole inside the round frame.
        static void Label(string s, Vector2 v, Vector3 at)
        {
            if (named == names.Count) { var n = Name(pic.transform, s, 20, Brown, true); n.name = "Road name"; names.Add(n); } var t = names[named++]; if (!t.enabled) t.enabled = true; if (t.text != s) { t.text = s; t.rectTransform.sizeDelta = new Vector2(t.preferredWidth + 8, 26); }
            const float R = Size / 2; float half = t.rectTransform.sizeDelta.x / 2; v -= Vector2.one * R; bool pin = Guide.Target.HasValue && (new Vector2(at.x - Guide.Target.Value.x, at.z - Guide.Target.Value.z) * (Size / Metres) - v).magnitude < 34 && v.y < 12; float out1 = v.y < 0 || pin ? -28 : 28, y = v.y + out1; if (Mathf.Abs(y) > R - 28) y = v.y - out1; float wide = Mathf.Max(0, Mathf.Sqrt(R * R - Mathf.Pow(Mathf.Abs(y) + 11, 2)) - half - 6); t.rectTransform.anchoredPosition = new Vector2(Mathf.Clamp(v.x, -wide, wide) + R, y + R); t.transform.SetAsLastSibling();
        }
        static float Turn(Vector3 f) => Mathf.Atan2(-f.z, -f.x) * Mathf.Rad2Deg - 90;

        /// People with something to say, ways out and the boat. The followed goal is drawn apart from these.
        static void Gather(List<(Vector3 at, string s, float size)> l)
        {
            l.Clear(); roads.Clear(); string scene = SceneManager.GetActiveScene().name; var s = Game.I.State; foreach (var w in Atlas.I.spots) if (w.scene == scene && w.kind == "way") { if (w.id != "Interiors") roads.Add((w.pos, Atlas.Name(w.id))); l.Add((w.pos, w.id == "Interiors" ? Door : !string.IsNullOrEmpty(w.needs) && !s.Done(w.needs) ? Lock : Road, w.id == "Interiors" ? 19 : 27)); }
            var b = UnityEngine.Object.FindObjectOfType<Boat>(); if (b && !b.Sailing) l.Add((b.transform.position, Ferry, 25));
            foreach (var a in Attraction.All) { string k = a.Badge; if (k != null && (a.Seen || k == "m_dig")) l.Add((a.Position, k, k == "m_dig" ? 30 : a.Waiting ? 23 : 17)); }
            foreach (var n in UnityEngine.Object.FindObjectsOfType<Npc>()) { if (s.party.Any(m => m.id == n.id)) continue; string k = n.Mark; if (k != null) l.Add((n.transform.position, k, 27)); }
        }
        public static void Tick()
        {
            string scene = SceneManager.GetActiveScene().name; var m = Atlas.Of(scene); var p = PlayerController.I; bool on = m != null && p && Settings.Map.Value == 1; if (box.gameObject.activeSelf != on) box.gameObject.SetActive(on); if (!on) return; if (keyT.text != UI.K("M", "Back")) { keyT.text = UI.K("M", "Back"); var cap = (RectTransform)keyT.transform.parent; cap.sizeDelta = new Vector2(UI.Pad ? 70 : 42, 40); keyT.rectTransform.sizeDelta = new Vector2(cap.sizeDelta.x, keyT.rectTransform.sizeDelta.y); } if (shown != scene) { shown = scene; pic.texture = Atlas.Art(scene); next = 0; }
            if ((next -= Time.unscaledDeltaTime) < 0) { next = .5f; Gather(fixedMarks); }
            var at = p.transform.position; var c = Uv(m, at); float w = Metres / m.w, h = Metres / m.h; pic.uvRect = new Rect(c.x - w / 2, c.y - h / 2, w, h); used = 0;
            Vector2 Local(Vector3 q) => new Vector2(at.x - q.x, at.z - q.z) * (Size / Metres) + Vector2.one * Size / 2; bool In(Vector2 v, float e) => (v - Vector2.one * Size / 2).magnitude < Size / 2 - e;
            Image Next() { if (used == pool.Count) pool.Add(Mark(pic.transform)); return pool[used++]; }
            for (float d = 5; d < Mathf.Min(Guide.Length, 75); d += 4.5f) { var v = Local(Guide.Along(d, out _)); if (In(v, 2)) Place(Next(), v, Bead, 9); }
            foreach (var f in fixedMarks) { var v = Local(f.at); if (In(v, 4)) Place(Next(), v, f.s, f.size); }
            if (Guide.Target.HasValue)
            {
                var v = Local(Guide.Target.Value); if (In(v, 12)) Place(Next(), v, Guide.Sign, 40 + Mathf.Sin(Time.unscaledTime * 5) * 3);
                else { var o = v - Vector2.one * Size / 2; o = o.normalized * (Size / 2 - 17); Place(Next(), o + Vector2.one * Size / 2, "m_way", 30, Mathf.Atan2(o.y, o.x) * Mathf.Rad2Deg - 90); }
            }
            named = 0; foreach (var o in roads) { var v = Local(o.at); if (In(v, 4)) Label(o.s, v, at); } for (int i = named; i < names.Count; i++) if (names[i].enabled) names[i].enabled = false;
            for (int i = used; i < pool.Count; i++) if (pool[i].enabled) pool[i].enabled = false; Place(me, Vector2.one * (Size / 2 + 8), You, 36, Turn(p.Hero.Facing));
        }

        // ---------------------------------------------------------------- full map
        /// Where you are on the map of the whole country. Rooms count as the place their door opens onto.
        static bool Abroad(string scene, Vector3 p, out Vector3 at) { string home = scene; if (scene == "Interiors") { var o = Atlas.I.spots.FirstOrDefault(w => w.kind == "way" && w.id == "Interiors" && Atlas.I.spots.Any(q => q.kind == "spawn" && q.id == w.extra && Atlas.Node("Interiors", q.pos) == Atlas.Node(scene, p))); if (o != null) { home = o.scene; p = o.pos; } } var s = Atlas.Of(home); at = s != null ? p + new Vector3(s.ox, 0, s.oz) : p; return s != null && home != "Interiors"; }
        public static bool World, TestTurn; static TMP_Text Name(Transform p, string text, float size, Color ink, bool title) { var t = title ? UI.Title(p, text, size, new Rect(0, 0, 400, 40), TextAlignmentOptions.Center, ink) : UI.Label(p, text, size, new Rect(0, 0, 400, 40), TextAlignmentOptions.Center, ink); t.enableWordWrapping = false; var m = t.fontMaterial; m.EnableKeyword("UNDERLAY_ON"); m.SetColor("_UnderlayColor", new Color(.97f, .91f, .76f, .95f)); m.SetFloat("_UnderlayOffsetX", 0); m.SetFloat("_UnderlayOffsetY", 0); m.SetFloat("_UnderlayDilate", 1); m.SetFloat("_UnderlaySoftness", .35f); var q = t.rectTransform; q.anchorMin = q.anchorMax = Vector2.zero; q.pivot = Vector2.one / 2; q.sizeDelta = new Vector2(t.preferredWidth + 8, size * 1.3f); return t; }
        static readonly Color Brown = new Color(.22f, .13f, .08f), Red = new Color(.55f, .13f, .09f), Green = new Color(.12f, .32f, .16f);

        public static IEnumerator Full()
        {
            string scene = SceneManager.GetActiveScene().name; Sound.Play("page", .6f); Guide.Plan(); bool local = Atlas.Of(scene) != null; World = !local; if (!local && Atlas.Of("World") == null) { UI.Toast("There is no map in here", "t_map"); yield break; }
            while (true)
            {
                var pg = UI.Page("Map"); UI.Backdrop(pg, .84f); if (World) Country(pg, scene); else Area(pg, scene); Side(pg, local); var goal = pg.Find("Goal"); foreach (var x in pg.GetComponentsInChildren<Transform>()) if (x.name == "Goal") goal = x; var view = sheet; float over = Mathf.Max(0, tall - seen); void Slide() => view.anchoredPosition = new Vector2(0, down); Slide(); bool turn = false; yield return null;
                while (!UI.Cancel && !UI.Confirm && !UI.MapKey)
                {
                    if (local && (UI.Turn != 0 || TestTurn)) { TestTurn = false; turn = true; break; } if (goal) ((RectTransform)goal).sizeDelta = Vector2.one * (64 + Mathf.Sin(Time.unscaledTime * 5) * 5);
                    if (over > 0) { down = Mathf.Clamp(down - Input.GetAxisRaw("Vertical") * 900 * Time.unscaledDeltaTime - Input.mouseScrollDelta.y * 70, 0, over); Slide(); } yield return null; if (!pg) yield break;
                }
                Sound.Play("page", .5f); if (turn) yield return null; if (pg) UnityEngine.Object.Destroy(pg.gameObject); if (!turn) yield break; World = !World;   // the old page stays until the new one is there, or the world flashes through for a frame
            }
        }
        static RectTransform sheet; static float tall, seen, down;
        /// The picture in its wooden frame. A tall place fills the width and scrolls, so its names stay readable.
        static RectTransform Framed(RectTransform pg, string art, float w, float h)
        {
            const float High = 880; tall = h; seen = Mathf.Min(h, High); var at = new Rect(60 + (1310 - w) / 2, 136, w, seen); var frame = UI.Node("View", pg); UI.Put(frame, at); frame.gameObject.AddComponent<RectMask2D>(); var r = UI.Node("Ground", frame); UI.Put(r, new Rect(0, 0, w, h)); var im = r.gameObject.AddComponent<RawImage>(); im.texture = Atlas.Art(art); im.raycastTarget = false; UI.Block(pg, new Rect(at.x - 20, at.y - 20, at.width + 40, at.height + 40), Color.white, "frame", 40); return sheet = r;
        }
        /// Finds room for a name beside its mark. One that fits nowhere is left out.
        static bool Settle(TMP_Text t, Vector2 v, Vector2 room, List<Rect> taken, bool centred)
        {
            var q = t.rectTransform; float tw = q.sizeDelta.x, th = q.sizeDelta.y; foreach (var off in (centred ? new[] { Vector2.zero } : new Vector2[0]).Concat(new[] { new Vector2(tw / 2 + 13, 0), new Vector2(-tw / 2 - 13, 0), new Vector2(0, 26), new Vector2(0, -26), new Vector2(tw / 2 + 10, 22), new Vector2(tw / 2 + 10, -22), new Vector2(-tw / 2 - 10, 22), new Vector2(-tw / 2 - 10, -22), new Vector2(0, 48), new Vector2(0, -48), new Vector2(0, 74), new Vector2(0, -74), new Vector2(60, 60), new Vector2(60, -60) }))
            { var c = v + off; var b = new Rect(c.x - tw / 2, c.y - th / 2, tw, th); if (b.xMin < 12 || b.xMax > room.x - 12 || b.yMin < 12 || b.yMax > room.y - 12 || taken.Any(x => x.Overlaps(b))) continue; taken.Add(b); q.anchoredPosition = c; if (t.fontSize < 24) { var back = Mark(q.parent); back.sprite = UI.Skin("bar", 12); back.type = Image.Type.Sliced; back.color = new Color(.97f, .91f, .77f, .9f); back.rectTransform.anchoredPosition = c; back.rectTransform.sizeDelta = new Vector2(tw + 8, th); back.transform.SetSiblingIndex(t.transform.GetSiblingIndex()); } return true; }
            t.gameObject.SetActive(false); return false;
        }
        /// The room a quest pin takes up, so no name ends up under it.
        static Rect Pinned(Vector2 v) => new Rect(v.x - 25, v.y - 2, 50, 66);
        static void Heading(RectTransform pg, string text) { var t = UI.Title(pg, text, 50, new Rect(74, 40, 1000, 72)); UI.Shadow(t); }
        static void Area(RectTransform pg, string scene)
        {
            var m = Atlas.Of(scene); Heading(pg, Atlas.Name(scene)); float k = Mathf.Min(1290 / m.w, 880 * 1.9f / m.h), w = m.w * k, h = m.h * k; var r = Framed(pg, scene, w, h); Vector2 At(Vector3 p) => Vector2.Scale(Uv(m, p), new Vector2(w, h));
            if (Guide.Zone != null)
            {   // the ground to search is washed with colour, only where you can walk
                var lo = At(Guide.Zone.pos + Guide.Zone.size / 2); var hi = At(Guide.Zone.pos - Guide.Zone.size / 2); lo = Vector2.Max(lo, Vector2.zero); hi = Vector2.Min(hi, new Vector2(w, h)); var z = UI.Node("Search", r); z.anchorMin = z.anchorMax = z.pivot = Vector2.zero; z.anchoredPosition = lo; z.sizeDelta = hi - lo; var im = z.gameObject.AddComponent<RawImage>(); im.texture = Atlas.Art(scene + " walk"); im.color = new Color(.86f, .3f, .12f, .3f); im.uvRect = new Rect(lo.x / w, lo.y / h, (hi.x - lo.x) / w, (hi.y - lo.y) / h); im.raycastTarget = false;
            }
            for (float d = 4; d < Guide.Length - 2; d += 4.5f) { var v = At(Guide.Along(d, out var dir)); Place(Mark(r), v, Step, 19, Turn(dir)); }
            var l = new List<(Vector3 at, string s, float size)>(); Gather(l); foreach (var f in l) Place(Mark(r), At(f.at), f.s, f.size * 1.3f);
            var taken = l.Select(f => { var v = At(f.at); return new Rect(v.x - 13, v.y - 13, 26, 26); }).ToList(); if (Guide.Target.HasValue) taken.Add(Pinned(At(Guide.Target.Value))); { var v = At(PlayerController.I.transform.position); taken.Add(new Rect(v.x - 19, v.y - 19, 38, 38)); } var ways = Atlas.I.spots.Where(o => o.kind == "way" && o.scene == scene).ToList(); var room = new Vector2(w, h);
            foreach (var o in ways.Where(o => o.id != "Interiors")) Settle(Name(r, "To " + Atlas.Name(o.id).Replace("The ", "the "), 27, Green, true), At(o.pos), room, taken, false);
            if (Game.I.Zone && Game.I.Zone.outdoors) foreach (var o in UnityEngine.Object.FindObjectsOfType<Place>()) if (!string.IsNullOrEmpty(o.title)) Settle(Name(r, o.title, 31, Red, true), At(o.transform.position), room, taken, true);
            foreach (var o in ways.Where(o => o.id == "Interiors")) { string t = System.Text.RegularExpressions.Regex.Replace(o.label, "^Enter (the )?", ""); if (t.Length > 0) Settle(Name(r, char.ToUpper(t[0]) + t.Substring(1), 20, Brown, false), At(o.pos), room, taken, false); }
            if (Guide.Target.HasValue) { var g = Mark(r); g.name = "Goal"; Place(g, At(Guide.Target.Value), Guide.Sign, 64); } var pl = PlayerController.I; Place(Mark(r), At(pl.transform.position), You, 54, Turn(pl.Hero.Facing)); down = Mathf.Clamp(h - At(pl.transform.position).y - seen / 2, 0, h - seen);
        }
        /// All the areas on one sheet, with the roads and the crossing between them.
        static void Country(RectTransform pg, string scene)
        {
            var m = Atlas.Of("World"); Heading(pg, "The Halewick Coast"); float k = Mathf.Min(1290 / m.w, 880 * 1.55f / m.h), w = m.w * k, h = m.h * k; var r = Framed(pg, "World", w, h); Vector2 At(Vector3 p) => Vector2.Scale(Uv(m, p), new Vector2(w, h)); Vector3 Out(Atlas.Spot o) { var s = Atlas.Of(o.scene); return o.pos + new Vector3(s.ox, 0, s.oz); } var taken = new List<Rect>(); var room = new Vector2(w, h); var st = Game.I.State;
            var ways = Atlas.I.spots.Where(o => o.kind == "way" && o.id != "Interiors" && o.scene != "Interiors").ToList(); var from = ways.FirstOrDefault(o => o.scene == "game" && o.id == "Saltcove"); var to = ways.FirstOrDefault(o => o.scene == "Saltcove" && o.id == "game");
            if (from != null && to != null) { Vector2 a = At(Out(from)), b = At(Out(to)), mid = (a + b) / 2 + Vector2.down * h * .03f; float len = (b - a).magnitude; for (float d = 8; d < len - 4; d += 15) { float t = d / len; Place(Mark(r), Vector2.Lerp(Vector2.Lerp(a, mid, t), Vector2.Lerp(mid, b, t), t), Bead, 10); } var n = Name(r, "By boat", 20, Brown, false); n.rectTransform.anchoredPosition = mid + Vector2.down * 20; }
            var want = Guide.Wanted(st, out _).Select(o => Abroad(o.scene, o.pos, out var q) ? (Vector3?)q : null).FirstOrDefault(q => q.HasValue); if (want.HasValue) taken.Add(Pinned(At(want.Value)));
            foreach (var o in ways.Where(o => !string.IsNullOrEmpty(o.needs) && !st.Done(o.needs))) { var v = At(Out(o)); Place(Mark(r), v, Lock, 34); var n = Name(r, "Closed", 20, Red, false); Settle(n, v, room, taken, false); }
            foreach (var s in Atlas.I.sheets.Where(s => s.scene != "World")) { var v = At(new Vector3(s.x + s.w / 2 + s.ox, 0, s.z + s.h * (s.scene == "game" ? .2f : s.scene == "Whisperwood" ? .56f : s.scene == "Greenhollow" ? .37f : .5f) + s.oz)); Settle(Name(r, Atlas.Name(s.scene), 34, Red, true), v, room, taken, true); }
            var dig = Atlas.I.spots.FirstOrDefault(o => o.kind == "cache" && o.id == st.hunt); if (dig != null) Place(Mark(r), At(Out(dig)), "m_dig", 36);
            if (want.HasValue) { var g = Mark(r); g.name = "Goal"; Place(g, At(want.Value), Guide.Kind, 64); }
            var pl = PlayerController.I; down = 0; if (Abroad(scene, pl.transform.position, out var me)) { Place(Mark(r), At(me), You, 54, Turn(pl.Hero.Facing)); down = Mathf.Clamp(h - At(me).y - seen / 2, 0, h - seen); }
        }
        /// What there is to do in the country, once you have come across it.
        static readonly (string mark, string name)[] Sights = { ("m_camp", "Camp"), ("m_nest", "Nest"), ("m_trial", "Stone trial"), ("m_rescue", "Traveller"), ("m_shrine", "Shrine"), ("m_fire", "Campfire"), ("m_fish", "Fishing"), ("m_board", "Notices"), ("m_dice", "Dice"), ("m_range", "Archery"), ("m_music", "Musician"), ("m_dig", "Dig here") };
        static void Side(RectTransform pg, bool local)
        {
            if (local) { string[] n = { "This area", "The whole country" }; float x = 1060; UI.Key(pg, UI.K("A", "LB"), new Rect(x - 330, 58, UI.Pad ? 54 : 42, 40), 22); for (int i = 0; i < 2; i++) { bool on = World == (i == 1); var t = UI.Label(pg, n[i], 27, new Rect(x - 270 + i * 160, 58, 260, 40), TextAlignmentOptions.TopLeft, on ? UI.Gold : new Color(.75f, .7f, .64f)); UI.Shadow(t); } UI.Key(pg, UI.K("D", "RB"), new Rect(x + 128, 58, UI.Pad ? 54 : 42, 40), 22); }
            var side = UI.Panel(pg, new Rect(1420, 136, 430, 880)); string body = UI.Objective(out string head); UI.Title(side, "Following", 32, new Rect(44, 40, 350, 46)); UI.Divider(side, 40, 84, 350); float y = 112; void Line(string s, float size, Color c) { if (s.Length == 0) return; var t = UI.Label(side, s, size, new Rect(44, y, 350, 200), TextAlignmentOptions.TopLeft, c); y += t.GetPreferredValues(s, 350, 0).y + 6; } Line(head, 28, UI.Gold); Line(body, 26, UI.Cream); Line(Guide.Hint, 24, Blue); UI.Title(side, "On the map", 32, new Rect(44, 330, 350, 46)); UI.Divider(side, 40, 374, 350);
            var rows = World ? new[] { (You, "You"), (Guide.Kind, "Your quest leads here"), (Bead, "By boat"), (Lock, "Closed for now") } : new[] { (You, "You"), (Guide.Sign, "Your quest leads here"), ("m_main", "Someone needs you"), ("m_side", "Someone could use a hand"), ("m_turn", "Someone awaits your news"), (Road, "Road to another area"), (Door, "Door"), (Ferry, "Rowing boat") };
            var here = new List<(Vector3 at, string s, float size)>(); if (!World) Gather(here); var shownRows = rows.Where((r, i) => World || i < 2 || here.Any(h => h.s == r.Item1)).ToList(); y = 396;
            void Row(string icon, string text, float x, float size, float font) { var m = Mark(side); m.rectTransform.anchorMin = m.rectTransform.anchorMax = new Vector2(0, 1); Place(m, new Vector2(x + 18, -y - 16), icon, size); m.rectTransform.pivot = Vector2.one / 2; UI.Label(side, text, font, new Rect(x + 42, y + (font > 22 ? 0 : 3), 310, 36)); }
            foreach (var r in shownRows) { Row(r.Item1, r.Item2, 44, 36, 24); y += 35; } if (!World) { y += 6; var fun = Sights.Where(q => here.Any(h => h.s == q.mark)).ToList(); for (int i = 0; i < fun.Count; i++) { Row(fun[i].mark, fun[i].name, i % 2 == 0 ? 44 : 220, 30, 21); if (i % 2 == 1 || i == fun.Count - 1) y += 32; } }
            y = Mathf.Max(718, y + 8); UI.Label(side, (y < 750 ? "Choose which quest to follow under Quests in the menu.\n" : "") + (tall > seen ? UI.K("Up and Down", "Left stick") + "  Scroll\n" : "") + UI.K("M or Esc", "B") + "  Close", 21, new Rect(44, y, 345, 120), TextAlignmentOptions.TopLeft, UI.Dim);
        }
    }
}
