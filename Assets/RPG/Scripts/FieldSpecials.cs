using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

namespace RPG
{
    /// What the named moves of ordinary creatures look like. The name is called out first, the ground shows where it lands, and each kind has its own way out.
    public partial class FieldEnemy
    {
        public static readonly Dictionary<string, string> Kinds = new Dictionary<string, string>
        {
            { "Heavy Lunge", "charge" }, { "Straight On", "charge" }, { "Diving Talon", "swoop" }, { "Lunch!", "swoop" }, { "Downdraught", "swoop" }, { "Boarding Leap", "hop" }, { "Long Jump", "hop" }, { "Royal Jelly", "rain" },
            { "Cheap Shot", "feint" }, { "Heel", "feint" }, { "Snap", "snap" }, { "Snap Shut", "snap" }, { "Changing of the Guard", "snap" }, { "Cold Breath", "breath" }, { "Hot Breath", "breath" }, { "Dark Flame", "breath" }, { "Breathe On", "breath" },
            { "Static Coil", "coil" }, { "Undertow", "pull" }, { "Heave", "pull" }, { "Venom Dart", "darts" }, { "Hail Bolt", "darts" }, { "Spore Cloud", "cloud" }, { "Seed Burst", "cloud" }, { "Wick Dust", "cloud" },
            { "Ground Slam", "quake" }, { "Rockfall", "quake" }, { "Stone Answer", "quake" }, { "Baleful Gaze", "gaze" }, { "Long Passage", "gaze" }, { "Cold Lantern", "chase" }, { "Cold Hands", "chase" }, { "Cold Hand", "chase" }, { "Grave Chill", "chase" }, { "Blue Flame", "chase" },
            { "Hex Bolt", "hex" }, { "Forked Sky", "hex" }, { "Harvest Home", "reap" }, { "This Way, Sailor", "lure" }, { "False Light", "lure" }, { "Come In, The Water's Lovely", "lure" }, { "Sinking Mire", "lure" },
            { "Sting Rain", "rain" }, { "Thistle Rain", "rain" }, { "Howl", "howl" },
            { "Borrowed Arm", "bone" }, { "Belly Slide", "slide" }, { "All Together", "gang" }, { "Nip and Run", "nip" }, { "White on White", "vanish" }, { "Round the Corners", "spin" }, { "Second Arrow", "lead" }, { "Tail Over", "sting" }, { "Supper", "supper" },   // FieldOwn.cs
        };
        static readonly Dictionary<string, string> Answers = new Dictionary<string, string>
        {
            { "charge", "It runs straight. Step aside and it stumbles, with nothing to guard it." }, { "swoop", "It crosses right over you. Step out of the line, then turn round." }, { "hop", "It jumps twice. The second one lands where you went." }, { "feint", "It draws back first, then strikes from your side." },
            { "snap", "Two quick bites, left and right, then a big one down the middle." }, { "breath", "It spreads as it goes out. Stand beside it, not in front." }, { "coil", "First where it is, then all round it. Step in after the first." }, { "pull", "The wave drags you in. Keep out of it, or roll away at once." },
            { "darts", "Three shots, each at where you are. Keep moving sideways." }, { "cloud", "The shots are slow. Walk through the gaps." }, { "quake", "The ground breaks towards you in steps. Go round the side." }, { "gaze", "A long, narrow line, and then a second one." }, { "chase", "It comes up under your feet, five times. Do not stop walking." },
            { "hex", "It strikes in a ring all round you. Stand still in the middle." }, { "reap", "It sweeps everything in front of it, twice. Get behind it." }, { "lure", "The light draws you in. Walk the other way until it bursts." }, { "rain", "Drops fall all about, with gaps between. Find one and wait." }, { "howl", "It hits everything close by, and wakes its friends." },
            { "bone", "It throws its arm, and the arm comes back the same way. Wait for both." }, { "slide", "It slides on its belly. Step aside, and keep off what it leaves behind." }, { "gang", "They all lunge at once, from where they stand. Do not let them get round you." }, { "nip", "It runs past, then comes back from the other side. Turn with it." }, { "vanish", "It fades into the snow. Watch the ground: that is where it comes down." }, { "spin", "Three turns in its shell. After the last one it is dizzy." }, { "lead", "The first arrow is for where you are, the second for where you are going. Change your mind." }, { "sting", "The claws come from the front and the tail lands behind you. Step to the side." }, { "supper", "What it bites off you, it keeps. Do not feed it." },
        };
        static readonly Dictionary<string, string> Habits = new Dictionary<string, string> { { "leap", "It jumps at where you are standing. Move as it takes off." }, { "burrow", "It goes under and comes up beneath you. Keep moving." }, { "guard", "It blocks most blows. Strike as it swings, or use what it is weak to." }, { "orbit", "It circles before it strikes. Let it come to you." }, { "blink", "It vanishes, and comes back with shots all round." }, { "lob", "What it throws stays on the ground for a while." }, { "mend", "It heals its friends. Beat it first." }, { "burst", "It swells up and bursts. Get clear, or stop it first." }, { "thief", "It runs with its purse. Be quick." } };
        /// What to watch for, in a sentence or two. Nothing for the great ones: they are for you to find out.
        public static string Advice(EnemyDef e) => e.boss ? null : e.style != "burst" && e.special != null && Kinds.TryGetValue(e.special, out var k) && Answers.TryGetValue(k, out var a) ? a : e.style != null && Habits.TryGetValue(e.style, out var h) ? h : null;
        /// Moves that carry their owner or their reach far enough to begin from a distance.
        static readonly HashSet<string> Long = new HashSet<string> { "charge", "swoop", "hop", "breath", "pull", "quake" };
        bool eager; string Kind => def.special != null && Kinds.TryGetValue(def.special, out var k) ? k : null;
        bool Keen(float dist) => eager && !def.rooted && dist < 7.5f && dist > 3 && Kind is string k && Long.Contains(k);

        IEnumerator Named(string kind, Hero hero, Vector3 d, float far)
        {
            float p = def.specialPower, some = p * .7f; Turn(d); switch (kind)
            {
                case "charge":   // runs right through where you stood. If it hits nobody it stumbles, and then nothing guards it
                    {
                        float len = Mathf.Clamp(far + 3.5f, 6, 9.5f), wide = Radius * 2 + .5f; bool bit = false; GroundMark m = null; m = GroundMark.Line(transform.position, d, len, wide, .85f, this, () => { foreach (var h in Combat.Heroes) if (h && h.Alive && !h.Dodging && m.Covers(h.transform.position)) bit = true; Land(m, p); CameraRig.Kick(.14f); });
                        yield return Windup(.85f); Sound.Cry(def.voice, .5f, .1f); yield return Dash(d, len * .85f, .3f); if (!bit) { stagger = Mathf.Max(stagger, 1.3f); CombatHud.Say(transform.position + Vector3.up * Tall, "Stumbles", new Color(.8f, .9f, 1), .9f); Fx.Play("dust", transform.position + Vector3.up * .2f, 1.2f, null, 0, false, false, 14); } break;
                    }
                case "swoop":   // goes up, crosses over you and is behind you
                    {
                        float len = Mathf.Clamp(far + 4, 6.5f, 10); Strike(d, len, 1.5f, .8f, p); yield return Fly(.4f, 0, 1.6f, Vector3.zero); yield return Windup(.4f); yield return Fly(.36f, 1.6f, .2f, d * len * .9f); lift = 0; yield return Wait(.3f); break;
                    }
                case "hop":   // twice, and the second is where you went
                    for (int i = 0; i < 2 && hero; i++) yield return Leap(hero.transform.position, 1.45f + Radius * .4f, i == 0 ? some : p * .85f, .85f); break;
                case "feint":   // draws back, steps to your side and strikes from there
                    {
                        yield return Windup(.35f); int side = Random.value < .5f ? 1 : -1; if (!hero) break; var to = Ground(hero.transform.position + Quaternion.Euler(0, 80 * side, 0) * -d * (Radius + 1.3f), 1); if (!def.rooted && Combat.Clear(transform.position, to)) yield return Slide(to, .2f); d = To(hero); Turn(d); Strike(d, Radius + 2.2f, 1.6f, .6f, p); yield return Windup(.6f); yield return Dash(d, 1, .12f); break;
                    }
                case "snap":   // left, right, and shut
                    for (int i = 0; i < 3; i++) { d = i < 2 ? d : To(hero); Turn(d); float t = i < 2 ? .5f : .7f; Strike(Quaternion.Euler(0, i == 0 ? 28 : i == 1 ? -28 : 0, 0) * d, Radius + 2.3f, 1.25f, t, i < 2 ? some : p); yield return Windup(t); yield return Wait(.08f); } break;
                case "breath":   // widens as it goes out: get close or to the side
                    {
                        yield return Windup(.45f); var from = transform.position; Sound.Play("spell", .45f); for (int row = 0; row < 3; row++) for (int i = 0; i <= row; i++) Ring(from + Quaternion.Euler(0, (i - row / 2f) * 30, 0) * d * (Radius + 1.7f + row * 1.9f), 1.05f + row * .12f, .55f + row * .22f, some, row == 2); yield return Windup(1); break;
                    }
                case "coil":   // first where it is, then all round that: step in once it has cracked
                    {
                        float r = Radius + 1.7f; var mid = transform.position; Ring(mid, r, .8f, p); int n = 8; for (int i = 0; i < n; i++) Ring(mid + Way(i * 360f / n) * (r + 1.5f), 1.4f, 1.45f, some); yield return Windup(.8f); yield return Windup(.6f); break;
                    }
                case "pull":   // whoever is caught is dragged in, and then it closes over them
                    {
                        float len = Mathf.Clamp(far + 2, 5, 8.5f); GroundMark m = null; m = GroundMark.Line(transform.position, d, len, 1.7f, .8f, this, () => { foreach (var h in Combat.Heroes) if (h && h.Alive && !h.Dodging && m.Covers(h.transform.position)) Drag(h, transform.position, Mathf.Max(0, Combat.Flat(h.transform.position - transform.position).magnitude - Radius - 1)); Land(m, some); for (float k = 1; k < len; k += 1.5f) Fx.Play("wave", transform.position + d * k + Vector3.up * .4f, .9f, Color.Lerp(Color.white, Shot, .4f), 0, false, false, 16); Sound.Play("magic", .5f); }); yield return Windup(.8f); Ring(transform.position, Radius + 1.6f, .95f, some); yield return Windup(.95f); break;
                    }
                case "darts":   // three, one after the other, each at where you are by then
                    yield return Windup(.5f); for (int i = 0; i < 3 && hero; i++) { d = To(hero); Turn(d); Shoot(d, some * .62f, Shot, 9.5f); if (i == 2) Ring(hero.transform.position, 1.2f, .9f, some * .52f, def.special == "Venom Dart"); Sound.Play("magic", .4f, .1f); struck = Time.time; yield return Wait(.3f); } yield return Wait(.5f); break;
                case "cloud":   // slow, all round, with room to walk between
                    { yield return Windup(.7f); Sound.Play("magic", .5f); float turn = Random.Range(0, 36f); for (int k = 0; k < 2; k++) { for (int i = 0; i < 9; i++) Shoot(Way(turn + i * 40 + k * 20), some * .8f, Shot, 3.6f); yield return Wait(.55f); } break; }
                case "quake":   // the ground breaks towards you, a step at a time
                    { var from = transform.position; for (int i = 0; i < 4; i++) Break(from + d * (Radius + .9f + i * 2.05f), 1.35f, .8f + i * .2f, i == 0 ? p : some); yield return Windup(.8f); CameraRig.Kick(.2f); yield return Wait(.7f); break; }
                case "gaze":   // a long narrow look, and then another
                    for (int i = 0; i < 2 && hero; i++) { d = To(hero); Turn(d); float t = i == 0 ? 1 : .75f; Beam(transform.position + d * Radius * .5f, d, 11, 1.25f, t, i == 0 ? p : some); yield return Windup(t); yield return Wait(.12f); } break;
                case "chase":   // comes up under your feet, again and again: keep walking
                    for (int i = 0; i < 5 && hero; i++) { Ring(hero.transform.position, 1.15f, .7f, some * .48f); drawn = .3f + .15f * i; yield return Wait(.34f); } drawn = -1; struck = Time.time; yield return Wait(.6f); break;
                case "hex":   // a ring round you with a safe middle: stand still
                    if (def.special == "Forked Sky") { yield return Forks(hero); break; } { var mid = hero.transform.position; Fx.Play("rune", mid + Vector3.up * .08f, 1.5f, new Color(Shot.r, Shot.g, Shot.b, .8f), 0, false, true, 9); for (int i = 0; i < 6; i++) Ring(mid + Way(i * 60) * 2.35f, 1.25f, 1, some); yield return Windup(1); } break;
                case "reap":   // half a circle, then the other half
                    for (int k = 0; k < 2; k++) { if (k == 1) { d = To(hero); Turn(d); } for (int i = -2; i <= 2; i++) Strike(Quaternion.Euler(0, i * 26, 0) * d, Radius + 2.8f, 1.5f, k == 0 ? .95f : .75f, i == 0 ? p : some, i == 0); yield return Windup(k == 0 ? .95f : .75f); yield return Wait(.2f); } break;
                case "lure":   // a light that draws you to it. Walk the other way
                    {
                        if (!hero) break; var side = Quaternion.Euler(0, Random.value < .5f ? 70 : -70, 0) * d; var at = Ground(hero.transform.position + side * 2.6f); if (!Combat.Clear(hero.transform.position, at)) at = Ground(hero.transform.position - d * 1.5f); Fx.Play("rune", at + Vector3.up * .08f, 1.7f, new Color(Shot.r, Shot.g, Shot.b, .9f), 0, false, true, 8); Ring(at, 2.1f, 1.35f, p, def.special == "Sinking Mire");
                        for (float t = 0; t < 1.3f;) { if (!Combat.Paused) { t += Time.deltaTime; drawn = Mathf.Clamp01(t / 1.3f); foreach (var h in Combat.Heroes) if (h && h.Alive && !h.Dodging) { var o = Combat.Flat(at - h.transform.position); if (o.magnitude > .3f && o.magnitude < 4.5f) Drag(h, at, 1.5f * Time.deltaTime); } if (Random.value < Time.deltaTime * 26) Sparks.Emit(at + new Vector3(Random.Range(-2f, 2), .3f, Random.Range(-2f, 2)), Shot, 1, .8f, .16f); } yield return null; } drawn = -1; struck = Time.time; break;
                    }
                case "rain":   // a scatter that leaves gaps
                    { yield return Windup(.4f); var mid = hero ? hero.transform.position : transform.position; for (int i = 0; i < 7; i++) { var at = i == 0 ? mid : mid + Way(i * 60 + Random.Range(-14, 14)) * Random.Range(2.3f, 3.6f); Ring(at, 1.05f, .8f, some); yield return Wait(.09f); } yield return Windup(.7f); break; }
                case "howl": yield return Howl(); break;
                default: yield return Tricks(kind, hero, d, far); break;   // FieldOwn.cs
            }
        }
        /// Does its named move at once. For tests and pictures.
        public void Show(Hero hero) { if (acting || Kind == null) return; Engaged = true; StopAllCoroutines(); act = StartCoroutine(One()); IEnumerator One() { acting = true; var o = Combat.Flat(hero.transform.position - transform.position); aim = o.normalized; yield return Named(Kind, hero, aim, o.magnitude); yield return Wait(.25f); acting = false; wait = 99; } }
        /// One stroke along the ground.
        void Strike(Vector3 dir, float len, float wide, float time, float power, bool loud = true)
        { GroundMark m = null; m = GroundMark.Line(transform.position, dir, len, wide, time, this, () => { Land(m, power); Claw(dir, Mathf.Min(len * .55f, Radius + 2), 1.2f, Shot); if (loud) Sound.Any("swing", 3, .5f); }); }
        /// Stone and dust.
        void Break(Vector3 at, float r, float time, float power)
        { if (!NavMesh.SamplePosition(at, out var h, 1.5f, NavMesh.AllAreas)) return; GroundMark m = null; m = GroundMark.Circle(h.position, r, time, this, () => { Land(m, power); Fx.Play("dust", m.At + Vector3.up * .3f, r, null, 0, false, false, 14); Combat.Burst(m.At + Vector3.up * .3f, new Color(.65f, .52f, .38f), 12, 5, .22f); Sound.Any("hit", 3, .35f); }); }
        IEnumerator Fly(float time, float low, float high, Vector3 along)
        { for (float t = 0; t < time;) { if (!Combat.Paused) { t += Time.deltaTime; lift = Mathf.Lerp(low, high, Mathf.SmoothStep(0, 1, t / time)); if (along != Vector3.zero && agent.isOnNavMesh && !def.rooted) agent.Move(along * Mathf.Min(1, Time.deltaTime / time)); } yield return null; } }
        IEnumerator Slide(Vector3 to, float time)
        { var o = Combat.Flat(to - transform.position); Fx.Play("dust", transform.position + Vector3.up * .15f, .8f, null, 0, false, false, 16); for (float t = 0; t < time;) { if (!Combat.Paused) { t += Time.deltaTime; if (agent.isOnNavMesh) agent.Move(o * Mathf.Min(1, Time.deltaTime / time)); } yield return null; } }
        /// Moves somebody over ground they could have walked on themselves.
        static void Drag(Hero h, Vector3 to, float by) { var a = h.GetComponent<NavMeshAgent>(); var o = Combat.Flat(to - h.transform.position); if (a && a.isOnNavMesh && o.magnitude > .05f) a.Move(o.normalized * Mathf.Min(by, o.magnitude)); }
    }
}
