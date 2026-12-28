using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace RPG
{
    /// Thins scenery to a faint ghost when it covers the player, or stands near the lens and fills the middle of the picture. What has faded stays away until it has left the picture or
    /// no longer stands on the camera's side of the player, so nothing blinks. Ground and bridges only go when they really cover the player.
    public static class Veil
    {
        public class Piece
        {
            public Transform root; public Renderer[] rs; public Collider[] cols; public Renderer[] leaves; public SpriteRenderer[] icons; public bool walk, hide, shadowOnly, cling; public float fade, clear, back; public Material[][] own, ghost; public ShadowCastingMode[] cast;
            public Bounds Box { get { var b = rs[0].bounds; for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds); return b; } }
        }
        static readonly Dictionary<Transform, Piece> known = new Dictionary<Transform, Piece>(); static readonly HashSet<Piece> active = new HashSet<Piece>(); static readonly Dictionary<Material, Material> swaps = new Dictionary<Material, Material>();
        static readonly Collider[] near = new Collider[2048]; static readonly RaycastHit[] hits = new RaycastHit[128]; static MaterialPropertyBlock block; static float now = 10; const int Mask = ~(1 << 2 | 1 << 4);
        static readonly int Amount = Shader.PropertyToID("_Vanish"), Tint = Shader.PropertyToID("_TintColor"), Col = Shader.PropertyToID("_Color"), Foot = Shader.PropertyToID("_VeilFoot");
        static readonly string[] Ground = { "Bridge", "Pier", "Dock", "Stair", "Steps", "Road", "Quay", "Jetty" };
        /// Tests listen here: which piece, and whether it is going away.
        public static System.Action<Piece, bool> Changed; public static IEnumerable<Piece> Active => active;

        /// The whole object a part belongs to.
        public static Transform Root(Transform t) { while (t.parent != null && t.parent.name != "Scenery" && t.parent.name != "RPG") t = t.parent; return t; }
        static void Prepare()
        {
            foreach (var c in Cling.All) if (c.piece == null) { var rs = c.GetComponentsInChildren<Renderer>().Where(r => !(r is SpriteRenderer) && !(r is ParticleSystemRenderer) && !r.GetComponent<DoorMark>()).ToArray(); if (rs.Length == 0) continue; c.piece = new Piece { root = c.transform, rs = rs, cols = new Collider[0], leaves = new Renderer[0], cling = true, icons = c.GetComponentsInChildren<SpriteRenderer>() }; known[c.transform] = c.piece; c.owners = c.to.Where(t => t).Select(Of).Where(p => p != null).ToArray(); }
        }
        /// Things that hang on a building go and come back with it.
        static void Hanging(Vector3 player, Camera lens)
        {
            var cam = lens.transform.position; var to = player + Vector3.up - cam; float len = to.magnitude - .8f; var ray = new Ray(cam, to);
            foreach (var c in Cling.All)
            {
                if (c.piece == null) continue;
                bool want = false; foreach (var o in c.owners) want |= o.hide; if (!want && c.self) { var b = c.piece.Box; b.Expand(new Vector3(0, .1f, .2f)); want = b.IntersectRay(ray, out float at) && at < len; }
                if (want != c.piece.hide) { c.piece.hide = want; if (want) active.Add(c.piece); }
            }
        }

        static Piece Of(Transform t)
        {
            t = Root(t); if (known.TryGetValue(t, out var p)) return p;
            var rs = t.GetComponentsInChildren<Renderer>().Where(r => !(r is SpriteRenderer) && !(r is ParticleSystemRenderer) && !r.GetComponent<DoorMark>()).ToArray(); if (rs.Length == 0) return known[t] = null;
            return known[t] = new Piece { root = t, rs = rs, cols = t.GetComponentsInChildren<Collider>(), leaves = rs.Where(r => r.sharedMaterials.Any(m => m && (m.shader.name.Contains("Cutout")))).ToArray(), walk = Ground.Any(g => t.name.IndexOf(g, System.StringComparison.OrdinalIgnoreCase) >= 0) };
        }

        /// How much each piece near the sight line is in the way: 1 or more when it covers the player from side to side (a pole does not), otherwise the share of the middle of the picture.
        static Dictionary<Piece, float> Cover(Vector3 player, Camera lens, bool quick = false)
        {
            var cam = lens.transform.position; var side = lens.transform.right; var res = new Dictionary<Piece, float>(); var leafy = new HashSet<Piece>(); float depth = lens.WorldToViewportPoint(player + Vector3.up).z;
            Piece stood = Physics.Raycast(player + Vector3.up * .6f, Vector3.down, out var under, 2.5f, Mask, QueryTriggerInteraction.Ignore) && !(under.collider is TerrainCollider) ? Of(under.transform) : null;
            int n = Physics.OverlapCapsuleNonAlloc(cam, Vector3.Lerp(cam, player + Vector3.up, .92f), 10, near, Mask, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!(near[i] is TerrainCollider)) { var p = Of(near[i].transform); if (p != null && p.leaves.Length > 0) leafy.Add(p); }
            n = Physics.OverlapCapsuleNonAlloc(cam, Vector3.Lerp(cam, player + Vector3.up, .92f), 10, near, 1 << 2, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) { var t = VeilShape.Owner(near[i]); var p = t ? Of(t) : null; if (p != null && p.leaves.Length > 0) leafy.Add(p); }   // trees nobody can reach have no collider, only a shape
            var seen = new HashSet<Piece>(); int blocked = 0;
            void Ray(Vector3 to, float gap, float worth)
            {
                var d = to - cam; float len = d.magnitude - gap; d.Normalize(); seen.Clear(); int k = Physics.RaycastNonAlloc(cam, d, hits, len, Mask, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < k; i++) { var c = hits[i].collider; if (c is TerrainCollider || c.name.StartsWith("Keep") || c.name.StartsWith("Far ")) continue; var p = Of(c.transform); if (p != null) seen.Add(p); }
                k = Physics.RaycastNonAlloc(cam, d, hits, len, 1 << 2, QueryTriggerInteraction.Ignore); for (int i = 0; i < k; i++) { var t = VeilShape.Owner(hits[i].collider); var p = t ? Of(t) : null; if (p != null) seen.Add(p); }
                var ray = new Ray(cam, d); foreach (var p in leafy) foreach (var r in p.leaves) { if (!r) continue; var b = r.bounds; b.extents *= .84f; if (b.IntersectRay(ray, out float at) && at < len) { seen.Add(p); break; } }
                if (seen.Count > 0) blocked++; foreach (var p in seen) { res.TryGetValue(p, out float v); res[p] = v + worth; }
            }
            Ray(player + Vector3.up * .9f, .7f, 1); Ray(player + Vector3.up * 1.6f, .7f, 1); Ray(player + Vector3.up * .9f + side * .36f, .7f, 10); Ray(player + Vector3.up * .9f - side * .36f, .7f, 10);
            bool lost = blocked == 4; Ray(player + Vector3.up * .35f + side * .3f, .7f, 10); Ray(player + Vector3.up * .35f - side * .3f, .7f, 10);   // nothing of the player shows, even if no single piece covers all of them
            foreach (var p in res.Keys.ToList()) { float v = res[p], mid = v % 10; res[p] = (v >= 10 || lost) && mid >= 1 ? mid + (v >= 20 ? .5f : 0) : .001f; }   // the middle and at least one side
            if (!quick) for (int x = 0; x < 9; x++) for (int y = 0; y < 5; y++) Ray(lens.ViewportToWorldPoint(new Vector3(.18f + x * .08f, .36f + y * .1f, depth)), 9, 1 / 45f);
            if (!quick) for (int x = 0; x < 7; x++) for (int y = 0; y < 2; y++) Ray(lens.ViewportToWorldPoint(new Vector3(.14f + x * .12f, .1f + y * .12f, depth)), 7, .029f);   // the bottom of the picture, where a roof in front would lie over the prompts: five of the fourteen are enough
            foreach (var p in leafy) foreach (var r in p.leaves) if (r) { var b = r.bounds; b.extents *= .84f; if (b.SqrDistance(cam) < .5f) { res[p] = 3; break; } }   // the lens is in among the leaves, where no ray meets the outside of the crown
            foreach (var p in res.Keys.ToList()) if (p.cling || p == stood || p.walk && res[p] < 2.4f || res[p] < 2 && p.Box.max.y < player.y + 2.2f) res.Remove(p); return res;
        }
        static bool InWay(float v) => v >= .13f;
        public static IEnumerable<Renderer> Blockers(Vector3 player, Camera lens) 
        {
            var gone = Cover(player, lens).Where(k => InWay(k.Value)).Select(k => k.Key).ToList(); if (Application.isPlaying) return gone.SelectMany(p => p.rs);
            var roots = new HashSet<Transform>(gone.Select(p => p.root)); return gone.SelectMany(p => p.rs).Concat(Object.FindObjectsOfType<Cling>().Where(c => c.to.Any(t => t && roots.Contains(Root(t)))).SelectMany(c => c.GetComponentsInChildren<Renderer>()));
        }

        public static void Look(Vector3 player, Camera lens)
        {
            now += .1f; Prepare(); Shader.SetGlobalFloat(Foot, player.y); var cover = Cover(player, lens); float depth = lens.WorldToViewportPoint(player + Vector3.up).z;
            foreach (var p in active) if (p.hide && p.root && !p.cling) { if (cover.ContainsKey(p) || !p.walk && Ahead(p, lens, depth)) { p.clear = 0; continue; } if ((p.clear += .1f) < 1.15f) continue; if (Soon(p, player, lens)) { p.clear = .8f; continue; } p.hide = false; p.back = now; Changed?.Invoke(p, false); }
            foreach (var k in cover) if (InWay(k.Value) && !k.Key.hide && (k.Value >= 1 || now - k.Key.back > 2)) { k.Key.hide = true; k.Key.clear = 0; active.Add(k.Key); Changed?.Invoke(k.Key, true); }
            Coming(player, lens);
            foreach (var m in Mates) if (m && (m.position - player).sqrMagnitude < 30) Friend(m.position, lens, depth);
            Hanging(player, lens);
        }
        /// What will cover a walking player in a moment starts to go now, so they are never out of sight behind it while it thins.
        static void Coming(Vector3 player, Camera lens)
        {
            var went = player - last; last = player; went.y = 0; if (went.magnitude < .12f || went.magnitude > 1.2f) return; var o = went * 4.5f; var t = lens.transform; var home = t.position; t.position = home + o;
            try { foreach (var k in Cover(player + o, lens, true)) if (k.Value >= 1 && !k.Key.hide && now - k.Key.back > 1) { k.Key.hide = true; k.Key.clear = 0; active.Add(k.Key); Changed?.Invoke(k.Key, true); } } finally { t.position = home; }
        }
        static Vector3 last;
        /// Companions, so that a rock does not swallow them while the leader stands free.
        public static readonly List<Transform> Mates = new List<Transform>();
        static readonly Dictionary<Piece, int> over = new Dictionary<Piece, int>();
        static void Friend(Vector3 at, Camera lens, float depth)
        {
            var cam = lens.transform.position; var side = lens.transform.right; over.Clear(); if (lens.WorldToViewportPoint(at + Vector3.up).z < 2) return;
            for (int q = 0; q < 3; q++)
            {
                var d = at + Vector3.up * .8f + side * ((q - 1) * .34f) - cam; float len = d.magnitude - .8f; d.Normalize();
                for (int layer = 0; layer < 2; layer++) { int n = Physics.RaycastNonAlloc(cam, d, hits, len, layer == 0 ? Mask : 1 << 2, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) { var c = hits[i].collider; if (c is TerrainCollider || c.name.StartsWith("Keep") || c.name.StartsWith("Far ")) continue; var t = layer == 0 ? c.transform : VeilShape.Owner(c); var p = t ? Of(t) : null; if (p == null) continue; over.TryGetValue(p, out int was); over[p] = was | 1 << q; } }
            }
            // only what stands well in front of the leader too: that stays away until it is passed, so nothing blinks
            foreach (var k in over) { var p = k.Key; if (k.Value != 7 || p.hide || p.walk || p.cling || now - p.back < 2 || lens.WorldToViewportPoint(p.Box.center).z > depth - 1) continue; p.hide = true; p.clear = 0; active.Add(p); Changed?.Invoke(p, true); }
        }
        /// How much of the picture a piece takes up, 0 to 1.
        static float Share(Piece p, Camera lens)
        {
            var b = p.Box; float x0 = 1, x1 = 0, y0 = 1, y1 = 0; for (int i = 0; i < 8; i++) { var v = lens.WorldToViewportPoint(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1))); if (v.z < .5f) return 1; x0 = Mathf.Min(x0, v.x); x1 = Mathf.Max(x1, v.x); y0 = Mathf.Min(y0, v.y); y1 = Mathf.Max(y1, v.y); }
            return Mathf.Clamp01(Mathf.Min(1, x1) - Mathf.Max(0, x0)) * Mathf.Clamp01(Mathf.Min(1, y1) - Mathf.Max(0, y0));
        }
        /// Would it cover the player again within the next few steps? Then it stays away, so it does not come back only to go again.
        static bool Soon(Piece p, Vector3 player, Camera lens)
        {
            var t = lens.transform; var home = t.position; var f = t.forward; f.y = 0; f.Normalize(); bool hit = false;
            foreach (var d in new[] { t.right, -t.right, f, -f }) for (int k = 1; k <= 3 && !hit; k++) { var o = d * (k * 1.6f); t.position = home + o; hit = Cover(player + o, lens).TryGetValue(p, out float v) && v >= 1; } t.position = home; return hit;
        }
        /// Still in the picture and on the camera's side of the player.
        static bool Ahead(Piece p, Camera lens, float depth)
        {
            var b = p.Box; if (lens.WorldToViewportPoint(b.center).z > depth - .8f) return false; float x0 = 9, x1 = -9, y0 = 9, y1 = -9;
            for (int i = 0; i < 8; i++) { var v = lens.WorldToViewportPoint(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1))); if (v.z < 1) return true; x0 = Mathf.Min(x0, v.x); x1 = Mathf.Max(x1, v.x); y0 = Mathf.Min(y0, v.y); y1 = Mathf.Max(y1, v.y); }
            return x1 > -.03f && x0 < 1.03f && y1 > .02f && y0 < 1.03f;
        }

        public static void Step(float by)
        { active.RemoveWhere(p => { if (!p.root) return true; float to = p.hide ? 1 : 0; if (p.fade == to) return !p.hide; p.fade = Mathf.MoveTowards(p.fade, to, p.hide ? by * 1.4f : by); Show(p); return p.fade == 0 && !p.hide; }); if (Camera.main) Draw(Camera.main); }
        static void Show(Piece p)
        {
            if (block == null) block = new MaterialPropertyBlock();
            if (p.own == null) { p.own = p.rs.Select(r => r.sharedMaterials).ToArray(); p.ghost = p.own.Select(m => m.Select(Ghost).ToArray()).ToArray(); p.cast = p.rs.Select(r => r.shadowCastingMode).ToArray(); for (int i = 0; i < p.rs.Length; i++) p.rs[i].sharedMaterials = p.own[i].Select(Swap).ToArray(); }
            bool gone = p.fade >= 1; float f = Mathf.SmoothStep(0, 1, p.fade);
            if (p.icons != null) foreach (var s in p.icons) if (s) { var c = s.color; c.a = 1 - f; s.color = c; }
            for (int i = 0; i < p.rs.Length; i++)
            {
                var r = p.rs[i]; if (!r) continue; if (r.TryGetComponent<Halo>(out var halo)) { halo.dim = 1 - f; continue; } if (gone != p.shadowOnly) r.shadowCastingMode = gone ? ShadowCastingMode.ShadowsOnly : p.cast[i];
                if (p.fade <= 0) { r.sharedMaterials = p.own[i]; r.SetPropertyBlock(null); continue; }
                block.Clear(); block.SetFloat(Amount, f); var m = p.own[i].Length > 0 ? p.own[i][0] : null; if (m && m.renderQueue >= 2900) { if (m.HasProperty(Tint)) block.SetColor(Tint, m.GetColor(Tint) * (1 - f)); else if (m.HasProperty(Col)) { var c = m.GetColor(Col); block.SetColor(Col, m.shader.name == "RPG/Halo" ? c * (1 - f) : new Color(c.r, c.g, c.b, c.a * (1 - f))); } } r.SetPropertyBlock(block);
            }
            p.shadowOnly = gone; if (p.fade <= 0) p.own = null;
        }
        static readonly Dictionary<Material, Material> ghosts = new Dictionary<Material, Material>(); static CommandBuffer draw; static Camera drawn;
        /// A faint see-through copy, so a faded house can still be made out. Glass, glows and leaves have none.
        /// Leaves and grass are drawn on cards: their ghosts must be cut out too, or bare squares hang in the air.
        static bool Cut(Material m) => m.shader.name.Contains("Cutout") || m.IsKeywordEnabled("_ALPHATEST_ON") || !m.shader.name.StartsWith("RPG/Vanish") && m.GetTag("RenderType", false) == "TransparentCutout";
        static Material Ghost(Material m)
        {
            if (!m || m.renderQueue >= 2900) return null; if (ghosts.TryGetValue(m, out var g) && g) return g; g = new Material(Shader.Find("RPG/Ghost")) { name = m.name + " (ghost)" }; if (m.HasProperty("_MainTex")) { g.mainTexture = m.mainTexture; g.mainTextureScale = m.mainTextureScale; g.mainTextureOffset = m.mainTextureOffset; }
            if (m.HasProperty(Col)) g.SetColor(Col, m.GetColor(Col)); if (Cut(m)) g.SetFloat("_Cutoff", .4f); return ghosts[m] = g;
        }
        /// Draws every faded piece over the finished picture: first the depth of all of them, then the nearest surface only.
        static void Draw(Camera lens)
        {
            if (drawn != lens || draw == null) { draw = new CommandBuffer { name = "Faded buildings" }; lens.AddCommandBuffer(CameraEvent.AfterForwardAlpha, draw); drawn = lens; } draw.Clear();
            for (int pass = 0; pass < 2; pass++) foreach (var p in active) { if (p.ghost == null || p.fade <= 0) continue; float f = Mathf.SmoothStep(0, 1, p.fade), high = Mathf.Lerp(1, .3f, Mathf.InverseLerp(.18f, .5f, Share(p, lens))); for (int i = 0; i < p.rs.Length; i++) { if (!p.rs[i] || !p.rs[i].enabled) continue; for (int k = 0; k < p.ghost[i].Length; k++) if (p.ghost[i][k]) { draw.SetGlobalFloat("_GhostFade", f); draw.SetGlobalFloat("_GhostHigh", high); draw.DrawRenderer(p.rs[i], p.ghost[i][k], k, pass); } } }
        }
        /// The same look in a shader that can fade. Our own village shaders already can, and glass and glows fade by colour.
        static Material Swap(Material m)
        {
            if (!m || m.renderQueue >= 2900 || m.HasProperty(Amount)) return m; if (swaps.TryGetValue(m, out var s) && s) return s; string was = m.shader.name; bool std = was.StartsWith("Standard"), cut = was.Contains("Cutout") || m.IsKeywordEnabled("_ALPHATEST_ON");
            s = new Material(m) { shader = Shader.Find(std ? "RPG/Vanish" : "RPG/Vanish Matte"), name = m.name + " (fading)", renderQueue = -1 }; if (!cut) s.SetFloat("_Cutoff", 0); if (!m.HasProperty(Col)) s.SetColor(Col, Color.white);
            if (std) { if (!m.IsKeywordEnabled("_NORMALMAP")) s.SetTexture("_BumpMap", null); if (!m.IsKeywordEnabled("_EMISSION")) s.SetColor("_EmissionColor", Color.black); } else { if (!m.HasProperty("_BumpMap")) s.SetTexture("_BumpMap", null); s.SetFloat("_Lit", was.Contains("Self-Illumin") ? 1 : 0); }
            return swaps[m] = s;
        }
        public static void Clear() { foreach (var s in swaps.Values) if (s) Object.Destroy(s); swaps.Clear(); known.Clear(); active.Clear(); foreach (var g in ghosts.Values) if (g) Object.Destroy(g); ghosts.Clear(); if (draw != null) { if (drawn) drawn.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, draw); draw.Release(); draw = null; } }
    }
}
