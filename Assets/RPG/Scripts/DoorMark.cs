using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Lantern light on the ground where a door is used, so it is plain which buildings can be entered and where to stand, whichever way the house looks. It comes up as the hero gets near
    /// and grows brighter when the button would use it. A locked door has a dull ring with a bar across and no light. Doors and the ways out of rooms put it on by themselves.
    public class DoorMark : MonoBehaviour
    {
        public const float Far = 17, Close = 10; public static readonly List<DoorMark> All = new List<DoorMark>();
        static Mesh shape; static Material mat; static MaterialPropertyBlock block; static readonly int Mark = Shader.PropertyToID("_Mark"); MeshRenderer r; Door door; Portal exit; float power, pick;
        public bool Shown => r && r.enabled; public bool Picked => pick > .5f; public float Power => power;
        public bool Shut => door ? door.Shut : exit && exit.Shut;

        public static void On(Component owner)
        {
            if (owner.GetComponentInChildren<DoorMark>()) return; var g = new GameObject("Door light"); g.transform.SetParent(owner.transform, false); var m = g.AddComponent<DoorMark>(); m.door = owner as Door; m.exit = owner as Portal;
        }
        void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this);
        void Start()
        {
            if (!shape) { shape = Build(); mat = new Material(Shader.Find("RPG/DoorMark")); block = new MaterialPropertyBlock(); }
            gameObject.AddComponent<MeshFilter>().sharedMesh = shape; r = gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.enabled = false;
            var at = transform.parent.position; if (Physics.Raycast(at + Vector3.up * 1.2f, Vector3.down, out var h, 3, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) at.y = h.point.y; transform.SetPositionAndRotation(at, Quaternion.LookRotation(exit ? Vector3.forward : House(at)));
        }
        /// The way to the nearest wall, which is the one with the door in it.
        static Vector3 House(Vector3 at)
        { float best = 4; var way = Vector3.back; for (int i = 0; i < 16; i++) { var d = Quaternion.Euler(0, i * 22.5f, 0) * Vector3.forward; if (Physics.Raycast(at + Vector3.up * 1.3f, d, out var h, best, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && !(h.collider is TerrainCollider)) { best = h.distance - .02f; way = d; } } return way; }

        void Update()
        {
            var p = PlayerController.I; if (!p || !Game.I || Game.I.State == null) return; float d = (p.transform.position - transform.position).magnitude, to = Game.I.Fighting ? 0 : Mathf.InverseLerp(Far, Close, d);
            power = Mathf.MoveTowards(power, to, Time.deltaTime * 2); if (r.enabled != power > .01f) r.enabled = power > .01f; if (!r.enabled) return;
            bool use = door ? ReferenceEquals(p.Focus, door) : d < exit.radius + 1.6f; pick = Mathf.MoveTowards(pick, use ? 1 : 0, Time.deltaTime * 4); block.SetVector(Mark, new Vector4(power * (Shut ? .75f : exit ? .6f : 1), pick, Shut ? 1 : 0, transform.position.x % 6)); r.SetPropertyBlock(block); if (d < 8 && door && !Shut) Tell();
        }
        /// Said once, the first time one is close by.
        static void Tell()
        {
            var g = Game.I; if (Coach.Hints.Value == 0 || !Lesson.On || g.Busy || g.InCutscene || g.Fighting || g.State.Flag("lesson_doors")) return; g.State.SetFlag("lesson_doors"); UI.Toast("A gold light on the ground marks a door you can go through", "m_door");
        }

        /// A box for the light to fall in, and a low open ring of walls for the veil above it.
        static Mesh Build()
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); for (int i = 0; i < 8; i++) { v.Add(new Vector3((i & 1) * 2.4f - 1.2f, (i & 2) * .5f - .5f, (i & 4) * .6f - 1.2f)); uv.Add(-Vector2.one); }
            void Face(int a, int b, int c, int d) => t.AddRange(new[] { a, b, c, a, c, d }); Face(0, 2, 3, 1); Face(5, 7, 6, 4); Face(4, 6, 2, 0); Face(1, 3, 7, 5); Face(2, 6, 7, 3); Face(4, 0, 1, 5);
            const int N = 24; for (int i = 0; i <= N; i++) { float a = i * Mathf.PI * 2 / N; for (int k = 0; k < 2; k++) { v.Add(new Vector3(Mathf.Sin(a) * .8f, k * 1.3f, Mathf.Cos(a) * .8f)); uv.Add(new Vector2(i / (float)N, k)); } if (i < N) { int o = 8 + i * 2; Face(o, o + 1, o + 3, o + 2); } }
            var m = new Mesh { name = "Door light" }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
    }
}
