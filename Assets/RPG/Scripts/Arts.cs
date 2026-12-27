using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    public static partial class GameData
    {
        static SkillDef Move(string id, string n, string icon, int cost, float wait, float pow, Element e, bool magic, string d) => new SkillDef { id = id, name = n, icon = "t/" + icon, level = 1, cost = cost, wait = wait, power = pow, element = e, magic = magic, target = Target.AllEnemies, desc = d, art = true };
        /// The abilities at the ends of the talent paths. A hero carries one of them at a time.
        public static readonly Dictionary<string, SkillDef> Arts = new[]
        {
            Move("moon", "Crescent Moon", "S_Wind05", 14, 11, 2.5f, Element.Sword, false, "Rowan leaps, turns once in the air and sends a great crescent of steel through everything in front of him."),
            Move("wall", "Stand Fast", "S_Holy09", 14, 18, 1.2f, Element.Sword, false, "A shield of light slams down. Foes close by are knocked senseless for a moment, and everyone takes 60% less damage for 6 seconds."),
            Move("all", "All Together", "S_Buff14", 18, 16, 1.5f, Element.Sword, false, "Rowan plants the harbour's flag and every friend still standing rushes the same foe, one after another."),
            Move("star", "Falling Star", "S_Fire05", 20, 15, 3.3f, Element.Fire, true, "Lyra pulls a burning rock out of the sky and drops it on her foes."),
            Move("cage", "Winter's Hold", "S_Ice07", 18, 16, 1.4f, Element.Ice, true, "Locks every foe nearby in ice for 3 seconds. Bosses are only slowed."),
            Move("chain", "Chain of Sparks", "S_Thunder05", 16, 11, 1.7f, Element.Staff, true, "Lightning jumps from foe to foe, up to seven times. A foe on its own is struck three times."),
            Move("fan", "Every Arrow I Have", "S_Bow03", 15, 12, .62f, Element.Bow, false, "Three wide fans of arrows, as fast as Tobin can loose them. Stand close and most of them hit the same foe."),
            Move("dash", "Five Places at Once", "S_Shadow13", 16, 13, .95f, Element.Dagger, false, "Tobin vanishes in smoke and strikes five times from five sides. Nothing can touch him while he is gone."),
            Move("snare", "Bramble Snare", "S_Poison07", 14, 15, .8f, Element.Bow, false, "Thorns burst from the ground, hold every foe in reach for 3 seconds and keep on scratching. Bosses are only slowed."),
            Move("kind", "Kind Rain", "S_Water01", 18, 20, .42f, Element.Light, true, "A small cloud follows the party for 7 seconds, and everyone under it is healed again and again."),
            Move("dawn", "Procession of Dawn", "S_Holy02", 17, 12, 1.15f, Element.Light, true, "Five sunrises walk away from Elise in a line, one after another."),
            Move("lamp", "The Great Lantern", "S_Light04", 20, 20, .7f, Element.Light, true, "The harbour's own lantern hangs in the air for 8 seconds. With every pulse it burns foes and warms friends."),
        }.ToDictionary(s => s.id);
        public static SkillDef Skill(string id) => Skills.TryGetValue(id, out var s) ? s : Arts[id];
    }

    /// Something that stays in the world for a while and does its work in beats: rain, thorns, a lantern. Its pictures are its children.
    public class Lasting : MonoBehaviour
    {
        public static readonly List<Lasting> All = new List<Lasting>(); float left, every, t; int n; System.Action<int> beat; Transform follow; Vector3 off;
        public static Lasting Make(Vector3 at, float time, float every, Transform follow, System.Action<int> beat) { var g = new GameObject("Lasting"); g.transform.position = at; var l = g.AddComponent<Lasting>(); l.left = time; l.every = every; l.t = every * .5f; l.beat = beat; l.follow = follow; if (follow) l.off = at - follow.position; return l; }
        void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this);
        void Update() { if (follow) transform.position = follow.position + off; if (Combat.Paused) return; left -= Time.deltaTime; if ((t -= Time.deltaTime) <= 0) { t = every; beat(n++); } if (left <= 0) Destroy(gameObject); }
        /// Hangs a looping picture on it.
        public Fx Show(string art, Vector3 at, float size, float fps, Color? c = null) { var f = Fx.Play(art, at, size, c, 0, false, false, fps, 0, transform, true); if (f) f.transform.SetParent(transform, true); return f; }
    }

    public partial class Hero
    {
        bool gone;   // out of sight for a moment
        static readonly Color Gild = new Color(1, .86f, .5f);
        IEnumerator Rise(float height, float time, int pose) { for (float t = 0; t < time;) { if (!Combat.Paused) t += Time.deltaTime; Pose(pose); sprite.transform.localPosition = bodyHome + Vector3.up * height * Mathf.Sin(Mathf.Clamp01(t / time) * Mathf.PI * .5f); yield return null; } }
        List<FieldEnemy> Near(Vector3 at, float r) => Combat.Foes.Where(f => f && f.Alive && !f.Hidden && Combat.Flat(f.transform.position - at).magnitude < r + f.Radius).OrderBy(f => Combat.Flat(f.transform.position - at).sqrMagnitude).ToList();
        /// The same place on the screen, but in front of whoever stands there.
        static Vector3 Fore(Vector3 p) { var c = Camera.main; return c ? p + (c.transform.position - p).normalized * 1.3f : p; }
        static void Ring(Vector3 at, float size, Color c, float fps = 16) => Fx.Play("wave", at + Vector3.up * .1f, size, c, 0, false, true, fps);

        IEnumerator Art(SkillDef s, Vector3 dir)
        {
            var c = Tint(s.element); var me = transform.position; var near = Combat.Nearest(me, 13, dir, 70) ?? Combat.Nearest(me, 13); var at = near ? near.transform.position : me + dir * 5; swing = 1.6f;
            switch (s.id)
            {
                case "moon":
                {
                    Pose(7); Arm(dir, -40); Fx.Play("dust", me + Vector3.up * .15f, 1.1f); yield return Wait(.14f); Sound.Any("swing", 3, .8f);
                    for (float t = 0; t < .38f;) { if (!Combat.Paused) t += Time.deltaTime; float k = t / .38f; var d = Quaternion.Euler(0, k * 360, 0) * dir; sprite.Face(d); Pose(9); Arm(d, 20); sprite.transform.localPosition = bodyHome + Vector3.up * 1.5f * Mathf.Sin(k * Mathf.PI); if (Time.frameCount % 2 == 0) Fx.Echo(body, new Color(.75f, .85f, 1, .45f)); yield return null; }
                    sprite.transform.localPosition = bodyHome; sprite.Face(dir); Pose(1); Arm(dir, 0); Sound.Play("swing3", 1); Sound.Play("spell", .5f); CameraRig.Kick(.45f); Fx.Play("dust", transform.position + Vector3.up * .15f, 1.3f); Cut(dir, 2, 1.7f, SwordC);
                    Projectile.Fire(transform.position + dir * .8f, dir, 15, 13, 1.45f, new Color(.8f, .88f, 1), false, true, f => Strike(f, s.power, s.element, false, dir * 1.4f, true, s), null, true, "crescent", .8f); yield return Wait(.12f); Pose(2); Arm(dir, -50); yield return Wait(.26f); break;
                }
                case "wall":
                {
                    Pose(8); Arm(dir, 95); Rune(me, 1.3f, Gild); yield return Rise(.7f, .22f, 8); yield return Wait(.06f); sprite.transform.localPosition = bodyHome; Pose(7); Arm(dir, -80); CameraRig.Kick(.6f); Sound.Play("break", .8f); Combat.I.HitStop(.06f);
                    Ring(me, 1.75f, Gild); Fx.Play("dust", me + Vector3.up * .2f, 1.8f); var side = Quaternion.Euler(0, 90, 0) * dir; Fx.Play("bulwark", me + dir * 1.1f, .85f, null, 0, false, false, 9); Fx.Play("bulwark", me + dir * .5f + side * 1.9f, .55f, null, 0, false, false, 9, .07f); Fx.Play("bulwark", me + dir * .5f - side * 1.9f, .55f, null, 0, false, false, 9, .07f);
                    foreach (var f in Near(me, 4.6f)) { Strike(f, s.power, s.element, false, Combat.Flat(f.transform.position - me).normalized * 1.8f, true, s); if (f) f.Hold(1.8f); } Combat.I.Buff(0, .6f, 6); foreach (var h in Combat.Heroes) if (h.Alive) Fx.Play("dome", h.transform.position - Vector3.up * .1f, .75f, null, 0, false, false, 9, .1f, h.transform); yield return Wait(.55f); break;
                }
                case "all":
                {
                    var side = Camera.main ? -Camera.main.transform.right * .9f : Vector3.left; Pose(8); Arm(dir, 90); Fx.Play("banner", me + side, .8f, null, 0, false, false, 6.5f); Sound.Play("buff", .9f); CombatHud.Say(me + Vector3.up * .6f, "All together!", UI.Gold, 1.2f); yield return Rise(.35f, .16f, 8); foreach (var h in Combat.Heroes) if (h.Alive) Fx.Play("rally", h.transform.position, 1, null, 0, false, false, 12, 0, h.transform); yield return Wait(.2f); sprite.transform.localPosition = bodyHome; Pose(1); Arm(dir, 0);
                    var team = Combat.Heroes.Where(h => h && h.Alive && h != this).ToList(); team.Add(this); int k = 0; foreach (var h in team)
                    {
                        if (!near || !near.Alive) near = Combat.Nearest(me, 13); if (!near) break; var to = near.transform.position; var d = Combat.Flat(to - h.transform.position).normalized; h.sprite.Face(d); bool last = h == this; var hc = Tint(h.WeaponElement); for (int i = 0; i < 6; i++) Fx.Ghost(h.body, Vector3.Lerp(h.transform.position, to - d * near.Radius, i / 5f) + bodyHome, new Color(hc.r, hc.g, hc.b, .3f + i * .1f), .22f + i * .05f);
                        yield return Wait(.05f); Sound.Any("swing", 3, .8f); var up = Vector3.up * Mathf.Min(near.Tall * .5f, 1.4f); if (last) { Fx.Play("cross", to + up, 1.05f, UI.Gold, 0, false, false, 18); CameraRig.Kick(.6f); } else Fx.Play("slash", to + up, 1.35f, hc, Fx.Angle(d) + k * 50, k % 2 == 0, false, 24); k++;
                        h.Strike(near, s.power * (h.Leader ? 1 : 2) * (last ? 1.3f : 1), h.WeaponElement, h.Magic, d * .4f, true, s); yield return Wait(last ? .3f : .1f);
                    }
                    break;
                }
                case "star":
                {
                    Rune(me, 1.2f, c); Pose(8); Arm(dir, 95); Sound.Play("spell", .8f); Rune(at, 2.8f, c); Ring(at, 1.8f, c, 11); for (int i = 0; i < 10; i++) Sparks.Emit(me + Random.insideUnitSphere + Vector3.up, c, 1, 1.5f, .16f, .5f); yield return Rise(.55f, .5f, 8); if (near) at = near.transform.position; at = Ground(at); var spot = at;
                    Fx.Drop("meteor", spot + Vector3.up * 15 - dir * 7, spot + Vector3.up * .4f, .42f, 0, () =>
                    {
                        Fx.Play("crater", spot, 1.25f, null, 0, false, false, 13); Fx.Play("fireburst", spot + Vector3.up, 2.2f, null, 0, false, false, 14); Ring(spot, 2, c, 14); for (int i = 0; i < 9; i++) Fx.Play("flame", Ground(spot + Quaternion.Euler(0, i * 40 + 12, 0) * Vector3.forward * Random.Range(2.4f, 4.4f)), Random.Range(.6f, 1.1f), null, 0, false, false, 12, .04f + i * .012f);
                        CameraRig.Kick(1); Sound.Play("break", 1); Sound.Any("hit", 3, .8f); if (this && M != null) { Combat.I.HitStop(.09f); Area(spot, 5, s, c); }
                    }, 1.15f, 14); Pose(1); Arm(dir, -20); sprite.transform.localPosition = bodyHome; yield return Wait(.75f); break;
                }
                case "cage":
                {
                    Pose(8); Arm(dir, 95); Rune(me, 1.2f, c); Sound.Play("spell", .7f); yield return Rise(.3f, .2f, 8); sprite.transform.localPosition = bodyHome; Pose(7); Arm(dir, -80); CameraRig.Kick(.3f); Ring(me, 2.9f, c, 13); Fx.Play("gust", me + Vector3.up * .8f, 2.2f, new Color(1, 1, 1, .7f)); var all = Near(me, 8);
                    foreach (var f in all) { var to = f.transform.position; for (int i = 1; i < 5; i++) Fx.Play("icespike", Ground(Vector3.Lerp(me, to, i / 5f)), .35f + i * .06f, null, 0, false, false, 15, i * .035f); } yield return Wait(.22f); Sound.Play("break", .7f);
                    foreach (var f in all) { if (!f || !f.Alive) continue; Strike(f, s.power, s.element, true, Vector3.zero, true, s); if (!f || !f.Alive) continue; if (f.Hold(3)) Fx.Play("cage", Fore(f.transform.position), Mathf.Clamp(f.Tall / 2.7f, .55f, 1.8f), new Color(1, 1, 1, .85f), 0, false, false, 8 / 3f); else { f.Chill(4); Fx.Play("icespike", f.transform.position, 1.7f, null, 0, false, false, 8); } } yield return Wait(.4f); break;
                }
                case "chain":
                {
                    var tint = new Color(.8f, .7f, 1); Pose(3); Arm(dir, 90); Rune(me, 1, tint); for (int i = 0; i < 14; i++) Sparks.Emit(Tip(dir) + Random.onUnitSphere * .7f, tint, 1, .4f, .12f, .25f); yield return Wait(.26f); Pose(1); Arm(dir, 0); Sound.Play("spell", .8f); var from = Tip(dir); var hit = new List<FieldEnemy>(); var cur = near; int again = 0;
                    for (int i = 0; i < 7 && cur; i++)
                    {
                        var to = cur.transform.position + Vector3.up * Mathf.Min(cur.Tall * .5f, 1.4f); if ((to - from).magnitude < .4f) from = to + Vector3.up * 6; Fx.Between("bolt", from, to, .85f); if (i % 2 == 0) Fx.Between("bolt", from, to, .5f, new Color(1, 1, 1, .7f), .03f); Combat.Burst(to, tint, 14, 6, .18f); Sound.Any("hit", 3, .6f); CameraRig.Kick(.16f); Strike(cur, s.power * Mathf.Pow(.9f, i), s.element, true, dir * .2f, true, s); hit.Add(cur); from = to; yield return Wait(.09f);
                        var next = Near(from, 6.5f).FirstOrDefault(f => !hit.Contains(f)); if (!next) { if (hit.Count > 2 && again == 0 || ++again > 2) break; next = Near(from, 6.5f).FirstOrDefault(f => f != cur) ?? (cur && cur.Alive ? cur : null); } cur = next;
                    }
                    yield return Wait(.22f); break;
                }
                case "fan":
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (near && near.Alive) { dir = Combat.Flat(near.transform.position - transform.position).normalized; Look(dir); } sprite.Face(dir); Pose(k == 1 ? 9 : 4); Arm(dir, 0, true); yield return Wait(k == 0 ? .16f : .09f); Pose(4); Arm(dir, 0, true); Sound.Play("swing3", .7f); Fx.Play("thrust", Tip(dir) + dir * .5f, 1, Arrow, Fx.Angle(dir), false, false, 22); Ring(transform.position, .5f, Arrow, 22); CameraRig.Kick(.18f);
                        for (int i = -4; i <= 4; i++) { var d = Quaternion.Euler(0, i * 9 + (k == 1 ? 4.5f : 0), 0) * dir; Projectile.Fire(transform.position + d * .5f, d, 25, 13, .32f, Arrow, true, true, f => Strike(f, s.power, s.element, false, d * .3f, Mathf.Abs(i) < 1, s), null); }
                        for (float t = 0; t < .12f;) { if (!Combat.Paused) t += Time.deltaTime; if (agent.isOnNavMesh) agent.Move(-dir * 2.4f * Time.deltaTime); sprite.transform.localPosition = bodyHome + Vector3.up * .28f * Mathf.Sin(Mathf.Clamp01(t / .12f) * Mathf.PI); yield return null; }
                    }
                    yield return Wait(.12f); break;
                }
                case "dash":
                {
                    Pose(7); Arm(dir, -40); yield return Wait(.12f); Fx.Play("smoke", me + Vector3.up * .8f, .75f, null, 0, false, false, 15); Sound.Play("cancel", .9f); gone = true; weapon.enabled = false; safe = 1.2f; yield return Wait(.1f); var all = Near(me, 9); var last = me;
                    for (int k = 0; k < 5; k++)
                    {
                        all.RemoveAll(f => !f || !f.Alive); if (all.Count == 0) break; var f1 = all[k % all.Count]; var a = Quaternion.Euler(0, k * 144 + 30, 0) * dir; var stand = f1.transform.position + a * (f1.Radius + .9f); var d = -a; sprite.Face(d); Pose(k % 2 == 0 ? 1 : 9); yield return null; for (int i = 1; i <= 4; i++) Fx.Ghost(body, Vector3.Lerp(last, stand, i / 4f) + bodyHome, new Color(.6f, .45f, .95f, i == 4 ? 1 : .22f), i == 4 ? .34f : .16f); last = stand;
                        Fx.Play("cross", f1.transform.position + Vector3.up * Mathf.Min(f1.Tall * .5f, 1.4f), .62f, null, k * 37, false, false, 24); Fx.Play("smoke", stand + Vector3.up * .5f, .35f, new Color(1, 1, 1, .8f), 0, false, false, 20); Sound.Any("swing", 3, .8f); Strike(f1, s.power, s.element, false, d * .3f, k == 4, s); yield return Wait(.11f);
                    }
                    Fx.Play("smoke", me + Vector3.up * .8f, .7f, null, 0, false, false, 17); yield return Wait(.07f); gone = false; sprite.Face(dir); Pose(2); Arm(dir, -50); CameraRig.Kick(.3f); yield return Wait(.2f); break;
                }
                case "snare":
                {
                    var green = new Color(.5f, .9f, .4f); Pose(8); yield return Wait(.12f); Pose(1); Sound.Play("swing2", .7f); at = Ground(at); var spot = at; Fx.Drop("orb", Tip(dir), spot, .2f, 0, null, .7f, 14, green); yield return Wait(.2f); Pose(7); Rune(spot, 2.6f, green); Ring(spot, 1.7f, green); CameraRig.Kick(.35f); Sound.Any("hit", 3, .6f); Fx.Play("dust", spot + Vector3.up * .2f, 1.6f);
                    for (int i = 0; i < 9; i++) Fx.Play("bramble", Fore(Ground(spot + (i == 0 ? Vector3.zero : Quaternion.Euler(0, i * 45 + 10, 0) * Vector3.forward * (i % 2 == 0 ? 2 : 3.6f)))), Random.Range(.42f, .62f), null, 0, false, false, 8 / 3f, i * .02f); var held = Near(spot, 4.4f); foreach (var f in held) { Strike(f, s.power, s.element, false, Vector3.zero, true, s); if (f && f.Alive && !f.Hold(3)) f.Chill(4); }
                    Lasting.Make(spot, 2.6f, .6f, null, n => { if (this && M != null) foreach (var f in held) if (f && f.Alive) { Strike(f, s.power * .4f, s.element, false, Vector3.zero, false, s); Combat.Burst(f.transform.position + Vector3.up * .5f, green, 6, 2, .12f); } }); yield return Wait(.4f); break;
                }
                case "kind":
                {
                    Pose(8); Arm(dir, 95); Rune(me, 1.4f, new Color(.6f, .9f, 1)); Sound.Play("heal", .8f); yield return Rise(.4f, .3f, 8); var l = Lasting.Make(me, 7.2f, 1, Leader || !PlayerController.I ? transform : PlayerController.I.transform, n =>
                    { if (!this || M == null) return; int v = M.Healing(s); foreach (var h in Combat.Heroes.ToList()) if (h && h.Alive) { if (h.M.hp < h.M.MaxHp) h.Heal(v); Fx.Play("heal", h.transform.position, .7f, new Color(.7f, 1, 1), 0, false, false, 12, 0, h.transform); } }); l.Show("cloud", l.transform.position + Vector3.up * 3.9f, .95f, 3, new Color(.8f, .84f, .92f, .92f)); l.Show("rain", l.transform.position, .85f, 11, new Color(1, 1, 1, .85f)); yield return Wait(.35f); break;
                }
                case "dawn":
                {
                    Pose(6); Rune(me, 1.1f, c); yield return Wait(.14f); Pose(8); Arm(dir, 95); Sound.Play("spell", .7f); yield return Rise(.35f, .16f, 8); sprite.transform.localPosition = bodyHome; Pose(1); Arm(dir, 0);
                    for (int i = 0; i < 5; i++) { var p = Ground(me + dir * (1.9f + i * 2.1f)); Fx.Play("dawn", p, .6f + i * .08f, null, 0, false, false, 14); Ring(p, .75f, c, 18); CameraRig.Kick(.2f); Sound.Any("hit", 3, .5f); Area(p, 1.6f, s, c); yield return Wait(.13f); } yield return Wait(.2f); break;
                }
                case "lamp":
                {
                    Pose(8); Arm(dir, 95); Rune(me, 1.4f, Gild); Sound.Play("buff", .9f); var spot = Ground(me + dir * 2.2f); yield return Rise(.4f, .3f, 8); Ring(spot, 2, Gild, 12); CameraRig.Kick(.3f); var l = Lasting.Make(spot, 8.2f, 1, null, n =>
                    {
                        if (!this || M == null) return; Ring(spot, 2.2f, Gild, 13); Sound.Play("magic", .4f); int v = M.Healing(s) / 5; foreach (var h in Combat.Heroes.ToList()) if (h && h.Alive && h.M.hp < h.M.MaxHp) { h.Heal(v); Fx.Between("bolt", spot + Vector3.up * 2.6f, h.transform.position + Vector3.up, .35f, new Color(1, .9f, .5f, .6f)); }
                        foreach (var f in Near(spot, 6)) { Fx.Play("pillar", f.transform.position, .75f, null, 0, false, false, 16); Strike(f, s.power, s.element, true, Combat.Flat(f.transform.position - spot).normalized * .3f, false, s); }
                    }); l.Show("lantern", spot + Vector3.up * 2.7f, .62f, 6); var lit = l.gameObject.AddComponent<Light>(); lit.color = new Color(1, .8f, .45f); lit.range = 11; lit.intensity = 2.2f; l.transform.position += Vector3.up * 2.2f; yield return Wait(.35f); break;
                }
            }
            sprite.transform.localPosition = bodyHome; swing = 0;
        }
    }

    public partial class FieldEnemy
    {
        /// Stops a foe where it stands, whatever it was doing. Bosses and rooted things cannot be held.
        public bool Hold(float t) { if (!Alive || Boss || Hidden) return false; if (act != null) StopCoroutine(act); acting = false; lift = 0; sr.transform.localScale = Vector3.one * baseScale; stagger = Mathf.Max(stagger, t); return true; }
    }
}
