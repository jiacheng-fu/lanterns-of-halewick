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
        static readonly List<(string name, string text, string go)> notes = new List<(string, string, string)>();
        static void Gather(List<(Vector3 at, string s, float size)> l)
        {
            void Note(Vector3 at, string mark, float size, string name, string text, string go = null) { l.Add((at, mark, size)); notes.Add((name, text, go)); }
            l.Clear(); notes.Clear(); roads.Clear(); string scene = SceneManager.GetActiveScene().name; var s = Game.I.State; foreach (var w in Atlas.I.spots) if (w.scene == scene && w.kind == "way" && Passage.Here(w, s)) { if (w.id != "Interiors") roads.Add((w.pos, Atlas.Name(w.id))); bool shut = !string.IsNullOrEmpty(w.needs) && !s.Done(w.needs), sea = scene == "game" && w.id == "Saltcove" || scene == "Saltcove" && w.id == "game" || Passage.Water(w); string to = Atlas.Name(w.id).Replace("The ", "the "); if (w.id == "Interiors") Note(w.pos, Door, 19, Doorway(w.label), "A door you can go in by."); else Note(w.pos, shut ? Lock : Road, 27, (sea ? "Boat to " : "Road to ") + to, shut ? "Closed for now. It opens after \"" + GameData.Quest(w.needs).title + "\"." : Passage.Water(w) ? "Row there in your own boat." : sea ? "Captain Wren's boat takes you across." : "Follow it to leave this area."); }
            var b = UnityEngine.Object.FindObjectOfType<Boat>(); if (b && !b.Sailing) Note(b.transform.position, Ferry, 25, "Rowing boat", "Yours to take out on the bay whenever you like.");
            foreach (var o in Atlas.I.spots) if (o.kind == "boss" && o.scene == scene && Echo.Waiting(o.id)) Note(o.pos, "m_echo", 30, "The shadow of " + Echo.Name(o.id), "As strong as you are. It leaves things a forge needs.");
            foreach (var a in Attraction.All) { string k = a.Badge; if (a is Waylight w) { if (w.Lit || w.Seen) Note(a.Position, k, w.Lit ? 28 : 23, w.title, w.Lit ? "A waylight you have lit." : Dark, w.Lit ? w.id : null); continue; } if (k != null && (a.Seen || k == "m_dig")) { var q = Sights.FirstOrDefault(o => o.mark == k); Note(a.Position, k, k == "m_dig" ? 30 : a.Waiting ? 23 : 17, q.name ?? "Something", (q.text ?? "") + (a.Waiting ? "" : " Nothing more here today.")); } }
            foreach (var n in UnityEngine.Object.FindObjectsOfType<Npc>()) { if (s.party.Any(m => m.id == n.id)) continue; string k = n.Mark; if (k == null) continue; var o = GameData.Quests.FirstOrDefault(q => q.giver == n.id && s.Available(q)); Note(n.transform.position, k, 27, n.Def.name, k == "m_turn" || o == null ? "Is waiting to hear from you." : (o.main ? "Needs you: " : "Could use a hand: ") + o.title); }
        }
        static string Doorway(string label) { string t = System.Text.RegularExpressions.Regex.Replace(label ?? "", "^Enter (the )?", ""); return t.Length > 0 ? char.ToUpper(t[0]) + t.Substring(1) : "Door"; }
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

        // A mark that can be asked about, and a name that keeps its distance from its mark however far in you look.
        class Spot { public Vector2 v; public float up; public string name, text, go; public Vector3? at; } class Tag { public RectTransform r; public Vector2 v, off; public bool late, small; }
        static readonly List<Spot> spots = new List<Spot>(); static readonly List<Tag> tags = new List<Tag>(); static float zoom = 1; static Vector2 pan; static RectTransform frame, card; static Spot told; public static Vector2? TestPoint; public static float TestZoom; public static bool TestClick; public static string Told => told?.name; public static float Zoom => zoom;
        static void Ask(Vector2 v, string name, string text, Vector3? at = null, float up = 0, string go = null) => spots.Add(new Spot { v = v, name = name, text = text, at = at, up = up, go = go });
        const string Dark = "A dark waylight. Light it, and you can come back here from anywhere."; /// Set to open the map on the whole country.
        public static bool Abroad0;
        const float Closest = 3.6f; static float Furthest => Mathf.Min(1, seen / tall);
        /// Puts the sheet where it was dragged to, without ever losing its edge inside the frame. Marks and names keep their size.
        static void Fit()
        {
            zoom = Mathf.Clamp(zoom, Furthest, Closest); float W = frame.sizeDelta.x, H = seen; var s = sheet.sizeDelta * zoom; pan.x = s.x <= W ? (W - s.x) / 2 : Mathf.Clamp(pan.x, W - s.x, 0); pan.y = s.y <= H ? (s.y - H) / 2 : Mathf.Clamp(pan.y, 0, s.y - H); sheet.localScale = new Vector3(zoom, zoom, 1); sheet.anchoredPosition = pan;
            float g = Mathf.Pow(zoom, .16f) / zoom; foreach (Transform c in sheet) if (c.name != "Search") c.localScale = new Vector3(g, g, 1); foreach (var t in tags) { t.r.anchoredPosition = t.v + t.off * g; bool on = t.late ? zoom > 1.7f : !t.small || zoom > .8f; if (t.r.gameObject.activeSelf != on) t.r.gameObject.SetActive(on); }
        }
        static void Closer(Vector2 at, float times) { float was = zoom; zoom = Mathf.Clamp(zoom * times, Furthest, Closest); pan = at - (at - pan) * (zoom / was); Fit(); }
        static Vector2 OnFrame(Vector2 v) => pan + new Vector2(v.x, v.y - sheet.sizeDelta.y) * zoom;
        static Spot Under(Vector2 p) { Spot best = null; float near = 27; foreach (var s in spots) { float d = (OnFrame(s.v) + Vector2.up * s.up - p).magnitude; if (d < near) { near = d; best = s; } } return best; }
        /// A slip of paper beside the mark: what it is, and what a click does.
        static void Tell(RectTransform pg, Spot s)
        {
            if (told == s && (s == null || card)) { if (card) Beside(); return; } told = s; if (card) UnityEngine.Object.Destroy(card.gameObject); card = null; if (s == null) return;
            card = UI.Node("Card", pg); UI.Put(card, new Rect(0, 0, 380, 100)); var inside = UI.Panel(card, new Rect(0, 0, 380, 100)); var t = UI.Title(inside, s.name, 27, new Rect(28, 20, 326, 100)); float y = 24 + t.GetPreferredValues(s.name, 326, 0).y; if (s.text.Length > 0) { var b = UI.Label(inside, s.text, 23, new Rect(28, y, 326, 200)); y += b.GetPreferredValues(s.text, 326, 0).y + 4; }
            if (s.go != null) { UI.Label(inside, (UI.Pad ? "A" : "Click") + "  Travel here", 22, new Rect(28, y + 2, 330, 30), TextAlignmentOptions.TopLeft, UI.Gold); y += 34; }
            else if (s.at.HasValue && !World) { bool mine = Guide.Pin.HasValue && (Guide.Pin.Value.at - s.at.Value).sqrMagnitude < 1; UI.Label(inside, (UI.Pad ? "A" : "Click") + (mine ? "  Take the marker away" : "  Mark it and follow the way"), 20, new Rect(28, y + 2, 330, 30), TextAlignmentOptions.TopLeft, UI.Dim); y += 32; } card.sizeDelta = new Vector2(380, y + 20); ((RectTransform)inside.parent).sizeDelta = new Vector2(406, y + 48); Beside();
        }
        static void Beside()
        {
            var p = OnFrame(told.v) + Vector2.up * told.up; var o = frame.anchoredPosition; float W = frame.sizeDelta.x, w = card.sizeDelta.x, h = card.sizeDelta.y; float x = p.x + 34 + w > W - 14 ? p.x - 34 - w : p.x + 34, y = Mathf.Clamp(p.y + h / 2, h - seen + 16, -16); card.anchoredPosition = o + new Vector2(Mathf.Max(14, x), y);
        }
        /// Marks a place to walk to, or takes the mark away when it is there already.
        static bool Follow(Vector3 at, string name) { string scene = SceneManager.GetActiveScene().name; if (Guide.Pin.HasValue && (Guide.Pin.Value.at - at).sqrMagnitude < 1) { Guide.Pin = null; Sound.Play("cancel", .5f); } else { Guide.Pin = (scene, at, name); Sound.Play("confirm", .6f); } Guide.Plan(); return true; }
        /// Any open ground will do, as long as your feet can get there.
        static bool Ground(Vector2 p, string scene, out Vector3 at)
        {
            var m = Atlas.Of(scene); var q = (p - pan) / zoom; at = new Vector3(m.x + m.w - q.x / sheet.sizeDelta.x * m.w, 200, m.z + -q.y / sheet.sizeDelta.y * m.h); if (!Physics.Raycast(at, Vector3.down, out var h, 400, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) return false; if (!UnityEngine.AI.NavMesh.SamplePosition(h.point, out var n, 5, UnityEngine.AI.NavMesh.AllAreas)) return false; at = n.position; return Zone.Reachable(PlayerController.I.transform.position, at);
        }
        public static IEnumerator Full()
        {
            string scene = SceneManager.GetActiveScene().name; Sound.Play("page", .6f); Guide.Plan(); bool local = Atlas.Of(scene) != null; World = !local || Abroad0; Abroad0 = false; if (!local && Atlas.Of("World") == null) { UI.Toast("There is no map in here", "t_map"); yield break; } bool keep = false; Vector2 held = default; float heldZoom = 1;
            while (true)
            {
                var pg = UI.Page("Map"); UI.Backdrop(pg, .84f); told = null; card = null; if (World) Country(pg, scene); else Area(pg, scene); Side(pg, local); var goals = pg.GetComponentsInChildren<Transform>().Where(x => x.name == "Goal").Select(x => (RectTransform)x).ToList(); var canvas = pg.GetComponentInParent<Canvas>();
                if (keep) { zoom = heldZoom; pan = held; } else { zoom = 1; pan = new Vector2(0, down); } Fit(); keep = false; bool turn = false; Image aim = null; Vector2? grab = null; Vector2 from = default; bool moved = false; yield return null;
                while (!UI.Cancel && !UI.MapKey)
                {
                    var cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera; float dt = Time.unscaledDeltaTime; Vector2 mouse = Input.mousePosition; RectTransformUtility.ScreenPointToLocalPointInRectangle(frame, mouse, cam, out var p); bool over = RectTransformUtility.RectangleContainsScreenPoint(frame, mouse, cam); var middle = new Vector2(frame.sizeDelta.x, -seen) / 2; if (UI.Pad) { p = middle; over = true; } if (TestPoint.HasValue) { p = TestPoint.Value; over = true; }
                    bool tab = false; if (Input.GetMouseButtonDown(0)) for (int i = 0; i < 2; i++) { var b = pg.Find("Tab" + i); if (b && World != (i == 1) && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)b, mouse, cam)) tab = true; }
                    if (local && (tab || UI.Page2 != 0 || Input.GetKeyDown(KeyCode.Tab) || TestTurn)) { TestTurn = false; turn = true; break; } foreach (var g in goals) if (g) g.sizeDelta = Vector2.one * (64 + Mathf.Sin(Time.unscaledTime * 5) * 5);
                    if (UI.Pad && !aim) { aim = UI.Block(pg, new Rect(frame.anchoredPosition.x + middle.x - 22, -frame.anchoredPosition.y - middle.y - 22, 44, 44), new Color(1, .95f, .8f, .9f), "slot", 20); } if (aim) aim.enabled = UI.Pad;
                    float wheel = Input.mouseScrollDelta.y + TestZoom; TestZoom = 0; if (wheel != 0 && over) Closer(p, Mathf.Pow(1.18f, Mathf.Clamp(wheel, -6, 6))); float keys = (Input.GetKey(KeyCode.Equals) || Input.GetKey(KeyCode.KeypadPlus) || Pads.Held(KeyCode.JoystickButton3) ? 1 : 0) - (Input.GetKey(KeyCode.Minus) || Input.GetKey(KeyCode.KeypadMinus) || Pads.Held(KeyCode.JoystickButton2) ? 1 : 0); if (keys != 0) Closer(middle, Mathf.Exp(keys * dt * 1.6f));
                    var push = new Vector2(Pads.Axis("Horizontal"), Pads.Axis("Vertical")); if (push.magnitude > .25f) { pan -= push * 900 * dt; Fit(); }
                    if (Input.GetMouseButtonDown(0) && over && !UI.Pad) { grab = p; from = pan; moved = false; } if (grab.HasValue && Input.GetMouseButton(0)) { if ((p - grab.Value).magnitude > 7) moved = true; if (moved) { pan = from + p - grab.Value; Fit(); } } bool click = grab.HasValue && Input.GetMouseButtonUp(0) && !moved; if (Input.GetMouseButtonUp(0)) grab = null; click |= UI.Confirm || TestClick; TestClick = false;
                    var s = over && !moved ? Under(p) : null; Tell(pg, s); if (grab == null) moved = false;
                    if (click && over && s != null && s.go != null)
                    {
                        string go = s.go; grab = null; yield return null; if (Game.I.Fighting || Boat.Current) { UI.Toast(Boat.Current ? "Step ashore first" : "Not in the middle of a fight", "m_light"); Sound.Play("cancel", .5f); continue; }
                        yield return UI.Choose(new[] { new Option("Travel to " + s.name), new Option("Stay here") }, new Rect(600, 470, 720, 130)); if (UI.Choice != 0) continue; Sound.Play("spell", .6f); if (pg) UnityEngine.Object.Destroy(pg.gameObject); Game.I.Travel(Atlas.I.spots.First(o => o.kind == "light" && o.id == go).scene, "At_" + go); yield break;
                    }
                    if (click && over && !World) { if (s != null && s.at.HasValue) keep = Follow(s.at.Value, s.name); else if (s == null) { if (Ground(p, scene, out var spot)) keep = Follow(spot, "Your marker"); else { UI.Toast("You can't walk there", "t_map"); Sound.Play("cancel", .4f); } } if (keep) { held = pan; heldZoom = zoom; break; } }
                    yield return null; if (!pg) yield break;
                }
                if (!keep) Sound.Play("page", .5f); yield return null; if (pg) UnityEngine.Object.Destroy(pg.gameObject); if (!turn && !keep) yield break; if (turn) World = !World;   // the old page stays until the new one is there, or the world flashes through for a frame
            }
        }
        static RectTransform sheet; static float tall, seen, down;
        /// The picture in its wooden frame. A tall place fills the width and scrolls, so its names stay readable.
        static RectTransform Framed(RectTransform pg, string art, float w, float h)
        {
            const float High = 880; tall = h; seen = Mathf.Min(h, High); var at = new Rect(60 + (1310 - w) / 2, 136, w, seen); spots.Clear(); tags.Clear(); frame = UI.Node("View", pg); UI.Put(frame, at); var under = frame.gameObject.AddComponent<Image>(); under.color = new Color(.86f, .78f, .6f); under.raycastTarget = false; frame.gameObject.AddComponent<RectMask2D>(); var r = UI.Node("Ground", frame); UI.Put(r, new Rect(0, 0, w, h)); var im = r.gameObject.AddComponent<RawImage>(); im.texture = Atlas.Art(art); im.raycastTarget = false; UI.Block(pg, new Rect(at.x - 20, at.y - 20, at.width + 40, at.height + 40), Color.white, "frame", 40); return sheet = r;
        }
        /// Finds room for a name beside its mark. One that fits nowhere is left out.
        static bool Settle(TMP_Text t, Vector2 v, Vector2 room, List<Rect> taken, bool centred)
        {
            var q = t.rectTransform; float tw = q.sizeDelta.x, th = q.sizeDelta.y; foreach (var off in (centred ? new[] { Vector2.zero } : new Vector2[0]).Concat(new[] { new Vector2(tw / 2 + 13, 0), new Vector2(-tw / 2 - 13, 0), new Vector2(0, 26), new Vector2(0, -26), new Vector2(tw / 2 + 10, 22), new Vector2(tw / 2 + 10, -22), new Vector2(-tw / 2 - 10, 22), new Vector2(-tw / 2 - 10, -22), new Vector2(0, 48), new Vector2(0, -48), new Vector2(0, 74), new Vector2(0, -74), new Vector2(60, 60), new Vector2(60, -60), new Vector2(-tw / 2 - 30, 0) }))
            { var c = v + off; var b = new Rect(c.x - tw / 2, c.y - th / 2, tw, th); if (b.xMin < 12 || b.xMax > room.x - 12 || b.yMin < 12 || b.yMax > room.y - 12 || taken.Any(x => x.Overlaps(b))) continue; taken.Add(b); Keep(off, false); return true; }
            Keep(new Vector2(tw / 2 + 13, 0), true); return false;   // it comes out when you look closer
            void Keep(Vector2 off, bool late) { bool small = t.fontSize < 24; q.anchoredPosition = v + off; tags.Add(new Tag { r = q, v = v, off = off, late = late, small = small }); if (!small) return; var back = Mark(q.parent); back.sprite = UI.Skin("bar", 12); back.type = Image.Type.Sliced; back.color = new Color(.97f, .91f, .77f, .9f); back.rectTransform.anchoredPosition = v + off; back.rectTransform.sizeDelta = new Vector2(tw + 8, th); back.transform.SetSiblingIndex(t.transform.GetSiblingIndex()); tags.Add(new Tag { r = back.rectTransform, v = v, off = off, late = late, small = small }); }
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
            var l = new List<(Vector3 at, string s, float size)>(); Gather(l); for (int i = 0; i < l.Count; i++) { var f = l[i]; Place(Mark(r), At(f.at), f.s, f.size * 1.3f); Ask(At(f.at), notes[i].name, notes[i].text, f.at, 0, notes[i].go); }
            var taken = l.Select(f => { var v = At(f.at); return new Rect(v.x - 13, v.y - 13, 26, 26); }).ToList(); if (Guide.Quest.HasValue) taken.Add(Pinned(At(Guide.Quest.Value))); { var v = At(PlayerController.I.transform.position); taken.Add(new Rect(v.x - 19, v.y - 19, 38, 38)); } var ways = Atlas.I.spots.Where(o => o.kind == "way" && o.scene == scene && Passage.Here(o, Game.I.State)).ToList(); var room = new Vector2(w, h);
            foreach (var o in ways.Where(o => o.id != "Interiors")) Settle(Name(r, "To " + Atlas.Name(o.id).Replace("The ", "the "), 27, Green, true), At(o.pos), room, taken, false);
            if (Game.I.Zone && Game.I.Zone.outdoors) foreach (var o in UnityEngine.Object.FindObjectsOfType<Place>()) if (!string.IsNullOrEmpty(o.title)) Settle(Name(r, o.title, 31, Red, true), At(o.transform.position), room, taken, true);
            foreach (var o in ways.Where(o => o.id == "Interiors")) { string t = Doorway(o.label); if (t != "Door") Settle(Name(r, t, 20, Brown, false), At(o.pos), room, taken, false); }
            if (Guide.Quest.HasValue) { var g = Mark(r); g.name = "Goal"; Place(g, At(Guide.Quest.Value), Guide.QuestSign, 64); string goal = UI.Objective(out string quest); Ask(At(Guide.Quest.Value), quest, goal, Guide.Quest.Value, 32); } if (Guide.Pin.HasValue) { var g = Mark(r); g.name = "Goal"; Place(g, At(Guide.Pin.Value.at), "m_goal_mine", 64); Ask(At(Guide.Pin.Value.at), "Your marker", "The arrows lead here first, then back to your quest.", Guide.Pin.Value.at, 32); } var pl = PlayerController.I; Place(Mark(r), At(pl.transform.position), You, 54, Turn(pl.Hero.Facing)); Ask(At(pl.transform.position), "You are here", ""); down = Mathf.Clamp(h - At(pl.transform.position).y - seen / 2, 0, h - seen);
        }
        /// All the areas on one sheet, with the roads and the crossing between them.
        static void Country(RectTransform pg, string scene)
        {
            var m = Atlas.Of("World"); Heading(pg, "The Halewick Coast"); float k = Mathf.Min(1290 / m.w, 880 * 1.55f / m.h), w = m.w * k, h = m.h * k; var r = Framed(pg, "World", w, h); Vector2 At(Vector3 p) => Vector2.Scale(Uv(m, p), new Vector2(w, h)); Vector3 Out(Atlas.Spot o) { var s = Atlas.Of(o.scene); return o.pos + new Vector3(s.ox, 0, s.oz); } var taken = new List<Rect>(); var room = new Vector2(w, h); var st = Game.I.State;
            var ways = Atlas.I.spots.Where(o => o.kind == "way" && o.id != "Interiors" && o.scene != "Interiors").ToList(); foreach (var port in new[] { "Saltcove", "Hollin" }) { var from = ways.FirstOrDefault(o => o.scene == "game" && o.id == port); var to = ways.FirstOrDefault(o => o.scene == port && o.id == "game"); if (from == null || to == null || port == "Hollin" && !st.Done(from.needs)) continue;
             Vector2 a = At(Out(from)), b = At(Out(to)), mid = (a + b) / 2 + (port == "Saltcove" ? Vector2.down * h * .03f : Vector2.zero); float len = (b - a).magnitude; for (float d = 8; d < len - 4; d += 15) { float t = d / len; Place(Mark(r), Vector2.Lerp(Vector2.Lerp(a, mid, t), Vector2.Lerp(mid, b, t), t), Bead, 10); } var n = Name(r, "By boat", 20, Brown, false); n.rectTransform.anchoredPosition = port == "Saltcove" ? mid + Vector2.down * 20 : (a + b) / 2 + Vector2.right * 44; }
            var want = Guide.Wanted(st, out _).Select(o => Abroad(o.scene, o.pos, out var q) ? (Vector3?)q : null).FirstOrDefault(q => q.HasValue); if (want.HasValue) taken.Add(Pinned(At(want.Value)));
            foreach (var o in ways.Where(o => !string.IsNullOrEmpty(o.needs) && !st.Done(o.needs))) { var v = At(Out(o)); Place(Mark(r), v, Lock, 34); Ask(v, "The way to " + Atlas.Name(o.id).Replace("The ", "the "), "Closed for now. It opens after \"" + GameData.Quest(o.needs).title + "\"."); var n = Name(r, "Closed", 20, Red, false); Settle(n, v, room, taken, false); }
            foreach (var o in Atlas.I.spots.Where(o => o.kind == "light" && (Waylight.IsLit(o.id) || st.Flag("seen_" + o.id)))) { var v = At(Out(o)); bool lit = Waylight.IsLit(o.id); Place(Mark(r), v, lit ? "m_light" : "m_light0", lit ? 36 : 28); Ask(v, o.label, lit ? Atlas.Name(o.scene) : Dark, null, 0, lit ? o.id : null); taken.Add(new Rect(v.x - 18, v.y - 18, 36, 36)); }
            foreach (var s in Atlas.I.sheets.Where(s => s.scene != "World")) { var v = At(new Vector3(s.x + s.w / 2 + s.ox, 0, s.z + s.h * (s.scene == "game" ? .2f : s.scene == "Whisperwood" ? .56f : s.scene == "Greenhollow" ? .37f : .5f) + s.oz)); Settle(Name(r, Atlas.Name(s.scene), 34, Red, true), v, room, taken, true); Ask(v, Atlas.Name(s.scene), Lands.FirstOrDefault(q => q.scene == s.scene).text ?? ""); }
            foreach (var o in Atlas.I.spots.Where(o => o.kind == "boss" && Echo.Waiting(o.id))) { var v = At(Out(o)); Place(Mark(r), v, "m_echo", 32); Ask(v, "The shadow of " + Echo.Name(o.id), Atlas.Name(o.scene) + ". As strong as you are."); }
            var dig = Atlas.I.spots.FirstOrDefault(o => o.kind == "cache" && o.id == st.hunt); if (dig != null) { Place(Mark(r), At(Out(dig)), "m_dig", 36); Ask(At(Out(dig)), "Dig here", "Your torn map ends at this cross."); }
            if (want.HasValue) { var g = Mark(r); g.name = "Goal"; Place(g, At(want.Value), Guide.Kind, 64); string goal = UI.Objective(out string quest); Ask(At(want.Value), quest, goal, null, 32); }
            var pl = PlayerController.I; down = 0; if (Abroad(scene, pl.transform.position, out var me)) { Place(Mark(r), At(me), You, 54, Turn(pl.Hero.Facing)); Ask(At(me), "You are here", ""); down = Mathf.Clamp(h - At(me).y - seen / 2, 0, h - seen); }
        }
        /// What there is to do in the country, once you have come across it.
        static readonly (string mark, string name, string text)[] Sights = { ("m_light", "Waylight", "Travel here from anywhere."), ("m_light0", "Dark waylight", "Light it to travel here later."), ("m_drill", "Straw man", "Practise fighting. It cannot hurt you."), ("m_camp", "Camp", "Raiders round a fire, with a strongbox to win."), ("m_nest", "Nest", "A brood and its mother. Break it for a reward."), ("m_trial", "Stone trial", "Three waves against the clock."), ("m_rescue", "Traveller", "Somebody on the road in trouble."), ("m_shrine", "Shrine", "Light a candle for a blessing."), ("m_fire", "Campfire", "Cook a meal, or rest till evening."), ("m_fish", "Fishing", "A good place to cast a line."), ("m_board", "Notices", "Paid work, posted fresh every day."), ("m_dice", "Dice", "A game of Three Lanterns for gold."), ("m_range", "Archery", "Five arrows at the butts."), ("m_music", "Musician", "Ask for a tune."), ("m_dig", "Dig here", "Your torn map ends at this cross.") };
        static readonly (string scene, string text)[] Lands = new[] { ("game", "The old harbour town, where the boats come in and most stories start."), ("Whisperwood", "Dark woods west of the port. Goblins on the roads, ruins at the far end."), ("Greenhollow", "Orchards and barley to the north, round the village of Applewick."), ("Saltcove", "Fishing beaches across the bay. Captain Wren sails there."), ("Frostpeak", "The high snows. Bring a warm coat and a strong party."), ("Suncleft", "Red desert and the walled town of Amberwell."), ("Fenmere", "A lake of reeds, with the village of Heronwade on its posts.") }.Concat(Land.All.Select(l => (l.Id, l.About))).ToArray();
        static void Side(RectTransform pg, bool local)
        {
            if (local) { string[] n = { "This area", "The whole country" }; float x = 1060; UI.Key(pg, UI.K("Q", "LB"), new Rect(x - 330, 58, UI.Pad ? 54 : 42, 40), 22); for (int i = 0; i < 2; i++) { bool on = World == (i == 1); var t = UI.Label(pg, n[i], 27, new Rect(x - 270 + i * 160, 58, 260, 40), TextAlignmentOptions.TopLeft, on ? UI.Gold : new Color(.75f, .7f, .64f)); UI.Shadow(t); var hit = UI.Node("Tab" + i, pg); UI.Put(hit, new Rect(x - 280 + i * 160, 50, i == 0 ? 150 : 225, 54)); } UI.Key(pg, UI.K("R", "RB"), new Rect(x + 128, 58, UI.Pad ? 54 : 42, 40), 22); }
            var side = UI.Panel(pg, new Rect(1420, 136, 430, 880)); string body = UI.Objective(out string head); UI.Title(side, "Following", 32, new Rect(44, 40, 350, 46)); UI.Divider(side, 40, 84, 350); float y = 112; void Line(string s, float size, Color c) { if (s.Length == 0) return; var t = UI.Label(side, s, size, new Rect(44, y, 350, 200), TextAlignmentOptions.TopLeft, c); y += t.GetPreferredValues(s, 350, 0).y + 6; } Line(head, 28, UI.Gold); Line(body, 26, UI.Cream); Line(Guide.Hint, 24, Blue); float half = Mathf.Clamp(y + 26, 250, 330); UI.Title(side, "On the map", 32, new Rect(44, half, 350, 46)); UI.Divider(side, 40, half + 44, 350);
            var rows = World ? new[] { (You, "You"), (Guide.Kind, "Your quest leads here"), ("m_light", "Waylight: click to travel"), ("m_light0", "Waylight, not lit yet"), (Bead, "By boat"), (Lock, "Closed for now") } : new[] { (You, "You"), (Guide.Sign, "Your quest leads here"), ("m_main", "Someone needs you"), ("m_side", "Someone could use a hand"), ("m_turn", "Someone awaits your news"), (Road, "Road to another area"), (Door, "Door"), (Ferry, "Rowing boat") };
            var here = new List<(Vector3 at, string s, float size)>(); if (!World) Gather(here); var shownRows = rows.Where((r, i) => World || i < 2 || here.Any(h => h.s == r.Item1)).ToList(); y = half + 66;
            void Row(string icon, string text, float x, float size, float font) { var m = Mark(side); m.rectTransform.anchorMin = m.rectTransform.anchorMax = new Vector2(0, 1); Place(m, new Vector2(x + 18, -y - 16), icon, size); m.rectTransform.pivot = Vector2.one / 2; UI.Label(side, text, font, new Rect(x + 42, y + (font > 22 ? 0 : 3), 310, 36)); }
            foreach (var r in shownRows) { Row(r.Item1, r.Item2, 44, 36, 24); y += 35; } if (!World) { y += 6; var fun = Sights.Where(q => here.Any(h => h.s == q.mark)).ToList(); for (int i = 0; i < fun.Count; i++) { Row(fun[i].mark, fun[i].name, i % 2 == 0 ? 44 : 220, 30, 21); if (i % 2 == 1 || i == fun.Count - 1) y += 32; } }
            y = Mathf.Max(690, y + 6); UI.Label(side, UI.K("Scroll", "Y and X") + "  Look closer or further\n" + UI.K("Drag", "Left stick") + "  Move the map\n" + (World ? "" : UI.K("Click", "A") + "  Mark a place to walk to\n") + (y < 700 ? "Rest on a mark to see what it is.\n" : "") + UI.K("M or Esc", "B") + "  Close", 21, new Rect(44, y, 345, 150), TextAlignmentOptions.TopLeft, UI.Dim);
        }
    }
}
