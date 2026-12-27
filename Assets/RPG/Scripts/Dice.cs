using System.Collections;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Three Lanterns, the tavern dice game: roll three, throw any again once, best hand takes the pot. Three of a kind beats a pair, a pair beats none.
    public class Dice : Attraction
    {
        public string host = "The regular"; public override string Prompt => "Play Three Lanterns"; public override void Interact() => Game.I.Run(Play());
        /// What a hand is worth: kind first, then the matching number, then the rest.
        public static int Worth(int[] d) { var g = d.GroupBy(v => v).OrderByDescending(x => x.Count()).ThenByDescending(x => x.Key).ToArray(); int n = g[0].Count(); return n == 3 ? 1000 + g[0].Key * 10 : n == 2 ? 500 + g[0].Key * 10 + g[1].Key : d.Sum(); }
        static string Name(int[] d) { int w = Worth(d); return w >= 1000 ? "Three lanterns!" : w >= 500 ? "A pair" : "Total " + w; } static int Roll => Random.Range(1, 7);
        public static int[] Again(int[] d, int mode) => mode == 0 ? d.ToArray() : mode == 3 ? d.Select(_ => Roll).ToArray() : d.Select((v, i) => (v, i)).OrderBy(x => d.Count(o => o == x.v) > 1 ? 1 : 0).ThenBy(x => x.v).Select((x, k) => (x.i, k < mode ? Roll : x.v)).OrderBy(x => x.i).Select(x => x.Item2).ToArray();
        static readonly Vector2[][] Pips = { new[] { new Vector2(1, 1) }, new[] { new Vector2(0, 0), new Vector2(2, 2) }, new[] { new Vector2(0, 0), new Vector2(1, 1), new Vector2(2, 2) }, new[] { new Vector2(0, 0), new Vector2(2, 0), new Vector2(0, 2), new Vector2(2, 2) }, new[] { new Vector2(0, 0), new Vector2(2, 0), new Vector2(1, 1), new Vector2(0, 2), new Vector2(2, 2) }, new[] { new Vector2(0, 0), new Vector2(2, 0), new Vector2(0, 1), new Vector2(2, 1), new Vector2(0, 2), new Vector2(2, 2) } };
        static void Die(Transform p, float x, float y, int v, bool lit) { var b = UI.Block(p, new Rect(x, y, 104, 104), lit ? new Color(1, .9f, .6f) : Color.white, "key", 14); foreach (var o in Pips[v - 1]) UI.Block(b.transform, new Rect(20 + o.x * 24, 20 + o.y * 24, 16, 16), v == 1 ? new Color(.72f, .16f, .12f) : new Color(.2f, .13f, .1f), "disc"); }
        IEnumerator Play()
        {
            int stake = 0; while (true)
            {
                yield return UI.Choose(new[] { new Option("Play for 10", null, S.gold >= 10, "gold"), new Option("Play for 50", null, S.gold >= 50, "gold"), new Option("Play for 200", null, S.gold >= 200, "gold"), new Option("The rules"), new Option("Leave the table") }, new Rect(660, 330, 600, 350), true, null, "Three Lanterns", 0); int c = UI.Choice; if (c == 3) { yield return UI.Say(host, null, new[] { "Three dice each. You may throw some of them again, once. Three of a kind is lanterns and beats everything. A pair beats no pair. Otherwise, count the pips.", "Ties go to the house. The house is my hat." }); continue; } if (c < 0 || c > 3) yield break; stake = c == 0 ? 10 : c == 1 ? 50 : 200; S.gold -= stake; GameState.Notify();
                var me = new[] { Roll, Roll, Roll }; var foe = new[] { Roll, Roll, Roll }; RectTransform pg = null; void Draw(int[] a, int[] b, string s) { if (pg) Destroy(pg.gameObject); pg = UI.Page("Dice"); UI.Backdrop(pg, .5f); var box = UI.Panel(pg, new Rect(460, 170, 1000, 470)); UI.Title(box, host, 30, new Rect(60, 40, 400, 44)); UI.Title(box, "You", 30, new Rect(60, 250, 400, 44)); for (int i = 0; i < 3; i++) { Die(box, 340 + i * 130, 40, b[i], b.Count(v => v == b[i]) > 1); Die(box, 340 + i * 130, 250, a[i], a.Count(v => v == a[i]) > 1); } UI.Label(box, Name(b), 27, new Rect(750, 74, 230, 40)); UI.Label(box, Name(a), 27, new Rect(750, 284, 230, 40)); UI.Label(box, s, 28, new Rect(60, 390, 880, 44), TMPro.TextAlignmentOptions.Center); }
                IEnumerator Shake() { for (int i = 0; i < 9; i++) { Draw(new[] { Roll, Roll, Roll }, new[] { Roll, Roll, Roll }, ""); Sound.Play("move", .5f, .3f); yield return new WaitForSecondsRealtime(.06f); } }
                yield return Shake(); Draw(me, foe, $"{stake * 2} gold on the table. Throw again?"); yield return UI.Choose(new[] { new Option("Keep them all"), new Option("Throw the lowest again"), new Option("Throw the two lowest again"), new Option("Throw all three again") }, new Rect(660, 670, 600, 250), false, null, null, Worth(me) >= 1000 ? 0 : 1); int m = Mathf.Max(0, UI.Choice);
                int w = Worth(foe), their = w >= 1000 ? 0 : w >= 500 ? 1 : 3; if (m > 0 || their > 0) yield return Shake(); me = Again(me, m); foe = Again(foe, their); int a1 = Worth(me), b1 = Worth(foe); bool win = a1 > b1; S.Count(win ? "dicewon" : "dicelost", 1); if (win) S.gold += stake * 2; Draw(me, foe, win ? $"<color=#9FE8A0>You take the pot: {stake * 2} gold</color>" : a1 == b1 ? "A tie. The hat wins." : "Theirs is better. The hat fills up."); Sound.Play(win ? "coin" : "cancel", .8f); GameState.Notify(); yield return null; while (!UI.Confirm && !UI.Cancel && !Input.GetMouseButtonDown(0)) yield return null; if (pg) Destroy(pg.gameObject);
            }
        }
    }
}
