using System;
using UnityEngine;

namespace RPG
{
    /// Warning shape on the ground. It fills up, then the attack lands.
    public class GroundMark : MonoBehaviour
    {
        static Texture2D disc, bar; Renderer edge, fill; float t, time; Action land; bool line; Vector3 size; FieldEnemy owner;
        static Texture2D Tex(bool round)
        {
            var x = new Texture2D(128, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < 128; i++) for (int j = 0; j < 128; j++)
            { float u = Mathf.Abs(i - 63.5f) / 63.5f, v = Mathf.Abs(j - 63.5f) / 63.5f, r = round ? Mathf.Sqrt(u * u + v * v) : Mathf.Max(u, v), a = r > 1 ? 0 : .34f + .66f * Mathf.InverseLerp(.86f, .97f, r); if (round) a *= Mathf.InverseLerp(1, .98f, r); x.SetPixel(i, j, new Color(1, 1, 1, a)); }
            x.Apply(); return x;
        }
        static Shader paint, under; static readonly int Rim = Shader.PropertyToID("_Rim"); static Mesh flat;
        /// A flat square with nothing to bump into.
        public static GameObject Plate() { if (!flat) { var o = GameObject.CreatePrimitive(PrimitiveType.Quad); flat = o.GetComponent<MeshFilter>().sharedMesh; DestroyImmediate(o); } var q = new GameObject("Plate"); q.AddComponent<MeshFilter>().sharedMesh = flat; q.AddComponent<MeshRenderer>(); return q; }
        static Renderer Quad(Transform p, Texture2D x, Color c)
        { var q = Plate(); q.transform.SetParent(p, false); q.transform.localRotation = Quaternion.Euler(90, 0, 0); var r = q.GetComponent<Renderer>(); if (!paint) paint = Shader.Find("RPG/GroundMark"); r.sharedMaterial = new Material(paint) { mainTexture = x, color = c }; q.AddComponent<Shed>().what = r.sharedMaterial; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; return r; }
        public static Renderer Disc(Transform p, Color c) { if (!disc) disc = Tex(true); return Quad(p, disc, c); }
        /// A warning has a pale rim, and shows faintly on the grass that covers it.
        static Renderer Warn(Transform p, Texture2D x, Color c, bool rim)
        { var r = Quad(p, x, c); if (!under) under = Shader.Find("RPG/GroundMark Under"); var top = r.sharedMaterial; if (rim) top.SetFloat(Rim, x == disc ? 1 : 2); if (under) { var low = new Material(under) { mainTexture = x, color = c }; if (rim) low.SetFloat(Rim, x == disc ? 1 : 2); r.sharedMaterials = new[] { top, low }; r.gameObject.AddComponent<Shed>().what = low; } return r; }
        static void Tint(Renderer r, Color c) { foreach (var m in r.sharedMaterials) m.color = c; }
        static GroundMark Make(Vector3 at, float time, Action land, FieldEnemy owner)
        { var g = new GameObject("Mark"); var m = g.AddComponent<GroundMark>(); m.time = time; m.land = land; m.owner = owner; Vector3 n = Vector3.up; if (Physics.Raycast(at + Vector3.up * 1.5f, Vector3.down, out var h, 4, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) { n = h.normal; at.y = Mathf.Max(at.y, h.point.y); } g.transform.position = at + n * .07f; g.transform.up = n; return m; }
        public static GroundMark Circle(Vector3 at, float radius, float time, FieldEnemy owner, Action land)
        { var m = Make(at, time, land, owner); if (!disc) disc = Tex(true); m.size = Vector3.one * radius * 2; m.edge = Warn(m.transform, disc, Comfort.Danger(false, .55f), true); m.fill = Warn(m.transform, disc, Comfort.Danger(true, .5f), false); m.edge.transform.localScale = m.size; m.fill.transform.localScale = Vector3.zero; return m; }
        public static GroundMark Line(Vector3 from, Vector3 dir, float length, float width, float time, FieldEnemy owner, Action land)
        { var m = Make(from, time, land, owner); if (!bar) bar = Tex(false); m.line = true; m.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(dir, m.transform.up), m.transform.up); for (float least = length * .4f; length - .8f > least && !Physics.Raycast(m.transform.TransformPoint(0, 0, length) + Vector3.up * 2, Vector3.down, 4.5f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore); length -= .8f) { }   /* a mark stops where the ground does */ m.size = new Vector3(width, length, 1); m.edge = Warn(m.transform, bar, Comfort.Danger(false, .5f), true); m.fill = Warn(m.transform, bar, Comfort.Danger(true, .5f), false); m.edge.transform.localScale = m.size; m.edge.transform.localPosition = Vector3.forward * length / 2; m.fill.transform.localScale = Vector3.zero; return m; }
        /// The other way round: everything in the ring is hit, except for small pools of light.
        public static GroundMark Dark(Vector3 at, float radius, System.Collections.Generic.List<Vector3> pools, float wide, float time, FieldEnemy owner, Action land)
        {
            var m = Circle(at, radius, time, owner, land); Tint(m.edge, new Color(.04f, .02f, .1f, .6f)); Tint(m.fill, new Color(.02f, .01f, .06f, .7f)); m.pools = pools; m.wide = wide;
            foreach (var p in pools) foreach (float r in new[] { 1f, .6f }) { var q = Disc(m.transform, new Color(1, .78f, .36f, r < 1 ? .4f : .85f)); q.material.renderQueue += 2; q.transform.position = p + Vector3.up * .1f; q.transform.localScale = Vector3.one * wide * 2 * r; } return m;
        }
        /// Danger everywhere in the ring but for a few places, which have a colour of their own. Shift moves one of them.
        public static GroundMark Spare(Vector3 at, float radius, System.Collections.Generic.List<Vector3> pools, float wide, float time, FieldEnemy owner, Action land, Color c)
        {
            var m = Circle(at, radius, time, owner, land); Tint(m.edge, Comfort.Danger(false, .42f)); Tint(m.fill, Comfort.Danger(true, .4f)); m.pools = pools; m.wide = wide; m.discs = new Renderer[pools.Count * 2];
            for (int i = 0; i < m.discs.Length; i++) { var q = m.discs[i] = Disc(m.transform, new Color(c.r, c.g, c.b, i % 2 == 0 ? .95f : .5f)); q.material.renderQueue += 2; q.transform.localScale = Vector3.one * wide * 2 * (i % 2 == 0 ? 1 : .55f); m.Shift(i / 2, pools[i / 2]); } return m;
        }
        /// Danger all round but for one long strip that starts in the middle: a shadow. The places along it are where nobody is hit.
        public static GroundMark Shade(Vector3 at, float radius, System.Collections.Generic.List<Vector3> along, float wide, Vector3 dir, float length, float time, FieldEnemy owner, Color c)
        {
            var m = Circle(at, radius, time, owner, null); Tint(m.edge, Comfort.Danger(false, .42f)); Tint(m.fill, Comfort.Danger(true, .4f)); m.pools = along; m.wide = wide; if (!bar) bar = Tex(false); var s = new GameObject("Shadow").transform; s.SetParent(m.transform, false); s.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(dir, m.transform.up), m.transform.up); var q = Quad(s, bar, new Color(.5f, .75f, 1)); q.sharedMaterial.SetFloat(Rim, 2); q.sharedMaterial.renderQueue += 1; q.transform.localPosition = new Vector3(0, .03f, length / 2); q.transform.localScale = new Vector3(wide * 2, length, 1); var full = Quad(s, Texture2D.whiteTexture, new Color(c.r, c.g, c.b, .84f)); full.sharedMaterial.renderQueue += 2; full.transform.localPosition = q.transform.localPosition + Vector3.up * .01f; full.transform.localScale = new Vector3(wide * 2 - .2f, length - .2f, 1); return m;
        }
        /// The nearest place in it where nobody is hit.
        public bool Shelter(Vector3 from, out Vector3 to) { to = from; if (pools == null) return false; float best = 1e9f; foreach (var c in pools) if (Flat(c, from) < best) { best = Flat(c, from); to = c; } return true; }
        static Texture2D fan;
        /// Light that turns on the ground like the beam of a lighthouse: bright at the front edge, and fading behind it. way: 1 with the clock, -1 against it.
        public static Renderer Fan(Transform p, float radius, int way, Color c)
        {
            if (!fan) { fan = new Texture2D(128, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < 128; i++) for (int j = 0; j < 128; j++) { float u = (i - 63.5f) / 63.5f, v = (j - 63.5f) / 63.5f, r = Mathf.Sqrt(u * u + v * v), back = -Mathf.Atan2(u, v) * Mathf.Rad2Deg, a = back < -3 || back > 95 ? 0 : back < 0 ? 1 + back / 3 : Mathf.Pow(1 - back / 95, 1.6f); fan.SetPixel(i, j, new Color(1, 1, 1, a * Mathf.InverseLerp(1, .9f, r))); } fan.Apply(); }
            var q = Quad(p, fan, c); q.sharedMaterial.renderQueue += 4; q.transform.localPosition = Vector3.up * .16f; q.transform.localScale = new Vector3(radius * 2 * way, radius * 2, 1); return q;
        }
        Renderer[] discs; public void Shift(int i, Vector3 to) { pools[i] = to; if (discs != null) for (int k = 0; k < 2; k++) if (discs[i * 2 + k]) discs[i * 2 + k].transform.position = to + Vector3.up * .1f; }
        System.Collections.Generic.List<Vector3> pools; float wide; static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
        /// Where the blow comes from. In the dark that is wherever is straight away from the nearest light.
        public float Left => time - t; public Vector3 At { get { var o = transform.position; var h = PlayerController.I; if (pools == null || !h) return o; var p = h.transform.position; var best = pools[0]; foreach (var c in pools) if (Flat(c, p) < Flat(best, p)) best = c; return p * 2 - best; } } public float Reach => pools != null ? wide : line ? size.y : size.x / 2;
        /// True when a point would be hit.
        public bool Covers(Vector3 p, float more = 0) { if (pools != null) foreach (var c in pools) if (Flat(c, p) < wide - more * .5f) return false; var q = transform.InverseTransformPoint(p); return line ? Mathf.Abs(q.x) < size.x / 2 + more && q.z > -.3f - more && q.z < size.y + more : new Vector2(q.x, q.z).magnitude < size.x / 2 + more; }
        void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this); public static readonly System.Collections.Generic.List<GroundMark> All = new System.Collections.Generic.List<GroundMark>();
        void Update()
        {
            if (Combat.Paused) return; if (owner == null || !owner.Alive || owner.Broken) { Destroy(gameObject); return; }
            t += Time.deltaTime; float k = Mathf.Clamp01(t / time); if (line) { fill.transform.localScale = new Vector3(size.x, size.y * k, 1); fill.transform.localPosition = Vector3.forward * size.y * k / 2 + Vector3.up * .01f; } else { fill.transform.localScale = size * k; fill.transform.localPosition = Vector3.up * .01f; }
            if (t >= time) { land?.Invoke(); Destroy(gameObject); }
        }
    }
    /// Takes a material that was made for one thing only away together with that thing, and the copy Unity makes when somebody asks the renderer for its material.
    public class Shed : MonoBehaviour { public Material what; void OnDestroy() { var r = GetComponent<Renderer>(); if (r && r.sharedMaterial != what && GetComponents<Shed>().Length == 1) Destroy(r.sharedMaterial); if (what) Destroy(what); } }
}
