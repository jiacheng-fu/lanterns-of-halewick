using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RPG
{
    /// A pot of honey where it broke. Whatever eats comes to it and forgets about you for a while. Two at one pot fall out over it, and a bramble under it shuts on them.
    public class Honey : MonoBehaviour
    {
        public const string Pot = "honeypot"; public const float Smell = 11, Range = 9, Rest = 7; public static readonly List<Honey> All = new List<Honey>(); static float next; public static float Last = -99; static GameState S => Game.I.State;
        Vector3 from, to; float age, left = 7; bool down; Transform pic; Renderer disc; public Bramble trap; public bool Down => down; public Vector3 At => transform.position; float licked;
        /// The pot is on the belt from the day the goblins hand one over.
        public static bool Known => Game.I != null && (S.Q("tw1") != null || S.Count(Pot) > 0); public static float Cooling => Mathf.Clamp01((next - Time.time) / Rest); public static bool Thorns => Game.I != null && S.Done("tw4");
        void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this);

        public static bool Throw(Hero by, Vector3 way)
        {
            if (!Known) return false; void No(string s) { CombatHud.Say(by.transform.position, s, UI.Dim); Sound.Play("cancel", .5f); } if (S.Count(Pot) == 0) { No("No honey pots"); return false; } if (Time.time < next) return false; if (by.Busy || by.Dodging) return false;
            var at = Aim(by, way, out var hole); S.Remove(Pot); S.Count("honey", 1); next = Time.time + Rest; Last = Time.time; by.Look(way); var g = new GameObject("Honey pot"); g.transform.position = by.transform.position + Vector3.up; var o = g.AddComponent<Honey>(); o.from = g.transform.position; o.to = at; o.trap = hole; var s = new GameObject("Picture", typeof(SpriteRenderer)); s.transform.SetParent(g.transform, false); s.GetComponent<SpriteRenderer>().sprite = UI.Icon(Pot); s.transform.localScale = Vector3.one * .55f; o.pic = s.transform; Sound.Any("swing", 3, .5f); return true;
        }
        /// Where a pot thrown that way comes down. A bramble that is close to the spot draws it in.
        public static Vector3 Aim(Hero by, Vector3 way, out Bramble hole)
        {
            float far = Mathf.Clamp(way.magnitude, 1.5f, Range); var at = by.transform.position + Combat.Flat(way).normalized * far; hole = Bramble.Near(at, 2.8f); if (hole) return hole.transform.position; return UnityEngine.AI.NavMesh.SamplePosition(at, out var h, 3, UnityEngine.AI.NavMesh.AllAreas) ? h.position : at;
        }
        void Update()
        {
            if (Combat.Paused) return; float dt = Time.deltaTime; age += dt; if (!down)
            {
                float k = Mathf.Clamp01(age / .5f); transform.position = Vector3.Lerp(from, to, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 2.2f; if (Camera.main) pic.rotation = Camera.main.transform.rotation * Quaternion.Euler(0, 0, age * 500); if (k < 1) return;
                down = true; age = 0; if (Combat.I.Boss && Combat.I.Boss.Sweet) left = 16; Destroy(pic.gameObject); transform.position = to; disc = GroundMark.Disc(transform, new Color(1, .66f, .16f, .8f)); disc.transform.localScale = Vector3.one * 1.7f; disc.transform.localPosition = Vector3.up * .06f; Sound.Any("wood", 1, .5f); Sound.Play("m_slime", .35f, .2f); Combat.Burst(to + Vector3.up * .3f, new Color(1, .7f, .2f), 26, 4, .2f); if (!trap && Thorns) trap = Bramble.Grow(to); return;
            }
            left -= dt; if (disc) { var c = disc.material.color; c.a = .8f * Mathf.Clamp01(left); disc.material.color = c; } if (Random.value < dt * 7) Sparks.Emit(to + new Vector3(Random.Range(-.7f, .7f), .1f, Random.Range(-.7f, .7f)), new Color(1, .78f, .3f), 1, .7f, .14f, .9f); if (left <= 0) { Destroy(gameObject); return; }
        }
        /// Somebody is eating here. A bramble waits for that.
        public void Licked(float dt) { licked += dt; left = Mathf.Max(left, .6f); if (trap && trap.Set && licked > .7f) { trap.Snap(); left = Mathf.Min(left, .4f); } }
        /// A pot for a bramble is in the air or has just come down near here.
        public static bool Meant(Vector3 p, Honey not) => All.Count > 0 && Aimed(p, not); static bool Aimed(Vector3 p, Honey not) { foreach (var h in All) if (h && h != not && (h.trap ? h.trap.Set : !h.down && Thorns) && Combat.Flat(h.to - p).magnitude < Smell) return true; return false; }
        public static Honey Best(Vector3 p, float reach) { Honey best = null; float near = reach; foreach (var h in All) if (h && h.down) { float d = Combat.Flat(h.At - p).magnitude; if (d < near) { near = d; best = h; } } return best; }

        /// For tests: how a computer uses the pot against something that can only be beaten with it. Null when there is nothing to do.
        public static Vector3? Bot(Hero me)
        {
            var boss = Combat.I.Boss; if (!boss || !boss.Sweet || boss.Broken || boss.Wary || S.Count(Pot) == 0 || Cooling > 0 || All.Count > 0) return null; var hole = Bramble.All.Where(b => b && b.Set).OrderBy(b => (b.transform.position - boss.transform.position).sqrMagnitude).FirstOrDefault(); if (!hole) return null;
            var way = Combat.Flat(hole.transform.position - me.transform.position); if (way.magnitude > Range - .5f) return way.normalized; if (Random.value < Time.deltaTime * 1.5f * Combat.BotSkill) Throw(me, way); return null;
        }
    }
}
