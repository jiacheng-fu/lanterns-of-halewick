using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

namespace RPG
{
    /// Enemy that walks the map, chases, warns before it strikes and can have its guard broken.
    public partial class FieldEnemy : MonoBehaviour
    {
        public bool Straw; public Action<Hero, bool> Struck;   // a straw man: it stands still, swings when told to and never falls
        public Vector3? Post; public bool Sworn;   // a place it fights for: it comes back when the fight drifts away. The sworn never give up, the others do once you are well clear
        public EnemyDef def; public int hp, maxHp, shield; public float Radius { get; private set; } public float Tall { get; private set; } public bool Alive => hp > 0; public bool Broken => broken > 0; public bool Engaged { get; private set; } public bool Striking => acting;
        public Action Died; public readonly System.Collections.Generic.HashSet<Element> known = new System.Collections.Generic.HashSet<Element>(); public bool Boss => def.boss;
        NavMeshAgent agent; SpriteRenderer sr; Sprite[] moves; float drawn = -1, struck = -9, hurtAt = -9; Bounds? home; Vector3 spot, spriteHome; int braced; float broken, wait, flash, bob, baseScale, stagger; bool acting, fury, summoned; float lean, jolt; Vector3 aim; Coroutine act; static Material mat, great; int turn;

        Transform stretch;   // makes up for a steep camera
        public bool Hidden { get; private set; } public Vector3 Going => agent && agent.isOnNavMesh ? agent.velocity : Vector3.zero; int row = 2; float lift, flee, brooding; readonly System.Collections.Generic.List<FieldEnemy> young = new System.Collections.Generic.List<FieldEnemy>(); public string brood, bounty; public float Power = 1;
        public void Init(EnemyDef d, Bounds? area)
        {
            def = d; home = area; hp = maxHp = Rules.Health(d); shield = d.shield; Tall = d.height; Radius = Mathf.Clamp(Tall * .3f, .35f, 1.5f); spot = transform.position; agent = gameObject.AddComponent<NavMeshAgent>(); agent.radius = Mathf.Min(Radius, .8f); agent.height = 1.7f; agent.updateRotation = false; agent.speed = 1.5f; agent.acceleration = 30; agent.avoidancePriority = d.boss ? 10 : Random.Range(40, 60); agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
            var g = new GameObject("Sprite", typeof(SpriteRenderer)); stretch = new GameObject("Stretch").transform; stretch.SetParent(transform, false); g.transform.SetParent(stretch, false); sr = g.GetComponent<SpriteRenderer>(); sr.sprite = SpriteBank.Monster(d.sprite); if (d.walk == null) moves = SpriteBank.Moves(d.sprite); if (!mat) { mat = new Material(Shader.Find("RPG/SpriteLit")); mat.SetFloat("_Rim", .4f); great = new Material(mat); great.SetFloat("_Rim", .85f); great.SetFloat("_Fill", .4f); } sr.sharedMaterial = d.boss ? great : mat; sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; sr.receiveShadows = true; if (d.tint != default) sr.color = d.tint;
            baseScale = Tall / (sr.sprite.rect.height * d.fill / SpriteBank.PixelsPerUnit); g.transform.localScale = Vector3.one * baseScale; spriteHome = Vector3.up * ((d.flies ? .7f : 0) - d.foot * sr.sprite.rect.height / SpriteBank.PixelsPerUnit * baseScale); wait = Random.Range(0, 2f);
        }
        float Speed => (2.1f + def.spd * .13f) * (fury ? 1.3f : 1) * (def.boss ? .95f : 1) * Chilled * HollinDark.Pace(transform.position); bool Ranged => def.mag > def.atk; static IEnumerator Wait(float t) { while (t > 0) { if (!Combat.Paused) t -= Time.deltaTime; yield return null; } }

        void Update()
        {
            if (def == null) return; var cam = Camera.main; if (cam) { stretch.localScale = new Vector3(1, CameraRig.Tall(cam, transform.position), 1); float side = Vector3.Dot(aim, cam.transform.right) < 0 ? 1 : -1; sr.transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, Upright(lean) * side); } bool pause = Combat.Paused; if (!agent.isOnNavMesh) return; if (pause || !Alive) { agent.isStopped = true; return; }
            float dt = Time.deltaTime; Ail(dt); if (!Alive) return; bob += dt * (agent.velocity.magnitude * 1.6f + 1.5f); flash -= dt; stagger -= dt; jolt = Mathf.MoveTowards(jolt, 0, dt * 5); if (!acting) lean = Mathf.MoveTowards(lean, 0, dt * 120); sr.transform.localPosition = spriteHome + Vector3.up * lift + (cam ? cam.transform.right * Mathf.Sin(Time.time * 70) * jolt * .14f : Vector3.zero) + Vector3.up * (def.flies ? Mathf.Sin(bob * 1.6f) * .16f : Mathf.Abs(Mathf.Sin(bob * 1.8f)) * (agent.velocity.magnitude > .3f && moves == null && def.walk == null ? .12f : 0)) + Recoil(dt); float squash = moves != null || def.walk != null ? 1 : 1 + Mathf.Sin(bob * 1.8f) * .025f; if (!acting) sr.transform.localScale = new Vector3(baseScale / squash, baseScale * squash, baseScale);
            var normal = def.tint == default ? Color.white : def.tint; sr.color = flash > 0 ? new Color(2.2f, 2.2f, 2.2f) : Broken ? normal * new Color(.6f, .68f, 1.05f) : fury ? Color.Lerp(normal, new Color(1.3f, .6f, .5f), .35f + .2f * Mathf.Sin(Time.time * 8)) : cold > 0 ? normal * new Color(.72f, .9f, 1.15f) : normal; HollinDark.Look(sr, transform.position, Tall, dt);
            if (def.walk != null) sr.sprite = Walker(dt);
            if (moves != null) sr.sprite = Picture(dt);
            Aura(dt); Veiled();   // FieldPhases.cs, FieldOwn.cs
            if (def.trait == "Ember" && Random.value < dt * 7) Sparks.Emit(transform.position + Vector3.up * Random.Range(.2f, Tall), new Color(1, .5f, .15f), 1, .8f, .18f); else if (def.trait == "Storm" && Random.value < dt * 5) Sparks.Emit(transform.position + Vector3.up * Random.Range(.2f, Tall), new Color(.7f, .7f, 1), 1, 1.5f, .14f);
            if (Broken) { broken -= dt; agent.isStopped = true; if (Random.value < dt * 9) Sparks.Emit(transform.position + Vector3.up * (Tall + .1f) + Random.insideUnitSphere * .5f, new Color(1, .9f, .4f), 1, .5f, .16f); if (broken <= 0) { shield = def.shield; wait = .5f; if (Boss && Rules.Company > 0) { shield += Mathf.Min(++braced, 3) * Rules.Company; CombatHud.Say(transform.position + Vector3.up * Tall, "Guard up", new Color(.65f, .85f, 1)); } } return; }
            if (Straw || acting || stagger > 0) { agent.isStopped = true; return; }
            if (def.style == "thief") { Escape(dt); return; } if (Lured(dt)) return; if (brood != null && Engaged) Brood(dt);
            var hero = Combat.NearestHero(transform.position); float dist = hero ? Combat.Flat(hero.transform.position - transform.position).magnitude : 999; float sight = Boss ? 40 : Engaged ? 17 : 8.5f; bool outside = home.HasValue && !home.Value.Contains(new Vector3(transform.position.x, home.Value.center.y, transform.position.z)) && dist > 5;
            if (!Engaged && dist < sight && !outside && Mathf.Abs(hero.transform.position.y - transform.position.y) < 5) { Engaged = true; wait = Random.Range(.3f, .8f); if (!Boss) { CombatHud.Say(transform.position + Vector3.up * Tall, "!", new Color(1, .5f, .3f)); Sound.Cry(def.voice, .5f, .15f); foreach (var f in Combat.Foes) if (f && f != this && !f.Engaged && Vector3.Distance(f.transform.position, transform.position) < 6) f.Engaged = true; } }
            if (Engaged && !Sworn && (dist > sight + 3 || outside && !Boss && !Post.HasValue)) { Engaged = false; wait = 0; }
            agent.isStopped = false; wait -= dt;
            if (!Engaged) { agent.speed = 1.3f; if (agent.velocity.sqrMagnitude > .05f) Turn(agent.velocity); if (wait > 0) return; wait = Random.Range(2.5f, 6); if (def.rooted) return; var c = Random.insideUnitCircle * 6; if (hp < maxHp) hp = Mathf.Min(maxHp, hp + maxHp / 5); if (NavMesh.SamplePosition(spot + new Vector3(c.x, 0, c.y), out var h, 2, NavMesh.AllAreas)) agent.SetDestination(h.position); return; }
            if (Post.HasValue && !def.rooted && Combat.Flat(transform.position - Post.Value).magnitude > 12) { agent.speed = Speed * 1.3f; Turn(Post.Value - transform.position); Seek(Post.Value); return; }
            if (!hero) return; Turn(hero.transform.position - transform.position); float reach = Ranged ? 8.5f : Radius + 1.5f; agent.speed = Speed; var to = Combat.Flat(hero.transform.position - transform.position).normalized;
            bool walled = dist > Radius + .8f && !Combat.Clear(transform.position, hero.transform.position);   // a fence or a wall between: come round it rather than fight through it
            if (def.rooted) { agent.isStopped = true; reach = 9.5f; } else if (walled) Seek(hero.transform.position); else if (def.style == "orbit" && dist < 6 && wait > 0) { agent.speed = Speed * .8f; var o = hero.transform.position - Quaternion.Euler(0, (GetInstanceID() & 1) == 0 ? 38 : -38, 0) * to * 3.6f; Seek(o); } else if (dist > reach) Seek(hero.transform.position - to * reach * .75f); else if (Ranged && dist < 4 && !Boss) Seek(transform.position - to * 3); else agent.ResetPath();
            bool turnFree = Boss || Combat.Foes.Count(f => f && f.acting) < 2; if (wait <= 0 && turnFree && (!walled || Boss || dist < 2.2f) && dist < (Boss ? 13 : def.style == "leap" || def.style == "burrow" ? 7.5f : def.style == "orbit" ? 5 : Keen(dist) ? 7.5f : reach + .8f)) act = StartCoroutine(Boss ? BossMove(hero) : Move(hero));
        }
        /// Asks for a way only when the last answer is in and out of date. Asking every frame starts a long search over and over, and nobody moves.
        void Seek(Vector3 p) { if (!agent.pathPending && (!agent.hasPath || (agent.destination - p).sqrMagnitude > .1f)) agent.SetDestination(p); }
        /// One slow, honest swing, for practice.
        public void Swing(Vector3 d, float len, float time, Action<GroundMark> land) { aim = d; act = StartCoroutine(One()); IEnumerator One() { acting = true; GroundMark m = null; m = GroundMark.Line(transform.position, d, len, 1.7f, time, this, () => { land(m); Claw(d, len * .6f, 1.2f, Color.white); Sound.Any("swing", 3, .5f); }); yield return Windup(time); yield return Wait(.2f); acting = false; } }
        /// A blow from somebody who is not in the party. It helps a little and never finishes the job.
        public void Nick(int n) { if (!Alive || Boss) return; hp = Mathf.Max(1, hp - n); flash = .08f; jolt = 1; }
        void Turn(Vector3 d)
        {
            var cam = Camera.main; if (cam && def.walk != null) { float x = Vector3.Dot(d, cam.transform.right); var ahead = cam.transform.forward; ahead.y = 0; float y = Vector3.Dot(d, ahead.normalized); row = Mathf.Abs(x) > Mathf.Abs(y) * 1.05f ? x > 0 ? 1 : 3 : y > 0 ? 0 : 2; return; }
            if (cam && Mathf.Abs(Vector3.Dot(d.normalized, cam.transform.right)) > .15f) sr.flipX = Vector3.Dot(d, cam.transform.right) < 0 != def.facesLeft;
        }

        // ---------------------------------------------------------------- attacks
        float snarled = -9, yelped = -9; bool Voiced => def.voice != null && def.voice.StartsWith("v_");
        IEnumerator Windup(float t) { if (Voiced && Time.time - snarled > 2.2f) { snarled = Time.time + Random.value; Sound.Cry(def.voice, Boss ? .7f : .42f, .08f, 1, "bite"); } for (float e = 0; e < t;) { if (!Combat.Paused) e += Time.deltaTime; float k = e / t; drawn = k; lean = Mathf.Lerp(0, moves == null ? -13 : -7, k * 1.6f); jolt = Mathf.Max(jolt, k * .35f); if (moves == null && def.walk == null) sr.transform.localScale = new Vector3(baseScale * (1 + .12f * k), baseScale * (1 - .1f * k), baseScale); yield return null; } drawn = -1; struck = Time.time; sr.transform.localScale = Vector3.one * baseScale; }
        void Land(GroundMark m, float power) { bool bit = false; foreach (var h in Combat.Heroes.ToList()) if (h && h.Alive && m.Covers(h.transform.position)) { h.Hurt(Rules.FoeHit(def, h.M, power * Power, Combat.I.Shelter), transform.position); bit = true; } if (bit && def.trait == "Bloodfed") Mend(maxHp / 14); if (def.trait == "Ember") Hazard.Leave(m.At, 1.5f, 3, def, .3f, new Color(1, .45f, .15f)); }
        void Mend(int n) { if (!Alive) return; hp = Mathf.Min(maxHp, hp + n); CombatHud.Number(transform.position + Vector3.up * Tall, n, new Color(.6f, 1, .5f), .8f, "+"); Fx.Play("heal", transform.position, .8f, new Color(.8f, 1, .7f, .8f), 0, false, false, 16); }
        void Shoot(Vector3 dir, float power, Color c, float speed = 8.5f) { var from = transform.position; Projectile.Fire(transform.position + dir.normalized * Radius, dir, speed, 16, .42f, c, false, false, null, h => h.Hurt(Rules.FoeHit(def, h.M, power * Power, Combat.I.Shelter), from)); }   // the shot may land after its owner has fallen
        IEnumerator Dash(Vector3 dir, float len, float time) { lean = 17; rushed = Time.time + time; Fx.Play("dust", transform.position + Vector3.up * .15f, Mathf.Clamp(Radius * 1.3f, .6f, 1.6f), null, 0, false, false, 16); for (float t = 0; t < time;) { if (!Combat.Paused) { t += Time.deltaTime; if (agent.isOnNavMesh && !def.rooted) agent.Move(dir * len / time * Time.deltaTime); } yield return null; } }

        IEnumerator Move(Hero hero)
        {
            acting = true; agent.ResetPath(); var d = Combat.Flat(hero.transform.position - transform.position).normalized; aim = d; float far = Combat.Flat(hero.transform.position - transform.position).magnitude;
            if (def.trait == "Storm" && Random.value < .4f || Special(far)) { yield return def.trait == "Storm" && Random.value < .5f ? Forks(hero) : Trick(hero, d); yield return Wait(.25f); acting = false; wait = Random.Range(1f, 2) * (def.trait == "Swift" ? .55f : 1); yield break; }
            bool sp = def.special != null && (Random.value < .3f || Keen(far)); eager = Random.value < .22f; var shot = def.shot == default ? new Color(.7f, .4f, 1) : def.shot; if (sp) CombatHud.Say(transform.position + Vector3.up * Tall, def.special, new Color(1, .8f, .6f));
            if (sp && Kind != null && !(def.rooted && far > Radius + 2.4f)) { yield return Named(Kind, hero, d, far); yield return Wait(.25f); acting = false; wait = Random.Range(1.2f, 2.2f) * (Settings.Challenge.Value == 2 ? .7f : 1) * (def.trait == "Swift" ? .55f : 1); yield break; }
            if (def.rooted && Ranged == false && far > Radius + 2.4f) { yield return Windup(.6f); if (hero) d = Combat.Flat(hero.transform.position - transform.position).normalized; Sound.Play("magic", .5f); for (int i = -1; i < 2; i++) Shoot(Quaternion.Euler(0, i * 16, 0) * d, .8f, shot, 7.5f); }
            else if (sp && def.specialAll) { var at = Ranged ? hero.transform.position : transform.position; GroundMark m = null; m = GroundMark.Circle(at, 2.8f, 1, this, () => { Land(m, def.specialPower); Fx.Play("darkburst", m.At + Vector3.up * .7f, 1.7f, Color.Lerp(Color.white, shot, .6f), 0, false, false, 16); Combat.Burst(m.At + Vector3.up * .4f, shot, 14, 4, .26f); Sound.Play("magic", .5f); }); yield return Windup(1); }
            else if (Ranged) { yield return Windup(.6f); if (hero) d = Combat.Flat(hero.transform.position - transform.position).normalized; Sound.Play("magic", .5f); int n = sp ? 3 : 1; for (int i = 0; i < n; i++) Shoot(Quaternion.Euler(0, (i - (n - 1) / 2f) * 22, 0) * d, sp ? def.specialPower * .8f : 1, shot); }
            else { float len = sp ? 5.5f : Radius + 2, w = sp ? 1.6f : 1.5f, t = sp ? .8f : .55f; GroundMark m = null; m = GroundMark.Line(transform.position, d, len, w, t, this, () => { Land(m, sp ? def.specialPower : 1); Claw(d, len * .55f, sp ? 1.5f : 1.1f, shot); Sound.Any("swing", 3, .5f); }); yield return Windup(t); yield return Dash(d, len * .55f, .14f); }
            yield return Wait(.25f); acting = false; wait = Random.Range(1f, 2f) * (Settings.Challenge.Value == 2 ? .7f : 1) * (def.trait == "Swift" ? .55f : 1);
        }
        IEnumerator BossMove(Hero hero)
        {
            acting = true; agent.ResetPath(); fury = hp < maxHp * .35f; float q = fury ? .75f : 1; var shot = def.shot == default ? new Color(1, .35f, .3f) : def.shot; turn++;
            if (fury && !summoned && def.summon != null) { summoned = true; CombatHud.Say(transform.position + Vector3.up * Tall, "Calls for help!", new Color(1, .7f, .4f)); Sound.Cry(def.voice, 1); yield return Windup(.8f); for (int i = 0; i < (Game.I.State.party.Count > 2 ? 2 : 1); i++) { var a = Combat.Spawn(def.summon, transform.position + Quaternion.Euler(0, i * 180, 0) * Vector3.right * 4, null); if (a) a.Engaged = true; } acting = false; wait = 1; yield break; }
            if (Next(hero, q) is IEnumerator own) { yield return own; acting = false; wait = Mathf.Max(.3f, Random.Range(.7f, 1.3f) * q + Rules.Breath); yield break; }   // FieldPhases.cs
            if (!halfway && (turn % 4 == 2 || def.id == "douter" && turn % 4 == 0) && Signed.Contains(def.id)) { yield return Signature(hero, q); acting = false; wait = Mathf.Max(.3f, Random.Range(.7f, 1.3f) * q + Rules.Breath); yield break; }
            var d = Combat.Flat(hero.transform.position - transform.position).normalized; aim = d; float dist = Combat.Flat(hero.transform.position - transform.position).magnitude; int k = Plain(dist);
            switch (k)
            {
                case 0:   // signature: a storm of falling marks
                    CombatHud.Say(transform.position + Vector3.up * Tall, def.special, new Color(1, .8f, .5f)); Sound.Play("spell", .8f); int n = fury ? 9 : 6; for (int i = 0; i < n; i++) { var aim = Combat.NearestHero(transform.position); if (!aim) break; var at = aim.transform.position + (i % 3 == 0 ? Vector3.zero : new Vector3(Random.Range(-4.5f, 4.5f), 0, Random.Range(-4.5f, 4.5f))); if (NavMesh.SamplePosition(at, out var nh, 2, NavMesh.AllAreas)) at = nh.position; GroundMark m = null; m = GroundMark.Circle(at, 1.9f, 1.05f * q, this, () => { Land(m, def.specialPower); Splash(m.At, .8f, 1.25f, 17); Combat.Burst(m.At + Vector3.up * .5f, shot, 16, 6, .28f); CameraRig.Kick(.2f); Sound.Any("hit", 3, .5f); }); yield return Windup(.24f * q); } yield return Wait(1f * q); break;
                case 1:   // ground slam around itself
                    { GroundMark m = null; float r = Radius + 3.2f; m = GroundMark.Circle(transform.position, r, 1 * q, this, () => { Land(m, 1.2f); lean = 0; for (int i = 0; i < 9; i++) Fx.Play("dust", m.At + Quaternion.Euler(0, i * 40, 0) * Vector3.forward * r * .75f + Vector3.up * .3f, 1.3f, null, 0, false, false, 13); for (int i = 0; i < 20; i++) Sparks.Emit(m.At + Quaternion.Euler(0, i * 18, 0) * Vector3.forward * r * .8f + Vector3.up * .3f, new Color(.85f, .7f, .5f), 2, 4, .3f); CameraRig.Kick(.5f); Sound.Play("m_giant", .6f); }); yield return Windup(1 * q); break; }
                case 2:   // fan of shots
                    yield return Windup(.6f * q); for (int w = 0; w < (fury ? 3 : 2); w++) { if (hero) d = Combat.Flat(hero.transform.position - transform.position).normalized; for (int i = -2; i <= 2; i++) Shoot(Quaternion.Euler(0, i * 17 + w * 8, 0) * d, .75f, shot, 8); Sound.Play("magic", .6f); yield return Wait(.45f * q); } break;
                case 3:   // charge
                    { float len = Mathf.Clamp(dist + 3, 6, 12); GroundMark m = null; m = GroundMark.Line(transform.position, d, len, Radius * 2 + .6f, .85f * q, this, () => { Land(m, 1.25f); CameraRig.Kick(.3f); }); yield return Windup(.85f * q); Sound.Cry(def.voice, .8f, .05f, 1, "bite"); snarled = Time.time; yield return Dash(d, len * .8f, .28f); break; }
                default:  // quick double swipe
                    for (int i = 0; i < 2; i++) { hero = Combat.NearestHero(transform.position); if (!hero) break; d = Combat.Flat(hero.transform.position - transform.position).normalized; aim = d; GroundMark m = null; m = GroundMark.Line(transform.position, d, Radius + 3.4f, 2.6f, .5f * q, this, () => { Land(m, .9f); Claw(aim, Radius + 1.4f, 1.9f, shot); Sound.Any("swing", 3, .6f); }); yield return Windup(.5f * q); yield return Dash(d, 1.6f, .12f); } break;
            }
            yield return Wait(.35f); acting = false; wait = Mathf.Max(.3f, Random.Range(.7f, 1.5f) * q + Rules.Breath);
        }

        // ---------------------------------------------------------------- taking damage
        public void Hit(int n, Element el, bool weak, Vector3 push, bool heavy, Hero by)
        {
            if (!Alive || Hidden || Meek) return; n = HollinDark.Soak(transform.position, Tall, n); if (ward != 1) n = Mathf.Max(1, Mathf.RoundToInt(n * ward)); n = Bark(n); if (def.style == "guard" && !Broken && !weak && !acting && stagger <= 0) { n = Mathf.Max(1, n / 4); push *= .3f; CombatHud.Say(transform.position + Vector3.up * Tall * .6f, "Blocked", new Color(.75f, .82f, .95f), .75f); if (by && by.Leader) Lesson.Want("blocked"); Fx.Play("ward", transform.position, .55f, new Color(1, 1, 1, .7f), 0, false, false, 22); }   // strike as it swings, or with what it is weak to
            Engaged = !Straw; hurtAt = Time.time; hp = Straw ? Mathf.Max(maxHp / 3, hp - n) : Mathf.Max(0, hp - n); Struck?.Invoke(by, Broken); flash = .07f; jolt = heavy ? .6f : .25f; Flung(push, heavy); if (!acting) { aim = push.sqrMagnitude > .001f ? -push.normalized : aim; lean = heavy ? -16 : -8; } if (weak) { known.Add(el); if (!Straw) Lesson.Want("break"); } if (by && !by.Leader) CombatHud.Sum(this, transform.position + Vector3.up * (Tall * .6f), n, Broken ? new Color(1, .75f, .3f) : weak ? UI.Gold : Color.white); else CombatHud.Number(transform.position + Vector3.up * (Tall * .75f + .3f) - (Boss && Camera.main ? Camera.main.transform.right * Mathf.Min(1.6f, Tall * .4f) : Vector3.zero), n, Broken ? new Color(1, .75f, .3f) : weak ? UI.Gold : Color.white, (weak || Broken ? 1.25f : 1) * (by && by.Leader ? 1 : .75f)); if (by && by.Plain) Sound.Any(by.Blow, 2, by.Leader ? .75f : .4f); else Sound.Any("hit", 3, by && by.Leader ? .55f : .3f); if (hp > 0 && Voiced && Time.time - yelped > (heavy ? .7f : 1.6f)) { yelped = Time.time + Random.value * .5f; Sound.Cry(def.voice, .42f, .09f, 1, "hurt"); } Combat.Burst(transform.position + Vector3.up * Tall * .5f, Hero.Tint(el), heavy ? 14 : 7, heavy ? 6 : 4, .16f);
            if (weak && !Broken && shield > 0 && --shield == 0) Break(); if (agent.isOnNavMesh && !Boss && !def.rooted && !Straw) agent.Move(push * (Broken ? 1.4f : 1)); if (!Boss && heavy && !acting) stagger = Mathf.Max(stagger, .3f); if (heavy && by && by.Leader) { Combat.I.HitStop(.05f); CameraRig.Kick(.12f); }
            if (!Alive) Die();
        }
        /// The marks of a claw, blade or bite across the place that is struck.
        void Claw(Vector3 d, float at, float size, Color c) => Fx.Play("claw", transform.position + d * at + Vector3.up * .8f, size * .78f, Color.Lerp(new Color(1, .86f, .7f), c, .35f), Fx.Angle(d) + (Random.value < .5f ? 5 : -95), false, false, 17);
        void Break() { drawn = -1; broken = Boss ? 5 : 4; if (act != null) StopCoroutine(act); acting = false; lift = 0; if (Hidden) Up(); sr.transform.localScale = Vector3.one * baseScale; Sound.Play("break", 1); CombatHud.Say(transform.position + Vector3.up * (Tall + .4f), "BREAK!", new Color(1, .85f, .3f), 1.6f); Combat.Burst(transform.position + Vector3.up * Tall * .6f, new Color(.6f, .8f, 1), 34, 7, .24f); Combat.I.HitStop(.12f); CameraRig.Kick(.35f); }
        void Die()
        {
            StopAllCoroutines(); acting = false; Combat.I.Kills++; var s = Game.I.State; int gold = Mathf.RoundToInt(def.gold * (s.Has("fortune") ? 1.4f : 1)), xp = Mathf.RoundToInt(def.xp * (s.Has("wisdom") ? 1.25f : 1)); s.gold += gold; if (bounty != null) s.Count("wanted_" + bounty, 1); s.Count("kill_" + def.id, 1); Sound.Cry(def.voice, .5f, .1f, 1, "die"); Sound.Play("coin", .35f); CombatHud.Say(transform.position + Vector3.up * .8f, $"+{xp} XP  +{gold} gold", new Color(.75f, .9f, 1), .9f); Combat.Burst(transform.position + Vector3.up * Tall * .5f, new Color(.75f, .6f, 1), Boss ? 90 : 26, Boss ? 9 : 5, .26f);
            foreach (var m in s.party) { int up = m.GainXp(xp); if (up > 0) { m.Clamp(); /* Cheer notices the new level and shows it */ } }
            s.Advance(Goal.Kill, def.id); if (def.drop != null && Random.value <= def.dropChance * (s.Has("fortune") ? 1.5f : 1)) { if (def.drop == "oldmap") Cache.Map(); else { s.Add(def.drop); UI.Toast("Found " + GameData.Items[def.drop].name, def.drop); } } if (def.champ && Random.value < .3f) Cache.Map(); foreach (var c in s.contracts) if (string.IsNullOrEmpty(c.name) ? c.foe == def.id && s.Tally("kill_" + c.foe) - c.start <= c.need : bounty == c.id && s.Tally("wanted_" + c.id) <= c.need) UI.Toast(s.Progress(c) >= c.need ? "Contract done. Any notice board will pay you." : $"Contract: {s.Progress(c)} of {c.need}", "t_quests"); if (!def.small && (def.split || def.trait == "Splitting")) Split();
            if (Boss) { Combat.I.HitStop(.35f); CameraRig.Kick(.8f); foreach (var f in Combat.Foes.ToList()) if (f && f != this && f.Alive && Vector3.Distance(f.transform.position, transform.position) < 30) f.Fade(); } Died?.Invoke(); GameState.Notify(); Fade();
        }
        /// Blew itself up: it still counts for quests and notices, but leaves nothing behind.
        protected void Blown() { var s = Game.I.State; if (bounty != null) s.Count("wanted_" + bounty, 1); s.Count("kill_" + def.id, 1); s.Advance(Goal.Kill, def.id); GameState.Notify(); }
        public void Fade() { hp = 0; if (moves == null && def.walk == null) Fx.Play("darkburst", transform.position + Vector3.up * Tall * .45f, Mathf.Clamp(Tall * .55f, .7f, 3), new Color(1, 1, 1, .9f), 0, false, false, 15); StopAllCoroutines(); StartCoroutine(Vanish()); }
        IEnumerator Vanish() { if (moves != null || def.walk != null) { yield return Fall(); yield break; } float len = Boss ? 1.4f : .4f; for (float t = 0; t < len; t += Time.deltaTime) { float k = t / len; sr.color = new Color(1.6f, 1.2f, 1.8f); sr.transform.localScale = new Vector3(baseScale * (1 - k), baseScale * (1 + k * .4f), 1); if (Boss && Random.value < .4f) Combat.Burst(transform.position + Vector3.up * Random.Range(0, Tall), new Color(1, .8f, .5f), 6, 5, .25f); yield return null; } Destroy(gameObject); }
        void OnDestroy() => Combat.Foes.Remove(this);
    }
}
