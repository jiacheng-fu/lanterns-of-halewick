using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// A snapping bramble: it lies open like a hand and shuts on whatever stops to eat. People walk over it unharmed. Afterwards it needs a while to open again.
    public class Bramble : MonoBehaviour
    {
        public static readonly List<Bramble> All = new List<Bramble>(); public const float Reach = 2.3f; public Transform open, shut; public float regrow = 20; bool own; public bool Own => own; float t; int state;   // 0 open, 1 shut, 2 growing
        public bool Set => state == 0; void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this); void Start() => Show();
        public static Bramble Near(Vector3 p, float r) { Bramble best = null; foreach (var b in All) if (b && b.Set) { float d = Combat.Flat(b.transform.position - p).magnitude; if (d < r) { r = d; best = b; } } return best; }
        /// Thorn honey brings a small one along, for one use.
        public static Bramble Grow(Vector3 at) { var p = Resources.Load<GameObject>("Tangle/Bramble"); if (!p) return null; var b = Instantiate(p, at, Quaternion.identity).GetComponent<Bramble>(); b.own = true; b.state = 0; b.transform.localScale = Vector3.one * .3f; return b; }
        void Show() { if (open) open.gameObject.SetActive(state != 1); if (shut) shut.gameObject.SetActive(state == 1); }
        public void Snap()
        {
            if (!Set) return; state = 1; t = 0; Show(); int n = 0; foreach (var f in Combat.Foes.ToList()) if (f && f.Alive && !f.Hidden && !f.def.rooted && Combat.Flat(f.transform.position - transform.position).magnitude < Reach + f.Radius * .5f) { f.Snared(own ? .1f : .15f); n++; }
            Sound.Play("break", .9f); Sound.Any("wood", 1, .9f); Combat.Burst(transform.position + Vector3.up * .6f, new Color(.45f, .65f, .25f), 34, 5, .24f); CameraRig.Kick(.3f); var s = Game.I.State; if (n > 0) { s.Count("snared", 1); if (s.Active("tw1") && s.Count("burr") < 3) { s.Add("burr"); UI.Toast("Found " + GameData.Items["burr"].name, "burr"); } }
        }
        void Update()
        {
            if (Combat.Paused) return; float dt = Time.deltaTime; t += dt; if (own && state == 0) { transform.localScale = Vector3.one * Mathf.Lerp(.3f, .85f, t * 4); if (t > 9) Destroy(gameObject); return; }
            if (state == 1) { float k = Mathf.Clamp01(t / .12f); shut.localScale = new Vector3(1.5f - .5f * k, .3f + .7f * k, 1.5f - .5f * k); if (t > 6) { if (own) { Destroy(gameObject); return; } state = 2; t = 0; Show(); } }
            else if (state == 2) { open.localScale = Vector3.one * Mathf.Lerp(.25f, 1, t / regrow); if (t > regrow) { state = 0; open.localScale = Vector3.one; Combat.Burst(transform.position + Vector3.up * .3f, new Color(.55f, .8f, .3f), 10, 2, .16f); } }
        }
    }
}
