using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEngine; using UnityEngine.AI;

/// Checks where everything has been put: things in the air or under the ground, plants in the way, surfaces that flicker, lamps with no lamp post, people inside walls. -executeMethod Inspect.All
public static class Inspect
{
    static readonly string[] Scenes = { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere", "Interiors" };
    public static void All() { string only = System.Environment.GetEnvironmentVariable("RPG_ONLY"); foreach (var s in Scenes) if (string.IsNullOrEmpty(only) || only.Split(',').Contains(s)) Run(s); }
    static string Path_(Transform t) { string p = t.name; while (t.parent && t.parent.parent) { t = t.parent; p = t.name + "/" + p; } return p; }
    static void Run(string scene)
    {
        Scout.Open(scene); var log = new List<string>(); void Say(string kind, string what, Vector3 at) => log.Add($"{kind,-9} ({at.x:0.0}, {at.y:0.0}, {at.z:0.0})  {what}"); float sea = scene == "game" ? 1.2f : scene == "Greenhollow" ? 3.4f : scene == "Saltcove" ? 4 : -99;
        var player = GameObject.Find("Player").transform.position; if (scene == "game") player = new Vector3(204, 4.2f, 165); NavMesh.SamplePosition(player, out var st, 6, NavMesh.AllAreas); var from = st.position; var ter = Object.FindObjectOfType<Terrain>(); float Land(float x, float z) => ter ? ter.SampleHeight(new Vector3(x, 0, z)) + ter.transform.position.y : -999;

        // people, animals and usable things, tested against the real colliders
        int mask = ~(1 << 2 | 1 << 4); foreach (var m in Object.FindObjectsOfType<MonoBehaviour>().Where(m => m is Npc || m is Animal || m is Pickup || m is Door || m is Portal || m is Readable || m is BossSpot))
        {
            var p = m.transform.position; string who = m.GetType().Name + " " + (m is Npc n ? n.id : m is Animal a ? a.kind : m is Pickup k ? k.flag : m is Door d ? d.label : m.name); bool body = m is Npc || m is Animal; float r = body ? 1 : 2.4f; if (!NavMesh.SamplePosition(p, out var h, r, NavMesh.AllAreas) && !NavMesh.SamplePosition(p, out h, 3.2f, NavMesh.AllAreas)) { Say("OFFMAP", who, p); continue; }
            if (!Zone.Reachable(from, h.position)) Say("CUTOFF", who, p); if (!(m is Animal || m is Npc) && Vector3.Distance(h.position, p) > 2.45f) Say("TOOFAR", $"{who} nearest standing place {Vector3.Distance(h.position, p):0.0} m away", p); if (body && Physics.CheckCapsule(p + Vector3.up * .6f, p + Vector3.up * 1.4f, .15f, mask, QueryTriggerInteraction.Ignore)) Say("INSIDE", who, p);
        }

        // from here on, what is drawn is what is solid
        foreach (var c in Object.FindObjectsOfType<Collider>()) if (!(c is TerrainCollider)) c.enabled = false; var low = new HashSet<Renderer>(Object.FindObjectsOfType<LODGroup>().SelectMany(g => g.GetLODs().Skip(1).SelectMany(l => l.renderers))); var own = new Dictionary<Collider, MeshRenderer>(); var all = new List<MeshRenderer>(); var plants = new List<MeshRenderer>();
        foreach (var r in Object.FindObjectsOfType<MeshRenderer>())
        {
            var f = r.GetComponent<MeshFilter>(); if (!r.enabled || low.Contains(r) || !f || !f.sharedMesh || r.GetComponent<Halo>() || !r.sharedMaterial || r.sharedMaterial.renderQueue >= 2900) continue; if (r.name.StartsWith("Dressing")) { plants.Add(r); continue; }
            var c = r.gameObject.AddComponent<MeshCollider>(); c.sharedMesh = f.sharedMesh; own[c] = r; all.Add(r);
        }
        Physics.SyncTransforms(); mask = ~0;

        // things touching nothing that stands on the ground
        var up = new Dictionary<MeshRenderer, MeshRenderer>(); MeshRenderer Root(MeshRenderer r) { while (up[r] != r) r = up[r] = up[up[r]]; return r; } foreach (var r in all) up[r] = r; var firm = new HashSet<MeshRenderer>(); var hit = new Collider[256];
        foreach (var r in all)
        {
            var b = r.bounds; if (ter) { bool on = false; for (int i = 0; i < 5 && !on; i++) for (int j = 0; j < 5 && !on; j++) { float x = Mathf.Lerp(b.min.x, b.max.x, i / 4f), z = Mathf.Lerp(b.min.z, b.max.z, j / 4f), y = Land(x, z); on = b.min.y <= y + .06f && b.max.y >= y - .3f; } if (on || b.size.x > 60) firm.Add(r); } else if (b.size.x > 5 && b.size.z > 5) firm.Add(r);
            int n = Physics.OverlapBoxNonAlloc(b.center, b.extents + Vector3.one * .06f, hit, Quaternion.identity, mask, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (own.TryGetValue(hit[i], out var o) && o != r) up[Root(o)] = Root(r);
        }
        var held = new HashSet<MeshRenderer>(firm.Select(Root)); foreach (var g in all.Where(r => !held.Contains(Root(r))).GroupBy(Root)) { var b = g.First().bounds; foreach (var r in g) b.Encapsulate(r.bounds); if (b.min.y < sea + .5f) continue; float y = Mathf.Max(Land(b.center.x, b.center.z), sea); var below = Physics.Raycast(new Vector3(b.center.x, b.min.y - .01f, b.center.z), Vector3.down, out var u, 60) ? u.point.y : y; Say("INAIR", $"{Path_(g.First().transform)}{(g.Count() > 1 ? " and " + (g.Count() - 1) + " more" : "")} size {b.size} hangs {b.min.y - below:0.00} m up", b.center); }
        foreach (var r in all) { var b = r.bounds; if (ter && b.size.x < 30 && b.max.y < Land(b.center.x, b.center.z) - .05f && b.max.y < Land(b.min.x, b.min.z) && b.max.y < Land(b.max.x, b.max.z)) Say("BURIED", Path_(r.transform), b.center); }
        foreach (var g in all.GroupBy(r => (r.GetComponent<MeshFilter>().sharedMesh, Vector3Int.RoundToInt(r.bounds.center * 12))).Where(g => g.Count() > 1)) if (Quaternion.Angle(g.First().transform.rotation, g.Last().transform.rotation) < 1) Say("TWICE", $"{Path_(g.First().transform)} x{g.Count()}", (Vector3)g.Key.Item2 / 12);

        // level surfaces of different things at the same height flicker
        var tri = NavMesh.CalculateTriangulation().vertices; float x0 = tri.Min(v => v.x) - 8, x1 = tri.Max(v => v.x) + 8, z0 = tri.Min(v => v.z) - 12, z1 = tri.Max(v => v.z) + 8; var pairs = new Dictionary<string, (int n, Vector3 at)>(); var ray = new RaycastHit[64]; float step = scene == "Interiors" ? .4f : .7f; var tidy = new System.Text.RegularExpressions.Regex(@" \(-?\d+(, -?\d+)?\)");
        for (float x = x0; x < x1; x += step) for (float z = z0; z < z1; z += step)
            {
                int n = Physics.RaycastNonAlloc(new Vector3(x, 90, z), Vector3.down, ray, 120, mask, QueryTriggerInteraction.Ignore); if (n < 2) continue; System.Array.Sort(ray, 0, n, Comparer<RaycastHit>.Create((a, b) => a.distance.CompareTo(b.distance)));
                for (int i = 0; i + 1 < n; i++)
                {
                    if (ray[i + 1].distance - ray[i].distance > .012f || ray[i].normal.y < .9f || ray[i].distance - ray[0].distance > 6) continue; if (!own.TryGetValue(ray[i].collider, out var a)) a = null; if (!own.TryGetValue(ray[i + 1].collider, out var b)) b = null; if (a && b && a.sharedMaterial == b.sharedMaterial) continue;
                    var k = string.Join(" + ", new[] { a ? Path_(a.transform) : "Terrain", b ? Path_(b.transform) : "Terrain" }.Select(s => tidy.Replace(s, "")).OrderBy(s => s)); pairs.TryGetValue(k, out var w); pairs[k] = (w.n + 1, ray[i].point); break;
                }
            }
        foreach (var k in pairs.OrderByDescending(k => k.Value.n).Take(40)) if (k.Value.n > 1) Say("FLICKER", $"{k.Value.n * step * step:0.0} m2 of {k.Key}", k.Value.at);

        // bushes, flowers and goods
        foreach (var r in plants)
        {
            var me = r.GetComponent<MeshFilter>().sharedMesh; var v = me.vertices; int q = v.Length / 4; var id = Enumerable.Range(0, q).ToArray(); int F(int a) { while (id[a] != a) a = id[a] = id[id[a]]; return a; } var mid = new Vector3[q]; var cell = new Dictionary<Vector3Int, List<int>>();
            for (int i = 0; i < q; i++) { mid[i] = r.transform.TransformPoint((v[i * 4] + v[i * 4 + 2]) / 2); var k = Vector3Int.FloorToInt(mid[i] / .4f); for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) for (int c = -1; c < 2; c++) if (cell.TryGetValue(k + new Vector3Int(a, b, c), out var l)) foreach (int j in l) if ((mid[i] - mid[j]).sqrMagnitude < .16f) id[F(i)] = F(j); if (!cell.TryGetValue(k, out var mine)) cell[k] = mine = new List<int>(); mine.Add(i); }
            foreach (var g in Enumerable.Range(0, q).GroupBy(F))
            {
                var b = new Bounds(mid[g.First()], Vector3.zero); foreach (int i in g) for (int k = 0; k < 4; k++) b.Encapsulate(r.transform.TransformPoint(v[i * 4 + k])); var foot = new Vector3(b.center.x, b.min.y, b.center.z); bool wall = Physics.CheckBox(b.center, b.extents + Vector3.one * .12f, Quaternion.identity, mask, QueryTriggerInteraction.Ignore); if (g.Count() < 3) { if (!wall) Say("LONEBIT", $"{g.Count()} squares of {tidy.Replace(r.name, "")}", b.center); continue; }
                string what = $"{tidy.Replace(r.name, "")} of {g.Count()} squares, {b.size.x:0.0} x {b.size.y:0.0} x {b.size.z:0.0}"; float y = Physics.Raycast(foot + Vector3.up * Mathf.Min(.7f, b.size.y * .8f), Vector3.down, out var u, 40) ? u.point.y : -99; string on = u.collider ? own.TryGetValue(u.collider, out var ow) ? Path_(ow.transform) : "Terrain" : "nothing";
                if (!wall && b.min.y - y > .12f) Say("PLANTAIR", $"{what}, {b.min.y - y:0.00} m above {on}", b.center); else if (b.max.y < y - .02f) Say("PLANTDUG", what, b.center); if (y < sea + .05f && b.min.y < sea + .5f) Say("PLANTSEA", what, b.center);
                if (b.min.y - y < .5f && b.size.y > .25f && NavMesh.SamplePosition(new Vector3(b.center.x, y, b.center.z), out var h, .5f, NavMesh.AllAreas) && NavMesh.FindClosestEdge(h.position, out var e, NavMesh.AllAreas) && e.distance > .55f && new Vector2(h.position.x - b.center.x, h.position.z - b.center.z).magnitude < .15f) Say("INWAY", $"{what} stands {e.distance:0.0} m inside the path on {on}", b.center);
            }
        }

        // grass coming up through floors
        if (ter)
        {
            var td = ter.terrainData; int w = td.detailWidth, hgt = td.detailHeight, total = 0; var bad = new Dictionary<string, (int n, Vector3 at)>(); void Note(string k, Vector3 p) { bad.TryGetValue(k, out var s); bad[k] = (s.n + 1, p); }
            for (int l = 0; l < td.detailPrototypes.Length; l++) { var m = td.GetDetailLayer(0, 0, w, hgt, l); for (int j = 0; j < hgt; j++) for (int i = 0; i < w; i++) { if (m[j, i] == 0) continue; total++; var p = ter.transform.position + new Vector3((i + .5f) / w * td.size.x, 0, (j + .5f) / hgt * td.size.z); p.y = Land(p.x, p.z); if (p.y < sea) { Note("the water", p); continue; } if (Physics.Raycast(p + Vector3.up * .75f, Vector3.down, out var u, .74f) && own.TryGetValue(u.collider, out var o) && o.bounds.size.x < 100) Note(tidy.Replace(Path_(o.transform), ""), p); } }
            Say("GRASS", $"{total} tufts in all", Vector3.zero); foreach (var k in bad.OrderByDescending(k => k.Value.n).Take(25)) Say("GRASS", $"{k.Value.n} tufts through {k.Key}", k.Value.at);
        }

        // lamps
        var lights = Object.FindObjectsOfType<Light>().Where(l => l.enabled && l.type != LightType.Directional).ToList(); foreach (var l in lights) { var p = l.transform.position; if (p.y < Land(p.x, p.z)) Say("LIGHT", $"{Path_(l.transform)} is under the ground", p); else if (!Physics.CheckSphere(p, .9f, mask, QueryTriggerInteraction.Ignore)) Say("LIGHT", $"{Path_(l.transform)} shines from thin air, range {l.range:0} power {l.intensity:0.0}", p); if (l.intensity > 6) Say("LIGHT", $"{Path_(l.transform)} very bright {l.intensity:0.0}", p); }
        foreach (var t in Object.FindObjectsOfType<Transform>().Where(t => (t.name.StartsWith("Lamp1") || t.name.StartsWith("Brazier")) && t.GetComponentInChildren<MeshRenderer>())) { var b = t.GetComponentInChildren<MeshRenderer>().bounds; if (!lights.Any(l => b.SqrDistance(l.transform.position) < 2)) Say("UNLIT", Path_(t), t.position); }
        // sprites
        foreach (var r in Object.FindObjectsOfType<SpriteRenderer>()) { if (!r.enabled || !r.sprite) continue; var b = r.bounds; var p = r.transform.position; if (r.GetComponentInParent<Npc>() || r.GetComponentInParent<Animal>()) { float g = Physics.Raycast(p + Vector3.up * .8f, Vector3.down, out var u, 9) ? p.y - u.point.y : 9; if (Mathf.Abs(g) > .12f) Say("FEET", $"{Path_(r.transform)} feet {g:0.00} m from the ground", p); } else if (b.size.y > 2.6f) Say("SPRITE", $"{Path_(r.transform)} {b.size}", p); }
        File.WriteAllLines(System.IO.Path.Combine(Survey.Out, $"inspect_{scene}.txt"), log.OrderBy(s => s)); Debug.Log($"[RPG] inspect {scene}: " + string.Join(", ", log.GroupBy(s => s.Split(' ')[0]).Select(g => g.Key + " " + g.Count())));
    }
}
