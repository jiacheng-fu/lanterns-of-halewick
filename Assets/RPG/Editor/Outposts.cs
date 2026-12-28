using System.Collections.Generic; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using Random = UnityEngine.Random;

/// Small working places in the country, one to a region: farms, a charcoal burners' camp, a fishing beach and a mine. All low, in the building style of the region,
/// and laid out around the work: house, barn and byre about an open yard; hut doors turned to the burning mounds; boats between the sheds and the sea.
public static partial class WorldBuilder
{
    internal class Site
    {
        public string region, title; public float x, z, r; public Vector2 road;    // middle of the yard, its level radius, where its lane leaves the road
        public (string id, float x, float z, float yaw)[] houses, props; public (Vector2 a, Vector2 b)[] walls = new (Vector2, Vector2)[0];
        public (string id, float x, float z, float wander)[] folk; public (string kind, string sheet, float x, float z)[] beasts = new (string, string, float, float)[0]; public Vector2 fire; public string sign; public string[] pages; public (string item, int n, int gold, float x, float z) prize;
        public Vector2 At => new Vector2(x, z);
        public Vector2 Sign { get { var way = (At - road).normalized; return road + way * 4 + new Vector2(-way.y, way.x) * 2.3f; } }
    }
    static Vector2 P2(float x, float z) => new Vector2(x, z);
    static Site[] sites; static Site[] Sites => sites ??= Sites0.Concat(Plots.SelectMany(p => p.sites)).ToArray(); static Site[] Sites0 => new[]
    {   // buildings: kind, width and depth in metres; the last number is the way the front looks, 0 being towards the camera
        new Site { region = "Whisperwood", title = "Charburn", x = 116, z = 184, r = 13, road = P2(116, 197), fire = P2(0, -1),
            houses = new[] { ("hut", -6.5f, -5f, 25f), ("hut", 0f, -7.5f, 0f), ("hut", 6.5f, -5f, -25f) },
            props = new[] { ("Trunk_Lumber", -10.5f, 0f, 15f), ("Trunk_Lumber", 10f, -.5f, -10f), ("Cart", 9.5f, 8f, 60f), ("Barrel1", 2.8f, -7f, 0f) },
            folk = new[] { ("char1", -3f, 2f, 2f), ("char2", 3f, -3f, 1f), ("char3", 3f, 2f, 5f) }, beasts = new[] { ("dog", "dog_black", -2f, 0f) }, sign = "Charburn", pages = new[] { "Charcoal, sold by the sack. Do NOT open the mounds. They are not graves. Please stop asking." }, prize = ("ether", 1, 0, -10f, -3f) },
        new Site { region = "Greenhollow", title = "Nettlecombe", x = 84, z = 125, r = 17, road = P2(111, 122), fire = P2(-20, -20),
            houses = new[] { ("house 6 10", 0f, -8.5f, 0f), ("barn 6 10", 10.5f, -2.5f, -90f), ("byre 4 8", -9.5f, -2f, 90f) },
            props = new[] { ("Well2", -3.5f, .5f, 0f), ("Trough", -6f, 2.6f, 90f), ("Cart_cargo", 5f, -3.4f, 20f), ("Barrel1", 5.4f, -7f, 0f), ("Trunk_Lumber", -6.6f, -8.4f, 80f), ("Lamp1", -3.4f, -5f, 0f) },
            walls = new[] { (P2(-11.5f, 3), P2(-11.5f, 11)), (P2(-11.5f, 11), P2(-3, 11)), (P2(-3, 11), P2(-3, 7)) },
            folk = new[] { ("nettle1", 3f, 0f, 3f), ("nettle2", -1f, -3f, 3f), ("nettlekid", 2f, 5f, 6f) }, beasts = new[] { ("sheep", "sheep", -7f, 7f), ("sheep", "sheep", -9f, 8f), ("sheep", "sheep", -6f, 9f), ("cow", "cow", -5.4f, -1f), ("chicken", "chicken", 1f, 2f), ("chicken", "chicken", 2f, 3f), ("chicken", "chicken", 4f, 2f) },
            sign = "Nettlecombe", pages = new[] { "Nettlecombe. Population: three, and the sheep, who vote." }, prize = ("potion", 2, 0, 13.5f, 6f) },
        new Site { region = "Saltcove", title = "Gullrest", x = 121, z = 87, r = 14, road = P2(103, 89), fire = P2(-1, 1),
            houses = new[] { ("house 4 6", -7f, -6f, 0f), ("shed 4 4", -1f, -6.5f, 0f), ("shed 4 4", 4f, -6.5f, 0f) },
            props = new[] { ("Boat1", 9.5f, -2f, 90f), ("Boat1", 10f, 2.5f, 84f), ("Fishnet1", -7.5f, 3f, 10f), ("Fishnet2", 6.8f, -5f, 0f), ("Barrel1", 1.4f, -4.6f, 0f), ("Barrel2", 2f, -4.1f, 30f), ("Crate1", -3.6f, -4.6f, 15f), ("Lamp1", -10.5f, -1f, 0f) },
            folk = new[] { ("rest1", -4f, 0f, 2f), ("rest2", 5f, -1f, 2f), ("restkid", 1f, 4f, 6f) }, beasts = new[] { ("cat", "cat_tan", 3f, 0f) }, sign = "Gullrest", pages = new[] { "Gullrest. One hut, two boats, no opinions about Saltcove. (Ask us about Saltcove.)" }, prize = ("ether", 2, 0, 6.5f, -7.5f) },
        new Site { region = "Frostpeak", title = "Coldpick", x = 141, z = 161, r = 15, road = P2(141, 179), fire = P2(-2, 1.5f),
            houses = new[] { ("house 4 6", -8f, -6f, 0f), ("house 6 6", -3.4f, -6f, 0f), ("house 4 6", 1.2f, -6f, 0f) },
            props = new[] { ("Cart_cargo", 8f, 1f, 25f), ("Trunk_Lumber", -11.5f, -1f, 80f), ("Barrel1", 3.8f, -4f, 0f), ("Crate2", 4f, -5.4f, 20f), ("Lamp1", -5.6f, 1f, 0f), ("Lamp1", 6f, -7.6f, 0f) },
            folk = new[] { ("pick1", 5f, -2f, 2f), ("pick2", -3f, -.5f, 2f), ("pick3", 8f, 4f, 3f) }, beasts = new[] { ("dog", "dog_white", -5f, 3f) }, sign = "Coldpick", pages = new[] { "Coldpick Mine. Days since the mountain last moved: 3.", "The 3 is chalk. The rest is carved." }, prize = ("tonic", 1, 0, -12f, -5f) },
        new Site { region = "Suncleft", title = "Thornwell", x = 160, z = 124, r = 14, road = P2(142.5f, 120.5f), fire = P2(-1, 2.5f),
            houses = new[] { ("tent", -6.5f, -5.5f, 18f), ("tent", 1f, -7.5f, 0f), ("tent", 8f, -4f, -28f) },
            props = new[] { ("Trough", -8f, 5.5f, 0f), ("Cargo_group1", 5f, -8.6f, 20f) },
            folk = new[] { ("camp1", -3f, .5f, 1f), ("camp2", 5f, 4f, 3f), ("campkid", 1.5f, 5f, 6f) }, beasts = new[] { ("camel", "camel_red", -5f, 7f), ("camel", "camel_blue", 7.5f, 7f), ("dog", "dog_tan", 3f, 1f) }, sign = "Thornwell", pages = new[] { "Thornwell. If we are not here, we are somewhere else." }, prize = ("tonic", 1, 0, 11f, -1f) },
        new Site { region = "Fenmere", title = "Blackspade", x = 146, z = 80, r = 13, road = P2(143, 62), fire = P2(-20, -20),
            houses = new[] { ("hut", -6.5f, -5f, 25f), ("hut", 0f, -7f, 0f) },
            props = new[] { ("Cart", 8.5f, 4.5f, 60f), ("Trunk_Lumber", -10f, 0f, 15f), ("Barrel1", 3f, -6.6f, 0f) },
            folk = new[] { ("peatboss", -2f, 1f, 2f), ("peat2", 4f, -2.4f, 2f), ("peat3", 2f, 4f, 5f) }, beasts = new[] { ("dog", "dog_black", 5.4f, .6f) }, sign = "Blackspade", pages = new[] { "Blackspade Peat. If you find a coin, it is yours. If you find a person, put the turf back and tell Mattock." }, prize = ("tonic", 1, 0, -9.5f, -3f) },
        new Site { region = "Outskirts", title = "Southfold", x = 326, z = 206, r = 13, road = P2(311, 205), fire = P2(-20, -20),
            houses = new[] { ("house 6 8", -5.5f, -7f, 0f), ("byre 4 8", 4.5f, -7.5f, 0f) },
            props = new[] { ("Lamp1", -.4f, -4.4f, 0f), ("Trough", 5f, -3.4f, 0f), ("Barrel1", -10f, -5f, 0f), ("Cart", -8.5f, 1.6f, 30f) }, walls = new[] { (P2(9.4f, -5.5f), P2(9.4f, 5)), (P2(9.4f, 5), P2(1, 5)), (P2(1, 5), P2(1, 1.2f)) },
            folk = new[] { ("fold1", -2f, 0f, 3f), ("fold2", -5f, -1.5f, 2f) }, beasts = new[] { ("sheep", "sheep", 5f, 1f), ("sheep", "sheep", 7f, 2f), ("sheep", "sheep", 4f, 3f), ("dog", "dog_black", -3f, 3f) }, sign = "Southfold", pages = new[] { "Southfold. Shut the gate. If there is no gate, stand where it should be and wait." }, prize = ("potion", 2, 0, -10.5f, -2f) },
    };
    static IEnumerable<Site> In(string region) => Sites.Where(s => s.region == region);
    static Vector3[] Yards(string region, float more = 2) => In(region).Select(s => new Vector3(s.x, s.z, s.r + more)).ToArray();
    /// A lane from the road, and the trodden strip in front of the doors.
    static Vector2[][] Lanes(string region) => In(region).SelectMany(s => new[] { new[] { s.road, s.At + P2(0, .5f) }, new[] { s.At + P2(-6, -1.6f), s.At + P2(6, -1.6f) } }).ToArray();
    /// Adds the yards and lanes of its sites to a region. Must come before its ground is made.
    static readonly HashSet<Region> withSites = new HashSet<Region>();
    static void Settled(Region r)
    {
        if (!withSites.Add(r)) return; r.clear = r.clear.Concat(Yards(r.id)).ToArray(); r.roads = r.roads.Concat(Lanes(r.id)).ToArray(); var free = r.noTree; var yards = Yards(r.id, -1); r.noTree = p => free(p) || yards.Any(y => Near(p, y.x, y.y, y.z));
    }
    /// Level ground under each yard, at the height of the road beside it.
    static float Pads(string region, float x, float z, float h, System.Func<float, float, float> land)
    {
        foreach (var s in In(region)) { float d = (P2(x, z) - s.At).magnitude; if (d < s.r + 8) h = Mathf.Lerp(land((s.x + s.road.x) / 2, (s.z + s.road.y) / 2), h, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(s.r, s.r + 8, d))); } return h;
    }
    static void Outposts(Region r)
    {
        Physics.SyncTransforms(); bool snow = r.id == "Frostpeak"; var st = r.town?.st ?? Vale; if (st.mats == null) Kitted(st); foreach (var s in In(r.id))
        {
            var k = new Dresser(); var c = V3(s.x, s.z); foreach (var o in Physics.OverlapBox(c + Vector3.up * 4, new Vector3(s.r + 1, 8, s.r + 1)).Where(o => !(o is TerrainCollider)).Select(o => Veil.Root(o.transform)).Distinct().Where(t => (t.name.StartsWith("Tree") || t.name.StartsWith("Rock")) && (P2(t.position.x, t.position.z) - s.At).magnitude < s.r + 1).ToList()) if (r.id == "Outskirts") o.gameObject.SetActive(false); else Object.DestroyImmediate(o.gameObject);
            Vector3 G(float x, float z) => V3(s.x + x, s.z + z); int n = 0;
            foreach (var (id, x, z, yaw) in s.houses)
            {
                var part = id.Split(' '); if (part[0] == "tent") { Tent(k, G(x, z), yaw, ++n); continue; } if (part[0] == "hut") { Hut(k, G(x, z), yaw); continue; } int w = int.Parse(part[1]), d = int.Parse(part[2]); float low = Y(s.x, s.z) + .05f;
                if (part[0] == "house") { bool side = d > w && Mathf.Abs(yaw) < 1 && w > 4; int from = sills.Count; Cottage(st, s.x + x, s.z + z, side ? yaw - 90 : yaw, w, d, 1, side, .92f, low); Boxes(k, from, snow); Smoke(vents[vents.Count - 1]); } else Barn(st, k, part[0], s.x + x, s.z + z, yaw, w, d, low);
            }
            foreach (var (id, x, z, yaw) in s.props) Prop(id, s.x + x, s.z + z, yaw, id == "Trunk_Lumber" ? .8f : 1, id.StartsWith("Wall") ? .7f : 0);
            Prop("Signboard1", s.Sign.x, s.Sign.y, 180); foreach (var (a, b) in s.walls) Dyke(k, s.At + a, s.At + b, snow);
            var fire = G(s.fire.x, s.fire.y); if (s.fire.x > -19) { for (int q = 0; q < 7; q++) k.Box(Bit.Stone, Bit.Stone, fire + Quaternion.Euler(0, q * 51.4f, 0) * Vector3.forward * .5f, .26f, .2f, .22f, Vector3.forward); foreach (int q in new[] { -1, 1 }) k.Quad(Bit.Wood, fire + Vector3.up * .16f, new Vector3(.36f, 0, q * .2f), Vector3.up * .07f, Vector3.forward, true); Flame(root, fire + Vector3.up * .16f, 1); Glowing(fire + Vector3.up * .9f, 9, snow ? 1.2f : 2); Block(fire, new Vector3(1.1f, .5f, 1.1f)); }
            Own(s, k, G); k.Finish("Yard of " + s.title); Physics.SyncTransforms(); Debug.Log($"[RPG] outpost {s.title}: {s.houses.Length} buildings");
        }
    }
    /// What each place lives from.
    static void Own(Site s, Dresser k, System.Func<float, float, Vector3> G)
    {
        void Mound(float x, float z) { var c = G(x, z); Dome(k, c, new Vector3(1.75f, 1.55f, 1.6f)); Smoke(c + Vector3.up * 1.5f); Block(c, new Vector3(3.2f, 1.6f, 2.8f)); }
        void Heap(Bit b, float x, float z, float w) { var c = G(x, z); for (int q = 0; q < 60; q++) { var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y); if (d.z < 0) d.z = -d.z; k.Puff(b, c + Vector3.Scale(d, new Vector3(w, w * .6f, w * .7f)), d, .2f); } Block(c, new Vector3(w * 1.8f, w * .7f, w * 1.3f)); }
        switch (s.title)
        {
            case "Charburn":
                Mound(-5.5f, 5.5f); Mound(4.5f, 6.5f); Heap(Bit.Coal, 9.5f, 4.2f, .9f); for (int q = 0; q < 5; q++) k.Box(Bit.Basket, Bit.Coal, G(7.2f + q % 3 * .7f, 2.2f + q / 3 * .7f), .55f, .6f, .5f, Vector3.forward); Block(G(8, 2.5f), new Vector3(2.2f, .7f, 1.4f)); break;
            case "Thornwell": WellMound(Duney, s.x - 8.5f, s.z + 1.5f, .9f); foreach (var (a, b, r) in new[] { (-3.4f, 3.2f, Bit.RugA), (1.6f, 3.4f, Bit.RugB) }) k.Quad(r, G(a, b) + Vector3.up * .05f, Vector3.right * .95f, Vector3.forward * .7f, Vector3.up); for (int q = 0; q < 5; q++) Jar(k, G(4.2f + q % 3 * .55f, -4.6f + q / 3 * .6f), .32f, Vector3.forward); Block(G(4.8f, -4.3f), new Vector3(1.8f, .8f, 1.3f)); Washing(k, G(9.5f, 3.5f), G(12.5f, 3.5f)); break;
            case "Blackspade":
                foreach (var (a, b, n) in new[] { (-6f, 5.5f, 7), (3.5f, 7f, 6), (8f, -3.5f, 5) }) { for (int y = 0; y < 5; y++) for (int x = 0; x < n - y; x++) k.Box(Bit.Soil, Bit.Soil, G(a + (x - (n - 1 - y) / 2f) * .44f, b + y % 2 * .06f) + Vector3.up * y * .24f, .42f, .22f, .95f, Quaternion.Euler(0, Random.Range(-5f, 5f), 0) * Vector3.forward); Block(G(a, b), new Vector3(n * .45f, 1.3f, 1.1f)); }
                for (int q = 0; q < 9; q++) k.Quad(Bit.Coal, G(-1 + q % 3 * 1.3f, 9.4f + q / 3 * .8f) + Vector3.up * .05f, Vector3.right * .55f, Vector3.forward * .3f, Vector3.up); foreach (float a in new[] { 1.6f, 2f }) { k.Box(Bit.Wood, Bit.Wood, G(a, 9.2f), .06f, 1.25f, .06f, Vector3.forward); k.Box(Bit.Coal, Bit.Coal, G(a, 9.2f) + Vector3.down * .04f, .22f, .32f, .05f, Vector3.forward); } break;
            case "Nettlecombe": Hay(k, G(6.2f, 3.6f)); Hay(k, G(-.6f, 9.6f)); Heap(Bit.Soil, 13, 4, 1.1f); Washing(k, G(-3, 15), G(1.4f, 15)); break;
            case "Southfold": Hay(k, G(10.8f, -7)); Washing(k, G(-8.5f, 5), G(-4.5f, 5)); break;
            case "Gullrest":
                for (int q = 0; q < 2; q++) { var a = G(-8.6f + q * .2f, 5.6f + q * 1.6f); var b = a + Vector3.right * 3.4f; foreach (var p in new[] { a, b }) k.Box(Bit.Wood, Bit.Wood, p, .1f, 1.6f, .1f, Vector3.forward); k.Quad(Bit.Wood, (a + b) / 2 + Vector3.up * 1.55f, (b - a) / 2, Vector3.up * .05f, Vector3.forward, true); for (int w = 1; w < 9; w++) k.Quad(Bit.Clay, Vector3.Lerp(a, b, w / 9f) + Vector3.up * 1.24f, Vector3.right * .09f, Vector3.up * .27f, Vector3.forward, true); Block((a + b) / 2, new Vector3(3.5f, 1.5f, .3f)); }
                {   // the winch that hauls the boats up, and the logs they slide on
                    var c = G(5.4f, .4f); foreach (int q in new[] { -1, 1 }) k.Box(Bit.Wood, Bit.Wood, c + Vector3.forward * q * .6f, .2f, 1.1f, .16f, Vector3.forward); k.Box(Bit.Rope, Bit.Rope, c + Vector3.up * .6f, .34f, .34f, 1.1f, Vector3.forward); foreach (int q in new[] { -1, 1 }) k.Box(Bit.Wood, Bit.Wood, c + new Vector3(0, .3f, q * .75f), .1f, .95f, .08f, Vector3.forward); Block(c, new Vector3(.6f, 1.2f, 1.7f)); for (int q = 0; q < 6; q++) k.Box(Bit.Wood, Bit.Wood, G(12.6f + q * .8f, .3f) + Vector3.down * .06f, .16f, .16f, 3.4f, Vector3.forward);
                }
                break;
            case "Coldpick":
                {   // the way into the mountain, its rails and what comes out of it
                    float x = 8.5f, z = -11.5f; var c = G(x, z); foreach (int q in new[] { -1, 1 }) { Prop("Rock4", s.x + x + q * 3.6f, s.z + z - 1.2f, q * 50, 1.15f, .5f); k.Box(Bit.Wood, Bit.Wood, c + new Vector3(q * 1.3f, 0, 1), .34f, 2.7f, .34f, Vector3.forward); } k.Box(Bit.Wood, Bit.Wood, c + new Vector3(0, 2.6f, 1), 3.5f, .36f, .42f, Vector3.forward); k.Box(Bit.Stone, Bit.Stone, c + new Vector3(0, 2.7f, -.8f), 6.4f, 1.5f, 3.2f, Vector3.forward); foreach (int q in new[] { -1, 1 }) k.Box(Bit.Stone, Bit.Stone, c + new Vector3(q * 2.35f, -.2f, -.8f), 1.7f, 3, 3.2f, Vector3.forward);
                    k.Quad(Bit.Coal, c + new Vector3(0, 1.3f, .1f), Vector3.right * 1.5f, Vector3.up * 1.4f, Vector3.forward); for (int q = 0; q < 90; q++) k.Puff(Bit.Snow, c + new Vector3(Random.Range(-3.2f, 3.2f), 4.2f + Random.Range(0, .25f), Random.Range(-2.3f, .8f)), Vector3.up, .42f); Block(c + Vector3.back * .8f, new Vector3(6.6f, 4, 3.4f)); Glowing(c + new Vector3(-1.9f, 1.9f, 1.6f), 6, 1.2f);
                    for (float t = 1.2f; t < 9.4f; t += .7f) k.Box(Bit.Wood, Bit.Wood, G(x, z + t) + Vector3.down * .02f, 1.4f, .07f, .2f, Vector3.forward); foreach (int q in new[] { -1, 1 }) for (float t = 1.2f; t < 9.4f; t += 1) k.Box(Bit.Coal, Bit.Coal, G(x + q * .45f, z + t + .4f) + Vector3.up * .04f, .08f, .09f, 1.02f, Vector3.forward);
                    var o = G(x, z + 6.4f); k.Box(Bit.Wood, Bit.Coal, o + Vector3.up * .3f, 1.15f, .75f, 1.5f, Vector3.forward); k.Heap(Bit.Ice, o + Vector3.up * 1.05f, .9f, 1.2f, Vector3.forward, .17f); Block(o, new Vector3(1.3f, 1.2f, 1.6f)); Heap(Bit.Stone, 12, .5f, 1.4f); Heap(Bit.Coal, 11.4f, 4, .8f);
                }
                break;
        }
    }
    /// A smouldering charcoal stack: billets under a skin of earth, burnt through in places, with sods laid round its foot.
    static void Dome(Dresser k, Vector3 c, Vector3 size)
    {
        const int Rows = 7, Round = 22; Vector3 P(float row, float q) { float a = q * Mathf.PI * 2 / Round, t = Mathf.Min(row, Rows) / Rows * Mathf.PI / 2, lump = 1 + .07f * (H(Mathf.RoundToInt(q) % Round, Mathf.RoundToInt(row), 77) - .5f); return c + Vector3.Scale(new Vector3(Mathf.Sin(a) * Mathf.Cos(t), Mathf.Sin(t), Mathf.Cos(a) * Mathf.Cos(t)), size) * lump + Vector3.down * .06f; }
        for (int row = 0; row < Rows; row++) for (int q = 0; q < Round; q++) { var m = (P(row, q) + P(row, q + 1) + P(row + 1, q) + P(row + 1, q + 1)) / 4; var across = (P(row, q + 1) - P(row, q) + P(row + 1, q + 1) - P(row + 1, q)) / 4; var up = (P(row + 1, q) + P(row + 1, q + 1) - P(row, q) - P(row, q + 1)) / 4; float wide = (P(row, q + 1) - P(row, q)).magnitude / 2; var n = Vector3.Scale(m - c, new Vector3(1 / size.x, 1 / size.y, 1 / size.z)); k.Quad(Bit.Scorch, m, across.normalized * wide * 1.06f, up * 1.12f, n + Vector3.up * .15f, true); }
        for (int q = 0; q < 26; q++) { float a = q * 360f / 26 + Random.Range(-5f, 5f); var d = Quaternion.Euler(0, a, 0) * Vector3.forward; var at = c + Vector3.Scale(d, size) * Random.Range(.97f, 1.04f) + Vector3.up * Random.Range(.08f, .3f); k.Quad(Bit.Turf, at, Vector3.Cross(Vector3.up, d) * Random.Range(.26f, .36f), (Vector3.up - d * .45f).normalized * Random.Range(.2f, .3f), d + Vector3.up * .5f, true); }
        for (int q = 0; q < 9; q++) { var d = Quaternion.Euler(0, q * 40 + Random.Range(-9f, 9f), 0) * Vector3.forward; k.Box(Bit.Bark, Bit.Wood, c + Vector3.Scale(d, size) * 1.08f + Vector3.down * .04f, .13f, .13f, Random.Range(.4f, .7f), Quaternion.Euler(0, Random.Range(60, 120), 0) * d); }
    }
    /// A burner's hut: poles leaned together and covered in turf, just big enough to sleep in.
    static void Hut(Dresser k, Vector3 at, float yaw)
    {
        const float R = 1.75f, H = 2.9f; var turn = Quaternion.Euler(0, yaw, 0); for (int row = 0; row < 11; row++) { float t = row / 11f, rad = R * (1 - t * .93f); int n = Mathf.Max(5, Mathf.RoundToInt(rad * 15)); for (int q = 0; q < n; q++) { float a = (q + row % 2 * .5f) * 360f / n; if (row < 6 && Mathf.Abs(Mathf.DeltaAngle(a, 0)) < 24 + row) continue; var d = turn * Quaternion.Euler(0, a, 0) * Vector3.forward; var up = (Vector3.up * H - d * R).normalized; float v = Random.value; k.Quad(Bit.Turf, at + d * (rad + v * .03f) + Vector3.up * (t * H + .12f), Vector3.Cross(Vector3.up, d) * (v < .5f ? .33f : -.33f), up * .34f, d + Vector3.up * .5f, true); } }
        for (int q = 0; q < 7; q++) { var d = turn * Quaternion.Euler(0, q * 51 + 25, 0) * Vector3.forward; var foot = at + d * (R + .1f); var tip = at + Vector3.up * (H + .45f) - d * .22f; k.Quad(Bit.Wood, (foot + tip) / 2, Vector3.Cross(Vector3.up, d) * .06f, (tip - foot) / 2, d + Vector3.up * .5f, true); }
        var f = turn * Vector3.forward; var r = turn * Vector3.right; k.Quad(Bit.Coal, at + f * (R * .72f) + Vector3.up * .75f, r * .6f, Vector3.up * .8f, f, true); foreach (int q in new[] { -1, 1 }) k.Box(Bit.Wood, Bit.Wood, at + f * (R + .02f) + r * q * .62f, .13f, 1.5f, .13f, f); k.Box(Bit.Wood, Bit.Wood, at + f * (R + .02f) + Vector3.up * 1.45f, 1.5f, .14f, .16f, f); Block(at, new Vector3(3.3f, 2.4f, 3.3f), yaw);
    }
    /// A herder's tent: goat hair on nine poles, long and low, open towards the fire. Two bands of colour tell whose it is.
    static void Tent(Dresser k, Vector3 at, float yaw, int n)
    {
        var turn = Quaternion.Euler(0, yaw, 0); const float W = 5.6f, D = 3.6f; Vector3 L(float x, float y, float z) => at + turn * new Vector3(x, 0, z) + Vector3.up * y; var f = turn * Vector3.forward; var r = turn * Vector3.right; var cut = new[] { (-D / 2, .35f), (-D / 4, 1.55f), (0f, 2.25f), (D / 4, 2f), (D / 2, 1.7f) }; float Sag(float x) => .16f * Mathf.Abs(Mathf.Sin((x / W + .5f) * Mathf.PI * 2)) + .5f * Mathf.Pow(Mathf.Abs(x) / (W / 2), 3);
        const int N = 12; for (int i = 0; i < N; i++) { float x = -W / 2 + (i + .5f) * W / N; var c = i == 2 || i == 9 ? Bit.RedCloth : i == 3 || i == 8 ? n % 2 == 0 ? Bit.RugA : Bit.RugB : Bit.Coal; for (int q = 0; q < 4; q++) { var a = L(x, cut[q].Item2 - Sag(x), cut[q].Item1); var b = L(x, cut[q + 1].Item2 - Sag(x), cut[q + 1].Item1); k.Quad(c, (a + b) / 2, r * W / N * .52f, (b - a) / 2 * 1.03f, Vector3.up + f * (q - 1.5f) * .3f, true); } k.Quad(i % 4 == 1 ? Bit.RedCloth : Bit.Cloth, L(x, 1.7f - Sag(x) - .12f, D / 2 + .02f), r * W / N * .5f, Vector3.up * .12f, f, true); }
        for (int i = 0; i < 6; i++) k.Quad(i % 3 == 1 ? Bit.RugB : i % 3 == 2 ? Bit.RugA : Bit.Mat, L(-W / 2 + .55f + i * (W - 1.1f) / 5, .72f, -D / 2 + .5f), r * .48f, Vector3.up * .7f, f, true); foreach (int s in new[] { -1, 1 }) k.Quad(Bit.Coal, L(s * (W / 2 - .1f), .5f, -.3f), f * D * .36f, Vector3.up * .5f, r * s, true);
        foreach (float x in new[] { -W / 2 + .1f, 0, W / 2 - .1f }) foreach (int q in new[] { 2, 4 }) k.Box(Bit.Wood, Bit.Wood, L(x, 0, cut[q].Item1), .09f, cut[q].Item2 - Sag(x) + .1f, .09f, f); foreach (float x in new[] { -W / 2 + .1f, 0, W / 2 - .1f }) { var a = L(x, 1.7f - Sag(x), D / 2); var b = L(x * 1.12f, .02f, D / 2 + 1.1f); k.Quad(Bit.Rope, (a + b) / 2, r * .025f, (b - a) / 2, f + Vector3.up, true); }
        k.Quad(Bit.RugA, L(-1.2f, .05f, .2f), r * 1.1f, f * .8f, Vector3.up); k.Quad(Bit.RugB, L(1.3f, .05f, .2f), r * 1.1f, f * .8f, Vector3.up); k.Box(Bit.RedCloth, Bit.RedCloth, L(-1.6f, .06f, -.6f), 1.2f, .25f, .35f, f); Block(at, new Vector3(W, 2, D), yaw);
    }
    /// Farm and work buildings of one storey. The long side is the front: great doors on a barn, open bays on a byre, planks and one door on a net shed.
    static void Barn(Style st, Dresser d0, string kind, float x, float z, float front, int w, int d, float ground)
    {
        var k = new Joiner(st); string wall = kind == "shed" ? "WoodTrim" : "Brick"; const float T = .24f; float e = w / 2f - T / 2; void Leaf(float at, float wide) { k.Slab("WoodTrim", new Vector3(w / 2f + .03f, .1f, at), new Vector3(.12f, 2.5f, wide)); foreach (float h in new[] { .45f, 2.05f }) k.Slab("RockTrim", new Vector3(w / 2f + .1f, h, at), new Vector3(.06f, .14f, wide * .94f)); }
        void Side(Vector3 at, float len, bool along) { k.Slab(wall, at, along ? new Vector3(T, 3, len) : new Vector3(len, 3, T)); for (float q = -len / 2; q <= len / 2 + .1f; q += len > 5 ? len / 4 : len / 2) k.Slab("WoodTrim", at + (along ? Vector3.forward : Vector3.right) * q, new Vector3(.3f, 3, .3f)); }
        Side(new Vector3(-e, 0, 0), d, true); Side(new Vector3(0, 0, d / 2f - T / 2), w, false); Side(new Vector3(0, 0, -d / 2f + T / 2), w, false); k.Slab("WoodTrim", new Vector3(w / 2f - .1f, 2.7f, 0), new Vector3(.36f, .34f, d + .1f));
        if (kind == "byre") { for (int q = 0; q <= d / 2; q++) k.Slab("WoodTrim", new Vector3(w / 2f - .15f, 0, q * 2 - d / 2f), new Vector3(.26f, 2.8f, .26f)); for (int q = 0; q < d / 2; q += 2) foreach (float h in new[] { .5f, .95f }) k.Slab("WoodTrim", new Vector3(w / 2f - .1f, h, q * 2 - d / 2f + 1), new Vector3(.09f, .12f, 2)); }
        else if (kind == "barn") { float side = (d - 3.6f) / 2; foreach (int q in new[] { -1, 1 }) { Side(new Vector3(e, 0, q * (d - side) / 2), side, true); Leaf(q * .9f, 1.74f); } }
        else { Side(new Vector3(e, 0, d / 4f + .15f), d / 2f - .3f, true); Side(new Vector3(e, 0, -d / 2f + .35f), .7f, true); Leaf(-d / 4f + .1f, 1.3f); }
        k.Slab("Brick", Vector3.down * 1.5f, new Vector3(w + .2f, 1.56f, d + .2f)); k.Add($"Roof_RoundTiles_{w}x{d}", Vector3.up * 3); k.Add($"Roof_Front_Brick{w}", new Vector3(0, 3, d / 2f)); k.Add($"Roof_Front_Brick{w}", new Vector3(0, 3, -d / 2f), 180);
        var g = k.Done($"House {kind} {x:0} {z:0}", scenery); g.transform.SetPositionAndRotation(new Vector3(x, ground, z), Quaternion.Euler(0, front - 90, 0)); g.transform.localScale = Vector3.one * .92f; var c = g.AddComponent<BoxCollider>(); c.center = Vector3.up; c.size = new Vector3(w + .3f, 4, d + .3f); var r = g.AddComponent<BoxCollider>(); r.center = Vector3.up * 4.4f; r.size = new Vector3(w * .7f, 2.8f, d); houses.Add(g);
        if (kind == "byre") for (int q = 0; q < d / 2; q++) { var at = g.transform.TransformPoint(new Vector3(-.3f, .08f, q * 2 - d / 2f + 1)); d0.Quad(Bit.Straw, at, g.transform.right * w * .38f, g.transform.forward * .9f, Vector3.up); d0.Box(Bit.Straw, Bit.Straw, at - g.transform.right * w * .2f, .9f, q % 2 == 0 ? .85f : .5f, .8f, g.transform.right); }
    }
    /// A low wall of field stones.
    static void Dyke(Dresser k, Vector2 a, Vector2 b, bool snow)
    {
        var d = b - a; float len = d.magnitude; int n = Mathf.CeilToInt(len / .42f); var face = new Vector3(-d.y, 0, d.x).normalized; if (face.z < 0) face = -face; for (int i = 0; i <= n; i++) { var p = Vector2.Lerp(a, b, i / (float)n); var at = V3(p.x, p.y); k.Box(Bit.Stone, Bit.Stone, at + Vector3.down * .08f, .46f, Random.Range(.62f, .84f), .5f, Quaternion.Euler(0, Random.Range(-8f, 8f), 0) * face); if (snow) k.Puff(Bit.Snow, at + Vector3.up * .72f, Vector3.up, .24f); } var m = (a + b) / 2; Block(V3(m.x, m.y), new Vector3(Mathf.Abs(d.x) + .5f, 1, Mathf.Abs(d.y) + .5f));
    }
    /// People, animals, signs and boxes. Runs once the walkable area is known.
    static void OutpostFolk(string region)
    {
        int i = 0; foreach (var s in In(region))
        {
            var g = new GameObject("Place " + s.title); g.transform.SetParent(root); g.transform.position = V3(s.x, s.z); var p = g.AddComponent<Place>(); p.title = s.title; p.track = region == "Outskirts" ? "farm" : zone.track; p.size = new Vector3(s.r * 2, 40, s.r * 2 - 2);
            foreach (var (id, x, z, w) in s.folk) Person(id, V3(s.x + x, s.z + z), w); foreach (var (kind, sheet, x, z) in s.beasts) Beast(kind, sheet, V3(s.x + x, s.z + z), kind == "sheep" ? 2 : 5);
            var by = s.Sign; Note(V3(by.x, by.y + .9f) + Vector3.up * .5f, "Read the sign", s.sign, s.pages); Loot("post_" + region + ++i, s.prize.item, s.prize.n, s.prize.gold, V3(s.x + s.prize.x, s.z + s.prize.z));
        }
    }
}
