using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Arrow, spell or enemy shot flying level with the ground.
    public class Projectile : MonoBehaviour
    {
        Vector3 vel; float life, radius; bool friendly, pierce; Action<FieldEnemy> hitFoe; Action<Hero> hitHero; Color color; string art; Fx pic; readonly HashSet<Component> done = new HashSet<Component>(); float trail; bool shines; static int lit; static Material glow; static MaterialPropertyBlock block; static readonly int Tint = Shader.PropertyToID("_Color");
        public static readonly List<Projectile> Live = new List<Projectile>(); public bool Hostile => !friendly; public Vector3 Velocity => vel;
        void OnEnable() => Live.Add(this); void OnDisable() { Live.Remove(this); if (shines) { shines = false; lit--; } if (pic) Destroy(pic.gameObject); }
        public static Projectile Fire(Vector3 from, Vector3 dir, float speed, float range, float radius, Color c, bool arrow, bool friendly, Action<FieldEnemy> foe, Action<Hero> hero, bool pierce = false, string art = null, float look = 0)
        {
            var g = new GameObject("Shot"); g.transform.position = from + Vector3.up * .8f; var p = g.AddComponent<Projectile>(); p.vel = Combat.Flat(dir).normalized * speed; p.life = range / speed; p.radius = radius; p.color = c; p.friendly = friendly; p.hitFoe = foe; p.hitHero = hero; p.pierce = pierce;
            art = art ?? (arrow ? "arrow" : "shade"); p.art = art; var pic = Fx.Play(art, g.transform.position, look > 0 ? look : arrow ? pierce ? 1.8f : .95f : Mathf.Max(.8f, radius * 1.9f), art == "shade" ? Color.Lerp(Color.white, c, .35f) : Color.white, Fx.Angle(p.vel), false, false, 14, 0, g.transform, true); p.pic = pic;
            var q = GroundMark.Plate(); q.transform.SetParent(g.transform, false); var r = q.GetComponent<Renderer>(); if (!glow) glow = new Material(Shader.Find("Sprites/Default")) { mainTexture = Resources.Load<Texture2D>("UI/glow") }; if (block == null) block = new MaterialPropertyBlock(); block.SetColor(Tint, new Color(c.r, c.g, c.b, .35f)); r.sharedMaterial = glow; r.SetPropertyBlock(block); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (arrow) { q.transform.rotation = Quaternion.LookRotation(Vector3.down, p.vel); q.transform.localScale = new Vector3(.2f, 1.7f, 1); } else { q.transform.localScale = Vector3.one * radius * 3; if (Camera.main) q.transform.rotation = Camera.main.transform.rotation; if (lit < 4) { p.shines = true; lit++; var l = g.AddComponent<Light>(); l.color = c; l.range = 5; l.intensity = 1.6f; } }   // a whole ring of shots needs no more than a few real lights
            return p;
        }
        void Update()
        {
            if (Combat.Paused) return; var from = transform.position; var step = vel * Time.deltaTime; life -= Time.deltaTime; var next = from + step;
            if (Physics.Raycast(next + Vector3.up * 2, Vector3.down, out var h, 5, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && h.point.y < next.y + 1.1f) next.y = Mathf.Lerp(next.y, h.point.y + .8f, Time.deltaTime * 14);
            transform.position = next; if ((trail += Time.deltaTime) > .03f) { trail = 0; Sparks.Emit(next, color, 1, .3f, radius * .5f, .3f); }
            if (life <= 0 || Physics.CheckSphere(next, .1f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) { Combat.Burst(next, color, 5, 2, .12f); if (life > 0) Fx.Play(art == "arrow" ? "dust" : "hit", next, .6f, art == "arrow" ? (Color?)null : color); Destroy(gameObject); return; }
            if (friendly) { foreach (var f in Combat.Foes.ToArray()) if (f && f.Alive && Combat.Flat(f.transform.position - next).magnitude < radius + f.Radius && Mathf.Abs(f.transform.position.y - next.y) < 3 && done.Add(f)) { hitFoe(f); if (!pierce) { Destroy(gameObject); return; } } }
            else foreach (var a in Combat.Heroes.ToArray()) if (a && a.Alive && Combat.Flat(a.transform.position - next).magnitude < radius + .35f && done.Add(a)) { hitHero(a); if (!a.Dodging) { Destroy(gameObject); return; } }
        }
    }
}
