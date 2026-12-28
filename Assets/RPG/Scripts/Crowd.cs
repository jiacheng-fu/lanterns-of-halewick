using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// The people nobody has a story for: townsfolk going from door to door, neighbours talking, children at tag, the watch with its lamp, and travellers on the roads.
    public class Crowd : MonoBehaviour
    {
        enum Job { Walk, Chat, Play, Watch, Road }
        class Soul { public Job job; public GameObject g; public NavMeshAgent a; public CharacterSprite s; public Vector3 to, home; public bool door, road; public float wait, stuck, said, age, fade = 1; public Soul mate; public readonly Nerve nerve = new Nerve(); public SpriteRenderer sr; public Light lamp; public int line; }
        readonly List<Soul> all = new List<Soul>(); static EncounterArea[] wild; float next = .1f; string scene; Vector3[] doors, gates; bool first = true; public static Crowd I; public int Count => all.Count; public string Jobs => string.Join(" ", all.GroupBy(x => x.job).Select(x => x.Key + ":" + x.Count()));
        void Awake() { I = this; scene = Attraction.Region; wild = FindObjectsOfType<EncounterArea>(); doors = FindObjectsOfType<Door>().Select(d => d.transform.position).ToArray(); gates = FindObjectsOfType<Portal>().Select(p => p.transform.position - p.way * 4).ToArray(); }
        public static bool Town(Vector3 p) => Place.At(p) || Attraction.All.Any(a => a is Board && (a.transform.position - p).sqrMagnitude < (Attraction.Region == "Fenmere" ? 1500 : 500)) || Attraction.Region == "game" && wild != null && !wild.Any(w => w && w.Has(p));

        string Sheet(Job j, Vector3 at) => Looks.Pick(j == Job.Play ? Looks.Kids(scene) : j == Job.Watch ? Looks.Watch(scene) : j == Job.Road ? Random.value < .5f ? Looks.Folk(scene) : Looks.Road : scene == "Frostpeak" && Random.value < .3f ? Snowy : (scene == "Saltcove" || scene == "game") && Random.value < .07f ? Salts : Random.value < (scene == "game" ? .12f : .02f) ? Looks.Rich : Looks.Folk(scene), at); static readonly string[] Snowy = { "Snow-M-01", "Snow-M-01d" }, Salts = { "Pirate-F-01", "Pirate-F-01d" };
        static T Pick<T>(IList<T> l) => l[Random.Range(0, l.Count)];

        // ---------------------------------------------------------------- what they say
        static readonly string[][] Talk =
        {
            new[] { "So I told him, that's not a goose.", "And was it?", "It was a goose." }, new[] { "Lamp oil's gone up again.", "Everything's gone up.", "Except my roof. That's coming down." }, new[] { "Have you seen my hat?", "It's on your head.", "My other hat." }, new[] { "Did you hear the wind last night?", "That was my husband." }, new[] { "They say there's money buried out there.", "They say that about everywhere.", "Somebody's got to have buried it." },
            new[] { "Are you coming to the inn later?", "Is there music?", "There's always music.", "Then no." }, new[] { "My cousin fought a slime once.", "Who won?", "We don't ask." }, new[] { "You owe me two eggs.", "One egg.", "Two. I count eggs." }, new[] { "The new notices are up.", "Anything good?", "Good pay. Bad teeth." }
        };
        static readonly Dictionary<string, string[][]> Local = new Dictionary<string, string[][]>
        {
            { "game", new[] { new[] { "Herring boats are late.", "Fog on the bar.", "There's always fog on the bar." }, new[] { "A gull took my lunch.", "Same gull?", "I'd know him anywhere." } } }, { "Greenhollow", new[] { new[] { "Barley's coming on.", "Rain by Thursday.", "You said that Thursday." } } },
            { "Saltcove", new[] { new[] { "Sand in everything.", "Sand in the bread, even.", "That's my recipe." } } }, { "Frostpeak", new[] { new[] { "Mild today.", "I can feel both my feet!", "Practically summer." } } }, { "Suncleft", new[] { new[] { "The well's sweet this morning.", "Keep your voice down, they'll all want some." } } }, { "Fenmere", new[] { new[] { "Lost another boot.", "Same leg?", "The fen has its favourites." } } }
        };
        static readonly string[] Hello = { "Morning.", "Mind how you go.", "Lovely boots.", "After you.", "Hm? Oh, hello." }, Rainy = { "It'll pass.", "There goes my washing.", "Lovely, if you're a duck.", "In you go, before you rust.", "I only came out for bread." }, Late = { "Late to be out.", "Mind the dark patches.", "Off home, me.", "Evening." }, Patrol = { "All's well.", "Evening. Keep to the lamps.", "Nothing to see. I've looked." }, Way = { "Long road.", "Watch the verges. Something's about.", "There's a fire further on, if you need one.", "Don't sleep near the stones.", "Heading in? Tell them I'm nearly there." }, Tag = { "You're it!", "No, YOU'RE it!", "Can't catch me!", "That doesn't count!", "Wait for me!" };
        void Say(Soul b, string s) { b.said = Time.time; CombatHud.Say(b.g.transform.position + Vector3.up * 1.1f, s, new Color(1, .96f, .86f), .82f); }

        // ---------------------------------------------------------------- coming and going
        static bool Seen(Vector3 p) { var c = Camera.main; if (!c) return false; var v = c.WorldToViewportPoint(p + Vector3.up); return v.z > 0 && v.x > -.05f && v.x < 1.05f && v.y > -.1f && v.y < 1.05f; }
        public static bool Roomy(Vector3 at, float r, float gap, out Vector3 p) { p = at; if (!NavMesh.SamplePosition(at, out var h, r, NavMesh.AllAreas)) return false; p = h.position; return NavMesh.FindClosestEdge(p, out var e, NavMesh.AllAreas) && e.distance > gap; }
        Soul Make(Job j, Vector3 at, float speed)
        {
            var g = new GameObject("Passer-by"); g.transform.SetParent(transform); g.transform.position = at; var a = g.AddComponent<NavMeshAgent>(); a.radius = .28f; a.height = 1.7f; a.updateRotation = false; a.speed = speed; a.acceleration = 9; a.stoppingDistance = .3f; a.avoidancePriority = Random.Range(75, 95); a.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance; a.Warp(at);
            var v = new GameObject("Sprite", typeof(SpriteRenderer)); v.transform.SetParent(g.transform, false); var c = v.AddComponent<CharacterSprite>(); c.material = PlayerController.I.sprite.material; c.sheet = Sheet(j, at); c.Glances = true; c.Reload(); var b = new Soul { job = j, g = g, a = a, s = c, sr = v.GetComponent<SpriteRenderer>(), home = at, to = at, wait = Random.Range(.2f, 2), said = -99 };
            if (j == Job.Watch) { var l = new GameObject("Lamp").AddComponent<Light>(); l.transform.SetParent(g.transform, false); l.transform.localPosition = new Vector3(.3f, 1.1f, .4f); l.type = LightType.Point; l.color = new Color(1, .72f, .36f); l.range = 7; l.intensity = 1.5f; l.shadows = LightShadows.None; b.lamp = l; } b.nerve.kind = j == Job.Watch ? Nerve.Kind.Watch : j != Job.Play && Random.value < (j == Job.Road ? .6f : .4f) ? Nerve.Kind.Bold : Nerve.Kind.Timid; all.Add(b); return b;
        }
        void Bring(Vector3 me)
        {
            bool night = DayNight.IsNight, town = Town(me); int walkers = all.Count(x => x.job == Job.Walk), max = scene == "game" ? 9 : 6; if (night || Shower.Wet > .4f) max = 2;
            if (!town) { if (gates.Length == 0 || all.Count(x => x.job == Job.Road) >= (night ? 1 : 3) || !first && Random.value < .6f) return; for (int i = 0; i < 3 && !Traveller(me); i++) ; return; }
            if (night) { if (all.Count(x => x.job == Job.Watch) < 2) { if (Spot(me, 12, 30, .8f, out var w)) Make(Job.Watch, w, 1.3f); return; } }
            else { if (all.Count(x => x.job == Job.Play) == 0 && Random.value < .5f && Spot(me, 8, 26, 1.6f, out var k)) { Soul last = null; for (int i = 0; i < 3; i++) { Roomy(k + new Vector3(i - 1, 0, (i % 2) * .8f), 1.5f, .3f, out var q); var b = Make(Job.Play, q, 3.1f + i * .2f); b.home = k; b.mate = last; last = b; } all[all.Count - 3].mate = last; return; } if (all.Count(x => x.job == Job.Chat) < (scene == "game" ? 6 : 4) && Random.value < .6f && Spot(me, 7, 30, scene == "Fenmere" ? .65f : 1.1f, out var c)) { var side = Quaternion.Euler(0, Random.Range(-35, 35), 0) * Vector3.right * .62f; if (Roomy(c + side, .5f, .3f, out var p1) && Roomy(c - side, .5f, .3f, out var p2)) { var x = Make(Job.Chat, p1, 1.3f); var y = Make(Job.Chat, p2, 1.3f); x.mate = y; y.mate = x; x.wait = Random.Range(1, 4f); x.line = 0; y.line = -1; } return; } }
            if (walkers >= max) return; var near = doors.Where(d => (d - me).magnitude < 42 && (first || !Seen(d) || (d - me).magnitude > 6)).ToArray(); if (near.Length > 0 && Random.value < .5f) { var d = Pick(near); if (Roomy(d, 3, 0, out var o) && Zone.Reachable(me, o)) { var b = Make(Job.Walk, o, Random.Range(1.2f, 1.8f)); b.fade = 0; b.sr.color = new Color(1, 1, 1, 0); return; } } if (Spot(me, 14, 36, scene == "Fenmere" ? .3f : .5f, out var s)) Make(Job.Walk, s, Random.Range(1.2f, 1.8f));
        }
        bool Spot(Vector3 me, float lo, float hi, float gap, out Vector3 at) { at = me; for (int i = 0; i < (scene == "Fenmere" ? 48 : 16); i++) { var o = Random.insideUnitCircle.normalized * Random.Range(lo, hi); bool room = Roomy(me + new Vector3(o.x, 0, o.y), 3, gap, out var p); at = p; if (room && Town(p) && (first || !Seen(p)) && !Portal.Near(p, 5) && doors.All(d => (d - p).sqrMagnitude > 6) && all.All(x => (x.home - p).sqrMagnitude > 9) && Attraction.All.All(x => (x.transform.position - p).sqrMagnitude > 6) && Zone.Reachable(me, p)) return true; } return false; }
        readonly List<Vector3> way = new List<Vector3>();
        /// Someone on the road between two gates, met part of the way along.
        bool Traveller(Vector3 me)
        {
            if (!OnRoad(me, out var at, out var b)) return false; var t = Make(Job.Road, at, 1.7f); t.to = b; t.a.SetDestination(b); if (Random.value < .35f && Zone.Snap(at + Vector3.right, 1.5f, out var q)) { var o = Make(Job.Road, q, 1.7f); o.to = b; o.a.SetDestination(b); } return true;
        }
        /// A place out of sight on the way between two ends of the country, and where that way leads.
        public bool OnRoad(Vector3 me, out Vector3 at, out Vector3 b)
        {
            at = b = me; if (gates.Length == 0) return false; var a = Pick(gates); var ends = gates.Concat(FindObjectsOfType<Place>().Select(p => p.transform.position)).Where(e => (e - a).magnitude > 30).ToArray(); if (ends.Length == 0) return false; b = Pick(ends); if (!Zone.Snap(a, 5, out a) || !Zone.Snap(b, 8, out b) || !Zone.Route(a, b, way)) return false; var picks = new List<Vector3>(); for (int i = 1; i < way.Count; i++) { float len = (way[i] - way[i - 1]).magnitude; for (float d = 0; d < len; d += 5) { var p = Vector3.Lerp(way[i - 1], way[i], d / len); float r = (p - me).magnitude; if (r > (first ? 9 : 20) && r < 44 && (first || !Seen(p)) && !Lair.Near(p, 18)) picks.Add(p); } }
            if (picks.Count == 0 || !Zone.Snap(Pick(picks), 3, out at)) return false; return Zone.Reachable(me, at);
        }
        void Update()
        {
            var p = PlayerController.I; if (!p || !Game.I || Boat.Current) return; var me = p.transform.position; bool hold = Game.I.Busy; if (!hold && (next -= Time.deltaTime) < 0) { if (first) { for (int i = 0; i < 26; i++) Bring(me); first = false; } else Bring(me); next = Random.Range(.8f, 1.8f); }
            for (int i = all.Count - 1; i >= 0; i--) { var b = all[i]; if (Live(b, me, hold)) continue; if (b.g) Destroy(b.g); all.RemoveAt(i); foreach (var o in all) if (o.mate == b) o.mate = null; }
        }
        bool Live(Soul b, Vector3 me, bool hold)
        {
            if (!b.a.isOnNavMesh) return false; var at = b.g.transform.position; float d = (at - me).magnitude, dt = Time.deltaTime; if (d > 58 || (DayNight.IsNight && (b.job == Job.Play || b.job == Job.Chat) || !DayNight.IsNight && b.job == Job.Watch) && !Seen(at)) return false; b.a.isStopped = hold; b.s.Velocity = hold ? Vector3.zero : b.a.velocity; if (hold) return true; b.age += dt; bool was = b.nerve.Scared, scared = b.nerve.Step(b.a, b.s, dt); if (scared && !was) Bolt(b, at);
            if (scared && !b.door) { if (b.job == Job.Chat) { if (b.mate != null) { b.mate.mate = null; b.mate = null; } b.job = Job.Walk; } b.stuck = 0; return true; } if (b.nerve.Calmed) { b.a.speed = b.job == Job.Play ? 3.2f : b.job == Job.Road ? 1.7f : 1.4f; b.wait = Random.Range(1, 3f); if (b.job == Job.Road) b.a.SetDestination(b.to); }
            if (b.door && Arrived(b)) { b.fade -= dt * 2.2f; if (b.fade <= 0) return false; } else if (b.fade < 1) b.fade = Mathf.Min(1, b.fade + dt * 2); if (b.sr.color.a != b.fade) b.sr.color = new Color(1, 1, 1, b.fade);
            if (b.job != Job.Play && b.job != Job.Chat && d < 3.2f && Time.time - b.said > 40 && !Game.I.Fighting && Random.value < .5f) Say(b, Pick(b.job == Job.Watch ? Patrol : b.job == Job.Road ? Way : Shower.Wet > .4f && !Shower.Snow ? Rainy : DayNight.IsNight ? Late : DayNight.Hour > 11.5f && Random.value < .5f ? Hello.Skip(1).ToArray() : Hello)); else if (d < 3.2f && Time.time - b.said > 40) b.said = Time.time - 25;
            if (b.a.hasPath && b.a.velocity.magnitude < .12f && !Arrived(b)) { b.stuck += dt; if (b.stuck > 2) { b.stuck = 0; b.door = false; b.a.ResetPath(); b.wait = Random.Range(.3f, 1.5f); if (b.job == Job.Road) { if (!Seen(at)) return false; b.a.SetDestination(b.to); } } } else b.stuck = 0;
            switch (b.job)
            {
                case Job.Chat: Chatter(b, at, d, dt); break;
                case Job.Play:
                    if ((b.wait -= dt) < 0) { b.wait = Random.Range(.5f, 1.1f); var o = Random.insideUnitCircle * 5; var goal = b.mate != null && b.mate.g ? b.mate.g.transform.position + b.mate.a.velocity * .5f + new Vector3(o.x, 0, o.y) * .3f : b.home + new Vector3(o.x, 0, o.y); if ((goal - b.home).magnitude > 6.5f) goal = b.home + new Vector3(o.x, 0, o.y); if (Zone.Snap(goal, 1.5f, out var q)) b.a.SetDestination(q); if (d < 15 && Time.time - b.said > 9 && Random.value < .12f) Say(b, Pick(Tag)); } break;
                case Job.Road: if (Arrived(b) && b.age > 2) return Seen(at) && (b.wait -= dt) > -8; b.a.speed = 1.7f; break;
                default:
                    if (!Arrived(b) || b.door) break; if ((b.wait -= dt) > 0) break; b.wait = b.job == Job.Watch ? Random.Range(1, 3f) : Random.Range(1.5f, 6); var some = doors.Where(x => (x - at).magnitude > 6 && (x - at).magnitude < 45).ToArray(); if (b.job == Job.Walk && some.Length > 0 && Random.value < (DayNight.IsNight || Shower.Wet > .4f ? .9f : .4f) && Roomy(Pick(some), 3, 0, out var e) && Zone.Reachable(at, e)) { b.to = e; b.door = true; b.a.SetDestination(e); break; }
                    for (int i = 0; i < 6; i++) { var o = Random.insideUnitCircle.normalized * Random.Range(7, 22); if (Roomy(at + new Vector3(o.x, 0, o.y), 2, .4f, out var q) && Town(q) && Zone.Reachable(at, q)) { b.to = q; b.a.SetDestination(q); break; } } break;
            }
            return true;
        }
        /// Whoever is frightened and has a door at hand is through it before the trouble gets there.
        void Bolt(Soul b, Vector3 at)
        {
            if (!b.nerve.Hides || b.job == Job.Road) return; var foes = Combat.Foes; Vector3? best = null; float near = 22; foreach (var x in doors) { float d = (x - at).magnitude; if (d >= near || foes.Any(f => f && f.Alive && ((f.transform.position - x).magnitude < 7 || Vector3.Dot(Combat.Flat(f.transform.position - at).normalized, Combat.Flat(x - at).normalized) > .6f))) continue; if (Roomy(x, 3, 0, out var e) && Zone.Reachable(at, e)) { near = d; best = e; } }
            if (best.HasValue) { b.to = best.Value; b.door = true; b.a.speed = 4.8f; b.a.SetDestination(b.to); }
        }
        static bool Arrived(Soul b) => !b.a.pathPending && (!b.a.hasPath || b.a.remainingDistance < .5f);
        /// Two neighbours take turns, one line at a time, and only when someone is near enough to overhear.
        string[] now; Soul speaker;
        void Chatter(Soul b, Vector3 at, float d, float dt)
        {
            if (b.mate == null) { b.job = Job.Walk; b.line = 0; return; } if (b.a.velocity.magnitude < .1f) b.s.Face(b.mate.g.transform.position - at); if (b.line < 0 || d > 11 || Game.I.Fighting) return; if ((b.wait -= dt) > 0) return; if (speaker != null && speaker != b && speaker.g && (speaker.g.transform.position - me).magnitude < 11) { b.wait = 2; return; }
            if (b.line == 0 || now == null || speaker != b || b.line >= now.Length) { speaker = b; now = (Local.TryGetValue(scene, out var l) || (l = Land.Of(scene)?.Talk) != null) && Random.value < .35f ? Pick(l) : Pick(Talk); b.line = 0; } Say(b.line % 2 == 0 ? b : b.mate, now[b.line]); b.line++; b.wait = 2.6f; if (b.line >= now.Length) { b.line = 0; b.wait = Random.Range(9, 20); speaker = null; }
        }
        /// For the tests: how many are frightened, and how often two people in sight of each other look the same.
        public int Scared => all.Count(b => b.nerve.Scared); public int Twins { get { int n = 0; for (int i = 0; i < all.Count; i++) if (CharacterSprite.All.Any(o => o && o != all[i].s && o.sheet == all[i].s.sheet && (o.transform.position - all[i].g.transform.position).magnitude < 30)) n++; return n; } }
        Vector3 me => PlayerController.I.transform.position;
    }
}
