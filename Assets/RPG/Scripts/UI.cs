using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RPG
{
    public class Option
    {
        public string text, right, icon; public bool on = true, header; public Func<int, string> adjust;   // adjust: left/right changes a value and returns the new text
        public Option(string t, string r = null, bool on = true, string icon = null) { text = t; right = r; this.on = on; this.icon = icon; }
    }

    /// Code-built UI kit shared by dialogue, menus, shops and battle.
    public static class UI
    {
        public static readonly Color Ink = new Color(.055f, .07f, .12f, 1), Gold = new Color(1, .84f, .5f), Cream = new Color(.97f, .94f, .87f), Dim = new Color(.56f, .57f, .64f);
        public static RectTransform Root, Hud, Top; public static int Choice; public static bool TestConfirm; public static int TestPick = -1;
        static int used = -1; static readonly Queue<(string text, string icon)> toasts = new Queue<(string, string)>(); static float toastT;
        static TMP_Text saved, place, clock, tracker, trackHead, prompt, purse, toast, help; static CanvasGroup fade, toastBox; static Image toastIcon; static RectTransform trackBack, promptBack, toastRect; static readonly Dictionary<string, Sprite> art = new Dictionary<string, Sprite>(); static TMP_FontAsset body, head;

        // ---------------------------------------------------------------- input
        static bool Take(bool p) { if (!p || used == Time.frameCount) return false; used = Time.frameCount; return true; }
        static bool Down(params KeyCode[] k) => k.Any(Input.GetKeyDown);
        public static bool Confirm { get { if (TestConfirm && used != Time.frameCount) { TestConfirm = false; return Take(true); } return Take(Down(KeyCode.E, KeyCode.Return, KeyCode.Space, KeyCode.Z, KeyCode.JoystickButton0)); } }
        public static bool Cancel => Take(Down(KeyCode.Escape, KeyCode.X, KeyCode.Backspace, KeyCode.JoystickButton1) || Input.GetMouseButtonDown(1));
        public static bool MapKey => Take(Down(KeyCode.M, KeyCode.JoystickButton6));
        public static bool GuideKey => Take(Down(KeyCode.G, KeyCode.JoystickButton8));
        /// True while the player is using a controller, so hints name the right buttons.
        public static bool Pad; public static string K(string key, string pad) => Pad ? pad : key;
        static void Device() { if (!Input.anyKeyDown) return; Pad = false; for (int i = 0; i < 20 && !Pad; i++) Pad = Input.GetKeyDown(KeyCode.JoystickButton0 + i); }
        static string Help => K("WASD Move    Shift Run    Click Attack    Space Dodge    E Interact    G Show the way    M Map    Tab Menu", "RB Run    X Attack    B Dodge    A Interact    LB Skills    L3 Show the way    Back Map    Start Menu");
        public static bool MenuKey => Take(Down(KeyCode.Tab, KeyCode.Escape, KeyCode.I, KeyCode.JoystickButton7));

        // ---------------------------------------------------------------- art
        public static TMP_FontAsset Body => body ? body : body = Font("AlegreyaSans-Medium"); public static TMP_FontAsset Head => head ? head : head = Font("Cinzel");
        static TMP_FontAsset Font(string n) { var f = Resources.Load<Font>("Fonts/" + n); if (!f) return TMP_Settings.defaultFontAsset; var a = TMP_FontAsset.CreateFontAsset(f, 72, 8, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024); a.name = n; if (TMP_Settings.defaultFontAsset) a.fallbackFontAssetTable = new List<TMP_FontAsset> { TMP_Settings.defaultFontAsset }; return a; }
        public static Sprite Skin(string n, float border = 0)
        { if (art.TryGetValue(n, out var s) && s) return s; var t = Resources.Load<Texture2D>("UI/" + n); if (!t) return null; return art[n] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one / 2, 100, 0, SpriteMeshType.FullRect, Vector4.one * border); }
        public static Sprite Icon(string n)
        { if (string.IsNullOrEmpty(n)) return null; string k = "icon/" + n; if (art.TryGetValue(k, out var s) && s) return s; var t = Resources.Load<Texture2D>("Icons/" + n); if (!t) return null; return art[k] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one / 2, 100, 0, SpriteMeshType.FullRect); }

        // ---------------------------------------------------------------- building blocks
        public static RectTransform Node(string n, Transform p) { var g = new GameObject(n, typeof(RectTransform)); g.transform.SetParent(p, false); return (RectTransform)g.transform; }
        public static void Stretch(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
        /// Places by top-left pixel rect on a 1920x1080 layout.
        public static void Put(RectTransform r, Rect a) { r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(a.x, -a.y); r.sizeDelta = a.size; }
        /// A centred 1920x1080 page, so windows stay on screen at any aspect ratio.
        public static RectTransform Page(string n) { var r = Node(n, Root); r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, .5f); r.sizeDelta = new Vector2(1920, 1080); return r; }
        /// Darkens the world behind a full-screen menu.
        public static void Backdrop(Transform page, float a = .62f)
        {
            var d = Node("Dim", page); d.anchorMin = d.anchorMax = new Vector2(.5f, .5f); d.sizeDelta = new Vector2(4200, 1500); var i = d.gameObject.AddComponent<Image>(); i.color = new Color(.02f, .025f, .06f, a); i.raycastTarget = false;
            var v = Node("Vignette", page); v.anchorMin = v.anchorMax = new Vector2(.5f, .5f); v.sizeDelta = new Vector2(2560, 1300); var j = v.gameObject.AddComponent<Image>(); j.sprite = Skin("vignette"); j.raycastTarget = false;
        }
        public static RectTransform Panel(Transform p, Rect a, bool light = false)
        {
            var b = Node("Panel", p); Put(b, a); var im = b.gameObject.AddComponent<Image>(); im.sprite = Skin(light ? "panel_light" : "panel", 22); im.type = Image.Type.Sliced; if (!im.sprite) im.color = Ink;
            var i = Node("Fill", b); Stretch(i); return i;
        }
        public static Image Block(Transform p, Rect a, Color c, string skin = null, float border = 0) { var r = Node("Block", p); Put(r, a); var i = r.gameObject.AddComponent<Image>(); i.color = c; i.raycastTarget = false; if (skin != null) { i.sprite = Skin(skin, border); if (border > 0) i.type = Image.Type.Sliced; } return i; }
        public static TMP_Text Label(Transform p, string s, float size, Rect a, TextAlignmentOptions al = TextAlignmentOptions.TopLeft, Color? c = null)
        {
            var r = Node("Text", p); Put(r, a); var t = r.gameObject.AddComponent<TextMeshProUGUI>(); t.font = Body; t.text = s; t.fontSize = size * 1.08f; t.alignment = al; t.color = c ?? Cream; t.raycastTarget = false; return t;
        }
        public static TMP_Text Title(Transform p, string s, float size, Rect a, TextAlignmentOptions al = TextAlignmentOptions.TopLeft, Color? c = null) { var t = Label(p, s, size * .92f, a, al, c ?? Gold); t.font = Head; return t; }
        public static void Shadow(TMP_Text t) { var m = t.fontMaterial; m.EnableKeyword("UNDERLAY_ON"); m.SetColor("_UnderlayColor", new Color(0, 0, 0, .85f)); m.SetFloat("_UnderlayOffsetX", .5f); m.SetFloat("_UnderlayOffsetY", -.5f); m.SetFloat("_UnderlayDilate", .25f); m.SetFloat("_UnderlaySoftness", .2f); }
        public static void Divider(Transform p, float x, float y, float w) => Block(p, new Rect(x, y, w, 18), Color.white, "divider");
        public static Image Picture(Transform p, Sprite s, Rect a) { var r = Node("Image", p); Put(r, a); var i = r.gameObject.AddComponent<Image>(); i.sprite = s; i.preserveAspect = true; i.raycastTarget = false; i.enabled = s != null; return i; }
        /// Portrait in a small gold frame.
        public static void Portrait(Transform p, Sprite s, Rect a) { var f = Panel(p, a, true); Picture(f, s, new Rect(10, 10, a.width - 20, a.height - 20)); }
        public static Image Bar(Transform p, Rect a, float v, Color c)
        {
            var b = Node("Bar", p); Put(b, a); var bi = b.gameObject.AddComponent<Image>(); bi.color = new Color(0, 0, 0, .65f); float e = Mathf.Min(10, a.height / 2); bi.sprite = Skin("bar", 12); bi.type = Image.Type.Sliced; bi.pixelsPerUnitMultiplier = 12 / e;
            var f = Node("Fill", b); Stretch(f); f.offsetMin = new Vector2(2, 2); f.offsetMax = new Vector2(-2, -2); var h = Node("Level", f); Stretch(h); h.anchorMax = new Vector2(Mathf.Clamp01(v), 1); var i = h.gameObject.AddComponent<Image>(); i.color = c; return i;
        }
        public static void SetBar(Image i, float v) => i.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(v), 1);
        public static void Toast(string s, string icon = null) => toasts.Enqueue((s, icon));
        public static void ClearToasts() { toasts.Clear(); toastT = 0; if (toastBox) toastBox.alpha = 0; }

        // ---------------------------------------------------------------- HUD
        public static void Build(Transform parent)
        {
            var g = new GameObject("RPG UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); g.transform.SetParent(parent);
            var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 50;
            var s = g.GetComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = .5f;
            var hud = Node("HUD", g.transform); Stretch(hud); Hud = hud; var root = Node("Windows", g.transform); Stretch(root); Root = root;
            Block(hud, new Rect(0, 0, 620, 130), new Color(.02f, .03f, .07f, .72f), "fade_right");
            place = Title(hud, "", 38, new Rect(40, 20, 700, 52)); clock = Label(hud, "", 24, new Rect(40, 74, 300, 36), TextAlignmentOptions.TopLeft, new Color(1, 1, 1, .85f)); Picture(hud, Icon("gold"), new Rect(168, 72, 34, 34)); purse = Label(hud, "", 26, new Rect(208, 72, 300, 40)); saved = Label(hud, "Saved", 22, new Rect(320, 76, 120, 34)); saved.alpha = 0; foreach (var t in new[] { place, clock, purse, saved }) Shadow(t);
            MapView.Build(hud);
            trackBack = Panel(hud, new Rect(0, 0, 460, 110)); trackBack = (RectTransform)trackBack.parent; trackBack.anchorMin = trackBack.anchorMax = trackBack.pivot = Vector2.one; trackBack.anchoredPosition = new Vector2(-28, -24); trackBack.GetComponent<Image>().color = new Color(1, 1, 1, .86f);
            trackHead = Title(trackBack, "", 25, new Rect(26, 18, 410, 36)); tracker = Label(trackBack, "", 24, new Rect(26, 52, 410, 240));
            promptBack = (RectTransform)Panel(hud, new Rect(0, 0, 420, 62)).parent; promptBack.anchorMin = promptBack.anchorMax = new Vector2(.5f, 0); promptBack.pivot = new Vector2(.5f, 0); promptBack.anchoredPosition = new Vector2(0, 96); prompt = Label(promptBack, "", 28, new Rect(0, 12, 420, 40), TextAlignmentOptions.Center);
            help = Label(hud, Help, 21, new Rect(0, 0, 1200, 34), TextAlignmentOptions.BottomLeft, new Color(1, 1, 1, .62f)); Shadow(help); help.rectTransform.anchorMin = help.rectTransform.anchorMax = help.rectTransform.pivot = Vector2.zero; help.rectTransform.anchoredPosition = new Vector2(40, 22);
            Top = Node("Overlay", g.transform); Stretch(Top);
            toastRect = (RectTransform)Panel(g.transform, new Rect(0, 0, 640, 74), true).parent; toastRect.name = "Toast"; toastRect.anchorMin = toastRect.anchorMax = toastRect.pivot = new Vector2(.5f, 1); toastBox = toastRect.gameObject.AddComponent<CanvasGroup>(); toastBox.alpha = 0; toastBox.blocksRaycasts = false; toastIcon = Picture(toastRect, null, new Rect(24, 15, 44, 44)); toast = Label(toastRect, "", 28, new Rect(20, 17, 600, 44), TextAlignmentOptions.Center, Gold);
            var f = Node("Fade", g.transform); Stretch(f); f.gameObject.AddComponent<Image>().color = Color.black; fade = f.gameObject.AddComponent<CanvasGroup>(); fade.alpha = 0; fade.blocksRaycasts = false;
            if (UnityEngine.Object.FindObjectOfType<EventSystem>() == null) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule)).transform.SetParent(parent);
        }
        static string Goals(GameState s, QuestDef q) => s.Ready(q) ? $"Return to {GameData.Npcs[q.turnIn].name}" : string.Join("\n", q.goals.Select((o, i) => o.text + (o.count > 1 ? $"  <color=#FFD680>{s.Progress(q, i)}/{o.count}</color>" : "")));
        /// What to do next in the followed quest, or who starts the next part of the story.
        public static string Objective(out string title)
        { var s = Game.I.State; var q = s.Tracked(); title = ""; if (q != null) { title = q.title; return Goals(s, q); } var n = GameData.Quests.FirstOrDefault(x => x.main && s.Available(x)); if (n == null) return ""; title = n.title; return "Speak with " + GameData.Npcs[n.giver].name; }
        public static void Tick()
        {
            var g = Game.I; toastT -= Time.unscaledDeltaTime; Device();
            if (toastT <= 0) { if (toasts.Count > 0 && !g.InCutscene) { var n = toasts.Dequeue(); toast.text = n.text; toastIcon.sprite = Icon(n.icon); toastIcon.enabled = toastIcon.sprite; toastRect.sizeDelta = new Vector2(Mathf.Max(420, toast.preferredWidth + (toastIcon.enabled ? 170 : 90)), 74); toast.rectTransform.sizeDelta = new Vector2(toastRect.sizeDelta.x - 40, 44); toastT = 2.4f; } else toastBox.alpha = 0; }
            if (toastT > 0) { float k = Mathf.Min((2.4f - toastT) * 5, toastT * 3); toastBox.alpha = Mathf.Clamp01(k); toastRect.anchoredPosition = new Vector2(0, Mathf.Lerp(60, -34, Mathf.SmoothStep(0, 1, k))); }
            bool show = g.InWorld && !g.Busy && !g.InCutscene; if (Hud.gameObject.activeSelf != show) Hud.gameObject.SetActive(show); if (!show) return; if (help.text != Help) help.text = Help;
            var s = g.State; var z = g.Zone; place.text = z ? g.PlaceName : ""; purse.text = s.gold.ToString(); clock.text = z && z.outdoors ? DayNight.Clock : "Indoors"; float ago = Time.unscaledTime - Game.SavedAt; saved.alpha = ago < 2.5f ? Mathf.Clamp01((2.5f - ago) * 2) * .8f : 0;
            var f = PlayerController.I ? PlayerController.I.Focus : null; promptBack.gameObject.SetActive(f != null); if (f != null) { prompt.text = $"<color=#FFD680>{K("E", "A")}</color>   {f.Prompt}"; float w = prompt.preferredWidth + 80; promptBack.sizeDelta = new Vector2(w, 62); prompt.rectTransform.sizeDelta = new Vector2(w, 40); } else { string to = PlayerController.I && !Game.I.Fighting && !Game.I.Busy ? Portal.Sign(PlayerController.I.transform.position) : null; if (to != null) { promptBack.gameObject.SetActive(true); prompt.text = to; float w = prompt.preferredWidth + 80; promptBack.sizeDelta = new Vector2(w, 62); prompt.rectTransform.sizeDelta = new Vector2(w, 40); } }
            MapView.Tick(); trackBack.anchoredPosition = new Vector2(-28, -24 - MapView.Bottom); string b = Objective(out string h); if (h.Length > 0 && (Guide.Hint.Length > 0 || Guide.Target.HasValue)) b += $"\n<color=#9FD8FF>{(Guide.Hint.Length > 0 ? Guide.Hint + (Guide.Target.HasValue ? "   " : "") : "")}{(Guide.Target.HasValue ? Mathf.Max(1, Mathf.RoundToInt(Guide.Length / 5) * 5) + " m" : "")}</color>" + (Guide.Target.HasValue && Guide.Length > 5 && !g.Fighting ? $"   <color=#FFD680>{K("G", "L3")}</color> <color=#A9ACB8>{(Guide.Showing ? "Hide" : "Show the way")}</color>" : "");
            if (trackBack.gameObject.activeSelf != h.Length > 0) trackBack.gameObject.SetActive(h.Length > 0); if (h.Length > 0 && (trackHead.text != h || tracker.text != b)) { trackHead.text = h; tracker.text = b; trackBack.sizeDelta = new Vector2(460, 78 + tracker.GetPreferredValues(b, 410, 0).y); }
        }

        public static IEnumerator Fade(float to, float t = .35f)
        { float a = fade.alpha; for (float e = 0; e < t; e += Time.unscaledDeltaTime) { fade.alpha = Mathf.Lerp(a, to, e / t); yield return null; } fade.alpha = to; }

        // ---------------------------------------------------------------- dialogue
        /// Dialogue box with typewriter text. Any line can be skipped with confirm or a click.
        public static IEnumerator Say(string who, Sprite face, IEnumerable<string> lines)
        {
            var pg = Page("Dialogue"); Block(pg, new Rect(-600, 640, 3120, 480), new Color(0, 0, 0, .55f), "fade_down").transform.localScale = new Vector3(1, 1, 1); var frame = Panel(pg, new Rect(250, 770, 1420, 250)); var box = (RectTransform)frame.parent; bool named = !string.IsNullOrEmpty(who);
            float x = 60; if (face != null) { Portrait(pg, face, new Rect(280, 730, 210, 240)); x = 270; }
            if (named) { var tag = Panel(pg, new Rect(250 + x - 20, 734, 0, 68), true); var n = Title(tag, who, 32, new Rect(30, 12, 800, 48)); ((RectTransform)tag.parent).sizeDelta = new Vector2(n.preferredWidth + 60, 68); }
            var t = Label(frame, "", 34, new Rect(x, named ? 56 : 44, 1360 - x, 170)); t.lineSpacing = 6; var more = Picture(frame, Skin("cursor"), new Rect(1364, 196, 28, 28)); more.transform.localEulerAngles = new Vector3(0, 0, -90); var home = more.rectTransform.anchoredPosition;
            for (float e = 0; e < .12f; e += Time.unscaledDeltaTime) { box.localScale = new Vector3(1, Mathf.Lerp(.7f, 1, e / .12f), 1); yield return null; } box.localScale = Vector3.one;
            foreach (var l in lines)
            {
                t.text = l; t.maxVisibleCharacters = 0; more.enabled = false; yield return null; float n = 0, tick = 0;
                while (n < l.Length) { float d = Time.unscaledDeltaTime * Settings.CharsPerSecond; n += d; tick += d; if (tick > 5) { tick = 0; Sound.Play("move", .12f, .2f); } t.maxVisibleCharacters = (int)n; if (Confirm || Take(Input.GetMouseButtonDown(0))) break; yield return null; }
                t.maxVisibleCharacters = 99999; more.enabled = true; yield return null;
                while (!(Confirm || Take(Input.GetMouseButtonDown(0)))) { more.rectTransform.anchoredPosition = home + Vector2.up * Mathf.Sin(Time.unscaledTime * 6) * 4; yield return null; }
                Sound.Play("move", .4f);
            }
            UnityEngine.Object.Destroy(pg.gameObject);
        }

        // ---------------------------------------------------------------- list picker
        class Row { public RectTransform r; public Image bg, icon, cursor; public TMP_Text l, v; }
        /// List picker for keyboard, gamepad and mouse. Result is in UI.Choice, or -1 when cancelled.
        public static IEnumerator Choose(IList<Option> o, Rect a, bool cancel = true, Action<int> hover = null, string title = null, int start = 0, Transform parent = null, Func<bool> extra = null, bool bare = false)
        {
            const float H = 52; Choice = -1; var pg = parent == null ? Page("Menu") : Node("Menu", parent); if (parent != null) Stretch(pg);
            RectTransform box; if (bare) { box = Node("List", pg); Put(box, a); } else box = Panel(pg, a); float top = title != null ? 82 : 20; if (title != null) { Title(box, title, 32, new Rect(34, 22, a.width - 68, 48)); Divider(box, 30, 64, a.width - 60); }
            int rows = Mathf.Max(1, Mathf.FloorToInt((a.height - top - 16) / H)), at = Mathf.Clamp(start, 0, Mathf.Max(0, o.Count - 1)), off = 0, shown = -1; float rep = 0, side = 0; bool icons = o.Any(p => p.icon != null);
            while (o.Count > 0 && o[at].header && at < o.Count - 1) at++;
            var L = new List<Row>(); float tx = icons ? 74 : 34;
            for (int i = 0; i < Mathf.Min(rows, o.Count); i++)
            {
                var r = Node("Row", box); Put(r, new Rect(18, top + i * H, a.width - 36, H - 4)); var w = new Row { r = r, bg = r.gameObject.AddComponent<Image>() }; w.bg.sprite = Skin("select", 0); w.icon = Picture(r, null, new Rect(30, 5, 38, 38)); w.cursor = Picture(r, Skin("cursor"), new Rect(2, 12, 24, 24));
                w.l = Label(r, "", 28, new Rect(tx, 6, a.width - 80, 40)); w.v = Label(r, "", 27, new Rect(18, 6, a.width - 74, 40), TextAlignmentOptions.TopRight, Gold); L.Add(w);
            }
            if (o.Count == 0) Label(box, "Nothing here yet.", 28, new Rect(44, top + 8, a.width - 80, 40), TextAlignmentOptions.TopLeft, Dim);
            if (o.Count > rows) Label(box, "Scroll for more", 19, new Rect(20, a.height - 34, a.width - 60, 26), TextAlignmentOptions.TopRight, Dim);
            yield return null; if (!pg) { Choice = -1; yield break; } var mouse = Input.mousePosition;
            while (true)
            {
                if (extra != null && extra()) { Choice = -2; break; } if (TestPick >= 0) { at = Mathf.Min(TestPick, o.Count - 1); TestPick = -1; TestConfirm = true; }
                float v = Input.GetAxisRaw("Vertical"); int step = 0; if (Mathf.Abs(v) < .3f) rep = 0; else { if (rep <= 0) { step = v > 0 ? -1 : 1; rep = rep == 0 ? .32f : .1f; } rep -= Time.unscaledDeltaTime; if (rep == 0) rep = -.001f; }
                if (step != 0 && o.Count > 0) for (int k = 0; k < o.Count; k++) { at = (at + step + o.Count) % o.Count; if (!o[at].header) break; }
                bool over = false;
                for (int i = 0; i < L.Count; i++) if (RectTransformUtility.RectangleContainsScreenPoint(L[i].r, Input.mousePosition) && !o[off + i].header) { over = true; if (Input.mousePosition != mouse || Input.GetMouseButtonDown(0)) at = off + i; }
                mouse = Input.mousePosition; if (Input.mouseScrollDelta.y != 0 && o.Count > 0) { int n = Mathf.Clamp(at - (int)Mathf.Sign(Input.mouseScrollDelta.y), 0, o.Count - 1); if (!o[n].header) at = n; }
                off = Mathf.Clamp(off, Mathf.Max(0, at - rows + 1), at); if (off == 1 && at == 1 && o[0].header) off = 0;
                for (int i = 0; i < L.Count; i++)
                {
                    var p = o[off + i]; bool sel = off + i == at && !p.header; var w = L[i]; w.bg.color = sel ? Color.white : Color.clear; w.cursor.enabled = sel; if (sel) w.cursor.rectTransform.anchoredPosition = new Vector2(2 + Mathf.Sin(Time.unscaledTime * 7) * 3, -12);
                    w.l.text = p.text; w.v.text = p.adjust != null && sel ? $"<color=#FFD680><   </color>{p.right}<color=#FFD680>   ></color>" : p.right ?? ""; w.l.color = p.header ? Gold : !p.on ? Dim : sel ? Color.white : Cream; w.icon.sprite = Icon(p.icon); w.icon.enabled = w.icon.sprite; w.icon.color = p.on ? Color.white : new Color(1, 1, 1, .45f);
                }
                if (shown != at) { if (shown >= 0) Sound.Play("move", .5f); shown = at; if (o.Count > 0) hover?.Invoke(at); }
                if (o.Count > 0 && o[at].adjust != null)
                {
                    float x = Input.GetAxisRaw("Horizontal"); int d = 0; if (Mathf.Abs(x) < .3f) side = 0; else { if (side <= 0) { d = x > 0 ? 1 : -1; side = side == 0 ? .3f : .09f; } side -= Time.unscaledDeltaTime; if (side == 0) side = -.001f; }
                    if (Confirm || over && Take(Input.GetMouseButtonDown(0))) d = 1; if (d != 0) { o[at].right = o[at].adjust(d); Sound.Play("move", .6f); }
                }
                else if (o.Count > 0 && o[at].on && !o[at].header && (Confirm || over && Take(Input.GetMouseButtonDown(0)))) { Choice = at; Sound.Play("confirm", .7f); break; }
                if (cancel && Cancel) { Choice = -1; Sound.Play("cancel", .7f); break; }
                yield return null; if (!pg) { Choice = -1; yield break; }   // the window was closed from outside
            }
            if (pg) UnityEngine.Object.Destroy(pg.gameObject);
        }
    }
}
