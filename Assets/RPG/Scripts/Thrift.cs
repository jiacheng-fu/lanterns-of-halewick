using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG
{
    /// Leaves out what a slow computer would draw for nothing: things too small and far away to make out, thick grass, distant lamps and sunbeams. On High everything stays.
    public class Thrift : MonoBehaviour
    {
        public static Thrift I; class Bit { public Renderer r; public Vector3 at; public float reach; public bool off; } class Lamp { public Light l; public Vector3 at; public bool off; }
        readonly List<Bit> bits = new List<Bit>(); readonly List<Lamp> lamps = new List<Lamp>(); readonly List<(Terrain t, float dense, float far, float error)> lands = new List<(Terrain, float, float, float)>(); int next, lamp; Vector3 last; Renderer beams; bool sweep;
        static int Q => Settings.Quality.Value; /// A thing is left out when it is smaller than this share of its distance: about four, two and one of the dots the world is drawn with.
        static float Least => new[] { .0042f, .0022f, .0009f, 0 }[Q]; static float LampReach => new[] { 26f, 48f, 80f, 999f }[Q];
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot() { if (I) return; var g = new GameObject("Thrift"); DontDestroyOnLoad(g); I = g.AddComponent<Thrift>(); SceneManager.sceneLoaded += (s, m) => I.Gather(); }
        void Gather()
        {
            bits.Clear(); lamps.Clear(); lands.Clear(); beams = null; next = lamp = 0; foreach (var t in Terrain.activeTerrains) lands.Add((t, t.detailObjectDensity, t.detailObjectDistance, t.heightmapPixelError));
            foreach (var r in FindObjectsOfType<MeshRenderer>()) if (r.isPartOfStaticBatch) { var b = r.bounds; bits.Add(new Bit { r = r, at = b.center, reach = b.size.magnitude }); }
            var dn = DayNight.I; if (dn && dn.lamps) foreach (var l in dn.lamps.GetComponentsInChildren<Light>()) lamps.Add(new Lamp { l = l, at = l.transform.position }); Apply();
        }
        public static void Refresh() { if (I) I.Apply(); }
        void Apply()
        {
            foreach (var (t, dense, far, error) in lands) if (t) { t.detailObjectDensity = dense * new[] { .35f, .7f, 1, 1 }[Q]; t.detailObjectDistance = far * new[] { .6f, .8f, 1, 1 }[Q]; t.heightmapPixelError = error * new[] { 3f, 2f, 1, 1 }[Q]; } sweep = true;
        }
        void Update()
        {
            var cam = Camera.main; if (!cam) return; var eye = cam.transform.position; bool all = sweep || (eye - last).sqrMagnitude > 100; last = eye; sweep = false; if (!beams) { var s = FindBeams(); if (s) beams = s; } if (beams) beams.enabled = Q > 0;
            float wide = Mathf.Tan(cam.fieldOfView * Mathf.Deg2Rad / 2) * 2, least = Least * wide / .389f; int n = all ? bits.Count : Mathf.Min(bits.Count, 120); for (int i = 0; i < n; i++)
            {
                if (next >= bits.Count) next = 0; var b = bits[next++]; if (!b.r) continue; float d = (b.at - eye).magnitude, k = b.off ? 1.06f : 1; bool off = b.reach < d * least * k; if (off != b.off) { b.off = off; b.r.forceRenderingOff = off; }
            }
            n = all ? lamps.Count : Mathf.Min(lamps.Count, 8); float reach = LampReach; var me = eye + cam.transform.forward * 28; for (int i = 0; i < n; i++) { if (lamp >= lamps.Count) lamp = 0; var l = lamps[lamp++]; if (!l.l) continue; bool off = (l.at - me).magnitude > reach + (l.off ? 0 : 2); if (off != l.off) { l.off = off; l.l.enabled = !off; } }
        }
        static float asked; static Renderer FindBeams() { if (Time.unscaledTime < asked) return null; asked = Time.unscaledTime + 2; var s = FindObjectOfType<Shafts>(); return s ? s.GetComponent<Renderer>() : null; }
    }
}
