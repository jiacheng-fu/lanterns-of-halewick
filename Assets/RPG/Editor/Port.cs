using System.Collections.Generic; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using Random = UnityEngine.Random;

/// Port Halewick, rebuilt on a drawn plan (tools/towns/port.py). The canals, quays, bridges, docks and terraces stay; everything on top of them is new.
public static partial class WorldBuilder
{
    static readonly Style Porty = new Style { id = "Port", wall = "Plaster", porch = true, vines = true }, Bricky = new Style { id = "PortBrick", from = "Port", wall = "UnevenBrick", brick = true, roof = C(.36f, .52f, .5f) };
    /// Painted fronts, as in the old harbour streets of the north: every house has its own colour, but only three kinds of roof.
    static readonly Style[] Fronts = new[] { (C(1, .8f, .47f), C(.92f, .42f, .27f)), (C(.96f, .62f, .5f), C(.44f, .44f, .56f)), (C(1, .95f, .84f), C(.92f, .42f, .27f)), (C(.7f, .84f, .66f), C(.7f, .36f, .28f)), (C(.66f, .8f, .93f), C(.92f, .42f, .27f)), (C(.83f, .42f, .33f), C(.44f, .44f, .56f)), (C(1, .88f, .64f), C(.7f, .36f, .28f)), (C(.93f, .86f, .8f), C(.44f, .44f, .56f)) }.Select((c, i) => new Style { id = "Port" + i, from = "Port", wall = "Plaster", porch = i % 2 == 0, vines = i % 3 == 0, tint = c.Item1, roof = c.Item2 }).ToArray();
    static Style Front(Layout v, Lot l) { if (v.look != "Port") return v.st; if (l.kind.StartsWith("church") || l.kind == "steeple" || l.kind == "hall" || l.kind == "clock") return Bricky; return Fronts[(int)(H((int)(l.x * 3), (int)(l.z * 3), 9) * Fronts.Length * .999f)]; }
    static readonly Dictionary<string, Vector3> named = new Dictionary<string, Vector3>();
    static Vector3 Mark(string id) { var q = Harbourtown.folk.First(f => f.id == "@" + id); return V3(q.x, q.z); }

    /// One of the big houses of the city pack, freshly painted, on its own plot.
    static void Packed(Lot l)
    {
        var id = l.kind.Split(':'); var q = Quaternion.Euler(0, l.yaw, 0); float deep = l.d * .46f; var front = new Vector3(l.x, 0, l.z) + q * Vector3.forward * (deep + .5f); var g = Prop(id[0], l.x, l.z, l.yaw, 1, 0, Y(front.x, front.z)); int pick = (int)(H((int)l.x, (int)l.z, 3) * 5.99f);
        foreach (var r in g.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterials = r.sharedMaterials.Select(m => m && (m.name == "Houses1" || m.name == "Houses2") ? Town2(m.name, id[0].StartsWith("House2") ? 1 : pick) : m).ToArray(); if (id.Length > 1) { front.y = Y(front.x, front.z); named[id[1]] = front + q * Vector3.forward * .6f; }
    }
    /// Puts away what the old town had on top of its ground. Nothing is deleted.
    static void PutAway(Layout v)
    {
        int n = 0; bool Stays(Transform t)
        {
            string s = t.name; var p = t.position; if (s.StartsWith("Edge") || s.StartsWith("Bridge") || s.StartsWith("Dock") || s.StartsWith("Boat") || s == "Pipe1_Water" || s.StartsWith("Lighthouse") || s == "Wooden_Stairs2") return true; if (s == "Pier1") return p.y < 5; if (s == "Stairs_El1") return !(p.x > 278 && p.z < 134); return p.y < 3.3f && !s.StartsWith("Wall");
        }
        foreach (var t in Object.FindObjectsOfType<Transform>().Where(t => PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject)).ToList()) { var p = new Vector2(t.position.x, t.position.z); if (v.Sd(p) > (t.name.StartsWith("House") || t.name.StartsWith("Shed") ? 9 : 2.5f) || t.position.z > 214 && t.position.x < 246 || Stays(t)) continue; t.gameObject.SetActive(false); n++; }
        // the quays and terraces stay, in a warmer and lighter stone
        foreach (var r in Object.FindObjectsOfType<MeshRenderer>().Where(r => { var q = PrefabUtility.GetOutermostPrefabInstanceRoot(r.gameObject); return q && (q.name.StartsWith("Edge") || q.name.StartsWith("Bridge") || q.name == "Stairs_El1"); })) r.sharedMaterials = r.sharedMaterials.Select(Lighter).ToArray();
        Physics.SyncTransforms(); Debug.Log($"[RPG] old town put away: {n} things");
    }
    static Material Lighter(Material from)
    {
        if (!from || from.name.StartsWith("Quay ")) return from; string p = $"Assets/RPG/World/Quay {from.name}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(from); AssetDatabase.CreateAsset(m, p); } m.CopyPropertiesFromMaterial(from); if (from.shader.name == "Standard") { m.shader = Shader.Find("RPG/Worn"); if (!from.IsKeywordEnabled("_EMISSION")) m.SetColor("_EmissionColor", Color.black); m.renderQueue = -1; } if (m.HasProperty("_Color")) m.color = new Color(from.color.r * 1.5f, from.color.g * 1.42f, from.color.b * 1.3f, from.color.a); m.enableInstancing = true; EditorUtility.SetDirty(m); return m;
    }
    /// Lighter paving on the streets and squares, trodden earth between the houses, grass in the gardens.
    static void Pavement(Layout v)
    {
        var td = ter.terrainData; int A = td.alphamapResolution, had = td.terrainLayers.Length; float W = td.size.x, L = td.size.z; TerrainLayer Lay(string k, Texture2D t, float tile) { var to = "Assets/RPG/World/Town" + k + ".terrainlayer"; var c = AssetDatabase.LoadAssetAtPath<TerrainLayer>(to); if (!c) { c = new TerrainLayer(); AssetDatabase.CreateAsset(c, to); } c.diffuseTexture = t; c.tileSize = Vector2.one * Wide(t, tile); c.smoothness = Sheer(t) ? 1 : 0; c.metallic = Laid(t) ? 1 : 0; EditorUtility.SetDirty(c); return c; }
        var (grass, _, _, _) = Classify(td.terrainLayers); var was = td.GetAlphamaps(0, 0, A, A); td.terrainLayers = td.terrainLayers.Append(Lay("Paving", AssetDatabase.LoadAssetAtPath<Texture2D>(Vil + "PortPave.png"), 3.2f)).ToArray(); var am = new float[A, A, had + 1]; var fresh = new bool[A, A]; int dirt = had - 3, bank = had - 1;   // Land adds track, field and bank, in that order
        for (int j = 0; j < A; j++) for (int i = 0; i < A; i++)
            {
                var p = new Vector2(i * W / (A - 1), j * L / (A - 1)); for (int q = 0; q < had; q++) am[j, i, q] = was[j, i, q]; float k = Mathf.InverseLerp(1.5f, 0, v.Sd(p)); if (k <= 0) continue; float left = k; for (int q = 0; q < had; q++) am[j, i, q] *= 1 - k; void Put(int l, float a) { a = Mathf.Clamp01(a) * left; am[j, i, l] += a; left -= a; }
                Put(bank, Mathf.InverseLerp(38, 50, td.GetSteepness(i / (A - 1f), j / (A - 1f)))); Put(had, Paved(v, p)); float had0 = am[j, i, grass] + left * (1 - Yard(v, p, true)); Put(dirt, Yard(v, p)); am[j, i, grass] += left; fresh[j, i] = am[j, i, grass] > .8f && had0 <= .8f;
            }
        td.SetAlphamaps(0, 0, am); int D = td.detailWidth; for (int l = 0; l < td.detailPrototypes.Length; l++) { var m = td.GetDetailLayer(0, 0, D, D, l); for (int j = 0; j < D; j++) for (int i = 0; i < D; i++) { var p = new Vector2((i + .5f) / D * W, (j + .5f) / D * L); if (v.Sd(p) > 1) continue; int a = Mathf.Min(A - 1, i * A / D), b = Mathf.Min(A - 1, j * A / D); m[j, i] = am[b, a, grass] > .8f && ter.SampleHeight(new Vector3(p.x, 0, p.y)) > 3.4f && (fresh[b, a] ? H(i, j, l + 77) : Random.value) < (l == 0 ? .5f : .12f) ? 1 : 0; } td.SetDetailLayer(0, 0, l, m); }
        EditorUtility.SetDirty(td);
    }
    /// A wide stone stair straight up the terrace wall to the doors of the great church.
    static void ChurchSteps(Layout v)
    {
        const float x = 247.3f, z0 = 108, z1 = 102.6f, w = 4; float lo = Y(x, z0 + .4f), hi = Y(x, z1 - .8f) + .3f; var k = new Joiner(v.st); var g = Root("Keep church steps"); const int N = 13; for (int i = 0; i < N; i++) { float z = Mathf.Lerp(z0, z1, (i + .5f) / N), h = Mathf.Lerp(lo, hi, (i + 1f) / N); k.Slab("Brick", new Vector3(x, lo - .6f, z), new Vector3(w, h - lo + .52f, (z0 - z1) / N + .02f)); k.Slab("RockTrim", new Vector3(x, h - .08f, z), new Vector3(w, .1f, (z0 - z1) / N + .06f)); }
        foreach (int s in new[] { -1, 1 }) { for (int i = 0; i < 4; i++) { float z = Mathf.Lerp(z0, z1, (i + .5f) / 4), h = Mathf.Lerp(lo, hi, (i + 1f) / 4) + .7f; k.Slab("Brick", new Vector3(x + s * (w / 2 + .3f), lo - .6f, z), new Vector3(.6f, h - lo + .6f, (z0 - z1) / 4 + .02f)); k.Slab("RockTrim", new Vector3(x + s * (w / 2 + .3f), h, z), new Vector3(.8f, .14f, (z0 - z1) / 4 + .04f)); Solid(g, new Vector3(x + s * (w / 2 + .3f), (lo + h) / 2, z), new Vector3(.6f, h - lo + 1, (z0 - z1) / 4 + .1f), 0); } k.Slab("Brick", new Vector3(x + s * (w / 2 + .3f), lo - .6f, z0 + .1f), new Vector3(.9f, 2.2f, .9f)); k.Slab("RockTrim", new Vector3(x + s * (w / 2 + .3f), lo + 1.6f, z0 + .1f), new Vector3(1.1f, .18f, 1.1f)); }
        k.Done("Keep church steps stone", g); Ramp(new Vector3(x, lo + .02f, z0 + .35f), new Vector3(x, hi + .02f, z1 + .1f), w); Ramp(new Vector3(x, hi + .02f, z1 + .2f), new Vector3(x, hi - .28f, z1 - 1.1f), w);
    }
    /// Loose goods, benches and wells keep their pack models; the plan names a few that are only a shape here.
    static void PortTown()
    {
        var v = Harbourtown; foreach (var s in Fronts.Append(Bricky)) Kitted(s); PutAway(v); Pavement(v); named.Clear(); Settlement(Out, v); ChurchSteps(v);
        // hidden planks over the small stone lips at the top of old stairs, which the walkable area would otherwise stop at
        Ramp(new Vector3(167.5f, 7.3f, 144.4f), new Vector3(167.5f, Y(167.5f, 141.4f) + .06f, 141.4f), 2); Ramp(new Vector3(163.9f, 10.05f, 140), new Vector3(161, Y(161, 140) + .08f, 140), 2); Ramp(new Vector3(234.5f, 4.06f, 185), new Vector3(234.5f, 4.06f, 189.6f), 1.4f);
    }
}
