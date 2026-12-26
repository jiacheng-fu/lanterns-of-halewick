using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Scatters beams of sunlight over the walkable parts of an outdoor area. All of them are one mesh, so they cost one draw call.
    public class Shafts : MonoBehaviour
    {
        public static void Make(Transform parent, int count)
        {
            var tri = NavMesh.CalculateTriangulation().vertices; if (tri.Length < 10) return; var old = Random.state; Random.InitState(7); var v = new List<Vector3>(); var uv = new List<Vector2>(); var kind = new List<Vector3>(); var idx = new List<int>();
            for (int i = 0; i < count; i++)
            {
                var p = tri[Random.Range(0, tri.Length)] + new Vector3(Random.Range(-4f, 4f), 0, Random.Range(-4f, 4f));
                for (int k = 0, n = Random.Range(1, 4); k < n; k++)
                { int s = v.Count; var at = p + new Vector3(Random.Range(-2.4f, 2.4f), 0, Random.Range(-1f, 1f)); var d = new Vector3(Random.Range(.7f, 2.4f), Random.Range(12f, 17f), Random.value); foreach (var c in new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up }) { v.Add(at); uv.Add(c); kind.Add(d); } idx.AddRange(new[] { s, s + 1, s + 2, s, s + 2, s + 3 }); }
            }
            Random.state = old; var m = new Mesh { name = "Sunbeams", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(v); m.SetUVs(0, uv); m.SetUVs(1, kind); m.SetTriangles(idx, 0); m.RecalculateBounds(); var b = m.bounds; b.Expand(40); m.bounds = b;
            var g = new GameObject("Sunbeams", typeof(MeshFilter), typeof(MeshRenderer), typeof(Shafts)); g.transform.SetParent(parent); g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); g.GetComponent<MeshFilter>().sharedMesh = m; var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = new Material(Shader.Find("RPG/Shaft")); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
        }
    }
}
