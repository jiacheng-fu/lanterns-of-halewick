using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// A boss waiting for a challenger, or one of its followers. It has a life of its own until somebody comes close: it paces, shouts, digs, casts or sleeps.
    [ExecuteAlways, RequireComponent(typeof(SpriteRenderer))]
    public class MonsterSprite : MonoBehaviour
    {
        public string monster; bool shade; /// Only the shape of it, left behind: dark, and without a word to say.
        public bool Shade { set { shade = value; if (sr && def != null) sr.color = value ? Echo.Shade : def.tint == default ? Color.white : def.tint; } }
        [System.NonSerialized] public bool mate; [System.NonSerialized] public MonsterSprite chief; [System.NonSerialized] public readonly List<MonsterSprite> mates = new List<MonsterSprite>();
        enum Way { Pace, Rite, Sink, Dig, Doze, Perch, Brood }
        class Habit { public Way way; public float roam = 4.5f, speed = 1.4f; public string[] lines = new string[0], back = new string[0]; public string near; public string fx = "dust"; public Color tint = Color.white; }
        static readonly Dictionary<string, Habit> habits = new Dictionary<string, Habit>
        {
            { "warlord", new Habit { roam = 5, speed = 2, near = "Who let THAT in?", lines = new[] { "More barrels! Grukk want MORE barrels!", "Who ate Grukk's boots? WHO?", "Count the gold again. Slower.", "Stand up straight! Is goblin, not turnip!", "Tomorrow we take the bridge. Today, soup.", "You call that sharp? Grukk sit on sharper." }, back = new[] { "Yes, boss!", "Not me, boss!", "It was like that already!", "Soup, boss?", "Right away, boss!", "He started it!" } } },
            { "rusk", new Habit { roam = 4, near = "Coins out. Hands up. Boots off.", lines = new[] { "Nine gold... ten gold. Road is closed.", "Nobody on the road. Outrageous.", "Halt! ...Oh. A pigeon.", "By order of me!" } } },
            { "drowned", new Habit { roam = 4, speed = .8f, fx = "wave", tint = new Color(.6f, .9f, 1), near = "A LIGHT. YOU BROUGHT A LIGHT.", lines = new[] { "HARD TO PORT... HARD TO PORT...", "WHERE IS MY CREW.", "I CAN STILL HEAR THE BELL." } } },
            { "golem", new Habit { way = Way.Doze } }, { "witch", new Habit { way = Way.Rite, fx = "rune", tint = new Color(1, .3f, .4f), near = "You are standing in my circle.", lines = new[] { "Red above. Red below.", "Louder. It is listening.", "One more night. One more name." }, back = new[] { "Red above...", "...red below." } } },
            { "demon", new Habit { way = Way.Brood, fx = "flame", tint = new Color(1, .5f, .3f), lines = new[] { "THE HARVEST IS LATE.", "I CAN SMELL THE SEA FROM HERE." } } }, { "crow", new Habit { way = Way.Perch } }, { "kraken", new Habit { way = Way.Sink, fx = "wave", tint = new Color(.7f, .9f, 1) } }, { "mirelord", new Habit { way = Way.Sink, fx = "smoke", tint = new Color(.55f, .65f, .4f, .8f), lines = new[] { "MINE... ALL SUNK, ALL MINE...", "HUSH. IT IS SINGING." } } },
            { "crabtree", new Habit { roam = 4, speed = .7f, near = "Hrrm. Feet.", lines = new[] { "Off.", "One blade. Two blades. Three blades.", "No ball games.", "Somebody has been BREATHING on it." } } },
            { "sunwyrm", new Habit { way = Way.Dig, roam = 6 } }, { "reddrake", new Habit { way = Way.Brood, fx = "flame", roam = 3.5f, speed = 1.1f } }, { "dragon", new Habit { way = Way.Brood, fx = "gust", tint = new Color(.75f, .9f, 1), roam = 3, speed = .9f } },
            { "porter", new Habit { roam = 3.5f, speed = .9f, near = "Good evening.", lines = new[] { "Four hundred and ten. Four hundred and eleven. And twelve.", "Mind the step.", "Somebody has moved a pebble." } } },
            { "goblin", new Habit { roam = 6, speed = 2.2f } }, { "shaman", new Habit { roam = 3, speed = 1.3f, fx = "smoke", tint = new Color(.7f, 1, .5f, .8f) } }, { "cultist", new Habit { way = Way.Rite, fx = "ember" } },
        };
        SpriteRenderer sr; EnemyDef def; Habit habit; Transform body; Vector3 home; float size = 1, lean, lift, squash, bob, moving, said, seed; bool noticed; Coroutine act; Sprite[] moves; int pose = -1; float going; Vector3 was;
        static readonly EnemyDef none = new EnemyDef();
        void OnEnable() { Dress(); if (Application.isPlaying) { habit = habits.TryGetValue(def.id ?? monster, out var h) ? h : new Habit(); home = body.position; seed = Random.value * 9; act = StartCoroutine(Live()); } }
        void Dress()
        {
            sr = GetComponent<SpriteRenderer>(); body = transform.parent ? transform.parent : transform; var spot = GetComponentInParent<BossSpot>(); string id = monster; if (spot && spot.group != null) foreach (var g in spot.group) if (GameData.Enemies.TryGetValue(g, out var e) && e.boss) id = g;   // as large and as coloured as the one that is fought
            def = GameData.Enemies.TryGetValue(id ?? "", out var d) ? d : none; moves = SpriteBank.Moves(monster); sr.sprite = SpriteBank.Monster(monster); if (sr.sprite) size = def.height / (sr.sprite.rect.height / SpriteBank.PixelsPerUnit); if (def.tint != default) sr.color = def.tint; transform.localScale = Vector3.one * size;
        }
        bool Shown => sr && sr.enabled; float Far => PlayerController.I ? Vector3.Distance(PlayerController.I.transform.position, body.position) : 99; float Loud => Mathf.Clamp01(1 - Far / 24) * .4f;
        void LateUpdate()
        {
            if (!Application.isPlaying) return; var cam = Camera.main; if (!cam || !Shown) return; float dt = Time.deltaTime; if (!Combat.Paused) bob += dt * (1.7f + moving * 5); float breath = moves != null ? 0 : Mathf.Sin(bob + seed) * .022f, hop = def.flies ? Mathf.Sin(Time.time * 2 + seed) * .14f + .14f : moving > .1f && moves == null ? Mathf.Abs(Mathf.Sin(bob * 1.5f)) * .13f : 0;
            float side = sr.flipX != def.facesLeft ? 1 : -1; transform.localPosition = Vector3.up * (lift + hop); transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, lean * side); transform.localScale = new Vector3(size * (1 - breath * .5f - squash * .6f), size * (1 + breath + squash) * CameraRig.Tall(cam, body.position), size); moving = Mathf.MoveTowards(moving, 0, dt * 4);
            if (moves != null) { float pace = 1 / Mathf.Sqrt(Mathf.Max(.6f, def.height / 1.6f)); var here = Combat.Flat(body.position); if (moving > .2f && !Combat.Paused) going += Mathf.Min(.5f, (here - was).magnitude) / Mathf.Max(.3f, SpriteBank.Pace(monster) / SpriteBank.PixelsPerUnit * size); was = here; bool cry = Time.time < said - 1.6f; sr.sprite = moves[pose >= 0 ? pose : moving > .2f && !def.flies ? SpriteBank.Go + ((int)(going * 8) & 7) : cry ? SpriteBank.Cry + Mathf.Min(3, (int)(Mathf.PingPong(Time.time * 5, 3) + .5f)) : SpriteBank.Stand + ((int)((Time.time + seed) * (def.flies ? 14.5f : 7) * pace) & 7)]; }
        }

        // ---------------------------------------------------------------- small moves
        IEnumerator Over(float time, System.Action<float> step) { for (float t = 0; t < time;) { if (!Combat.Paused && Shown) { t += Time.deltaTime; step?.Invoke(Mathf.Clamp01(t / time)); } yield return null; } }
        void Face(Vector3 at) { var c = Camera.main; float x = c ? Vector3.Dot(at - body.position, c.transform.right) : 0; if (Mathf.Abs(x) > .1f) sr.flipX = x < 0 != def.facesLeft; }
        void Say(string s) { if (shade || string.IsNullOrEmpty(s) || Far > 20 || Time.time < said) return; said = Time.time + 3; CombatHud.Say(body.position + Vector3.up * Mathf.Max(.2f, def.height - .9f), s, mate ? UI.Cream : new Color(1, .82f, .6f), mate ? .8f : .95f); }
        void Voice(float k = 1) { if (Loud > .02f) Sound.Cry(def.voice, Loud * k, .12f); }
        void Puff(string fx, float s, Vector3 off, float roll = 0, float fps = 15) { if (Far < 34) Fx.Play(fx, body.position + off, s, habit.tint, roll, false, false, fps); }
        IEnumerator Walk(Vector3 to, float speed)
        {
            if (!NavMesh.SamplePosition(to, out var h, 1.5f, NavMesh.AllAreas) || !NavMesh.SamplePosition(body.position, out var s, 2, NavMesh.AllAreas) || NavMesh.Raycast(s.position, h.position, out _, NavMesh.AllAreas)) yield break; Face(h.position); float dust = .3f;
            while (Combat.Flat(h.position - body.position).magnitude > .08f)
            {
                yield return null; if (Combat.Paused || !Shown) continue; if (!mate && Far < 5.5f) yield break; var d = Vector3.MoveTowards(Combat.Flat(body.position), Combat.Flat(h.position), speed * Time.deltaTime); var on = new Vector3(d.x, body.position.y, d.z); if (NavMesh.SamplePosition(on, out var g, 1.2f, NavMesh.AllAreas)) on.y = g.position.y; body.position = on; moving = 1; lean = Mathf.Lerp(lean, -3, Time.deltaTime * 5);
                if (!mate && (dust -= Time.deltaTime) < 0) { dust = .55f; Puff("dust", .7f * def.height / 2.5f, Vector3.up * .15f); }
            }
        }
        Vector3 Somewhere(float r) { var o = Random.insideUnitCircle * r; return home + new Vector3(o.x, 0, o.y); }
        /// Starts at a shout or a whip.
        public void Start_(float wait) { if (isActiveAndEnabled && Shown) StartCoroutine(Hop(wait)); }
        IEnumerator Hop(float wait) { yield return Over(wait, null); yield return Over(.35f, k => { lift = Mathf.Sin(k * Mathf.PI) * .45f; squash = Mathf.Sin(k * Mathf.PI) * .12f; }); lift = squash = 0; }
        /// Leans back, then throws its weight forward.
        IEnumerator Heave(float back, float fore, System.Action hit) { yield return Over(.45f, k => { pose = SpriteBank.Draw + Mathf.Min(3, (int)(k * 4)); lean = back * .5f * k; squash = .06f * k; }); back *= .5f; fore *= .6f; pose = SpriteBank.Strike; hit?.Invoke(); yield return Over(.09f, k => { pose = SpriteBank.Strike + (k < .5f ? 0 : 1); lean = Mathf.Lerp(back, fore, k); squash = Mathf.Lerp(.06f, -.07f, k); }); yield return Over(.4f, k => { pose = k < .3f ? SpriteBank.Strike + 1 : k < .5f ? SpriteBank.Strike + 2 : k < .75f ? SpriteBank.Back : SpriteBank.Back + 1; lean = fore * (1 - k); squash = -.07f * (1 - k); }); pose = -1; }
        /// Goes down into the ground or the water and comes up again, there or somewhere else.
        IEnumerator Under(bool move) { float deep = def.height * .92f; for (int i = 0; i < 3; i++) Puff(habit.fx, 1.3f, new Vector3((i - 1) * .9f, .3f, .2f)); Voice(.5f); yield return Over(1.1f, k => lift = -deep * k * k); if (move) { var to = Somewhere(habit.roam); if (NavMesh.SamplePosition(to, out var h, 2, NavMesh.AllAreas)) for (float t = 0; t < 1.6f;) { yield return null; if (Combat.Paused) continue; t += Time.deltaTime; body.position = Vector3.MoveTowards(body.position, h.position, Time.deltaTime * 4.5f); if (Random.value < Time.deltaTime * 9) Puff("dust", 1, Vector3.up * .2f); } } else yield return Over(Random.Range(1.2f, 3f), null); for (int i = 0; i < 3; i++) Puff(habit.fx, 1.5f, new Vector3((i - 1) * .9f, .4f, .2f)); yield return Over(.7f, k => lift = -deep * (1 - k) * (1 - k)); lift = 0; }

        // ---------------------------------------------------------------- what it does all day
        IEnumerator Live()
        {
            yield return null; yield return Over(Random.Range(.2f, 2f), null);
            while (true)
            {
                yield return null; if (!Shown || Combat.Paused) continue; lean = Mathf.MoveTowards(lean, 0, 1); var hero = PlayerController.I;
                if (!mate && hero && Far < 6.5f) { yield return Notice(hero.transform.position); continue; } if (Far > 13) noticed = false; if (Far > 60) { yield return Over(1, null); continue; }
                float r = Random.value; switch (habit.way)
                {
                    case Way.Pace:
                        if (mate && chief && chief.noticed) { Face(hero.transform.position); yield return Over(Random.Range(.6f, 1.4f), null); if (r < .3f) yield return Hop(0); break; }
                        if (r < .5f) { yield return Walk(Somewhere(habit.roam), habit.speed); yield return Over(Random.Range(.5f, 1.8f), null); }
                        else if (mate) { if (def.id == "shaman") { for (int i = 0; i < 4; i++) { float s = i % 2 == 0 ? 1 : -1; yield return Over(.3f, k => { lean = 11 * s * Mathf.Sin(k * Mathf.PI); lift = .14f * Mathf.Sin(k * Mathf.PI); }); } Puff("smoke", .9f, Vector3.up * 1.6f); } else yield return Heave(-9, 12, () => Puff("dust", .5f, Vector3.up * .15f)); yield return Over(Random.Range(.4f, 1.2f), null); }
                        else if (mates.Count > 0 && r < .75f) yield return Crack(); else if (r < .9f) { string s = habit.lines.Length > 0 ? habit.lines[Random.Range(0, habit.lines.Length)] : null; Say(s); Voice(); yield return Heave(-6, 5, null); yield return Answer(); yield return Over(1.2f, null); }
                        else { for (int i = 0; i < 3; i++) { yield return Over(.28f, k => squash = -.05f * Mathf.Sin(k * Mathf.PI)); Puff("dust", .8f, Vector3.up * .12f); } yield return Over(.8f, null); }   // stamps
                        break;
                    case Way.Rite:
                        if (r < .3f && !mate) { Say(habit.lines[Random.Range(0, habit.lines.Length)]); yield return Answer(); } if (!mate) { Puff("rune", 1.6f, Vector3.up * .1f, 0, 9); Voice(.4f); foreach (var m in mates) m.Start_(.5f); }
                        yield return Over(2.2f, k => { lift = .22f * Mathf.Sin(k * Mathf.PI); squash = .05f * Mathf.Sin(k * Mathf.PI); lean = (mate ? 5 : 2.5f) * Mathf.Sin(k * Mathf.PI * 4); }); yield return Over(Random.Range(.6f, 1.6f), null); break;
                    case Way.Sink: if (r < .45f) yield return Under(false); else { if (r < .6f && habit.lines.Length > 0) Say(habit.lines[Random.Range(0, habit.lines.Length)]); yield return Over(2.6f, k => { lean = 5 * Mathf.Sin(k * Mathf.PI * 2); squash = .05f * Mathf.Sin(k * Mathf.PI * 3); lift = -.35f * Mathf.Sin(k * Mathf.PI); }); if (r < .8f) Puff(habit.fx, 1.2f, Vector3.up * .3f); } break;
                    case Way.Dig: yield return r < .6f ? Under(true) : Heave(-10, 9, () => { Voice(.5f); Puff("dust", 1.4f, Vector3.up * .3f); }); yield return Over(Random.Range(1, 3f), null); break;
                    case Way.Doze: yield return Over(3.4f, k => { squash = -.05f + .035f * Mathf.Sin(k * Mathf.PI * 2); lean = 2; }); if (r < .3f) { Voice(.35f); yield return Over(.5f, k => lean = 2 + Mathf.Sin(k * 40) * 1.6f * (1 - k)); Puff("dust", 1.1f, new Vector3(-.8f, def.height * .7f, .2f)); Puff("dust", 1.1f, new Vector3(.7f, .3f, .3f)); } break;
                    case Way.Perch:
                        if (r < .45f) { var to = Somewhere(habit.roam); if (NavMesh.SamplePosition(to, out var h, 2, NavMesh.AllAreas) && Combat.Clear(body.position, h.position)) { Face(h.position); var from = body.position; for (int i = 0; i < 2; i++) Puff("dust", .9f, new Vector3(i - .5f, .2f, .1f)); yield return Over(.9f, k => { body.position = Vector3.Lerp(from, h.position, k); lift = 1.5f * Mathf.Sin(k * Mathf.PI); lean = -8 * Mathf.Sin(k * Mathf.PI); squash = .08f * Mathf.Sin(k * Mathf.PI * 5); }); Puff("dust", 1.1f, Vector3.up * .2f); } }
                        else if (r < .75f) for (int i = 0; i < 3; i++) yield return Over(.24f, k => lean = 17 * Mathf.Sin(k * Mathf.PI)); else { Voice(.6f); yield return Over(.8f, k => squash = .09f * Mathf.Sin(k * Mathf.PI * 5)); } yield return Over(Random.Range(.6f, 2), null); break;
                    default:
                        if (r < .35f) yield return Walk(Somewhere(habit.roam), habit.speed); else if (r < .75f) { Voice(.5f); yield return Heave(-7, 8, () => { float s = sr.flipX != def.facesLeft ? -1 : 1; var right = Camera.main ? Camera.main.transform.right : Vector3.right; for (int i = 0; i < 3; i++) Puff(habit.fx, 1.1f + i * .35f, right * s * (def.height * .35f + i * .7f) + Vector3.up * def.height * (.55f - i * .1f)); }); } else if (habit.lines.Length > 0) Say(habit.lines[Random.Range(0, habit.lines.Length)]); yield return Over(Random.Range(1, 2.6f), null); break;
                }
            }
        }
        /// The whip, and everybody finding something to do.
        IEnumerator Crack()
        {
            var m = mates[Random.Range(0, mates.Count)]; Face(m.body.position); Say(habit.lines[Random.Range(0, habit.lines.Length)]); Voice(.7f); yield return Heave(-13, 14, () => { if (Loud > .02f) Sound.Play("swing3", Loud * 1.4f); var right = Camera.main ? Camera.main.transform.right : Vector3.right; float s = sr.flipX != def.facesLeft ? -1 : 1; Puff("crescent", 1.2f, right * s * 1.4f + Vector3.up * def.height * .8f, s < 0 ? 160 : 20, 22); }); foreach (var o in mates) o.Start_(Random.Range(0, .25f)); yield return Answer(); yield return Over(1, null);
        }
        IEnumerator Answer() { if (mates.Count == 0 || habit.back.Length == 0) yield break; yield return Over(1.3f, null); mates[Random.Range(0, mates.Count)].Say(habit.back[Random.Range(0, habit.back.Length)]); }
        /// Somebody has come. It turns to look at them and does not take its eyes off.
        IEnumerator Notice(Vector3 at)
        {
            Face(at); if (!noticed) { noticed = true; said = 0; Say(habit.near); Voice(.9f); yield return Heave(-9, 6, () => Puff("dust", 1, Vector3.up * .15f)); } if (Random.value < .02f) yield return Over(.5f, k => squash = -.045f * Mathf.Sin(k * Mathf.PI)); yield return Over(.1f, null);
        }
        /// A follower that keeps the boss company until the fight.
        public MonsterSprite Follower(string id, Vector3 at)
        {
            var g = new GameObject("Follower " + id); g.transform.SetParent(body.parent, false); g.transform.position = NavMesh.SamplePosition(at, out var h, 4, NavMesh.AllAreas) ? h.position : body.position; var s = new GameObject("Sprite", typeof(SpriteRenderer)); s.SetActive(false); s.transform.SetParent(g.transform, false); var r = s.GetComponent<SpriteRenderer>(); r.sharedMaterial = sr.sharedMaterial; r.shadowCastingMode = sr.shadowCastingMode; var m = s.AddComponent<MonsterSprite>(); m.monster = id; m.mate = true; m.chief = this; s.SetActive(true); r.enabled = sr.enabled; mates.Add(m); return m;
        }
        public void Reset_() { lean = lift = squash = 0; pose = -1; noticed = false; body.position = home; if (act != null) { StopAllCoroutines(); act = StartCoroutine(Live()); } }
        public Vector3 At => body.position;
    }
}
