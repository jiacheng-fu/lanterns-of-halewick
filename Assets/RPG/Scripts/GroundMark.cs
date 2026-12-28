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
        static Renderer Quad(Transform p, Texture2D x, Color c)
        { var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.transform.SetParent(p, false); q.transform.localRotation = Quaternion.Euler(90, 0, 0); var r = q.GetComponent<Renderer>(); r.material = new Material(Shader.Find("RPG/GroundMark")) { mainTexture = x, color = c }; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; return r; }
        public static Renderer Disc(Transform p, Color c) { if (!disc) disc = Tex(true); return Quad(p, disc, c); }
        static GroundMark Make(Vector3 at, float time, Action land, FieldEnemy owner)
        { var g = new GameObject("Mark"); var m = g.AddComponent<GroundMark>(); m.time = time; m.land = land; m.owner = owner; Vector3 n = Vector3.up; if (Physics.Raycast(at + Vector3.up * 1.5f, Vector3.down, out var h, 4, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) { n = h.normal; at.y = Mathf.Max(at.y, h.point.y); } g.transform.position = at + n * .07f; g.transform.up = n; return m; }
        public static GroundMark Circle(Vector3 at, float radius, float time, FieldEnemy owner, Action land)
        { var m = Make(at, time, land, owner); if (!disc) disc = Tex(true); m.size = Vector3.one * radius * 2; m.edge = Quad(m.transform, disc, Comfort.Danger(false, .55f)); m.fill = Quad(m.transform, disc, Comfort.Danger(true, .5f)); m.edge.transform.localScale = m.size; m.fill.transform.localScale = Vector3.zero; return m; }
        public static GroundMark Line(Vector3 from, Vector3 dir, float length, float width, float time, FieldEnemy owner, Action land)
        { var m = Make(from, time, land, owner); if (!bar) bar = Tex(false); m.line = true; m.size = new Vector3(width, length, 1); m.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(dir, m.transform.up), m.transform.up); m.edge = Quad(m.transform, bar, Comfort.Danger(false, .5f)); m.fill = Quad(m.transform, bar, Comfort.Danger(true, .5f)); m.edge.transform.localScale = m.size; m.edge.transform.localPosition = Vector3.forward * length / 2; m.fill.transform.localScale = Vector3.zero; return m; }
        public float Left => time - t; public Vector3 At => transform.position; public float Reach => line ? size.y : size.x / 2;
        /// True when a point would be hit.
        public bool Covers(Vector3 p, float more = 0) { var q = transform.InverseTransformPoint(p); return line ? Mathf.Abs(q.x) < size.x / 2 + more && q.z > -.3f - more && q.z < size.y + more : new Vector2(q.x, q.z).magnitude < size.x / 2 + more; }
        void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this); public static readonly System.Collections.Generic.List<GroundMark> All = new System.Collections.Generic.List<GroundMark>();
        void Update()
        {
            if (Combat.Paused) return; if (owner == null || !owner.Alive || owner.Broken) { Destroy(gameObject); return; }
            t += Time.deltaTime; float k = Mathf.Clamp01(t / time); if (line) { fill.transform.localScale = new Vector3(size.x, size.y * k, 1); fill.transform.localPosition = Vector3.forward * size.y * k / 2 + Vector3.up * .01f; } else { fill.transform.localScale = size * k; fill.transform.localPosition = Vector3.up * .01f; }
            if (t >= time) { land?.Invoke(); Destroy(gameObject); }
        }
    }
}
