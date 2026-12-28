using System.Collections;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// A good place to cast a line. Strike when the float goes under, then stop the needle in the green three times.
    public class FishSpot : Attraction
    {
        public Vector3 water; float ripple; public static bool TestCatch; public static string Last;
        static bool Hit => UI.Confirm || Input.GetMouseButtonDown(0);
        public override string Prompt => "Cast a line"; public override bool Waiting => S.Fresh(id, 5); public override bool Usable => base.Usable && Waiting && !Boat.Current;
        protected override void Update()
        {
            base.Update(); if (!Game.I || Far > 34 || !Waiting) return; if ((ripple -= Time.deltaTime) > 0) return; ripple = Random.Range(.5f, 1.8f); var o = Random.insideUnitCircle * 1.1f; Ring(water + new Vector3(o.x, .04f, o.y), Random.Range(.35f, .7f));   // fish rising
        }
        static void Ring(Vector3 at, float size) => Fx.Play("rune", at, size, new Color(.85f, .97f, 1, .5f), 0, false, true, 14);
        static Sprite dot; static Sprite Float { get { if (dot) return dot; string[] a = { "..w..", ".www.", ".rrr.", "rrrrr", ".rrr." }; var t = new Texture2D(5, 5, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point }; for (int y = 0; y < 5; y++) for (int x = 0; x < 5; x++) { char c = a[4 - y][x]; t.SetPixel(x, y, c == '.' ? Color.clear : c == 'w' ? new Color(1, .98f, .92f) : new Color(.86f, .16f, .12f)); } t.Apply(); return dot = Sprite.Create(t, new Rect(0, 0, 5, 5), new Vector2(.5f, .3f), 18); } }
        FishDef Pick()
        {
            string r = Region; bool night = DayNight.IsNight; var all = GameData.Fish.Where(f => f.zones.Contains(r) && (!f.night || night)).ToList(); if (all.Count == 0) all.Add(GameData.Fish[0]); float luck = S.Has("fortune") ? .5f : 1; float W(FishDef f) => 1 / Mathf.Pow(f.price, luck) * (f.night ? 2.2f : 1); float sum = all.Sum(W), v = Random.value * sum; foreach (var f in all) if ((v -= W(f)) <= 0) return f; return all[0];
        }
        public override void Interact() => Game.I.Run(Cast());
        IEnumerator Cast()
        {
            Face(water); var p = PlayerController.I; var line = new GameObject("Line").AddComponent<LineRenderer>(); line.material = new Material(Shader.Find("Sprites/Default")); line.widthMultiplier = .025f; line.startColor = line.endColor = new Color(1, 1, 1, .7f); line.positionCount = 9; line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; var bob = new GameObject("Float").AddComponent<SpriteRenderer>(); bob.sprite = Float; bob.sharedMaterial = Combat.FlatMaterial; var pg = UI.Page("Fishing"); var hint = UI.Label(pg, "", 28, new Rect(560, 930, 800, 44), TMPro.TextAlignmentOptions.Center); UI.Shadow(hint);
            Vector3 hand = p.transform.position + Vector3.up * 1.5f + Combat.Flat(water - p.transform.position).normalized * .55f, at = hand; void Draw() { if (!bob) return; bob.transform.position = at; if (Camera.main) bob.transform.rotation = Camera.main.transform.rotation; for (int i = 0; i < 9; i++) { float k = i / 8f; line.SetPosition(i, Vector3.Lerp(hand, at, k) + Vector3.down * Mathf.Sin(k * Mathf.PI) * .25f); } }
            void End() { if (line) { Destroy(line.material); Destroy(line.gameObject); } if (bob) Destroy(bob.gameObject); if (pg) Destroy(pg.gameObject); if (p) p.sprite.Pose = -1; }
            p.sprite.Pose = 4; Sound.Any("swing", 3, .4f); for (float t = 0; t < .5f; t += Time.unscaledDeltaTime) { float k = t / .5f; at = Vector3.Lerp(hand, water, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 1.6f; Draw(); yield return null; } at = water; Sound.Play("move", .5f, .3f); Ring(water, .6f); Sparks.Emit(water, new Color(.8f, .95f, 1), 8, 2, .12f);
            var f = Pick(); hint.text = "Wait for the float to go under"; float wait = TestCatch ? .1f : Random.Range(1.4f, 4.6f) * (1 - .5f * Shower.Wet), nib = wait * Random.Range(.35f, .7f); bool early = false; for (float t = 0; t < wait; t += Time.unscaledDeltaTime) { bool nibble = Mathf.Abs(t - nib) < .16f; at = water + Vector3.up * (Mathf.Sin(t * 3) * .03f - (nibble ? .06f : 0)); Draw(); if (t > .3f && Hit) { early = true; break; } yield return null; }
            if (early) { End(); UI.Toast("Too soon. It was only looking."); Sound.Play("cancel", .5f); yield break; }
            hint.text = UI.K("E", "A") + "   Strike!"; hint.color = UI.Gold; Sound.Play("move", .9f, .1f); CombatHud.Say(water, "!", UI.Gold, 1.4f); Ring(water, .9f); Sparks.Emit(water, new Color(.8f, .95f, 1), 14, 2.6f, .14f); bool hit = false; float grace = Mathf.Lerp(1, .6f, f.hard); for (float t = 0; t < grace && !hit; t += Time.unscaledDeltaTime) { at = water + Vector3.down * .28f; Draw(); yield return null; hit = Hit || TestCatch; }
            if (!hit) { End(); UI.Toast("It took the bait and left."); Sound.Play("cancel", .5f); yield break; }
            // the pull
            const float W = 620; var panel = UI.Glass(pg, new Rect(640, 846, W + 40, 74)); var track = UI.Block(panel, new Rect(20, 22, W, 30), new Color(.1f, .07f, .06f, .85f), "bar", 12); var good = UI.Block(panel, new Rect(20, 22, 100, 30), new Color(.45f, .8f, .38f, .95f), "bar", 12); var needle = UI.Block(panel, new Rect(20, 14, 8, 46), new Color(1, .94f, .8f)); var pips = Enumerable.Range(0, 3).Select(i => UI.Block(panel, new Rect(W / 2 - 32 + i * 34, -30, 22, 22), new Color(0, 0, 0, .55f), "disc")).ToArray(); hint.text = UI.K("E", "A") + "   Pull when the needle is in the green"; hint.color = UI.Cream;
            int won = 0, lost = 0; float x = 0, zone = .5f, wide = Mathf.Lerp(.26f, .13f, f.hard), sweep = Mathf.Lerp(.75f, 1.35f, f.hard), e = 0; zone = Random.Range(.25f, .75f); while (won < 3 && lost < 2)
            {
                e += Time.unscaledDeltaTime; x = Mathf.PingPong(e * sweep, 1); float z = zone + Mathf.Sin(e * 1.3f) * .07f * f.hard, w = wide * (1 - won * .12f); UI.Put(good.rectTransform, new Rect(20 + (z - w / 2) * W, 22, w * W, 30)); UI.Put(needle.rectTransform, new Rect(16 + x * W, 14, 8, 46)); at = water + new Vector3(Mathf.Sin(e * 9) * .25f, -.1f, Mathf.Cos(e * 7) * .15f); Draw(); if (Random.value < .1f) Sparks.Emit(water, new Color(.8f, .95f, 1), 2, 2, .12f); yield return null; if (!pg) { End(); yield break; }
                if (TestCatch && Mathf.Abs(x - z) < w * .4f || Hit) { if (Mathf.Abs(x - z) < w / 2) { pips[won].color = UI.Gold; won++; Sound.Play("confirm", .7f, .05f); zone = Random.Range(.2f, .8f); Sparks.Emit(water, new Color(.8f, .95f, 1), 12, 3, .15f); } else { lost++; Sound.Play("cancel", .6f); hint.text = lost < 2 ? "The line creaks. One more slip and it's gone." : ""; needle.color = new Color(1, .5f, .4f); } }
            }
            if (won < 3) { End(); UI.Toast("The line went slack."); yield break; }
            var q = p.transform.position + Vector3.up * 1.9f; var catch0 = new GameObject("Catch").AddComponent<SpriteRenderer>(); catch0.sprite = UI.Icon(f.id); catch0.sharedMaterial = Combat.FlatMaterial; catch0.transform.localScale = Vector3.one * Mathf.Lerp(1.4f, 2.6f, f.max / 120f); for (float t = 0; t < .45f; t += Time.unscaledDeltaTime) { float k = t / .45f; catch0.transform.position = Vector3.Lerp(water, q, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 1.2f; if (Camera.main) catch0.transform.rotation = Camera.main.transform.rotation; yield return null; }
            int cm = Mathf.RoundToInt(Mathf.Lerp(f.min, f.max, Mathf.Pow(Random.value, 1.6f))); bool first = S.Tally("fish_" + f.id) == 0, best = cm > S.Tally("cm_" + f.id); S.Add(f.id); S.Count("fish_" + f.id, 1); S.Best("cm_" + f.id, cm); Last = f.id; Sound.Play("quest", .6f); p.sprite.Pose = 3; hint.text = $"{f.name}, {cm} cm" + (first ? "   <color=#FFD680>New catch!</color>" : best ? "   <color=#FFD680>Your longest yet</color>" : ""); panel.parent.gameObject.SetActive(false); for (float t = 0; t < (TestCatch ? .2f : 1.5f) && !(t > .3f && Hit); t += Time.unscaledDeltaTime) yield return null; Destroy(catch0.gameObject); End();
            if (first) { int n = GameData.Fish.Count(o => S.Tally("fish_" + o.id) > 0), xp = 15 + (int)(f.hard * 60); foreach (var m in S.party) m.GainXp(xp); UI.Toast($"{n} of {GameData.Fish.Length} kinds of fish. +{xp} XP", f.id); if (n == GameData.Fish.Length) { S.gold += 1500; S.Add("elixir", 2); UI.Toast("Every fish in the country! +1500 gold", "gold"); } } S.Count("pool_" + id, 1); if (S.Tally("pool_" + id) >= 6) { S.Count("pool_" + id, -S.Tally("pool_" + id)); S.Stamp(id); UI.Toast("The water has gone quiet. Try again later."); } GameState.Notify();
        }
    }
}
