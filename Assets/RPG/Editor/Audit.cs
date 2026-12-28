using System.Collections.Generic; using System.IO; using System.Linq; using System.Text; using RPG; using UnityEngine; using UnityEngine.AI;
/// Finds walkable places with little to look at, so they can be filled.
public static class Audit
{
    public static void Run()
    {
        var sb = new StringBuilder(); foreach (var (s, start) in new[] { ("game", new Vector3(204, 4.2f, 165)), ("Whisperwood", Vector3.zero), ("Greenhollow", Vector3.zero), ("Saltcove", Vector3.zero), ("Frostpeak", Vector3.zero), ("Suncleft", Vector3.zero), ("Fenmere", Vector3.zero) }.Concat(RPG.Land.All.Select(l => (l.Id, Vector3.zero))))
        {
            Scout.Open(s); var from = start == Vector3.zero ? GameObject.Find("Player").transform.position : start; NavMesh.SamplePosition(from, out var f, 5, NavMesh.AllAreas); from = f.position; var tri = NavMesh.CalculateTriangulation(); var b = new Bounds(from, Vector3.one); foreach (var v in tri.vertices) b.Encapsulate(v);
            const float C = 6; var bare = new List<(Vector3 p, float n)>(); int cells = 0; var flowers = Object.FindObjectsOfType<MeshFilter>().Where(m => m.name.StartsWith("Dressing")).SelectMany(m => m.sharedMesh.vertices.Where((v, i) => i % 60 == 0)).ToList();
            var people = Object.FindObjectsOfType<Npc>().Select(n => n.transform.position).Concat(Object.FindObjectsOfType<Animal>().Select(n => n.transform.position)).ToList();
            for (float x = b.min.x; x < b.max.x; x += C) for (float z = b.min.z; z < b.max.z; z += C)
            {
                if (!Physics.Raycast(new Vector3(x, 80, z), Vector3.down, out var g, 200, ~(1 << 2 | 1 << 4)) || !NavMesh.SamplePosition(g.point, out var h, 1.5f, NavMesh.AllAreas) || !Zone.Reachable(from, h.position)) continue; cells++;
                float n = Physics.OverlapSphere(h.position, 8, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore).Where(c => !(c is TerrainCollider) && c.bounds.max.y > h.position.y + .5f && c.bounds.size.x < 40).Select(c => c.transform.root == c.transform ? c.transform : c.transform.parent).Distinct().Count(); n += Mathf.Min(6, flowers.Count(v => (v - h.position).sqrMagnitude < 64) * .5f); n += people.Count(p => (p - h.position).sqrMagnitude < 64) * 1.5f; bare.Add((h.position, n));
            }
            sb.AppendLine($"== {s}: {cells} cells, average {bare.Average(c => c.n):0.0}, bare (<2.5) {bare.Count(c => c.n < 2.5f)}"); var img = new Texture2D(Mathf.CeilToInt(b.size.x / C) + 1, Mathf.CeilToInt(b.size.z / C) + 1); foreach (var c in bare) img.SetPixel((int)((c.p.x - b.min.x) / C), (int)((c.p.z - b.min.z) / C), Color.Lerp(Color.red, Color.green, c.n / 8)); img.Apply(); File.WriteAllBytes(Path.Combine(Survey.Out, $"bare_{s}.png"), img.EncodeToPNG());
            var spots = new List<Vector3>(); foreach (var c in bare.OrderBy(c => c.n)) if (spots.Count < 5 && spots.All(q => (q - c.p).magnitude > 30)) { spots.Add(c.p); sb.AppendLine($"  {c.p} {c.n:0.0}"); Scout.At($"bare_{s}_{spots.Count}.jpg", c.p); }
            if (s == "game") { foreach (var t in Object.FindObjectsOfType<Transform>().Where(t => (t.name.Contains("ight") && t.name.Contains("ouse") || t.name.StartsWith("Boat") || t.name.StartsWith("Pier")) && (!t.parent || t.parent.name.Split(' ')[0] != t.name.Split(' ')[0]))) { var r = t.GetComponentsInChildren<Renderer>(); if (r.Length > 0) sb.AppendLine($"  {t.name} {t.position} size {r.Select(q => q.bounds).Aggregate((p, q) => { p.Encapsulate(q); return p; }).size}"); } var ter = Object.FindObjectOfType<Terrain>(); sb.AppendLine($"terrain {ter.transform.position} {ter.terrainData.size}"); Survey.Top("top_full.jpg", 240, 130, 190, 1600, 200); }
        }
        File.WriteAllText(Path.Combine(Survey.Out, "audit.txt"), sb.ToString());
    }
}
