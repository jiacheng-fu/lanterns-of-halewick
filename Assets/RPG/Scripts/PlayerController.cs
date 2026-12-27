using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Reads the controls and moves the party leader. Movement can never leave the walkable area.
    [RequireComponent(typeof(NavMeshAgent))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController I; public static readonly List<IInteractable> Interactables = new List<IInteractable>();
        public float walk = 4.2f, run = 7f; public CharacterSprite sprite; public AudioSource steps; public AudioClip[] stepClips;
        public NavMeshAgent Agent { get; private set; } public Hero Hero { get; private set; } public float DistanceWalked { get; private set; } public IInteractable Focus { get; private set; } public bool Still => still > .4f;
        public Vector2 TestInput;   // lets automated tests drive the player
        float stepAt, still, buffer, botDodge; Vector3 vel; readonly List<GameObject> followers = new List<GameObject>(); string shown;

        void Awake()
        {
            I = this; Agent = GetComponent<NavMeshAgent>(); Agent.updateRotation = false; Agent.acceleration = 100; Agent.autoBraking = false; Agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance; Hero = gameObject.AddComponent<Hero>(); Hero.sprite = sprite;
        }
        void OnEnable() => GameState.Changed += Party; void OnDisable() => GameState.Changed -= Party; void Start() => Party();
        public void Warp(Vector3 p) { if (Zone.Snap(p, 12, out var h)) Agent.Warp(h); vel = Vector3.zero; if (CameraRig.I) CameraRig.I.Snap(); foreach (var f in followers) if (f) Place(f.GetComponent<NavMeshAgent>()); }
        /// A companion's place beside the leader: always one they can walk straight over from, never a closed-off corner behind a wall.
        void Place(NavMeshAgent a) => a.Warp(Beside(Random.insideUnitCircle.normalized));
        public Vector3 Beside(Vector2 way)
        { var me = transform.position; for (int i = 0; i < 8; i++) { var o = Quaternion.Euler(0, i * 45, 0) * new Vector3(way.x, 0, way.y) * 1.3f; if (NavMesh.SamplePosition(me + o, out var h, 1, NavMesh.AllAreas) && Combat.Clear(me, h.position)) return h.position; } return me; }

        /// Rebuilds the leader and followers when the party changes.
        public void Party()
        {
            if (!Game.I) return; var s = Game.I.State; if (s.Party(s.leader) == null) s.leader = s.party[0].id; string now = s.leader + ":" + string.Join(",", s.party.Select(m => m.id)); if (now == shown && Hero.M != null) return; shown = now;
            Hero.Setup(s.leader, true, 0); foreach (var f in followers) if (f) Destroy(f); followers.Clear(); int k = 1;
            foreach (var m in s.party.Where(m => m.id != s.leader))
            {
                var g = new GameObject("Follower " + m.id); g.transform.SetParent(transform.parent); g.transform.position = transform.position; var a = g.AddComponent<NavMeshAgent>(); a.radius = .3f; a.height = 1.7f; var v = new GameObject("Sprite", typeof(SpriteRenderer)); v.transform.SetParent(g.transform, false); var c = v.AddComponent<CharacterSprite>(); c.material = sprite.material; c.sheet = m.Def.sprite; var h = g.AddComponent<Hero>(); h.sprite = c; h.Setup(m.id, false, k++); Place(a); followers.Add(g);
            }
        }
        public void Lead(string id)
        {
            var s = Game.I.State; var m = s.Party(id); if (m == null || m.hp <= 0 || s.leader == id) return; var other = followers.FirstOrDefault(f => f && f.GetComponent<Hero>().id == id); if (!other) return; var a = other.GetComponent<NavMeshAgent>(); var here = transform.position; var there = other.transform.position; string old = s.leader;
            s.leader = id; shown = s.leader + ":" + string.Join(",", s.party.Select(x => x.id)); if (Vector3.Distance(here, there) < 9 && a.isOnNavMesh) { Agent.Warp(there); a.Warp(here); } Hero.Setup(id, true, 0); var h = other.GetComponent<Hero>(); h.Setup(old, false, 1 + followers.IndexOf(other)); other.name = "Follower " + old; Sound.Play("confirm", .5f); Combat.Burst(transform.position + Vector3.up, UI.Gold, 12, 2.5f, .14f);
        }
        /// How fast the hero can run just now.
        public float Quick => run * (Game.I.State.Has("haste") ? 1.14f : 1);
        public static string QuickHeal(GameState s) => new[] { "potion", "stew", "hipotion" }.FirstOrDefault(i => s.Count(i) > 0);
        void Drink() { var s = Game.I.State; var id = QuickHeal(s); if (id == null) { CombatHud.Say(transform.position, "No healing items", UI.Dim); return; } if (Hero.M.hp >= Hero.M.MaxHp) return; int n = GameData.Items[id].hp; if (s.Use(id, Hero.M)) { CombatHud.Number(transform.position + Vector3.up * 1.2f, n, new Color(.5f, 1, .55f), 1, "+"); Combat.Burst(transform.position + Vector3.up * .6f, new Color(.5f, 1, .55f), 16, 2.2f, .16f); Sound.Play("potion", .8f); } }

        void Update()
        {
            Focus = null; if (Game.I == null || Game.I.Busy || Game.I.InCutscene || Hero.M == null) { vel = Vector3.zero; sprite.Velocity = Vector3.zero; return; }
            if (!Hero.Alive) { var next = Game.I.State.party.FirstOrDefault(m => m.hp > 0); if (next != null) Lead(next.id); sprite.Velocity = Vector3.zero; if (!Hero.Alive) return; }
            var cam = Camera.main.transform; var f = cam.forward; f.y = 0; f.Normalize(); var r = cam.right; r.y = 0; r.Normalize();
            var inp = TestInput + new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")); inp = Vector2.ClampMagnitude(inp, 1); var dir = r * inp.x + f * inp.y; if (Combat.Bot) dir = BotMove(dir);
            bool lb = Input.GetKey(KeyCode.JoystickButton4); bool Btn(int i) => Input.GetKeyDown(KeyCode.JoystickButton0 + i); bool use = Input.GetKeyDown(KeyCode.E) || !lb && (Btn(0) || Btn(3));   // holding LB turns the four buttons into skills
            bool fast = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) != (Settings.Run.Value == 1) || Input.GetKey(KeyCode.JoystickButton5); float speed = (fast ? run : walk) * (Hero.Busy ? .3f : 1) * (Game.I.State.Has("haste") ? 1.14f : 1);
            if (Boat.Current)
            {
                Boat.Current.Steer(dir, fast); vel = Vector3.zero; float close = 4.6f; foreach (var c in Interactables) { if (!(c is Boat || c is Pickup || c is Readable) || !c.Usable) continue; float d = Vector3.Distance(c.Position, transform.position); if (d < close) { close = d; Focus = c; } }
                if (Focus != null && use) Focus.Interact(); return;
            }
            if (!Hero.Dodging)
            {
                var want = dir * speed; vel = Vector3.MoveTowards(vel, want, 48 * Time.deltaTime); var before = transform.position; Step(vel * Time.deltaTime);
                var moved = transform.position - before; moved.y = 0; DistanceWalked += moved.magnitude; still = moved.magnitude > .001f ? 0 : still + Time.deltaTime; if (dir.sqrMagnitude > .01f && !Hero.Busy) Hero.Look(dir);
                sprite.Velocity = dir.sqrMagnitude > .01f && !Hero.Busy ? want.normalized * Mathf.Max(moved.magnitude / Mathf.Max(Time.deltaTime, 1e-4f), .2f) : Vector3.zero;
                stepAt += moved.magnitude; if (stepAt > 1.5f && steps != null && stepClips.Length > 0) { stepAt = 0; steps.pitch = Random.Range(.92f, 1.08f); steps.PlayOneShot(stepClips[Random.Range(0, stepClips.Length)], .5f * Settings.Volume(Settings.Sfx)); }
            }
            float best = 2.6f; foreach (var c in Interactables) { if (!c.Usable) continue; float d = Vector3.Distance(c.Position, transform.position); if (d > 2.6f) continue; if (c is Boat) d -= 1.6f; /* the boat comes before the fishing beside it */ if (d < best) { best = d; Focus = c; } }
            if (Focus != null && !Combat.Bot && use) { Focus.Interact(); return; }

            // fighting
            if (Input.GetKeyDown(KeyCode.Space) || !lb && Btn(1)) Hero.Dodge(dir); bool click = Input.GetMouseButton(0); if (click || Input.GetKey(KeyCode.J) || !lb && Input.GetKey(KeyCode.JoystickButton2)) buffer = .15f; if ((buffer -= Time.deltaTime) > 0) Hero.Attack(click ? Pointer() : dir);
            var sk = Hero.M.Def.skills; for (int i = 0; i < 4; i++) if (Input.GetKeyDown(SkillKeys[i]) || lb && Btn(SkillPad[i])) { var s = GameData.Skills[sk[i]]; if (s.level > Hero.M.level) { CombatHud.Say(transform.position, $"Learned at level {s.level}", UI.Dim); Sound.Play("cancel", .5f); } else Hero.Cast(s, dir.sqrMagnitude > .01f ? dir : UI.Pad ? Hero.Facing : Pointer()); }
            if ((Input.GetKeyDown(KeyCode.V) || lb && Btn(9))) { var a = Hero.M.Art; if (a != null) Hero.Cast(a, dir.sqrMagnitude > .01f ? dir : UI.Pad ? Hero.Facing : Pointer()); else { CombatHud.Say(transform.position, "No path ability yet", UI.Dim); Sound.Play("cancel", .5f); } }
            for (int i = 0; i < Game.I.State.party.Count; i++) if (Input.GetKeyDown(KeyCode.Alpha1 + i)) { Lead(Game.I.State.party[i].id); break; } if (Input.GetKeyDown(KeyCode.H) || lb && Btn(5)) Drink();
            if (!lb && Btn(9)) { var p = Game.I.State.party; int at = p.FindIndex(m => m.id == Game.I.State.leader); for (int i = 1; i < p.Count; i++) if (p[(at + i) % p.Count].hp > 0) { Lead(p[(at + i) % p.Count].id); break; } }
        }
        static readonly KeyCode[] SkillKeys = { KeyCode.Q, KeyCode.R, KeyCode.F, KeyCode.C }; static readonly int[] SkillPad = { 2, 3, 1, 0 };   // X, Y, B, A
        Vector3 Pointer() { var ray = Camera.main.ScreenPointToRay(Input.mousePosition); var p = new Plane(Vector3.up, transform.position + Vector3.up * .5f); return p.Raycast(ray, out float e) ? Combat.Flat(ray.GetPoint(e) - transform.position) : Hero.Facing; }

        /// Moves, and when a slope, corner or kerb blocks the way, slides round it instead of stopping dead.
        void Step(Vector3 d)
        {
            if (d.sqrMagnitude < 1e-7f || !Agent.isOnNavMesh) return; var from = transform.position; Agent.Move(d); float got = Vector3.Dot(Combat.Flat(transform.position - from), d.normalized), want = d.magnitude; if (got > want * .45f) return;
            foreach (float a in new[] { 28f, -28f, 52f, -52f, 72f, -72f }) { var t = Quaternion.Euler(0, a, 0) * d; if (NavMesh.Raycast(transform.position, transform.position + t.normalized * .35f, out _, NavMesh.AllAreas)) continue; Agent.Move(t * (1 - got / want) * Mathf.Cos(a * Mathf.Deg2Rad)); return; }
        }

        /// Simple automatic player used to test fights: closes in, attacks, uses skills and dodges most warnings.
        readonly System.Collections.Generic.List<Vector3> botWay = new System.Collections.Generic.List<Vector3>();
        Vector3 BotMove(Vector3 dir)
        {
            var foe = Combat.Nearest(transform.position, 30); botDodge -= Time.deltaTime; if (Hero.M.hp < Hero.M.MaxHp * .4f && botDodge < -.5f) { botDodge = .3f; Drink(); } var m = GroundMark.All.FirstOrDefault(g => g.Left < .28f && g.Covers(transform.position)); if (m && botDodge <= 0) { botDodge = .35f; if (Random.value < .7f) { var away = Combat.Flat(transform.position - m.At); Hero.Dodge(m.Reach > 4 ? Quaternion.Euler(0, 90, 0) * away : away); return Vector3.zero; } }
            var early = GroundMark.All.FirstOrDefault(g => g.Covers(transform.position)); if (early) return Combat.Flat(transform.position - early.At + Vector3.right * .1f).normalized; if (!foe) return dir; var d = Combat.Flat(foe.transform.position - transform.position); float reach = Hero.Melee ? foe.Radius + 1.5f : 8; if (d.magnitude < reach + .6f) { if (Hero.M.Art is SkillDef art && Random.value < .03f && Hero.CanCast(art)) Hero.Cast(art, d); if (Random.value < .02f) foreach (var s in Hero.M.Skills.Reverse()) if (Hero.CanCast(s) && (!s.heal || Combat.Heroes.Any(h => h.Alive && h.M.hp < h.M.MaxHp * .5f))) { Hero.Cast(s, d); break; } Hero.Attack(d); } if (d.magnitude > reach && !Combat.Clear(transform.position, foe.transform.position) && Zone.Route(transform.position, foe.transform.position, botWay)) foreach (var w in botWay) if (Combat.Flat(w - transform.position).magnitude > .7f) return Combat.Flat(w - transform.position).normalized; return d.magnitude > reach ? d.normalized : Vector3.zero;
        }
    }
}
