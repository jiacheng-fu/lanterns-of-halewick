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

    /// Marks something drawn on parchment, so writing on it is inked instead of light.
    public class Sheet : MonoBehaviour { }
    /// An open book behind a menu page: panels placed on it become part of the page instead of boxes of their own.
    public class Book : MonoBehaviour { public Rect area; }
    /// Light text colours written into a sentence become inks on parchment.
    class Inks : ITextPreprocessor
    {
        public static Inks I2() => new Inks(); string was, now;
        public string PreprocessText(string s) { if (s == was) return now; was = s; return now = System.Text.RegularExpressions.Regex.Replace(s ?? "", "<color=(#[0-9A-Fa-f]{3,8})>", m => ColorUtility.TryParseHtmlString(m.Groups[1].Value, out var c) ? "<color=#" + ColorUtility.ToHtmlStringRGB(UI.Inked(c)) + ">" : m.Value); }
    }

    /// Code-built UI kit shared by dialogue, menus, shops and battle.
    public static class UI
    {
        public static readonly Color Ink = new Color(.055f, .07f, .12f, 1), Gold = new Color(1, .84f, .5f), Cream = new Color(.97f, .94f, .87f), Dim = new Color(.56f, .57f, .64f);
        public static RectTransform Root, Hud, Top; public static int Choice; public static bool TestConfirm; public static int TestPick = -1;
        static int used = -1; static readonly Queue<(string text, string icon)> toasts = new Queue<(string, string)>(); static float toastT;
        static TMP_Text also, alsoKey; static RectTransform alsoBack; public static bool Also => alsoBack && alsoBack.gameObject.activeInHierarchy; static TMP_Text saved, place, clock, tracker, trackHead, prompt, promptKey, purse, toast, help; static CanvasGroup fade, toastBox; static Image toastIcon; static RectTransform trackBack, promptBack, toastRect; static readonly Dictionary<string, Sprite> art = new Dictionary<string, Sprite>(); static TMP_FontAsset body, head;

        // ---------------------------------------------------------------- input
        static bool Take(bool p) { if (!p || used == Time.frameCount) return false; used = Time.frameCount; return true; }
        static bool Down(params KeyCode[] k) => k.Any(Pads.Down);
        public static bool Confirm { get { if (TestConfirm && used != Time.frameCount) { TestConfirm = false; return Take(true); } return Take(Keys.Down(Act.Use) || Down(KeyCode.E, KeyCode.Return, KeyCode.Space, KeyCode.Z, KeyCode.JoystickButton0)); } }
        public static bool Cancel => Take(Down(KeyCode.Escape, KeyCode.X, KeyCode.Backspace, KeyCode.JoystickButton1) || Input.GetMouseButtonDown(1));
        public static int Page2 => Take(Down(KeyCode.Q, KeyCode.JoystickButton4)) ? -1 : Take(Down(KeyCode.R, KeyCode.JoystickButton5)) ? 1 : 0; public static bool TakeBack => Take(Down(KeyCode.T, KeyCode.Delete, KeyCode.JoystickButton3)); public static bool Click => Take(Input.GetMouseButtonDown(0));
        public static bool MapKey => Take(Keys.Down(Act.Map) || Down(KeyCode.JoystickButton6) && !Pads.Held(KeyCode.JoystickButton4));
        public static bool GuideKey => Take(Keys.Down(Act.Guide) || Down(KeyCode.JoystickButton8) && !Pads.Held(KeyCode.JoystickButton4)); public static bool PhotoKey => Take(Keys.Down(Act.Photo) || Down(KeyCode.JoystickButton8) && Pads.Held(KeyCode.JoystickButton4));
        /// The key that was just pressed has been used for something else.
        public static void Swallow() => used = Time.frameCount;
        /// True while the player is using a controller, so hints name the right buttons.
        public static bool Pad; public static string K(string key, string pad) => Pad ? Pads.Words(pad) : key == "Q" || key == "R" ? key : Keys.Now(key);
        static void Device() { if (!Input.anyKeyDown) return; Pad = false; for (int i = 0; i < 20 && !Pad; i++) Pad = Input.GetKeyDown(KeyCode.JoystickButton0 + i); if (Cursor.visible == Pad) Cursor.visible = !Pad; }
        static string Help => K($"WASD Move    {Keys.Name(Act.Run)} Run    Click Attack    {Keys.Name(Act.Dodge)} Dodge    {Keys.Name(Act.Use)} Interact    {Keys.Name(Act.Guide)} Show the way    {Keys.Name(Act.Map)} Map    {Keys.Name(Act.Menu)} Menu", "RB Run    X Attack    B Dodge    A Interact    LB Skills    L3 Show the way    Back Map    Start Menu");
        /// One step left or right between heroes on the menu pages.
        public static int Turn => Take(Down(KeyCode.LeftArrow, KeyCode.A, KeyCode.JoystickButton4)) ? -1 : Take(Down(KeyCode.RightArrow, KeyCode.D, KeyCode.JoystickButton5)) ? 1 : 0;
        public static bool MenuKey => Take(Keys.Down(Act.Menu) || Down(KeyCode.Escape, KeyCode.JoystickButton7) || Down(KeyCode.I) && !Keys.All.Any(b => b.Key == KeyCode.I));

        // ---------------------------------------------------------------- art
        public static TMP_FontAsset Body => body ? body : body = Font("Alegreya-Book"); public static TMP_FontAsset Head => head ? head : head = Font("Almendra-Bold");
        static TMP_FontAsset Font(string n) { var f = Resources.Load<Font>("Fonts/" + n); if (!f) return TMP_Settings.defaultFontAsset; var a = TMP_FontAsset.CreateFontAsset(f, 72, 8, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024); a.name = n; if (TMP_Settings.defaultFontAsset) a.fallbackFontAssetTable = new List<TMP_FontAsset> { TMP_Settings.defaultFontAsset }; return a; }
        static readonly HashSet<string> Fine = new HashSet<string> { "paper", "frame", "ring", "glass", "slot", "ribbon", "key", "pill", "disc" };   // drawn at twice the size
        public static Sprite Skin(string n, float border = 0)
        { if (art.TryGetValue(n, out var s) && s) return s; var t = Resources.Load<Texture2D>("UI/" + n); if (!t) return null; bool fine = Fine.Contains(n); if (fine) border *= 2; return art[n] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one / 2, fine ? 200 : 100, 0, SpriteMeshType.FullRect, Vector4.one * border); }
        public static Sprite Icon(string n)
        { if (string.IsNullOrEmpty(n)) return null; string k = "icon/" + n; if (art.TryGetValue(k, out var s) && s) return s; var t = Resources.Load<Texture2D>((n.StartsWith("m_") ? "UI/" : "Icons/") + n); if (!t) return null; return art[k] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one / 2, 100, 0, SpriteMeshType.FullRect); }

        // ---------------------------------------------------------------- building blocks
        public static RectTransform Node(string n, Transform p) { var g = new GameObject(n, typeof(RectTransform)); g.transform.SetParent(p, false); return (RectTransform)g.transform; }
        public static void Stretch(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
        /// Places by top-left pixel rect on a 1920x1080 layout.
        public static void Put(RectTransform r, Rect a) { r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(a.x, -a.y); r.sizeDelta = a.size; }
        /// A centred 1920x1080 page, so windows stay on screen at any aspect ratio.
        public static RectTransform Page(string n) { var r = Node(n, Root); r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, .5f); r.sizeDelta = new Vector2(1920, 1080); return r; }
        /// Darkens the world behind a full-screen menu.
        public static void Backdrop(Transform page, float a = .76f)
        {
            var d = Node("Dim", page); d.anchorMin = d.anchorMax = new Vector2(.5f, .5f); d.sizeDelta = new Vector2(4200, 1500); var i = d.gameObject.AddComponent<Image>(); i.color = new Color(.075f, .05f, .045f, a); i.raycastTarget = false;
            var v = Node("Vignette", page); v.anchorMin = v.anchorMax = new Vector2(.5f, .5f); v.sizeDelta = new Vector2(2560, 1300); var j = v.gameObject.AddComponent<Image>(); j.sprite = Skin("vignette"); j.raycastTarget = false;
        }
        static RectTransform Framed(Transform p, Rect a, string skin, float border) { var b = Node("Panel", p); Put(b, a); var im = b.gameObject.AddComponent<Image>(); im.sprite = Skin(skin, border); im.type = Image.Type.Sliced; if (!im.sprite) im.color = Ink; var i = Node("Fill", b); Stretch(i); return i; }
        /// A sheet of parchment, or a small wooden frame for a picture. On an open book it is simply a part of the page.
        public static RectTransform Panel(Transform p, Rect a, bool frame = false)
        {
            if (frame) return Framed(p, a, "slot", 24); var book = p.GetComponentInParent<Book>(true); if (book && a.x < book.area.x) return Glass(p, a); if (book) { var b = Node("Panel", p); Put(b, a); var i = Node("Fill", b); Stretch(i); b.gameObject.AddComponent<Sheet>(); return i; }
            var g = new Rect(a.x - 13, a.y - 13, a.width + 26, a.height + 28); var f = Framed(p, g, "paper", 60); f.offsetMin = new Vector2(13, 15); f.offsetMax = new Vector2(-13, -13); f.gameObject.AddComponent<Sheet>(); return f;
        }
        /// Dark and slightly see-through, for the play screen.
        public static RectTransform Glass(Transform p, Rect a) => Framed(p, a, "glass", 28);
        /// Red cloth with cut ends, for names and announcements.
        public static RectTransform Ribbon(Transform p, Rect a) { var b = Node("Ribbon", p); Put(b, a); var im = b.gameObject.AddComponent<Image>(); im.sprite = Banner(); im.type = Image.Type.Sliced; im.raycastTarget = false; return b; }
        static Sprite Banner() { if (art.TryGetValue("banner", out var s) && s) return s; var t = Resources.Load<Texture2D>("UI/ribbon"); return art["banner"] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one / 2, 200, 0, SpriteMeshType.FullRect, new Vector4(104, 40, 104, 36)); }
        /// One large sheet that the panels of a page lie on, with a fold where two pages meet.
        public static void Open(RectTransform page, Rect a, float fold = 0) { Panel(page, a); page.gameObject.AddComponent<Book>().area = a; if (fold > 0) Block(page, new Rect(fold - 34, a.y + 5, 68, a.height - 10), Color.white, "fold"); }
        static bool OnSheet(Transform p) => p.GetComponentInParent<Sheet>(true);
        /// The ink that stands for a light colour on parchment.
        public static Color Inked(Color c)
        {
            float a = c.a; Color.RGBToHSV(c, out float h, out float s, out float v); Color o = s < .16f && v > .7f ? new Color(.24f, .145f, .09f) : (c - Dim).maxColorComponent < .02f && (Dim - c).maxColorComponent < .02f || s < .2f ? new Color(.47f, .36f, .25f) : h > .08f && h < .17f ? new Color(.6f, .2f, .12f) : h > .25f && h < .45f ? new Color(.2f, .42f, .16f) : h > .5f && h < .75f ? new Color(.2f, .33f, .47f) : new Color(.66f, .16f, .12f); o.a = a; return o;
        }
        public static Image Block(Transform p, Rect a, Color c, string skin = null, float border = 0) { var r = Node("Block", p); Put(r, a); var i = r.gameObject.AddComponent<Image>(); i.color = c; i.raycastTarget = false; if (skin != null) { i.sprite = Skin(skin, border); if (border > 0) i.type = Image.Type.Sliced; } return i; }
        public static TMP_Text Label(Transform p, string s, float size, Rect a, TextAlignmentOptions al = TextAlignmentOptions.TopLeft, Color? c = null)
        {
            var r = Node("Text", p); Put(r, a); var t = r.gameObject.AddComponent<TextMeshProUGUI>(); t.font = Body; t.text = s; t.fontSize = size * 1.08f; t.alignment = al; bool ink = OnSheet(p); t.color = ink ? Inked(c ?? Cream) : c ?? Cream; if (ink) t.textPreprocessor = new Inks(); t.raycastTarget = false; return t;
        }
        public static TMP_Text Title(Transform p, string s, float size, Rect a, TextAlignmentOptions al = TextAlignmentOptions.TopLeft, Color? c = null) { var t = Label(p, s, size * 1.04f, a, al, c ?? Gold); t.font = Head; return t; }
        public static void Shadow(TMP_Text t) { var m = t.fontMaterial; m.EnableKeyword("UNDERLAY_ON"); m.SetColor("_UnderlayColor", new Color(0, 0, 0, .85f)); m.SetFloat("_UnderlayOffsetX", .5f); m.SetFloat("_UnderlayOffsetY", -.5f); m.SetFloat("_UnderlayDilate", .25f); m.SetFloat("_UnderlaySoftness", .2f); }
        public static void Divider(Transform p, float x, float y, float w) => Block(p, new Rect(x, y - 2, w, 22), OnSheet(p) ? new Color(.55f, .33f, .17f, .9f) : new Color(.93f, .76f, .45f), "divider");
        public static Image Picture(Transform p, Sprite s, Rect a) { var r = Node("Image", p); Put(r, a); var i = r.gameObject.AddComponent<Image>(); i.sprite = s; i.preserveAspect = true; i.raycastTarget = false; i.enabled = s != null; return i; }
        /// Portrait in a small gold frame.
        public static void Portrait(Transform p, Sprite s, Rect a) { var f = Panel(p, a, true); Picture(f, s, new Rect(10, 10, a.width - 20, a.height - 20)); }
        /// A key or button cap with its letter.
        public static TMP_Text Key(Transform p, string s, Rect a, float size = 24) { var i = Block(p, a, Color.white, "key", 14); var t = Label(i.transform, s, size, new Rect(0, a.height / 2 - size * .82f, a.width, size * 1.3f), TextAlignmentOptions.Center, new Color(.27f, .16f, .1f)); t.enableWordWrapping = false; return t; }
        public static Image Bar(Transform p, Rect a, float v, Color c)
        {
            var b = Node("Bar", p); Put(b, a); var bi = b.gameObject.AddComponent<Image>(); bi.color = OnSheet(p) ? new Color(.3f, .19f, .12f, .85f) : new Color(.08f, .05f, .05f, .8f); bi.sprite = Skin("pill", 9.5f); bi.type = Image.Type.Sliced; bi.pixelsPerUnitMultiplier = 20 / a.height;
            var f = Node("Fill", b); Stretch(f); f.offsetMin = new Vector2(2, 2); f.offsetMax = new Vector2(-2, -2); var h = Node("Level", f); Stretch(h); h.anchorMax = new Vector2(Mathf.Clamp01(v), 1); var i = h.gameObject.AddComponent<Image>(); i.sprite = Skin("pill", 9.5f); i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 20 / Mathf.Max(1, a.height - 4); i.color = c; return i;
        }
        public static void SetBar(Image i, float v) => i.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(v), 1);
        public static void Toast(string s, string icon = null) { if (!Feed.Take(s, icon)) toasts.Enqueue((s, icon)); }
        public static void ClearToasts() { toasts.Clear(); toastT = 0; if (toastBox) toastBox.alpha = 0; }

        // ---------------------------------------------------------------- HUD
        public static void Build(Transform parent)
        {
            var g = new GameObject("RPG UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); g.transform.SetParent(parent);
            var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 50;
            var s = g.GetComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;   // pages are drawn for 16 to 9 and always fit; taller or wider screens get more room round them
            var hud = Node("HUD", g.transform); Stretch(hud); Hud = hud; var root = Node("Windows", g.transform); Stretch(root); Root = root;
            var info = Calm.Layer(Calm.Part.Info, hud); Block(info, new Rect(0, 0, 620, 130), new Color(.02f, .03f, .07f, .72f), "fade_right");
            place = Title(info, "", 38, new Rect(40, 20, 700, 52)); clock = Label(info, "", 24, new Rect(40, 74, 300, 36), TextAlignmentOptions.TopLeft, new Color(1, 1, 1, .85f)); Picture(info, Icon("gold"), new Rect(168, 72, 34, 34)); purse = Label(info, "", 26, new Rect(208, 72, 300, 40)); saved = Label(hud, "Saved", 22, new Rect(320, 76, 120, 34)); saved.alpha = 0; foreach (var t in new[] { place, clock, purse, saved }) Shadow(t);
            MapView.Build(hud); Arrival.Build(hud);
            trackBack = Glass(Calm.Layer(Calm.Part.Quest, hud), new Rect(0, 0, 460, 110)); trackBack = (RectTransform)trackBack.parent; trackBack.anchorMin = trackBack.anchorMax = trackBack.pivot = Vector2.one; trackBack.anchoredPosition = new Vector2(-28, -24); trackBack.GetComponent<Image>().color = new Color(1, 1, 1, .9f);
            trackHead = Title(trackBack, "", 25, new Rect(26, 18, 410, 36)); tracker = Label(trackBack, "", 24, new Rect(26, 52, 410, 240));
            promptBack = (RectTransform)Glass(hud, new Rect(0, 0, 420, 64)).parent; promptBack.anchorMin = promptBack.anchorMax = new Vector2(.5f, 0); promptBack.pivot = new Vector2(.5f, 0); promptBack.anchoredPosition = new Vector2(0, 96); prompt = Label(promptBack, "", 28, new Rect(76, 12, 420, 40)); promptKey = Key(promptBack, "E", new Rect(20, 11, 44, 42));
            alsoBack = (RectTransform)Glass(hud, new Rect(0, 0, 420, 50)).parent; alsoBack.anchorMin = alsoBack.anchorMax = alsoBack.pivot = new Vector2(.5f, 0); alsoBack.anchoredPosition = new Vector2(0, 166); alsoBack.GetComponent<Image>().color = new Color(1, 1, 1, .72f); also = Label(alsoBack, "", 23, new Rect(66, 9, 900, 34), TextAlignmentOptions.TopLeft, new Color(1, 1, 1, .8f)); also.enableWordWrapping = false; alsoKey = Key(alsoBack, "T", new Rect(18, 8, 36, 34), 20); alsoBack.gameObject.SetActive(false);
            help = Label(Calm.Layer(Calm.Part.Help, hud), Help, 21, new Rect(0, 0, 1200, 34), TextAlignmentOptions.BottomLeft, new Color(1, .97f, .9f, .9f)); Shadow(help); help.rectTransform.anchorMin = help.rectTransform.anchorMax = help.rectTransform.pivot = Vector2.zero; help.rectTransform.anchoredPosition = new Vector2(40, 22);
            Top = Node("Overlay", g.transform); Stretch(Top);
            toastRect = Ribbon(g.transform, new Rect(0, 0, 640, 78)); toastRect.name = "Toast"; toastRect.anchorMin = toastRect.anchorMax = toastRect.pivot = new Vector2(.5f, 1); toastBox = toastRect.gameObject.AddComponent<CanvasGroup>(); toastBox.alpha = 0; toastBox.blocksRaycasts = false; toastIcon = Picture(toastRect, null, new Rect(70, 14, 40, 40)); toast = Label(toastRect, "", 27, new Rect(20, 15, 600, 44), TextAlignmentOptions.Center, Cream);
            var f = Node("Fade", g.transform); Stretch(f); f.gameObject.AddComponent<Image>().color = Color.black; fade = f.gameObject.AddComponent<CanvasGroup>(); fade.alpha = 0; fade.blocksRaycasts = false;
            if (UnityEngine.Object.FindObjectOfType<EventSystem>() == null) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule)).transform.SetParent(parent);
        }
        static string Goals(GameState s, QuestDef q) => s.Ready(q) ? $"Return to {GameData.Npcs[q.turnIn].name}" : string.Join("\n", q.goals.Select((o, i) => o.text + (o.goal == Goal.Light ? $"  <color=#FFD680>{s.Progress(q, i)}/{o.count}</color>\n{Tale.StepText(s)}" : o.count > 1 ? $"  <color=#FFD680>{s.Progress(q, i)}/{o.count}</color>" : "")));
        /// What to do next in the followed quest, or who starts the next part of the story.
        public static string Objective(out string title)
        { var s = Game.I.State; var q = s.Tracked(); title = ""; if (Guide.Pin.HasValue) { title = "Your marker"; return Guide.Pin.Value.name; } if (Guide.Errand.HasValue) { title = Guide.Errand.Value.why; return "Speak with " + GameData.Npcs[Guide.Errand.Value.npc].name; } if (q != null) { title = q.title; return Goals(s, q); } var n = GameData.Quests.FirstOrDefault(x => x.main && s.Available(x)); if (n == null) return ""; title = n.title; return "Speak with " + GameData.Npcs[n.giver].name; }
        public static void Tick()
        {
            var g = Game.I; toastT -= Time.unscaledDeltaTime; Device(); Pads.Tick();
            if (toastT <= 0) { if (toasts.Count > 0 && !g.InCutscene && !(Cheer.Showing && Hud.gameObject.activeSelf)) { var n = toasts.Dequeue(); toast.text = n.text; toastIcon.sprite = Icon(n.icon); toastIcon.enabled = toastIcon.sprite; toastRect.sizeDelta = new Vector2(Mathf.Max(420, toast.preferredWidth + (toastIcon.enabled ? 250 : 170)), 78); toast.rectTransform.sizeDelta = new Vector2(toastRect.sizeDelta.x - 40 - (toastIcon.enabled ? 40 : 0), 44); toast.rectTransform.anchoredPosition = new Vector2(toastIcon.enabled ? 60 : 20, -15); toastT = 2.4f; } else toastBox.alpha = 0; }
            if (toastT > 0) { float k = Mathf.Min((2.4f - toastT) * 5, toastT * 3); toastBox.alpha = Mathf.Clamp01(k); toastRect.anchoredPosition = new Vector2(0, Mathf.Lerp(60, Combat.I && Combat.I.Boss ? -142 : -34, Mathf.SmoothStep(0, 1, k))); }
            bool show = g.InWorld && !g.Busy && !g.InCutscene; if (Hud.gameObject.activeSelf != show) Hud.gameObject.SetActive(show); if (!show) return; if (help.text != Help) help.text = Help; Feed.Tick(); Cheer.Tick();
            var s = g.State; var z = g.Zone; place.text = z ? g.PlaceName : ""; purse.text = s.gold.ToString(); clock.text = z && z.outdoors ? DayNight.Clock : "Indoors"; float ago = Time.unscaledTime - Game.SavedAt; saved.alpha = ago < 2.5f ? Mathf.Clamp01((2.5f - ago) * 2) * .8f : 0;
            var f = PlayerController.I ? PlayerController.I.Focus : null; if (g.Fighting && f is Npc) f = null; string line = f?.Prompt; if (f == null && PlayerController.I && !g.Fighting) line = Portal.Sign(PlayerController.I.transform.position); promptBack.gameObject.SetActive(line != null);
            if (line != null) { bool key = f != null; prompt.text = line; promptKey.transform.parent.gameObject.SetActive(key); promptKey.text = K("E", "A"); float w = prompt.preferredWidth + (key ? 108 : 64); promptBack.sizeDelta = new Vector2(w, 64); prompt.rectTransform.anchoredPosition = new Vector2(key ? 76 : 32, -12); prompt.rectTransform.sizeDelta = new Vector2(w, 40); }
            string extra = line != null && f != null && !g.Fighting ? Near.Others : ""; if (alsoBack.gameObject.activeSelf != extra.Length > 0) alsoBack.gameObject.SetActive(extra.Length > 0); if (extra.Length > 0) { if (also.text != extra) { also.text = extra; alsoBack.sizeDelta = new Vector2(also.preferredWidth + 104, 50); } alsoKey.text = K("T", "Y"); }
            MapView.Tick(); Arrival.Tick(place.text, z); Calm.Tick(place.text, s.Tracked()?.id + (s.Tracked() != null ? string.Concat(s.Tracked().goals.Select((o, i) => s.Progress(s.Tracked(), i) + ",")) : "")); trackBack.anchoredPosition = new Vector2(-28, -24 - MapView.Bottom); string b = Objective(out string h); if (h.Length > 0 && (Guide.Hint.Length > 0 || Guide.Target.HasValue)) b += $"\n<color=#9FD8FF>{(Guide.Hint.Length > 0 ? Guide.Hint + (Guide.Target.HasValue ? "   " : "") : "")}{(Guide.Target.HasValue ? Mathf.Max(1, Mathf.RoundToInt(Guide.Length / 5) * 5) + " m" : "")}</color>" + (Guide.Target.HasValue && Guide.Length > 5 && !g.Fighting ? $"   <nobr><color=#FFD680>{K("G", "L3")}</color> <color=#A9ACB8>{(Guide.Showing ? "Hide" : "Show the way")}</color></nobr>" : ""); if (h.Length > 0) { string more = Ahead.Nudge(); if (more.Length > 0) b += "\n" + more; }
            if (trackBack.gameObject.activeSelf != h.Length > 0) trackBack.gameObject.SetActive(h.Length > 0); if (h.Length > 0 && (trackHead.text != h || tracker.text != b)) { trackHead.text = h; tracker.text = b; trackBack.sizeDelta = new Vector2(460, 78 + tracker.GetPreferredValues(b, 410, 0).y); }
        }

        /// The black picture between two places.
        public static CanvasGroup Curtain => fade;
        public static IEnumerator Fade(float to, float t = .35f)
        { float a = fade.alpha; for (float e = 0; e < t; e += Time.unscaledDeltaTime) { fade.alpha = Mathf.Lerp(a, to, e / t); yield return null; } fade.alpha = to; }

        // ---------------------------------------------------------------- dialogue
        /// Dialogue box with typewriter text. Any line can be skipped with confirm or a click.
        public static IEnumerator Say(string who, Sprite face, IEnumerable<string> lines)
        {
            var pg = Page("Dialogue"); Block(pg, new Rect(-600, 640, 3120, 480), new Color(0, 0, 0, .55f), "fade_down").transform.localScale = new Vector3(1, 1, 1); var frame = Panel(pg, new Rect(250, 764, 1420, 256)); var box = (RectTransform)frame.parent; bool named = !string.IsNullOrEmpty(who);
            float x = 60; if (face != null) { Portrait(pg, face, new Rect(280, 730, 210, 240)); x = 270; }
            if (named) { var tag = Ribbon(pg, new Rect(250 + x - 60, 722, 0, 74)); var n = Title(tag, who, 32, new Rect(62, 9, 800, 48), TextAlignmentOptions.TopLeft, new Color(1, .93f, .78f)); tag.sizeDelta = new Vector2(n.preferredWidth + 124, 74); }
            var t = Label(frame, "", 34 * Comfort.Speech, new Rect(x, named ? 56 : 44, 1360 - x, 178)); t.lineSpacing = 6; if (Comfort.Words.Value > 0) { t.enableAutoSizing = true; t.fontSizeMax = t.fontSize; t.fontSizeMin = 30; } float voice = Talk.Voice(who, face); var keysHere = Label(pg, K("L  What was said        Hold E  Hurry", "Y  What was said        Hold A  Hurry"), 19, new Rect(270, 1036, 1380, 30), TextAlignmentOptions.TopRight, new Color(1, 1, 1, .5f)); Shadow(keysHere); var more = Picture(frame, Skin("cursor"), new Rect(1364, 196, 28, 28)); more.transform.localEulerAngles = new Vector3(0, 0, -90); var home = more.rectTransform.anchoredPosition;
            for (float e = 0; e < .12f; e += Time.unscaledDeltaTime) { box.localScale = new Vector3(1, Mathf.Lerp(.7f, 1, e / .12f), 1); yield return null; } box.localScale = Vector3.one;
            foreach (var l in lines)
            {
                Talk.Heard(who, l); t.text = l; t.maxVisibleCharacters = 0; more.enabled = false; yield return null; float n = 0, tick = 0;
                while (n < l.Length) { float d = Time.unscaledDeltaTime * Settings.CharsPerSecond; n += d; tick += d; if (tick > 5) { tick = 0; Sound.Play("move", .12f, .06f, voice); } t.maxVisibleCharacters = (int)n; if (Talk.Hurry || Confirm || Take(Input.GetMouseButtonDown(0))) break; yield return null; }
                t.maxVisibleCharacters = 99999; more.enabled = true; yield return null;
                for (float wait = 0; !(Confirm || Take(Input.GetMouseButtonDown(0)) || Talk.Hurry && wait > .16f); wait += Time.unscaledDeltaTime) { if (Talk.Asked) { pg.gameObject.SetActive(false); yield return Talk.Show(); if (!pg) yield break; pg.gameObject.SetActive(true); yield return null; } more.rectTransform.anchoredPosition = home + Vector2.up * Mathf.Sin(Time.unscaledTime * 6) * 4; yield return null; }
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
            float head = 0; if (title != null) { var probe = Title(pg, title, 32, new Rect(0, 0, a.width - 68, 48)); head = Mathf.Max(0, probe.GetPreferredValues(title, a.width - 68, 4000).y - 48); UnityEngine.Object.DestroyImmediate(probe.gameObject); }
            if (!bare && o.Count <= 6 && a.height < 400) { float need = Mathf.Max(a.height + head, (title != null ? 82 : 20) + head + 16 + o.Count * H); a.y -= need - a.height; a.height = need; }   // a short list shows all its choices, and a long title gets the lines it needs. The box grows upward, off the words below it
            if (!bare && o.Count > 0)
            {
                // a long quest title and the note at its right must not run into each other: the box widens to the left
                var probe = Label(pg, "", 28, new Rect(0, 0, 1600, 40)); float want = 0; foreach (var p in o) want = Mathf.Max(want, probe.GetPreferredValues(p.text ?? "").x + (string.IsNullOrEmpty(p.right) ? 0 : probe.GetPreferredValues(p.right).x + 30));
                UnityEngine.Object.DestroyImmediate(probe.gameObject); want += 94 + (o.Any(p => p.icon != null) ? 80 : 40); if (want > a.width) { float more = Mathf.Min(want, 1700) - a.width; a.x = Mathf.Max(60, a.x - more); a.width += more; }
            }
            RectTransform box; if (bare) { box = Node("List", pg); Put(box, a); if (pg.GetComponentInParent<Book>(true)) box.gameObject.AddComponent<Sheet>(); } else box = Panel(pg, a); float top = title != null ? 82 + head : 20; if (title != null) { Title(box, title, 32, new Rect(34, 22, a.width - 68, 48 + head)); Divider(box, 30, 64 + head, a.width - 60); }
            int rows = Mathf.Max(1, Mathf.FloorToInt((a.height - top - 16) / H)), at = Mathf.Clamp(start, 0, Mathf.Max(0, o.Count - 1)), off = 0, shown = -1; float rep = 0, side = 0; bool icons = o.Any(p => p.icon != null);
            while (o.Count > 0 && o[at].header && at < o.Count - 1) at++;
            var L = new List<Row>(); float tx = icons ? 80 : 40; bool ink = OnSheet(box);
            for (int i = 0; i < Mathf.Min(rows, o.Count); i++)
            {
                var r = Node("Row", box); Put(r, new Rect(24, top + i * H, a.width - 48, H - 4)); var w = new Row { r = r, bg = r.gameObject.AddComponent<Image>() }; w.bg.sprite = Skin("brush", 0); w.icon = Picture(r, null, new Rect(34, 5, 38, 38)); w.cursor = Picture(r, Skin("cursor"), new Rect(4, 10, 27, 27));
                w.l = Label(r, "", 28, new Rect(tx, 6, a.width - 80, 40)); w.v = Label(r, "", 27, new Rect(18, 6, a.width - 112, 40), TextAlignmentOptions.TopRight, Gold); w.l.enableWordWrapping = false; w.l.fontSizeMax = w.l.fontSize; w.l.fontSizeMin = 17; w.l.enableAutoSizing = true; L.Add(w);
            }
            if (o.Count == 0) Label(box, "Nothing here yet.", 28, new Rect(44, top + 8, a.width - 80, 40), TextAlignmentOptions.TopLeft, Dim);
            if (o.Count > rows) Label(box, "Scroll for more", 19, new Rect(20, a.height - 34, a.width - 60, 26), TextAlignmentOptions.TopRight, Dim);
            yield return null; if (!pg) { Choice = -1; yield break; } var mouse = Input.mousePosition;
            while (true)
            {
                if (extra != null && extra()) { Choice = -2; break; } if (TestPick >= 0) { at = Mathf.Min(TestPick, o.Count - 1); TestPick = -1; TestConfirm = true; }
                float v = Pads.Axis("Vertical"); int step = 0; if (Mathf.Abs(v) < .3f) rep = 0; else { if (rep <= 0) { step = v > 0 ? -1 : 1; rep = rep == 0 ? .32f : .1f; } rep -= Time.unscaledDeltaTime; if (rep == 0) rep = -.001f; }
                if (step != 0 && o.Count > 0) for (int k = 0; k < o.Count; k++) { at = (at + step + o.Count) % o.Count; if (!o[at].header) break; }
                bool over = false;
                for (int i = 0; i < L.Count; i++) if (RectTransformUtility.RectangleContainsScreenPoint(L[i].r, Input.mousePosition) && !o[off + i].header) { over = true; if (Input.mousePosition != mouse || Input.GetMouseButtonDown(0)) at = off + i; }
                mouse = Input.mousePosition; if (Input.mouseScrollDelta.y != 0 && o.Count > 0) { int n = Mathf.Clamp(at - (int)Mathf.Sign(Input.mouseScrollDelta.y), 0, o.Count - 1); if (!o[n].header) at = n; }
                off = Mathf.Clamp(off, Mathf.Max(0, at - rows + 1), at); if (off == 1 && at == 1 && o[0].header) off = 0;
                for (int i = 0; i < L.Count; i++)
                {
                    var p = o[off + i]; bool sel = off + i == at && !p.header; var w = L[i]; w.bg.color = sel ? ink ? new Color(.58f, .2f, .13f, .94f) : new Color(.72f, .3f, .17f, .92f) : Color.clear; w.cursor.enabled = sel; if (sel) w.cursor.rectTransform.anchoredPosition = new Vector2(4 + Mathf.Sin(Time.unscaledTime * 7) * 3, -10);
                    string note = p.adjust != null && sel ? $"<   {p.right}   >" : p.right ?? ""; if (w.l.text != p.text || w.v.text != note) { w.l.text = p.text; w.v.text = note; w.l.rectTransform.sizeDelta = new Vector2(a.width - 94 - tx - (note == "" ? 0 : w.v.GetPreferredValues(note).x + 18), 40); }
                    w.l.rectTransform.anchoredPosition = new Vector2(p.header ? 30 : tx, -6); var lc = p.header ? Gold : !p.on ? Dim : Cream; w.l.color = sel ? p.on ? new Color(1, .96f, .87f) : new Color(.93f, .78f, .68f) : ink ? Inked(lc) : lc; w.v.color = sel ? new Color(1, .87f, .6f) : ink ? Inked(Gold) : Gold; w.l.font = p.header ? Head : Body; w.icon.sprite = Icon(p.icon); w.icon.enabled = w.icon.sprite; w.icon.color = p.on ? Color.white : new Color(1, 1, 1, .45f);
                }
                if (shown != at) { if (shown >= 0) Sound.Play("move", .5f); shown = at; if (o.Count > 0) hover?.Invoke(at); }
                if (o.Count > 0 && o[at].adjust != null)
                {
                    float x = Pads.Axis("Horizontal"); int d = 0; if (Mathf.Abs(x) < .3f) side = 0; else { if (side <= 0) { d = x > 0 ? 1 : -1; side = side == 0 ? .3f : .09f; } side -= Time.unscaledDeltaTime; if (side == 0) side = -.001f; }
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
