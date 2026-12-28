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
        float stepAt, still, botDodge; Vector3 vel; readonly List<GameObject> followers = new List<GameObject>(); string shown;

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
            Hero.Setup(s.leader, true, 0); foreach (var f in followers) if (f) Destroy(f); followers.Clear(); Veil.Mates.Clear(); int k = 1;
            foreach (var m in s.party.Where(m => m.id != s.leader))
            {
                var g = new GameObject("Follower " + m.id); g.transform.SetParent(transform.parent); g.transform.position = transform.position; var a = g.AddComponent<NavMeshAgent>(); a.radius = .3f; a.height = 1.7f; var v = new GameObject("Sprite", typeof(SpriteRenderer)); v.transform.SetParent(g.transform, false); var c = v.AddComponent<CharacterSprite>(); c.material = sprite.material; c.sheet = m.Def.sprite; var h = g.AddComponent<Hero>(); h.sprite = c; h.Setup(m.id, false, k++); Place(a); followers.Add(g); Veil.Mates.Add(g.transform);
            }
        }
        public void Lead(string id)
        {
            var s = Game.I.State; var m = s.Party(id); if (m == null || m.hp <= 0 || s.leader == id) return; var other = followers.FirstOrDefault(f => f && f.GetComponent<Hero>().id == id); if (!other) return; var a = other.GetComponent<NavMeshAgent>(); var here = transform.position; var there = other.transform.position; string old = s.leader;
            s.leader = id; shown = s.leader + ":" + string.Join(",", s.party.Select(x => x.id)); if (Vector3.Distance(here, there) < 9 && a.isOnNavMesh) { Agent.Warp(there); a.Warp(here); } Hero.Setup(id, true, 0); var h = other.GetComponent<Hero>(); h.Setup(old, false, 1 + followers.IndexOf(other)); other.name = "Follower " + old; Sound.Play("confirm", .5f); Combat.Burst(transform.position + Vector3.up, UI.Gold, 12, 2.5f, .14f);
        }
        /// How fast the hero can run just now.
        public float Quick => run * (Game.I.State.Has("haste") ? 1.14f : 1);
        public static readonly string[] Quick_ = { "potion", "bread", "stew", "hipotion", "elixir" };
        public static string QuickHeal(GameState s) => Quick_.FirstOrDefault(i => s.Count(i) > 0);
        void Drink() { var s = Game.I.State; var id = QuickHeal(s); if (id == null) { CombatHud.Say(transform.position, "No healing items", UI.Dim); return; } if (Hero.M.hp >= Hero.M.MaxHp) { if (!Combat.Bot) { CombatHud.Say(transform.position, "Already at full health", UI.Dim); Sound.Play("cancel", .5f); } return; } int n = GameData.Items[id].hp; if (s.Use(id, Hero.M)) { CombatHud.Number(transform.position + Vector3.up * 1.2f, n, new Color(.5f, 1, .55f), 1, "+"); Combat.Burst(transform.position + Vector3.up * .6f, new Color(.5f, 1, .55f), 16, 2.2f, .16f); Sound.Play("potion", .8f); } }

        void Update()
        {
            Focus = null; if (Game.I == null || Game.I.Busy || Game.I.InCutscene || Hero.M == null) { vel = Vector3.zero; sprite.Velocity = Vector3.zero; return; }
            if (!Hero.Alive) { var next = Game.I.State.party.FirstOrDefault(m => m.hp > 0); if (next != null) Lead(next.id); sprite.Velocity = Vector3.zero; if (!Hero.Alive) return; }
            var cam = Camera.main.transform; var f = cam.forward; f.y = 0; f.Normalize(); var r = cam.right; r.y = 0; r.Normalize();
            var inp = TestInput + new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")); inp = Vector2.ClampMagnitude(inp, 1); var dir = r * inp.x + f * inp.y; if (Combat.Bot) dir = BotMove(dir);
            bool lb = Pads.Held(KeyCode.JoystickButton4); bool Btn(int i) => Pads.Down(KeyCode.JoystickButton0 + i); bool use = Keys.Down(Act.Use) || !lb && (Btn(0) || Btn(3) && Near.All.Count < 2);   // holding LB turns the four buttons into skills
            int go = Keys.Down(Act.Next) || !lb && Btn(3) || Pads.CrossDown(8) ? 1 : Pads.CrossDown(4) ? -1 : Input.mouseScrollDelta.y != 0 ? -(int)Mathf.Sign(Input.mouseScrollDelta.y) : Near.TestStep; Near.TestStep = 0;   // going through things that are close together
            bool fast = (Keys.Held(Act.Run) || Keys.Key(Act.Run) == KeyCode.LeftShift && Input.GetKey(KeyCode.RightShift)) != (Settings.Run.Value == 1) || Pads.Held(KeyCode.JoystickButton5); float speed = (fast ? run : walk) * (Hero.Busy ? Hero.Pace : 1) * (Game.I.State.Has("haste") ? 1.14f : 1);
            if (Boat.Current)
            {
                Boat.Current.Steer(dir, fast); vel = Vector3.zero; Focus = Look(4.6f, go, c => c is Boat || c is Pickup || c is Readable || c is Passage);
                if (Focus != null && use) Focus.Interact(); return;
            }
            if (!Hero.Dodging)
            {
                var want = dir * speed; vel = Vector3.MoveTowards(vel, want, 48 * Time.deltaTime); var before = transform.position; Step(vel * Time.deltaTime);
                var moved = transform.position - before; moved.y = 0; DistanceWalked += moved.magnitude; still = moved.magnitude > .001f ? 0 : still + Time.deltaTime; if (dir.sqrMagnitude > .01f && !Hero.Busy) Hero.Look(dir);
                sprite.Velocity = dir.sqrMagnitude > .01f && !Hero.Busy ? want.normalized * Mathf.Max(moved.magnitude / Mathf.Max(Time.deltaTime, 1e-4f), .2f) : Vector3.zero;
                stepAt += moved.magnitude; if (stepAt > 1.5f && steps != null && stepClips.Length > 0) { stepAt = 0; Footfall.Step(steps, stepClips, transform.position); }
            }
            Focus = Look(2.6f, go);
            if (Focus != null && !Combat.Bot && use) { Focus.Interact(); return; }

            // fighting
            Late(); if (Keys.Down(Act.Dodge) || !lb && Btn(1)) Soon(() => Hero.CanDodge, () => { if (GroundMark.All.Any(g => g.Covers(transform.position, .3f))) Game.I.State.Count("dodged", 1); Hero.Dodge(dir); }); bool click = Input.GetMouseButton(0); Hero.Press(click || Keys.Held(Act.Attack) || !lb && Pads.Held(KeyCode.JoystickButton2), click ? Pointer() : dir, click ? Under() : null); Coach(); Mark();
            var sk = Hero.M.Def.skills; for (int i = 0; i < 4; i++) if (Keys.Down(Act.Skill1 + i) || lb && Btn(SkillPad[i])) { var s = GameData.Skills[sk[i]]; if (s.level > Hero.M.level) { CombatHud.Say(transform.position, $"Learned at level {s.level}", UI.Dim); Sound.Play("cancel", .5f); } else Soon(() => !Hero.Busy && !Hero.Dodging, () => Hero.Cast(s, dir.sqrMagnitude > .01f ? dir : UI.Pad ? Hero.Facing : Pointer(), UI.Pad ? null : Under())); }
            if ((Keys.Down(Act.Art) || lb && Btn(9))) { var a = Hero.M.Art; if (a != null) Soon(() => !Hero.Busy && !Hero.Dodging, () => Hero.Cast(a, dir.sqrMagnitude > .01f ? dir : UI.Pad ? Hero.Facing : Pointer())); else { CombatHud.Say(transform.position, "No path ability yet", UI.Dim); Sound.Play("cancel", .5f); } }
            for (int i = 0; i < Game.I.State.party.Count; i++) if (Input.GetKeyDown(KeyCode.Alpha1 + i)) { Lead(Game.I.State.party[i].id); break; } if (Keys.Down(Act.Bait) || lb && (Pads.CrossDown(1) || Btn(6)) && Honey.Known) Soon(() => !Hero.Busy && !Hero.Dodging, () => Honey.Throw(Hero, Throwing)); else if (Keys.Down(Act.Heal) || lb && Btn(5) || Pads.CrossDown(1)) Drink();
            if (!lb && Btn(9) || Pads.CrossDown(2)) { var p = Game.I.State.party; int at = p.FindIndex(m => m.id == Game.I.State.leader); for (int i = 1; i < p.Count; i++) if (p[(at + i) % p.Count].hp > 0) { Lead(p[(at + i) % p.Count].id); break; } }
        }
        IInteractable Look(float range, int next, System.Predicate<IInteractable> want = null) { var f = Near.Pick(Interactables, transform.position, Hero.Facing, range, want); if (next == 0 || Near.All.Count < 2) return f; Near.Step(next, transform.position); return Near.Pick(Interactables, transform.position, Hero.Facing, range, want); }
        /// A press that comes a moment too early is kept until the hero is free, so it is never lost.
        System.Func<bool> free; System.Action then; float keep;
        public void Soon(System.Func<bool> can, System.Action act) { if (can()) { then = null; act(); return; } free = can; then = act; keep = .35f; }
        void Late() { if (then == null) return; if ((keep -= Time.deltaTime) < 0 || !Hero.Alive) { then = null; return; } if (!free()) return; var a = then; then = null; a(); }
        static readonly int[] SkillPad = { 2, 3, 1, 0 };   // X, Y, B, A
        public Vector3 Throwing => UI.Pad ? Hero.Facing.normalized * 7 : Pointer();   // where a pot of honey would go
        Vector3 Pointer() { var ray = Camera.main.ViewportPointToRay(new Vector3(Input.mousePosition.x / Screen.width, Input.mousePosition.y / Screen.height)); var p = new Plane(Vector3.up, transform.position + Vector3.up * .5f); return p.Raycast(ray, out float e) ? Combat.Flat(ray.GetPoint(e) - transform.position) : Hero.Facing; }

        /// The foe right under the cursor, for anyone who would rather choose than leave it to the hero.
        FieldEnemy Under() { if (UI.Pad || !Camera.main) return null; var at = transform.position + Pointer(); return Combat.Foes.Where(f => f && f.Alive && !f.Hidden && Combat.Flat(f.transform.position - at).magnitude < f.Radius + .8f).OrderBy(f => Combat.Flat(f.transform.position - at).sqrMagnitude).FirstOrDefault(); }
        GroundMark told; float coach; Renderer aim;
        /// The first few times a blow is about to land, the key to get out of it is right there.
        void Coach()
        {
            coach -= Time.deltaTime; if (coach > 0 || Combat.Bot || Game.I.State.Tally("dodged") > 5) return; var m = GroundMark.All.FirstOrDefault(g => g != told && g.Left < .75f && g.Left > .15f && g.Covers(transform.position)); if (!m) return; told = m; coach = .8f; CombatHud.Cue(UI.K(Keys.Name(Act.Dodge), "B"), "Dodge!", .8f);
        }
        /// A faint ring under the foe a bow or a staff will go for.
        void Mark()
        {
            var f = Hero.Melee || !Hero.Alive ? null : Under(); if (!f && !Hero.Melee && Hero.Alive && Combat.I.Active) f = Hero.Auto(Hero.Span); if (!f) { if (aim) aim.enabled = false; return; } if (!aim) { aim = GroundMark.Disc(null, new Color(1, .85f, .45f, .4f)); aim.gameObject.name = "Aim"; aim.transform.SetParent(transform.parent); aim.transform.rotation = Quaternion.Euler(90, 0, 0); } aim.enabled = true; aim.transform.position = f.transform.position + Vector3.up * .08f; aim.transform.localScale = Vector3.one * (f.Radius * 2.3f + .5f);
        }

        /// Moves, and when a slope, corner or kerb blocks the way, slides round it instead of stopping dead.
        void Step(Vector3 d)
        {
            if (d.sqrMagnitude < 1e-7f || !Agent.isOnNavMesh) return; var from = transform.position; Agent.Move(d); float got = Vector3.Dot(Combat.Flat(transform.position - from), d.normalized), want = d.magnitude; if (got > want * .45f) return;
            foreach (float a in new[] { 28f, -28f, 52f, -52f, 72f, -72f }) { var t = Quaternion.Euler(0, a, 0) * d; if (NavMesh.Raycast(transform.position, transform.position + t.normalized * .35f, out _, NavMesh.AllAreas)) continue; Agent.Move(t * (1 - got / want) * Mathf.Cos(a * Mathf.Deg2Rad)); return; }
        }

        /// The way the player is going just now, and how fast.
        public Vector3 Drift => vel;
        /// Simple automatic player used to test fights: closes in, attacks, uses skills and dodges most warnings.
        readonly System.Collections.Generic.List<Vector3> botWay = new System.Collections.Generic.List<Vector3>();
        Vector3 BotMove(Vector3 dir)
        {
            if (FieldEnemy.Cue(Hero, out var cue)) return cue;   // FieldPhases.cs
            if (HollinLamp.Bot(transform.position, out var lamp) && GroundMark.All.Count == 0) return lamp; var foe = Combat.Nearest(transform.position, 30); botDodge -= Time.deltaTime; if (Hero.M.hp < Hero.M.MaxHp * .4f && botDodge < -.5f) { botDodge = .3f; Drink(); } var m = GroundMark.All.FirstOrDefault(g => g.Left < .28f && g.Covers(transform.position)); if (m && botDodge <= 0) { botDodge = .35f; if (Random.value < Combat.BotSkill) { var away = Combat.Flat(transform.position - m.At); Hero.Dodge(m.Reach > 4 ? Quaternion.Euler(0, 90, 0) * away : away); return Vector3.zero; } }
            var early = GroundMark.All.FirstOrDefault(g => g.Covers(transform.position) && Mathf.Abs(g.GetHashCode() * 37 % 100) < Combat.BotSkill * 143); if (early) return Combat.Flat(transform.position - early.At + Vector3.right * .1f).normalized; if (Honey.Bot(Hero) is Vector3 lure) return lure; if (!foe) return dir; var d = Combat.Flat(foe.transform.position - transform.position); float reach = Hero.Stand(foe); if (d.magnitude < reach + .6f) { if (Hero.M.Art is SkillDef art && Random.value < .03f && Hero.CanCast(art)) Hero.Cast(art, d); if (Random.value < .02f) foreach (var s in Hero.M.Skills.Reverse()) if (Hero.CanCast(s) && (!s.heal || Combat.Heroes.Any(h => h.Alive && h.M.hp < h.M.MaxHp * .5f))) { Hero.Cast(s, d); break; } Hero.Attack(d); } if (d.magnitude > reach && !Combat.Clear(transform.position, foe.transform.position) && Zone.Route(transform.position, foe.transform.position, botWay)) foreach (var w in botWay) if (Combat.Flat(w - transform.position).magnitude > .7f) return Combat.Flat(w - transform.position).normalized; return d.magnitude > reach ? d.normalized : Vector3.zero;
        }
    }
}
