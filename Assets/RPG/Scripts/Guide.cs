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
        public const float Stay = 7; public static bool Showing => I && I.left > 0; float next, left, age; readonly SpriteRenderer[] marks = new SpriteRenderer[9]; Transform set;
        void Awake() { I = this; GameState.Changed += Soon; } void OnDestroy() => GameState.Changed -= Soon; void Soon() => next = 0;

        // ---------------------------------------------------------------- where
        /// Everything that would move the followed quest on.
        public static List<Atlas.Spot> Wanted(GameState s, out string hint)
        {
            hint = ""; Kind = "m_goal"; var q = s.Tracked(); var all = Atlas.I.spots; List<Atlas.Spot> Person(string id) => all.Where(o => o.kind == "npc" && o.id == id).ToList();
            if (q == null) { var n = GameData.Quests.FirstOrDefault(x => x.main && s.Available(x)); return n != null ? Person(n.giver) : new List<Atlas.Spot>(); }
            Kind = "m_goal_talk"; if (s.Ready(q)) return Person(q.turnIn);
            for (int g = 0; g < q.goals.Length; g++)
            {
                var o = q.goals[g]; if (s.Progress(q, g) >= o.count) continue; if (o.goal == Goal.Talk) return Person(o.target);
                if (o.goal == Goal.Collect) { var found = all.Where(p => p.kind == "item" && p.id == o.target && !s.Flag(p.extra)).ToList(); if (found.Count > 0) { Kind = "m_goal_item"; return found; } }
                Kind = "m_goal_fight";
                var foes = o.goal == Goal.Kill ? new[] { o.target } : GameData.Enemies.Values.Where(e => e.drop == o.target).Select(e => e.id).ToArray();
                var boss = all.Where(p => p.kind == "boss" && (p.id == q.id || s.Active(p.id) && p.extra.Split(',').Any(foes.Contains))).ToList(); if (boss.Count > 0) return boss;
                hint = "Search this area"; return all.Where(p => p.kind == "area" && GameData.Encounters[int.Parse(p.id)].Any(grp => grp.Any(foes.Contains))).ToList();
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
                    foreach (var w in Atlas.I.spots.Where(w => w.kind == "way" && Atlas.Node(w.scene, w.pos) == n && (locked || string.IsNullOrEmpty(w.needs) || s.Done(w.needs))).OrderBy(w => (w.pos - at).sqrMagnitude))
                    { var to = Atlas.I.spots.FirstOrDefault(p => p.kind == "spawn" && p.scene == w.id && p.id == w.extra); string m = Atlas.Node(w.id, to?.pos ?? Vector3.zero); if (first.ContainsKey(m)) continue; first[m] = first[n] ?? w; todo.Enqueue(m); }
                }
            }
            return null;
        }
        static Vector3? Here(List<Atlas.Spot> hits, Vector3 at, string search, ref string hint)
        {
            var best = hits.OrderBy(w => (Near(w, at) - at).sqrMagnitude).First(); if (best.kind == "npc") { var n = FindObjectsOfType<Npc>().FirstOrDefault(x => x.id == best.id); return n ? n.transform.position : best.pos; }
            if (best.kind == "area" && Mathf.Abs(at.x - best.pos.x) < best.size.x / 2 && Mathf.Abs(at.z - best.pos.z) < best.size.z / 2) { Zone = best; hint = search; return null; }
            if (best.kind == "item") { var beast = FindObjectsOfType<Animal>().FirstOrDefault(x => x.flag.Length > 0 && x.flag == best.extra); if (beast) return beast.transform.position; }   // it wanders
            if (best.kind != "area") return best.pos; var p = Near(best, at); Zone = best; if (Combat.Flat(p - at).magnitude > 1) return p; hint = search; return null;   // already among them
        }
        static Vector3 Near(Atlas.Spot w, Vector3 at)
        {
            if (w.kind != "area") return w.pos; float ex = Mathf.Max(0, w.size.x / 2 - 9), ez = Mathf.Max(0, w.size.z / 2 - 9); var p = new Vector3(Mathf.Clamp(at.x, w.pos.x - ex, w.pos.x + ex), at.y, Mathf.Clamp(at.z, w.pos.z - ez, w.pos.z + ez));
            if (Combat.Flat(p - at).magnitude < 1) return at; for (float r = 0; r < 40; r += 4) for (int k = 0; k < (r == 0 ? 1 : 12); k++) { var q = p + Quaternion.Euler(0, k * 30, 0) * Vector3.forward * r; if (Physics.Raycast(new Vector3(q.x, 200, q.z), Vector3.down, out var h, 400, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) q.y = h.point.y; if (NavMesh.SamplePosition(q, out var n, 3, NavMesh.AllAreas) && RPG.Zone.Reachable(at, n.position)) return n.position; }
            return p;
        }

        // ---------------------------------------------------------------- the way there
        static NavMeshPath path;
        public static void Plan()
        {
            Way.Clear(); Target = null; Zone = null; Length = 0; Hint = ""; var p = PlayerController.I; if (!p || !Game.I.InWorld) return; var at = p.transform.position; var t = Find(Game.I.State, SceneManager.GetActiveScene().name, at, out Hint); if (!t.HasValue) return; var to = t.Value;
            if (Boat.Current) { Target = to; Way.Add(at); Way.Add(to); Length = Combat.Flat(to - at).magnitude; return; }
            if (path == null) path = new NavMeshPath(); bool ok = Walk(at, to); if (!ok) { var b = FindObjectOfType<Boat>(); if (b && Walk(at, b.Shore(at))) { to = b.transform.position; Hint = "Take the rowing boat"; Sign = "m_goal_boat"; } }
            Target = to; if (path.corners.Length > 1) Way.AddRange(path.corners); else { Way.Add(at); Way.Add(to); } for (int i = 1; i < Way.Count; i++) Length += Vector3.Distance(Way[i - 1], Way[i]);
        }
        static bool Walk(Vector3 a, Vector3 b) => NavMesh.SamplePosition(b, out var h, 4, NavMesh.AllAreas) && NavMesh.CalculatePath(a, h.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete;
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
