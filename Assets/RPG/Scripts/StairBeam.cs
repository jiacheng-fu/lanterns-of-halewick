using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// A beam of kept sunlight that goes from glass to glass until it falls on a dark lens or on bare rock. A lens that has been reached stays lit for good, so the light works at night as well, and nothing here can be done wrong for long.
    public class StairBeam : MonoBehaviour
    {
        public string flag, needs, told, soft, clear, who; [TextArea] public string[] says; public Transform source, lens; public StairMirror first; public StairMirror[] mirrors; readonly List<Vector3> way = new List<Vector3>(); Ray2 ray; Nudge nudge; int best; float look;
        public bool Lit => Game.I != null && Game.I.State.Flag(flag); public bool Live => Game.I != null && (string.IsNullOrEmpty(needs) || Game.I.State.Flag(needs)); bool was;
        void Start() { foreach (var m in mirrors) m.beam = this; ray = new Ray2(transform, .34f); if (Lit) Solve(); was = Live; Trace(false); Help(); }
        void OnEnable() => GameState.Changed += Look; void OnDisable() => GameState.Changed -= Look;
        void Look() { if (ray == null || Live == was) return; was = Live; Trace(false); Help(); }
        void Help() { if (Live && !Lit && !nudge && !string.IsNullOrEmpty(soft)) nudge = Nudge.For(first.gameObject, flag, soft, clear, () => Lit); }
        public bool Reaches(StairMirror m) => way.Contains(m.head.position);
        /// The turns that lead to the lens, from the back to the front.
        public void Solve() { var to = lens; for (int k = 0; k < mirrors.Length; k++) { var m = mirrors.FirstOrDefault(x => x.aims.Contains(to)); if (!m) return; m.at = System.Array.IndexOf(m.aims, to); if (m == first) return; to = m.head; } }
        public void Trace(bool turned)
        {
            way.Clear(); foreach (var m in mirrors) m.Face(null, !turned); if (!Live) { ray.Draw(way, 0); return; }
            var from = source.position; var at = first; way.Add(from); for (int k = 0; k < 8 && at; k++) { way.Add(at.head.position); at.Face(from, !turned); from = at.head.position; var to = at.Aim; at = mirrors.FirstOrDefault(m => m.head == to); if (at) continue; way.Add(to.position); if (to == lens && turned && !Lit) Wake(); }
            if (way.Count > best) { best = way.Count; if (turned && nudge) nudge.Progress(); } ray.Draw(way, 1);
        }
        void Wake() { Game.I.State.SetFlag(flag); Sound.Play("quest", .8f); Sound.Play("spell", .6f, 0, 1.3f); CameraRig.Kick(.25f); Combat.Burst(lens.position, UI.Gold, 40, 5, .26f); if (!string.IsNullOrEmpty(told)) UI.Toast(told); GameState.Notify(); if (says != null && says.Length > 0) Game.I.StartCoroutine(Speak()); }
        System.Collections.IEnumerator Speak() { yield return new WaitForSeconds(1.2f); while (Game.I.Busy || Game.I.Fighting) yield return null; var n = GameData.Npcs[who]; Game.I.Run(UI.Say(n.name, SpriteBank.Face(n.sprite), says)); }
        void Update() { ray?.Breathe(); if ((look -= Time.deltaTime) > 0 || Lit || !Live || !PlayerController.I) return; look = .5f; var p = PlayerController.I.transform.position; if (mirrors.Any(m => (m.transform.position - p).sqrMagnitude < 25)) Lesson.Want("mirror"); }

        /// The light itself: a wide soft band with a bright thread in it, and a glow where it lands.
        public class Ray2
        {
            readonly LineRenderer wide, thin; Vector3[] pts = new Vector3[0]; readonly Light end; readonly float w; float k;
            public Ray2(Transform on, float width)
            {
                w = width; LineRenderer Make(string n, Color c, int order) { var l = new GameObject(n).AddComponent<LineRenderer>(); l.transform.SetParent(on, false); l.material = new Material(Shader.Find("Sprites/Default")); l.startColor = l.endColor = c; l.numCapVertices = 4; l.numCornerVertices = 3; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; l.sortingOrder = order; l.positionCount = 0; return l; }
                wide = Make("Beam", new Color(1, .84f, .42f, .42f), 0); thin = Make("Beam thread", new Color(1, .98f, .84f, .92f), 1); end = new GameObject("Beam end").AddComponent<Light>(); end.transform.SetParent(on, false); end.color = new Color(1, .85f, .5f); end.range = 5; end.enabled = false;
            }
            public void Draw(List<Vector3> p, float power) { k = power; int n = power > 0 ? p.Count : 0; if (n > 0) { if (pts.Length != n) pts = new Vector3[n]; p.CopyTo(pts); } wide.positionCount = thin.positionCount = n; if (n > 0) { wide.SetPositions(pts); thin.SetPositions(pts); } end.enabled = power > 0 && p.Count > 1; if (end.enabled) end.transform.position = p[p.Count - 1] + (p[p.Count - 2] - p[p.Count - 1]).normalized * .6f; Breathe(); }
            public void Breathe() { float b = 1 + .12f * Mathf.Sin(Time.time * 3.1f); wide.widthMultiplier = w * b * k; thin.widthMultiplier = w * .3f * k; end.intensity = 2.4f * b; }
        }
    }
}
