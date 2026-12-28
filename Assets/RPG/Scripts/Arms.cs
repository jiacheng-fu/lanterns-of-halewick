using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// How each family of weapons moves: its plain attacks, the heavy blow you gather by holding the button, and the quick one straight out of a roll. The numbers stand in Armoury.cs.
    public partial class Hero
    {
        public Family Kin => Armoury.Of(M);
        /// How fast one walks while striking or gathering.
        public float Pace => winding ? Kin.draw : Kin.pace;
        /// How far a shot is aimed.
        public float Span => Kin.old ? 13.5f : Kin.reach + 1;
        /// Where to stand for hitting somebody, for the automatic player.
        public float Stand(FieldEnemy f) => Kin.melee ? f.Radius + Kin.stand + .25f : Kin.arm == Arms.Knives ? f.Radius + 4.2f : Kin.arm == Arms.Wand ? 6.5f : 8;
        public bool Winding => winding; public bool Full => winding && wind >= Need; float Need => Kin.wind * M.Tempo;
        string Knack => M == null || string.IsNullOrEmpty(M.weapon) ? null : GameData.Items[M.weapon].knack;
        float Edge => Kin.edge + (Knack == "crit" ? .1f : 0); bool Steady => winding && Kin.arm == Arms.Great;

        bool winding, auto, was, twice, slight; float wind, rolled, want, pressed = -9, blow, owed, slide, sinceHit, burn; int fury; float other = float.NaN; Vector3 turn; FieldEnemy mark; SpriteRenderer second; Renderer glow; Fx halo;
        /// Holds the attack button down in tests.
        public static bool TestHold;

        // ---------------------------------------------------------------- the button
        /// Told every frame whether the attack button is down. A tap swings, holding on gathers a heavy blow, letting go lands it.
        public void Press(bool down, Vector3 dir, FieldEnemy at)
        {
            down |= TestHold; bool fresh = down && !was; was = down; if (fresh) { twice = Time.time - pressed < .45f; pressed = Time.time; want = .32f; } want -= Time.deltaTime;
            if (winding) { if (auto) return; turn = dir; mark = at; if (!down) Loosen(); return; } bool keep = Armoury.Holding.Value == 1 && !twice, free = swing <= 0 && dodge <= 0;
            if (want > 0 || down && keep) { if (free) { want = 0; Game.I.State.Count("did_swing", 1); Attack(dir, at); } return; }
            if (down && free && Alive && !Combat.Paused && Time.time - pressed > .2f) { turn = dir; mark = at; auto = false; Begin(Gather(dir)); }
        }
        void Loosen() { bool full = Full; var d = turn; var at = mark; winding = false; if (full) Heavy(d, at); else Attack(d, at); }
        Vector3 Toward(Vector3 dir, FieldEnemy at, float speed = 24) { if (dir.sqrMagnitude < .01f) dir = Facing; if (Kin.melee) return Aim(dir, Kin.reach + 1.4f, 80); if (!at || !at.Alive || at.Hidden) at = Auto(Span); return at ? At(at, speed) : dir.normalized; }
        /// The weapon drawn back, a ring growing round the feet, and a flash when it is ready.
        /// Whether the last blow was struck with the weapon itself and not with a skill.
        public bool Plain { get; private set; } public string Blow => "w_" + Kin.id + "_hit";
        /// The sound of this weapon: swing, heavy, dash (out of a roll) or gather. Friends are a little quieter than you are.
        void Tune(string what, float vol = 1, float pitch = 1, int of = 0) => Sound.Play("w_" + Kin.id + "_" + what + (of > 0 ? Random.Range(1, of + 1).ToString() : ""), Leader ? vol : vol * .6f, .05f, pitch);
        IEnumerator Gather(Vector3 dir)
        {
            var k = Kin; winding = true; wind = 0; dir = Toward(dir, mark); bool told = false; float again = 0; if (Leader) Tune("gather", .9f); int pose = k.arm == Arms.Bow || k.arm == Arms.Cross ? 4 : k.magic && !k.melee ? 8 : k.arm == Arms.Spear ? 7 : 0;
            while (winding)
            {
                if (!Combat.Paused) wind += Time.deltaTime; float f = Mathf.Clamp01(wind / Need); if ((again -= Time.deltaTime) <= 0) { again = .08f; dir = Toward(turn, mark); Look(dir); sprite.Face(dir); if (f < 1) Sparks.Emit(Tip(dir) + Random.insideUnitSphere * .7f, Gild, 1, .3f, .12f, .25f); }
                float shake = (f < 1 ? .012f : .022f) * Mathf.Sin(Time.time * 70); Pose(pose); slide = -.32f * f; other = k.arm == Arms.Axes ? 150 : float.NaN; bool point = k.arm == Arms.Spear || k.arm == Arms.Bow || k.arm == Arms.Cross; Arm(dir, point ? 0 : k.arm == Arms.Great ? 165 : k.arm == Arms.Censer ? Time.time * 700 % 360 : k.magic && !k.melee ? 90 : 135, point); sprite.transform.localPosition = bodyHome - dir * .14f * f + new Vector3(shake, 0, 0);
                if (!told && f >= 1) { told = true; if (Leader) Sound.Play("ready", .5f); Fx.Play("hit", Tip(dir), .9f, Gild, 45, false, false, 22); }
                yield return null;
            }
        }
        /// Everything here that goes on from frame to frame.
        void LateUpdate()
        {
            if (Game.I == null || M == null || !body) return; bool pause = Combat.Paused; float dt = pause ? 0 : Time.deltaTime; rolled -= dt; if ((sinceHit += dt) > 2) fury = 0;
            if (winding && !Alive) { winding = false; Rest(); }
            if (winding)
            {
                combo = .75f; float f = Mathf.Clamp01(wind / Need); if (flash <= 0) body.color = Color.Lerp(Color.white, new Color(1.4f, 1.25f, .85f), f < 1 ? f * .45f : .55f + .35f * Mathf.Sin(Time.time * 16)); if (auto && f >= 1) Loosen();
                if (!glow) { glow = GroundMark.Disc(transform, Gild); glow.transform.localPosition = Vector3.up * .1f; } if (!glow.enabled || wind <= dt * 2) glow.transform.rotation = Quaternion.FromToRotation(Vector3.up, Slope()) * Quaternion.Euler(90, 0, 0); glow.enabled = Leader && winding; glow.transform.localScale = Vector3.one * Mathf.Lerp(.5f, 2.3f, f * (2 - f)); glow.material.color = new Color(1, .8f, .35f, f < 1 ? .2f + .18f * f : .48f + .16f * Mathf.Sin(Time.time * 16));
            }
            else if (glow && glow.enabled) glow.enabled = false;
            Aura(dt);
        }

        // ---------------------------------------------------------------- what a blow does
        /// SP for a plain hit. The new weapons get it by the weight of the blow, so quick and slow ones fill the bar alike.
        int Gain(bool heavy, SkillDef s) { if (s != null || Kin.old) return heavy ? 2 : 1; owed += blow * 1.45f; int n = (int)owed; owed -= n; return n; }
        /// One hit. A chip of the guard comes on top for heavy blows; light ones are the extra knives and chops that do not count against it.
        void Smite(FieldEnemy f, float power, Vector3 push, bool heavy, int chip = 0, bool light = false)
        {
            if (!f || !f.Alive || M == null) return; var k = Kin; string nack = Knack; var el = WeaponElement; bool weak = f.def.weak.Contains(el); if (nack == "breaker" && f.Broken) power *= 1.2f; if (chip > 0) f.Bare(); if (k.arm == Arms.Great && weak && chip == 0) chip = 2; blow = power; slight = light; int was = f.hp; Strike(f, power, el, k.magic, push, heavy); slight = false; sinceHit = 0; if (!f || !Leader) chip = 0; if (weak) chip--; while (chip-- > 0) f.Chip();
            if (nack == "drink" && was > f.hp) M.hp = Mathf.Min(M.MaxHp, M.hp + Mathf.Max(1, Mathf.RoundToInt((was - f.hp) * .04f))); if (!f || !f.Alive) return; if (nack == "chill") f.Chill(1.5f);
        }
        void Mend(float part, float near = 99) { foreach (var h in Combat.Heroes) if (h && h.Alive && h.M.hp < h.M.MaxHp && Combat.Flat(h.transform.position - transform.position).magnitude < near) { h.M.hp = Mathf.Min(h.M.MaxHp, h.M.hp + Mathf.Max(1, Mathf.RoundToInt(h.M.MaxHp * part * (Leader ? 1 : .5f)))); Combat.Burst(h.transform.position + Vector3.up * .7f, new Color(.55f, 1, .6f), 3, 1, .1f); } }
        /// Everyone in front, within so many degrees to either side.
        int Wedge(Vector3 dir, float reach, float half, float power, float push, bool heavy, int chip = 0, bool light = false)
        { int n = 0; reach += M.Perk("reach"); foreach (var f in Combat.Foes.ToArray()) { if (!f || !f.Alive || f.Hidden) continue; var d = Combat.Flat(f.transform.position - transform.position); if (d.magnitude - f.Radius > reach || d.magnitude > f.Radius + .4f && Vector3.Angle(d, dir) > half) continue; n++; Smite(f, power, (half > 170 ? d.normalized : dir) * push, heavy, chip, light); } return n; }
        /// Everyone along a line. The far end of it is the point, which hurts more.
        int Lane(Vector3 dir, float length, float half, float power, float push, bool heavy, int chip = 0)
        { int n = 0; length += M.Perk("reach"); foreach (var f in Combat.Foes.ToArray()) { if (!f || !f.Alive || f.Hidden) continue; var d = Combat.Flat(f.transform.position - transform.position); float along = Vector3.Dot(d, dir); if (along < -.2f || along - f.Radius > length || (d - dir * along).magnitude > half + f.Radius) continue; n++; Smite(f, power * (along - f.Radius > length * .52f ? 1.18f : 1), dir * push, heavy, chip); } return n; }
        /// A page going off under a foe.
        void Page(Vector3 at, float r, float power, float push, bool heavy, int chip = 0)
        {
            var el = WeaponElement; float k = r / 1.6f; Combat.Burst(at + Vector3.up * .5f, Tint(el), heavy ? 22 : 10, 5, .2f); if (el == Element.Fire) Fx.Play("fireburst", at + Vector3.up * .7f * k, k, null, 0, false, false, 18); else if (el == Element.Ice) for (int i = 0; i < (heavy ? 7 : 3); i++) Fx.Play("icespike", Ground(at + Quaternion.Euler(0, i * (heavy ? 60 : 120) + 30, 0) * Vector3.forward * (heavy && i == 6 ? 0 : r * .55f)), Random.Range(.55f, .8f), null, 0, false, false, 14, i * .02f); else Fx.Play("pillar", at, k * .95f, null, 0, false, false, 16);
            Sound.Any("w_tome_hit", 2, (heavy ? 1 : .7f) * (Leader ? 1 : .6f)); bool any = false; foreach (var f in Near(at, r)) { any = true; Smite(f, power, Combat.Flat(f.transform.position - at).normalized * push, heavy, chip); } if (any && Knack == "mend") Mend(.012f); if (heavy && Leader) CameraRig.Kick(.3f);
        }
        void Shot(Vector3 dir, string art, float speed, float range, float radius, Color c, float power, float push, bool heavy, bool through, float size, int chip = 0, bool light = false, float spread = 0)
        { var d = Quaternion.Euler(0, spread, 0) * dir; bool pull = Knack == "pull"; Projectile.Fire(transform.position + d * .5f, d, speed, range, radius, c, true, true, f => { if (this) Smite(f, power, pull ? -d * (push + .6f) : d * push, heavy, chip, light); }, null, through, art, size); }
        /// A bell stuns whoever is close, but the same foe not again and again.
        void Toll(float r, float power, float hold, bool great)
        {
            var at = transform.position; if (great) Tune("heavy", 1); else Tune("heavy", .6f, 1.5f); Fx.Play("toll", at + Vector3.up * .12f, r / 2.95f, null, 0, false, true, great ? 13 : 16); Ring(at, r * .62f, new Color(1, .84f, .5f, .8f), 14); if (Leader) CameraRig.Kick(great ? .3f : .12f); if (Knack == "stun") hold *= 2;
            foreach (var f in Near(at, r)) { Smite(f, power, Combat.Flat(f.transform.position - at).normalized * (great ? 1.1f : .4f), great, great ? 1 : 0); if (f && f.Alive && (great || Time.time > f.tolled)) { f.tolled = Time.time + 4.5f; if (f.Hold(hold)) Fx.Play("spin", f.transform.position + Vector3.up * f.Tall * .95f, .26f, Gild, 0, false, false, 14); } } if (Knack == "mend") Mend(great ? .05f : .025f, 7);
        }
        static readonly Color Halo = new Color(1, .84f, .5f, .42f); const float Warm = 2.7f;
        /// The light that goes with a censer: only in a fight, and only as long as it is in somebody's hand.
        void Aura(float dt)
        {
            bool on = Kin.arm == Arms.Censer && Alive && Combat.I && Combat.I.Active && !gone; if (!on) { if (halo) Destroy(halo.gameObject); return; }
            if (!halo) { halo = Circle(); burn = .5f; } if ((burn -= dt) > 0 || dt <= 0) return; burn = .8f; if (halo) Destroy(halo.gameObject); halo = Circle(); Embers(transform.position, Warm, .14f, .006f);
        }
        /// Laid anew with every beat, so that it follows the lie of the land. One turn of the picture is exactly one beat.
        Fx Circle() => Fx.Play("halo", transform.position + Vector3.up * .13f, Warm / 3.75f, Leader ? Halo : new Color(1, .84f, .5f, .22f), 0, false, true, 5, 0, transform, true);
        /// Which way the ground leans here.
        Vector3 Slope() { float H(float x, float z) => Ground(transform.position + new Vector3(x, 0, z)).y; return new Vector3(H(-.9f, 0) - H(.9f, 0), 1.8f, H(0, -.9f) - H(0, .9f)).normalized; }
        void Embers(Vector3 at, float r, float power, float mend)
        {
            foreach (var f in Near(at, r)) { if (f.Straw && !f.Engaged && !Leader) continue; var el = WeaponElement; bool weak = f.def.weak.Contains(el); int n = Rules.HeroHit(M, f, power * Share * Worth(f, el, false, null), true, Combat.I.Might + Member.Shared("party_might"), weak); if (Knack == "drink") M.hp = Mathf.Min(M.MaxHp, M.hp + Mathf.Max(1, Mathf.RoundToInt(n * .04f))); f.Singe(n, weak, this); Fx.Play("incense", f.transform.position + Vector3.up * .6f, .55f, null, 0, false, false, 14); }
            foreach (var h in Combat.Heroes) if (h && h.Alive && h.M.hp < h.M.MaxHp && Combat.Flat(h.transform.position - at).magnitude < r) { h.M.hp = Mathf.Min(h.M.MaxHp, h.M.hp + Mathf.Max(1, Mathf.RoundToInt(h.M.MaxHp * mend * (Leader ? 1 : .5f)))); Sparks.Emit(h.transform.position + Vector3.up * .8f, new Color(.6f, 1, .6f), 2, .8f, .1f, .5f); }
        }

        // ---------------------------------------------------------------- plain attacks
        /// Takes over from Attack: the quick blow out of a roll for everybody, and the whole chain for the new families. Friends gather a heavy blow by themselves now and then.
        bool Own(Vector3 dir, FieldEnemy at)
        {
            var k = Kin; if ((!Leader || Combat.Bot) && Random.value < .12f && !TestHold) { var foe = Combat.Nearest(transform.position, k.melee ? k.reach : k.shoot); if (foe && (foe.Broken || Random.value < .6f)) { turn = dir; mark = at; auto = true; Begin(Gather(dir)); return true; } }
            if (rolled > 0) { rolled = 0; if (!k.melee || Combat.Nearest(transform.position, k.reach + 3)) { dir = Toward(dir, at); Look(dir); sprite.Face(dir); step = 1 % k.time.Length; Sudden(k, dir, at); combo = swing + .45f; return true; } }
            if (k.old) return false; dir = Toward(dir, at, k.arm == Arms.Cross ? 34 : 20); Look(dir); sprite.Face(dir); if (combo <= 0 || step >= k.time.Length) step = 0; int n = step; bool last = n == k.time.Length - 1; float t = k.time[n] * M.Tempo, p = k.pow[n]; swing = t; combo = t + .45f; step = (n + 1) % k.time.Length; bool close = Combat.Nearest(transform.position, 1.1f); var c = Tint(WeaponElement);
            switch (k.arm)
            {
                case Arms.Great: Begin(Sway(dir, t, .42f, last ? .1f : .13f, last ? 168 : n == 0 ? 150 : -75, last ? -45 : n == 0 ? -80 : 155, n == 1 ? 2 : 0, n == 1 ? 0 : 2, last ? .5f : 0, close ? .1f : last ? .6f : .4f, () =>
                    {
                        Tune("swing", 1, last ? .82f : 1, 3); Fx.Play("cleave", transform.position + dir * (last ? 1.2f : .75f) + Vector3.up * .75f, last ? .9f : .92f, null, Fx.Angle(dir) + (last ? 0 : n == 0 ? 10 : -10), n == 1, false, 22); if (last) Crack(dir * 1.9f, 1);
                        if (Leader && Combat.Nearest(transform.position, k.reach, dir, 90)) Combat.I.HitStop(last ? .1f : .065f); Wedge(dir, last ? 3.2f : k.reach, last ? 60 : 100, p, last ? 1.6f : .8f, last);
                    })); break;
                case Arms.Spear: Begin(Stab(dir, t, last, close ? 0 : last ? .5f : .18f, () => { Tune("swing", .9f, last ? .85f : 1, 3); Fx.Play("pierce", transform.position + dir * (last ? 2.1f : 1.7f) + Vector3.up * .75f, last ? .78f : .62f, null, Fx.Angle(dir) + (last ? 0 : n == 0 ? 3 : -3), false, false, 24); Lane(dir, last ? 4.3f : k.reach, last ? .7f : .55f, p, last ? 1.4f : .55f, last); })); break;
                case Arms.Axes: Begin(Sway(dir, t, last ? .3f : .16f, .075f, last ? 150 : 130, last ? -55 : -40, n % 2 == 0 ? 0 : 2, 2, last ? .3f : 0, close ? .06f : .3f, () =>
                    {
                        Tune("swing", .9f, (last ? .85f : 1) + fury * .02f, 3); float hot = 1 + fury * .04f; for (int i = 0; i < (last ? 2 : 1); i++) Fx.Play("chop", transform.position + dir * .75f + Vector3.up * .8f, (last ? 1.2f : .95f) + fury * .03f, Color.Lerp(new Color(1, .95f, .85f), Color.white, fury / 6f), Fx.Angle(dir) + (n % 2 == 0 ? 14 : -14) * (last ? 1.6f : 1), (n + i) % 2 == 1, false, 26, 0, transform);
                        int h = Wedge(dir, last ? 2.1f : k.reach, last ? 85 : 65, p * hot, last ? .9f : .15f, last, 0, n == 1); if (h > 0) { fury = Mathf.Min(6, fury + 1); if (last && Knack == "sp") M.sp = Mathf.Min(M.MaxSp, M.sp + 2); if (fury == 6 && Leader) Fx.Echo(body, new Color(1, .55f, .2f, .5f)); }
                    }, last ? 2 : n % 2)); break;
                case Arms.Wand: Begin(Flick(dir, t, () => { Tune("swing", .8f, last ? .85f : 1 + n * .05f, 3); Fx.Play("hit", Tip(dir), last ? .5f : .32f, c); Shot(dir, "zip", 20, k.reach + 1, .32f, c, p, .2f, false, false, last ? 1.5f : 1.05f, 0, n == 1, last ? 0 : (n - 1) * 3); })); break;
                case Arms.Tome: { if (!at || !at.Alive || at.Hidden) at = Auto(k.reach); var foe = at; var spot = at ? at.transform.position : transform.position + dir * 4.5f; Begin(Read(dir, t, () => { if (foe && foe.Alive) spot = foe.transform.position; Rune(Ground(spot), last ? 1.3f : 1, c); }, () => Page(Ground(spot), last ? 2.1f : 1.6f, p, last ? .9f : .4f, last))); break; }
                case Arms.Cross: Begin(Kickback(dir, t, last ? .5f : .3f, () => { Bolt(dir, last); Shot(dir, "quarrel", 34, 16, last ? .5f : .38f, Arrow, p, last ? 1.4f : .7f, last, true, last ? .85f : .68f); })); break;
                case Arms.Knives: { int many = n < 2 ? 1 : n; Begin(Flick(dir, t, () => { Tune("swing", .85f, last ? .9f : 1, 3); for (int i = 0; i < many; i++) Shot(dir, "knife", 21, k.reach + .8f, .28f, SwordC, p / many, .15f, false, false, .85f, 0, i > 0, (i - (many - 1) / 2f) * 7); })); break; }
                case Arms.Bell: Begin(Sway(dir, t, last ? .34f : .22f, .1f, last ? 160 : n == 0 ? 130 : -50, last ? 60 : n == 0 ? -45 : 115, n == 1 ? 2 : 0, last ? 3 : n == 1 ? 0 : 2, last ? .25f : 0, close || last ? .05f : .3f, () => { if (last) { Toll(2.7f, p, .7f, false); return; } Tune("swing" + (n + 1), .85f); Cut(dir, n, 1, new Color(1, .86f, .56f)); Wedge(dir, k.reach, 80, p, .7f, false); })); break;
                case Arms.Censer: Begin(Whip(dir, t, last ? 360 : 200, n == 1, () => { Tune("swing", .9f, last ? .88f : 1, 3); Fx.Play(last ? "spin" : "slash", transform.position + dir * (last ? 0 : .8f) + Vector3.up * .8f, last ? 1.25f : 1.35f, new Color(1, .82f, .45f), last ? 0 : Fx.Angle(dir), n == 1, false, last ? 20 : 24, 0, transform); for (int i = -1; i < 2; i++) Fx.Play("incense", transform.position + Quaternion.Euler(0, i * 45, 0) * dir * 2.1f + Vector3.up * .6f, .7f, null, 0, false, false, 15, .03f * (i + 1)); Wedge(dir, k.reach, last ? 180 : 100, p, last ? .8f : .3f, last); })); break;
            }
            return true;
        }
        void Crack(Vector3 off, float size) { var p = Ground(transform.position + off); if (size > 1.2f) Tune("heavy", 1); else Sound.Play("slam", Leader ? .5f : .25f, .05f, 1.1f); Fx.Play("crack", p + Vector3.up * .07f, size * .8f, null, Random.Range(0, 90), false, true, 11); Fx.Play("dust", p + Vector3.up * .15f, size * 1.2f, null, 0, false, false, 14); if (Leader) CameraRig.Kick(.14f * size); }
        bool dashed; void Bolt(Vector3 dir, bool big) { if (big) Tune("heavy", 1); else if (dashed) Tune("dash", .9f); else Tune("swing", .95f, 1, 3); dashed = false; Fx.Play("thrust", Tip(dir) + dir * .5f, big ? 1 : .7f, SwordC, Fx.Angle(dir), false, false, 22); if (big && Leader) CameraRig.Kick(.12f); if (agent.isOnNavMesh) agent.Move(-dir * (big ? .3f : .14f)); }

        // ---------------------------------------------------------------- straight out of a roll
        void Sudden(Family k, Vector3 dir, FieldEnemy at)
        {
            float t = (k.arm == Arms.Great ? .52f : k.arm == Arms.Tome || k.arm == Arms.Cross ? .56f : k.arm == Arms.Knives || k.arm == Arms.Wand ? .3f : .38f) * M.Tempo; swing = t; var c = Tint(WeaponElement); var glint = new Color(.75f, .92f, 1); Fx.Echo(body, new Color(.6f, .85f, 1, .5f)); var foe = Combat.Nearest(transform.position, k.reach + 3, dir, 80); float gap = foe && k.melee ? Mathf.Clamp(Combat.Flat(foe.transform.position - transform.position).magnitude - foe.Radius - k.reach * .55f, 0, 2.4f) : 0;
            switch (k.arm)
            {
                case Arms.Sword: Begin(Dart(dir, t, gap, () => { Tune("dash", .95f); Fx.Play("thrust", transform.position + dir * 1.4f + Vector3.up * .75f, 1.25f, glint, Fx.Angle(dir), false, false, 18); Lane(dir, 2.9f, .8f, 1, .7f, true); })); break;
                case Arms.Great: Begin(Sway(dir, t, .3f, .12f, -80, 150, 7, 3, .35f, Mathf.Max(.3f, gap), () => { Tune("dash", 1); Fx.Play("cleave", transform.position + dir * .8f + Vector3.up * .85f, .95f, glint, Fx.Angle(dir) - 25, true, false, 22); Wedge(dir, 3, 90, 1.35f, 1.4f, true); })); break;
                case Arms.Spear: Begin(Dart(dir, t, gap + .3f, () => { Tune("dash", .95f); Fx.Play("pierce", transform.position + dir * 2.2f + Vector3.up * .75f, .85f, glint, Fx.Angle(dir), false, false, 20); Lane(dir, 4.6f, .7f, 1, 1.2f, true); })); break;
                case Arms.Axes: Begin(Sway(dir, t, .22f, .09f, 140, -50, 0, 2, 0, Mathf.Max(.3f, gap), () => { Tune("dash", .95f); for (int i = 0; i < 2; i++) Fx.Play("chop", transform.position + dir * .8f + Vector3.up * .8f, 1.5f, glint, Fx.Angle(dir) + (i == 0 ? 38 : -38), i == 1, false, 22); if (Wedge(dir, 2.3f, 85, .5f, .1f, false) > 0) fury = Mathf.Min(6, fury + 2); Wedge(dir, 2.3f, 85, .5f, .5f, true, 0, true); }, 2)); break;
                case Arms.Bell: Begin(Sway(dir, t, .22f, .1f, -60, 140, 7, 3, .3f, Mathf.Max(.2f, gap), () => { Tune("dash", .95f); Cut(dir, 1, 1.25f, glint); Wedge(dir, 2.5f, 90, .9f, 1.5f, true); })); break;
                case Arms.Censer: Begin(Whip(dir, t, 360, false, () => { Tune("dash", .95f); Fx.Play("spin", transform.position + Vector3.up * .8f, 1.3f, glint, 0, false, false, 22, 0, transform); Wedge(dir, 2.9f, 180, .9f, 1, true); })); break;
                case Arms.Staff: case Arms.Rod: Begin(Shove(dir, t, () => { Tune("dash", .9f); Ring(transform.position, 1.35f, id == "elise" ? Tint(Element.Light) : c, 20); Fx.Play("spin", transform.position + Vector3.up * .7f, 1.05f, glint, 0, false, false, 22); if (Wedge(dir, 2.4f, 180, .85f, 1.6f, true) == 0) Projectile.Fire(transform.position + dir * .5f, dir, 17, 15, .4f, c, false, true, f => { if (this) Smite(f, .85f, dir * .5f, false); }, null, false, id == "elise" ? "light" : "orb"); })); break;
                case Arms.Wand: Begin(Flick(dir, t, () => { Tune("dash", .85f); for (int i = -1; i < 2; i++) Shot(dir, "zip", 20, k.reach + 1, .3f, c, .28f, .2f, false, false, 1.1f, 0, i != 0, i * 8); })); break;
                case Arms.Tome: Begin(Read(dir, t, () => Rune(transform.position, 1.4f, c), () => Page(transform.position, 2.4f, 1.05f, 1.4f, true), .4f)); break;
                case Arms.Bow: Begin(Loose(dir, false, () => { Tune("dash", .85f); for (int i = 0; i < 2; i++) Shot(dir, "arrow", 26, 15, .3f, Arrow, .45f, .4f, false, false, .95f, 0, i > 0, i * 5 - 2.5f); })); break;
                case Arms.Cross: Begin(Kickback(dir, t, .2f, () => { dashed = true; Bolt(dir, false); Shot(dir, "quarrel", 34, 14, .4f, glint, 1.15f, 1.2f, true, true, .72f); })); break;
                case Arms.Knives: Begin(Flick(dir, t, () => { Tune("dash", .9f); for (int i = -1; i < 2; i++) Shot(dir, "knife", 22, k.reach + .8f, .28f, glint, .3f, .3f, false, false, .85f, 0, i != 0, i * 9); })); break;
            }
        }

        // ---------------------------------------------------------------- the heavy blow
        void Heavy(Vector3 dir, FieldEnemy at)
        {
            var k = Kin; if (combo <= 0) step = 0; dir = Toward(dir, at, k.arm == Arms.Staff ? 11 : 34); Look(dir); sprite.Face(dir); float t = k.rest * M.Tempo; swing = t; step = 0; if (Leader) Game.I.State.Count("did_heavy", 1); float p = k.big; var c = Tint(WeaponElement); if (!at || !at.Alive || at.Hidden) at = Combat.Nearest(transform.position, Span, dir, 80) ?? (k.melee ? null : Auto(Span)); var foe = at;
            void Stop(float s) { if (Leader && Combat.Nearest(transform.position, k.reach + 1)) Combat.I.HitStop(s); }
            switch (k.arm)
            {
                case Arms.Sword: Begin(Sway(dir, t, .1f, .1f, 150, -75, 0, 2, .2f, Combat.Nearest(transform.position, 1.2f) ? .2f : 1.3f, () => { Tune("heavy", .9f); Fx.Echo(body, new Color(1, .9f, .6f, .5f)); Cut(dir, 2, 1.65f, SwordC); Fx.Play("dust", transform.position + dir * 1.4f + Vector3.up * .15f, 1.2f); if (Leader) CameraRig.Kick(.22f); Stop(.08f); Wedge(dir, 3.1f, 95, p, 1.5f, true, 1); })); break;
                case Arms.Great: Begin(Sway(dir, t, .14f, .1f, 168, -45, 0, 2, .7f, .5f, () => { Fx.Play("cleave", transform.position + dir * 1.1f + Vector3.up * .85f, 1.08f, Gild, Fx.Angle(dir), false, false, 20); Crack(dir * 1.7f, 2.1f); for (int i = 0; i < 6; i++) Fx.Play("dust", Ground(transform.position + dir * 1.7f + Quaternion.Euler(0, i * 60, 0) * Vector3.forward * 2.3f) + Vector3.up * .2f, .9f, null, 0, false, false, 15, .05f); if (Leader) CameraRig.Kick(.4f); Stop(.12f); foreach (var f in Near(transform.position + dir * 1.5f, 3.1f)) Smite(f, p, Combat.Flat(f.transform.position - transform.position).normalized * 1.8f, true, 2); })); break;
                case Arms.Spear: Begin(Run(dir, t, 5.2f, p)); break;
                case Arms.Axes: Begin(Whirl(dir, t, p)); break;
                case Arms.Staff: Begin(Loose(dir, true, () => { Tune("heavy", .85f); Fx.Play("hit", Tip(dir), 1.1f, c); if (Leader) CameraRig.Kick(.15f); Projectile.Fire(transform.position + dir * .6f, dir, 11, 15, .95f, c, false, true, f => { if (!this) return; Combat.Burst(f.transform.position + Vector3.up * .8f, c, 14, 5, .2f); Smite(f, p, dir * 1.2f, true, 1); }, null, true, "orb", 2.5f); })); break;
                case Arms.Wand: Begin(Swarm(dir, t, p / 6, foe)); break;
                case Arms.Tome: { var spot = foe ? foe.transform.position : transform.position + dir * 4.5f; Begin(Read(dir, t, () => { if (foe && foe.Alive) spot = foe.transform.position; Rune(Ground(spot), 3.1f, c); }, () => Page(Ground(spot), 3.4f, p, 1.2f, true, 1), .45f)); break; }
                case Arms.Bow: Begin(Loose(dir, false, () => { Tune("heavy", .9f); Fx.Play("thrust", Tip(dir) + dir * 1.1f, 1.3f, SwordC, Fx.Angle(dir), false, false, 16); if (Leader) CameraRig.Kick(.2f); Shot(dir, "arrow", 36, 19, .5f, Gild, p, 1.1f, true, true, 1.9f, 1); if (agent.isOnNavMesh) agent.Move(-dir * .25f); })); break;
                case Arms.Cross: Begin(Kickback(dir, t, .7f, () => { Bolt(dir, true); Fx.Play("pierce", Tip(dir) + dir * 1.8f, .75f, Gild, Fx.Angle(dir), false, false, 20); if (Leader) CameraRig.Kick(.3f); Shot(dir, "quarrel", 38, 19, .7f, Gild, p, 2.4f, true, true, 1.1f, 1); if (agent.isOnNavMesh) agent.Move(-dir * .5f); })); break;
                case Arms.Knives: Begin(Leap(dir, t, () => { Tune("heavy", 1); for (int i = -2; i < 3; i++) Shot(dir, "knife", 22, 10, .32f, Gild, p / 5, .4f, i == 0, false, 1, i == 0 ? 1 : 0, i != 0, i * 5.5f); })); break;
                case Arms.Rod: { var spot = foe ? foe.transform.position : transform.position + dir * 4; Begin(Shove(dir, t, () => { if (foe && foe.Alive) spot = foe.transform.position; spot = Ground(spot); Tune("heavy", .9f); Rune(spot, 2, Tint(Element.Light)); Fx.Play("pillar", spot, 1.5f, null, 0, false, false, 14); if (Leader) CameraRig.Kick(.15f); foreach (var f in Near(spot, 2.2f)) Smite(f, p, Vector3.zero, true, 1); Mend(.035f, 9); })); break; }
                case Arms.Bell: Begin(Sway(dir, t, .16f, .1f, 165, 80, 0, 3, .3f, .05f, () => Toll(4.3f, p, 1.5f, true))); break;
                case Arms.Censer: Begin(Whip(dir, t, 300, false, () => { Tune("heavy", .9f); var spot = Ground(foe && Combat.Flat(foe.transform.position - transform.position).magnitude < 5 ? foe.transform.position : transform.position + dir * 2.4f); foreach (var f in Near(spot, 2.6f)) Smite(f, p, Vector3.zero, true, 1); Pool(spot); })); break;
            }
        }
        void Pool(Vector3 at) { var l = Lasting.Make(at, 5, .8f, null, n => { if (this && M != null && Kin.arm == Arms.Censer) Embers(at, 2.6f, .22f, .01f); for (int i = 0; i < 3; i++) { var o = Random.insideUnitCircle * 2; Fx.Play("incense", at + new Vector3(o.x, .4f, o.y), .6f, null, 0, false, false, 12, i * .15f); } }); var h = Fx.Play("halo", at + Vector3.up * .12f, 2.6f / 3.75f, new Color(1, .7f, .35f, .7f), 0, false, true, 7, 0, null, true); if (h) h.transform.SetParent(l.transform, true); }

        // ---------------------------------------------------------------- how the body and the weapon move
        /// A swing with weight: drawn back, thrown forward, and carried through. hand says which of two axes moves: 0, 1, or 2 for both.
        IEnumerator Sway(Vector3 dir, float all, float share, float cut, float from, float to, int first, int last, float hop, float lunge, System.Action land, int hand = 0)
        {
            float back = all * share; void Hold(float a) { other = Kin.arm != Arms.Axes ? float.NaN : hand == 0 ? -20 : a; Arm(dir, hand == 1 ? -20 : a); } float k0 = float.IsNaN(from) ? 0 : from;
            for (float t = 0; t < back; t += Time.deltaTime) { float k = t / back; Pose(first); Hold(Mathf.LerpUnclamped(k0 * .7f, k0, k * (2 - k))); sprite.transform.localPosition = bodyHome - dir * .13f * k + Vector3.up * hop * Mathf.Sin(k * Mathf.PI * .5f); yield return null; }
            bool done = false; float gone_ = 0; for (float t = 0; t < cut; t += Time.deltaTime) { float k = Mathf.Clamp01(t / cut); float s = k * k * (3 - 2 * k); if (lunge > 0 && agent.isOnNavMesh) { agent.Move(dir * lunge * (s - gone_)); gone_ = s; } Pose(1); Hold(Mathf.Lerp(from, to, s)); sprite.transform.localPosition = bodyHome + dir * .26f * s + Vector3.up * hop * (1 - s); if (!done && k > .5f) { done = true; land(); } yield return null; } if (!done) land();
            float rest = Mathf.Max(.05f, all - back - cut); for (float t = 0; t < rest; t += Time.deltaTime) { float k = t / rest; Pose(last); Hold(to - 14 * Mathf.Sign(from - to) * (1 - (1 - k) * (1 - k))); sprite.transform.localPosition = bodyHome + dir * .26f * (1 - k * k); yield return null; }
        }
        /// Straight out and back again.
        IEnumerator Stab(Vector3 dir, float all, bool big, float lunge, System.Action land)
        {
            float back = all * (big ? .32f : .22f), cut = .07f; for (float t = 0; t < back; t += Time.deltaTime) { float k = t / back; Pose(big ? 7 : 0); slide = -.45f * k; Arm(dir, 0, true); sprite.transform.localPosition = bodyHome - dir * .16f * k; yield return null; }
            for (float t = 0; t < cut; t += Time.deltaTime) { float k = Mathf.Clamp01(t / cut); if (lunge > 0 && agent.isOnNavMesh) agent.Move(dir * lunge * Mathf.Min(1, Time.deltaTime / cut)); Pose(1); slide = Mathf.Lerp(-.45f, .75f, k); Arm(dir, 0, true); sprite.transform.localPosition = bodyHome + dir * .24f * k; yield return null; } land();
            float rest = Mathf.Max(.05f, all - back - cut); for (float t = 0; t < rest; t += Time.deltaTime) { float k = t / rest; Pose(k < .5f ? 1 : 2); slide = Mathf.Lerp(.75f, -.1f, k * k); Arm(dir, 0, true); sprite.transform.localPosition = bodyHome + dir * .24f * (1 - k); yield return null; }
        }
        /// Up from the roll and straight at them.
        IEnumerator Dart(Vector3 dir, float all, float gap, System.Action land)
        {
            Pose(7); slide = -.3f; Arm(dir, 10, true); for (float t = 0; t < .07f; t += Time.deltaTime) { sprite.transform.localPosition = bodyHome - Vector3.up * .08f; yield return null; } for (float t = 0; t < .08f; t += Time.deltaTime) { if (agent.isOnNavMesh) agent.Move(dir * (gap + .3f) * Mathf.Min(1, Time.deltaTime / .08f)); Fx.Echo(body, new Color(.6f, .85f, 1, .35f), .18f); Pose(1); slide = .6f * t / .08f; Arm(dir, 0, true); yield return null; } land();
            float rest = Mathf.Max(.05f, all - .15f); for (float t = 0; t < rest; t += Time.deltaTime) { float k = t / rest; Pose(k < .6f ? 1 : 2); slide = .6f * (1 - k); Arm(dir, 0, true); sprite.transform.localPosition = bodyHome + dir * .22f * (1 - k); yield return null; }
        }
        /// A quick turn of the wrist, for wands and knives.
        IEnumerator Flick(Vector3 dir, float all, System.Action land)
        {
            bool blade = Kin.arm == Arms.Knives; for (float t = 0; t < .06f; t += Time.deltaTime) { Pose(blade ? 0 : 3); Arm(dir, blade ? 130 : 105); yield return null; } Pose(1); Arm(dir, 0); land(); if (blade) weapon.enabled = false; float rest = Mathf.Max(.05f, all - .09f); for (float t = 0; t < rest; t += Time.deltaTime) { float k = t / rest; Pose(k < .7f ? 1 : 2); if (!blade) Arm(dir, Mathf.Lerp(-10, 25, k)); else if (k > .72f) Arm(dir, 40); sprite.transform.localPosition = bodyHome + dir * .1f * (1 - k); yield return null; }
        }
        /// A crossbow going off, and the time it takes to load it.
        IEnumerator Kickback(Vector3 dir, float all, float kick, System.Action land)
        {
            Pose(4); slide = 0; for (float t = 0; t < .1f; t += Time.deltaTime) { Arm(dir, 0, true); yield return null; } land(); float load = .3f; bool click = false; for (float t = 0; t < all - .1f; t += Time.deltaTime) { float k = t / (all - .1f), r = Mathf.Max(0, 1 - k / load); Pose(k < load ? 4 : 7); slide = -kick * r * .6f; Arm(dir, k < load ? 24 * r : -50, true); if (!click && k > .6f) { click = true; Sound.Play("clack", .22f, .05f, 1.6f); } sprite.transform.localPosition = bodyHome - dir * kick * .5f * r; yield return null; }
        }
        /// The book open in the air, pages going round, and then the page goes off.
        IEnumerator Read(Vector3 dir, float all, System.Action mark, System.Action land, float share = .42f)
        {
            Fx.Play("pages", transform.position + Vector3.up * .95f, .58f, null, 0, false, false, 7 / (all * share), 0, transform); Tune(share > .44f ? "heavy" : share < .41f ? "dash" : "swing", .9f, 1, share > .44f || share < .41f ? 0 : 3); mark(); float back = all * share; for (float t = 0; t < back;) { if (!Combat.Paused) t += Time.deltaTime; Pose(8); slide = .1f * Mathf.Sin(t * 14); Arm(dir, 90); yield return null; } Pose(1); Arm(dir, 0); land(); float rest = all - back; for (float t = 0; t < rest; t += Time.deltaTime) { Pose(t < rest * .5f ? 1 : 6); slide = 0; Arm(dir, 0); sprite.transform.localPosition = bodyHome + dir * .1f * (1 - t / rest); yield return null; }
        }
        /// The end of a staff on the ground.
        IEnumerator Shove(Vector3 dir, float all, System.Action land) { for (float t = 0; t < .08f; t += Time.deltaTime) { Pose(8); Arm(dir, 95); sprite.transform.localPosition = bodyHome + Vector3.up * .15f * t / .08f; yield return null; } sprite.transform.localPosition = bodyHome; land(); for (float t = 0; t < all - .08f; t += Time.deltaTime) { Pose(7); Arm(dir, 90); yield return null; } }
        /// Something heavy on a chain going round.
        IEnumerator Whip(Vector3 dir, float all, float sweep, bool back, System.Action land)
        {
            float ready = all * .24f, cut = all * .34f; for (float t = 0; t < ready; t += Time.deltaTime) { Pose(back ? 2 : 0); Arm(dir, back ? -70 - t / ready * 30 : 150 + t / ready * 30); yield return null; } bool done = false; float a0 = back ? -100 : 180;
            for (float t = 0; t < cut; t += Time.deltaTime) { float k = Mathf.Clamp01(t / cut); Pose(1); Arm(dir, a0 + (back ? sweep : -sweep) * k); sprite.transform.localPosition = bodyHome + dir * .18f * k; if (!done && k > .4f) { done = true; land(); } yield return null; } if (!done) land(); float end = a0 + (back ? sweep : -sweep), rest = all - ready - cut; for (float t = 0; t < rest; t += Time.deltaTime) { float k = t / rest; Pose(2); Arm(dir, Mathf.LerpAngle(end, -90, k)); sprite.transform.localPosition = bodyHome + dir * .18f * (1 - k); yield return null; }
        }
        /// Right through everyone in the way, spear first.
        IEnumerator Run(Vector3 dir, float all, float far, float power)
        {
            var hit = new HashSet<FieldEnemy>(); float dash = .2f; Tune("heavy", .9f); Fx.Play("dust", transform.position + Vector3.up * .15f, 1.1f); if (Leader) CameraRig.Kick(.2f); safe = Mathf.Max(safe, .22f); for (float t = 0; t < dash; t += Time.deltaTime) { if (agent.isOnNavMesh) agent.Move(dir * far * Mathf.Min(1, Time.deltaTime / dash)); Fx.Echo(body, new Color(1, .9f, .6f, .4f), .25f); Pose(1); slide = .7f; Arm(dir, 0, true); foreach (var f in Combat.Foes.ToArray()) { if (!f || !f.Alive || f.Hidden || hit.Contains(f)) continue; var d = Combat.Flat(f.transform.position - transform.position); float a = Vector3.Dot(d, dir); if (a > 2.4f + f.Radius || a < -1 - f.Radius || (d - dir * a).magnitude > .9f + f.Radius) continue; hit.Add(f); if (hit.Count == 1 && Leader) Combat.I.HitStop(.06f); Fx.Play("pierce", f.transform.position + Vector3.up * .8f, .8f, Gild, Fx.Angle(dir), false, false, 20); Smite(f, power, Vector3.Cross(Vector3.up, dir) * (Vector3.Dot(d, Vector3.Cross(Vector3.up, dir)) > 0 ? .9f : -.9f), true, 1); } yield return null; }
            for (float t = 0; t < all - dash; t += Time.deltaTime) { Pose(2); slide = .4f; Arm(dir, -15); yield return null; }
        }
        IEnumerator Whirl(Vector3 dir, float all, float power)
        {
            int n = 0; float spin = all * .82f; Fx.Play("dust", transform.position + Vector3.up * .1f, 1.2f); for (float t = 0; t < spin; t += Time.deltaTime) { float k = t / spin; var d = Quaternion.Euler(0, k * 1080, 0) * dir; sprite.Face(d); Pose(1); other = 180; Arm(d, 0); if (agent.isOnNavMesh) agent.Move(dir * 1.6f * Time.deltaTime); if (n < 3 && k > (n + .3f) / 3) { n++; Tune("heavy", .9f, .92f + n * .06f); Fx.Play("spin", transform.position + Vector3.up * .7f, 1.05f, new Color(1, .72f, .42f), n * 40, n % 2 == 0, false, 24, 0, transform); if (Leader) CameraRig.Kick(.1f); if (Wedge(dir, 2.5f, 180, power / 3 * (1 + fury * .04f), n == 3 ? 1.2f : .1f, n == 3, n == 3 ? 1 : 0, n < 3) > 0) fury = Mathf.Min(6, fury + 1); } yield return null; }
            sprite.Face(dir); for (float t = 0; t < all - spin; t += Time.deltaTime) { Pose(2); other = -40; Arm(dir, -50); yield return null; }
        }
        IEnumerator Swarm(Vector3 dir, float all, float each, FieldEnemy at)
        {
            var c = Tint(WeaponElement); if (Leader) CameraRig.Kick(.1f); for (int i = 0; i < 6; i++) { if (at && at.Alive) dir = At(at, 18); Look(dir); sprite.Face(dir); Pose(1); Arm(dir, i % 2 == 0 ? 20 : -20); Tune("heavy", .7f, .9f + i * .1f); Fx.Play("hit", Tip(dir), .4f, c); Shot(dir, "zip", 19, 13, .36f, c, each, .2f, i == 5, false, 1.35f, i == 5 ? 1 : 0, i % 3 != 0, (i % 3 - 1) * 7); yield return Wait(all * .11f); } for (float t = 0; t < all * .3f; t += Time.deltaTime) { Pose(2); Arm(dir, 15); yield return null; }
        }
        /// Away from them, throwing on the way.
        IEnumerator Leap(Vector3 dir, float all, System.Action land)
        {
            bool done = false; float air = .24f; Fx.Play("dust", transform.position + Vector3.up * .15f, .9f); safe = Mathf.Max(safe, .2f); for (float t = 0; t < air; t += Time.deltaTime) { float k = t / air; if (agent.isOnNavMesh) agent.Move(-dir * 2.6f * Mathf.Min(1, Time.deltaTime / air)); if (Time.frameCount % 2 == 0) Fx.Echo(body, new Color(1, .9f, .6f, .35f), .2f); Pose(done ? 1 : 9); sprite.transform.localPosition = bodyHome + Vector3.up * .8f * Mathf.Sin(k * Mathf.PI); if (!done && k > .45f) { done = true; land(); } yield return null; } if (!done) land();
            sprite.transform.localPosition = bodyHome; for (float t = 0; t < all - air; t += Time.deltaTime) { Pose(7); yield return null; }
        }

        // ---------------------------------------------------------------- the weapon in the hand
        static readonly Dictionary<string, Sprite> holds = new Dictionary<string, Sprite>();
        static Sprite Cutout(string path, Vector2 grip, float wide) { if (holds.TryGetValue(path, out var s) && s) return s; var t = Resources.Load<Texture2D>("Icons/" + path); if (!t) return null; return holds[path] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), grip, t.width / wide, 0, SpriteMeshType.FullRect); }
        /// Holds a weapon of the new families: how large, by which end, one or two of them, on a chain or open in the air. False when the old way will do.
        bool Bear(Vector3 dir, float turn, bool aim)
        {
            var k = Kin; if (k.old) return false; string w = M.weapon; float wide = 1.05f * k.size; bool apart = k.arm == Arms.Axes || k.arm == Arms.Knives || k.arm == Arms.Tome || k.arm == Arms.Cross || k.arm == Arms.Censer; int row = sprite.Row, pose = Mathf.Max(0, sprite.Pose); var h = SpriteBank.Hand(sprite.sheet, row, pose); float z = row == 0 ? .05f : -.05f;
            float a = row == 1 ? turn : row == 3 ? 180 - turn : row == 2 ? turn > 80 ? turn - 25 : turn - 95 : turn > 80 ? turn - 40 : 100 - turn * .6f; weapon.flipX = weapon.flipY = false; weapon.transform.localScale = Vector3.one;
            if (aim && k.arm == Arms.Knives) { weapon.sprite = Cutout("bow2", new Vector2(.3f, .34f), 1.05f); weapon.enabled = weapon.sprite; weapon.transform.localPosition = new Vector3(h.x, h.y, z); weapon.transform.localRotation = Quaternion.Euler(0, 0, (turn > 80 ? 90 : Fx.Angle(dir)) - 225); return true; }   // his skills are still a bowman's
            weapon.sprite = Cutout(apart ? "hold/" + w : w, k.grip, wide); weapon.enabled = weapon.sprite; if (!weapon.enabled) return true; var at = new Vector3(h.x, h.y, z);
            if (k.arm == Arms.Tome) { weapon.transform.localPosition = at + new Vector3(0, .16f + slide, -.02f); weapon.transform.localRotation = Quaternion.identity; return true; }
            if (aim) a = turn > 80 ? 90 : Fx.Angle(dir); var way = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad));
            if (k.arm == Arms.Cross) { bool left = way.x < 0; weapon.flipY = left; weapon.transform.localPosition = at + way * slide; weapon.transform.localRotation = Quaternion.Euler(0, 0, a + (aim ? left ? -turn : turn : 0)); return true; }
            if (k.arm == Arms.Censer)
            {
                float len = .72f; Second("hold/chain", new Vector2(.5f, 1), .13f, at, a + 90); second.transform.localScale = new Vector3(1, len / (second.sprite.bounds.size.y + .001f), 1); weapon.transform.localPosition = at + way * len + new Vector3(0, 0, -.01f); weapon.transform.localRotation = Quaternion.Euler(0, 0, a + 90); return true;
            }
            weapon.transform.localPosition = at + way * slide; weapon.transform.localRotation = Quaternion.Euler(0, 0, a - 135);
            if (k.arm == Arms.Axes && !float.IsNaN(other)) { float b = row == 1 ? other : row == 3 ? 180 - other : row == 2 ? other > 80 ? other - 25 : other - 95 : other > 80 ? other - 40 : 100 - other * .6f; bool side = row == 1 || row == 3; if (!side) b = 180 - b; Second("hold/" + w, k.grip, wide, side ? new Vector3(h.x - .22f * (row == 1 ? 1 : -1), h.y + .02f, .05f) : new Vector3(-h.x, h.y, z), b - 135); second.transform.localScale = Vector3.one; if (!side) { second.flipX = true; second.transform.localRotation = Quaternion.Euler(0, 0, b - 45); } else second.flipX = false; }
            return true;
        }
        void Second(string art, Vector2 grip, float wide, Vector3 at, float roll)
        { if (!second) { var g = new GameObject("Second", typeof(SpriteRenderer)); g.transform.SetParent(sprite.transform, false); second = g.GetComponent<SpriteRenderer>(); second.sharedMaterial = body.sharedMaterial; } second.sprite = Cutout(art, grip, wide); second.enabled = second.sprite; second.transform.localPosition = at; second.transform.localRotation = Quaternion.Euler(0, 0, roll); }
        /// Puts away whatever the other hand held.
        void Bare() { winding = false; slide = 0; other = float.NaN; if (second) second.enabled = false; if (weapon) weapon.flipY = false; }
    }

    public partial class FieldEnemy
    {
        internal float tolled;
        /// A heavy blow goes straight through a raised shield.
        internal void Bare() { stagger = Mathf.Max(stagger, .02f); }
        /// A little harm that neither pushes nor counts against the guard: the embers of a censer.
        internal void Singe(int n, bool weak, Hero by)
        {
            if (!Alive || Hidden || Meek) return; n = HollinDark.Soak(transform.position, Tall, n); if (ward != 1) n = Mathf.Max(1, Mathf.RoundToInt(n * ward)); Engaged = !Straw; hurtAt = Time.time; hp = Straw ? Mathf.Max(maxHp / 3, hp - n) : Mathf.Max(0, hp - n); if (weak) known.Add(Element.Light); CombatHud.Number(transform.position + Vector3.up * (Tall * .6f + .2f), n, new Color(1, .82f, .5f), .62f); if (!Alive) { Die(); if (by) by.Felled(); }
        }
    }
}
