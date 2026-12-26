using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// A party member in the world: attacks, skills, dodging and damage. Followers think for themselves.
    [RequireComponent(typeof(NavMeshAgent))]
    public class Hero : MonoBehaviour
    {
        public string id; public bool Leader; public CharacterSprite sprite;
        public Member M => Game.I.State.Party(id); public bool Alive => M != null && M.hp > 0; public bool Dodging => dodge > 0; public bool Busy => swing > 0; public Vector3 Facing { get; private set; } = Vector3.back;
        NavMeshAgent agent; float swing, dodge, dodgeWait, safe, flash, combo, think, lost; int step; Vector3 dodgeDir; SpriteRenderer body, weapon; readonly Dictionary<string, float> ready = new Dictionary<string, float>(); int slot; Vector3 bodyHome;
        static readonly Color SwordC = new Color(1, .95f, .8f), Arrow = new Color(1, .92f, .7f);
        public static Color Tint(Element e) => e == Element.Fire ? new Color(1, .5f, .16f) : e == Element.Ice ? new Color(.5f, .85f, 1) : e == Element.Light ? new Color(1, .93f, .55f) : e == Element.Dark ? new Color(.7f, .35f, 1) : e == Element.Staff ? new Color(.78f, .6f, 1) : e == Element.Bow ? Arrow : SwordC;

        void Awake() { agent = GetComponent<NavMeshAgent>(); }
        void OnEnable() => Combat.Heroes.Add(this); void OnDisable() => Combat.Heroes.Remove(this);
        public void Setup(string member, bool leader, int order)
        {
            id = member; Leader = leader; slot = order; sprite.sheet = GameData.Members[id].sprite; sprite.Reload(); body = sprite.GetComponent<SpriteRenderer>(); bodyHome = sprite.transform.localPosition; agent.updateRotation = false; if (!leader) { agent.speed = 6.5f; agent.acceleration = 40; agent.stoppingDistance = .3f; agent.avoidancePriority = 60 + order; agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance; }
            if (!weapon) { var g = new GameObject("Weapon", typeof(SpriteRenderer)); g.transform.SetParent(sprite.transform, false); weapon = g.GetComponent<SpriteRenderer>(); weapon.sharedMaterial = body.sharedMaterial; weapon.enabled = false; }
        }

        // ---------------------------------------------------------------- actions
        Element WeaponElement => string.IsNullOrEmpty(M.weapon) ? M.Def.weapon : GameData.Items[M.weapon].element;
        public bool Melee => WeaponElement == Element.Sword; bool Magic => WeaponElement == Element.Staff; float Share => Leader ? 1 : .5f;   // followers help but do not win fights alone
        Vector3 Aim(Vector3 dir, float range, float cone) { var t = Combat.Nearest(transform.position, range, dir, cone); return t ? Combat.Flat(t.transform.position - transform.position).normalized : dir.normalized; }
        public void Look(Vector3 d) { d = Combat.Flat(d); if (d.sqrMagnitude < .001f) return; Facing = d.normalized; }

        public void Attack(Vector3 dir)
        {
            if (Combat.Paused || !Alive || swing > 0 || dodge > 0) return; if (dir.sqrMagnitude < .01f) dir = Facing; dir = Aim(dir, Melee ? 3.4f : 13, Melee ? 80 : 30); Look(dir); sprite.Face(dir); if (combo <= 0) step = 0; var el = WeaponElement;
            if (Melee)
            {
                bool big = step == 2; swing = big ? .46f : .3f; StartCoroutine(Swing(dir, big)); Sound.Any("swing", 3, .7f); var push = Combat.Nearest(transform.position, 1.2f) ? .1f : .45f; if (agent.isOnNavMesh) agent.Move(dir * push);
                foreach (var f in Combat.Foes.ToList()) { var d = Combat.Flat(f.transform.position - transform.position); if (!f.Alive || d.magnitude - f.Radius > (big ? 2.7f : 2.2f) || d.magnitude > f.Radius + .4f && Vector3.Angle(d, dir) > (big ? 110 : 75)) continue; Strike(f, big ? 1.25f : .72f, el, false, dir * (big ? 1.3f : .35f), big); }
            }
            else
            {
                bool big = step == 2; swing = Magic ? .42f : .36f; StartCoroutine(Swing(dir, false)); Sound.Play(Magic ? "magic" : "swing3", .45f); var c = Magic ? (id == "elise" ? Tint(Element.Light) : Tint(Element.Staff)) : Arrow; float pow = big ? .95f : .6f;
                Projectile.Fire(transform.position + dir * .5f, dir, Magic ? 15 : 24, 15, Magic ? .4f : .3f, c, !Magic, true, f => Strike(f, pow, el, Magic, dir * .4f, false), null);
            }
            step = (step + 1) % 3; combo = .75f;
        }
        void Strike(FieldEnemy f, float power, Element el, bool magic, Vector3 push, bool heavy)
        { bool weak = f.def.weak.Contains(el); int n = Rules.HeroHit(M, f, power * Share, magic, Combat.I.AttackUp, weak); f.Hit(n, el, weak, push, heavy, this); M.sp = Mathf.Min(M.MaxSp, M.sp + (heavy ? 2 : 1)); }

        public bool CanCast(SkillDef s) => Alive && s.level <= M.level && M.sp >= s.cost && Cooldown(s) <= 0;
        public float Cooldown(SkillDef s) => ready.TryGetValue(s.id, out var t) ? Mathf.Max(0, t - Time.time) : 0; public static float CooldownLength(SkillDef s) => 1.5f + s.cost * .28f;
        public bool Cast(SkillDef s, Vector3 dir)
        {
            if (Combat.Paused || swing > 0 || dodge > 0) return false; if (!CanCast(s)) { if (Leader) { Sound.Play("cancel", .6f); if (M.sp < s.cost) CombatHud.Say(transform.position, "Not enough SP", UI.Dim); } return false; }
            if (dir.sqrMagnitude < .01f) dir = Facing; dir = Aim(dir, 14, 60); Look(dir); sprite.Face(dir); M.sp -= s.cost; ready[s.id] = Time.time + CooldownLength(s); swing = .45f; if (Leader) CombatHud.Say(transform.position + Vector3.up, s.name, UI.Gold); StartCoroutine(Perform(s, dir)); return true;
        }
        IEnumerator Perform(SkillDef s, Vector3 dir)
        {
            var c = Tint(s.element); Combat.Burst(transform.position + Vector3.up, c, 12, 2.5f, .14f);
            if (s.heal) { Sound.Play("heal", .7f); int v = Mathf.RoundToInt(M.Mag * s.power + 14); var to = s.target == Target.AllAllies ? Combat.Heroes.Where(h => h.Alive).ToList() : Combat.Heroes.Where(h => h.Alive).OrderBy(h => (float)h.M.hp / h.M.MaxHp).Take(1).ToList(); foreach (var h in to) h.Heal(v); yield break; }
            if (s.buffAtk > 0 || s.buffDef > 0) { Sound.Play("buff", .8f); Combat.I.Buff(s.buffAtk, s.buffDef, 14); foreach (var h in Combat.Heroes) if (h.Alive) { Combat.Burst(h.transform.position + Vector3.up, UI.Gold, 14, 3, .14f); CombatHud.Say(h.transform.position + Vector3.up * .6f, s.buffAtk > 0 ? "Attack up" : "Defence up", UI.Gold); } yield break; }
            StartCoroutine(Swing(dir, true)); Sound.Play(s.magic ? "spell" : "swing1", .6f);
            if (s.target == Target.AllEnemies)
            {
                var near = Combat.Nearest(transform.position, 13); var at = s.element == Element.Sword || !near ? transform.position : near.transform.position; float r = s.element == Element.Sword ? 4 : 5.5f;
                for (int i = 0; i < s.hits; i++) { yield return Wait(.18f); Ring(at, r, c); foreach (var f in Combat.Foes.ToList()) if (f && f.Alive && Combat.Flat(f.transform.position - at).magnitude < r + f.Radius) { if (s.magic) Combat.Burst(f.transform.position + Vector3.up * .8f, c, 22, 6, .28f); Strike(f, s.power, s.element, s.magic, Combat.Flat(f.transform.position - at).normalized * .8f, true); } CameraRig.Kick(.25f); }
                yield break;
            }
            for (int i = 0; i < s.hits; i++)
            {
                if (s.element == Element.Sword || s.element == Element.Dagger) { var t = Combat.Nearest(transform.position, 4.5f); if (t) { var d = Combat.Flat(t.transform.position - transform.position); Look(d); if (d.magnitude > t.Radius + 1.3f && agent.isOnNavMesh) agent.Move(d.normalized * (d.magnitude - t.Radius - 1.1f)); Slash(Facing, true); Strike(t, s.power, s.element, false, Facing * .3f, i == s.hits - 1); Sound.Any("swing", 3, .6f); } swing = .25f; yield return Wait(.14f); }
                else { bool huge = s.power > 2.5f; Projectile.Fire(transform.position + dir * .5f, dir, huge ? 34 : s.magic ? 17 : 26, 18, s.magic ? .7f : huge ? .6f : .35f, c, !s.magic, true, f => { Combat.Burst(f.transform.position + Vector3.up * .8f, c, s.magic ? 26 : 8, 6, .26f); Strike(f, s.power, s.element, s.magic, dir * .8f, true); }, null, huge); yield return Wait(.13f); }
            }
        }
        static void Ring(Vector3 p, float r, Color c) { for (int i = 0; i < 36; i++) { var d = Quaternion.Euler(0, i * 10, 0) * Vector3.forward * r; Sparks.Emit(p + d * Random.Range(.3f, 1) + Vector3.up * .3f, c, 1, 2.5f, .3f); } }
        static IEnumerator Wait(float t) { while (t > 0) { if (!Combat.Paused) t -= Time.deltaTime; yield return null; } }

        public void Dodge(Vector3 dir)
        { if (Combat.Paused || !Alive || dodge > 0 || dodgeWait > 0) return; dodgeDir = dir.sqrMagnitude > .01f ? Combat.Flat(dir).normalized : -Facing; dodge = .34f; dodgeWait = .75f; swing = 0; Sound.Play("cancel", .8f); Combat.Burst(transform.position + Vector3.up * .15f, new Color(.8f, .75f, .65f, .6f), 8, 1.5f, .25f); }
        public void Hurt(int n, Vector3 from)
        {
            if (!Alive || safe > 0) return; if (dodge > 0) { if (Leader) { CombatHud.Say(transform.position + Vector3.up, "Dodged!", new Color(.6f, .9f, 1)); M.sp = Mathf.Min(M.MaxSp, M.sp + 3); safe = .3f; } return; }
            if (!Leader) n = Mathf.Max(1, n / 2); M.hp = Mathf.Max(0, M.hp - n); flash = .16f; safe = Leader ? .55f : .3f; CombatHud.Number(transform.position + Vector3.up * 1.2f, n, new Color(1, .42f, .36f), Leader ? 1.1f : .8f); Combat.Burst(transform.position + Vector3.up * .9f, new Color(1, .3f, .25f), 8, 3, .14f); Sound.Any("hit", 3, .6f);
            if (Leader) { CameraRig.Kick(.3f); if (agent.isOnNavMesh) agent.Move(Combat.Flat(transform.position - from).normalized * .5f); }
            if (M.hp <= 0) { CombatHud.Say(transform.position + Vector3.up, M.Def.name + " is down!", new Color(1, .5f, .4f)); Combat.I.HitStop(.12f); }
        }
        public void Heal(int n) { if (M == null) return; M.hp = Mathf.Min(M.MaxHp, M.hp + n); CombatHud.Number(transform.position + Vector3.up * 1.2f, n, new Color(.5f, 1, .55f), 1, "+"); Combat.Burst(transform.position + Vector3.up * .6f, new Color(.5f, 1, .55f), 16, 2.2f, .16f); }

        // ---------------------------------------------------------------- visuals
        void Slash(Vector3 dir, bool big)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.name = "Slash"; var r = q.GetComponent<Renderer>(); r.material = new Material(Shader.Find("Sprites/Default")) { mainTexture = Resources.Load<Texture2D>("UI/slash"), color = new Color(1.5f, 1.45f, 1.25f, .95f) }; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            q.transform.position = transform.position + dir * .9f + Vector3.up * .85f; q.transform.rotation = Quaternion.LookRotation(Vector3.down, dir) * Quaternion.Euler(-18, 0, step % 2 == 0 ? 0 : 180); if (step % 2 == 1) q.transform.rotation = Quaternion.LookRotation(Vector3.up, dir) * Quaternion.Euler(18, 0, 0); q.AddComponent<Fader>().Begin(.17f, big ? 3.8f : 2.9f);
        }
        IEnumerator Swing(Vector3 dir, bool big)
        {
            weapon.sprite = UI.Icon(string.IsNullOrEmpty(M.weapon) ? "sword1" : M.weapon); if (Melee) Slash(dir, big); var cam = Camera.main; float side = cam && Vector3.Dot(dir, cam.transform.right) < 0 ? -1 : 1, len = big ? .3f : .22f; weapon.enabled = weapon.sprite; weapon.transform.localScale = Vector3.one * 2.4f;
            for (float t = 0; t < len; t += Time.deltaTime) { float k = Mathf.SmoothStep(0, 1, t / len), a = Melee ? Mathf.Lerp(70, -80, k) : 0; weapon.transform.localPosition = new Vector3(side * .42f, .75f, -.08f) + Quaternion.Euler(0, 0, side * a) * Vector3.up * (Melee ? .3f : .05f); weapon.transform.localRotation = Quaternion.Euler(0, 0, side * (a - 10)); weapon.flipX = side > 0; sprite.transform.localPosition = bodyHome + dir * Mathf.Sin(k * Mathf.PI) * .16f; yield return null; }
            weapon.enabled = false; sprite.transform.localPosition = bodyHome;
        }

        void Update()
        {
            if (Game.I == null || M == null || body == null) return; bool pause = Combat.Paused; float dt = pause ? 0 : Time.deltaTime; swing -= dt; combo -= dt; dodgeWait -= dt; safe -= dt; flash -= dt;
            if (dodge > 0) { dodge -= dt; if (agent.isOnNavMesh) agent.Move(dodgeDir * 12.5f * dt); sprite.Velocity = dodgeDir * 8; }
            body.color = !Alive ? new Color(.45f, .45f, .55f) : flash > 0 ? new Color(1, .35f, .3f) : dodge > 0 ? new Color(.75f, .9f, 1) : Color.white; sprite.Lying = !Alive; float tilt = dodge > 0 ? .8f : 1; sprite.Shape = new Vector2(1 / tilt, tilt);
            if (!Leader) Follow(pause);
        }

        // ---------------------------------------------------------------- follower behaviour
        void Follow(bool pause)
        {
            var p = PlayerController.I; if (!agent.isOnNavMesh || !p) return; if (pause || !Alive || dodge > 0) { agent.isStopped = true; if (dodge <= 0) sprite.Velocity = Vector3.zero; return; }
            agent.isStopped = false; var lead = p.transform.position; float far = Vector3.Distance(lead, transform.position); if (far > 16) { if ((lost += Time.deltaTime) > .8f && NavMesh.SamplePosition(lead - p.Hero.Facing * 1.5f, out var h, 3, NavMesh.AllAreas)) { agent.Warp(h.position); lost = 0; } } else lost = 0;
            var foe = Combat.Foes.Where(f => f && f.Alive && f.Engaged && Vector3.Distance(f.transform.position, lead) < 15).OrderBy(f => Vector3.Distance(f.transform.position, transform.position)).FirstOrDefault(); Vector3 goal; float stop = .3f;
            var danger = GroundMark.All.FirstOrDefault(g => g.Left < .5f && g.Covers(transform.position)); if (danger && dodgeWait <= 0 && (think -= Time.deltaTime) < 0) { think = .4f; if (Random.value < .55f) { Dodge(Combat.Flat(transform.position - danger.At)); return; } }
            if (foe && far < 14)
            {
                var d = Combat.Flat(foe.transform.position - transform.position); float want = Melee ? foe.Radius + 1.3f : 6.5f; goal = d.magnitude > want + .5f ? foe.transform.position - d.normalized * want : !Melee && d.magnitude < 3.5f ? transform.position - d.normalized * 3 : transform.position;
                if (swing <= -.45f && d.magnitude < want + 2.5f) { var s = Pick(); if (s != null) Cast(s, d); else Attack(d); }
            }
            else { float side = slot == 1 ? -1 : slot == 2 ? 1 : 0; var back = -p.Hero.Facing; goal = lead + back * (slot == 3 ? 2.6f : 1.5f) + Quaternion.Euler(0, 90, 0) * back * side * 1.1f; if (far < 2.8f && p.Still) goal = transform.position; }
            agent.speed = far > 6 ? 9 : far > 3.5f ? 7.2f : 4.4f; agent.stoppingDistance = stop; if ((agent.destination - goal).sqrMagnitude > .15f) agent.SetDestination(goal); sprite.Velocity = swing > 0 ? Vector3.zero : agent.velocity; if (agent.velocity.sqrMagnitude > .2f) Look(agent.velocity);
        }
        SkillDef Pick()
        {
            var low = Combat.Heroes.Where(h => h.Alive).Min(h => (float)h.M.hp / h.M.MaxHp); foreach (var s in M.Skills.Reverse()) { if (!CanCast(s)) continue; if (s.heal) { if (low < .5f) return s; continue; } if (s.buffDef > 0 && Combat.I.DefenceUp > 0 || s.buffAtk > 0 && Combat.I.AttackUp > 0) continue; if (M.sp < M.MaxSp * .55f || Random.value > .3f) continue; if (M.Def.id == "elise" && M.sp < M.MaxSp * .75f) continue; return s; }
            return null;
        }
    }
}
