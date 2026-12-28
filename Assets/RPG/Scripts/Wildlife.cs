using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Small animals about you: birds that drop in to peck and scatter, hares that bolt, frogs, crabs, butterflies. Only for looking at.
    public class Wildlife : MonoBehaviour
    {
        enum Way { Bird, Runner, Flutter, Hopper }
        class Beast { public Way way; public Sprite[] art; public Transform t; public SpriteRenderer sr; public Vector3 at, to, from; public float clock, wait, fly = -1, speed, seed; public bool leaving, left; }
        readonly List<Beast> all = new List<Beast>(); float next = .4f; string scene; public static Wildlife I; public int Count => all.Count; public IEnumerable<string> Kinds => all.Select(b => b.sr.sprite ? b.sr.sprite.texture.name : "");
        static readonly Dictionary<string, (string birds, string ground, string air, string night)> Who = new Dictionary<string, (string, string, string, string)>
        {
            { "game", ("gull pigeon sparrow", "", "butterfly1", "") }, { "Whisperwood", ("robin bluetit crow", "rabbit squirrel hare", "butterfly1 butterfly2 butterfly3", "rabbit hare") }, { "Greenhollow", ("sparrow crow robin", "rabbit hare", "butterfly1 butterfly3 dragonfly", "rabbit hare") },
            { "Saltcove", ("gull", "crab", "butterfly2", "crab") }, { "Frostpeak", ("snowbird crow", "hare", "", "hare") }, { "Suncleft", ("crow", "lizard sandhare", "", "sandhare") }, { "Fenmere", ("crow", "frog", "dragonfly dragonfly butterfly2", "frog") }
        };
        void Awake() { I = this; scene = Attraction.Region; }
        bool Life(out (string birds, string ground, string air, string night) w) { var l = RPG.Land.Of(scene); if (l != null) { w = l.Wildlife; return true; } return Who.TryGetValue(scene, out w); }
        static bool Seen(Vector3 p) { var c = Camera.main; if (!c) return false; var v = c.WorldToViewportPoint(p); return v.z > 0 && v.x > -.04f && v.x < 1.04f && v.y > -.04f && v.y < 1.04f; }
        static bool Land(Vector3 at, float r, out Vector3 p) { p = at; if (!NavMesh.SamplePosition(at, out var h, r, NavMesh.AllAreas) || !NavMesh.FindClosestEdge(h.position, out var e, NavMesh.AllAreas) || e.distance < .5f) return false; p = h.position; if (Physics.Raycast(p + Vector3.up * .8f, Vector3.down, out var g, 1.6f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) p.y = g.point.y; return true; }
        void Update()
        {
            var p = PlayerController.I; if (!p || !Game.I || !Life(out var w)) return; var me = p.transform.position; if ((next -= Time.deltaTime) < 0) { next = Random.Range(.5f, 1.3f); if (all.Count < 15) Bring(w, me); }
            var cam = Camera.main; if (!cam) return; for (int i = all.Count - 1; i >= 0; i--) { var b = all[i]; if (Move(b, me, cam)) continue; if (b.t) Destroy(b.t.gameObject); all.RemoveAt(i); }
        }
        void Bring((string birds, string ground, string air, string night) w, Vector3 me)
        {
            bool night = DayNight.IsNight, town = Crowd.Town(me); string list; Way way; float roll = Random.value; if (night) { list = town ? "" : w.night; way = Way.Runner; } else if (Shower.Wet > .3f && roll < .75f) return; else if (roll < .5f) { list = w.birds; way = Way.Bird; } else if (roll < .75f) { list = w.air; way = Way.Flutter; } else { list = town ? "" : w.ground; way = Way.Runner; } if (list.Length == 0) return;
            var names = list.Split(' '); string n = names[Random.Range(0, names.Length)]; if (n == "frog") way = Way.Hopper; Vector3 at = me; bool room = false; for (int i = 0; i < 5 && !room; i++) { var o = Random.insideUnitCircle.normalized * Random.Range(way == Way.Bird ? 5 : 10, 21); var q = me + new Vector3(o.x, 0, o.y); if (Physics.Raycast(q + Vector3.up * 14, Vector3.down, out var g, 28, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) q.y = g.point.y; room = Land(q, 2, out at); }   // on a stair the ground over there is not as high as here if (!room) return; if (way != Way.Bird && way != Way.Flutter && Seen(at)) return; if (way == Way.Flutter && Seen(at) && Random.value < .7f) return;
            var art = SpriteBank.Critter(n); if (art == null) return; int flock = way == Way.Bird ? n == "pigeon" || n == "sparrow" || n == "snowbird" ? Random.Range(2, 6) : Random.Range(1, 3) : way == Way.Flutter ? Random.Range(1, 3) : 1; var come = Quaternion.Euler(0, Random.Range(0, 360), 0) * Vector3.forward * 14 + Vector3.up * 9;
            for (int i = 0; i < flock; i++)
            {
                var c = Random.insideUnitCircle * 2.2f; if (i > 0 && !Land(at + new Vector3(c.x, 0, c.y), 1, out var _)) continue; Vector3 spot = at; if (i > 0) Land(at + new Vector3(c.x, 0, c.y), 1, out spot); var g = new GameObject(n); g.transform.SetParent(transform); var sr = g.AddComponent<SpriteRenderer>(); sr.sprite = art[0]; sr.sharedMaterial = PlayerController.I.sprite.material; sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; sr.receiveShadows = true;
                var b = new Beast { way = way, art = art, t = g.transform, sr = sr, to = spot, from = spot, wait = Random.Range(.5f, 3), seed = Random.value * 50, speed = way == Way.Runner ? n == "crab" ? 1.8f : 5.6f : 1 }; if (way == Way.Bird) { b.fly = 0; b.from = spot + come + Random.insideUnitSphere * 1.5f; g.transform.position = b.from; } else g.transform.position = spot + (way == Way.Flutter ? Vector3.up * 1.2f : Vector3.zero); b.at = g.transform.position; all.Add(b);
            }
        }
        /// One step of an animal's life. False once it has gone.
        bool Move(Beast b, Vector3 me, Camera cam)
        {
            float dt = Combat.Paused ? 0 : Time.deltaTime; b.clock += dt; var at = b.at; float d = Combat.Flat(at - me).magnitude; if (d > 36) return false; Sprite f = b.art[0]; float x = 0;
            if (b.way == Way.Bird)
            {
                if (b.fly >= 0)
                {
                    b.fly += dt / (b.leaving ? 2.1f : 1.7f); if (b.leaving && b.fly >= 1) return false; float k = b.leaving ? b.fly * b.fly : 1 - (1 - b.fly) * (1 - b.fly); var was = at; at = Vector3.Lerp(b.from, b.to, Mathf.Clamp01(k)); x = at.x - was.x; f = b.art[(int)(b.clock * 13) % 2 + 2]; if (b.fly >= 1) { b.fly = -1; at = b.to; b.wait = Random.Range(.4f, 2); }
                }
                else
                {
                    bool scared = d < 3.4f || Game.I.Fighting && d < 9 || b.clock > 26 + b.seed % 20 || DayNight.IsNight; if (scared) { b.leaving = true; b.fly = 0; b.from = at; var away = Combat.Flat(at - me).normalized; b.to = at + Quaternion.Euler(0, Random.Range(-40, 40), 0) * (away == Vector3.zero ? Vector3.right : away) * 17 + Vector3.up * 11; if (Random.value < .6f) Sparks.Emit(at + Vector3.up * .3f, new Color(1, 1, 1, .7f), 1, 1, .1f, .8f); }
                    else if ((b.wait -= dt) < 0) { b.wait = Random.Range(.5f, 2.4f); var c = Random.insideUnitCircle * .7f; if (Land(at + new Vector3(c.x, 0, c.y), .4f, out var hop)) { x = hop.x - at.x; b.from = at; b.to = hop; } }
                    if (b.to != at) { at = Vector3.MoveTowards(at, b.to, dt * 2.2f); f = b.art[0]; } else f = b.art[Mathf.Repeat(b.clock * 1.3f + b.seed, 3) < 1.4f && (int)(b.clock * 6 + b.seed) % 2 == 0 ? 1 : 0];
                }
            }
            else if (b.way == Way.Flutter)
            {
                if ((DayNight.IsNight || Shower.Wet > .4f) && d > 14) return false; if ((b.wait -= dt) < 0 || Combat.Flat(b.to - at).magnitude < .3f) { b.wait = Random.Range(1.5f, 4); var c = Random.insideUnitCircle * 3.5f; b.to = b.from + new Vector3(c.x, 0, c.y); } var was = at; bool dart = b.sr.sprite && b.art[0].texture.name.StartsWith("dragon"); at = Vector3.MoveTowards(at, new Vector3(b.to.x, at.y, b.to.z), dt * (dart ? 3.2f * Mathf.Max(0, Mathf.Sin(b.clock * 2 + b.seed)) : 1.1f)); at.y = b.from.y + 1 + Mathf.Sin(b.clock * (dart ? 1.2f : 3.4f) + b.seed) * .35f; x = at.x - was.x; f = b.art[(int)(b.clock * (dart ? 22 : 9)) % 2];
            }
            else
            {
                bool crawl = b.speed < 3, scared = d < (crawl ? 3 : 5.5f) || Game.I.Fighting && d < 10; if (scared && !b.left) { b.left = true; b.wait = 0; } var last = b.art[b.art.Length - 1]; if (b.wait > 0) b.wait -= dt; bool going = Combat.Flat(b.to - at).magnitude > .1f;
                if (!going && b.wait <= 0) { var away = b.left ? Quaternion.Euler(0, Random.Range(-50, 50), 0) * Combat.Flat(at - me).normalized * (crawl ? 2.5f : 8) : new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f)); if (Land(at + away, 1.5f, out var q) && Combat.Clear(at, q)) { b.to = q; b.from = at; } b.wait = b.left ? 0 : Random.Range(1, 4.5f); if (!scared && d > 9) b.left = false; }
                if (going) { float v = b.way == Way.Hopper ? 2.6f : b.left ? b.speed : b.speed * .4f; var was = at; at = Vector3.MoveTowards(at, b.to, dt * v); x = at.x - was.x; f = b.way == Way.Runner && b.art.Length == 3 ? b.art[Mathf.Abs(Mathf.Sin(b.clock * (crawl ? 9 : b.left ? 12 : 8))) > .4f ? 2 : 0] : b.art[(int)(b.clock * 8) % 2]; } else f = b.art.Length == 3 && Mathf.Repeat(b.clock * .4f + b.seed, 3) < 1.2f ? b.art[1] : b.art[0];
                float up = 0; if (going && !crawl) up = Mathf.Abs(Mathf.Sin(b.clock * (b.way == Way.Hopper ? 7 : b.left ? 12 : 8))) * (b.way == Way.Hopper ? .4f : b.left ? .2f : .12f); b.at = at; b.t.position = at + Vector3.up * up; b.sr.sprite = f; Turn(b, x, cam); return true;
            }
            b.at = b.t.position = at; if (b.way == Way.Bird && b.fly < 0 && b.to != at) b.t.position += Vector3.up * Mathf.Abs(Mathf.Sin(b.clock * 18)) * .09f; b.sr.sprite = f; Turn(b, x, cam); return true;
        }
        static void Turn(Beast b, float x, Camera cam) { b.sr.enabled = Vector3.Dot(b.t.position - cam.transform.position, cam.transform.forward) > 8; if (Mathf.Abs(x) > 1e-4f) b.sr.flipX = Vector3.Dot(new Vector3(x, 0, 0), cam.transform.right) < 0; b.t.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0); b.t.localScale = new Vector3(1, CameraRig.Tall(cam, b.t.position), 1); }
    }
}
