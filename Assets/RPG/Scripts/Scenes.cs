using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// The scenes that carry the story: how it begins, what happens at the end of every chapter, and how friends join.
    public static partial class Cutscene
    {
        public static bool Alone;   // the party keeps out of the picture
        public static string Caption { get; private set; } = "";   // for tests
        /// A figure cut from a monster sheet that stands or walks through a scene and always faces the camera.
        class Puppet : MonoBehaviour
        {
            public Vector3 to; public float speed, tall; float size; SpriteRenderer sr; Sprite rest; Sprite[] moves;
            public void Set(string monster, float height) { tall = height; sr = gameObject.AddComponent<SpriteRenderer>(); rest = sr.sprite = SpriteBank.Monster(monster); sr.sharedMaterial = PlayerController.I.sprite.material; size = height / (rest.rect.height * .92f / SpriteBank.PixelsPerUnit); to = transform.position; }
            void LateUpdate()
            {
                var c = Camera.main; if (!c) return; var d = to - transform.position; d.y = 0; bool on = d.magnitude > .05f && speed > 0; if (on) { var p = transform.position + d.normalized * Mathf.Min(d.magnitude, speed * Time.unscaledDeltaTime); if (Zone.Snap(p, 1.5f, out var h)) p.y = h.y; transform.position = p; sr.flipX = Vector3.Dot(d, c.transform.right) < 0; }
                transform.rotation = Quaternion.Euler(0, c.transform.eulerAngles.y, 0); float up = CameraRig.Tall(c, transform.position) * (1 + .015f * Mathf.Sin(Time.unscaledTime * 2.4f)); transform.localScale = new Vector3(size, size * up, 1);
            }
        }
        static Puppet Red(Vector3 at, Transform root) { var g = new GameObject("The woman in red"); g.transform.SetParent(root); if (Zone.Snap(at, 3, out var h)) at = h; g.transform.position = at; var p = g.AddComponent<Puppet>(); p.Set("witch", 1.75f); return p; }
        /// Somebody walks from here to there.
        static IEnumerator Stroll(Transform who, Vector3 to, float speed = 1.7f)
        {
            var c = who.GetComponent<CharacterSprite>(); while (who) { var d = to - who.position; d.y = 0; if (d.magnitude < .08f) break; var p = who.position + d.normalized * Mathf.Min(d.magnitude, speed * Time.unscaledDeltaTime); if (Zone.Snap(p, 1.5f, out var h)) p.y = h.y; who.position = p; c.Velocity = d.normalized * speed; yield return null; } if (c) c.Velocity = Vector3.zero;
        }
        static Light Lamp(Vector3 at, Color c, float range, float power, Transform root) { var l = new GameObject("Lamp").AddComponent<Light>(); l.transform.SetParent(root); l.transform.position = at; l.type = LightType.Point; l.color = c; l.range = range; l.intensity = power; return l; }
        /// Everybody who would be in the way steps out of the picture.
        static List<Renderer> Clear(Vector3 mid, float r) { var l = Object.FindObjectsOfType<Npc>().Where(n => Vector3.Distance(n.transform.position, mid) < r).SelectMany(n => n.GetComponentsInChildren<Renderer>()).Where(x => x.enabled).ToList(); foreach (var x in l) x.enabled = false; return l; }
        static Vector3 On(float x, float y, float z) => Zone.Snap(new Vector3(x, y, z), 5, out var h) ? h : new Vector3(x, y, z);

        // ---------------------------------------------------------------- how it begins
        public static readonly Vector3 Rock = new Vector3(185, 8, 296.6f);
        /// No light behind the panes of a tower whose lamp has gone out.
        static void Dead(Vector3 top)
        {
            var b = new MaterialPropertyBlock(); foreach (var r in Object.FindObjectsOfType<MeshRenderer>())
            {
                if (r.bounds.SqrDistance(top) > 9) continue; var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) if (ms[i] && (ms[i].name.Contains("Glass") || ms[i].name.Contains("Ember") || ms[i].name.Contains("Window"))) { r.GetPropertyBlock(b, i); b.SetColor("_EmissionColor", Color.black); b.SetColor("_Color", new Color(.1f, .12f, .19f)); r.SetPropertyBlock(b, i); }
            }
        }
        public static IEnumerator Opening()
        {
            var g = Game.I; Alone = true; bool skip = false; Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
            // Hollin Point: a tower on a rock, at night, with its lamp burning
            yield return g.Bring(Game.FirstScene, null); DayNight.Force = 22; Sound.Music("title"); var s = Open(); var root = new GameObject("Opening").transform; var gone = Clear(Rock, 16); foreach (var b in Object.FindObjectsOfType<BossSpot>()) b.gameObject.SetActive(false); var beacon = Object.FindObjectOfType<Beacon>(); if (beacon) beacon.quest = "";
            for (float t = 0; t < .8f; t += Time.unscaledDeltaTime) yield return null; var top = beacon ? beacon.transform.position : Rock + Vector3.up * 12; g.StartCoroutine(UI.Fade(0, 1.4f));
            yield return Shot(s, top + V(1, -4, -6), top + V(1, -3, -6), 335, 350, 10, 8, 40, 34, 6.5f, "You grew up in a lighthouse. Hollin Point, the last light on the coast."); skip = s.skipped;
            var door = On(181.5f, 4, 296); foreach (var l in Object.FindObjectsOfType<Light>()) if (l.type == LightType.Point && (l.transform.position - door).magnitude < 17) { l.color *= .42f; l.range *= .8f; }   // the lens is so close to the lamps here that they would burn the picture out. The scene is loaded anew afterwards
            var gran = Actor("Old-F-001", door, Vector3.forward, root); if (!skip) { yield return Shot(s, gran.position + Vector3.up * .8f, gran.position + Vector3.up * .7f, 180, 178, 34, 31, 15, 12, 6, "Your gran kept the lamp, and she had one rule. It never goes out."); skip = s.skipped; }
            if (!skip) { var red = Red(door + V(-4.5f, 0, 2.5f), root); red.to = gran.position + V(-1.3f, 0, .5f); red.speed = .8f; gran.GetComponent<CharacterSprite>().Face(V(-1, 0, .4f)); yield return Shot(s, gran.position + V(-1.4f, .8f, 0), gran.position + V(-.7f, .7f, 0), 178, 182, 32, 30, 14, 11, 6.5f, "One night a woman in red knocked, and asked for a bed. Gran made her soup."); skip = s.skipped; }
            if (!skip) { yield return Shot(s, top + V(0, -3, -6), top + V(0, -2, -6), 350, 356, 8, 7, 34, 30, 5.5f, "In the morning the lamp was cold.", t => { DayNight.Force = 5.9f + Mathf.Clamp01(t / 4.5f) * 1.7f; if (t > 1.4f && beacon && beacon.quest != "m5") { beacon.quest = "m5"; Dead(top); } }); skip = s.skipped; }
            yield return UI.Fade(1, skip ? .3f : .9f); s.caption.text = "";
            if (!skip)
            {   // the room under the lamp
                Object.Destroy(root.gameObject); yield return g.Bring("Interiors", "IsleDoor"); Sound.Music("title"); root = new GameObject("Opening").transform; var mid = V(600, 0, 0); gone = Clear(mid, 14); var bed = V(603.6f, .72f, -.55f); gran = Actor("Old-F-001", bed, Vector3.forward, root); gran.position = bed; gran.GetComponent<CharacterSprite>().Lying = true; var me = Actor("Fighter-M-01", V(602.2f, 0, .5f), V(1, 0, -.8f), root); for (float t = 0; t < .5f; t += Time.unscaledDeltaTime) yield return null; g.StartCoroutine(UI.Fade(0, 1));
                yield return Shot(s, V(602.6f, .8f, 0), V(603, .7f, -.2f), 184, 178, 24, 21, 9, 7, 6, "And Gran would not wake up. She breathes. She dreams. Nothing you do can reach her."); skip = s.skipped;
                if (!skip) { var c = me.GetComponent<CharacterSprite>(); c.Face(Vector3.forward); yield return Shot(s, me.position + Vector3.up * .7f, me.position + Vector3.up * .8f, 180, 180, 16, 14, 7, 6, 6.5f, "The neighbours sit with her. She has an old friend in Port Halewick, so you took her sword and the first boat south."); skip = s.skipped; }
                yield return UI.Fade(1, .7f); s.caption.text = "";
            }
            // the harbour, in the evening light
            Object.Destroy(root.gameObject); yield return g.Bring(Game.FirstScene, null); DayNight.Force = null; var at = PlayerController.I ? PlayerController.I.transform.position : V(191.5f, 2.2f, 197); for (float t = 0; t < .6f; t += Time.unscaledDeltaTime) yield return null; g.StartCoroutine(UI.Fade(0, 1));
            if (!skip) { yield return Shot(s, V(199, 3, 188), V(194, 3, 192), 184, 180, 20, 23, 30, 26, 6.5f, "Somebody is putting out the lights of this coast. Somebody here must know who."); skip = s.skipped; }
            Alone = false; if (!skip) yield return Shot(s, at + V(1.5f, 1, -1.5f), at + Vector3.up * .8f, 180, 180, 26, 26, 22, 16, 3, ""); Close(s); yield return Tale.Card(1);
        }

        // ---------------------------------------------------------------- the end of a chapter
        public static IEnumerator Between(int n)
        {
            var g = Game.I; if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != Game.FirstScene) yield break; yield return UI.Fade(1, .7f); var s = Open(); var root = new GameObject("Between").transform; Vector3 V(float x, float y, float z) => new Vector3(x, y, z); var mid = On(211, 4.2f, 167); var gone = new List<Renderer>(); Alone = true; Coroutine walk = null; void In() => g.StartCoroutine(UI.Fade(0, .9f));
            if (n == 1)
            {
                DayNight.Force = 23.5f; Sound.Music("ruins"); gone = Clear(mid, 13); var red = Red(mid + V(7, 0, 5), root); yield return Settle(); In(); yield return Shot(s, V(194, 3, 191), V(199, 3, 188), 176, 180, 22, 20, 30, 26, 6, "The carts are moving again. Halewick sleeps well that night.");
                red.to = mid + V(.8f, 0, 1.6f); red.speed = 1.5f; if (!s.skipped) yield return Shot(s, mid + V(3, .8f, 2), mid + V(1, .8f, 1), 184, 180, 22, 19, 17, 13, 6, "So nobody sees who comes walking through the square."); if (!s.skipped) yield return Shot(s, red.transform.position + Vector3.up * .8f, red.transform.position + Vector3.up * 1.4f, 180, 176, 14, 8, 8, 10, 6.5f, "She stands under the Great Lantern for a long time, looking up. When the watch comes round, there is nobody there.");
            }
            else if (n == 2)
            {
                DayNight.Force = 20.4f; gone = Clear(mid, 10); var maren = Actor("Noble-F-02", mid + V(.9f, 0, .9f), V(-1, 0, -.4f), root); var me = Actor("Fighter-M-01", mid + V(-.8f, 0, .9f), V(1, 0, -.4f), root); yield return Settle(); In(); yield return Shot(s, mid + V(0, .8f, 1), mid + V(0, .9f, .8f), 176, 180, 20, 17, 13, 10, 6.5f, "\"My grandmother said it was built before the town was,\" says Maren. \"Lights first. Houses after.\"");
                if (!s.skipped) yield return Shot(s, mid + V(0, 1.2f, 0), mid + V(0, 4.5f, -1), 180, 180, 16, 4, 12, 15, 6.5f, "\"There are seven. One in every land on this coast. They aren't for ships. They keep something asleep.\""); if (!s.skipped) yield return Shot(s, V(136, 5, 86), V(124, 5, 72), 198, 204, 14, 11, 26, 30, 6.5f, "\"And one more, far up the coast, to watch over the seven. That one was yours.\"");
            }
            else if (n == 3)
            {
                DayNight.Force = 21; Sound.Music("ending"); var pier = On(196, 3, 199); var me = Actor("Fighter-M-01", pier, Vector3.forward, root); var maren = Actor("Noble-F-02", pier + V(1.3f, 0, .1f), Vector3.forward, root); var beacon = Object.FindObjectOfType<Beacon>(); yield return Settle(); In(); yield return Shot(s, V(199, 3, 188), V(195, 3, 192), 184, 180, 20, 22, 26, 30, 6, "You can count them now, from the end of the pier. People come out in the evening just to do it.");
                if (!s.skipped) yield return Shot(s, pier + V(.6f, .9f, 0), pier + V(.6f, 1, 0), 184, 180, 18, 14, 11, 8, 6, "\"Look at that,\" says Maren. \"There's nowhere left to be dark in.\""); var glow = Lamp(On(340, 12, 152) + Vector3.up * 9, new Color(1, .12f, .08f), 60, 0, root); if (!s.skipped) { Sound.Music("ruins"); yield return Shot(s, V(314, 11, 162), V(322, 12, 156), 178, 184, 20, 14, 34, 38, 7, "Except one place. Over the forest, where the old ruins are, the sky has gone red.", t => glow.intensity = Mathf.Clamp01((t - 1) * .5f) * (2 + .4f * Mathf.Sin(t * 3))); }
            }
            else if (n == 4)
            {
                DayNight.Force = 19.2f; Sound.Music("ruins"); gone = Clear(mid, 12); var me = Actor("Fighter-M-01", mid + V(0, 0, 1), Vector3.forward, root); var folk = new[] { "Old-M-001", "Adult-F-006", "Child-M-001", "Adult-M-008", "Adult-F-004" }; var all = folk.Select((f, i) => Actor(f, mid + Quaternion.Euler(0, -70 + i * 35, 0) * Vector3.back * 3.6f, Vector3.left + Vector3.back * .3f, root)).ToList(); yield return Settle(); In(); float next = .6f;
                yield return Shot(s, mid + V(5, 1, 0), mid + V(0, 1, 0), 184, 180, 26, 24, 20, 17, 6, "Halfway through the evening, the ground moves.", t => { if (t > next) { next += .7f; CameraRig.Kick(.5f); if (next < 3) Sound.Play("m_giant", .35f, .1f); } });
                if (!s.skipped) { var glow = Lamp(On(340, 12, 152) + Vector3.up * 9, new Color(1, .12f, .08f), 66, 2.6f, root); yield return Shot(s, V(318, 11, 160), V(326, 12, 154), 180, 186, 18, 12, 34, 40, 6, "Far off in the ruins, something very large stands up.", t => { if (t > 1.5f && t < 1.6f) CameraRig.Kick(.8f); }); }
                if (!s.skipped) yield return Shot(s, me.position + Vector3.up * .8f, me.position + Vector3.up * .9f, 180, 180, 16, 13, 9, 6, 7, "And in your head, quite clearly, Gran says: \"I can't hold this door for ever, love.\"");
            }
            yield return UI.Fade(1, s.skipped ? .3f : .8f); if (walk != null) g.StopCoroutine(walk); Caption = ""; foreach (var r in gone) if (r) r.enabled = true; Object.Destroy(root.gameObject); Alone = false; Close(s); Sound.Music(g.Zone.track); g.StartCoroutine(UI.Fade(0, 1.2f));
        }
        static IEnumerator Settle() { for (int i = 0; i < 6; i++) yield return null; }

        // ---------------------------------------------------------------- friends
        /// Lyra has been watching from the trees, and comes along at once instead of waiting in town.
        public static IEnumerator LyraJoins()
        {
            var q = GameData.Quest("s1"); var p = PlayerController.I; var root = new GameObject("Lyra comes").transform; var at = p.transform.position; Vector3 from = at + Vector3.right * 6, near = at + Vector3.right * 1.4f; foreach (float a in new[] { 0f, 180, 30, 150, 60, 120, 210, 330 }) { var d = Quaternion.Euler(0, a, 0) * Vector3.right; if (Zone.Snap(at + d * 6, 1, out var f) && Zone.Snap(at + d * 1.4f, .6f, out var h) && Zone.Reachable(at, f)) { from = f; near = h; break; } }
            var lyra = Actor(GameData.Members["lyra"].sprite, from, near - from, root); Fx.Play("fireburst", from, 1, null, 0, false, false, 13); p.sprite.Face(from - at); yield return Stroll(lyra, near, 3); lyra.GetComponent<CharacterSprite>().Face(at - near); yield return UI.Say("Lyra", SpriteBank.Face(GameData.Members["lyra"].sprite), q.complete); Sound.Play("levelup", .8f); var won = Game.I.State.Complete(q); Object.Destroy(root.gameObject); if (Game.I.State.follow == "s1") Game.I.State.follow = null; yield return UI.Say(null, null, won); if (Game.I.State.Active("m2")) UI.Toast("Now for the goblins", "m_main"); GameState.Notify();
        }

        // ---------------------------------------------------------------- how it ends
        /// Hollin Point, the same night. Leaves the screen black.
        static IEnumerator Woken(Stage s)
        {
            var g = Game.I; yield return UI.Fade(1, .9f); s.caption.text = ""; yield return g.Bring("Interiors", "IsleDoor"); Sound.Music("ending"); var root = new GameObject("Woken").transform; var gone = Clear(new Vector3(600, 0, 0), 14); var bed = new Vector3(603.6f, .72f, -.55f); var gran = Actor("Old-F-001", bed, Vector3.forward, root); gran.position = bed; var c = gran.GetComponent<CharacterSprite>(); c.Lying = true; yield return Settle(); g.StartCoroutine(UI.Fade(0, 1));
            yield return Shot(s, new Vector3(602.8f, .8f, 0), new Vector3(603, .8f, -.2f), 182, 180, 22, 20, 8, 7, 4.5f, "An hour before that, at Hollin Point, an old woman had opened her eyes."); if (!s.skipped) { c.Lying = false; gran.position = On(602.3f, 0, .3f); c.Face(Vector3.forward); yield return Shot(s, gran.position + Vector3.up * .7f, gran.position + Vector3.up * .8f, 180, 180, 16, 14, 7, 6, 6, "\"Right,\" says Gran. \"Who let my lamp go out?\""); } yield return UI.Fade(1, 1.2f); s.caption.text = ""; foreach (var r in gone) if (r) r.enabled = true; Object.Destroy(root.gameObject);
        }
    }
}
