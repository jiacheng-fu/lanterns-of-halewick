using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Three short scenes for the chapter at home: the candle on the stones, the light over the sea, and supper.
    public static partial class Cutscene
    {
        static readonly string[] Friends = { "lyra", "tobin", "elise" };
        static Transform[] Company(Vector3[] at, Vector3 look, Transform root) { var l = new List<Transform> { Actor(GameData.Members["rowan"].sprite, at[0], look, root) }; int n = 1; foreach (var f in Friends) if (Game.I.State.party.Exists(m => m.id == f)) l.Add(Actor(GameData.Members[f].sprite, at[n++], look, root)); return l.ToArray(); }
        static IEnumerator Home(Stage s, Transform root, List<Renderer> gone)
        { yield return UI.Fade(1, s.skipped ? .3f : .9f); s.caption.text = Caption = ""; foreach (var r in gone) if (r) r.enabled = true; Object.Destroy(root.gameObject); yield return Game.I.Bring("Interiors", "HollinDoor"); Alone = false; Close(s); Sound.Music(Game.I.Zone.track); yield return UI.Fade(0, .9f); }

        /// Gran carries the big candle up to the oldest hearth on the coast, and lights it.
        public static IEnumerator HollinCandle()
        {
            var g = Game.I; yield return UI.Fade(1, .8f); Alone = true; yield return g.Bring("Hollin", "AtHollinDoor"); DayNight.Force = 19.6f; Sound.Music("moor"); var s = Open(); var root = new GameObject("The candle").transform; var mid = On(64, 15, 70); var gone = Clear(mid, 24); foreach (var c in Object.FindObjectsOfType<StoneCandle>()) c.Hold = true;
            var gran = Actor("Old-F-001", mid + new Vector3(3.4f, 0, 5), Vector3.back, root); var all = Company(new[] { mid + new Vector3(-1.6f, 0, 2.6f), mid + new Vector3(-3, 0, 3.4f), mid + new Vector3(2.4f, 0, 3.8f), mid + new Vector3(-.3f, 0, 4.4f) }, Vector3.back, root); yield return Settle(); g.StartCoroutine(UI.Fade(0, 1)); g.StartCoroutine(Stroll(gran, mid + new Vector3(.8f, 0, 1.9f), 1.1f));
            yield return Shot(s, mid + new Vector3(4, 2, 4), mid + new Vector3(0, 1, 1), 176, 180, 20, 17, 26, 18, 6.5f, "She carries it up herself, and nobody is allowed to help. It takes an hour. It takes the last of the daylight.");
            var glow = Lamp(mid + new Vector3(0, 2.4f, -1.4f), new Color(1, .74f, .36f), 22, 0, root); gran.GetComponent<CharacterSprite>().Face(Vector3.back);
            if (!s.skipped) { Sound.Play("spell", .5f); foreach (var c in Object.FindObjectsOfType<StoneCandle>()) { c.Hold = false; c.Now(); } yield return Shot(s, mid + new Vector3(.4f, 1, 1), mid + new Vector3(0, 1.4f, 0), 180, 180, 15, 12, 11, 8, 6.5f, "\"There,\" says Gran. \"Now it's somewhere.\"", t => glow.intensity = Mathf.Min(3.2f, t * 1.8f) * (1 + .06f * Mathf.Sin(t * 17))); }
            if (!s.skipped) yield return Shot(s, mid + Vector3.up * 1.5f, mid + new Vector3(0, 2.5f, -6), 180, 184, 12, 7, 20, 34, 6, "Far out on the moor, something lifts its head.", t => { if (t > 2.2f && t < 2.25f) Sound.Play("m_giant", .45f); });
            yield return Home(s, root, gone);
        }

        /// The whole party on the walk under the lamp, and the eighth light going round over the sea.
        public static IEnumerator HollinLit()
        {
            var g = Game.I; yield return UI.Fade(1, .8f); Alone = true; yield return g.Bring("Hollin", "AtHollinDoor"); DayNight.Force = 20.2f; Sound.Music("ending"); var s = Open(); var root = new GameObject("The eighth light").transform; var be = Object.FindObjectOfType<Beacon>(); var top = be ? be.transform.position : On(170, 14, 76) + Vector3.up * 12; var gone = Clear(top + Vector3.down * 12, 26);
            Vector3 Walk(float a) => top + new Vector3(Mathf.Sin(a * Mathf.Deg2Rad) * 1.95f, -.22f, Mathf.Cos(a * Mathf.Deg2Rad) * 1.95f); var all = Company(new[] { Walk(0), Walk(52), Walk(-52), Walk(82) }, Vector3.forward, root); var gran = Actor("Old-F-001", Walk(0), Vector3.forward, root); var set = new[] { 12f, 48, -44, 78 }; for (int i = 0; i < all.Length; i++) all[i].position = Walk(set[i]); gran.position = Walk(-14); yield return Settle(); g.StartCoroutine(UI.Fade(0, 1.2f));
            yield return Shot(s, top + Vector3.up * .8f, top + Vector3.up * .6f, 180, 180, 12, 9, 9, 8, 6.5f, "\"Two hundred and eleven,\" says somebody on the stairs. \"I never want to hear about it again,\" says Gran. \"Go on, love. It's your turn.\"");
            if (!s.skipped) yield return Shot(s, top + new Vector3(0, 0, 0), top + new Vector3(0, -2, 0), 184, 176, 10, 9, 22, 44, 8, "It comes up slowly, the way it always did. Then it goes out over the water, and round, and over the water again.", t => { DayNight.Force = 20.2f + t * .15f; });
            if (!s.skipped) yield return Shot(s, new Vector3(156, 7, 214), new Vector3(150, 7, 208), 178, 182, 22, 19, 34, 30, 6.5f, "Down in Hollin, one after another, people open their shutters. Nobody says anything. They just want it in the room.");
            if (!s.skipped) yield return Shot(s, top + new Vector3(4, 0, -4), top + new Vector3(0, 1, -6), 160, 176, 5, 3, 40, 52, 7, "You can count the lights of the whole coast from here, if the air is clear. Tonight the air is clear.");
            yield return Home(s, root, gone);
        }

        /// Supper, and then your own bed. Everybody is well in the morning.
        public static IEnumerator HollinSupper()
        {
            var g = Game.I; yield return UI.Fade(1, .8f); Alone = true; yield return g.Bring("Interiors", "HollinDoor"); DayNight.Force = 21; Sound.Music("ending"); var s = Open(); var root = new GameObject("Supper").transform; var c = new Vector3(1020, 0, 0); Vector3 L(float x, float z) => c + new Vector3(-x, 0, -z); var gone = Clear(c, 14);
            var table = L(.9f, -1); var gran = Actor("Old-F-001", table + new Vector3(0, 0, -1.25f), Vector3.forward, root); var all = Company(new[] { table + new Vector3(1.45f, 0, -.2f), table + new Vector3(-1.45f, 0, -.2f), table + new Vector3(-1.2f, 0, .95f), table + new Vector3(1.2f, 0, .95f) }, Vector3.right, root); foreach (var a in all) a.GetComponent<CharacterSprite>().Face(table - a.position); yield return Settle(); g.StartCoroutine(UI.Fade(0, 1));
            yield return Shot(s, table + new Vector3(1.5f, .8f, 0), table + Vector3.up * .7f, 184, 180, 24, 21, 11, 9, 7, "Fish soup. She was right about the coley. Nobody does the sum about how many days it has been fish soup.");
            if (!s.skipped) { gran.GetComponent<CharacterSprite>().Face(all[0].position - gran.position); yield return Shot(s, gran.position + new Vector3(.4f, .8f, .5f), gran.position + new Vector3(.4f, .8f, .5f), 180, 180, 17, 15, 7, 6.4f, 7, "\"You were such a careful little boy,\" says Gran. \"You used to ask me what I'd do if you got lost. I said I'd leave a light on.\""); }
            if (!s.skipped) yield return Shot(s, all[0].position + Vector3.up * .7f, all[0].position + Vector3.up * .7f, 180, 180, 16, 14, 7, 6, 5.5f, "\"It works,\" you say.");
            yield return UI.Fade(1, s.skipped ? .3f : 1); s.caption.text = "";
            if (!s.skipped)
            {   // your own bed, under your own window
                foreach (var a in all) Object.Destroy(a.gameObject); Object.Destroy(gran.gameObject); var bed = L(-3.9f, .75f) + Vector3.up * .72f; var me = Actor(GameData.Members["rowan"].sprite, bed, Vector3.forward, root); me.position = bed; me.GetComponent<CharacterSprite>().Lying = true; gran = Actor("Old-F-001", L(-2.4f, .5f), Vector3.right, root); yield return Settle(); g.StartCoroutine(UI.Fade(0, 1));
                yield return Shot(s, L(-3.2f, .4f) + Vector3.up * .8f, L(-3.4f, .5f) + Vector3.up * .8f, 180, 178, 23, 20, 9, 7, 7, "The bed is too short now. You fit in it anyway. Every so often the light goes past the window, and round, and comes back."); yield return UI.Fade(1, 1.4f); s.caption.text = "";
            }
            var st = g.State; st.Pass(Mathf.Repeat(8 - st.hour, 24)); st.Stamp("rest"); foreach (var m in st.party) m.Restore(); st.SetFlag("home"); yield return Home(s, root, gone); UI.Toast("Morning. There is porridge.", "stew"); g.Save();
        }
    }
}
