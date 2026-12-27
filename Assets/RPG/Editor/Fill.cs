using System.Collections.Generic; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using UnityEngine.AI; using Random = UnityEngine.Random;

/// Set pieces, ground plants and distant hills, so no area feels bare and the world never ends in empty space.
public static partial class WorldBuilder
{
    /// Hills that carry on past the edge of an area's land. Nobody can walk there; they only fill the view.
    static void Skirt(Region r, Texture2D tex, Color tone, string[] trees)
    {
        // fine lines along the edge of the land, coarse ones further out, so the hills meet the ground without a crack
        float[] Lines(float s) { var a = new List<float>(); for (float x = -96; x < -5; x += 6) a.Add(x); a.Add(-3); a.Add(-1); for (float x = 0; x < s - .5f; x++) a.Add(x); a.Add(s); a.Add(s + 1); a.Add(s + 3); for (float x = s + 6; x < s + 97; x += 6) a.Add(x); return a.ToArray(); }
        var X = Lines(r.w); var Z = Lines(r.l); int nx = X.Length - 1, nz = Z.Length - 1; var v = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>(); var beach = new List<int>();
        float High(float x, float z)
        {
            float cx = Mathf.Clamp(x, 0, r.w), cz = Mathf.Clamp(z, 0, r.l), d = new Vector2(x - cx, z - cz).magnitude, h = Y(Mathf.Clamp(cx, .01f, r.w - .01f), Mathf.Clamp(cz, .01f, r.l - .01f)), edge = Mathf.Min(1, d), sea = h - d * .1f - .2f * edge;
            float hill = h - .12f * edge + Mathf.SmoothStep(0, 1, d / 70) * (13 + 16 * (Mathf.PerlinNoise(x * .021f + 50, z * .021f + 50) - .3f)) + Mathf.Min(1, d / 12) * (Mathf.PerlinNoise(x * .09f + 9, z * .09f + 9) - .5f) * 3; return Mathf.Lerp(sea, hill, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(r.water + .3f, r.water + 1.3f, h)));
        }
        foreach (float z in Z) foreach (float x in X) { bool under = x > 0 && x < r.w && z > 0 && z < r.l; v.Add(new Vector3(x, under ? (x < 6 || x > r.w - 6 || z < 6 || z > r.l - 6 ? Y(x, z) : 0) - 1.6f : High(x, z), z)); u.Add(new Vector2(x, z) / (tex.width == 256 ? 12 : 6)); }   // the inner row is tucked under the real ground
        for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { if (X[i] >= 3 && X[i + 1] <= r.w - 3 && Z[j] >= 3 && Z[j + 1] <= r.l - 3) continue; int a = j * (nx + 1) + i; (r.id == "Saltcove" && (X[i] + X[i + 1]) / 2 > 104 ? beach : t).AddRange(new[] { a, a + nx + 1, a + nx + 2, a, a + nx + 2, a + 1 }); }
        var m = new Mesh { name = "Far hills", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(v); m.SetUVs(0, u); m.subMeshCount = beach.Count > 0 ? 2 : 1; m.SetTriangles(t, 0); if (beach.Count > 0) m.SetTriangles(beach, 1); m.RecalculateNormals(); m.RecalculateBounds(); string mp = $"Assets/RPG/World/{r.id}Hills.mat"; AssetDatabase.DeleteAsset(mp); var mat = new Material(Shader.Find("RPG/Worn")) { mainTexture = tex, color = tone }; mat.SetFloat("_Ground", 1); mat.SetFloat("_Glossiness", 0); mat.SetFloat("_SpecularHighlights", 0); AssetDatabase.CreateAsset(mat, mp);
        var g = new GameObject("Far hills", typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(root); g.GetComponent<MeshFilter>().sharedMesh = m; g.GetComponent<MeshRenderer>().sharedMaterial = mat; if (beach.Count > 0) { string sp = $"Assets/RPG/World/{r.id}Sand.mat"; AssetDatabase.DeleteAsset(sp); var sand = new Material(mat) { mainTexture = r.ground }; AssetDatabase.CreateAsset(sand, sp); g.GetComponent<MeshRenderer>().sharedMaterials = new[] { mat, sand }; } var spots = new List<Vector2>();
        for (int i = 0; i < 4000 && spots.Count < 210; i++) { float x = Random.Range(-46f, r.w + 46), z = Random.Range(-52f, r.l + 30); if (x > 1 && x < r.w - 1 && z > 1 && z < r.l - 1) continue; float h = High(x, z); if (h < r.water + .8f || spots.Any(q => (q - new Vector2(x, z)).sqrMagnitude < 24)) continue; spots.Add(new Vector2(x, z)); var p = Prop(trees[Random.Range(0, trees.Length)], x, z, Random.Range(0, 360), Random.Range(.9f, 1.5f), .3f, h); foreach (var c in p.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c); }
    }

    /// A standing stone: a real rock drawn out tall and narrow.
    static void Menhir(Vector3 at, float high, float wide)
    {
        var g = new GameObject("Standing stone").transform; g.SetParent(scenery); var rock = Prop("Rock" + Random.Range(3, 6), at.x, at.z); rock.transform.SetParent(g, true); foreach (var c in rock.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
        var b = rock.GetComponentInChildren<Renderer>().bounds; rock.transform.position -= new Vector3(b.center.x, b.min.y, b.center.z) - g.position; g.localScale = new Vector3(wide / b.size.x, (high + .3f) / b.size.y, wide * .7f / b.size.z); g.SetPositionAndRotation(at + Vector3.down * .3f, Quaternion.Euler(Random.Range(-5, 5), Random.Range(-25, 25), Random.Range(-6, 6)));
    }
    /// A traveller's tent: canvas over a ridge pole, open at the front, with a bedroll inside.
    static void Pup(Dresser k, Vector3 at, float yaw, bool dune)
    {
        var turn = Quaternion.Euler(0, yaw, 0); const float D = 2.5f, H = 1.55f; Vector3 L(float x, float y, float z) => at + turn * new Vector3(x, 0, z) + Vector3.up * y; var f = turn * Vector3.forward; var r = turn * Vector3.right; const int N = 5; var line = new[] { (0f, H), (.52f, .82f), (1.12f, .02f) };
        for (int i = 0; i < N; i++) foreach (int s in new[] { -1, 1 }) for (int q = 0; q < 2; q++)
        { float z = -D / 2 + (i + .5f) * D / N; var a = L(s * line[q].Item1, line[q].Item2, z); var b = L(s * line[q + 1].Item1, line[q + 1].Item2, z); k.Quad(i == 0 || i == N - 1 ? dune ? Bit.RedCloth : Bit.Mat : Bit.Cloth, (a + b) / 2, f * D / N * .51f, (a - b) / 2 * 1.02f, r * s + Vector3.up * .8f, true); }
        for (int q = 0; q < 4; q++) { float y = (q + .5f) * H / 4.4f; k.Quad(Bit.Soil, L(0, y, -D / 2 + .08f), r * 1.06f * (1 - (y + .16f) / H), Vector3.up * H / 8.6f, f, true); }   // dark at the back
        foreach (int s in new[] { -1, 1 })
        {
            var foot = L(s * 1.2f, 0, D / 2 + .04f); var tip = L(-s * .14f, H + .22f, D / 2 + .04f); k.Quad(Bit.Wood, (foot + tip) / 2, r * .045f, (tip - foot) / 2, f, true);   // crossed poles
            var top = L(s * .06f, H - .1f, D / 2 + .07f); var low = L(s * .92f, .05f, D / 2 + .16f); k.Quad(Bit.Cloth, (top + low) / 2, r * .15f, (top - low) / 2, f + Vector3.up * .3f, true);   // the flaps, tied back
            var peg = L(s * 1.7f, .02f, 0); var side = L(s * .55f, .8f, 0); k.Quad(Bit.Rope, (peg + side) / 2, f * .02f, (side - peg) / 2, Vector3.up + r * s, true);
        }
        k.Quad(dune ? Bit.RugA : Bit.RugB, L(0, .05f, .1f), r * .5f, f * .95f, Vector3.up); k.Box(Bit.Straw, Bit.Cloth, L(0, .05f, -.75f), .8f, .2f, .35f, f);
    }
    static BoxCollider Block(Vector3 at, Vector3 size, float yaw = 0) { size.y = Mathf.Max(size.y, .9f); /* lower than this and people step onto it */ var g = new GameObject("Keep block"); g.transform.SetParent(scenery); g.transform.SetPositionAndRotation(at + Vector3.up * size.y / 2, Quaternion.Euler(0, yaw, 0)); var c = g.AddComponent<BoxCollider>(); c.size = size; return c; }
    /// Solid set pieces in the open ground. Runs before the walkable area is measured, so people walk round them.
    static void Pieces(Region r, int count, Vector3[] avoid, params string[] kinds)
    {
        Physics.SyncTransforms(); avoid = avoid.Concat(Yards(r.id, 2)).ToArray(); var k = new Dresser(); var done = new List<Vector2>(); var face = Vector3.forward; int made = 0;
        for (int i = 0; i < count * 60 && made < count; i++)
        {
            var p = new Vector2(Random.Range(8f, r.w - 8), Random.Range(8f, r.l - 8)); float o = r.Open(p); if (o > 3 || r.Road(p) < 4.2f || r.id == "Outskirts" && r.noTree(p) || Y(p.x, p.y) < r.water + .9f || done.Any(q => (q - p).sqrMagnitude < 72) || avoid.Any(a => (new Vector2(a.x, a.y) - p).magnitude < a.z) || ter.terrainData.GetSteepness(p.x / r.w, p.y / r.l) > 17) continue;
            var at = V3(p.x, p.y); if (Physics.OverlapSphere(at + Vector3.up, 2.7f).Any(c => !(c is TerrainCollider))) continue; done.Add(p); made++; string kind = kinds[made % kinds.Length]; bool dune = r.id == "Suncleft"; Vector3 G(float x, float z) => V3(p.x + x, p.y + z);
            switch (kind)
            {
                case "hay": for (int q = 0; q < 3; q++) { var f = q == 2 ? G(0, .05f) + Vector3.up * .85f : G(q * 1.35f - .68f, 0); k.Box(Bit.Straw, Bit.Straw, f, 1.25f, .85f, .95f, face); } Block(at, new Vector3(2.7f, 1.7f, 1)); break;
                case "scarecrow": k.Box(Bit.Wood, Bit.Wood, at, .1f, 1.9f, .1f, face); k.Quad(Bit.Wood, at + Vector3.up * 1.25f + face * .06f, Vector3.right * .8f, Vector3.up * .06f, face, true); k.Quad(Bit.RedCloth, at + Vector3.up * 1.05f + face * .08f, Vector3.right * .42f, Vector3.up * .42f, face, true); k.Puff(Bit.Straw, at + Vector3.up * 1.1f + Vector3.right * .8f, face, .16f); k.Puff(Bit.Straw, at + Vector3.up * 1.1f - Vector3.right * .8f, face, .16f); k.Quad(Bit.Pumpkin, at + Vector3.up * 1.78f + face * .1f, Vector3.right * .3f, Vector3.up * .28f, face, true); Block(at, new Vector3(.5f, 1.9f, .5f)); break;
                case "patch": for (int z = 0; z < 3; z++) { k.Quad(Bit.Soil, G(0, z * .8f - .8f) + Vector3.up * .05f, Vector3.right * 1.7f, face * .3f, Vector3.up); for (int x = 0; x < 6; x++) k.Puff(z == 1 ? Bit.Pumpkin : Bit.Cabbage, G(x * .56f - 1.4f, z * .8f - .8f) + Vector3.up * .2f, face, .23f); } Block(at, new Vector3(3.4f, .7f, 2.3f)); break;
                case "fruit": { bool red = Random.value < .6f; k.Box(Bit.Wood, Bit.Wood, at, .3f, 1.7f, .3f, face); k.Bush(at + Vector3.up * 2.5f, new Vector3(1.5f, 1.2f, 1.3f), Greens, new[] { red ? Bit.Apple : Bit.Orange }, .12f, .26f); for (int q = 0; q < 5; q++) k.Puff(red ? Bit.Apple : Bit.Orange, G(Random.Range(-1.2f, 1.2f), Random.Range(-.6f, 1)) + Vector3.up * .1f, face, .11f); Block(at, new Vector3(.6f, 2, .6f)); break; }
                case "hive": for (int q = 0; q < 3; q++) { var f = G(q * 1.1f - 1.1f, 0); k.Box(Bit.Wood, Bit.Wood, f, .6f, .35f, .5f, face); k.Box(Bit.Straw, Bit.Straw, f + Vector3.up * .35f, .5f, .55f, .42f, face); k.Bush(G(q * 1.1f - .6f, .4f) + Vector3.up * .16f, new Vector3(.3f, .2f, .24f), Greens, Beds[q], .7f, .12f); } Block(at, new Vector3(3, 1, .7f)); break;
                case "rocks": Prop("Rock" + Random.Range(3, 6), p.x, p.y, Random.Range(0, 360), Random.Range(.5f, .8f), .3f); for (int q = 0; q < 5; q++) if (dune) Scrub(k, G(Random.Range(-1.9f, 1.9f), Random.Range(.6f, 1.6f)), Random.Range(.4f, .7f)); else Fern(k, G(Random.Range(-1.9f, 1.9f), Random.Range(.6f, 1.6f)), r.id == "Frostpeak" ? Bit.Pine : Bit.LeafC, Random.Range(.3f, .5f)); break;
                case "cactus": Cactus(k, at, Random.Range(1.6f, 2.6f)); Cactus(k, G(1.1f, .4f), Random.Range(.7f, 1.2f)); Scrub(k, G(-.9f, .5f), .6f); Block(at, new Vector3(1.4f, 2, .7f)); break;
                case "ribs": Ribs(k, at, Random.Range(.9f, 1.4f)); Block(at, new Vector3(3.4f, 1.5f, 1.7f)); break;
                case "scrub": for (int q = 0; q < 5; q++) Scrub(k, G(Random.Range(-1.4f, 1.4f), Random.Range(-.8f, .9f)), Random.Range(.6f, 1.1f)); break;
                case "shards": for (int q = 0; q < 4; q++) Jar(k, G(Random.Range(-1.1f, 1.1f), Random.Range(-.4f, .8f)) + Vector3.down * Random.Range(.1f, .4f), Random.Range(.3f, .5f), Quaternion.Euler(0, q * 40, 0) * face); Block(at, new Vector3(2, .8f, 1)); break;
                case "log": Prop("Trunk_Lumber", p.x, p.y, Random.Range(-40, 40), .8f); for (int q = 0; q < 6; q++) { var f = G(Random.Range(-1.6f, 1.6f), Random.Range(.6f, 1.1f)); float w = Random.Range(.12f, .26f); if (r.id == "Frostpeak") k.Puff(Bit.Snow, f + Vector3.up * .06f, Vector3.up, w); else Toad(k, f, w); } break;
                case "toadstools": for (int q = 0; q < 3; q++) { float h = new[] { 2.1f, 1.3f, .9f }[q]; var f = G(new[] { 0, 1.1f, -.95f }[q], new[] { 0, .5f, .6f }[q]); k.Box(Bit.Cloth, Bit.Cloth, f, h * .2f, h * .8f, h * .2f, face); for (int y = 0; y < 3; y++) k.Quad(Bit.Cap, f + Vector3.up * (h * .8f + y * h * .09f), Vector3.right * h * (.52f - y * .13f), Vector3.forward * h * (.52f - y * .13f), Vector3.up + face * .2f, true); k.Quad(Bit.Toad, f + Vector3.up * h * .86f + face * h * .2f, Vector3.right * h * .55f, Vector3.up * h * .32f, face + Vector3.up * .3f, true); } Block(at, new Vector3(2.4f, 1.6f, .8f)); break;
                case "snag":
                    {   // a drowned tree, bare and bleached
                        float h = Random.Range(2.4f, 4.4f), lean = Random.Range(-.6f, .6f); Vector3 T(float q) => at + new Vector3(lean * q * q, h * q - .2f, 0); for (int q = 0; q < 7; q++) { float w = Mathf.Lerp(.42f, .1f, q / 7f); k.Box(Bit.Bark, Bit.Bark, T(q / 7f), w, h / 7 * 1.12f, w, Quaternion.Euler(0, q * 17, 0) * face); }
                        for (int q = 0; q < 6; q++) { var from = T(.35f + q * .1f); float side = q % 2 == 0 ? 1 : -1; var tip = from + new Vector3(side * h * (.36f - q * .03f), h * Random.Range(.1f, .2f), Random.Range(-.2f, .4f)); var m = Vector3.Lerp(from, tip, .55f) + Vector3.down * .06f; foreach (var (a, b, w) in new[] { (from, m, .07f), (m, tip, .04f) }) { k.Quad(Bit.Bark, (a + b) / 2, (b - a) / 2, Vector3.up * w, face, true); k.Quad(Bit.Bark, (a + b) / 2, (b - a) / 2, face * w, Vector3.up, true); } if (q < 3) k.Quad(Bit.LeafB, m + Vector3.down * .28f, Vector3.right * .14f, Vector3.up * .3f, face, true); }
                        for (int q = 0; q < 5; q++) Toad(k, G(Random.Range(-.7f, .7f), Random.Range(.25f, .7f)), Random.Range(.07f, .14f)); Block(at, new Vector3(.7f, 2, .7f)); break;
                    }
                case "peat": for (int y = 0; y < 5; y++) for (int x = 0; x < 6 - y; x++) k.Box(Bit.Soil, Bit.Soil, G((x - (5 - y) / 2f) * .42f, y % 2 * .05f) + Vector3.up * y * .22f, .4f, .2f, .8f, Quaternion.Euler(0, Random.Range(-5f, 5f), 0) * face); k.Box(Bit.Wood, Bit.Wood, G(1.7f, .2f), .06f, 1.3f, .06f, face); k.Box(Bit.Coal, Bit.Coal, G(1.7f, .2f) + Vector3.down * .02f, .24f, .34f, .05f, face); Block(at, new Vector3(2.7f, 1.2f, 1)); break;
                case "reeds": for (int q = 0; q < 5; q++) Rushes(k, G(Random.Range(-1.2f, 1.2f), Random.Range(-.6f, .6f)), Random.Range(1.1f, 1.7f)); Block(at, new Vector3(2, 1.2f, .8f)); break;
                case "berries": k.Bush(at + Vector3.up * .7f, new Vector3(1.4f, .95f, 1), Greens, new[] { Random.value < .5f ? Bit.Grape : Bit.Apple }, .22f, .2f); Block(at, new Vector3(2.2f, 1.2f, 1.4f)); break;
                case "camp":
                    float turn = Random.Range(18, 38) * (Random.value < .5f ? 1 : -1); Pup(k, G(-.3f, -.6f), turn, dune); var fire = G(1.9f, .9f); for (int q = 0; q < 6; q++) { var d = Quaternion.Euler(0, q * 60, 0) * Vector3.forward * .42f; k.Box(Bit.Stone, Bit.Stone, fire + d, .22f, .16f, .2f, face); } Flame(root, fire + Vector3.up * .15f, .9f); { var l = new GameObject("Camp light").AddComponent<Light>(); l.transform.SetParent(root); l.transform.position = fire + Vector3.up * .8f; l.type = LightType.Point; l.color = C(1, .55f, .22f); l.range = 8; l.intensity = r.id == "Frostpeak" ? 1.1f : 2; l.lightmapBakeType = LightmapBakeType.Realtime; l.gameObject.AddComponent<Flicker>(); Halo(l, 2.4f, .6f); }
                    Block(G(-.3f, -.6f), new Vector3(2, 1.5f, 2.5f), turn); Block(fire, new Vector3(1, .5f, 1)); Prop("Trunk_Lumber", p.x + 2.1f, p.y - .7f, 0, .45f); break;
                case "palm": { float lean = Random.Range(-.9f, .9f), h = Random.Range(3.6f, 5.2f); Vector3 T(float q) => at + new Vector3(lean * q * q, h * q, 0); for (int q = 0; q < 9; q++) { var a = T(q / 9f); var b = T((q + 1) / 9f); k.Quad(Bit.Wood, (a + b) / 2, Vector3.right * (.17f - q * .008f), (b - a) / 2, face, true); k.Quad(Bit.Wood, (a + b) / 2, Vector3.forward * (.17f - q * .008f), (b - a) / 2, Vector3.right, true); } var top = T(1); for (int q = 0; q < 9; q++) { var d = Quaternion.Euler(0, q * 40 + 11, 0) * Vector3.forward; for (int w = 0; w < 3; w++) { var a = top + d * w * .7f + Vector3.up * (.42f * w - .3f * w * w); var b = top + d * (w + 1) * .7f + Vector3.up * (.42f * (w + 1) - .3f * (w + 1) * (w + 1)); k.Quad(Bit.Frond, (a + b) / 2, Vector3.Cross(Vector3.up, d) * (w == 2 ? .22f : .34f), (b - a) / 2, Vector3.up + d * .3f, true); } } for (int q = 0; q < 3; q++) k.Puff(Bit.Coco, top + new Vector3(q * .2f - .2f, -.14f, .16f), face, .13f); Block(at, new Vector3(.5f, 2.2f, .5f)); break; }
                case "parasol": k.Box(Bit.Wood, Bit.Wood, at, .07f, 2.1f, .07f, face); for (int q = 0; q < 8; q++) { var a = Quaternion.Euler(0, q * 45, 0) * Vector3.forward; var b = Quaternion.Euler(0, 22.5f, 0) * a; k.Quad(q % 2 == 0 ? Bit.Flag0 : Bit.Flag4, at + Vector3.up * 1.95f + b * .58f, Vector3.Cross(Vector3.up, b) * .48f, -b * .6f + Vector3.down * -.18f, Vector3.up + b * .4f, true); } k.Quad(Bit.RedCloth, G(1.2f, .3f) + Vector3.up * .04f, Vector3.right * .45f, face * .85f, Vector3.up); k.Box(Bit.Basket, Bit.Soil, G(-1, .4f), .45f, .3f, .35f, face); k.Heap(Bit.Lemon, G(-1, .4f) + Vector3.up * .28f, .45f, .35f, face, .1f); Block(at, new Vector3(.4f, 2, .4f)); break;
                case "castle": for (int q = 0; q < 5; q++) { float w = q == 0 ? .8f : .36f; var f = q == 0 ? at : G(q % 2 == 0 ? .62f : -.62f, q < 3 ? .55f : -.55f); k.Box(Bit.Sand, Bit.Sand, f, w, q == 0 ? .8f : .6f, w, face); if (q < 2) k.Quad(Bit.Flag1, f + Vector3.up * (q == 0 ? 1.05f : .82f), Vector3.right * .14f, Vector3.up * .14f, face, true); } for (int q = 0; q < 5; q++) Shell(k, G(Random.Range(-1.3f, 1.3f), Random.Range(.8f, 1.5f))); Block(at, new Vector3(1.7f, .8f, 1.6f)); break;
                case "wreck": Prop("Boat1", p.x, p.y, Random.Range(0, 360), .9f, -.35f).transform.Rotate(24, 0, 0, Space.World); Prop("Barrel2", p.x + 1.7f, p.y + 1.2f, 0, .7f); break;
                case "crates": Prop("Cargo_group" + Random.Range(1, 3), p.x, p.y, Random.Range(0, 360), .8f); break;
                case "nets": Prop("Fishnet1", p.x, p.y, Random.Range(-30, 30), .9f); Prop("Barrel1", p.x + 2, p.y + .6f, 0, .7f); break;
                case "snowman": foreach (var (y, s) in new[] { (.42f, .5f), (1.05f, .36f), (1.5f, .25f) }) for (int q = 0; q < 26; q++) { var d = Random.onUnitSphere; if (d.z < 0) d.z = -d.z; k.Puff(Bit.Snow, at + Vector3.up * y + d * s * .7f, d, s * .55f); } k.Puff(Bit.Coco, at + new Vector3(-.09f, 1.56f, .3f), face, .045f); k.Puff(Bit.Coco, at + new Vector3(.09f, 1.56f, .3f), face, .045f); k.Puff(Bit.Orange, at + new Vector3(0, 1.48f, .33f), face, .055f); k.Quad(Bit.RedCloth, at + new Vector3(0, 1.28f, .27f), Vector3.right * .3f, Vector3.up * .06f, face, true); k.Box(Bit.Coal, Bit.Coal, at + Vector3.up * 1.7f, .34f, .26f, .3f, face); Block(at, new Vector3(1, 1.8f, 1)); break;
                case "drift": for (int q = 0; q < 70; q++) { var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y); if (d.z < 0) d.z = -d.z; k.Puff(Bit.Snow, at + Vector3.Scale(d, new Vector3(1.7f, .7f, 1)), d, .3f); } k.Bush(G(.5f, 1) + Vector3.up * .2f, new Vector3(.5f, .35f, .4f), new[] { Bit.Pine, Bit.LeafB }, Berries[made % 3], .35f, .15f); Block(at, new Vector3(2.8f, .8f, 1.7f)); break;
                case "crystals": for (int q = 0; q < 6; q++) { float h = Random.Range(.7f, 2.2f), t = Random.Range(-.35f, .35f); var f = G(Random.Range(-1f, 1f), Random.Range(-.4f, .5f)); var up = new Vector3(t, 1, Random.Range(-.1f, .2f)).normalized * h / 2; k.Quad(Bit.Ice, f + up, Vector3.right * h * .16f, up, face, true); k.Quad(Bit.Ice, f + up, Vector3.forward * h * .16f, up, Vector3.right, true); } { var l = new GameObject("Crystal light").AddComponent<Light>(); l.transform.SetParent(root); l.transform.position = at + Vector3.up * .9f; l.type = LightType.Point; l.color = C(.45f, .8f, 1); l.range = 6; l.intensity = 1.4f; l.lightmapBakeType = LightmapBakeType.Realtime; Halo(l, 2.2f, .5f); } Block(at, new Vector3(2.2f, 1.6f, 1.1f)); break;
                case "stones": for (int q = 0; q < 3; q++) { var f = G(q * 1.35f - 1.35f, Random.Range(-.35f, .35f)); Menhir(f, Random.Range(1.5f, 2.7f), Random.Range(.75f, 1)); if (dune) Scrub(k, f + face * .55f, .45f); else Fern(k, f + face * .55f, r.id == "Frostpeak" ? Bit.Pine : Bit.LeafA, .3f); } Block(at, new Vector3(3.4f, 2, .8f)); break;
            }
        }
        k.Finish("Set pieces"); Debug.Log($"[RPG] {r.id}: {made} set pieces");
    }
    static void Fern(Dresser k, Vector3 at, Bit leaf, float s) { for (int q = 0; q < 5; q++) { var d = Quaternion.Euler(0, -80 + q * 40, 0) * Vector3.forward; k.Quad(leaf == Bit.LeafC ? Bit.Frond : leaf, at + d * s * .4f + Vector3.up * s * .42f, Vector3.Cross(Vector3.up, d) * s * .3f, (d * .8f + Vector3.up * .8f) * s * .55f, Vector3.up + Vector3.forward * .6f, true); } }
    static void Toad(Dresser k, Vector3 at, float s) => k.Quad(Bit.Toad, at + Vector3.up * s * .9f, Vector3.right * s, Vector3.up * s, Vector3.forward + Vector3.up * .5f, true);
    static void Shell(Dresser k, Vector3 at) => k.Quad(Random.value < .5f ? Bit.Shell : Bit.Star, at + Vector3.up * .05f, Quaternion.Euler(0, Random.Range(0, 360), 0) * Vector3.right * .13f, Quaternion.Euler(0, Random.Range(0, 360), 0) * Vector3.forward * .13f, Vector3.up, true);
    /// Hedges, fences and low walls where the walkable land ends on open ground, so nobody runs into a wall they cannot see.
    static void Border()
    {
        Physics.SyncTransforms(); var player = GameObject.Find("Player"); var bad = Walls.Find(zone.id, player.transform.position, out _); var gates = Object.FindObjectsOfType<Portal>().Select(p => p.transform.position).ToList(); var old = Random.state; Random.InitState(909); var k = new Dresser(); var put = new List<Vector3>(); bool snow = zone.id == "Frostpeak", coast = zone.id == "Saltcove", dune = zone.id == "Suncleft"; var greens = snow ? new[] { Bit.Pine, Bit.Pine, Bit.LeafB } : Greens; int n = 0;
        float Land(Vector3 p, float y) => Physics.Raycast(new Vector3(p.x, y + 1.5f, p.z), Vector3.down, out var h, 4, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) ? h.point.y : y;
        foreach (var (p, d, by) in bad)
        {
            if (by != "area limit" || zone.id == "Fenmere" && OnDeck(new Vector2(p.x, p.z), .4f) || gates.Any(g => (g - p).sqrMagnitude < 30)) continue; var at = p + d * .62f; at.y = Land(at, p.y); if (put.Any(q => (q - at).sqrMagnitude < .62f)) continue; put.Add(at); n++; var along = Vector3.Cross(Vector3.up, d).normalized; float kind = Mathf.PerlinNoise(p.x * .07f + 31, p.z * .07f + 7), r = Random.value;
            if (dune)
            {   // field stones half buried, with whatever grows in their lee
                if (kind < .55f) for (int i = 0; i < 4; i++) { var f = at + along * (i * .29f - .43f) + d * Random.Range(-.1f, .1f); f.y = Land(f, at.y) - .1f; k.Box(Bit.Clay, Bit.Clay, f, .36f, Random.Range(.3f, .62f), .42f, Quaternion.Euler(0, Random.Range(-16f, 16f), 0) * -d); }
                if (kind >= .55f || r < .3f) { Scrub(k, at + d * .3f, Random.Range(.6f, 1.05f)); Scrub(k, at + d * .2f + along * .5f, Random.Range(.4f, .8f)); } if (r > .9f) Cactus(k, at + d * .7f, Random.Range(1, 1.9f));
            }
            else if (kind < (coast ? .5f : .4f))
            {   // rail fence
                var a = at - along * .56f; var b = at + along * .56f; a.y = Land(a, at.y); b.y = Land(b, at.y); k.Box(Bit.Wood, Bit.Wood, a + Vector3.down * .1f, .15f, 1.05f, .15f, -d); if (snow) k.Puff(Bit.Snow, a + Vector3.up * .97f, Vector3.up, .12f);
                foreach (float h in new[] { .42f, .76f }) { var m = (a + b) / 2 + Vector3.up * h; var half = (b - a) / 2 * 1.08f; k.Quad(Bit.Wood, m - d * .05f, half, Vector3.up * .055f, -d, true); k.Quad(Bit.Wood, m + Vector3.up * .055f, half, d * .05f, Vector3.up, true); }
                if (r < .3f) k.Bush(at + d * .35f + Vector3.up * .25f, new Vector3(.45f, .32f, .3f), greens, snow ? Berries[n % 3] : Beds[n / 9 % Beds.Length], .3f, .17f);
            }
            else if (kind < .52f && !coast)
            {   // low wall of field stones
                for (int i = 0; i < 4; i++) { var f = at + along * (i * .29f - .43f) + d * Random.Range(-.05f, .05f); f.y = Land(f, at.y) - .06f; k.Box(Bit.Stone, Bit.Stone, f, .33f, Random.Range(.4f, .58f), .42f, Quaternion.Euler(0, Random.Range(-9f, 9f), 0) * -d); }
                if (snow) for (int i = 0; i < 3; i++) k.Puff(Bit.Snow, at + along * (i * .35f - .35f) + Vector3.up * .5f, Vector3.up, .2f); else if (r < .35f) Fern(k, at - d * .3f, Bit.LeafA, .3f);
            }
            else if (coast && p.x < 0 || coast && kind < .72f) for (int i = 0; i < 9; i++) { float h = Random.Range(.35f, .65f); var f = at + along * Random.Range(-.6f, .6f) + d * Random.Range(-.1f, .5f); f.y = Land(f, at.y); k.Quad(Bit.Reed, f + Vector3.up * h, Vector3.right * .2f, new Vector3(Random.Range(-.12f, .12f), h, 0), Vector3.forward + Vector3.up, true); }
            else
            {   // hedge
                float s = Random.Range(.62f, .95f); if (zone.id == "Fenmere") { for (int i = -1; i < 2; i++) Bog(k, at + d * .2f + along * i * .4f, s * 1.2f); continue; } k.Bush(at + d * .2f + Vector3.up * s * .55f, new Vector3(.8f, s * .8f, .55f), greens, snow ? Berries[(int)(p.x / 14) % 3] : Beds[(int)(p.x / 11 + p.z / 13) % Beds.Length], r < .55f ? .1f : .32f, .24f); if (snow) for (int i = 0; i < 4; i++) k.Puff(Bit.Snow, at + d * .2f + new Vector3(Random.Range(-.5f, .5f), s * 1.15f, Random.Range(-.2f, .3f)), Vector3.up, .2f);
            }
        }
        k.Finish("Border"); Random.state = old; Debug.Log($"[RPG] border {zone.id}: {n} m dressed, {k.quads} squares");
    }
    /// Small plants and beach finds that people can walk through.
    static void Cover(Region r, int count)
    {
        var k = new Dresser(); int n = 0; for (int i = 0; i < count * 12 && n < count; i++)
        {
            var p = new Vector2(Random.Range(6f, r.w - 6), Random.Range(6f, r.l - 6)); float o = r.Open(p); if (o > (r.id == "Outskirts" ? 6 : 12) || r.Road(p) < 2.4f || r.id == "Outskirts" && r.noTree(p) || Y(p.x, p.y) < r.water + .3f || Mathf.PerlinNoise(p.x * .11f, p.y * .11f) < .4f || r.id == "Fenmere" && OnDeck(p, .6f)) continue; n++; var at = V3(p.x, p.y); float pick = Random.value; bool green = p.x < 104;
            if (r.id == "Frostpeak") { if (pick < .5f) for (int q = 0; q < 5; q++) k.Puff(Bit.Snow, at + new Vector3(Random.Range(-.4f, .4f), .08f, Random.Range(-.2f, .2f)), Vector3.up, Random.Range(.16f, .3f)); else if (pick < .8f) Fern(k, at, Bit.Pine, Random.Range(.25f, .5f)); else k.Bush(at + Vector3.up * .2f, new Vector3(.4f, .28f, .3f), new[] { Bit.Pine, Bit.LeafB }, Berries[n % 3], .35f, .13f); }
            else if (r.id == "Suncleft") { if (pick < .6f) Scrub(k, at, Random.Range(.35f, .8f)); else if (pick < .88f) for (int q = 0; q < 4; q++) { float s = Random.Range(.1f, .26f); k.Box(Bit.Clay, Bit.Clay, at + new Vector3(Random.Range(-.6f, .6f), -.04f, Random.Range(-.4f, .4f)), s * 1.4f, s, s, Quaternion.Euler(0, Random.Range(0, 90f), 0) * Vector3.forward); } else Cactus(k, at, Random.Range(.4f, .9f)); }
            else if (r.id == "Saltcove" && !green) { if (pick < .55f) Shell(k, at); else if (pick < .85f) for (int q = 0; q < 6; q++) { float h = Random.Range(.3f, .7f); k.Quad(Bit.Reed, at + new Vector3(Random.Range(-.35f, .35f), h, Random.Range(-.2f, .2f)), Vector3.right * .16f, new Vector3(Random.Range(-.12f, .12f), h, 0), Vector3.forward + Vector3.up, true); } else k.Bush(at + Vector3.up * .15f, new Vector3(.4f, .22f, .3f), new[] { Bit.LeafC, Bit.LeafA }, Beds[2], .5f, .12f); }
            else if (r.id == "Fenmere") { if (pick < .72f) Bog(k, at, Random.Range(.5f, .95f)); else if (pick < .92f) Fern(k, at, Bit.LeafC, Random.Range(.3f, .6f)); else Toad(k, at, Random.Range(.08f, .16f)); }
            else if (pick < .5f) Fern(k, at, Bit.LeafC, Random.Range(.3f, .6f)); else if (pick < .7f) for (int q = 0; q < 3; q++) Toad(k, at + new Vector3(Random.Range(-.4f, .4f), 0, Random.Range(-.25f, .25f)), Random.Range(.08f, .18f)); else k.Bush(at + Vector3.up * .22f, new Vector3(.45f, .3f, .36f), Greens, Beds[Random.Range(0, Beds.Length)], .55f, .13f);
        }
        k.Finish("Ground plants");
    }
    /// Keeps everyone inside the designed part of an area. Without this people could climb to the edge of the land.
    static System.Func<Vector2, bool> Edge(Region r) => p => r.Open(p) > 7.5f || p.x < 5 || p.y < 5 || p.x > r.w - 5 || p.y > r.l - 5;
    static Dictionary<string, (int n, Vector3[] avoid, string[] kinds, int homes, (Vector2 at, Vector2 way, string name, Material cloth, bool shut)[] gates)> Plan => new Dictionary<string, (int, Vector3[], string[], int, (Vector2, Vector2, string, Material, bool)[])>
    {
        { "Whisperwood", (62, new[] { new Vector3(70, 158, 17), new Vector3(120, 38, 24), new Vector3(190, 128, 11), new Vector3(70, 268, 9) }, new[] { "log", "toadstools", "rocks", "berries", "stones", "rocks", "log", "camp", "berries" }, 3, null) },
        { "Greenhollow", (58, new[] { new Vector3(188, 44, 15), new Vector3(56, 86, 11), new Vector3(112, 212, 46), new Vector3(112, 242, 56), new Vector3(124, 108, 3), new Vector3(44, 96, 3), new Vector3(152, 60, 3) }, new[] { "hay", "fruit", "patch", "hive", "fruit", "scarecrow", "rocks", "hay", "berries", "camp" }, 6, new[] { (new Vector2(112, 285), Vector2.up, "Port Halewick", Blue, false), (new Vector2(64, 17), Vector2.down, "Frostpeak", Linen, true) }) },
        { "Saltcove", (92, new[] { new Vector3(122, 36, 16), new Vector3(102, 218, 58), new Vector3(158, 158, 9), new Vector3(26, 125, 12) }, new[] { "palm", "parasol", "palm", "castle", "wreck", "palm", "crates", "palm", "nets", "rocks", "camp", "palm" }, 4, new[] { (new Vector2(17, 125), Vector2.left, "Suncleft", Red, false) }) },
        { "Frostpeak", (112, new[] { new Vector3(146, 94, 16), new Vector3(110, 34, 24), new Vector3(116, 172, 11), new Vector3(107, 230, 50), new Vector3(107, 258, 54) }, new[] { "drift", "crystals", "rocks", "drift", "snowman", "stones", "log", "camp", "crystals", "rocks" }, 5, new[] { (new Vector2(106, 300), Vector2.up, "Greenhollow", Green, false) }) },
            { "Fenmere", (46, new[] { new Vector3(32, 88, 15), new Vector3(120, 18, 10), new Vector3(188, 84, 9) }, new[] { "snag", "peat", "log", "toadstools", "snag", "reeds", "rocks", "snag", "berries", "reeds" }, 0, new[] { (new Vector2(120, 14), Vector2.down, "Whisperwood", Green, false) }) },
            { "Suncleft", (74, new[] { new Vector3(116, 34, 24), new Vector3(184, 90, 13), new Vector3(176, 212, 20), new Vector3(106, 222, 52), new Vector3(150, 118, 4), new Vector3(70, 60, 4) }, new[] { "cactus", "rocks", "scrub", "ribs", "cactus", "shards", "scrub", "stones", "camp", "cactus", "rocks", "scrub" }, 0, new[] { (new Vector2(203, 226), Vector2.right, "Saltcove", Blue, false) }) },
    };
    static void Furnish(Region r) { var p = Plan[r.id]; Pieces(r, p.n, p.avoid, p.kinds); Cover(r, r.id == "Frostpeak" ? 900 : 640); }
}
