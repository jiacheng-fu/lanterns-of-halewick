using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace RPG
{
    /// Works out where the followed quest leads and the way there, through doors, other areas and across the water. Pressing the guide button lays arrows on the ground for a few seconds.
    public class Guide : MonoBehaviour
    {
        public static Guide I; public static Vector3? Target; public static string Hint = ""; /// The pin for the next step and for the quest's real goal.
        public static string Sign = "m_goal", Kind = "m_goal";  public static Atlas.Spot Zone; public static readonly List<Vector3> Way = new List<Vector3>(); public static float Length;
        /// A place you marked on the map yourself. It is followed before the quest until you get there.
        public static (string scene, Vector3 at, string name)? Pin; /// Somebody worth seeing who is not part of a quest under way. Followed until you have spoken to them.
        public static (string npc, string why)? Errand; public static Vector3? Quest; public static string QuestSign = "m_goal";
        public const float Stay = 7; public static bool Showing => I && I.left > 0; float next, left, age; readonly SpriteRenderer[] marks = new SpriteRenderer[9]; Transform set;
        void Awake() { I = this; GameState.Changed += Soon; } void OnDestroy() => GameState.Changed -= Soon; void Soon() => next = 0;

        // ---------------------------------------------------------------- where
        /// Where people said to look, when the same creatures also live somewhere nearer.
        static readonly Dictionary<string, string> Told = new Dictionary<string, string> { { "s1", "Whisperwood" }, { "m2", "Whisperwood" } }; static string[] prey = new string[0];
        /// One of the creatures that are wanted, close enough to walk to.
        static Vector3? Prey(Vector3 at) { Kind = Sign = "m_goal_fight"; var f = Combat.Foes.Where(x => x && x.Alive && !x.Hidden && prey.Contains(x.def.id) && Vector3.Distance(x.transform.position, at) < 90).OrderBy(x => Vector3.Distance(x.transform.position, at)).FirstOrDefault(x => RPG.Zone.Reachable(at, x.transform.position)); return f ? f.transform.position : (Vector3?)null; }
        /// Everything that would move the followed quest on.
        public static List<Atlas.Spot> Wanted(GameState s, out string hint)
        {
            hint = ""; Kind = "m_goal"; var q = s.Tracked(); var all = Atlas.I.spots; List<Atlas.Spot> Person(string id) => all.Where(o => o.kind == "npc" && o.id == id).ToList();
            if (Abroad(SceneManager.GetActiveScene().name) is Atlas.Spot far) { Kind = "m_goal_fight"; return new List<Atlas.Spot> { far }; } if (Errand.HasValue) { Kind = "m_goal_talk"; return Person(Errand.Value.npc); }
            if (q != null && !s.Ready(q) && q.goals.Any(o => o.goal == Goal.Light)) { var step = Tale.Step(s); if (step == null) return Person(q.turnIn); if (!s.Active(step.id)) { Kind = "m_goal_talk"; return Person(step.giver); } q = step; }
            if (q == null) { var n = GameData.Quests.FirstOrDefault(x => x.main && s.Available(x)); return n != null ? Person(n.giver) : new List<Atlas.Spot>(); }
            Kind = "m_goal_talk"; if (s.Ready(q)) return Person(q.turnIn);
            for (int g = 0; g < q.goals.Length; g++)
            {
                var o = q.goals[g]; if (s.Progress(q, g) >= o.count) continue; if (o.goal == Goal.Talk) return Person(o.target);
                if (o.goal == Goal.Collect) { var found = all.Where(p => p.kind == "item" && p.id == o.target && !s.Flag(p.extra)).ToList(); if (found.Count > 0) { Kind = "m_goal_item"; return found; } }
                if (o.target == TangleAltar.Paid && all.FirstOrDefault(p => p.kind == "boss" && p.id == q.id) is Atlas.Spot lawn) { Kind = "m_goal_item"; var altar = FindObjectOfType<TangleAltar>(); return new List<Atlas.Spot> { new Atlas.Spot { scene = lawn.scene, kind = "item", id = o.target, extra = "", pos = altar ? altar.transform.position : lawn.pos } }; }
                Kind = "m_goal_fight";
                var foes = o.goal == Goal.Kill ? new[] { o.target } : GameData.Enemies.Values.Where(e => e.drop == o.target).Select(e => e.id).ToArray();
                if (foes.Length == 0 && o.goal == Goal.Collect) { var sells = GameData.Npcs.Values.Where(n => n.shop != null && n.shop.Contains(o.target)).SelectMany(n => Person(n.id)).ToList(); if (sells.Count > 0) { Kind = "m_goal_talk"; return sells; } }
                var boss = all.Where(p => p.kind == "boss" && (p.id == q.id || s.Active(p.id) && p.extra.Split(',').Any(foes.Contains))).ToList(); if (boss.Count > 0) return boss;
                hint = "They are close by. Look around"; prey = foes; var lands = all.Where(p => p.kind == "area" && GameData.Wilds(int.Parse(p.id), p.scene).Any(grp => grp.Any(foes.Contains))).ToList(); if (Told.TryGetValue(q.id, out var land) && lands.Any(p => p.scene == land)) lands.RemoveAll(p => p.scene != land); return lands;
            }
            return new List<Atlas.Spot>();
        }
        /// The nearest wanted place, or the door or road that leads towards it.
        public static Vector3? Find(GameState s, string scene, Vector3 at, out string hint)
        {
            var want = Wanted(s, out string search); hint = ""; Sign = Kind; if (want.Count == 0) return null; string here = Atlas.Node(scene, at);
            foreach (bool locked in new[] { false, true })
            {
                var first = new Dictionary<string, Atlas.Spot> { { here, null } }; var todo = new Queue<string>(); todo.Enqueue(here);
                while (todo.Count > 0)
                {
                    string n = todo.Dequeue(); var hits = want.Where(w => Atlas.Node(w.scene, w.pos) == n).ToList();
                    if (hits.Count > 0) { var f = first[n]; if (f != null) { Sign = f.id == "Interiors" || scene == "Interiors" ? "m_goal_door" : "m_goal_road"; hint = f.id == "Interiors" ? f.label : "To " + Atlas.Name(hits[0].scene == "Interiors" ? f.id : hits[0].scene); return f.pos; } return Here(hits, at, search, ref hint); }
                    foreach (var w in Atlas.I.spots.Where(w => w.kind == "way" && Atlas.Node(w.scene, w.pos) == n && (locked || string.IsNullOrEmpty(w.needs) || s.Done(w.needs)) && Passage.Here(w, s)).OrderBy(w => Passage.Water(w)).ThenBy(w => (w.pos - at).sqrMagnitude))
                    { var to = Atlas.I.spots.FirstOrDefault(p => p.kind == "spawn" && p.scene == w.id && p.id == w.extra); string m = Atlas.Node(w.id, to?.pos ?? Vector3.zero); if (first.ContainsKey(m)) continue; first[m] = first[n] ?? w; todo.Enqueue(m); }
                }
            }
            return null;
        }
        /// On the Long Strand the sea can lie over what you want. Then a bell is the next step, not the place itself.
        static StrandBell Bell(List<Atlas.Spot> hits, Vector3 at)
        {
            var tide = StrandTide.I; if (!tide) return null; bool Under(Atlas.Spot w) => w.kind != "area" && (w.id == "strandkelp" && !(tide.kelp && tide.kelp.activeSelf) || StrandTide.In && (tide.Wading(w.pos) || w.id == "strandkelp" || !(NavMesh.SamplePosition(w.pos, out var h, 4, NavMesh.AllAreas) && RPG.Zone.Reachable(at, h.position))));
            var dry = hits.Where(w => !Under(w)).ToList(); if (dry.Count > 0) { if (dry.Count < hits.Count) { hits.Clear(); hits.AddRange(dry); } return null; }
            return FindObjectsOfType<StrandBell>().OrderBy(b => (b.transform.position - at).sqrMagnitude).FirstOrDefault(b => NavMesh.SamplePosition(b.transform.position, out var h, 4, NavMesh.AllAreas) && RPG.Zone.Reachable(at, h.position));
        }
        /// In the red city some things only show once the light has come: the first mirror on its way there.
        static StairMirror Asleep(string flag) { if (string.IsNullOrEmpty(flag)) return null; var w = FindObjectsOfType<StairWake>().FirstOrDefault(x => !Game.I.State.Flag(x.flag) && x.finds.Any(p => p && p.flag == flag)); var b = w ? FindObjectsOfType<StairBeam>().FirstOrDefault(x => x.flag == w.flag && x.Live) : null; return b ? b.first : null; }
        /// Work that takes honey: with no pots left the shelf comes first, and for burrs any open bramble that has beasts about will do.
        static Vector3? Sticky(Vector3 at, ref string hint)
        {
            var s = Game.I.State; var q = s.Tracked(); if (q == null || !Honey.Known || s.Ready(q)) return null; int g = System.Array.FindIndex(q.goals, o => o.target == "burr" || o.target == "swarm" || o.target == "crabtree"); if (g < 0 || s.Progress(q, g) >= q.goals[g].count) return null;
            bool Reach(Vector3 p) => NavMesh.SamplePosition(p, out var h, 4, NavMesh.AllAreas) && RPG.Zone.Reachable(at, h.position);
            if (s.Count(Honey.Pot) == 0) { var shelf = FindObjectsOfType<HoneyShelf>().OrderBy(b => (b.transform.position - at).sqrMagnitude).FirstOrDefault(b => Reach(b.transform.position)); if (shelf) { hint = "Take honey pots from the shelf"; return shelf.transform.position; } }
            if (q.goals[g].target == "swarm" && TangleSwarm.Near(at, 9) is TangleSwarm bees) { hint = "Throw honey towards the empty hive"; return bees.skep.position; }
            if (q.goals[g].target != "burr" || s.Count("burr") == 0) return null; var foes = Combat.Foes.Where(f => f && f.Alive && f.Baitable && !f.Hidden).ToList();
            var hole = Bramble.All.Where(b => b && !b.Own && b.Set && foes.Any(f => Combat.Flat(f.transform.position - b.transform.position).magnitude < 22)).OrderBy(b => (b.transform.position - at).sqrMagnitude).FirstOrDefault(b => Reach(b.transform.position)); if (!hole) return null; hint = "Wait for a beast, then throw honey in the bramble"; return hole.transform.position;
        }
        static Vector3? Here(List<Atlas.Spot> hits, Vector3 at, string search, ref string hint)
        {
            if (Sticky(at, ref hint) is Vector3 honey) return honey;
            if (Bell(hits, at) is StrandBell ring && ring) { hint = "Ring the tide bell"; return ring.transform.position; }
            var best = hits.OrderBy(w => (Near(w, at) - at).sqrMagnitude).First(); if (best.kind == "npc") { var n = FindObjectsOfType<Npc>().FirstOrDefault(x => x.id == best.id); return n ? n.transform.position : best.pos; }
            if (best.kind == "area" && Mathf.Abs(at.x - best.pos.x) < best.size.x / 2 && Mathf.Abs(at.z - best.pos.z) < best.size.z / 2) { Zone = best; if (Prey(at) is Vector3 f) return f; return Middle(best, at, search, ref hint); }
            if (best.kind == "item" && Asleep(best.extra) is StairMirror turn && turn) { hint = "Turn the mirrors to bring the light"; return turn.transform.position; }
            if (best.kind == "item") { var beast = FindObjectsOfType<Animal>().FirstOrDefault(x => x.flag.Length > 0 && x.flag == best.extra); if (beast) return beast.transform.position; }   // it wanders
            if (best.kind == "boss") { var lord = FindObjectsOfType<BossSpot>().FirstOrDefault(x => x.quest == best.id); return lord ? lord.transform.position : best.pos; }   // it paces up and down while it waits
            if (best.kind != "area") return best.pos; var p = Near(best, at); Zone = best; if (Combat.Flat(p - at).magnitude > 1) return p; if (Prey(at) is Vector3 g) return g; return Middle(best, at, search, ref hint);   // already among them
        }
        /// None of them can be seen: to the middle of where they live, so the way never simply stops.
        static Vector3? Middle(Atlas.Spot w, Vector3 at, string search, ref string hint) { var m = w.pos; if (Physics.Raycast(new Vector3(m.x, 200, m.z), Vector3.down, out var h, 400, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) m.y = h.point.y; if (Combat.Flat(m - at).magnitude > 8 && NavMesh.SamplePosition(m, out var n, 12, NavMesh.AllAreas) && RPG.Zone.Reachable(at, n.position)) return n.position; hint = search; return null; }
        static Vector3 Near(Atlas.Spot w, Vector3 at)
        {
            if (w.kind != "area") return w.pos; float ex = Mathf.Max(0, w.size.x / 2 - 9), ez = Mathf.Max(0, w.size.z / 2 - 9); var p = new Vector3(Mathf.Clamp(at.x, w.pos.x - ex, w.pos.x + ex), at.y, Mathf.Clamp(at.z, w.pos.z - ez, w.pos.z + ez));
            if (Combat.Flat(p - at).magnitude < 1) return at; for (float r = 0; r < 40; r += 4) for (int k = 0; k < (r == 0 ? 1 : 12); k++) { var q = p + Quaternion.Euler(0, k * 30, 0) * Vector3.forward * r; if (Physics.Raycast(new Vector3(q.x, 200, q.z), Vector3.down, out var h, 400, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) q.y = h.point.y; if (NavMesh.SamplePosition(q, out var n, 3, NavMesh.AllAreas) && RPG.Zone.Reachable(at, n.position)) return n.position; }
            return p;
        }

        // ---------------------------------------------------------------- the way there
        static GameState of; static Atlas.Spot Abroad(string scene) => Pin.HasValue && Pin.Value.scene != scene ? Atlas.I.spots.FirstOrDefault(o => o.kind == "boss" && o.scene == Pin.Value.scene && (o.pos - Pin.Value.at).sqrMagnitude < 1) : null;
        public static void Plan()
        {
            if (Game.I && of != Game.I.State) { of = Game.I.State; Errand = of.Active("m2") && of.Q("s1") == null && of.Party("lyra") == null ? ("lyra", "Not alone") : ((string, string)?)null; Pin = null; }   // a game that has just been opened again goes on where it was
            Way.Clear(); Target = null; Zone = null; Length = 0; Hint = ""; var p = PlayerController.I; if (!p || !Game.I.InWorld) return; var at = p.transform.position; string scene = SceneManager.GetActiveScene().name; var t = Find(Game.I.State, scene, at, out Hint); Quest = t; QuestSign = Sign; bool abroad = Abroad(scene) != null; if (Pin.HasValue && Pin.Value.scene == scene && Pin.Value.name.StartsWith("The shadow of ") && FindObjectsOfType<BossSpot>().OrderBy(b => (b.transform.position - Pin.Value.at).sqrMagnitude).FirstOrDefault() is BossSpot live) Pin = (scene, live.transform.position, Pin.Value.name); if (Pin.HasValue && !abroad && (Pin.Value.scene != scene || Combat.Flat(Pin.Value.at - at).magnitude < 2.5f)) { if (Pin.Value.scene == scene) UI.Toast("You have reached your marker", "t_map"); Pin = null; } if (Pin.HasValue && !abroad) { t = Pin.Value.at; Hint = ""; Sign = "m_goal_mine"; Zone = null; } if (!t.HasValue) return; var to = t.Value;
            if (Boat.Current) { Target = to; Boat.Current.Chart(to, Way); for (int i = 1; i < Way.Count; i++) Length += Combat.Flat(Way[i] - Way[i - 1]).magnitude; return; }
            bool ok = Walk(at, to); if (!ok) { var b = FindObjectOfType<Boat>(); if (b && Walk(at, b.Shore(at))) { to = b.transform.position; Hint = "Take the rowing boat"; Sign = "m_goal_boat"; } }
            Target = to; if (Way.Count < 2) { Way.Clear(); Way.Add(at); Way.Add(to); } for (int i = 1; i < Way.Count; i++) Length += Vector3.Distance(Way[i - 1], Way[i]);
        }
        static bool Walk(Vector3 a, Vector3 b) => NavMesh.SamplePosition(b, out var h, 4, NavMesh.AllAreas) && RPG.Zone.Route(a, h.position, Way);
        /// The point this many metres along the way from the player, and the heading there.
        public static Vector3 Along(float d, out Vector3 dir)
        {
            dir = Vector3.forward; if (Way.Count < 2) return Vector3.zero; var from = PlayerController.I.transform.position; for (int i = 1; i < Way.Count; i++) { var a = i == 1 ? from : Way[i - 1]; float l = Vector3.Distance(a, Way[i]); if (l > .05f) dir = Combat.Flat(Way[i] - a).normalized; if (d <= l || i == Way.Count - 1) return Vector3.Lerp(a, Way[i], l < .01f ? 1 : d / l); d -= l; }
            return Way[Way.Count - 1];
        }

        /// The guide button: shows the way for a few seconds, or puts it away again.
        public void Ask()
        {
            if (left > .4f) { left = .4f; return; } if (Game.I.Fighting) { UI.Toast("Not in the middle of a fight"); Sound.Play("cancel", .5f); return; } Plan(); next = .4f;
            if (Way.Count < 2 || Length <= 5) { UI.Toast(Way.Count > 1 ? "You are almost there" : Hint.Length > 0 ? Hint : "No quest to follow right now", "t_map"); Sound.Play("cancel", .5f); return; }
            left = Stay; age = 0; Sound.Play("page", .6f);
        }
        void Update()
        {
            var p = PlayerController.I; bool live = p && Game.I.InWorld && !Game.I.InCutscene; if (live && (next -= Time.unscaledDeltaTime) <= 0) { next = .4f; Plan(); } if (!live) { Target = null; Way.Clear(); }
            if (left > 0 && live && !Game.I.Busy) { left -= Time.unscaledDeltaTime; age += Time.unscaledDeltaTime; } if (!live || Game.I.Fighting || Length <= 3) left = 0; bool show = left > 0 && !Game.I.Busy && Way.Count > 1; if (!set) { if (!show) return; Make(); } if (set.gameObject.activeSelf != show) set.gameObject.SetActive(show); if (!show) return;
            for (int i = 0; i < marks.Length; i++)
            {
                float d = (Boat.Current ? 3.4f : 1.5f) + i * 1.35f; var at = Along(d, out var dir); if (dir.sqrMagnitude < .1f) dir = Vector3.forward; float y = Boat.Current ? p.transform.position.y : at.y; if (!Boat.Current && NavMesh.SamplePosition(at, out var h, 1.5f, NavMesh.AllAreas)) y = h.position.y;
                marks[i].transform.SetPositionAndRotation(new Vector3(at.x, y + .16f, at.z), Quaternion.LookRotation(Vector3.down, dir)); float glow = .5f + .5f * Mathf.Sin(Time.unscaledTime * 5 - i * 1.1f); marks[i].color = new Color(1, .95f, .8f, d < Length ? (.55f + .45f * glow) * Mathf.Clamp01((age - i * .09f) * 5) * Mathf.Clamp01(left) : 0);   // they run out ahead one after another
            }
        }
        void Make() { set = new GameObject("Guide arrows").transform; for (int i = 0; i < marks.Length; i++) { var g = new GameObject("Arrow"); g.transform.SetParent(set); marks[i] = g.AddComponent<SpriteRenderer>(); marks[i].sprite = MapView.Chevron; g.transform.localScale = new Vector3(1.05f, 1.6f, 1);   // stretched, as the camera sees the ground at a low angle
            } }
    }
}
