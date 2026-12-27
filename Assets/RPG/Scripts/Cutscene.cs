using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// Story scenes played with the real map and characters: letterbox, camera moves, captions and credits.
    public static class Cutscene
    {
        static bool Skip => Input.GetKeyDown(KeyCode.Escape) || UI.TestConfirm; static float Ease(float t) => Mathf.SmoothStep(0, 1, Mathf.Clamp01(t));
        /// White text on black, one line at a time.
        public static IEnumerator Pages(params string[] lines)
        {
            var pg = UI.Node("Pages", UI.Top.parent); UI.Stretch(pg); foreach (var l in lines)
            {
                var t = UI.Label(pg, l, 40, new Rect(0, 0, 1300, 200), TMPro.TextAlignmentOptions.Center); Middle(t.rectTransform); for (float e = 0; e < 4.2f; e += Time.unscaledDeltaTime) { t.alpha = Mathf.Min(1, e * 1.4f, (4.2f - e) * 1.4f); if (UI.Confirm && e > .3f) break; yield return null; }
                Object.Destroy(t.gameObject);
            }
            Object.Destroy(pg.gameObject);
        }
        static void Middle(RectTransform r) => r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, .5f);

        class Stage { public RectTransform top, low; public TMPro.TMP_Text caption; public bool skipped; }
        static Stage Open()
        {
            Game.I.InCutscene = true; UI.Hud.gameObject.SetActive(false); var s = new Stage(); foreach (bool up in new[] { true, false }) { var b = UI.Node("Bar", UI.Top); b.anchorMin = new Vector2(0, up ? 1 : 0); b.anchorMax = new Vector2(1, up ? 1 : 0); b.pivot = new Vector2(.5f, up ? 1 : 0); b.sizeDelta = new Vector2(0, 0); b.gameObject.AddComponent<Image>().color = Color.black; if (up) s.top = b; else s.low = b; }
            s.caption = UI.Label(UI.Top, "", 34, new Rect(0, 0, 1500, 110), TMPro.TextAlignmentOptions.Center); var r = s.caption.rectTransform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, 0); r.anchoredPosition = new Vector2(0, 14); UI.Shadow(s.caption); return s;
        }
        static void Close(Stage s) { foreach (Transform t in UI.Top) Object.Destroy(t.gameObject); if (CameraRig.I) CameraRig.I.Script = null; DayNight.Force = null; Game.I.InCutscene = false; }
        static IEnumerator Shot(Stage s, Vector3 a, Vector3 b, float yawA, float yawB, float pitchA, float pitchB, float distA, float distB, float time, string text, System.Action<float> each = null)
        {
            s.caption.text = text; for (float t = 0; t < time; t += Time.unscaledDeltaTime)
            {
                float k = Ease(t / time); if (CameraRig.I) CameraRig.I.Script = (Vector3.Lerp(a, b, k), Mathf.Lerp(yawA, yawB, k), Mathf.Lerp(pitchA, pitchB, k), Mathf.Lerp(distA, distB, k)); s.caption.alpha = Mathf.Min(1, t * 1.5f, (time - t) * 1.5f); float bar = Mathf.MoveTowards(s.top.sizeDelta.y, 118, Time.unscaledDeltaTime * 200); s.top.sizeDelta = s.low.sizeDelta = new Vector2(0, bar);
                each?.Invoke(t); if (Skip && t > .4f) { UI.TestConfirm = false; s.skipped = true; yield break; } yield return null;
            }
        }
        static Transform Actor(string sheet, Vector3 at, Vector3 look, Transform root)
        { var g = new GameObject("Actor", typeof(SpriteRenderer)); g.transform.SetParent(root); if (Zone.Snap(at, 3, out var h)) at = h; g.transform.position = at; var c = g.AddComponent<CharacterSprite>(); c.material = PlayerController.I.sprite.material; c.sheet = sheet; c.Reload(); c.Face(look); return g.transform; }
        static void Rocket(Vector3 at) { var c = Color.HSVToRGB(Random.value, .65f, 1); Sparks.Emit(at, c, 70, 11, .5f, 1.5f); Sparks.Emit(at, Color.white, 14, 4, .35f, .8f); Sound.Play("m_giant", .25f, .3f); }

        public static IEnumerator Ending()
        {
            var g = Game.I; yield return UI.Fade(1, 1.2f); Sound.Music("ending"); DayNight.Force = 21.5f; var s = Open(); var root = new GameObject("Ending").transform; var mid = new Vector3(211, 4.2f, 167); if (Zone.Snap(mid, 6, out var hit)) mid = hit;
            var hidden = Object.FindObjectsOfType<Hero>().SelectMany(h => h.GetComponentsInChildren<Renderer>()).Concat(Object.FindObjectsOfType<Npc>().Where(n => Vector3.Distance(n.transform.position, mid) < 11).SelectMany(n => n.GetComponentsInChildren<Renderer>())).Where(r => r.enabled).ToList(); foreach (var r in hidden) r.enabled = false; var party = g.State.party; for (int i = 0; i < party.Count; i++) Actor(party[i].Def.sprite, mid + new Vector3((i - (party.Count - 1) / 2f) * -1.5f, 0, 0), Vector3.forward, root);
            var crowd = new[] { "Noble-F-02", "Old-M-001", "Adult-F-006", "Child-M-001", "Child-F-001", "Adult-F-004", "Bard-M-01", "Fighter-M-02", "Healer-M-01", "Child-F-002" }; for (int i = 0; i < crowd.Length; i++) { int side = i % 2 * 2 - 1; float a = side * Mathf.Lerp(24, 80, i / 2 / 4f); var o = Quaternion.Euler(0, a, 0) * Vector3.back * 4.4f; Actor(crowd[i], mid + o, -o, root); }
            float next = 0; void Sky(float t) { if ((next -= Time.unscaledDeltaTime) < 0) { next = Random.Range(.25f, .8f); var c = Camera.main.transform; Rocket(c.position + c.forward * Random.Range(24, 40) + c.right * Random.Range(-13f, 13f) + c.up * Random.Range(1f, 8f)); } }
            for (int i = 0; i < 5; i++) yield return null; g.StartCoroutine(UI.Fade(0, 1.6f)); var dock = new Vector3(196, 3, 190); yield return Shot(s, dock, new Vector3(214, 5, 182), 180, 172, 20, 24, 26, 30, 8, "That night every lantern in Port Halewick was lit, from the market to the last plank of the pier.");
            if (!s.skipped) yield return Shot(s, mid + Vector3.right * 6, mid, 172, 180, 34, 30, 26, 15, 8, "Maren gave a speech. Nobody heard it over Marta shouting that the stew was ready.");
            if (!s.skipped) yield return Shot(s, mid, mid + Vector3.up * .3f, 180, 180, 26, 18, 13, 9, 8, "Nobody asked what the heroes would do next.", null);
            if (!s.skipped) yield return Shot(s, mid + Vector3.up * .5f, mid + Vector3.up * 7, 180, 180, 18, -8, 11, 20, 11, "For once, nobody needed them to do anything at all.", Sky);
            yield return UI.Fade(1, 1.4f); s.caption.text = ""; yield return Credits(); foreach (var r in hidden) if (r) r.enabled = true; Object.Destroy(root.gameObject); Close(s); g.State.SetFlag("ending"); g.State.hour = 9; g.Save(); Sound.Music(g.Zone.track); yield return UI.Fade(0, 1);
            yield return UI.Say(null, null, new[] { "Thank you for playing. The world stays open: finish your quests, and ask around about the dragon on the mountain." });
        }

        public static IEnumerator Credits()
        {
            var pg = UI.Node("Credits", UI.Top.parent); UI.Stretch(pg); UI.Block(pg, new Rect(-400, -300, 2720, 1700), new Color(.02f, .03f, .07f, .8f)); var st = Game.I.State; var logo = Resources.Load<Texture2D>("logo"); if (logo) { var im = UI.Picture(pg, Sprite.Create(logo, new Rect(0, 0, logo.width, logo.height), Vector2.one / 2), new Rect(0, 0, 560, 560)); Middle(im.rectTransform); for (float e = 0; e < 3.4f; e += Time.unscaledDeltaTime) { im.color = new Color(1, 1, 1, Mathf.Min(1, e, (3.4f - e) * 1.5f)); if (Skip) { UI.TestConfirm = false; break; } yield return null; } Object.Destroy(im.gameObject); }
            int h = (int)(st.playTime / 3600), min = (int)(st.playTime / 60) % 60; string C(string head, string body) => $"<size=30><color=#FFD680>{head}</color></size>\n{body}\n\n"; string roll = "<size=42><color=#FFD680>A game by</color></size>\n<size=64>Brian Fu</size>\n\n\n" + C("CREATED, DESIGNED AND DIRECTED BY", "Brian Fu") + C("THE PARTY", string.Join("\n", st.party.Select(m => $"{m.Def.name}, level {m.level} {m.Def.role.ToLower()}"))) + C("YOUR JOURNEY", $"{h} h {min:00} min\n{st.quests.Count(q => q.done)} of {GameData.Quests.Length} quests finished\n{st.Total("kill_")} foes defeated") + C("WORLD ART", "Top-Down City by Manufactura K4\nMedieval Village MegaKit by Quaternius") + C("CHARACTERS", "Svetlana Kushnariova (Cabbit)") + C("MONSTERS", "Stephen Challener (Redshrike)\nwith MrBeast, Surt, Blarumyrran, Sharm, Zabin and LordNeo\nHosted by OpenGameArt.org") + C("ANIMALS", "Daniel Eddeland\nbluecarrot16") + C("ICONS", "Henrique Lazarini (7Soul1)\nDelapouite and Lorc, game-icons.net") + C("MUSIC", "Juhani Junkala\ncynicmusic\nZane Little Music\nBrandon Morris\nyd\npebonius") + C("SOUND", "artisticdude, Kenney, TinyWorlds, RandomMind, Rango Mango, LokiF") + C("TYPEFACES", "Almendra by Ana Sanfelippo\nAlegreya by Juan Pablo del Peral") + "\n\n<size=54><color=#FFD680>THE END</color></size>";
            var t = UI.Label(pg, roll, 28, new Rect(0, 0, 1200, 400), TMPro.TextAlignmentOptions.Top); var r = t.rectTransform; r.anchorMin = r.anchorMax = new Vector2(.5f, 0); r.pivot = new Vector2(.5f, 1); float tall = t.GetPreferredValues(roll, 1200, 0).y; r.sizeDelta = new Vector2(1200, tall); float end = tall + 470; for (float y = 0; y < end; y += Time.unscaledDeltaTime * (Input.anyKey ? 420 : 72)) { r.anchoredPosition = new Vector2(0, y); if (Skip) { UI.TestConfirm = false; break; } yield return null; }
            for (float e = 0; e < 1.5f; e += Time.unscaledDeltaTime) { t.alpha = 1 - e / 1.5f; yield return null; } Object.Destroy(pg.gameObject);
        }
    }
}
