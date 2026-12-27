using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// A party member in the world: attacks, skills, dodging and damage. Followers think for themselves.
    [RequireComponent(typeof(NavMeshAgent))]
    public partial class Hero : MonoBehaviour
    {
        public string id; public bool Leader; public CharacterSprite sprite;
        public Member M => Game.I.State.Party(id); public bool Alive => M != null && M.hp > 0; public bool Dodging => dodge > 0; public bool Busy => swing > 0; public Vector3 Facing { get; private set; } = Vector3.back;
        NavMeshAgent agent; float swing, dodge, dodgeWait, riposte, safe, flash, combo, think, lost; int step; Vector3 dodgeDir; SpriteRenderer body, weapon; readonly Dictionary<string, float> ready = new Dictionary<string, float>(); int slot; Vector3 bodyHome;
        static readonly Color SwordC = new Color(1, .95f, .8f), Arrow = new Color(1, .92f, .7f);
        public static Color Tint(Element e) => e == Element.Fire ? new Color(1, .5f, .16f) : e == Element.Ice ? new Color(.5f, .85f, 1) : e == Element.Light ? new Color(1, .93f, .55f) : e == Element.Dark ? new Color(.7f, .35f, 1) : e == Element.Staff ? new Color(.78f, .6f, 1) : e == Element.Bow ? Arrow : SwordC;

        void Awake() { agent = GetComponent<NavMeshAgent>(); }
        void OnEnable() => Combat.Heroes.Add(this); void OnDisable() => Combat.Heroes.Remove(this);
        public void Setup(string member, bool leader, int order)
        {
            if (act != null) Rest(); id = member; Leader = leader; slot = order; sprite.sheet = GameData.Members[id].sprite; sprite.Reload(); body = sprite.GetComponent<SpriteRenderer>(); bodyHome = sprite.transform.localPosition; agent.updateRotation = false; if (!leader) { agent.speed = 6.5f; agent.acceleration = 40; agent.stoppingDistance = .3f; agent.avoidancePriority = 60 + order; agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance; }
            if (!weapon) { var g = new GameObject("Weapon", typeof(SpriteRenderer)); g.transform.SetParent(sprite.transform, false); weapon = g.GetComponent<SpriteRenderer>(); weapon.sharedMaterial = body.sharedMaterial; weapon.enabled = false; }
        }

        // ---------------------------------------------------------------- actions
        Element WeaponElement => M == null ? Element.Sword : string.IsNullOrEmpty(M.weapon) ? M.Def.weapon : GameData.Items[M.weapon].element;
        public bool Melee => WeaponElement == Element.Sword; bool Magic => WeaponElement == Element.Staff; float Share => Leader ? 1 : .5f;   // followers help but do not win fights alone
        Vector3 Aim(Vector3 dir, float range, float cone) { var t = Combat.Nearest(transform.position, range, dir, cone); return t ? Combat.Flat(t.transform.position - transform.position).normalized : dir.normalized; }
        public void Look(Vector3 d) { d = Combat.Flat(d); if (d.sqrMagnitude < .001f) return; Facing = d.normalized; }

        public void Attack(Vector3 dir)
        {
            if (Combat.Paused || !Alive || swing > 0 || dodge > 0) return; if (dir.sqrMagnitude < .01f) dir = Facing; dir = Aim(dir, Melee ? 3.4f : 13, Melee ? 80 : 30); Look(dir); sprite.Face(dir); if (combo <= 0) step = 0; var el = WeaponElement;
            if (Melee)
            {
                bool big = step == 2; swing = (big ? .5f : .32f) * M.Tempo; float long_ = M.Perk("reach"); int now = step; var push = Combat.Nearest(transform.position, 1.2f) ? .1f : big ? .7f : .45f; Sound.Any("swing", 3, .7f);
                Begin(Swing(dir, now, () =>
                {
                    if (agent.isOnNavMesh) agent.Move(dir * push); Cut(dir, now, (big ? 1.25f : 1) * (1 + long_ * .35f), SwordC); if (big) Fx.Play("dust", transform.position + dir * 1.1f + Vector3.up * .15f, .9f);
                    foreach (var f in Combat.Foes.ToList()) { var d = Combat.Flat(f.transform.position - transform.position); if (!f.Alive || d.magnitude - f.Radius > (big ? 2.7f : 2.2f) + long_ || d.magnitude > f.Radius + .4f && Vector3.Angle(d, dir) > (big ? 110 : 75)) continue; Strike(f, big ? 1.25f : .72f, el, false, dir * (big ? 1.3f : .35f), big); }
                }));
            }
            else
            {
                bool big = step == 2; swing = (Magic ? .42f : .36f) * M.Tempo; var c = Magic ? (id == "elise" ? Tint(Element.Light) : Tint(Element.Staff)) : Arrow; float pow = big ? .95f : .6f; string look = !Magic ? "arrow" : id == "elise" ? "light" : "orb";
                Begin(Loose(dir, Magic, () => { Sound.Play(Magic ? "magic" : "swing3", .45f); if (Magic) Fx.Play("hit", Tip(dir), .45f, c); Projectile.Fire(transform.position + dir * .5f, dir, Magic ? 15 : 24, 15, Magic ? .4f : .3f, c, !Magic, true, f => Strike(f, pow, el, Magic, dir * .4f, false), null, false, look); }));
            }
            step = (step + 1) % 3; combo = .75f;
        }
        void Strike(FieldEnemy f, float power, Element el, bool magic, Vector3 push, bool heavy, SkillDef s = null)
        { if (!f || !f.Alive || M == null) return; power *= Worth(f, el, heavy, s); Fx.Play("hit", f.transform.position + Vector3.up * Mathf.Min(f.Tall * .5f, 1.6f) - Facing * .3f, heavy ? 1.1f : .7f, Color.Lerp(Color.white, Tint(el), .5f), Random.Range(0, 90), false, false, 24); bool weak = f.def.weak.Contains(el), counter = Leader && riposte > 0; if (counter) { riposte = 0; power *= 1.7f + M.Perk("counter"); heavy = true; CombatHud.Say(transform.position + Vector3.up, "Counter!", UI.Gold, 1.2f); Fx.Play("hit", f.transform.position + Vector3.up, 1.6f, UI.Gold); } if (weak) power *= 1 + M.Perk("weak"); bool crit = Random.value < .04f + M.Perk("crit"); if (crit) { power *= 1.5f + M.Perk("critdmg"); heavy = true; if (Leader) CombatHud.Say(f.transform.position + Vector3.up * f.Tall * .8f, "Critical!", new Color(1, .7f, .35f), .85f); } int n = Rules.HeroHit(M, f, power * Share, magic, Combat.I.Might + Member.Shared("party_might"), weak); f.Hit(n, el, weak, push, heavy, this); if (counter && f) f.Chip(); After(f, n, el, s); M.sp = Mathf.Min(M.MaxSp, M.sp + (heavy ? 2 : 1)); }

        public bool CanCast(SkillDef s) => Alive && s.level <= M.level && M.sp >= M.Cost(s) && Cooldown(s) <= 0;
        public float Cooldown(SkillDef s) => ready.TryGetValue(s.id, out var t) ? Mathf.Max(0, t - Time.time) : 0;
        public bool Cast(SkillDef s, Vector3 dir)
        {
            if (Combat.Paused || swing > 0 || dodge > 0) return false; if (!CanCast(s)) { if (Leader) { Sound.Play("cancel", .6f); if (M.sp < M.Cost(s)) CombatHud.Say(transform.position, "Not enough SP", UI.Dim); } return false; }
            if (dir.sqrMagnitude < .01f) dir = Facing; dir = Aim(dir, 14, 60); Look(dir); sprite.Face(dir); M.sp -= M.Cost(s); ready[s.id] = Time.time + M.Cooldown(s); swing = .45f; if (Leader) CombatHud.Say(transform.position + Vector3.up, s.name, UI.Gold); Begin(Perform(s, dir)); return true;
        }
        /// Every skill has its own moves. Damage lands when the picture does.
        IEnumerator Perform(SkillDef s, Vector3 dir)
        {
            if (s.art) { yield return Art(s, dir); yield break; } var c = Tint(s.element); var me = transform.position;
            if (s.heal || s.buffAtk > 0 || s.buffDef > 0)
            {
                var glow = s.heal ? new Color(.55f, 1, .6f) : s.buffAtk > 0 ? new Color(1, .65f, .25f) : new Color(1, .9f, .5f); swing = .6f; Rune(me, 1, glow); Pose(6); yield return Wait(.12f); Pose(3); Arm(dir, 90); Combat.Burst(me + Vector3.up * 1.6f, glow, 14, 2.5f, .14f); yield return Wait(.16f); Sound.Play(s.heal ? "heal" : "buff", .8f);
                if (s.heal) { int v = M.Healing(s); bool raise = s.id == "healall" && M.Perk("raise") > 0; var to = s.target == Target.AllAllies ? Combat.Heroes.Where(h => h.Alive || raise && h.M != null).ToList() : Combat.Heroes.Where(h => h.Alive).OrderBy(h => (float)h.M.hp / h.M.MaxHp).Take(1).ToList(); foreach (var h in to) { h.Heal(v); Fx.Play("heal", h.transform.position, 1, null, 0, false, false, 12, 0, h.transform); if (s.target == Target.AllAllies) Fx.Play("pillar", h.transform.position, .7f, new Color(.7f, 1, .7f, .8f), 0, false, false, 16, 0, h.transform); } }
                else { Combat.I.Buff(s.buffAtk, s.buffDef > 0 ? s.buffDef + M.Perk("pow_" + s.id) : 0, 14 + M.Perk("long_" + s.id)); foreach (var h in Combat.Heroes) if (h.Alive) { Fx.Play(s.buffAtk > 0 ? "rally" : "ward", h.transform.position, 1, null, 0, false, false, 12, 0, h.transform); if (s.buffDef > 0) Fx.Play("dome", h.transform.position - Vector3.up * .1f, .75f, null, 0, false, false, 11, 0, h.transform); if (h.Leader) CombatHud.Say(h.transform.position + Vector3.up * .6f, s.buffAtk > 0 ? "Attack up" : "Defence up", UI.Gold); } if (s.buffAtk > 0) CameraRig.Kick(.15f); }
                yield return Wait(.28f); yield break;
            }
            switch (s.id)
            {
                case "sweep":   // a full turn with the blade out
                {
                    swing = .55f; Pose(0); Arm(dir, 130); yield return Wait(.12f); Sound.Any("swing", 3, .8f); Fx.Play("spin", me + Vector3.up * .7f, 1.45f * Wide(s), SwordC, 0, false, false, 20, 0, transform); Fx.Play("dust", me + Vector3.up * .1f, 1.4f, null, 0, false, false, 14); bool hit = false;
                    for (float t = 0; t < .3f;) { if (!Combat.Paused) t += Time.deltaTime; float a = t / .3f * 400; var d = Quaternion.Euler(0, a, 0) * dir; sprite.Face(d); Pose(1); Arm(d, 0); if (!hit && t > .1f) { hit = true; Area(me, 4 * Wide(s), s, c); } yield return null; }
                    sprite.Face(dir); Pose(2); Arm(dir, -50); yield return Wait(.1f); yield break;
                }
                case "blaze": case "bliz":
                {
                    swing = .75f; var near = Combat.Nearest(me, 13); var at = near ? near.transform.position : me + dir * 4; Rune(me, 1, c); Rune(at, 2.3f, c); Sound.Play("spell", .7f); Pose(6); yield return Wait(.14f); Pose(3); Arm(dir, 90); yield return Wait(.26f); Pose(1); Arm(dir, 0); CameraRig.Kick(.35f); if (near) at = near.transform.position;
                    bool fire = s.id == "blaze"; if (!fire) for (int i = 0; i < 3; i++) Fx.Play("gust", at + Vector3.up * (.6f + i * .7f), 2f - i * .35f, new Color(1, 1, 1, .6f), i * 60, i == 1, false, 13, i * .05f); else Fx.Play("fireburst", at + Vector3.up, 1.9f, null, 0, false, false, 16);
                    for (int i = 0; i < 13; i++) { float r = (i == 0 ? 0 : i < 5 ? 2.1f : 4.2f) * Wide(s); var p = Ground(at + Quaternion.Euler(0, i * (i < 5 ? 90 : 45) + 20, 0) * Vector3.forward * r); Fx.Play(fire ? "flame" : "icespike", p, Random.Range(.9f, 1.25f), null, 0, false, false, fire ? 14 : 12, r * .045f); }
                    yield return Wait(.08f); Sound.Any("hit", 3, .7f); Area(at, 5.5f * Wide(s), s, c); yield return Wait(.25f); yield break;
                }
                case "rain":   // shoots at the sky, and the arrows come down
                {
                    swing = .7f; Pose(3); Arm(dir, 90, true); yield return Wait(.12f); for (int i = 0; i < 3; i++) { Sound.Play("swing3", .4f); Fx.Drop("arrow", me + Vector3.up * 1.6f, me + Vector3.up * 13 + dir * 2, .2f, i * .05f, null); } yield return Wait(.26f); var near = Combat.Nearest(me, 13); var at = near ? near.transform.position : me + dir * 5; Rune(at, 2.2f, new Color(1, .85f, .5f, .7f));
                    for (int k = 0; k < Hits(s); k++) { for (int i = 0; i < 12; i++) { var o = Random.insideUnitCircle * 4.8f; var p = Ground(at + new Vector3(o.x, 0, o.y)); Fx.Drop("arrow", p + Vector3.up * 11 - dir * 2.5f, p, .22f, i * .012f, () => Fx.Play("dust", p + Vector3.up * .15f, .5f, null, 0, false, false, 18)); } yield return Wait(.24f); if (near) at = near.transform.position; Area(at, 5.5f, s, c); CameraRig.Kick(.2f); Sound.Any("hit", 3, .5f); } yield break;
                }
                case "snipe":   // holds the string, then lets go
                {
                    swing = .8f; Pose(4); Arm(dir, 0, true); Rune(me, .8f, c); for (float t = 0; t < .42f;) { if (!Combat.Paused) { t += Time.deltaTime; var p = Tip(dir) + Random.onUnitSphere * .9f; Sparks.Emit(p, c, 1, .2f, .12f, .2f); } var foe = Combat.Nearest(transform.position, 18, dir, 50); if (foe) { dir = Combat.Flat(foe.transform.position - transform.position).normalized; Look(dir); sprite.Face(dir); Arm(dir, 0, true); } yield return null; }
                    Sound.Play("spell", .6f); Sound.Play("swing3", .8f); CameraRig.Kick(.45f); Fx.Play("thrust", Tip(dir) + dir * 1.4f, 1.6f, c, Fx.Angle(dir), false, false, 14); Fx.Play("hit", Tip(dir), 1.1f, c); if (agent.isOnNavMesh) agent.Move(-dir * .35f);
                    Projectile.Fire(transform.position + dir * .5f, dir, 36, 20, .6f, c, true, true, f => { Fx.Play("hit", f.transform.position + Vector3.up, 1.7f, c); Strike(f, s.power, s.element, false, dir * 1.2f, true, s); }, null, true); yield return Wait(.26f); yield break;
                }
            }
            if (s.element == Element.Sword || s.element == Element.Dagger)
            {
                var blade = s.id == "tide" ? new Color(.55f, .85f, 1) : s.id == "stab" ? new Color(.8f, .6f, 1) : SwordC;
                for (int i = 0; i < Hits(s); i++)
                {
                    bool last = i == Hits(s) - 1; swing = .3f; var t = Combat.Nearest(transform.position, s.id == "stab" ? 7 : 5.5f); Pose(i % 2 == 0 ? 0 : 2); Arm(dir, i % 2 == 0 ? 125 : -50); yield return Wait(i == 0 ? .08f : .03f);
                    if (t) { var d = Combat.Flat(t.transform.position - transform.position); Look(d); dir = Facing; sprite.Face(dir); float gap = d.magnitude - t.Radius - 1.05f; if (gap > .1f && agent.isOnNavMesh) for (int k = 0; k < 4; k++) { Fx.Echo(body, new Color(blade.r, blade.g, blade.b, .55f)); agent.Move(dir * gap / 4); yield return null; } }
                    Pose(1); Arm(dir, 0); Sound.Any("swing", 3, .7f); Fx.Echo(body, new Color(blade.r, blade.g, blade.b, .5f));
                    if (s.id == "stab") Fx.Play("thrust", transform.position + dir * 1.3f + Vector3.up * .75f, 1.1f, blade, Fx.Angle(dir), false, false, 18); else { Cut(dir, i, last ? 1.5f : 1.15f, blade); if (s.id == "tide") Fx.Play("gust", transform.position + dir * 1.2f + Vector3.up * .7f, last ? 1.5f : .8f, new Color(1, 1, 1, .8f), i * 80, i % 2 == 1, false, 22); }
                    if (t && t.Alive) Strike(t, s.power, s.element, false, dir * (last ? 1 : .2f), last, s); if (last) CameraRig.Kick(.3f); yield return Wait(last ? .06f : .09f); if (last) { Pose(2); Arm(dir, -50); yield return Wait(.14f); }
                }
                yield break;
            }
            if (s.magic)
            {   // fireball, icicle, light
                swing = .55f; Rune(me, .9f, c); Sound.Play("spell", .6f); Pose(6); Arm(dir, 60); yield return Wait(.1f); Pose(3); Arm(dir, 90); for (int i = 0; i < 8; i++) Sparks.Emit(Tip(dir) + Random.onUnitSphere * .6f, c, 1, .3f, .14f, .25f); yield return Wait(.14f); Pose(1); Arm(dir, 0); Fx.Play("hit", Tip(dir), .8f, c); string look = s.element == Element.Fire ? "fireball" : s.element == Element.Ice ? "icicle" : "light";
                float fan = M.Perk("fan_" + s.id), burst = M.Perk("burst_" + s.id); for (int k = fan > 0 ? -1 : 0; k <= (fan > 0 ? 1 : 0); k++) { float pow = k == 0 ? s.power : s.power * fan; Projectile.Fire(transform.position + dir * .6f, Quaternion.Euler(0, k * 11, 0) * dir, 17, 18, k == 0 ? .7f : .55f, c, false, true, f =>
                {
                    if (!this || M == null) return; var p = f.transform.position; if (s.element == Element.Fire) Fx.Play("fireburst", p + Vector3.up * .8f, 1.15f, null, 0, false, false, 18); else if (s.element == Element.Ice) Fx.Play("icespike", p, 1, null, 0, false, false, 13); else Fx.Play("pillar", p, 1.1f, null, 0, false, false, 15);
                    Combat.Burst(p + Vector3.up * .8f, c, 22, 6, .24f); CameraRig.Kick(.2f); Strike(f, pow, s.element, true, dir * .8f, true, s); if (M.Perk("chip_" + s.id) > 0) f.Chip(); if (burst > 0) { Fx.Play(s.element == Element.Fire ? "fireburst" : "pillar", p + Vector3.up * (s.element == Element.Fire ? 1 : 0), 1.9f, null, 0, false, false, 15); Rune(p, 1.7f, c); foreach (var o in Combat.Foes.ToList()) if (o && o != f && o.Alive && Combat.Flat(o.transform.position - p).magnitude < 3.4f + o.Radius) Strike(o, pow * burst, s.element, true, Combat.Flat(o.transform.position - p).normalized * .6f, true, s); }
                }, null, false, look); } yield return Wait(.2f); yield break;
            }
            for (int i = 0; i < Hits(s); i++)
            {   // quick shots
                swing = .35f; Pose(4); Arm(dir, 0, true); yield return Wait(i == 0 ? .1f : .06f); Sound.Play("swing3", .5f); Fx.Play("thrust", Tip(dir) + dir * .5f, .7f, c, Fx.Angle(dir), false, false, 22);
                Projectile.Fire(transform.position + dir * .5f, dir, 26, 18, .35f, c, true, true, f => Strike(f, s.power, s.element, false, dir * .8f, true, s), null); if (agent.isOnNavMesh) agent.Move(-dir * .12f); yield return Wait(.08f);
            }
        }
        void Area(Vector3 at, float r, SkillDef s, Color c) { foreach (var f in Combat.Foes.ToList()) if (f && f.Alive && Combat.Flat(f.transform.position - at).magnitude < r + f.Radius) { if (s.magic) Combat.Burst(f.transform.position + Vector3.up * .8f, c, 16, 6, .22f); Strike(f, s.power, s.element, s.magic, Combat.Flat(f.transform.position - at).normalized * .8f, true, s); } }
        // ---------------------------------------------------------------- talents
        int Hits(SkillDef s) => s.hits + (int)M.Perk("hits_" + s.id); float Wide(SkillDef s) => 1 + M.Perk("area_" + s.id);
        float Worth(FieldEnemy f, Element el, bool heavy, SkillDef s) => (1 + (s == null ? M.Perk("basic") + (heavy ? M.Perk("finish") : 0) : M.Perk("elem_" + el) + M.Perk("pow_" + s.id))) * (f.Broken ? 1 + M.Perk("broken") : 1) * (f.hp > f.maxHp * .8f ? 1 + M.Perk("opener") : 1);
        void After(FieldEnemy f, int n, Element el, SkillDef s)
        {
            if (M.Perk("leech") is float l && l > 0) M.hp = Mathf.Min(M.MaxHp, M.hp + Mathf.Max(1, Mathf.RoundToInt(n * l))); if (s == null && M.Perk("smite") is float k && k > 0) { var h = Combat.Heroes.Where(x => x && x.Alive && x.M.hp < x.M.MaxHp).OrderBy(x => (float)x.M.hp / x.M.MaxHp).FirstOrDefault(); if (h) h.M.hp = Mathf.Min(h.M.MaxHp, h.M.hp + Mathf.Max(1, Mathf.RoundToInt(n * k))); }
            if (f.hp <= 0) { Felled(); return; } if (s == null) return; if (el == Element.Fire && M.Perk("burn") > 0) f.Ignite(Mathf.RoundToInt(n * M.Perk("burn")), this); if (el == Element.Ice && M.Perk("chill") > 0) f.Chill(M.Perk("chill"));
        }
        public void Felled() { if (!Alive) return; M.sp = Mathf.Min(M.MaxSp, M.sp + (int)M.Perk("killsp")); M.hp = Mathf.Min(M.MaxHp, M.hp + Mathf.RoundToInt(M.MaxHp * M.Perk("killhp"))); }
        static Vector3 Ground(Vector3 p) => Physics.Raycast(p + Vector3.up * 3, Vector3.down, out var h, 7, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) ? h.point : p;
        static void Rune(Vector3 at, float size, Color c) => Fx.Play("rune", at + Vector3.up * .09f, size * .62f, new Color(c.r, c.g, c.b, .85f), 0, false, true, 11);
        static IEnumerator Wait(float t) { while (t > 0) { if (!Combat.Paused) t -= Time.deltaTime; yield return null; } }

        public void Dodge(Vector3 dir)
        { if (Combat.Paused || !Alive || dodge > 0 || dodgeWait > 0) return; dodgeDir = dir.sqrMagnitude > .01f ? Combat.Flat(dir).normalized : -Facing; dodge = .34f; dodgeWait = Mathf.Max(.45f, .75f * (1 - M.Perk("dodge"))); swing = 0; Rest(); Fx.Play("dust", transform.position + Vector3.up * .2f, .7f, null, 0, false, false, 16); Sound.Play("cancel", .8f); Combat.Burst(transform.position + Vector3.up * .15f, new Color(.8f, .75f, .65f, .6f), 8, 1.5f, .25f); }
        public void Hurt(int n, Vector3 from, bool lying = false)
        {
            if (!Alive || safe > 0) return; if (dodge > 0) { if (Leader && !lying) { CombatHud.Say(transform.position + Vector3.up, "Perfect dodge!", new Color(.6f, .9f, 1)); M.sp = Mathf.Min(M.MaxSp, M.sp + 3); safe = .3f; riposte = 1.6f + M.Perk("riposte"); Combat.I.HitStop(.09f); Sound.Play("buff", .4f); if (!Game.I.State.Flag("tip_counter")) { Game.I.State.SetFlag("tip_counter"); UI.Toast("Strike now! A counter hits harder and wears down any guard", "t_skills"); } } return; }
            if (!Leader) n = Mathf.Max(1, n / 2); bool had = M.stood; n = M.Soften(n); if (M.stood && !had) { CombatHud.Say(transform.position + Vector3.up, "Not today!", UI.Gold, 1.3f); Fx.Play("ward", transform.position, 1, null, 0, false, false, 14, 0, transform); } M.hp = Mathf.Max(0, M.hp - n); flash = .16f; if (swing <= 0) Begin(Flinch()); safe = Leader ? .55f : .3f; CombatHud.Number(transform.position + Vector3.up * 1.2f, n, new Color(1, .42f, .36f), Leader ? 1.1f : .8f); Combat.Burst(transform.position + Vector3.up * .9f, new Color(1, .3f, .25f), 8, 3, .14f); Sound.Any("hit", 3, .6f);
            if (Leader) { CameraRig.Kick(.3f); if (agent.isOnNavMesh) agent.Move(Combat.Flat(transform.position - from).normalized * .5f); }
            if (M.hp <= 0) { CombatHud.Say(transform.position + Vector3.up, M.Def.name + " is down!", new Color(1, .5f, .4f)); Combat.I.HitStop(.12f); }
        }
        public void Heal(int n) { if (M == null) return; M.hp = Mathf.Min(M.MaxHp, M.hp + n); CombatHud.Number(transform.position + Vector3.up * 1.2f, n, new Color(.5f, 1, .55f), 1, "+"); Combat.Burst(transform.position + Vector3.up * .6f, new Color(.5f, 1, .55f), 16, 2.2f, .16f); }

        // ---------------------------------------------------------------- visuals
        Coroutine act; string held; static readonly Dictionary<string, Sprite> grips = new Dictionary<string, Sprite>();
        void Begin(IEnumerator moves) { Rest(); act = StartCoroutine(Run(moves)); }
        IEnumerator Run(IEnumerator moves) { yield return moves; act = null; Rest(); }
        /// Drops whatever move was going on and stands normally.
        void Rest() { gone = false; if (act != null) { StopCoroutine(act); act = null; } StopMoves(); if (sprite) { sprite.Pose = -1; sprite.transform.localPosition = bodyHome; } if (weapon) weapon.enabled = false; }
        void StopMoves() { StopAllCoroutines(); }
        void Pose(int p) { sprite.Pose = p; }
        /// The weapon, held where the hand is.
        Sprite Grip()
        {
            string w = string.IsNullOrEmpty(M.weapon) ? "sword1" : M.weapon; if (grips.TryGetValue(w, out var g) && g) return g; var icon = UI.Icon(w); if (!icon) return null; var hold = WeaponElement == Element.Bow ? new Vector2(.3f, .34f) : WeaponElement == Element.Staff && !w.StartsWith("mace") ? new Vector2(.6f, .4f) : new Vector2(.77f, .25f); return grips[w] = Sprite.Create(icon.texture, icon.rect, hold, icon.rect.width / 1.05f, 0, SpriteMeshType.FullRect);
        }
        /// turn is the angle of the weapon seen from the side: 90 is straight up, 0 straight at the target.
        void Arm(Vector3 dir, float turn, bool aim = false)
        {
            weapon.sprite = Grip(); weapon.enabled = weapon.sprite; if (!weapon.enabled) return; int row = sprite.Row, pose = Mathf.Max(0, sprite.Pose); var hand = SpriteBank.Hand(sprite.sheet, row, pose); float a = row == 1 ? turn : row == 3 ? 180 - turn : row == 2 ? turn > 80 ? turn - 25 : turn - 95 : turn > 80 ? turn - 40 : 100 - turn * .6f; bool bow = WeaponElement == Element.Bow; if (bow) a = turn > 80 ? 90 : Fx.Angle(dir);
            weapon.transform.localPosition = new Vector3(hand.x, hand.y, row == 0 ? .05f : -.05f); weapon.transform.localRotation = Quaternion.Euler(0, 0, a - (bow ? 225 : 135)); weapon.flipX = false;
        }
        Vector3 Tip(Vector3 dir) { var h = SpriteBank.Hand(sprite.sheet, sprite.Row, Mathf.Max(0, sprite.Pose)); return sprite.transform.TransformPoint(new Vector3(h.x, h.y, -.1f)) + dir * .45f; }
        void Cut(Vector3 dir, int n, float size, Color c) => Fx.Play("slash", transform.position + dir * .55f + Vector3.up * .8f, size * .86f, c, Fx.Angle(dir) + (n % 3 == 2 ? 0 : n % 2 == 0 ? 12 : -12), n % 2 == 1, false, 26, 0, transform);
        /// Sword swing: down, back up, and a leaping blow as the third.
        IEnumerator Swing(Vector3 dir, int n, System.Action land)
        {
            bool big = n == 2, back = n == 1; float ready = big ? .13f : .045f, cut = big ? .09f : .1f, after = big ? .2f : .11f, from = back ? -60 : big ? 150 : 125, to = back ? 110 : big ? -65 : -50; int first = back ? 2 : 0, last = back ? 0 : 2;
            for (float t = 0; t < ready; t += Time.deltaTime) { float k = t / ready; Pose(first); Arm(dir, from); sprite.transform.localPosition = bodyHome - dir * .1f * k + Vector3.up * (big ? .45f * Mathf.Sin(k * Mathf.PI * .5f) : 0); yield return null; }
            bool done = false; for (float t = 0; t < cut; t += Time.deltaTime) { float k = Mathf.SmoothStep(0, 1, t / cut); Pose(1); Arm(dir, Mathf.Lerp(from, to, k)); sprite.transform.localPosition = bodyHome + dir * .24f * k + Vector3.up * (big ? .45f * (1 - k) : 0); if (!done && (k > .3f || big && k > .6f)) { done = true; land(); } yield return null; } if (!done) land();
            for (float t = 0; t < after; t += Time.deltaTime) { float k = t / after; Pose(last); Arm(dir, to); sprite.transform.localPosition = bodyHome + dir * .24f * (1 - k * k); yield return null; }
        }
        /// Bow shot or staff bolt.
        IEnumerator Loose(Vector3 dir, bool magic, System.Action land)
        {
            Pose(magic ? 3 : 4); for (float t = 0; t < .09f; t += Time.deltaTime) { Arm(dir, magic ? 95 : 0); sprite.transform.localPosition = bodyHome - dir * .06f * t / .09f; yield return null; } if (magic) Pose(1); land();
            for (float t = 0; t < .2f; t += Time.deltaTime) { Arm(dir, magic ? 5 : 0); sprite.transform.localPosition = bodyHome + dir * (magic ? .14f : -.12f) * (1 - t / .2f); yield return null; }
        }
        IEnumerator Flinch() { Pose(5); for (float t = 0; t < .2f; t += Time.deltaTime) { sprite.transform.localPosition = bodyHome + (Vector3)(Random.insideUnitCircle * .05f * (1 - t / .2f)); yield return null; } }

        void Update()
        {
            if (Game.I == null || M == null || body == null) return; bool pause = Combat.Paused; float dt = pause ? 0 : Time.deltaTime; swing -= dt; combo -= dt; riposte -= dt; dodgeWait -= dt; safe -= dt; flash -= dt;
            if (dodge > 0) { if (Time.frameCount % 3 == 0) Fx.Echo(body, new Color(.6f, .85f, 1, .4f), .22f); dodge -= dt; if (agent.isOnNavMesh) agent.Move(dodgeDir * 12.5f * dt); sprite.Velocity = dodgeDir * 8; }
            body.color = !Alive ? new Color(.45f, .45f, .55f) : flash > 0 ? new Color(1, .35f, .3f) : dodge > 0 ? new Color(.75f, .9f, 1) : riposte > 0 ? new Color(1.35f, 1.2f, .8f) : Color.white; sprite.Lying = !Alive; if (body.enabled == gone) body.enabled = !gone; float tilt = dodge > 0 ? .9f : 1; sprite.Shape = new Vector2(1 / tilt, tilt);
            if (!Leader) Follow(pause);
        }

        // ---------------------------------------------------------------- follower behaviour
        void Follow(bool pause)
        {
            var p = PlayerController.I; if (!agent.isOnNavMesh || !p) return; if (pause || !Alive || dodge > 0) { agent.isStopped = true; if (dodge <= 0) sprite.Velocity = Vector3.zero; return; }
            agent.isStopped = false; var lead = p.transform.position; float far = Vector3.Distance(lead, transform.position); bool cut = far > 2 && !agent.pathPending && agent.hasPath && agent.pathStatus != NavMeshPathStatus.PathComplete && !Zone.Reachable(transform.position, lead); if (far > 16 || cut) { if ((lost += Time.deltaTime) > .8f) { var b = -p.Hero.Facing; agent.Warp(p.Beside(new Vector2(b.x, b.z).normalized)); lost = 0; } } else lost = 0;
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
        static float shared;   // friends take turns with their great moves
        SkillDef Pick()
        {
            var low = Combat.Heroes.Where(h => h.Alive).Min(h => (float)h.M.hp / h.M.MaxHp); var art = M.Art; if (art != null && CanCast(art) && Time.time > shared && Random.value < .3f && (art.id != "kind" || low < .7f)) { shared = Time.time + 7; return art; } foreach (var s in M.Skills.Reverse()) { if (!CanCast(s)) continue; if (s.heal) { if (low < .5f) return s; continue; } if (s.buffDef > 0 && Combat.I.DefenceUp > 0 || s.buffAtk > 0 && Combat.I.AttackUp > 0) continue; if (M.sp < M.MaxSp * .55f || Random.value > .3f) continue; if (M.Def.id == "elise" && M.sp < M.MaxSp * .75f) continue; return s; }
            return null;
        }
    }
}
