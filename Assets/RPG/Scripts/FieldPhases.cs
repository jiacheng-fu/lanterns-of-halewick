using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

namespace RPG
{
    /// The second half of a great fight. At half its health each great foe cries out, the light changes, and from then on it does one more thing that nobody else does.
    /// Each of these says what it is, shows on the ground where it lands, and leaves its owner open for a moment when you have the answer to it.
    public partial class FieldEnemy
    {
        class Half
        {
            public string cry, tip, icon; public int[] plain; public System.Func<FieldEnemy, Hero, float, IEnumerator> move;   // plain: which of the common blows suit it. 1 slam, 2 shots, 3 charge, 4 two swipes
            public string art = "darkburst"; public float size = 1; public bool own;   // what its blows look like where they land. own: the picture has its own colours
        }
        static readonly Dictionary<string, Half> Halves = new Dictionary<string, Half>
        {
            { "rusk", new Half { cry = "THE TOLL HAS GONE UP!", tip = "Stand in the gold ring to pay ten gold. Everybody else pays with a bruise", icon = "gold", plain = new[] { 1, 3, 4, 4 }, art = "dust", size = 1.3f, own = true, move = (f, h, q) => f.TollBooth(q) } },
            { "warlord", new Half { cry = "BRING THE OIL!", tip = "Lamp oil on a short fuse. Keep clear, and let him run into it himself", icon = "m_goal", plain = new[] { 1, 3, 4, 4 }, art = "dust", size = 1.3f, own = true, move = (f, h, q) => f.Barrels(q) } },
            { "golem", new Half { cry = "The hill wakes up", tip = "Its stones roll back to it. Do not stand between a stone and the giant", icon = "core", plain = new[] { 1, 1, 3, 4 }, art = "dust", size = 1.4f, own = true, move = (f, h, q) => f.Homecoming(q) } },
            { "crow", new Half { cry = "It laughs, in your voice", tip = "The shadow follows you until it stops. Then roll: she gets her beak stuck", icon = "feather", plain = new[] { 2, 3, 4 }, move = (f, h, q) => f.CalledByName(q) } },
            { "drowned", new Half { cry = "HARD TO PORT! ALL OF YOU!", tip = "The anchor goes round in a wide ring. Close beside him it cannot reach you", icon = "tide_in", plain = new[] { 1, 2, 3, 4 }, art = "wave", size = .3f, move = (f, h, q) => f.Anchor(q) } },
            { "kraken", new Half { cry = "It is still hungry", tip = "It breathes in. Walk away from its mouth, and it bites on nothing", icon = "tentacle", plain = new[] { 1, 2, 4 }, art = "wave", size = .3f, move = (f, h, q) => f.Swallow(q) } },
            { "mirelord", new Half { cry = "HUSH. NOW IT SINGS FOR YOU", tip = "The bell strikes one side, then the other. Stay by the middle and step across", icon = "bellmire", plain = new[] { 1, 2, 4 }, art = "smoke", size = .9f, move = (f, h, q) => f.DingDong(q) } },
            { "witch", new Half { cry = "Then I will light them myself", tip = "Step on the red candles to put them out", icon = "sigil", plain = new[] { 2, 2, 4 }, move = (f, h, q) => f.Candles(q) } },
            { "sunwyrm", new Half { cry = "The sand goes quiet", tip = "She is listening. Do not take a single step, and she cannot find you", icon = "censerthirst", plain = new[] { 1, 2, 3, 4 }, art = "dust", size = 1.3f, own = true, move = (f, h, q) => f.Listening(q) } },
            { "reddrake", new Half { cry = "The rock under it begins to glow", tip = "It is holding its breath. Hit it, quickly, and it chokes on its own fire", icon = "s_blaze", plain = new[] { 1, 2, 3 }, art = "fireburst", size = .8f, own = true, move = (f, h, q) => f.HeldBreath(q) } },
            { "demon", new Half { cry = "ENOUGH. NOW ALL OF IT.", tip = "That is Gran's light. Walk with it until the harvest is over", icon = "m_light", plain = new[] { 1, 2, 3, 4 }, art = "flame", size = .9f, own = true, move = (f, h, q) => f.HerLight(q) } },
            { "dragon", new Half { cry = "THE WIND COMES BACK.", tip = "Nothing lives in that wind. Get behind the ice", icon = "ice", plain = new[] { 1, 2, 3, 4 }, art = "icespike", size = .8f, own = true, move = (f, h, q) => f.WhiteWind(q) } },
            { "crabtree", new Half { cry = "WHO LEFT THE GATE OPEN", tip = "Most of them are bad. Catch the golden ones: they do you good", icon = "pip", plain = new[] { 1, 2, 4 }, move = (f, h, q) => f.Windfall(q) } },
            { "lodger", new Half { cry = "It is moving out", tip = "It runs along the marked way, one corner after another", icon = "bell", plain = new[] { 1, 2, 3, 4 }, art = "dust", size = 1.3f, own = true, move = (f, h, q) => f.MovingDay(q) } },
            { "porter", new Half { cry = "\"I MUST ASK YOU TO LEAVE.\"", tip = "His light goes right round the court. Stand in his shadow", icon = "stairglass", move = (f, h, q) => f.LongShadow(q) } },   // these two are in FieldLate.cs
            { "douter", new Half { cry = "It has eaten too much light", tip = "The cold lights burst. Stand by the lantern, the one with the ring", icon = "hollinlamp", move = (f, h, q) => f.Hiccups(q) } },
        };
        bool halfway, taught; int since2; Half half; bool halfKnown; Half Own { get { if (!halfKnown) { halfKnown = true; Halves.TryGetValue(def.id, out half); } return half; } }
        public static bool HasHalf(string id) => Halves.ContainsKey(id); public bool Halfway => halfway; public static float TurnedAt = -99;
        /// The next thing to do, if it is not one of the common ones: the cry at half health, and after that its two own moves and its storm in turn.
        IEnumerator Next(Hero hero, float q)
        {
            if (Own == null) return null; if (!halfway) return hp < maxHp * .5f ? Turning(hero, q) : null; if (turn % 2 == 1) return null;
            switch (since2++ % 3) { case 0: return Signature(hero, q); case 1: return Second(hero, q); default: if (def.id == "douter") return Signature(hero, q); turn = 4; return null; }
        }
        /// Which of the common blows comes next. Nobody uses one that does not suit them.
        int Plain(float dist) { if (turn % 4 == 0) return 0; var o = Own?.plain; int k = o == null ? Random.Range(1, 5) : o[Random.Range(0, o.Length)]; return k == 1 && dist > 5.5f ? Ranged || o != null && System.Array.IndexOf(o, 3) < 0 ? 2 : 3 : k; }
        /// What a blow looks like where it lands: fire, ice, water or dust, whatever its owner is made of.
        void Splash(Vector3 at, float up, float size, float fps)
        {
            var o = Own; string art = o?.art ?? "darkburst"; bool floor = art == "flame" || art == "icespike"; if (floor) up = .05f; Fx.Play(art, at + Vector3.up * up, size * (o?.size ?? 1), o != null && o.own ? Color.white : Color.Lerp(Color.white, Shot, .6f), 0, false, false, fps);
            if (art == "wave") for (int i = 0; i < 6; i++) Sparks.Emit(at + new Vector3(Random.Range(-.6f, .6f), .3f, Random.Range(-.6f, .6f)), new Color(.8f, .95f, 1), 2, 5, .22f);
        }

        // ---------------------------------------------------------------- half way
        IEnumerator Turning(Hero hero, float q)
        {
            halfway = true; TurnedAt = Time.time; since2 = 0; lean = 0; if (hero) Turn(To(hero)); Sound.Cry(def.voice, 1, .02f, .82f); CombatHud.Say(transform.position + Vector3.up * (Tall + .3f), Own.cry, UI.Gold, 1.45f); Flare.Up(transform, Tall * .6f, Color.Lerp(Shot, Color.white, .25f), 17, 5, 1.2f); CameraRig.Look(1.15f); CameraRig.Kick(.45f); Fx.Play("rune", transform.position + Vector3.up * .08f, Mathf.Clamp(Radius * 1.5f, 1.2f, 2.4f), new Color(Shot.r, Shot.g, Shot.b, .9f), 0, false, true, 9);
            for (float t = 0, beat = 0; t < 1.15f;) { if (!Combat.Paused) { t += Time.deltaTime; jolt = Mathf.Max(jolt, .5f); if ((beat -= Time.deltaTime) < 0) { beat = .09f; Combat.Burst(transform.position + Vector3.up * Random.Range(.2f, Tall), Shot, 5, 5, .22f); } } yield return null; }
            yield return Second(hero, q);
        }
        IEnumerator Second(Hero hero, float q) { SignedAt = Time.time; Sound.Cry(def.voice, .6f); if (!taught) { taught = true; if (Coach.Hints.Value == 1) UI.Toast(Own.tip, Own.icon); } return Own.move(this, hero, q); }
        /// Sparks of its own colour for the rest of the fight. FieldEnemy asks every frame.
        void Aura(float dt) { if (halfway && Random.value < dt * 6) Sparks.Emit(transform.position + new Vector3(Random.Range(-Radius, Radius), Random.Range(.2f, Tall), 0), Shot, 1, 1, .17f); }
        /// It did not work, and that costs it: two pieces of its guard, and time.
        void Foiled(string s) { drawn = -1; CombatHud.Say(transform.position + Vector3.up * Tall, s, new Color(.8f, .92f, 1), 1.25f); Sound.Play("break", .45f, 0, 1.3f); hurtAt = Time.time; Chip(); Chip(); }
        /// For tests and pictures: 0 its first own move, 1 the second, 2 the cry and then the second.
        public void Act(int which, Hero hero) { StopAllCoroutines(); Engaged = true; drawn = -1; lift = 0; act = StartCoroutine(One()); IEnumerator One() { acting = true; agent.ResetPath(); yield return which == 0 ? Signature(hero, 1) : which == 1 ? Second(hero, 1) : Turning(hero, 1); acting = false; wait = 99; } }

        // ---------------------------------------------------------------- Sir Rusk
        /// A toll booth: one gold ring, and he stamps on everything outside it. Whoever leads can stand in it and pay.
        IEnumerator TollBooth(float q)
        {
            for (int k = 0; k < (fury ? 2 : 1); k++)
            {
                var p = PlayerController.I; if (!p || !p.Hero.Alive) yield break; Shout(k == 0 ? "Ten gold to pass!" : "And ten to come back!"); Sound.Play("coin", .7f); var c = p.transform.position; float a = Random.Range(0, 360f); var at = c + To(p.Hero) * -2.6f; for (int i = 0; i < 12; i++) { var o = Ground(c + Way(a + i * 75) * 3.1f, 1); if (Combat.Clear(c, o) && Combat.Flat(o - transform.position).magnitude > Radius + 1.5f) { at = o; break; } }
                var pools = new List<Vector3> { at }; float time = (k == 0 ? 2.1f : 1.7f) * Mathf.Lerp(1, q, .4f); GroundMark m = null; m = GroundMark.Spare(Ground(c), 9.5f, pools, 1.5f, time, this, () => { bool paid = p && p.Hero.Alive && !m.Covers(p.transform.position); Land(m, 1.2f); CameraRig.Kick(.5f); Sound.Play("slam", .8f); for (int i = 0; i < 14; i++) { var o = c + Way(i * 25.7f) * (3 + i % 3 * 2.4f); if (m.Covers(o)) Splash(o, .3f, 1.1f, 14); } if (paid) Fee(p.transform.position); }, new Color(1, .8f, .3f));
                var coin = Fx.Play("halo", at + Vector3.up * .12f, .4f, UI.Gold, 0, false, true, 8, 0, null, true); if (coin) Destroy(coin.gameObject, time); yield return Windup(time); yield return Wait(.5f);
            }
            yield return Wait(.8f);
        }
        static void Fee(Vector3 at) { var s = Game.I.State; if (s.gold >= 10) { s.gold -= 10; GameState.Notify(); Sound.Play("coin", .8f); CombatHud.Say(at + Vector3.up * 1.4f, "Paid: 10 gold", UI.Gold, 1.1f); } else CombatHud.Say(at + Vector3.up * 1.4f, "\"No money? ...I'll write it down.\"", UI.Gold, 1.1f); }

        // ---------------------------------------------------------------- Grukk
        /// Barrels of the lamp oil he was paid for. They lie there with a burning fuse, and he has never been careful where he runs.
        IEnumerator Barrels(float q)
        {
            Shout("Catch!"); yield return Windup(.45f * q); int n = 3; for (int i = 0; i < n; i++)
            {
                var hero = Combat.NearestHero(transform.position); if (!hero) break; var d = To(hero); Turn(d); var h = hero.transform.position; var to = Ground(i == 0 ? h : h + Way(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg + (i == 1 ? 70 : -70)) * 3.1f); if (!Combat.Clear(h, to)) to = Ground(h); struck = Time.time; Sound.Any("swing", 3, .6f); const float Up = .8f; float fuse = 3.6f + i * .25f;
                GroundMark m = GroundMark.Circle(to, 2.5f, Up + fuse, this, () => Boom(to)); BossProp.Put("barrel", to, 1.35f, this, Up + fuse).Throw(transform.position + Vector3.up * Tall * .6f, to, Up, 2.6f).touched = p => { if (Time.time > rushed || Combat.Flat(transform.position - p.At).magnitude > Radius + 1) return false; if (m) Destroy(m.gameObject); Boom(to); Scorched(); return true; }; yield return Wait(.32f * q);
            }
            yield return Wait(.5f); for (int i = 0; i < 2; i++) { var hero = Combat.NearestHero(transform.position); if (!hero) break; var d = aim = To(hero); float len = Mathf.Clamp(Combat.Flat(hero.transform.position - transform.position).magnitude + 4, 7, 11); Turn(d); if (i == 0) Shout("Now Grukk!"); Beam(transform.position, d, len, Radius * 2 + .4f, .95f * q, 1); yield return Windup(.95f * q); yield return Dash(d, len * .85f, .28f); yield return Wait(.3f); } yield return Wait(1);
        }
        float rushed;   // until when it is running, see Dash
        void Boom(Vector3 at) { Hit(at, 2.5f, 1.15f); Fx.Play("fireburst", at + Vector3.up * .9f, 1.15f, null, 0, false, false, 15); for (int i = 0; i < 5; i++) Fx.Play("flame", at + Way(i * 72 + 20) * 1.4f, .7f, null, 0, false, false, 11, i * .04f); CameraRig.Kick(.35f); Sound.Play("fx_boom", .8f); Hazard.Leave(at, 1.7f, 2.4f, def, .22f, new Color(1, .5f, .15f)); }
        /// Everybody in a circle, without a mark: for things that were marked already.
        void Hit(Vector3 at, float r, float power) { for (int i = Combat.Heroes.Count - 1; i >= 0; i--) { var h = Combat.Heroes[i]; if (h && h.Alive && Combat.Flat(h.transform.position - at).magnitude < r) h.Hurt(Rules.FoeHit(def, h.M, power * Power, Combat.I.Shelter), at); } }
        void Scorched() { int n = Mathf.Max(1, maxHp / 40); hp = Mathf.Max(1, hp - n); flash = .12f; CombatHud.Number(transform.position + Vector3.up * Tall * .8f, n, new Color(1, .7f, .3f), 1.3f); Foiled("OW! Grukk's OWN barrel!"); }

        // ---------------------------------------------------------------- the Sentinel
        /// It throws pieces of itself, and then it wants them back.
        IEnumerator Homecoming(float q)
        {
            Shout("It throws its stones"); var stones = new List<BossProp>(); var hero = Combat.NearestHero(transform.position); if (!hero) yield break; for (int i = 0; i < (fury ? 4 : 3); i++)
            {
                hero = Combat.NearestHero(transform.position); if (!hero) break; var d = aim = To(hero); Turn(d); var h = hero.transform.position; var to = Ground(i == 0 ? h + d * 1.5f : h + Quaternion.Euler(0, (i % 2 == 0 ? 55 : -55) * (i > 2 ? .4f : 1), 0) * d * (i > 2 ? 4.5f : 3.4f)); if (!Combat.Clear(h, to)) to = Ground(h); yield return Windup(.36f * q); Break(to, 1.6f, .85f * q, .8f); var s = BossProp.Put("boulder", to, 1.9f, this, 9).Throw(transform.position + Vector3.up * Tall * .7f, to, .82f * q, 2.8f); s.rolls = true; s.spin = 420; stones.Add(s);
            }
            yield return Wait(.9f * q); Shout("And calls them home"); Sound.Cry(def.voice, .8f, 0, .8f); CameraRig.Kick(.25f); drawn = .5f; foreach (var s in stones) { if (!s) continue; StartCoroutine(Home(s, 1.15f * q)); yield return Wait(.5f * q); }
            yield return Wait(1.25f * q); drawn = -1; struck = Time.time; yield return Wait(1.1f);
        }
        IEnumerator Home(BossProp s, float time)
        {
            var o = Combat.Flat(transform.position - s.At); float len = o.magnitude; if (len < Radius + .5f) { s.left = .1f; yield break; } var d = o / len; GroundMark m = null; m = GroundMark.Line(s.At, d, len - Radius * .5f, 2.1f, time, this, () => { Land(m, 1); CameraRig.Kick(.2f); Sound.Play("fx_boom", .35f, .1f, 1.3f); }); for (float t = 0; t < time - .1f;) { if (!Combat.Paused) { t += Time.deltaTime; if (s) s.roll += Mathf.Sin(t * 34) * 6; } yield return null; } if (!s) yield break;
            s.Throw(s.At, transform.position, .34f, .35f); s.spin = 900; s.left = .36f; for (float t = 0; t < .32f; t += .06f) { if (s) Fx.Play("dust", s.At + Vector3.up * .2f, .9f, null, 0, false, false, 16); yield return Wait(.06f); } jolt = 1;
        }

        // ---------------------------------------------------------------- Corvane
        /// She calls you by your name. Her shadow keeps up with you, stops, and she comes down on it.
        IEnumerator CalledByName(float q)
        {
            for (int k = 0; k < (fury ? 2 : 1); k++)
            {
                var hero = Combat.NearestHero(transform.position); if (!hero) yield break; Shout("\"" + hero.M.Def.name + "...\""); Sound.Play("c_raven", .9f, 0, .8f); for (float t = 0; t < .35f;) { if (!Combat.Paused) t += Time.deltaTime; lift = t / .35f * 6; yield return null; } Hidden = true; sr.enabled = false; const float Stop = .72f; float all = (k == 0 ? 2.7f : 2) * Mathf.Lerp(1, q, .5f); bool stopped = false; GroundMark m = null; float r = 2.1f;
                m = GroundMark.Circle(Ground(hero.transform.position), r, all, this, () => { Land(m, 1.25f); Splash(m.At, .6f, 1.7f, 16); for (int i = 0; i < 8; i++) Fx.Play("dust", m.At + Way(i * 45) * r * .8f + Vector3.up * .2f, .9f, null, 0, false, false, 14); Combat.Burst(m.At + Vector3.up, new Color(.2f, .16f, .3f), 26, 6, .24f); CameraRig.Kick(.45f); Sound.Play("slam", .7f); });
                while (m && m.Left > .17f)
                {
                    if (!Combat.Paused) { if (m.Left > Stop && hero && hero.Alive) { var to = Combat.Flat(hero.transform.position - m.transform.position); var next = m.transform.position + Vector3.ClampMagnitude(to, 8 * Time.deltaTime); if (Physics.Raycast(next + Vector3.up * 2, Vector3.down, out var g, 5, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) next.y = g.point.y + .07f; m.transform.position = next; } else if (!stopped) { stopped = true; Sound.Play("c_raven", 1, 0, 1.15f); CombatHud.Say(m.At + Vector3.up * .6f, "It stops", new Color(1, .8f, .5f), .9f); } if (Random.value < Time.deltaTime * 10) Combat.Burst(m.At + Vector3.up * Random.Range(1f, 5), new Color(.2f, .16f, .3f), 1, 1, .2f); } yield return null;
                }
                if (!m) { Up(); lift = 0; yield break; } if (agent.isOnNavMesh) agent.Warp(Ground(m.At)); sr.enabled = true; for (float t = 0; t < .16f;) { if (!Combat.Paused) t += Time.deltaTime; lift = Mathf.Lerp(7, -.5f, t / .16f); lean = 40; yield return null; } Up(); lift = -.55f; lean = 26; CombatHud.Say(transform.position + Vector3.up * Tall, "Stuck!", new Color(.8f, .92f, 1), 1.2f); for (float t = 0; t < (k == 0 && fury ? .8f : 1.9f);) { if (!Combat.Paused) { t += Time.deltaTime; lean = 26 + Mathf.Sin(t * 22) * 4; } yield return null; } lift = lean = 0;
            }
            yield return Wait(.3f);
        }

        // ---------------------------------------------------------------- the Drowned Captain
        /// He swings the anchor round on its chain. It passes over everything but the few feet beside him.
        IEnumerator Anchor(float q)
        {
            Shout("LET GO THE ANCHOR!"); Sound.Play("chain", .9f); var hero = Combat.NearestHero(transform.position); if (!hero) yield break; var c = transform.position; int way = Random.value < .5f ? 1 : -1; var d = To(hero); float a = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg - 100 * way, near = Radius + 1.5f, step = .15f * Mathf.Lerp(1, q, .6f), first = 1.15f; int n = fury ? 23 : 15; const float Len = 6.4f;
            for (int i = 0; i < n; i++) { var w = Way(a + i * 26 * way); GroundMark m = null; m = GroundMark.Line(c + w * near, w, Len, 3.1f, first + i * step, this, () => { Land(m, .95f); Fx.Play("wave", m.At + w * 4 + Vector3.up * .3f, .22f, new Color(.7f, .95f, 1), 0, false, false, 18); if (i % 3 == 0) { CameraRig.Kick(.14f); Sound.Play("swoosh", .5f, .1f); } }); if (i % 5 == 4) yield return null; }
            var iron = BossProp.Put("anchor", c, 2.3f, this, first + n * step + .1f); var chain = new BossProp[5]; for (int i = 0; i < 5; i++) chain[i] = BossProp.Put("link", c, .34f, this, first + n * step + .1f); float end = first + n * step; for (float t = 0; t < end;)
            { if (!Combat.Paused) { t += Time.deltaTime; float k = Mathf.Clamp01(t / first), far = Mathf.Lerp(1.4f, near + Len * .72f, k * k), turn = a + (t - first) / step * 26 * way; var w = Way(turn); aim = w; Turn(w); drawn = .5f; if (iron) { iron.transform.position = c + w * far + Vector3.up * .5f; iron.roll = Fx.Angle(-w) - 90; } for (int i = 0; i < 5; i++) if (chain[i]) { chain[i].transform.position = c + w * far * (i + 1) / 6.2f + Vector3.up * 1.1f; chain[i].roll = Fx.Angle(w); } } yield return null; }
            drawn = -1; struck = Time.time; Shout("...where is my crew."); yield return Wait(1.7f);
        }

        // ---------------------------------------------------------------- Old Hunger
        /// It breathes in, and everything goes towards its mouth: you, the sand, and its own young.
        IEnumerator Swallow(float q)
        {
            Shout("It breathes in"); Sound.Play("fx_gust", .9f, 0, .7f); float r = Radius + 2.5f, time = 2.8f; bool bit = false; int ate = 0; GroundMark m = null; m = GroundMark.Circle(transform.position, r, time, this, () =>
            {
                foreach (var h in Combat.Heroes) if (h && h.Alive && !h.Dodging && m.Covers(h.transform.position)) bit = true; Land(m, 1.4f); Claw(aim, 1, 2.2f, Shot); Fx.Play("wave", m.At + Vector3.up * .4f, .6f, new Color(.7f, .9f, 1), 0, false, false, 15); CameraRig.Kick(.5f); Sound.Play("slam", .9f);
                for (int i = Combat.Foes.Count - 1; i >= 0; i--) { var f = Combat.Foes[i]; if (f && f != this && f.Alive && !f.Boss && Combat.Flat(f.transform.position - m.At).magnitude < r) { ate++; f.Fade(); } }
            });
            for (float t = 0, puff = 0; t < time;)
            {
                if (!Combat.Paused)
                {
                    float dt = Time.deltaTime; t += dt; drawn = Mathf.Clamp01(t / time); lean = -8 * drawn; float pull = Mathf.Lerp(1.2f, 3, t / time); foreach (var h in Combat.Heroes) if (h && h.Alive && !h.Dodging) { float d = Combat.Flat(h.transform.position - transform.position).magnitude; if (d > Radius + .8f && d < 14) Drag(h, transform.position, pull * dt); } foreach (var f in Combat.Foes) if (f && f != this && f.Alive && !f.Boss && f.agent.isOnNavMesh) { var o = Combat.Flat(transform.position - f.transform.position); if (o.magnitude > Radius && o.magnitude < 14) f.agent.Move(o.normalized * pull * 1.2f * dt); }
                    if ((puff -= dt) < 0) { puff = .05f; var o = Way(Random.Range(0, 360f)); float far = Random.Range(3.5f, 8.5f); Fx.Play("dust", transform.position + o * far + Vector3.up * .2f, .8f, new Color(1, 1, 1, .7f), 0, false, false, 20); Sparks.Emit(transform.position + o * far * .6f + Vector3.up * .3f, new Color(.85f, .78f, .6f), 1, 1, .16f); }
                }
                yield return null;
            }
            drawn = -1; struck = Time.time; lean = 10; yield return Wait(.15f); if (ate > 0) { Mend(maxHp / 50 * ate); CombatHud.Say(transform.position + Vector3.up * Tall, "It ate its own", new Color(1, .7f, .5f), 1.1f); yield return Wait(1); } else if (!bit) { Foiled("It chokes!"); yield return Wait(2.2f); } else yield return Wait(1.1f); lean = 0;
        }

        // ---------------------------------------------------------------- Old Grimsel
        /// The bell swings. Ding is one side of the line between you, dong is the other.
        IEnumerator DingDong(float q)
        {
            var hero = Combat.NearestHero(transform.position); if (!hero) yield break; Shout("The bell swings"); yield return Windup(.4f * q); var d = aim = To(hero); Turn(d); var side = Vector3.Cross(Vector3.up, d); var c = transform.position; int s = Random.value < .5f ? 1 : -1; int n = fury ? 5 : 4; const float Wide = 9; for (int k = 0; k < n; k++, s = -s)
            {
                float time = (k == 0 ? 1.35f : 1.05f - k * .07f) * Mathf.Lerp(1, q, .4f); var from = c - d * 5 + side * s * (Wide / 2 - .8f); GroundMark m = null; int beat = k, sd = s; m = GroundMark.Line(from, d, 21, Wide, time, this, () => { Land(m, .95f); Sound.Play("bell_great", .8f, 0, beat % 2 == 0 ? 1 : .8f); Shout(beat % 2 == 0 ? "DING" : "DONG"); CameraRig.Kick(.28f); Fx.Play("toll", transform.position + Vector3.up * Tall * .6f, 1.1f, new Color(.7f, 1, .75f), 0, false, false, 14); for (int i = 0; i < 9; i++) Splash(c + d * (i * 2.1f - 3) + side * sd * (1.4f + i * 5 % 4 * 1.9f), .5f, 1.1f, 15); });
                lean = 0; for (float t = 0; t < time;) { if (!Combat.Paused) { t += Time.deltaTime; drawn = Mathf.Clamp01(t / time); lean = s * 7 * drawn; } yield return null; } drawn = -1; struck = Time.time;
            }
            lean = 0; yield return Wait(1.5f);
        }

        // ---------------------------------------------------------------- Morwen
        /// Thirty years a keeper, and now she lights red ones. Each candle that burns down takes the ground around it along. You put lights out by standing on them: for once that is right.
        IEnumerator Candles(float q)
        {
            Shout("Three candles, for the old ways"); Sound.Play("spell", .8f); var hero = Combat.NearestHero(transform.position); if (!hero) yield break; yield return Windup(.4f * q); var c = hero.transform.position; float a = Random.Range(0, 360f), time = 5.4f * Mathf.Lerp(1, q, .4f); int n = 3, off = 0, set = 0; for (int i = 0; i < 14 && set < n; i++)
            {
                var at = Ground(c + Way(a + i * 127) * (3.4f + i % 3 * .7f), 1); if (!Combat.Clear(c, at) || Lit(at, 3.2f)) continue; set++; Fx.Play("rune", at + Vector3.up * .08f, .9f, new Color(1, .3f, .35f), 0, false, true, 8); GroundMark m = null; m = GroundMark.Circle(at, 4.4f, time, this, () => { Land(m, 1.05f); CameraRig.Kick(.3f); Fx.Play("crater", m.At, .9f, new Color(1, .55f, .6f), 0, false, false, 15); for (int k = 0; k < 7; k++) Splash(m.At + Way(k * 51) * 2.9f, .5f, 1.2f, 15); Sound.Play("fx_boom", .6f); });
                BossProp.Put("candle", at, 1.5f, this, time - .02f).touched = p => { foreach (var h in Combat.Heroes) if (h && h.Alive && Combat.Flat(h.transform.position - p.At).magnitude < 1.05f) { off++; if (m) Destroy(m.gameObject); Sound.Play("fx_smoke", .7f); Fx.Play("smoke", p.At + Vector3.up * .9f, .8f); CombatHud.Say(p.At + Vector3.up * 1.4f, off < set ? "Out" : "All out!", UI.Gold, 1.1f); if (h.Leader) Sound.Play("fx_chime", .5f, 0, .8f + off * .15f); return true; } return false; }; yield return Wait(.12f);
            }
            for (float t = 0, next = .9f; t < time - .4f && off < set;) { if (!Combat.Paused) { t += Time.deltaTime; drawn = .45f; hero = Combat.NearestHero(transform.position); if ((next -= Time.deltaTime) < 0 && hero) { next = 1.5f * q; Turn(To(hero)); Shoot(To(hero), .55f, Shot, 7); Sound.Play("magic", .35f); struck = Time.time; } } yield return null; }
            drawn = -1; if (off >= set && set > 0) { Foiled("\"My lights!\""); yield return Wait(2.2f); } else { yield return Wait(.5f); struck = Time.time; yield return Wait(1); }
        }
        static bool Lit(Vector3 at, float near) { foreach (var p in BossProp.All) if (p.touched != null && Combat.Flat(p.At - at).magnitude < near) return true; return false; }

        // ---------------------------------------------------------------- Ushara
        /// She lies under the sand and listens for steps. Whoever stands still is not there.
        IEnumerator Listening(float q)
        {
            for (float t = 0; t < .35f;) { if (!Combat.Paused) t += Time.deltaTime; lift = -Tall * Mathf.Min(1, t / .35f); yield return null; } lift = 0; Hidden = true; sr.enabled = false; for (int k = 0; k < (fury ? 2 : 1); k++)
            {
                var p = PlayerController.I; if (!p || !p.Hero.Alive) break; var h = p.Hero; var disc = BossProp.Plate(h.transform.position, 1.1f, new Color(1, .85f, .35f, .85f), this, 9, h.transform); disc.held = false; CombatHud.Say(h.transform.position + Vector3.up * 1.7f, "Stand still!", UI.Gold, 1.5f); Sound.Play("fx_gust", .5f, 0, .6f); yield return Wait(k == 0 ? 1.15f : .9f); if (!h || !h.Alive) { Destroy(disc.gameObject); break; }
                var was = h.transform.position; quietNow = true; listenAt = Time.time; bool heard = false; disc.Paint(new Color(.4f, .75f, 1, .9f)); float turnAt = Random.Range(0, 360f), puff = 0; int life = h.M.hp; for (float t = 0; t < 2.3f && !heard;)
                {
                    if (!Combat.Paused) { float dt = Time.deltaTime; t += dt; turnAt += 135 * dt; if ((puff -= dt) < 0) { puff = .07f; Fx.Play("dust", Ground(was + Way(turnAt) * Mathf.Lerp(5.5f, 2.6f, t / 2.3f)) + Vector3.up * .1f, .9f, null, 0, false, false, 15); } if (h.M.hp < life) { life = h.M.hp; was = h.transform.position; } if (!h.Alive) break; heard = h.Dodging || Combat.Flat(h.transform.position - was).magnitude > .85f; } yield return null;
                }
                quietNow = false; if (disc) Destroy(disc.gameObject); if (heard)
                {
                    CombatHud.Say(h.transform.position + Vector3.up * 1.7f, "She heard that", new Color(1, .6f, .4f), 1.2f); if (agent.isOnNavMesh) agent.Warp(Ground(h.transform.position)); Ring(transform.position, 3, .7f, 1.3f); yield return Wait(.68f); Up(); CameraRig.Kick(.5f); for (int i = 0; i < 10; i++) Throw(transform.position, Way(i * 36), .7f, 7); struck = Time.time; yield return Wait(1.2f); if (k == 0 && fury) { Hidden = true; sr.enabled = false; }
                }
                else if (k == (fury ? 1 : 0))
                {
                    float a = Random.Range(0, 360f); for (int i = 0; i < 10; i++) { var o = Ground(h.transform.position + Way(a + i * 80) * (Radius + 2.6f), 1); if (Combat.Clear(h.transform.position, o)) { if (agent.isOnNavMesh) agent.Warp(o); break; } } Up(); CameraRig.Kick(.35f); Splash(transform.position, .3f, 2, 13); for (float t = 0; t < .2f;) { if (!Combat.Paused) t += Time.deltaTime; lift = -Tall * (1 - t / .2f); yield return null; } lift = 0; Turn(-To(h)); Foiled("...Nobody?"); yield return Wait(2.3f);
                }
            }
            quietNow = false; Up(); yield return Wait(.4f);
        }
        static bool quietNow; static float listenAt;

        // ---------------------------------------------------------------- Skarn
        /// It swallows its fire and swells. Enough blows and it goes down the wrong way. Otherwise get out of the ring.
        int breath; bool told2; GroundMark held;
        IEnumerator HeldBreath(float q)
        {
            if (!told2) { told2 = true; Struck += (by, x) => { if (breath > 0 && held && --breath % 2 == 0 && breath > 0) CombatHud.Say(transform.position + Vector3.up * Tall * .7f, breath.ToString(), UI.Gold, 1.5f); }; }
            Shout("It holds its breath"); Sound.Play("fx_gust", .8f, 0, .55f); int all = 5 + 2 * Combat.Heroes.Count; breath = all; float time = 4.2f * Mathf.Lerp(1, q, .3f), size = baseScale; GroundMark m = null; m = held = GroundMark.Circle(transform.position, 7, time, this, () => { Land(m, 1.45f); Hazard.Leave(m.At, 3.2f, 3, def, .25f, Shot); for (int r = 0; r < 3; r++) for (int i = 0; i < 4 + r * 4; i++) Fx.Play("fireburst", m.At + Way(i * 360f / (4 + r * 4) + r * 17) * (1 + r * 2.5f) + Vector3.up * .9f, 1, null, 0, false, false, 16, r * .07f); CameraRig.Kick(.7f); Sound.Play("fx_boom", 1); });
            Flare.Up(transform, Tall * .4f, new Color(1, .5f, .15f), 13, 4, time); for (float t = 0; t < time && breath > 0;) { if (!Combat.Paused) { t += Time.deltaTime; float k = t / time; drawn = Mathf.Min(.71f, k); sr.transform.localScale = new Vector3(size * (1 + .16f * k + .02f * Mathf.Sin(t * 30)), size * (1 + .05f * k), size); if (Random.value < Time.deltaTime * (8 + 30 * k)) Sparks.Emit(transform.position + Vector3.up * Random.Range(.3f, Tall * .8f), new Color(1, .6f, .2f), 1, 2.5f, .24f); } yield return null; }
            sr.transform.localScale = Vector3.one * size; drawn = -1; if (breath <= 0) { if (m) Destroy(m.gameObject); Fx.Play("smoke", transform.position + Vector3.up * Tall * .6f, 1.6f); Fx.Play("fireburst", transform.position + Vector3.up * Tall * .5f, .8f); Foiled("It chokes!"); yield return Wait(2.6f); } else { breath = 0; struck = Time.time; yield return Wait(1.6f); }
        }

        // ---------------------------------------------------------------- Azhural
        /// The whole field is cut, again and again. But somebody has her back against the door, and her light walks across it.
        IEnumerator HerLight(float q)
        {
            Shout("THE WHOLE FIELD"); Sound.Play("spell", .9f); var hero = Combat.NearestHero(transform.position); if (PlayerController.I && PlayerController.I.Hero.Alive) hero = PlayerController.I.Hero; if (!hero) yield break; var c = Ground(hero.transform.position); float a = Random.Range(0, 360f), way = Random.value < .5f ? 1 : -1; const float R = 2.9f, Wide = 2.1f; Vector3 On(float deg) { for (float r = R; r > .4f; r -= .8f) { var o = Ground(c + Way(deg) * r, 1); if (Combat.Clear(c, o)) return o; } return c; }
            for (int i = 0; i < 12 && Combat.Flat(On(a) - transform.position).magnitude < Radius + 2.5f; i++) a += 30; var at = On(a); var light = BossProp.Plate(at, .2f, new Color(1, .85f, .4f, .01f), this, 12); Flare.Up(light.transform, 2.2f, new Color(1, .82f, .5f), 8, 3.4f, 9); var halo = Fx.Play("halo", at + Vector3.up * .14f, Wide / 3.85f, new Color(1, .95f, .7f), 0, false, true, 8, 0, null, true); if (halo) halo.transform.SetParent(light.transform, true); CombatHud.Say(at + Vector3.up * 1.6f, "\"Here, love. Stay by me.\"", UI.Gold, 1.25f); Sound.Play("fx_light", .7f); var pools = new List<Vector3> { at };
            int n = fury ? 5 : 4; for (int k = 0; k < n; k++)
            {
                float time = (k == 0 ? 2.1f : 1.25f) * Mathf.Lerp(1, q, .35f); GroundMark m = null; m = GroundMark.Spare(c, 11.5f, pools, Wide, time, this, () => { Land(m, 1); CameraRig.Kick(.35f); Sound.Any("fx_fire", 2, .7f); for (int i = 0; i < 16; i++) { var o = c + Way(i * 137.5f) * (1.5f + Mathf.Sqrt(i / 16f) * 8.5f); if (m.Covers(o)) Splash(o, 0, 1.15f, 14); } }, new Color(1, .86f, .45f));
                for (float t = 0; t < time;) { if (!Combat.Paused) { t += Time.deltaTime; drawn = Mathf.Clamp01(t / time); if (k > 0 || t > 1.3f) a += way * 40 * Time.deltaTime; at = Vector3.MoveTowards(at, On(a), 3 * Time.deltaTime); if (light) light.transform.position = at; m?.Shift(0, at); if (Random.value < Time.deltaTime * 14) Sparks.Emit(at + new Vector3(Random.Range(-1.6f, 1.6f), .2f, Random.Range(-1.6f, 1.6f)), new Color(1, .88f, .5f), 1, 1.2f, .16f, .9f); } yield return null; } drawn = -1; struck = Time.time; yield return null;
            }
            if (light) Destroy(light.gameObject); Shout("...SHE IS STILL HOLDING."); yield return Wait(2);
        }

        // ---------------------------------------------------------------- Vharoth
        /// Four spears of ice come down and stay. Then the wind: nothing in the open lives through it.
        IEnumerator WhiteWind(float q)
        {
            Shout("Ice falls"); var hero = Combat.NearestHero(transform.position); if (PlayerController.I && PlayerController.I.Hero.Alive) hero = PlayerController.I.Hero; if (!hero) yield break; var me = transform.position; var d = To(hero); float far = Mathf.Clamp(Combat.Flat(hero.transform.position - me).magnitude, Radius + 2.8f, 9); var lee = new List<Vector3>(); yield return Windup(.45f * q); int[] turns = { 24, -30, 78, -84 }; for (int i = 0; i < turns.Length; i++)
            {
                var w = Quaternion.Euler(0, turns[i] * (i < 2 ? Mathf.Lerp(1, .6f, (far - 4) / 5) : 1), 0) * d; var at = Ground(me + w * far, 1); if (!Combat.Clear(me, at)) continue; float up = .8f * q; Ring(at, 1.5f, up, .85f); yield return Wait(.1f); var ice = BossProp.Put("cage", at, 3, this, 6.5f); ice.still = 0; StartCoroutine(Grow(ice, up - .1f)); lee.Add(Ground(at + w * 1.9f, 1));
            }
            yield return Wait(.95f * q); if (lee.Count == 0) lee.Add(Ground(hero.transform.position)); Shout("THE WIND COMES BACK"); Sound.Play("fx_gust", 1, 0, .6f); float time = 2.3f * Mathf.Lerp(1, q, .3f); GroundMark m = null; m = GroundMark.Spare(Ground(me), 13.5f, lee, 1.55f, time, this, () => { Land(m, 1.35f); CameraRig.Kick(.6f); Sound.Play("fx_ice1", 1, 0, .7f); for (int i = 0; i < 20; i++) { var o = me + Way(i * 137.5f) * (3 + Mathf.Sqrt(i / 20f) * 9); if (m.Covers(o)) Splash(o, 0, 1.1f, 15); } }, new Color(.55f, .85f, 1));
            for (float t = 0, puff = 0; t < time;) { if (!Combat.Paused) { float dt = Time.deltaTime; t += dt; drawn = Mathf.Clamp01(t / time); if ((puff -= dt) < 0) { puff = .06f; var o = Way(Random.Range(0, 360f)); Fx.Play("gust", me + o * Random.Range(2.5f, 10) + Vector3.up * .8f, Random.Range(.8f, 1.5f), new Color(.85f, .95f, 1, .8f), 0, false, false, 14); Sparks.Emit(me + o * Random.Range(2f, 9) + Vector3.up * Random.Range(.3f, 2), Color.white, 2, 6, .14f); } } yield return null; }
            drawn = -1; struck = Time.time; foreach (var p in BossProp.All) if (p.still >= 0) p.left = Mathf.Min(p.left, .5f + Random.value * .4f); yield return Wait(2);
        }
        IEnumerator Grow(BossProp ice, float after) { ice.gameObject.SetActive(false); yield return Wait(after); if (!ice) yield break; ice.gameObject.SetActive(true); for (float s = 0; s < 3; s += .5f) { if (!ice) yield break; ice.still = s; yield return Wait(.035f); } if (ice) ice.still = 3; }

        // ---------------------------------------------------------------- Old Crabtree
        /// It shakes itself. Most of what comes down is rotten.
        IEnumerator Windfall(float q)
        {
            Shout("Windfall"); yield return Windup(.55f * q); int n = fury ? 15 : 12; for (int i = 0; i < n; i++)
            {
                var hero = Combat.NearestHero(transform.position); if (!hero) break; bool good = i % 4 == 2; var h = hero.transform.position; var at = Ground(i % 3 == 0 && !good ? h : h + Way(Random.Range(0, 360f)) * Random.Range(1.8f, 4.6f)); if (!Combat.Clear(h, at)) at = Ground(h); float fall = 1.15f * Mathf.Lerp(1, q, .5f); jolt = .5f; drawn = i % 2 == 0 ? .3f : .5f;
                if (good) { BossProp.Plate(at, .95f, new Color(1, .82f, .25f, .9f), this, 5).held = false; var g = BossProp.Put("goldapple", at, .85f, this, 5, false).Throw(at + Vector3.up * 9, at, fall, 0); g.touched = p => { foreach (var o in Combat.Heroes) if (o && o.Alive && Combat.Flat(o.transform.position - p.At).magnitude < 1.05f) { int k = Mathf.Max(1, Mathf.RoundToInt(o.M.MaxHp * .14f)); o.M.hp = Mathf.Min(o.M.MaxHp, o.M.hp + k); CombatHud.Number(o.transform.position + Vector3.up * 1.2f, k, new Color(.5f, 1, .55f), 1.1f, "+"); CombatHud.Say(o.transform.position + Vector3.up * 1.4f, "A good one!", UI.Gold); Sound.Play("potion", .7f); foreach (var u in BossProp.All) if (u != p && u.touched == null && Combat.Flat(u.At - p.At).magnitude < .2f) u.left = 0; return true; } return false; }; }
                else { Ring(at, 1.3f, fall, .72f); var bad = BossProp.Put("apple", at, .95f, this, fall).Throw(at + Vector3.up * 9, at, fall, 0); bad.spin = Random.Range(-300f, 300); } yield return Wait(.2f * q);
            }
            drawn = -1; yield return Wait(1.2f); Shout("...Hff."); yield return Wait(1.5f);
        }

        // ---------------------------------------------------------------- the Lodger
        /// It picks up its house and runs, three times round a corner. The whole way is on the ground before it starts.
        IEnumerator MovingDay(float q)
        {
            Shout("Moving day"); Sound.Play("bell_small", .8f); var hero = Combat.NearestHero(transform.position); if (!hero) yield break; var way = new List<Vector3> { transform.position }; var d = To(hero); for (int k = 0; k < (fury ? 4 : 3); k++)
            {
                var a = way[k]; Vector3 best = a; float score = -1; for (int i = 0; i < 10; i++) { var w = k == 0 ? Quaternion.Euler(0, i == 0 ? 0 : Random.Range(-14f, 14), 0) * d : Combat.Flat(hero.transform.position - a).normalized; if (k > 0) w = Quaternion.Euler(0, Random.Range(-38f, 38), 0) * w; float len = k == 0 ? Mathf.Clamp(Combat.Flat(hero.transform.position - a).magnitude + 3.5f, 7, 12) : Random.Range(8f, 11.5f); if (NavMesh.Raycast(a, a + w * len, out var stop, NavMesh.AllAreas)) len = stop.distance - .6f; if (len > score) { score = len; best = Ground(a + w * len, 1); } if (k == 0 && len > 7) break; } if (score < 4) break; way.Add(best);
            }
            float first = 1.25f * q, gap = .75f; for (int k = 0; k + 1 < way.Count; k++) { var o = Combat.Flat(way[k + 1] - way[k]); Beam(way[k], o.normalized, o.magnitude + .8f, Radius * 2 + .3f, first + k * gap, 1.05f); CombatHud.Say(way[k] + o * .5f + Vector3.up * .2f, (k + 1).ToString(), UI.Gold, 1.6f); }
            yield return Windup(first - .1f); for (int k = 0; k + 1 < way.Count; k++) { var o = Combat.Flat(way[k + 1] - transform.position); aim = o.normalized; Turn(o); struck = Time.time; yield return Dash(aim, o.magnitude, .36f); if (agent.isOnNavMesh && Combat.Flat(way[k + 1] - transform.position).magnitude < 2) agent.Warp(way[k + 1]); CameraRig.Kick(.25f); yield return Wait(gap - .36f); }
            Shout("Puts it down. Sighs."); yield return Wait(1.8f);
        }

        // ---------------------------------------------------------------- for tests: how a computer answers these
        /// True when there is something better to do than step off the nearest mark.
        public static bool Cue(Hero me, out Vector3 way)
        {
            way = Vector3.zero; var b = Combat.I.Boss; if (!b || !me.Alive) return false; if (b.Listens) return Mathf.Repeat(listenAt * 7.31f, 1) < Combat.BotSkill;
            if (b.breath > 1 && b.held && b.held.Left > .5f) { var d = Combat.Flat(b.transform.position - me.transform.position); float reach = me.Stand(b); if (d.magnitude < reach + .6f) me.Attack(d); else way = d.normalized; return true; }
            if (b.Haven(me.transform.position, out var haven, out var close)) { var d = Combat.Flat(haven - me.transform.position); if (d.magnitude > close) way = d.normalized; else { var foe = Combat.Flat(b.transform.position - me.transform.position); if (foe.magnitude < me.Stand(b) + .6f) me.Attack(foe); } return true; }
            BossProp best = null; float near = 9; foreach (var p in BossProp.All) if (p.touched != null && p.held && p.left > .8f && b.def.id == "witch" && Mathf.Repeat(p.At.x * 13.7f, 1) < Combat.BotSkill) { float d = Combat.Flat(p.At - me.transform.position).magnitude; if (d < near) { near = d; best = p; } } if (!best) return false; way = Combat.Flat(best.At - me.transform.position).normalized; return true;
        }
        bool Listens => quietNow && Hidden;
    }
}
