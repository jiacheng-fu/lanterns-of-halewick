using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using UnityEngine.AI; using Random = UnityEngine.Random;

/// Flowers, climbing roses, produce, market tables, cypresses and bunting. Everything is made in code from one small pixel texture and merged into a few meshes.
public static partial class WorldBuilder
{
    const int Cells = 8, Px = 16; enum Bit { LeafA, LeafB, LeafC, Pine, Rose, Pink, White, Yellow, Lilac, Coral, Apple, Orange, Pumpkin, Cabbage, Grape, Lemon, Wood, Cloth, Clay, Rope, Flag0, Flag1, Flag2, Flag3, Flag4, RedCloth, Basket, Soil }
    static Material dressMat; static Material DressMat
    {
        get
        {
            if (dressMat) return dressMat; Directory.CreateDirectory(TexDir); int n = Cells * Px; var t = new Texture2D(n, n, TextureFormat.RGBA32, false); var none = new Color(0, 0, 0, 0); for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { int id = x / Px + y / Px * Cells; t.SetPixel(x, y, id <= (int)Bit.Soil ? Pixel((Bit)id, x % Px, y % Px) : none); }
            string p = TexDir + "dressing.png"; File.WriteAllBytes(p, t.EncodeToPNG()); AssetDatabase.ImportAsset(p); var i = (TextureImporter)AssetImporter.GetAtPath(p); i.filterMode = FilterMode.Point; i.mipmapEnabled = false; i.textureCompression = TextureImporterCompression.Uncompressed; i.alphaIsTransparency = true; i.wrapMode = TextureWrapMode.Clamp; i.SaveAndReimport();
            string mp = TexDir + "dressing.mat"; dressMat = AssetDatabase.LoadAssetAtPath<Material>(mp); if (!dressMat) { dressMat = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(dressMat, mp); }
            dressMat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(p); dressMat.SetFloat("_Mode", 1); dressMat.SetOverrideTag("RenderType", "TransparentCutout"); dressMat.EnableKeyword("_ALPHATEST_ON"); dressMat.SetFloat("_Cutoff", .5f); dressMat.renderQueue = 2450; dressMat.SetFloat("_Glossiness", 0); dressMat.SetFloat("_SpecularHighlights", 0); EditorUtility.SetDirty(dressMat); return dressMat;
        }
    }
    static Color Pixel(Bit b, int x, int y)
    {
        float u = x - 7.5f, v = y - 7.5f, r = Mathf.Sqrt(u * u + v * v), a = Mathf.Atan2(v, u), n = H(x, y, 40 + (int)b); var none = new Color(0, 0, 0, 0); float lit = 1 + (v - u) * .028f;
        Color Tone(Color c, float k) { k = Mathf.Round(k * 6) / 6; return new Color(c.r * k, c.g * k, c.b * k, 1); }
        Color Leaves(Color c, int s) { float best = -1; for (int i = 0; i < 7; i++) { float cx = H(i, 1, s) * 11 + 2, cy = H(i, 2, s) * 11 + 2, d = (H(i, 3, s) - .5f) * 3; float px = x - cx, py = y - cy, l = px * Mathf.Cos(d) + py * Mathf.Sin(d), w = -px * Mathf.Sin(d) + py * Mathf.Cos(d); if (l * l / 12 + w * w / 3.4f < 1) best = .62f + H(i, 4, s) * .5f + (Mathf.Abs(w) < .5f ? .18f : 0); } return best < 0 ? none : Tone(c, best); }
        Color Bloom(Color c, Color eye, int petals) { float edge = 5.4f + 1.5f * Mathf.Cos(a * petals); if (r > edge) return none; return r < 1.7f ? Tone(eye, 1) : Tone(c, (.72f + .3f * r / edge) * lit + (Mathf.Abs(Mathf.Sin(a * petals / 2)) > .96f ? -.16f : 0)); }
        Color RoseOf(Color c) { if (r > 6.6f + Mathf.Cos(a * 5) * .7f) return none; return Tone(c, (.7f + .34f * Mathf.Abs(Mathf.Sin(r * 1.35f + a))) * lit); }
        Color Ball(Color c, float size, bool stalk) { if (stalk && Mathf.Abs(u) < 1 && v > size - 1 && v < size + 2) return Tone(C(.35f, .5f, .2f), .8f); if (r > size) return none; float k = 1.02f + (v - u) * .055f; if (r > size - 1) k -= .22f; if ((new Vector2(u + 2, v - 2.5f)).magnitude < 1.3f) k += .5f; return Tone(c, k); }
        switch (b)
        {
            case Bit.LeafA: return Leaves(C(.3f, .55f, .2f), 51); case Bit.LeafB: return Leaves(C(.22f, .45f, .2f), 52); case Bit.LeafC: return Leaves(C(.46f, .66f, .24f), 53);
            case Bit.Pine: return Leaves(C(.17f, .37f, .2f), 54); case Bit.Rose: return RoseOf(C(.86f, .1f, .24f)); case Bit.Pink: return RoseOf(C(1, .5f, .64f)); case Bit.White: return Bloom(C(1, .97f, .9f), C(1, .78f, .2f), 6); case Bit.Yellow: return Bloom(C(1, .8f, .22f), C(.75f, .42f, .1f), 7); case Bit.Lilac: return Bloom(C(.68f, .5f, 1), C(1, .9f, .5f), 5); case Bit.Coral: return RoseOf(C(1, .68f, .5f));
            case Bit.Apple: return Ball(C(.86f, .16f, .12f), 6.4f, true); case Bit.Orange: return Ball(C(1, .55f, .12f), 6.2f, false); case Bit.Lemon: return Ball(C(1, .86f, .25f), 6, false); case Bit.Grape: { var c = none; for (int i = 0; i < 7; i++) { var q = new Vector2(x - 4 - i % 3 * 4, y - 12 + i / 3 * 4 - i % 3); if (q.magnitude < 2.5f) c = Tone(C(.45f, .25f, .62f), 1 + (q.y - q.x) * .14f); } return c; }
            case Bit.Pumpkin: if (Mathf.Abs(u) < 1.2f && v > 4) return v < 7 ? Tone(C(.4f, .45f, .2f), 1) : none; return u * u / 52 + v * v / 32 > 1 ? none : Tone(C(1, .5f, .12f), (.8f + .26f * Mathf.Abs(Mathf.Cos(u * .62f))) * lit); case Bit.Cabbage: return r > 6.8f + Mathf.Cos(a * 7) * .5f ? none : Tone(C(.55f, .8f, .36f), (.7f + .4f * Mathf.Abs(Mathf.Sin(r * .95f + a * 1.5f))) * lit);
            case Bit.Wood: { var c = Mul(C(.6f, .4f, .23f), y % 5 == 0 ? .5f : .85f + .25f * H(y / 5, x / 7, 61)); if (x < 2 || x > 13) c = Mul(C(.5f, .32f, .18f), x == 2 || x == 13 ? .6f : 1); c.a = 1; return c; } case Bit.Cloth: return Tone(C(.98f, .95f, .88f), .86f + .14f * Mathf.Sin(x * 1.2f) * (1 - y / 15f) + (y == 1 ? -.2f : 0)); case Bit.RedCloth: return Tone(x / 4 % 2 == 0 ? C(.78f, .15f, .14f) : C(.95f, .88f, .76f), .86f + .1f * n); case Bit.Clay: return Tone(C(.74f, .42f, .27f), (y > 11 ? 1.15f : .9f) + (7 - x) * .02f + n * .08f); case Bit.Rope: return Tone(C(.6f, .48f, .32f), .8f + .3f * (x % 4 / 3f)); case Bit.Basket: return Tone(C(.76f, .56f, .3f), (x / 2 + y / 2) % 2 == 0 ? 1.05f : .72f); case Bit.Soil: return Tone(C(.3f, .2f, .14f), .8f + n * .4f);
        }
        var flag = new[] { C(.86f, .2f, .16f), C(.98f, .74f, .2f), C(.2f, .58f, .36f), C(.36f, .32f, .78f), C(.96f, .92f, .82f) }[b - Bit.Flag0]; return Mathf.Abs(u) > (y + 1) * .5f ? none : Tone(flag, y > 13 ? .75f : .95f + .1f * n - Mathf.Abs(u) * .015f);
    }

    /// Merges coloured squares into one mesh per 30 metre patch of ground.
    class Dresser
    {
        readonly Dictionary<Vector2Int, (List<Vector3> v, List<Vector3> n, List<Vector2> u, List<int> t)> parts = new Dictionary<Vector2Int, (List<Vector3>, List<Vector3>, List<Vector2>, List<int>)>(); public int quads;
        public void Quad(Bit b, Vector3 c, Vector3 right, Vector3 up, Vector3 normal, bool both = false)
        {
            var key = new Vector2Int(Mathf.FloorToInt(c.x / 30), Mathf.FloorToInt(c.z / 30)); if (!parts.TryGetValue(key, out var p)) parts[key] = p = (new List<Vector3>(), new List<Vector3>(), new List<Vector2>(), new List<int>()); int i = p.v.Count; float s = 1f / Cells, x = (int)b % Cells * s, y = (int)b / Cells * s, e = .002f; quads++;
            p.v.AddRange(new[] { c - right - up, c + right - up, c + right + up, c - right + up }); for (int k = 0; k < 4; k++) p.n.Add(normal.normalized); p.u.AddRange(new[] { new Vector2(x + e, y + e), new Vector2(x + s - e, y + e), new Vector2(x + s - e, y + s - e), new Vector2(x + e, y + s - e) });
            bool flip = Vector3.Dot(Vector3.Cross(up, right), normal) < 0; var f = new[] { i, i + 3, i + 2, i, i + 2, i + 1 }; if (flip || both) p.t.AddRange(f.Reverse()); if (!flip || both) p.t.AddRange(f);
        }
        public void Puff(Bit b, Vector3 at, Vector3 dir, float size) { var f = (dir + Vector3.forward * .7f + Random.insideUnitSphere * .35f).normalized; var r = Vector3.Cross(Vector3.up, f).normalized; var u = Vector3.Cross(f, r); float a = Random.Range(-.6f, .6f); var r2 = r * Mathf.Cos(a) + u * Mathf.Sin(a); Quad(b, at, r2 * size, Vector3.Cross(f, r2) * size, dir * .7f + Vector3.up * .5f + Vector3.forward * .2f, true); }
        /// A rounded bush. bloom is the share of flowers among the outer leaves.
        public void Bush(Vector3 c, Vector3 size, Bit[] leaf, Bit[] flower, float bloom, float grain = .17f)
        {
            int n = Mathf.RoundToInt((size.x * size.y + size.x * size.z + size.y * size.z) * 125 * .0289f / (grain * grain)); for (int i = 0; i < n; i++)
            { var d = Random.onUnitSphere; if (d.z < -.35f) d.z = -d.z; if (d.y < -.25f) d.y = -d.y; bool out_ = i > n * .45f; var at = c + Vector3.Scale(d, size) * (out_ ? Random.Range(.88f, 1.05f) : Random.Range(.55f, .85f)); if (at.y < c.y - size.y * .8f) at.y = c.y; if (out_ && Random.value < bloom) Puff(flower[Random.Range(0, flower.Length)], at + d * .04f, d, grain * Random.Range(.62f, .85f)); else Puff(leaf[Random.Range(0, leaf.Length)], at, d, grain * Random.Range(1f, 1.35f)); }
        }
        public void Box(Bit side, Bit top, Vector3 foot, float w, float h, float d, Vector3 face) { var r = Vector3.Cross(Vector3.up, face).normalized; var m = foot + Vector3.up * h / 2; Quad(side, m + face * d / 2, r * w / 2, Vector3.up * h / 2, face); Quad(side, m - face * d / 2, r * w / 2, Vector3.up * h / 2, -face); Quad(side, m + r * w / 2, face * d / 2, Vector3.up * h / 2, r); Quad(side, m - r * w / 2, face * d / 2, Vector3.up * h / 2, -r); Quad(top, m + Vector3.up * h / 2, r * w / 2, face * d / 2, Vector3.up); }
        public void Heap(Bit fruit, Vector3 mid, float w, float d, Vector3 face, float size) { var r = Vector3.Cross(Vector3.up, face).normalized; int n = Mathf.Max(5, Mathf.RoundToInt(w * d / (size * size * 1.9f))); for (int i = 0; i < n; i++) { float a = Random.Range(-1f, 1f), b = Random.Range(-1f, 1f); Puff(fruit, mid + r * a * (w / 2 - size) + face * b * (d / 2 - size * .7f) + Vector3.up * (size * .5f + (1 - Mathf.Max(Mathf.Abs(a), Mathf.Abs(b))) * size * 1.5f), Vector3.up + face * .3f, size); } }
        public void Finish(string name) { foreach (var kv in parts) { var me = new Mesh { name = name, indexFormat = kv.Value.v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 }; me.SetVertices(kv.Value.v); me.SetNormals(kv.Value.n); me.SetUVs(0, kv.Value.u); me.SetTriangles(kv.Value.t, 0); me.RecalculateBounds(); var g = new GameObject(name + " " + kv.Key, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(root); g.GetComponent<MeshFilter>().sharedMesh = me; g.GetComponent<MeshRenderer>().sharedMaterial = DressMat; g.isStatic = true; } }
    }

    static readonly Bit[][] Berries = { new[] { Bit.Apple, Bit.White }, new[] { Bit.White }, new[] { Bit.Rose, Bit.White } }, Beds = { new[] { Bit.Rose, Bit.Pink }, new[] { Bit.Pink, Bit.White }, new[] { Bit.White, Bit.Yellow }, new[] { Bit.Coral, Bit.White }, new[] { Bit.Lilac, Bit.White }, new[] { Bit.Rose }, new[] { Bit.Coral, Bit.Yellow } };
    static readonly Bit[] Greens = { Bit.LeafA, Bit.LeafB, Bit.LeafC }, Fruit = { Bit.Apple, Bit.Orange, Bit.Lemon, Bit.Pumpkin, Bit.Cabbage, Bit.Grape };
    /// Puts dressing along the edges of the walkable ground, where it frames the paths and never blocks them. town adds goods, tables, climbing roses and bunting.
    static void Dress(Vector3 start, Vector4 area, int groups, bool town, int strings, System.Func<Vector3, bool> skip = null, bool snow = false)
    {
        Physics.SyncTransforms(); var old = Random.state; Random.InitState(515); var k = new Dresser(); var pick0 = snow ? Berries : Beds; var greens = snow ? new[] { Bit.Pine, Bit.LeafB } : Greens; var taken = new List<Vector3>(); int bushes = 0, goods = 0, vines = 0, flags = 0, trees = 0; int mask = ~(1 << 2 | 1 << 4);
        var keep = Object.FindObjectsOfType<Door>().Select(d => d.transform.position).Concat(Object.FindObjectsOfType<Portal>().Select(d => d.transform.position)).Concat(Object.FindObjectsOfType<Pickup>().Select(d => d.transform.position)).Concat(Object.FindObjectsOfType<Readable>().Select(d => d.transform.position)).ToList();
        bool Edge(Vector3 near, out Vector3 at, out Vector3 away, out float wall)
        {
            at = away = default; wall = 99; if (!NavMesh.SamplePosition(near, out var h, 8, NavMesh.AllAreas) || !NavMesh.FindClosestEdge(h.position, out var e, NavMesh.AllAreas) || e.distance < .08f || e.distance > 9) return false; away = e.position - h.position; away.y = 0; if (away.sqrMagnitude < .004f) return false; away.Normalize(); at = e.position;
            if (skip != null && skip(at)) return false; var q = at; if (keep.Any(p => (p - q).sqrMagnitude < 5) || taken.Any(p => (p - q).sqrMagnitude < .7f)) return false; if (Physics.Raycast(at + Vector3.up * .7f, away, out var w, 3, mask, QueryTriggerInteraction.Ignore)) wall = w.distance;
            var foot = at + away * Mathf.Min(.35f, wall * .6f); if (!Physics.Raycast(foot + Vector3.up * 1.2f, Vector3.down, out var g, 2.2f, mask, QueryTriggerInteraction.Ignore) || Mathf.Abs(g.point.y - at.y) > .45f) return false; at = g.point; return Zone.Reachable(start, h.position);
        }
        for (int i = 0, made = 0; i < groups * 14 && made < groups; i++)
        {
            var p = new Vector3(Random.Range(area.x, area.z), start.y + Random.Range(-1f, 4f), Random.Range(area.y, area.w)); if (!Edge(p, out var at, out var away, out var wall)) continue; made++; var along = Vector3.Cross(Vector3.up, away); var bed = pick0[Random.Range(0, pick0.Length)]; bool back = away.z < -.3f; float pick = Random.value; int n = Random.Range(2, 6); var from = at;
            for (int j = 0; j < n; j++)
            {
                if (j > 0 && !Edge(from + along * (j * Random.Range(.95f, 1.35f)) - away * .3f, out at, out away, out wall)) break; if (j > 0 && Vector3.Distance(at, from) > n * 1.6f) break; taken.Add(at); var face = -away; float room = Mathf.Min(wall, 1.2f);
                if (town && pick < .3f && room > .5f)
                {   // market goods
                    goods++; var foot = at + away * .12f; var f = Fruit[Random.Range(0, Fruit.Length)]; if (back && Random.value < .4f && room > .7f) { k.Box(Bit.Cloth, Bit.Cloth, foot + away * .2f, 1.15f, .72f, .7f, face); var top = foot + away * .2f + Vector3.up * .72f; if (Random.value < .5f) { k.Box(Bit.Clay, Bit.Soil, top - along * .3f, .24f, .2f, .24f, face); k.Bush(top - along * .3f + Vector3.up * .38f, new Vector3(.3f, .24f, .26f), greens, bed, .75f, .11f); } k.Box(Bit.Basket, Bit.Soil, top + along * .2f, .55f, .16f, .45f, face); k.Heap(f, top + along * .2f + Vector3.up * .16f, .55f, .45f, face, .12f); taken.Add(at + along * .6f); }
                    else { int high = back && Random.value < .35f ? 2 : 1; for (int l = 0; l < high; l++) k.Box(Bit.Wood, Bit.Soil, foot + Vector3.up * (l * .36f) + along * Random.Range(-.06f, .06f), .78f, .36f, .56f, face); k.Heap(f, foot + Vector3.up * (high * .36f - .03f), .74f, .52f, face, f == Bit.Pumpkin || f == Bit.Cabbage ? .19f : .13f); }
                }
                else if (town && pick < .45f) { bushes++; float s = Random.Range(.42f, .56f); k.Box(Bit.Clay, Bit.Soil, at, s, s * .8f, s, face); k.Bush(at + Vector3.up * (s * .8f + .25f), new Vector3(.42f, .36f, .36f), greens, bed, .7f, .13f); }
                else if (pick > .9f && wall > 1.6f && !town || pick > .93f && wall > 1.6f) { trees++; float h = Random.Range(2.8f, 4.4f), w = h * .17f; var foot = at + away * .7f; for (int q = 0, m = (int)(h * 75); q < m; q++) { float y = Mathf.Pow(Random.value, .8f), a = Random.Range(-.6f, Mathf.PI + .6f), r = w * Mathf.Pow(1 - y, .65f) * Mathf.Min(1, y * 7 + .5f) * Random.Range(.75f, 1.04f); var d = new Vector3(Mathf.Cos(a), .3f, Mathf.Sin(a)); k.Puff(Random.value < .85f ? Bit.Pine : Bit.LeafB, foot + new Vector3(d.x * r, y * h + .08f, d.z * r), d, .17f); } taken.Add(foot); j++; }
                else { bushes++; float s = Random.Range(.4f, .74f); k.Bush(at + away * .15f + Vector3.up * s * .62f, new Vector3(s * 1.15f, s * .85f, s * .9f), greens, bed, Random.Range(.35f, .75f)); if (Random.value < .5f) k.Bush(at + away * .1f + along * .5f + Vector3.up * .16f, new Vector3(.3f, .2f, .26f), greens, pick0[Random.Range(0, pick0.Length)], .7f, .12f); }
            }
        }
        for (int i = 0; town && i < groups * 40 && vines < groups / 5; i++)
        {   // roses climbing the walls that face the camera
            var p = new Vector3(Random.Range(area.x, area.z), start.y + Random.Range(-1f, 4f), Random.Range(area.y, area.w)); if (!NavMesh.SamplePosition(p, out var h, 5, NavMesh.AllAreas) || !Physics.Raycast(h.position + Vector3.up * 1.4f, Vector3.back, out var w, 7, mask, QueryTriggerInteraction.Ignore) || w.collider is TerrainCollider || w.normal.z < .75f || taken.Any(q => (q - w.point).sqrMagnitude < 9) || keep.Any(q => (new Vector2(q.x, q.z) - new Vector2(w.point.x, w.point.z)).sqrMagnitude < 12) || !Zone.Reachable(start, h.position)) continue;
            float foot = Physics.Raycast(w.point + w.normal * .3f, Vector3.down, out var g, 3, mask, QueryTriggerInteraction.Ignore) ? g.point.y : h.position.y, half = Random.Range(.8f, 1.7f), high = Random.Range(2.4f, 4.4f); var along = Vector3.Cross(Vector3.up, w.normal).normalized; var bed = pick0[Random.Range(0, pick0.Length)]; int put = 0; var from = w.point + w.normal; from.y = foot; taken.Add(w.point); if (skip != null && skip(from)) continue;
            for (int q = 0; q < 420; q++) { float x = Random.Range(-1f, 1f), y = Random.value; float stem = Mathf.Abs(x - Mathf.Sin(y * 5 + i) * .35f); if (stem > .16f + y * .7f * Mathf.PerlinNoise(x * 2.5f + i, y * 4) * 1.8f) continue; if (!Physics.Raycast(from + along * x * half + Vector3.up * (.05f + y * high), -w.normal, out var hit, 2.4f, mask, QueryTriggerInteraction.Ignore) || hit.normal.y > .7f || hit.normal.z < .1f) continue; bool fl = Random.value < .1f + y * .3f; put++; k.Puff(fl ? bed[Random.Range(0, bed.Length)] : greens[Random.Range(0, greens.Length)], hit.point + hit.normal * (fl ? .13f : .06f), hit.normal, fl ? .13f : .19f); }
            if (put > 30) vines++;
        }
        var lines = new List<Vector3>(); for (int i = 0; i < strings * 260 && flags < strings; i++)
        {   // strings of flags between two houses, across the picture
            var p = new Vector3(Random.Range(area.x, area.z), start.y + Random.Range(-1f, 4f), Random.Range(area.y, area.w)); if (!NavMesh.SamplePosition(p, out var h, 5, NavMesh.AllAreas)) continue; var m = h.position + Vector3.up * Random.Range(4, 5.4f); var under = h.position + Vector3.back * ((m.y - h.position.y - .9f) / .384f); if (NavMesh.SamplePosition(under, out _, 1.6f, NavMesh.AllAreas) || NavMesh.SamplePosition(under + Vector3.back * 1.5f, out _, 1.2f, NavMesh.AllAreas)) continue; var dir = Quaternion.Euler(0, Random.Range(-14f, 14f), 0) * Vector3.right; if (lines.Any(q => (q - m).sqrMagnitude < 26)) continue;
            if (!Physics.Raycast(m, dir, out var a, 13, mask, QueryTriggerInteraction.Ignore) || !Physics.Raycast(m, -dir, out var b, 13, mask, QueryTriggerInteraction.Ignore) || a.distance + b.distance < 5 || a.collider is TerrainCollider || b.collider is TerrainCollider || !Zone.Reachable(start, h.position)) continue; lines.Add(m); lines.Add((a.point + b.point) / 2); flags++;
            float len = a.distance + b.distance; int n = Mathf.RoundToInt(len / .52f); Vector3 At(float t) => Vector3.Lerp(a.point, b.point, t) + Vector3.down * (4 * t * (1 - t) * len * .07f); for (int q = 0; q < n; q++) { var u = At(q / (float)n); var v = At((q + 1f) / n); var d = v - u; k.Quad(Bit.Rope, (u + v) / 2, d / 2, Vector3.up * .018f, Vector3.forward, true); var tilt = Vector3.forward * Random.Range(-.08f, .08f); k.Quad(Bit.Flag0 + (q + i) % 5, (u + v) / 2 + Vector3.down * .24f + tilt, d.normalized * .19f, Vector3.up * .23f - tilt, Vector3.forward + Vector3.up * .4f, true); }
        }
        k.Finish("Dressing"); Random.state = old; Debug.Log($"[RPG] dressing {zone.id}: {bushes} bushes, {goods} goods, {vines} vines, {trees} cypresses, {flags} strings, {k.quads} squares");
    }
}
