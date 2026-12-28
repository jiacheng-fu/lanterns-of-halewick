using System.Collections.Generic; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using Random = UnityEngine.Random;

/// Turns a drawn town plan (Plans.cs) into a place: ground shape, paving, town wall, gates, churchyard, harbour, houses, gardens and furniture.
/// Every plan is made in the same order real towns were: first the road, then the open space it widens into, then the plots along it, and last the wall round the outside.
public static partial class WorldBuilder
{
    class Street { public readonly float w; public readonly bool dirt; public readonly Vector2[] pts; public Street(float w, bool dirt, Vector2[] pts) { this.w = w; this.dirt = dirt; this.pts = pts; } public float Dist(Vector2 p) { float m = 999; for (int i = 1; i < pts.Length; i++) m = Mathf.Min(m, Seg(p, pts[i - 1], pts[i])); return m; } }
    /// Ground held up by a wall, with steps cut into its edge: a churchyard.
    class Raised
    {
        public readonly float high; public readonly Vector2 step, way, along; public readonly Vector2[] poly; public const float Run = 3.3f, Half = 1.6f;
        public Raised(float high, Vector2 step, Vector2[] poly) { this.high = high; this.step = step; this.poly = poly; int e = Enumerable.Range(0, poly.Length).OrderBy(i => Seg(step, poly[i], poly[(i + 1) % poly.Length])).First(); along = (poly[(e + 1) % poly.Length] - poly[e]).normalized; way = new Vector2(-along.y, along.x); var mid = poly.Aggregate((a, b) => a + b) / poly.Length; if (Vector2.Dot(mid - step, way) < 0) way = -way; }
        public bool OnSteps(Vector2 p, float m = 0) { var d = p - step; float b = Vector2.Dot(d, way); return Mathf.Abs(Vector2.Dot(d, along)) < Half + m && b > -.6f - m && b < Run + m; }
        public float Lift(Vector2 p) { float a = Mathf.InverseLerp(.3f, -.3f, Within(poly, p)); if (a > 0 && OnSteps(p, .15f)) a *= Mathf.Clamp01(Vector2.Dot(p - step, way) / Run); return a * high; }
    }
    class Lot { public readonly float x, z, yaw; public readonly int w, d, floors; public readonly bool side; public readonly string kind; public Lot(float x, float z, float yaw, int w, int d, int floors, bool side, string kind) { this.x = x; this.z = z; this.yaw = yaw; this.w = w; this.d = d; this.floors = floors; this.side = side; this.kind = kind; } }
    class Croft { public readonly float x, z, yaw, w, d; public readonly string kind; public Croft(float x, float z, float yaw, float w, float d, string kind) { this.x = x; this.z = z; this.yaw = yaw; this.w = w; this.d = d; this.kind = kind; } public Vector2 At(float a, float b) { var q = Quaternion.Euler(0, yaw, 0) * new Vector3(a, 0, b); return new Vector2(x + q.x, z + q.z); } public bool Has(Vector2 p) { var q = Quaternion.Euler(0, -yaw, 0) * new Vector3(p.x - x, 0, p.y - z); return Mathf.Abs(q.x) < w / 2 && Mathf.Abs(q.z) < d / 2; } }
    class Layout
    {
        public string name, look; public int open; public int[] towers, opens = new int[0]; public Vector2[] wall, basin, channel, lamps, stalls; public Street[] streets; public Vector2[][] squares, greens; public Raised[] yards; public Lot[] lots; public Croft[] crofts; public (string id, float x, float z, float r)[] fill, feats, folk;
        public List<(Vector2 at, Vector2 way, string name)> ways = new List<(Vector2, Vector2, string)>(); public List<Vector2> holes = new List<Vector2>();
        public Style st => look == "Farm" ? Farmy : look == "Coast" ? Coasty : look == "Port" ? Porty : look == "Dune" ? Duney : Peaky; public bool sea => basin != null;
        Rect box; public Rect Box { get { if (box.width == 0) box = Rect.MinMaxRect(wall.Min(p => p.x), wall.Min(p => p.y), wall.Max(p => p.x), wall.Max(p => p.y)); return box; } }
        /// Distance to the town wall, negative inside.
        public float Sd(Vector2 p) { var b = Box; float far = Mathf.Max(Mathf.Max(b.xMin - p.x, p.x - b.xMax), Mathf.Max(b.yMin - p.y, p.y - b.yMax)); return far > 25 ? far : Within(wall, p); }
    }
    static Vector2[] P(params float[] a) => Enumerable.Range(0, a.Length / 2).Select(i => new Vector2(a[i * 2], a[i * 2 + 1])).ToArray();
    /// Distance to the outline of a shape, negative inside.
    static float Within(Vector2[] v, Vector2 p) { float d = 9999; bool inn = false; for (int i = 0, j = v.Length - 1; i < v.Length; j = i++) { d = Mathf.Min(d, Seg(p, v[i], v[j])); if (v[i].y > p.y != v[j].y > p.y && p.x < (v[j].x - v[i].x) * (p.y - v[i].y) / (v[j].y - v[i].y) + v[i].x) inn = !inn; } return inn ? -d : d; }
    static readonly Style Farmy = new Style { id = "Farm", wall = "Plaster", vines = true }, Coasty = new Style { id = "Coast", wall = "Plaster", porch = true }, Peaky = new Style { id = "Peak", wall = "UnevenBrick", snow = 1, porch = true };

    /// Height added to the level ground of a town. All three lean towards the south, so the rows behind look out over the rows in front.
    static float Raise(Layout v, float x, float z)
    {
        var p = new Vector2(x, z); float h = v.look == "Farm" ? 3.6f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(272, 194, z)) : v.look == "Coast" ? 3.3f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(199.5f, 182.5f, z)) + 1.2f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(102, 80, x)) : v.look == "Dune" ? Bowl(v, x, z) : 8.4f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(292, 205, z)); foreach (var y in v.yards) h += y.Lift(p); return h;
    }
    /// Amberwell lies on a slope towards its gardens, level round the spring, which is dug deep.
    static float Bowl(Layout v, float x, float z) { var o = v.feats.First(q => q.id == "oasis"); float d = P2(x - o.x, z - o.z).magnitude; return 2.4f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(262, 186, Mathf.Lerp(o.z, z, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(8, 16, d))))) - 2.1f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(5.7f, 4.7f, d)); }
    /// The harbour basin and the deep water that leads to it.
    static float Dredge(Layout v, Vector2 p, float h) { if (!v.sea) return h; h = Mathf.Min(h, Mathf.Lerp(1.2f, h, Mathf.InverseLerp(-1.5f, 5, Within(v.channel, p)))); return Mathf.Lerp(h, 1.2f, Mathf.InverseLerp(.25f, -.3f, Within(v.basin, p))); }
    static float Paved(Layout v, Vector2 p)
    {
        if (v.Sd(p) > 9) return 0; float m = -9; foreach (var s in v.streets) if (!s.dirt) m = Mathf.Max(m, s.w / 2 - s.Dist(p)); foreach (var q in v.squares) m = Mathf.Max(m, -Within(q, p)); foreach (var g in v.greens) m = Mathf.Min(m, Within(g, p)); foreach (var y in v.yards) { float d = Within(y.poly, p); if (d < 0) m = Mathf.Max(-9, y.OnSteps(p, .2f) ? 1 : -9); } return Mathf.InverseLerp(-.6f, .4f, m + Noise(p.x, p.y, 3) * .9f + Noise(p.x, p.y, 1.1f) * .5f);
    }
    /// Trodden earth: the back lanes and the ground between the houses. Greens, gardens and the churchyard stay green.
    static float Yard(Layout v, Vector2 p, bool old = false)
    {
        if (v.Sd(p) > -.2f) return 0; foreach (var g in v.greens) if (Within(g, p) < .2f + Noise(p.x, p.y, 2)) return 0; foreach (var c in v.crofts) if (c.Has(p)) return 0; foreach (var y in v.yards) if (Within(y.poly, p) < .2f) { var d = p - y.step; return Mathf.InverseLerp(1.5f, .8f, Mathf.Abs(Vector2.Dot(d, y.along)) + Noise(p.x, p.y, 1.6f)) * (Vector2.Dot(d, y.way) < 7 ? 1 : 0); }
        float lane = 0; foreach (var s in v.streets) if (s.dirt) lane = Mathf.Max(lane, Mathf.InverseLerp(.5f, -.4f, s.Dist(p) - s.w / 2 + Noise(p.x, p.y, 2.4f))); bool lawn = !old && (Here == "game" || Varied.Contains(Here)); return Mathf.Max(lane, Mathf.InverseLerp(lawn ? -.02f : -.3f, lawn ? .26f : .06f, Noise(p.x, p.y, 4) + .08f));   // in the older towns the middle of a yard has grown over
    }
    static GameObject Solid(Transform g, Vector3 at, Vector3 size, float turn) { var b = new GameObject("Keep solid"); b.transform.SetParent(g); b.transform.SetPositionAndRotation(at, Quaternion.Euler(0, turn, 0)); b.AddComponent<BoxCollider>().size = size; return b; }
    static Transform Root(string name) { var g = new GameObject(name).transform; g.SetParent(scenery); return g; }

    /// The town wall follows the back lane. A gap at every gate, a tower wherever the plan has one. Built in short lengths so only the piece in front of somebody fades.
    static void Ring(Layout v)
    {
        bool dune = v.look == "Dune"; if (dune) Mudded(v.st); string wall = dune ? "Plaster" : "UnevenBrick", cap = dune ? "Pale" : "RockTrim", sole = dune ? "UnevenBrick" : "RockTrim"; var pts = v.wall; var gates = v.ways.Select(g => g.at).Concat(v.holes).ToList(); int bits = 0;
        for (int e = 0; e < pts.Length; e++)
        {
            if (e == v.open || v.opens.Contains(e)) continue; var a = pts[e]; var b = pts[(e + 1) % pts.Length]; var d = (b - a).normalized; float len = (b - a).magnitude, turn = Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg; int n = Mathf.Max(1, Mathf.RoundToInt(len / 1.5f)); float step = len / n; Joiner k = null; Transform g = null; int run = 0; void Close() { if (k != null && run > 0) k.Done("Town wall", g); k = null; run = 0; }
            for (int i = 0; i < n; i++)
            {
                var m = a + d * (i + .5f) * step; if (gates.Any(q => (q - m).magnitude < 5.75f)) { Close(); continue; } if (k == null) { k = new Joiner(v.st); g = Root("Town wall " + bits++); }
                float h0 = Y(m.x - d.x * step / 2, m.y - d.y * step / 2), h1 = Y(m.x + d.x * step / 2, m.y + d.y * step / 2), h = Mathf.Max(h0, h1), low = Mathf.Min(h0, h1) - 1.4f, top = h + 3.1f; k.Slab(wall, new Vector3(m.x, low, m.y), new Vector3(step + .02f, top - low, .9f), turn); k.Slab(cap, new Vector3(m.x, top, m.y), new Vector3(step + .03f, .16f, dune ? 1 : 1.14f), turn); if (dune) { if (i % 3 == 1) Horn(k, new Vector3(m.x, top + .12f, m.y), .9f); } else if (i % 2 == 0) k.Slab("UnevenBrick", new Vector3(m.x, top + .16f, m.y), new Vector3(.85f, .52f, .8f), turn); k.Slab(sole, new Vector3(m.x, low, m.y), new Vector3(step + .02f, h - low + .35f, 1.14f), turn);
                if (i % 4 == 2) { var o = new Vector2(-d.y, d.x) * .6f; foreach (int s in new[] { -1, 1 }) if (dune) k.Taper("Plaster", new Vector3(m.x + o.x * s, low, m.y + o.y * s), new Vector2(1.1f, .9f), new Vector2(.7f, .3f), h - low + 2.5f, turn); else k.Slab("UnevenBrick", new Vector3(m.x + o.x * s, low, m.y + o.y * s), new Vector3(.7f, h - low + 2.3f, .6f), turn); } if (v.st.vines && i % 5 == 3 && Mathf.Abs(d.x) > .5f) k.Add("Prop_Vine1", new Vector3(m.x, h + 2.7f, m.y + .5f), 0);
                Solid(g, new Vector3(m.x, (low + top) / 2 + .3f, m.y), new Vector3(step + .1f, top - low + .6f, 1), turn); if (++run >= 6) Close();
            }
            Close();
        }
        for (int i = 0; i < pts.Length; i++)
        {
            var p = pts[i]; if (gates.Any(q => (q - p).magnitude < 5.5f) || v.opens.Contains(i) && v.opens.Contains((i + pts.Length - 1) % pts.Length)) continue; var k = new Joiner(v.st); float y = Y(p.x, p.y), low = y - 2; var n0 = (pts[(i + pts.Length - 1) % pts.Length] - p).normalized - (pts[(i + 1) % pts.Length] - p).normalized; float turn = Mathf.Atan2(-n0.y, n0.x) * Mathf.Rad2Deg;
            if (!v.towers.Contains(i)) { var c = Root("Town wall post"); if (dune) { k.Taper("Plaster", new Vector3(p.x, low, p.y), new Vector2(1.9f, 1.9f), new Vector2(1.3f, 1.3f), y + 3.6f - low, turn); k.Slab("Pale", new Vector3(p.x, y + 3.6f, p.y), new Vector3(1.4f, .12f, 1.4f), turn); Horn(k, new Vector3(p.x, y + 3.7f, p.y), 1.6f); k.Done("Town wall", c); Solid(c, new Vector3(p.x, y + 1.5f, p.y), new Vector3(1.6f, 5, 1.6f), turn); continue; } k.Slab("UnevenBrick", new Vector3(p.x, low, p.y), new Vector3(1.3f, y + 3.5f - low, 1.3f), turn); k.Slab("RockTrim", new Vector3(p.x, y + 3.5f, p.y), new Vector3(1.55f, .2f, 1.55f), turn); k.Slab("RockTrim", new Vector3(p.x, low, p.y), new Vector3(1.5f, y + .4f - low, 1.5f), turn); k.Done("Town wall", c); Solid(c, new Vector3(p.x, y + 1.5f, p.y), new Vector3(1.35f, 5, 1.35f), turn); continue; }
            var g = Root("Wall tower"); bool mouth = v.open >= 0 && (i == 0 || i == pts.Length - 1) || v.opens.Contains(i) || v.opens.Contains((i + pts.Length - 1) % pts.Length); float high = mouth ? 7.6f : 5.4f; const float T = 3; if (dune) { k.Taper("UnevenBrick", new Vector3(p.x, low, p.y), new Vector2(4.2f, 4.2f), new Vector2(3.9f, 3.9f), y + .5f - low, turn); k.Taper("Plaster", new Vector3(p.x, y, p.y), new Vector2(3.9f, 3.9f), new Vector2(2.9f, 2.9f), 5.6f, turn); k.Slab("Pale", new Vector3(p.x, y + 5.6f, p.y), new Vector3(3.1f, .14f, 3.1f), turn); var q1 = Quaternion.Euler(0, turn, 0); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Horn(k, new Vector3(p.x, y + 5.7f, p.y) + q1 * new Vector3(a * 1.2f, 0, b * 1.2f), 1.4f); for (int e = 0; e < 4; e++) { Lattice(k, new Vector3(p.x, y + 3.5f, p.y) + Quaternion.Euler(0, turn + e * 90, 0) * new Vector3(0, 0, 1.6f), turn + e * 90, .4f, .8f); for (int a = -1; a <= 1; a++) k.Slab("WoodTrim", new Vector3(p.x, y + 4.9f, p.y) + Quaternion.Euler(0, turn + e * 90, 0) * new Vector3(a * .85f, 0, 1.6f), new Vector3(.14f, .14f, .5f), turn + e * 90); } k.Done("Tower stone", g); Solid(g, new Vector3(p.x, y + 2.8f, p.y), new Vector3(3.8f, 7.4f, 3.8f), turn); continue; } k.Slab("UnevenBrick", new Vector3(p.x, low - (mouth ? 3 : 0), p.y), new Vector3(T, y + high - low + (mouth ? 3 : 0), T), turn); k.Slab("RockTrim", new Vector3(p.x, low, p.y), new Vector3(T + .4f, y + .5f - low, T + .4f), turn); k.Slab("RockTrim", new Vector3(p.x, y + high - .7f, p.y), new Vector3(T + .4f, .24f, T + .4f), turn); var q0 = Quaternion.Euler(0, turn, 0); for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) if (a != 0 || b != 0) k.Slab("UnevenBrick", new Vector3(p.x, y + high, p.y) + q0 * new Vector3(a * 1.2f, 0, b * 1.2f), Vector3.one * .56f, turn);
            k.Add("Roof_Tower_RoundTiles", new Vector3(p.x, y + high + .15f, p.y), turn, new Vector3(.68f, .8f, .68f)); var f = q0 * Vector3.forward; if (f.z < 0) f = -f; k.Add("Window_Thin_Round1", new Vector3(p.x, y + high - 2.7f, p.y) + f * (T / 2 + .06f), Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg); k.Done("Tower stone", g); Solid(g, new Vector3(p.x, y + high / 2, p.y), new Vector3(T + .1f, high + 2, T + .1f), turn);
            if (mouth) { var l = new Vector3(p.x, y + high + 1, p.y) + f * 1.9f; Flame(root ? root : scenery, l, 1.1f); }
        }
        Physics.SyncTransforms(); Debug.Log($"[RPG] wall of {v.name}: {bits} lengths, {v.towers.Length} towers, {gates.Count} gates");
    }
    /// The stone wall round a churchyard, its steps, and the graves.
    static void Churchyard(Layout v, Raised y)
    {
        var k = new Joiner(v.st); var g = Root("Keep churchyard");
        for (int e = 0; e < y.poly.Length; e++)
        {
            var a = y.poly[e]; var b = y.poly[(e + 1) % y.poly.Length]; var d = (b - a).normalized; var inn = new Vector2(-d.y, d.x); if (Within(y.poly, (a + b) / 2 + inn * .5f) > 0) inn = -inn; float len = (b - a).magnitude, turn = Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg; int n = Mathf.Max(1, Mathf.RoundToInt(len / 1.1f)); float w = len / n;
            for (int i = 0; i < n; i++) { var m = a + d * (i + .5f) * w; if (y.OnSteps(m, .3f)) continue; float hi = Y(m.x + inn.x * .8f, m.y + inn.y * .8f), lo = Y(m.x - inn.x * .8f, m.y - inn.y * .8f) - .8f, top = hi + .55f; k.Slab("UnevenBrick", new Vector3(m.x, lo, m.y), new Vector3(w + .02f, top - lo, .7f), turn); k.Slab("RockTrim", new Vector3(m.x, top, m.y), new Vector3(w + .03f, .14f, .9f), turn); Solid(g, new Vector3(m.x, (lo + top) / 2 + .3f, m.y), new Vector3(w + .1f, top - lo + .6f, .75f), turn); }
            k.Slab("UnevenBrick", new Vector3(a.x, Y(a.x, a.y) - 2.5f, a.y), new Vector3(1, 2.5f + y.high + .3f, 1), turn);
        }
        float at = Mathf.Atan2(-y.along.y, y.along.x) * Mathf.Rad2Deg; var o = y.step - y.way * .9f; float foot = Y(o.x, o.y), head = Y(y.step.x + y.way.x * (Raised.Run + .5f), y.step.y + y.way.y * (Raised.Run + .5f)); const int Steps = 10;
        for (int i = 0; i < Steps; i++) { float t = (i + 1f) / Steps; var c = y.step + y.way * (Raised.Run * (i + .5f) / Steps); float h = Mathf.Lerp(foot, head, t); k.Slab("Brick", new Vector3(c.x, foot - .5f, c.y), new Vector3(Raised.Half * 2, h - foot + .44f, Raised.Run / Steps + .02f), at); k.Slab("RockTrim", new Vector3(c.x, h - .06f, c.y), new Vector3(Raised.Half * 2, .06f, Raised.Run / Steps + .05f), at); }
        foreach (int s in new[] { -1, 1 }) { for (int i = 0; i < 3; i++) { var c = y.step + y.way * (Raised.Run * (i + .5f) / 3) + y.along * (s * (Raised.Half + .3f)); k.Slab("UnevenBrick", new Vector3(c.x, foot - .5f, c.y), new Vector3(.5f, head - foot + 1.05f, Raised.Run / 3 + .02f), at); k.Slab("RockTrim", new Vector3(c.x, head + .55f, c.y), new Vector3(.66f, .12f, Raised.Run / 3 + .04f), at); Solid(g, new Vector3(c.x, (foot + head) / 2 + .5f, c.y), new Vector3(.5f, head - foot + 2, Raised.Run / 3 + .1f), at); } var q = y.step - y.way * .25f + y.along * (s * (Raised.Half + .3f)); k.Slab("UnevenBrick", new Vector3(q.x, foot - .5f, q.y), new Vector3(.8f, head - foot + 1.6f, .8f), at); k.Slab("RockTrim", new Vector3(q.x, head + 1.1f, q.y), new Vector3(1, .18f, 1), at); }
        // graves in loose rows, all facing the steps
        var keep = v.lots.Where(l => l.kind == "church" || l.kind == "tower").ToList(); int made = 0; if (v.look != "Dune") for (float x = y.poly.Min(p => p.x) + 1.4f; x < y.poly.Max(p => p.x) - 1; x += 1.75f) for (float z = y.poly.Min(p => p.y) + 1.6f; z < y.poly.Max(p => p.y) - 1; z += 2.1f)
            { var p = new Vector2(x + Random.Range(-.2f, .2f), z + Random.Range(-.2f, .2f)); if (Within(y.poly, p) > -1.1f || y.OnSteps(p, 1) || Mathf.Abs(Vector2.Dot(p - y.step, y.along)) < 1.3f || keep.Any(l => (new Vector2(l.x, l.z) - p) is Vector2 q && Mathf.Abs(q.x) < l.w * .46f + (Mathf.Abs(l.yaw) > 45 ? 1.6f : .8f) && Mathf.Abs(q.y) < l.d * .46f + .8f) || Random.value < .25f) continue; float h = Y(p.x, p.y), t = Random.Range(-7f, 7f), s = Random.Range(.8f, 1.15f); made++; k.Slab("RockTrim", new Vector3(p.x, h - .2f, p.y), new Vector3(.62f * s, .95f * s, .16f), t); if (made % 3 == 0) k.Slab("RockTrim", new Vector3(p.x, h + .35f * s, p.y), new Vector3(.95f * s, .2f, .15f), t); k.Slab("Brick", new Vector3(p.x, h - .2f, p.y), new Vector3(.85f * s, .3f, .34f), t); Block(new Vector3(p.x, h, p.y), new Vector3(.7f, .9f, .3f), t); }
        k.Done("Keep churchyard stone", g); Debug.Log($"[RPG] churchyard of {v.name}: {made} graves");
        if (v.look == "Peak")
        {   // the splitting wedge: a stone prow on the uphill side that parts an avalanche round the church
            var c = keep.First(l => l.kind == "church"); var w = new Joiner(v.st); var gw = Root("Keep avalanche wedge"); var tip = new Vector2(c.x, c.z - c.d * .46f - 2.6f); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) { var p = Vector2.Lerp(tip, new Vector2(c.x + s * c.w * .56f, c.z - c.d * .46f + .3f), (i + .5f) / 4); var d = (new Vector2(c.x + s * c.w * .56f, c.z - c.d * .46f + .3f) - tip); float turn = Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg, h = Y(p.x, p.y), high = 4.6f - i * .35f; w.Slab("UnevenBrick", new Vector3(p.x, h - 1, p.y), new Vector3(d.magnitude / 4 + .2f, high + 1, .9f), turn); w.Slab("RockTrim", new Vector3(p.x, h + high, p.y), new Vector3(d.magnitude / 4 + .24f, .2f, 1.1f), turn); Solid(gw, new Vector3(p.x, h + high / 2, p.y), new Vector3(d.magnitude / 4 + .2f, high + 1, .95f), turn); }
            w.Done("Keep wedge stone", gw);
        }
    }
    /// Quay walls with mooring posts, and the boats that lie there.
    static void Harbour(Layout v)
    {
        var k = new Joiner(v.st); var g = Root("Keep quay"); var b = v.basin; float sea = b.Max(p => p.x) - .5f; int n = 0;
        for (int e = 0; e < b.Length; e++)
        {
            var p0 = b[e]; var p1 = b[(e + 1) % b.Length]; if (p0.x > sea && p1.x > sea) continue; var d = (p1 - p0).normalized; var outw = new Vector2(-d.y, d.x); if (Within(b, (p0 + p1) / 2 + outw) < 0) outw = -outw; float len = (p1 - p0).magnitude, turn = Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg; int c = Mathf.RoundToInt(len / 1.5f);
            for (int i = 0; i < c; i++) { var m = p0 + d * ((i + .5f) * len / c) + outw * .3f; float h = Y(m.x + outw.x, m.y + outw.y) + .05f; k.Slab("UnevenBrick", new Vector3(m.x, .8f, m.y), new Vector3(len / c + .02f, h - .8f, 1), turn); k.Slab("RockTrim", new Vector3(m.x, h - .1f, m.y), new Vector3(len / c + .03f, .14f, 1.2f), turn); Solid(g, new Vector3(m.x, h / 2 + .4f, m.y), new Vector3(len / c + .05f, h - .8f, 1.1f), turn); if (i % 2 == 0) k.Slab("RockTrim", new Vector3(m.x - outw.x * .55f, .8f, m.y - outw.y * .55f), new Vector3(.3f, h - .9f, .3f), turn); if (++n % 3 == 1) { var q = m + outw * .15f; k.Slab("RockTrim", new Vector3(q.x, h, q.y), new Vector3(.3f, .5f, .3f), turn); k.Slab("RockTrim", new Vector3(q.x, h + .5f, q.y), new Vector3(.42f, .1f, .42f), turn); Solid(g, new Vector3(q.x, h + .4f, q.y), new Vector3(.34f, .8f, .34f), turn); } }
        }
        k.Done("Keep quay stone", g); foreach (var (x, z, yaw) in new[] { (125f, 207.6f, 92f), (135f, 207.4f, 84f), (119f, 215f, 12f), (127f, 219f, 96f), (137f, 217.6f, 70f) }) Prop("Boat1", x, z, yaw, 1, 0, 4);
    }
    static void FruitTree(Dresser k, Vector3 at, Bit? fruit, float s) { bool open = Staged(P2(at.x, at.z), .8f); if (open) k = new Dresser();   // thrown away, but the dice stay as they were
        k.Box(Bit.Wood, Bit.Wood, at, .3f * s, 1.7f * s, .28f * s, Vector3.forward); k.Bush(at + Vector3.up * 2.5f * s, new Vector3(1.35f, 1, 1.2f) * s, Greens, new[] { fruit ?? Bit.LeafA }, .14f, .22f); if (!open) Block(at, new Vector3(.5f, 1.4f, .5f)); }
    /// The long garden behind a house, fenced off from its neighbours.
    static void Garden(Dresser k, Layout v, Croft c, int n)
    {
        bool snow = v.st.snow > 0, sea = v.sea; void Side(Vector2 a, Vector2 b) { int m = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / 1.15f)); for (int i = 0; i < m; i++) Rail(k, Vector2.Lerp(a, b, i / (float)m), Vector2.Lerp(a, b, (i + 1f) / m), snow); } float w = c.w / 2 - .1f, d = c.d / 2 - .1f; Side(c.At(-w, -d), c.At(w, -d)); Side(c.At(w, -d), c.At(w, d)); Side(c.At(w, d), c.At(-w, d)); Side(c.At(-w, d), c.At(-w, -d)); Block(V3(c.x, c.z), new Vector3(c.w, 1, c.d), c.yaw);
        var along = Quaternion.Euler(0, c.yaw, 0) * Vector3.right; var deep = Quaternion.Euler(0, c.yaw, 0) * Vector3.forward; Vector3 G(float a, float b) { var p = c.At(a, b); return V3(p.x, p.y); }
        if (c.kind == "veg") { int rows = Mathf.Max(1, Mathf.FloorToInt((c.d - .9f) / 1.05f)); for (int r = 0; r < rows; r++) { float b = -c.d / 2 + .95f + r * 1.05f; k.Quad(Bit.Soil, G(0, b) + Vector3.up * .06f, along * (w - .35f), deep * .36f, Vector3.up); int m = Mathf.FloorToInt((c.w - 1) / .56f); for (int i = 0; i < m; i++) { var p = G((i - (m - 1) / 2f) * .56f, b) + Vector3.up * .2f; if (snow) k.Puff(Bit.Snow, p, Vector3.forward, .2f); else k.Puff(new[] { Bit.Cabbage, Bit.Pumpkin, Bit.LeafC, sea ? Bit.Lemon : Bit.Cabbage, Bit.LeafA }[(r + n * 3) % 5], p, Vector3.forward, .22f); } } }
        else if (c.kind == "orchard") { int a = Mathf.Max(1, Mathf.FloorToInt(c.w / 2.3f)), b = Mathf.Max(1, Mathf.FloorToInt(c.d / 2.3f)); for (int i = 0; i < a; i++) for (int j = 0; j < b; j++) FruitTree(k, G((i - (a - 1) / 2f) * 2.2f, (j - (b - 1) / 2f) * 2.2f), sea ? Bit.Lemon : n % 2 == 0 ? Bit.Apple : Bit.Orange, .82f); }
        else if (c.kind == "palms")
        {   // three storeys of garden: dates on top, fruit under them, vegetables in what shade is left
            int a = Mathf.Max(1, Mathf.RoundToInt(c.w / 3.4f)), b = Mathf.Max(1, Mathf.RoundToInt(c.d / 3.4f)); for (float z = -d + .7f; z < d - .3f; z += 1.05f) { k.Quad(Bit.Soil, G(0, z) + Vector3.up * .06f, along * (w - .35f), deep * .36f, Vector3.up); for (float x = -w + .6f; x < w - .3f; x += .58f) k.Puff(((int)(z * 3) + n) % 3 == 0 ? Bit.Pumpkin : ((int)(z * 3) + n) % 3 == 1 ? Bit.LeafC : Bit.Cabbage, G(x, z) + Vector3.up * .18f, Vector3.forward, .2f); } for (int i = 0; i < a; i++) for (int j = 0; j < b; j++) Palm(G((i - (a - 1) / 2f) * 3.3f, (j - (b - 1) / 2f) * 3.3f), Random.Range(4.6f, 6.6f), Random.Range(-.8f, .8f));
        }
        else if (c.kind == "nets") { for (float a = -w + .4f; a < w - 1; a += 2.2f) Washing(k, G(a, 0), G(Mathf.Min(a + 2.1f, w - .3f), 0)); }
        else { Hay(k, G(0, 0)); for (int i = 0; i < 5; i++) k.Bush(G(Random.Range(-w + .5f, w - .5f), Random.Range(-d + .5f, d - .5f)) + Vector3.up * .14f, new Vector3(.32f, .2f, .28f), Greens, Beds[(n + i) % Beds.Length], .5f, .1f); }
    }
    static void Hay(Dresser k, Vector3 at) { for (int q = 0; q < 3; q++) { var f = V3(at.x + (q == 2 ? 0 : q * 1.3f - .65f), at.z) + Vector3.up * (q == 2 ? .8f : 0); k.Box(Bit.Straw, Bit.Straw, f, 1.15f, .8f, .85f, Vector3.forward); } Block(at, new Vector3(2.5f, 1.6f, .9f)); }
    /// What stands on the last free bits of ground, so nothing inside the wall is left over.
    static void Filling(Dresser k, Layout v)
    {
        bool snow = v.st.snow > 0; int n = 0; foreach (var (id, x, z, r) in v.fill)
        {
            var at = V3(x, z); n++; if (Clutter.Banned(zone.id, x, z)) continue; switch (id)
            {
                case "fruit": FruitTree(k, at, snow ? (Bit?)null : v.sea ? Bit.Lemon : n % 3 == 0 ? Bit.Orange : Bit.Apple, 1); break;
                case "palm": if (v.lots.Any(l => P2(l.x - x, l.z - z).magnitude < 3.4f)) Palm(at, Random.Range(5.8f, 7.6f), Random.Range(-.3f, .3f)); else Palm(at, Random.Range(4.4f, 7), Random.Range(-1.1f, 1.1f)); break;
                case "jars": for (int i = 0; i < 3; i++) Jar(k, at + new Vector3(i * .5f - .5f, 0, i % 2 * .42f), .28f + .1f * ((n + i) % 3), Vector3.forward); Block(at, new Vector3(1.6f, .9f, .9f)); break;
                case "rugs": { k.Box(Bit.Wood, Bit.Wood, at + Vector3.left * .75f, .09f, 1.5f, .09f, Vector3.forward); k.Box(Bit.Wood, Bit.Wood, at + Vector3.right * .75f, .09f, 1.5f, .09f, Vector3.forward); k.Box(Bit.Wood, Bit.Wood, at + Vector3.up * 1.42f, 1.7f, .08f, .08f, Vector3.forward); k.Quad(n % 2 == 0 ? Bit.RugA : Bit.RugB, at + new Vector3(0, .86f, .07f), Vector3.right * .62f, Vector3.up * .56f, Vector3.forward + Vector3.up * .2f, true); Block(at, new Vector3(1.7f, 1.4f, .5f)); break; }
                case "barrel" when v.look == "Dune": for (int i = 0; i < 2; i++) { var p = at + new Vector3(i * .62f - .3f, 0, i * .2f); k.Box(Bit.Basket, Bit.Soil, p, .56f, .42f, .52f, Vector3.forward); k.Heap((n + i) % 3 == 0 ? Bit.Spice : (n + i) % 3 == 1 ? Bit.Orange : Bit.Lemon, p + Vector3.up * .4f, .5f, .46f, Vector3.forward, .1f); } Block(at, new Vector3(1.3f, .7f, .8f)); break;
                case "bush" when v.look == "Dune": Scrub(k, at, .8f); Scrub(k, at + new Vector3(.35f, 0, .2f), .5f); break;
                case "tree": FruitTree(k, at, null, .85f); break;
                case "pine": Prop(n % 2 == 0 ? "Tree1" : "Tree3", x, z, n * 77, r > 1.2f ? .8f : .5f, .1f); break;
                case "hay": if (r > 1) Hay(k, at); else { k.Box(Bit.Straw, Bit.Straw, at, .9f, .7f, .7f, Vector3.forward); Block(at, new Vector3(.9f, .8f, .7f)); } break;
                case "coop": k.Box(Bit.Wood, Bit.Wood, at, 1.1f, .9f, .8f, Vector3.forward); foreach (int s in new[] { -1, 1 }) k.Quad(Bit.RedCloth, at + new Vector3(s * .35f, 1.12f, 0), Vector3.forward * .55f, new Vector3(-s * .4f, .25f, 0), new Vector3(s, 1, 0), true); Block(at, new Vector3(1.2f, 1.2f, .9f)); break;
                case "logs": for (int i = 0; i < 6; i++) { int row = i < 3 ? 0 : i < 5 ? 1 : 2; float a = (i < 3 ? i - 1 : i < 5 ? i - 3.5f : 0) * .3f; k.Box(Bit.Wood, Bit.Wood, at + new Vector3(a, row * .26f, 0), .28f, .27f, .9f, Vector3.forward); if (snow && row == 2) k.Puff(Bit.Snow, at + new Vector3(a, .84f, .1f), Vector3.up, .22f); } Block(at, new Vector3(.95f, .9f, .9f)); break;
                case "nets": case "barrel": Prop(n % 2 == 0 ? "Barrel1" : "Barrel2", x, z, n * 40); break;
                case "pots": for (int i = 0; i < 3; i++) { var p = at + new Vector3(i * .5f - .5f, 0, i % 2 * .35f); k.Box(Bit.Clay, Bit.Soil, p, .4f, .32f, .4f, Vector3.forward); k.Bush(p + Vector3.up * .5f, new Vector3(.3f, .28f, .28f), Greens, Beds[(n + i) % Beds.Length], .7f, .12f); } Block(at, new Vector3(1.5f, .8f, .8f)); break;
                default: k.Bush(at + Vector3.up * .45f, new Vector3(.75f, .55f, .6f), snow ? new[] { Bit.Pine, Bit.LeafB } : Greens, snow ? Berries[n % 3] : Beds[n % Beds.Length], .4f, .15f); Block(at, new Vector3(.9f, .9f, .8f)); break;
            }
        }
    }
    static Material fountainWater; static void Fountain(Layout v, Vector3 at)
    {
        var j = new Joiner(v.st); for (int i = 0; i < 8; i++) { var q = Quaternion.Euler(0, i * 45, 0); j.Slab("RockTrim", q * Vector3.forward * 1.15f, new Vector3(1, .7f, .28f), i * 45); } j.Slab("RockTrim", Vector3.zero, new Vector3(2.2f, .3f, 2.2f)); j.Slab("UnevenBrick", new Vector3(0, 0, -.2f), new Vector3(.5f, 1.9f, .5f)); j.Slab("RockTrim", new Vector3(0, 1.9f, -.2f), new Vector3(.7f, .16f, .7f)); var g = j.Done("Keep fountain", scenery); g.transform.position = at; Block(at, new Vector3(2.6f, 1.2f, 2.6f));
        if (!fountainWater) fountainWater = WaterMat("FountainWater", C(.35f, .6f, .72f), C(.12f, .3f, .42f), 1, .1f); Water(at + Vector3.up * .52f, 2.05f, 2.05f, fountainWater); Particles("Fountain", root ? root : scenery, at + new Vector3(0, 1.5f, .15f), new Color(.8f, .92f, 1, .7f), 26, .6f, .1f, .5f, new Vector3(.1f, .05f, .1f), -2.2f, 40, .1f);
    }
    /// Washing hung over the narrow lanes, from house to house.
    static int Lines(Layout v)
    {
        var k = new Dresser(); int n = 0; Physics.SyncTransforms(); foreach (var s in v.streets) for (int e = 1; e < s.pts.Length; e++) { var a = s.pts[e - 1]; var b = s.pts[e]; var d = (b - a).normalized; if (s.w > 4 || Mathf.Abs(d.y) < .5f) continue; for (float t = 2; t < (b - a).magnitude - 1; t += 3.4f) { var m = V3(a.x + d.x * t, a.y + d.y * t) + Vector3.up * 4; var way = new Vector3(d.y, 0, -d.x); if (!Physics.Raycast(m, way, out var l, 4) || !Physics.Raycast(m, -way, out var r, 4) || !House(l.collider) || !House(r.collider)) continue; k.Hang("Washing", true, l.collider.transform, r.collider.transform); var u = r.point - l.point; int c = Mathf.RoundToInt(u.magnitude / .6f); k.Quad(Bit.Rope, (l.point + r.point) / 2, u / 2, Vector3.up * .018f, Vector3.forward, true); for (int i = 1; i < c; i++) { float h = Random.Range(.26f, .42f); k.Quad(new[] { Bit.Cloth, Bit.RedCloth, Bit.Cloth, Bit.Flag0 }[(i + n) % 4], l.point + u * i / c + Vector3.down * h, u.normalized * .22f, Vector3.up * h, Vector3.forward, true); } k.Loose(); n++; } } return n;
    }
}
