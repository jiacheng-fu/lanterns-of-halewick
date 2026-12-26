using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace RPG
{
    /// Fades out scenery that covers the player, or stands near the lens and fills the middle of the picture. What has faded stays away until it has left the picture or
    /// no longer stands on the camera's side of the player, so nothing blinks. Ground and bridges only go when they really cover the player.
    public static class Veil
    {
        public class Piece
        {
            public Transform root; public Renderer[] rs; public Collider[] cols; public Renderer[] leaves; public bool walk, hide, shadowOnly; public float fade, clear, back; public Material[][] own; public ShadowCastingMode[] cast;
            public Bounds Box { get { var b = rs[0].bounds; for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds); return b; } }
        }
        static readonly Dictionary<Transform, Piece> known = new Dictionary<Transform, Piece>(); static readonly HashSet<Piece> active = new HashSet<Piece>(); static readonly Dictionary<Material, Material> swaps = new Dictionary<Material, Material>();
        static readonly Collider[] near = new Collider[2048]; static readonly RaycastHit[] hits = new RaycastHit[128]; static MaterialPropertyBlock block; static float now = 10; const int Mask = ~(1 << 2 | 1 << 4);
        static readonly int Amount = Shader.PropertyToID("_Vanish"), Tint = Shader.PropertyToID("_TintColor"), Col = Shader.PropertyToID("_Color");
        static readonly string[] Ground = { "Bridge", "Pier", "Dock", "Stair", "Steps", "Road", "Quay", "Jetty" };
        /// Tests listen here: which piece, and whether it is going away.
        public static System.Action<Piece, bool> Changed; public static IEnumerable<Piece> Active => active;

        static Piece Of(Transform t)
        {
            while (t.parent != null && t.parent.name != "Scenery" && t.parent.name != "RPG") t = t.parent; if (known.TryGetValue(t, out var p)) return p;
            var rs = t.GetComponentsInChildren<Renderer>().Where(r => !(r is SpriteRenderer) && !(r is ParticleSystemRenderer)).ToArray(); if (rs.Length == 0) return known[t] = null;
            return known[t] = new Piece { root = t, rs = rs, cols = t.GetComponentsInChildren<Collider>(), leaves = rs.Where(r => r.sharedMaterial && r.sharedMaterial.shader.name.Contains("Cutout")).ToArray(), walk = Ground.Any(g => t.name.IndexOf(g, System.StringComparison.OrdinalIgnoreCase) >= 0) };
        }

        /// How much each piece near the sight line is in the way: 1 or more when it covers the player from side to side (a pole does not), otherwise the share of the middle of the picture.
        static Dictionary<Piece, float> Cover(Vector3 player, Camera lens)
        {
            var cam = lens.transform.position; var side = lens.transform.right; var res = new Dictionary<Piece, float>(); var leafy = new HashSet<Piece>(); float depth = lens.WorldToViewportPoint(player + Vector3.up).z;
            Piece stood = Physics.Raycast(player + Vector3.up * .6f, Vector3.down, out var under, 2.5f, Mask, QueryTriggerInteraction.Ignore) && !(under.collider is TerrainCollider) ? Of(under.transform) : null;
            int n = Physics.OverlapCapsuleNonAlloc(cam, Vector3.Lerp(cam, player + Vector3.up, .92f), 7, near, Mask, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!(near[i] is TerrainCollider)) { var p = Of(near[i].transform); if (p != null && p.leaves.Length > 0) leafy.Add(p); }
            var seen = new HashSet<Piece>();
            void Ray(Vector3 to, float gap, float worth)
            {
                var d = to - cam; float len = d.magnitude - gap; d.Normalize(); seen.Clear(); int k = Physics.RaycastNonAlloc(cam, d, hits, len, Mask, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < k; i++) { var c = hits[i].collider; if (c is TerrainCollider || c.name.StartsWith("Keep")) continue; var p = Of(c.transform); if (p != null) seen.Add(p); }
                var ray = new Ray(cam, d); foreach (var p in leafy) foreach (var r in p.leaves) { if (!r) continue; var b = r.bounds; b.extents *= .72f; if (b.IntersectRay(ray, out float at) && at < len) { seen.Add(p); break; } }
                foreach (var p in seen) { res.TryGetValue(p, out float v); res[p] = v + worth; }
            }
            Ray(player + Vector3.up * .9f, .7f, 1); Ray(player + Vector3.up * 1.6f, .7f, 1); Ray(player + Vector3.up * .9f + side * .6f, .7f, 10); Ray(player + Vector3.up * .9f - side * .6f, .7f, 10);
            foreach (var p in res.Keys.ToList()) { float v = res[p], mid = v % 10; res[p] = v >= 10 && mid >= 1 ? mid + (v >= 20 ? .5f : 0) : .001f; }   // the middle and at least one side
            for (int x = 0; x < 9; x++) for (int y = 0; y < 5; y++) Ray(lens.ViewportToWorldPoint(new Vector3(.18f + x * .08f, .36f + y * .1f, depth)), 9, 1 / 45f);
            foreach (var p in res.Keys.ToList()) if (p == stood || p.walk && res[p] < 2.4f || res[p] < 2 && p.Box.max.y < player.y + 2.2f) res.Remove(p); return res;
        }
        static bool InWay(float v) => v >= .13f;
        public static IEnumerable<Renderer> Blockers(Vector3 player, Camera lens) => Cover(player, lens).Where(k => InWay(k.Value)).SelectMany(k => k.Key.rs);

        public static void Look(Vector3 player, Camera lens)
        {
            now += .1f; var cover = Cover(player, lens); float depth = lens.WorldToViewportPoint(player + Vector3.up).z;
            foreach (var p in active) if (p.hide && p.root) { if (cover.ContainsKey(p) || !p.walk && Ahead(p, lens, depth)) { p.clear = 0; continue; } if ((p.clear += .1f) < 1.15f) continue; p.hide = false; p.back = now; Changed?.Invoke(p, false); }
            foreach (var k in cover) if (InWay(k.Value) && !k.Key.hide && (k.Value >= 1 || now - k.Key.back > 2)) { k.Key.hide = true; k.Key.clear = 0; active.Add(k.Key); Changed?.Invoke(k.Key, true); }
        }
        /// Still in the picture and on the camera's side of the player.
        static bool Ahead(Piece p, Camera lens, float depth)
        {
            var b = p.Box; if (lens.WorldToViewportPoint(b.center).z > depth - .8f) return false; float x0 = 9, x1 = -9, y0 = 9, y1 = -9;
            for (int i = 0; i < 8; i++) { var v = lens.WorldToViewportPoint(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1))); if (v.z < 1) return true; x0 = Mathf.Min(x0, v.x); x1 = Mathf.Max(x1, v.x); y0 = Mathf.Min(y0, v.y); y1 = Mathf.Max(y1, v.y); }
            return x1 > -.03f && x0 < 1.03f && y1 > .02f && y0 < 1.03f;
        }

        public static void Step(float by)
        { active.RemoveWhere(p => { if (!p.root) return true; float to = p.hide ? 1 : 0; if (p.fade == to) return !p.hide; p.fade = Mathf.MoveTowards(p.fade, to, by); Show(p); return p.fade == 0 && !p.hide; }); }
        static void Show(Piece p)
        {
            if (block == null) block = new MaterialPropertyBlock();
            if (p.own == null) { p.own = p.rs.Select(r => r.sharedMaterials).ToArray(); p.cast = p.rs.Select(r => r.shadowCastingMode).ToArray(); for (int i = 0; i < p.rs.Length; i++) p.rs[i].sharedMaterials = p.own[i].Select(Swap).ToArray(); }
            bool gone = p.fade >= 1; float f = Mathf.SmoothStep(0, 1, p.fade);
            for (int i = 0; i < p.rs.Length; i++)
            {
                var r = p.rs[i]; if (!r) continue; if (gone != p.shadowOnly) r.shadowCastingMode = gone ? ShadowCastingMode.ShadowsOnly : p.cast[i];
                if (p.fade <= 0) { r.sharedMaterials = p.own[i]; r.SetPropertyBlock(null); continue; }
                block.Clear(); block.SetFloat(Amount, f); var m = p.own[i].Length > 0 ? p.own[i][0] : null; if (m && m.renderQueue >= 2900) { if (m.HasProperty(Tint)) block.SetColor(Tint, m.GetColor(Tint) * (1 - f)); else if (m.HasProperty(Col)) { var c = m.GetColor(Col); block.SetColor(Col, m.shader.name == "RPG/Halo" ? c * (1 - f) : new Color(c.r, c.g, c.b, c.a * (1 - f))); } } r.SetPropertyBlock(block);
            }
            p.shadowOnly = gone; if (p.fade <= 0) p.own = null;
        }
        /// The same look in a shader that can fade. Our own village shaders already can, and glass and glows fade by colour.
        static Material Swap(Material m)
        {
            if (!m || m.renderQueue >= 2900 || m.HasProperty(Amount)) return m; if (swaps.TryGetValue(m, out var s) && s) return s; string was = m.shader.name; bool std = was.StartsWith("Standard"), cut = was.Contains("Cutout") || m.IsKeywordEnabled("_ALPHATEST_ON");
            s = new Material(m) { shader = Shader.Find(std ? "RPG/Vanish" : "RPG/Vanish Matte"), name = m.name + " (fading)", renderQueue = -1 }; if (!cut) s.SetFloat("_Cutoff", 0); if (!m.HasProperty(Col)) s.SetColor(Col, Color.white);
            if (std) { if (!m.IsKeywordEnabled("_NORMALMAP")) s.SetTexture("_BumpMap", null); if (!m.IsKeywordEnabled("_EMISSION")) s.SetColor("_EmissionColor", Color.black); } else { if (!m.HasProperty("_BumpMap")) s.SetTexture("_BumpMap", null); s.SetFloat("_Lit", was.Contains("Self-Illumin") ? 1 : 0); }
            return swaps[m] = s;
        }
        public static void Clear() { foreach (var s in swaps.Values) if (s) Object.Destroy(s); swaps.Clear(); known.Clear(); active.Clear(); }
    }
}
