using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// Story scenes played with the real map and characters: letterbox, camera moves, captions and credits.
    public static partial class Cutscene
    {
        static bool Skip => Skipper.Now || UI.TestConfirm; static float Ease(float t) => Mathf.SmoothStep(0, 1, Mathf.Clamp01(t));
        /// White text on black, one line at a time.
        public static IEnumerator Pages(params string[] lines)
        {
            var pg = UI.Node("Pages", UI.Top.parent); UI.Stretch(pg); var dark = pg.gameObject.AddComponent<Image>(); dark.color = new Color(.02f, .02f, .05f, 0); foreach (var l in lines)
            {
                var t = UI.Label(pg, l, 40, new Rect(0, 0, 1300, 200), TMPro.TextAlignmentOptions.Center); Middle(t.rectTransform); for (float e = 0; e < 4.2f; e += Time.unscaledDeltaTime) { dark.color = new Color(.02f, .02f, .05f, Mathf.Min(.95f, dark.color.a + Time.unscaledDeltaTime * 3)); t.alpha = Mathf.Min(1, e * 1.4f, (4.2f - e) * 1.4f); if ((UI.Confirm || UI.Click) && e > .3f) break; yield return null; }
                Object.Destroy(t.gameObject);
            }
            Object.Destroy(pg.gameObject);
        }
        static void Middle(RectTransform r) => r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, .5f);

        class Stage { public RectTransform top, low; public TMPro.TMP_Text caption; public bool skipped; }
        static Stage Open()
        {
            Game.I.InCutscene = true; UI.Hud.gameObject.SetActive(false); var s = new Stage(); foreach (bool up in new[] { true, false }) { var b = UI.Node("Bar", UI.Top); b.anchorMin = new Vector2(0, up ? 1 : 0); b.anchorMax = new Vector2(1, up ? 1 : 0); b.pivot = new Vector2(.5f, up ? 1 : 0); b.sizeDelta = new Vector2(0, 0); b.anchoredPosition = new Vector2(0, up ? 3 : -3); b.gameObject.AddComponent<Image>().color = Color.black; if (up) s.top = b; else s.low = b; }
            s.caption = UI.Label(UI.Top, "", 34, new Rect(0, 0, 1500, 110), TMPro.TextAlignmentOptions.Center); var r = s.caption.rectTransform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, 0); r.anchoredPosition = new Vector2(0, 14); UI.Shadow(s.caption); return s;
        }
        static void Close(Stage s) { foreach (Transform t in UI.Top) Object.Destroy(t.gameObject); if (CameraRig.I) CameraRig.I.Script = null; DayNight.Force = null; Game.I.InCutscene = false; }
        static IEnumerator Shot(Stage s, Vector3 a, Vector3 b, float yawA, float yawB, float pitchA, float pitchB, float distA, float distB, float time, string text, System.Action<float> each = null)
        {
            s.caption.text = Caption = text; for (float t = 0; t < time; t += Time.unscaledDeltaTime)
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
            var g = Game.I; yield return UI.Fade(1, 1.2f); Alone = true; Sound.Music("ending"); DayNight.Force = 21.5f; var s = Open(); var root = new GameObject("Ending").transform; var mid = new Vector3(211, 4.2f, 167); if (Zone.Snap(mid, 6, out var hit)) mid = hit;
            var hidden = Object.FindObjectsOfType<Hero>().SelectMany(h => h.GetComponentsInChildren<Renderer>()).Concat(Object.FindObjectsOfType<Npc>().Where(n => Vector3.Distance(n.transform.position, mid) < 11).SelectMany(n => n.GetComponentsInChildren<Renderer>())).Where(r => r.enabled).ToList(); foreach (var r in hidden) r.enabled = false; var party = g.State.party; for (int i = 0; i < party.Count; i++) Actor(party[i].Def.sprite, mid + new Vector3((i - (party.Count - 1) / 2f) * -1.5f, 0, 0), Vector3.forward, root);
            var crowd = new[] { "Noble-F-02", "Old-M-001", "Adult-F-006", "Child-M-001", "Child-F-001", "Adult-F-004", "Bard-M-01", "Fighter-M-02", "Healer-M-01", "Child-F-002" }; for (int i = 0; i < crowd.Length; i++) { int side = i % 2 * 2 - 1; float a = side * Mathf.Lerp(24, 80, i / 2 / 4f); var o = Quaternion.Euler(0, a, 0) * Vector3.back * 4.4f; Actor(crowd[i], mid + o, -o, root); }
            float next = 0; void Sky(float t) { if ((next -= Time.unscaledDeltaTime) < 0) { next = Random.Range(.25f, .8f); var c = Camera.main.transform; Rocket(c.position + c.forward * Random.Range(24, 40) + c.right * Random.Range(-13f, 13f) + c.up * Random.Range(1f, 8f)); } }
            for (int i = 0; i < 5; i++) yield return null; g.StartCoroutine(UI.Fade(0, 1.6f)); yield return Shot(s, new Vector3(194, 3, 192), new Vector3(199, 3, 188), 176, 182, 22, 20, 32, 26, 8, "That night every lantern in Port Halewick was lit, from the market to the last plank of the pier.");
            if (!s.skipped) yield return Shot(s, mid + Vector3.right * 6, mid, 172, 180, 34, 30, 26, 15, 8, "Maren gave a speech. Nobody heard it over Marta shouting that the stew was ready.");
            if (!s.skipped) yield return Shot(s, mid, mid + Vector3.up * .3f, 180, 180, 26, 18, 13, 9, 8, "Finnian sang the whole ballad. It has nineteen verses, and people stayed for all of them.", null);
            {   // what became of the other lands, for those who went there
                string there = string.Join(" ", new[] { ("tw4", "Six goblins and a pig came in by the west gate, with nine jars of honey."), ("l4", "On the north head somebody lit a lamp, and then waved it."), ("r3", "At the Red Stair there was a lamp in every door, and somebody very tall was counting them.") }.Where(x => g.State.Done(x.Item1)).Select(x => x.Item2)); if (there != "" && !s.skipped) yield return Shot(s, mid + Vector3.left * 5, mid + Vector3.right, 188, 178, 24, 22, 20, 15, there.Length > 100 ? 12 : 8, there);
            }
            if (!s.skipped) yield return Shot(s, mid + Vector3.up * .5f, mid + Vector3.up * 7, 180, 180, 18, -8, 11, 20, 9, "For once, nobody needed them to do anything at all.", Sky);
            if (!s.skipped)
            {   // the eighth light answers
                var end = On(135, 3, 83); var far = new Vector3(78, 10, -42); Actor("Fighter-M-01", end, new Vector3(-.4f, 0, -1), root);   /* the last plank on the east side of the town, looking up the inlet */ var eighth = Lamp(far, new Color(1, .82f, .5f), 60, 0, root); var star = new GameObject("The eighth light").AddComponent<SpriteRenderer>(); star.transform.SetParent(root); star.transform.position = far; star.sprite = UI.Skin("glow"); var glass = Object.FindObjectOfType<Beacon>()?.GetComponentInChildren<MeshRenderer>(true); star.sharedMaterial = glass ? new Material(glass.sharedMaterial.shader) : Canvas.GetDefaultCanvasMaterial(); if (glass) star.sharedMaterial.SetColor("_TintColor", new Color(1, .86f, .6f, .9f)); var core = Object.Instantiate(star.gameObject, star.transform).GetComponent<SpriteRenderer>(); core.transform.localPosition = Vector3.zero; core.transform.localScale = Vector3.one * .4f; star.color = new Color(1, .85f, .55f, 0); yield return Shot(s, end + new Vector3(.7f, 1.1f, -.4f), end + new Vector3(.85f, 1.4f, -.5f), 212, 210, 5, 3, 9, 10, 9, "And far up the coast, where it had been dark for weeks, an eighth light came on.", t => { float k = Mathf.Clamp01((t - 2.5f) * .5f); star.color = core.color = new Color(1, .9f, .7f, k); star.transform.rotation = Camera.main.transform.rotation; star.transform.localScale = Vector3.one * (10 + 1.5f * Mathf.Sin(t * 2.2f)) * (.3f + .7f * k); eighth.intensity = 4 * k; });
            }
            foreach (var r in hidden) if (r) r.enabled = true; hidden.Clear(); if (!s.skipped) yield return Woken(s); yield return UI.Fade(1, 1.4f); s.caption.text = ""; yield return Credits(); yield return g.Bring(Game.FirstScene, null); foreach (var r in hidden) if (r) r.enabled = true; if (root) Object.Destroy(root.gameObject); Alone = false; Close(s); g.State.SetFlag("ending"); g.State.SetFlag("chapter_6"); g.State.hour = 9; g.Save(); Sound.Music(g.Zone.track); yield return UI.Fade(0, 1);
            yield return UI.Say(null, null, new[] { "A letter came with the morning boat. \"Lamp's lit. Soup's on. No hurry. Bring a fish. Gran.\"", "Thank you for playing. The world stays open: light the lamps you missed, finish your quests, and ask Yorun on Frostpeak about the mountain.", "And when you are ready, go home. The fog is off the inlet: take the rowing boat from the harbour, and row north to Hollin Point." });
        }

        public static IEnumerator Credits()
        {
            var pg = UI.Node("Credits", UI.Top.parent); UI.Stretch(pg); UI.Block(pg, new Rect(-400, -300, 2720, 1700), new Color(.02f, .03f, .07f, .8f)); var st = Game.I.State; var logo = Resources.Load<Texture2D>("logo"); if (logo) { var im = UI.Picture(pg, Sprite.Create(logo, new Rect(0, 0, logo.width, logo.height), Vector2.one / 2), new Rect(0, 0, 560, 560)); Middle(im.rectTransform); for (float e = 0; e < 3.4f; e += Time.unscaledDeltaTime) { im.color = new Color(1, 1, 1, Mathf.Min(1, e, (3.4f - e) * 1.5f)); if (Skip) { UI.TestConfirm = false; break; } yield return null; } Object.Destroy(im.gameObject); }
            int h = (int)(st.playTime / 3600), min = (int)(st.playTime / 60) % 60; string C(string head, string body) => $"<size=30><color=#FFD680>{head}</color></size>\n{body}\n\n"; string roll = "<size=42><color=#FFD680>A game by</color></size>\n<size=64>Brian Fu</size>\n\n\n" + C("CREATED, DESIGNED AND DIRECTED BY", "Brian Fu") + C("THE PARTY", string.Join("\n", st.party.Select(m => $"{m.Def.name}, level {m.level} {m.Def.role.ToLower()}"))) + C("YOUR JOURNEY", $"{h} h {min:00} min\n{st.quests.Count(q => q.done)} of {GameData.Quests.Length} quests finished\n{st.Total("kill_")} foes defeated") + C("WORLD ART", "Top-Down City by Manufactura K4\nMedieval Village MegaKit by Quaternius\nRock from ambientCG.com") + C("CHARACTERS", "Svetlana Kushnariova (Cabbit)\nMore townspeople by diamonddmgirl, based on her work") + C("MONSTERS", "Stephen Challener (Redshrike)\nwith MrBeast, Surt, Blarumyrran, Sharm, Zabin and LordNeo\nBalmer\nMadjestiko, William.Thompsonj, AntumDeluge,\nOne Man Army and Moo_\nHosted by OpenGameArt.org") + C("ANIMALS", "Daniel Eddeland\nbluecarrot16") + C("ICONS", "Henrique Lazarini (7Soul1)\nDelapouite and Lorc, game-icons.net") + C("MUSIC", "Jonathan Shaw (www.jshaw.co.uk)\nMatthew Pablo (www.matthewpablo.com)\nJohan Brodd (jobromedia)\nHitCtrl\nElyvilon\nPhilemon Weber (Helmet)\nDamiano Baldoni\nYubatake\nWilliam Hector\nRandomMind, cleytonkauffman, spring-spring, Umplix\nJuhani Junkala, cynicmusic, Zane Little Music\nBrandon Morris, yd and pebonius\nTitles, licences and changes are in CREDITS.txt") + C("SOUND", "artisticdude, Kenney, TinyWorlds, RandomMind, Rango Mango, LokiF\n\nFrom freesound.org:\nnickmaysoundmusic, AnthonyRamirez, Garuda1982, felix.blume, TRP\nAlex_hears_things, guyburns, zazz.sound.design, clement.bernardeau, bruno.auzet\nkyles, RealSquink, ahriik, skyko, faxfaxfax\nsound368, Vrymaa, qubodup, fudgealtoid, NaturesTemper\nSacha.Julien, tinga, JohnsonBrandEditing, _o_utofbounds, surrey_film\negomassive, DBMARSH, basedMedia, satoristudios3, esperar\nJoMungus, BenjaminNelan, Joao_Janz, Sadiquecat, Za-Games\nBlankened, wjl, misosound, yottasounds, InMotionAudio\nlotteria001, Aurelon, Breviceps, 13712885766, sushiman2000\nmichael_grinnell, el_boss, Masgame, phuonglamb, steffcaffrey\nAuDRoger, TheSupremeMuffinPooter, swordofkings128") + C("TYPEFACES", "Almendra by Ana Sanfelippo\nAlegreya by Juan Pablo del Peral") + "\n\n<size=54><color=#FFD680>THE END</color></size>";
            var t = UI.Label(pg, roll, 28, new Rect(0, 0, 1200, 400), TMPro.TextAlignmentOptions.Top); var r = t.rectTransform; r.anchorMin = r.anchorMax = new Vector2(.5f, 0); r.pivot = new Vector2(.5f, 1); float tall = t.GetPreferredValues(roll, 1200, 0).y; r.sizeDelta = new Vector2(1200, tall); float end = tall + 470; for (float y = 0; y < end; y += Time.unscaledDeltaTime * (Input.anyKey ? 420 : 72)) { r.anchoredPosition = new Vector2(0, y); if (Skip) { UI.TestConfirm = false; break; } yield return null; }
            for (float e = 0; e < 1.5f; e += Time.unscaledDeltaTime) { t.alpha = 1 - e / 1.5f; yield return null; } Object.Destroy(pg.gameObject);
        }
    }
}
