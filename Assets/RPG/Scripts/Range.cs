using System.Collections;
using UnityEngine;

namespace RPG
{
    /// Archery butts: five arrows, a sight that will not hold still, and a prize for a good eye.
    public class Range : Attraction
    {
        public Transform butt; public static bool TestShoot; public override string Prompt => "Try the archery butts"; public override void Interact() => Game.I.Run(Shoot()); static Texture2D face;
        static Texture2D Rings { get { if (face) return face; const int N = 256; face = new Texture2D(N, N, TextureFormat.RGBA32, false); var c = new[] { new Color(.96f, .8f, .3f), new Color(.8f, .2f, .16f), new Color(.25f, .45f, .66f), new Color(.17f, .13f, .13f), new Color(.93f, .89f, .8f) }; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float r = new Vector2(x - 127.5f, y - 127.5f).magnitude / 127.5f; var q = r > 1 ? Color.clear : r > .975f ? new Color(.3f, .2f, .12f) : c[Mathf.Min(4, (int)(r * 5))] * (.93f + .07f * Mathf.PerlinNoise(x * .13f, y * .5f)); if (r <= 1) q.a = 1; if (r < .97f && Mathf.Abs(r * 10 - Mathf.Round(r * 10)) < .06f) q = Color.Lerp(q, new Color(.2f, .14f, .1f), .35f); face.SetPixel(x, y, q); } face.Apply(); return face; } }
        void Start() { if (!butt) return; var g = new GameObject("Face").AddComponent<SpriteRenderer>(); g.transform.SetParent(butt, false); g.sprite = Sprite.Create(Rings, new Rect(0, 0, 256, 256), Vector2.one / 2, 210); if (PlayerController.I) g.sharedMaterial = PlayerController.I.sprite.material; }
        public static int Score(float r) => r > 1 ? 0 : Mathf.Clamp(10 - (int)(r * 10), 1, 10);
        IEnumerator Shoot()
        {
            Face(butt ? butt.position : transform.position); int best = S.Tally("archery"); yield return UI.Choose(new[] { new Option("Five arrows", "10", S.gold >= 10, "gold"), new Option("Not today") }, new Rect(1090, 600, 600, 210), true, null, best > 0 ? $"Your best: {best} of 50" : "The archery butts"); if (UI.Choice != 0) yield break; S.gold -= 10; int total = 0; var pg = UI.Page("Archery"); UI.Backdrop(pg, .45f); var frame = UI.Panel(pg, new Rect(660, 150, 600, 700));
            var t = UI.Node("Target", frame); UI.Put(t, new Rect(60, 80, 480, 480)); var im = t.gameObject.AddComponent<UnityEngine.UI.RawImage>(); im.texture = Rings; var head = UI.Title(frame, "Arrow 1 of 5", 32, new Rect(40, 26, 520, 46), TMPro.TextAlignmentOptions.Center); var foot = UI.Label(frame, UI.K("E", "A") + "  Loose", 28, new Rect(40, 590, 520, 44), TMPro.TextAlignmentOptions.Center); var sight = UI.Node("Sight", t); sight.anchorMin = sight.anchorMax = sight.pivot = Vector2.one / 2; sight.sizeDelta = new Vector2(60, 60); foreach (var (w, h) in new[] { (60, 4), (4, 60) }) { var b = UI.Block(sight, new Rect(30 - w / 2f, 30 - h / 2f, w, h), new Color(1, 1, 1, .95f)); b.gameObject.AddComponent<UnityEngine.UI.Outline>().effectColor = new Color(0, 0, 0, .8f); }
            for (int i = 0; i < 5; i++)
            {
                float a = Random.Range(0, 9f), fast = 1.5f + i * .32f, e = 0; Vector2 at = default; head.text = $"Arrow {i + 1} of 5"; yield return null; while (true) { e += Time.unscaledDeltaTime; at = new Vector2(Mathf.Sin(e * fast * 1.31f + a) * .78f + Mathf.Sin(e * fast * 2.9f) * .14f, Mathf.Sin(e * fast + a * 2) * .78f + Mathf.Cos(e * fast * 2.3f) * .12f); sight.anchoredPosition = at * 240; if (!pg) yield break; if (UI.Confirm || Input.GetMouseButtonDown(0) || TestShoot && at.magnitude < .25f) break; yield return null; }
                int s = Score(at.magnitude); total += s; Sound.Play("swing3", .6f); yield return new WaitForSecondsRealtime(TestShoot ? .02f : .12f); Sound.Any("hit", 3, .5f); var hole = UI.Block(t, new Rect(240 + at.x * 240 - 9, 240 - at.y * 240 - 9, 18, 18), new Color(.12f, .08f, .06f), "disc"); UI.Block(hole.transform, new Rect(5, 5, 8, 8), new Color(.95f, .85f, .5f), "disc"); foot.text = s == 10 ? "Dead centre!" : s == 0 ? "Wide." : $"{s}    <color=#FFD680>{total}</color> so far"; sight.gameObject.SetActive(false); yield return new WaitForSecondsRealtime(TestShoot ? .05f : .55f); sight.gameObject.SetActive(true); sight.SetAsLastSibling();
            }
            sight.gameObject.SetActive(false); int prize = total >= 46 ? 90 : total >= 40 ? 50 : total >= 32 ? 25 : total >= 24 ? 12 : 0; head.text = $"{total} of 50"; foot.text = prize > 0 ? $"You win {prize} gold" : "Better luck tomorrow."; S.gold += prize; if (total > best) { S.Best("archery", total); if (total >= 40 && best < 40) { S.Add("feather", 3); UI.Toast("Won three black feathers for the hat", "feather"); foreach (var m in S.party) m.GainXp(60); } } Sound.Play(prize > 0 ? "coin" : "cancel", .8f); GameState.Notify(); yield return null; for (float w = 0; w < (TestShoot ? .1f : 99) && !UI.Confirm && !UI.Cancel && !Input.GetMouseButtonDown(0); w += Time.unscaledDeltaTime) yield return null; if (pg) Destroy(pg.gameObject);
        }
    }
}
