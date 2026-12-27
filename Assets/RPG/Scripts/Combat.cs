using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Shared state for real-time fights: who is fighting, party buffs, effects and defeat.
    public class Combat : MonoBehaviour
    {
        public static Combat I; public static bool Bot;   // Bot: automated tests let the computer play
        public static readonly List<FieldEnemy> Foes = new List<FieldEnemy>(); public static readonly List<Hero> Heroes = new List<Hero>();
        public float AttackUp { get; private set; } public float DefenceUp { get; private set; } public FieldEnemy Boss { get; private set; } public int Kills;
        float atkT, defT, quiet, stopT, slow; bool falling; static Material flat; readonly List<Hero> spare = new List<Hero>();
        public static bool Paused => !Game.I || Game.I.Busy || !Game.I.InWorld;
        public bool Active => quiet < 3.5f && Foes.Any(f => f && f.Engaged) || Boss;
        void Awake() => I = this;
        public void Buff(float atk, float def, float time) { if (atk > 0) { AttackUp = atk; atkT = time; } if (def > 0) { DefenceUp = def; defT = time; } }
        /// Party bonuses with blessings and meals counted in.
        public float Might => AttackUp + (Game.I.State.Has("might") ? .15f : 0); public float Shelter => Mathf.Min(.6f, DefenceUp + (Game.I.State.Has("ward") ? .12f : 0)); float mend;
        void Boons(GameState s)
        {
            for (int i = s.boons.Count - 1; i >= 0; i--) { var b = s.boons[i]; if ((b.left -= Time.deltaTime) > 0) continue; s.boons.RemoveAt(i); UI.Toast(GameData.Boon(b.id).name + " has worn off"); }
            if (s.Has("vigour") && (mend += Time.deltaTime) > 2) { mend = 0; foreach (var m in s.party) if (m.hp > 0) m.hp = Mathf.Min(m.MaxHp, m.hp + Mathf.Max(1, m.MaxHp / 90)); }
        }
        public void Clear() { foreach (var f in Foes.ToList()) if (f) Destroy(f.gameObject); Foes.Clear(); foreach (var l in Lasting.All.ToList()) if (l) Destroy(l.gameObject); Boss = null; AttackUp = DefenceUp = 0; falling = false; Time.timeScale = 1; }

        void Update()
        {
            if (stopT > 0 && (stopT -= Time.unscaledDeltaTime) <= 0 && Time.timeScale < .5f) Time.timeScale = 1; if (Paused) return;
            if (atkT > 0 && (atkT -= Time.deltaTime) <= 0) AttackUp = 0; if (defT > 0 && (defT -= Time.deltaTime) <= 0) DefenceUp = 0;
            Foes.RemoveAll(f => !f); Heroes.RemoveAll(h => !h); quiet = Foes.Any(f => f.Engaged) ? 0 : quiet + Time.deltaTime; if (Boss && !Boss.Alive) Boss = null;
            var s = Game.I.State; Boons(s); foreach (var m in s.party) { if (m.hp > 0) m.spart += Time.deltaTime * (Active ? .5f : 2f); while (m.spart >= 1) { m.spart--; m.sp = Mathf.Min(m.MaxSp, m.sp + 1); } }
            if (!Active) foreach (var m in s.party) m.stood = false; else if ((slow += Time.deltaTime) > 1) { slow = 0; float r = Member.Shared("party_regen"); if (r > 0) foreach (var m in s.party) if (m.hp > 0) m.hp = Mathf.Min(m.MaxHp, m.hp + Mathf.Max(1, Mathf.RoundToInt(m.MaxHp * r))); }
            if (!Active && quiet > 3) foreach (var m in s.party) if (m.hp <= 0) m.hp = Mathf.Max(1, m.MaxHp / 6);   // friends get back up once it is safe
            string want = Boss ? "boss" : quiet < 6 && Foes.Count(f => f.Engaged) >= 3 ? "battle" : Sound.Track == "battle" && quiet < 6 ? "battle" : Game.I.Zone.track; Sound.Music(want);
            if (!falling && s.party.All(m => m.hp <= 0)) { falling = true; Game.I.Run(Defeat()); }
        }
        IEnumerator Defeat()
        {
            var p = UI.Page("Defeat"); UI.Backdrop(p, .5f); UI.Title(p, "The party has fallen", 64, new Rect(460, 440, 1000, 100), TMPro.TextAlignmentOptions.Center); Sound.Music(null); yield return new WaitForSecondsRealtime(1.8f); yield return UI.Fade(1, .7f); Destroy(p.gameObject);
            Clear(); yield return Game.I.WakeAtInn();
        }
        public static FieldEnemy Spawn(string id, Vector3 at, Bounds? home, bool boss = false) => Spawn(GameData.Enemies[id], at, home, boss);
        public static FieldEnemy Spawn(EnemyDef def, Vector3 at, Bounds? home, bool boss = false)
        {
            string id = def.id;
            if (!NavMesh.SamplePosition(at, out var h, 6, NavMesh.AllAreas)) return null; if (!boss && PlayerController.I) for (int i = 0; i < 8 && !Zone.Reachable(PlayerController.I.transform.position, h.position); i++) { var c = Random.insideUnitCircle * 4; if (NavMesh.SamplePosition(at + new Vector3(c.x, 0, c.y), out var o, 3, NavMesh.AllAreas)) h = o; }   // never on a ledge nobody can reach
            var g = new GameObject("Foe " + id); g.transform.position = h.position; g.transform.SetParent(Game.I.Zone.transform.parent ? Game.I.Zone.transform.parent : Game.I.Zone.transform); var e = g.AddComponent<FieldEnemy>(); e.Init(def, home); Foes.Add(e); if (boss) I.Boss = e; return e;
        }

        // ---------------------------------------------------------------- targeting
        public static FieldEnemy Nearest(Vector3 p, float range, Vector3? facing = null, float cone = 180) => Foes.Where(f => f && f.Alive && !f.Hidden && Flat(f.transform.position - p).magnitude - f.Radius < range && (facing == null || Vector3.Angle(facing.Value, Flat(f.transform.position - p)) < cone)).OrderBy(f => Flat(f.transform.position - p).sqrMagnitude).FirstOrDefault();
        public static Hero NearestHero(Vector3 p) => Heroes.Where(h => h && h.Alive).OrderBy(h => Flat(h.transform.position - p).sqrMagnitude * (h.Leader ? .7f : 1.2f)).FirstOrDefault();
        public static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
        public static bool Clear(Vector3 a, Vector3 b) => !NavMesh.Raycast(a, b, out _, NavMesh.AllAreas);

        // ---------------------------------------------------------------- feel
        public void HitStop(float t) { if (Settings.Shake.Value == 0 || Time.timeScale != 1) return; Time.timeScale = .06f; stopT = t; }
        public static Material FlatMaterial => flat ? flat : flat = new Material(Shader.Find("Sprites/Default"));
        public static void Burst(Vector3 p, Color c, int n = 10, float speed = 4, float size = .16f) => Sparks.Emit(p, c, n, speed, size);
    }
}
