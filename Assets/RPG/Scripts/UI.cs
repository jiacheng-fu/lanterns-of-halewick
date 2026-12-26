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
    public class Option { public string text, right; public bool on = true; public Option(string t, string r = null, bool on = true) { text = t; right = r; this.on = on; } }

    /// Small code-built UI kit shared by dialogue, menus, shops and battle.
    public static class UI
    {
        public static readonly Color Ink = new Color(.055f, .07f, .12f, 1), Gold = new Color(.95f, .8f, .45f), Cream = new Color(.96f, .93f, .85f), Dim = new Color(.6f, .6f, .62f);
        public static RectTransform Root, Hud; public static int Choice; public static bool TestConfirm; public static int TestPick = -1;
        static int used = -1; static TMP_Text toast; static readonly Queue<string> toasts = new Queue<string>(); static float toastT;
        static TMP_Text place, tracker, prompt, purse; static CanvasGroup fade; static GameObject trackBack;
        static GameObject Tint(Transform p, Rect a) { var r = Node("Tint", p); Put(r, a); r.gameObject.AddComponent<Image>().color = new Color(.03f, .04f, .08f, .5f); return r.gameObject; }

        static bool Take(bool p) { if (!p || used == Time.frameCount) return false; used = Time.frameCount; return true; }
        static bool Down(params KeyCode[] k) => k.Any(Input.GetKeyDown);
        public static bool Confirm { get { if (TestConfirm && used != Time.frameCount) { TestConfirm = false; return Take(true); } return Take(Down(KeyCode.E, KeyCode.Return, KeyCode.Space, KeyCode.Z)); } }
        public static bool Cancel => Take(Down(KeyCode.Escape, KeyCode.X, KeyCode.Backspace) || Input.GetMouseButtonDown(1));
        public static bool MenuKey => Take(Down(KeyCode.Tab, KeyCode.Escape, KeyCode.I));

        public static void Build(Transform parent)
        {
            var g = new GameObject("RPG UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); g.transform.SetParent(parent);
            var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 50;
            var s = g.GetComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = .5f;
            var hud = Node("HUD", g.transform); Stretch(hud); Hud = hud; var root = Node("Windows", g.transform); Stretch(root); Root = root;
            Tint(hud, new Rect(20, 14, 470, 104)); trackBack = Tint(hud, new Rect(1380, 14, 520, 112)); Tint(hud, new Rect(20, 1022, 620, 46));
            place = Label(hud, "", 34, new Rect(40, 24, 700, 50), TextAlignmentOptions.TopLeft, Gold);
            purse = Label(hud, "", 26, new Rect(40, 70, 700, 40), TextAlignmentOptions.TopLeft);
            tracker = Label(hud, "", 25, new Rect(1360, 26, 520, 260), TextAlignmentOptions.TopRight);
            prompt = Label(hud, "", 30, new Rect(560, 900, 800, 50), TextAlignmentOptions.Center);
            foreach (var t in new[] { place, purse, tracker, prompt }) Shadow(t);
            var help = Label(hud, "WASD Move   Shift Run   E Interact   Tab Menu", 21, new Rect(40, 1032, 900, 36), TextAlignmentOptions.BottomLeft, new Color(1, 1, 1, .65f)); Shadow(help);
            var tr = Node("Toast", g.transform); Stretch(tr); toast = Label(tr, "", 32, new Rect(460, 56, 1000, 60), TextAlignmentOptions.Center, Gold); Shadow(toast);
            var f = Node("Fade", g.transform); Stretch(f); f.gameObject.AddComponent<Image>().color = Color.black; fade = f.gameObject.AddComponent<CanvasGroup>(); fade.alpha = 0; fade.blocksRaycasts = false;
            if (UnityEngine.Object.FindObjectOfType<EventSystem>() == null) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule)).transform.SetParent(parent);
        }
        public static RectTransform Node(string n, Transform p) { var g = new GameObject(n, typeof(RectTransform)); g.transform.SetParent(p, false); return (RectTransform)g.transform; }
        public static void Stretch(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
        /// Places by top-left pixel rect on a 1920x1080 layout.
        public static void Put(RectTransform r, Rect a) { r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(a.x, -a.y); r.sizeDelta = a.size; }
        /// A centred 1920x1080 page, so windows stay on screen at any aspect ratio.
        public static RectTransform Page(string n) { var r = Node(n, Root); r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, .5f); r.sizeDelta = new Vector2(1920, 1080); return r; }
        public static RectTransform Panel(Transform p, Rect a, Color? c = null)
        {
            var b = Node("Panel", p); Put(b, a); b.gameObject.AddComponent<Image>().color = new Color(.72f, .56f, .3f, .95f);
            var i = Node("Fill", b); Stretch(i); i.offsetMin = new Vector2(3, 3); i.offsetMax = new Vector2(-3, -3); i.gameObject.AddComponent<Image>().color = c ?? Ink; return i;
        }
        public static TMP_Text Label(Transform p, string s, float size, Rect a, TextAlignmentOptions al = TextAlignmentOptions.TopLeft, Color? c = null)
        {
            var r = Node("Text", p); Put(r, a); var t = r.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = s; t.fontSize = size; t.alignment = al; t.color = c ?? Cream; t.raycastTarget = false; return t;
        }
        static void Shadow(TMP_Text t) { var m = t.fontMaterial; m.EnableKeyword("UNDERLAY_ON"); m.SetColor("_UnderlayColor", new Color(0, 0, 0, .85f)); m.SetFloat("_UnderlayOffsetX", .6f); m.SetFloat("_UnderlayOffsetY", -.6f); m.SetFloat("_UnderlayDilate", .3f); }
        public static Image Picture(Transform p, Sprite s, Rect a)
        { var r = Node("Image", p); Put(r, a); var i = r.gameObject.AddComponent<Image>(); i.sprite = s; i.preserveAspect = true; i.raycastTarget = false; i.enabled = s != null; return i; }
        public static Image Bar(Transform p, Rect a, float v, Color c)
        {
            var b = Node("Bar", p); Put(b, a); b.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, .6f);
            var f = Node("Fill", b); Stretch(f); f.anchorMax = new Vector2(Mathf.Clamp01(v), 1); var i = f.gameObject.AddComponent<Image>(); i.color = c; return i;
        }
        public static void SetBar(Image i, float v) => i.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(v), 1);
        public static void Toast(string s) => toasts.Enqueue(s);
        public static void ClearToasts() { toasts.Clear(); toastT = 0; }

        public static void Tick()
        {
            toastT -= Time.unscaledDeltaTime;
            if (toastT <= 0) { if (toasts.Count > 0 && !Game.I.Fighting) { toast.text = toasts.Dequeue(); toastT = 2.1f; } else toast.text = ""; }
            toast.alpha = Mathf.Clamp01(toastT * 2);
            var g = Game.I; bool show = g.InWorld && !g.Busy; if (Hud.gameObject.activeSelf != show) Hud.gameObject.SetActive(show); if (!show) return;
            var s = g.State; var z = g.Zone; place.text = z ? z.title : ""; purse.text = $"{s.gold} gold";
            var f = PlayerController.I ? PlayerController.I.Focus : null; prompt.text = f != null ? $"<color=#F2CC73>[E]</color> {f.Prompt}" : "";
            var q = s.Tracked(); if (q == null) { var n = GameData.Quests.FirstOrDefault(x => x.main && s.Available(x)); tracker.text = n != null ? $"<color=#F2CC73>{n.title}</color>\nSpeak with {GameData.Npcs[n.giver].name}" : ""; }
            else tracker.text = $"<color=#F2CC73>{q.title}</color>\n" + (s.Ready(q) ? $"Return to {GameData.Npcs[q.turnIn].name}" : string.Join("\n", q.goals.Select((o, i) => o.text + (o.count > 1 ? $"  {s.Progress(q, i)}/{o.count}" : ""))));
            trackBack.SetActive(tracker.text.Length > 0);
        }

        public static IEnumerator Fade(float to, float t = .35f)
        { float a = fade.alpha; for (float e = 0; e < t; e += Time.unscaledDeltaTime) { fade.alpha = Mathf.Lerp(a, to, e / t); yield return null; } fade.alpha = to; }

        /// Dialogue box with typewriter text. Any line can be skipped with confirm or a click.
        public static IEnumerator Say(string who, Sprite face, IEnumerable<string> lines)
        {
            var pg = Page("Dialogue"); var box = Panel(pg, new Rect(230, 770, 1460, 250));
            float x = 40; if (face != null) { Picture(box, face, new Rect(28, 24, 180, 196)); x = 240; }
            if (!string.IsNullOrEmpty(who)) Label(box, who, 34, new Rect(x, 18, 900, 46), TextAlignmentOptions.TopLeft, Gold);
            var t = Label(box, "", 34, new Rect(x, 68, 1410 - x, 160)); var more = Label(box, "[E]", 24, new Rect(1370, 200, 70, 34), TextAlignmentOptions.Right, Gold);
            foreach (var l in lines)
            {
                t.text = l; t.maxVisibleCharacters = 0; more.enabled = false; yield return null; float n = 0;
                while (n < l.Length) { n += Time.unscaledDeltaTime * 55; t.maxVisibleCharacters = (int)n; if (Confirm || Take(Input.GetMouseButtonDown(0))) break; yield return null; }
                t.maxVisibleCharacters = 99999; more.enabled = true; yield return null;
                while (!(Confirm || Take(Input.GetMouseButtonDown(0)))) yield return null;
            }
            UnityEngine.Object.Destroy(pg.gameObject);
        }

        /// List picker for keyboard and mouse. Result is in UI.Choice, or -1 when cancelled.
        public static IEnumerator Choose(IList<Option> o, Rect a, bool cancel = true, Action<int> hover = null, string title = null, int start = 0, Transform parent = null, Func<bool> extra = null)
        {
            const float H = 50; Choice = -1; var pg = parent == null ? Page("Menu") : Node("Menu", parent); if (parent != null) Stretch(pg);
            var box = Panel(pg, a); float top = title != null ? 62 : 14; if (title != null) Label(box, title, 32, new Rect(24, 12, a.width - 48, 44), TextAlignmentOptions.TopLeft, Gold);
            int rows = Mathf.Max(1, Mathf.FloorToInt((a.height - top - 16) / H)), at = Mathf.Clamp(start, 0, Mathf.Max(0, o.Count - 1)), off = 0, shown = -1; float rep = 0;
            var L = new List<(Image bg, TMP_Text l, TMP_Text r)>();
            for (int i = 0; i < Mathf.Min(rows, o.Count); i++)
            {
                var r = Node("Row", box); Put(r, new Rect(12, top + i * H, a.width - 30, H - 4)); var bg = r.gameObject.AddComponent<Image>();
                L.Add((bg, Label(r, "", 28, new Rect(18, 5, a.width - 60, 38)), Label(r, "", 28, new Rect(18, 5, a.width - 66, 38), TextAlignmentOptions.TopRight, Gold)));
            }
            if (o.Count == 0) Label(box, "Nothing here.", 28, new Rect(30, top + 5, a.width - 60, 40), TextAlignmentOptions.TopLeft, Dim);
            yield return null; var mouse = Input.mousePosition;
            while (true)
            {
                if (extra != null && extra()) { Choice = -2; break; } if (TestPick >= 0) { at = Mathf.Min(TestPick, o.Count - 1); TestPick = -1; TestConfirm = true; }
                float v = Input.GetAxisRaw("Vertical"); int step = 0;
                if (Mathf.Abs(v) < .3f) rep = 0; else { if (rep <= 0) { step = v > 0 ? -1 : 1; rep = rep == 0 ? .32f : .1f; } rep -= Time.unscaledDeltaTime; if (rep == 0) rep = -.001f; }
                if (step != 0 && o.Count > 0) at = (at + step + o.Count) % o.Count;
                bool over = false;
                for (int i = 0; i < L.Count; i++) if (RectTransformUtility.RectangleContainsScreenPoint(L[i].bg.rectTransform, Input.mousePosition)) { over = true; if (Input.mousePosition != mouse || Input.GetMouseButtonDown(0)) at = off + i; }
                mouse = Input.mousePosition; if (Input.mouseScrollDelta.y != 0 && o.Count > 0) at = Mathf.Clamp(at - (int)Mathf.Sign(Input.mouseScrollDelta.y), 0, o.Count - 1);
                off = Mathf.Clamp(off, Mathf.Max(0, at - rows + 1), at);
                for (int i = 0; i < L.Count; i++) { var p = o[off + i]; bool sel = off + i == at; L[i].bg.color = sel ? new Color(.95f, .8f, .45f, .22f) : Color.clear; L[i].l.text = p.text; L[i].r.text = p.right ?? ""; L[i].l.color = !p.on ? Dim : sel ? Gold : Cream; }
                if (shown != at) { shown = at; if (o.Count > 0) hover?.Invoke(at); }
                if (o.Count > 0 && o[at].on && (Confirm || over && Take(Input.GetMouseButtonDown(0)))) { Choice = at; break; }
                if (cancel && Cancel) { Choice = -1; break; }
                yield return null;
            }
            UnityEngine.Object.Destroy(pg.gameObject);
        }
    }
}
