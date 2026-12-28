using System.Collections.Generic; using System.Linq; using RPG; using UnityEngine; using Random = UnityEngine.Random;

/// The stony half of the Long Strand. The sea sorts its stones: big ones thrown up in banks, small ones where the water drains, dark ones where it was an hour ago, and along every line it has reached a row of what it did not want.
public static partial class WorldBuilder
{
    /// Rounded stones lying against each other, in these tones. few is how much of the sand between them can be seen: 0 none, 1 all.
    static Texture2D Stones(string name, int cell, float few, float round, float line, Color under, int s, params Color[] tones) => Tex(name, 256, (x, y) =>
    {
        float best = 99, next = 99; int A = 0, B = 0, n = 256 / cell; float bx = 0, by = 0; for (int j = -1; j < 2; j++) for (int i = -1; i < 2; i++) { int a = (x / cell + i + n) % n, b = (y / cell + j + n) % n; float dx = x - (x / cell + i + .1f + .8f * H(a, b, s)) * cell, dy = (y - (y / cell + j + .1f + .8f * H(a, b, s + 1)) * cell) * 1.2f, d = Mathf.Sqrt(dx * dx + dy * dy) * (.62f + .76f * H(a, b, s + 2)); if (d < best) { next = best; best = d; A = a; B = b; bx = dx; by = dy; } else if (d < next) next = d; }
        var ground = Mul(under, .84f + .22f * TN(x, y, 23, 256, s + 3) + .08f * (H(x, y, s + 4) - .5f)); float gap = next - best; if (H(A, B, s + 5) < few || best > cell * round) return ground; if (gap < cell * .1f) return Mul(ground, line); var c = tones[(int)(H(A, B, s + 6) * (tones.Length - .01f))];
        return Mul(c, (gap < cell * .24f ? .88f : 1) * (1 + .17f * Mathf.Clamp((by - bx * .4f) / cell * 1.6f, -1, 1)) * (.88f + .22f * H(A, B, s + 7)) * (.94f + .12f * TN(x, y, 11, 256, s + 8)));
    });
    /// Every stone here has been rolled about with the others so long that they have grown alike.
    static Color Rolled(Color c, float k = .35f) => Color.Lerp(c, C(.5f, .47f, .42f), k);
    static readonly Color Slaty = C(.36f, .39f, .43f), Buff = C(.55f, .49f, .4f), Pallid = C(.62f, .61f, .57f), Ruddy = C(.45f, .34f, .29f);
    static Texture2D CobbleT => Stones("cobbles", 16, .12f, .55f, .8f, C(.42f, .385f, .32f), 301, Rolled(Slaty), Rolled(Slaty), Rolled(Buff), Rolled(Pallid), Rolled(Slaty, .1f), Rolled(Ruddy)); static Texture2D FineT => Stones("fineshingle", 8, .14f, .54f, .84f, C(.49f, .44f, .355f), 311, Rolled(Slaty), Rolled(Buff), Rolled(Buff), Rolled(Pallid), Rolled(Mul(Slaty, 1.15f))); static Texture2D WornStoneT => Stones("wornshingle", 8, .62f, .5f, .92f, C(.55f, .485f, .38f), 321, Rolled(Buff), Rolled(Pallid), Rolled(Mul(Slaty, 1.2f)));
    static Texture2D WetStoneT => Stones("wetcobbles", 16, .1f, .56f, .7f, C(.2f, .185f, .165f), 331, Mul(Rolled(Slaty), .5f), Mul(Rolled(Slaty), .62f), Mul(Rolled(Buff), .52f), Mul(Rolled(Ruddy), .6f)); static Texture2D FewT => Stones("stonysand", 8, .8f, .5f, .92f, C(.64f, .53f, .36f), 341, Rolled(Slaty), Rolled(Buff), Rolled(Pallid));
    /// 1 where the beach is stones, less where the sand begins.
    static float Stony1(Vector2 p) => Mathf.InverseLerp(146, 114, p.y + Noise(p.x, p.y, 10) * 20 + Noise(p.x, p.y, 3) * 5) * Mathf.InverseLerp(StrandGreen(p.y) - 6, StrandGreen(p.y) + 5, p.x + Noise(p.x, p.y, 8) * 9);
    static void StrandGround(Region r) => Overlay(r, null,
        ("Few", FewT, 5, p => Mathf.InverseLerp(.02f, .2f, Stony1(p)) * Mathf.InverseLerp(.9f, .55f, Stony1(p))), ("Shingle2", FineT, 5, p => Mathf.InverseLerp(.38f, .66f, Stony1(p))),
        // the banks the storms have thrown up run along the shore, one behind the other
        ("Cobbles", CobbleT, 4.3f, p => { float off = StrandShore(p.x, p.y) - p.x + Noise(p.x, p.y, 7) * 5; return Mathf.InverseLerp(.5f, .8f, Stony1(p)) * Mathf.InverseLerp(.05f, .45f, Mathf.Sin(off * .85f) + Noise(p.x + 9, p.y, 5) * 1.5f); }),
        ("Worn", WornStoneT, 5, p => Mathf.InverseLerp(.3f, .7f, Stony1(p)) * Mathf.InverseLerp(2.5f, 1.4f, StrandWay(p) + Noise(p.x, p.y, 2.6f) * 1.4f) * .9f),
        ("Wet", WetStoneT, 4.3f, p => Mathf.InverseLerp(.35f, .6f, Stony1(p)) * Mathf.InverseLerp(5.35f, 4.95f, Y(p.x, p.y) + Noise(p.x, p.y, 5) * .5f)));
    /// Nothing big may stand between the camera and the cove where the cabin sits.
    static void StrandClear() { foreach (var t in Object.FindObjectsOfType<Transform>().Where(t => t.name.StartsWith("Rock") && Mathf.Abs(t.position.x - 137) < 11 && t.position.z > 74 && t.position.z < 93 && !(t.parent && t.parent.name.StartsWith("Rock"))).ToArray()) if (t) Object.DestroyImmediate(t.gameObject); }
    static void StrandStones(Region r, Weed w, Dresser k)
    {
        // wrack: the last tide, the spring tide, and the storm that brought the planks
        int laid = 0; foreach (var (y, every, big) in new[] { (5.02f, .85f, .95f), (5.45f, 1.5f, .8f), (5.8f, 2.6f, .7f) }) for (float z = 57; z < 150; z += every * Random.Range(.7f, 1.3f))
                {
                    float x = StrandLine(z, y + Noise(z, y * 9, 6) * .24f, 112), way = StrandWay(P2(x, z)); if (x > 190 || way < 1.5f || H((int)(z * 3), (int)(y * 10), 351) < .16f) continue; laid++; var at = V3(x + Random.Range(-.3f, .3f), z); w.Tangle(at, big * Random.Range(.7f, 1.2f)); float pick = Random.value; if (pick < .16f) w.Lay(Gr.Mussel, at + new Vector3(.5f, 0, .2f), .6f, .5f, z * 60, Bright, .06f);
                    else if (pick < .3f) { var q = Quaternion.Euler(0, Random.Range(-50f, 50f), 0) * Vector3.right * Random.Range(.4f, .9f); w.Limb(Gr.Drift, new[] { at - q + Vector3.up * .04f, at + Vector3.up * .1f, at + q + Vector3.up * .05f }, .07f, .03f, Bright * Random.Range(.8f, 1), 4); } else if (pick < .34f) w.Ball(pick < .32f ? Gr.Float : Gr.Buoy, at + Vector3.back * .3f, .34f, Bright); else if (pick < .4f) Shell(k, at + Vector3.forward * .3f);
                }
        // the two groynes: somebody before the war with the sea was lost
        foreach (var (z, from) in new[] { (125.6f, 5.75f), (98.4f, 5.6f) }) { float x0 = StrandLine(z, from, 116), x1 = Mathf.Min(x0 + 14, StrandLine(z, 3.3f, 116)); int n = Mathf.RoundToInt((x1 - x0) / .95f); for (int i = 0; i <= n; i++) { float x = x0 + i * .95f; var p = V3(x, z + Mathf.Sin(i * 1.7f) * .05f); float h = Mathf.Lerp(.72f, 1.5f, i / (float)n) - H(i, (int)z, 352) * .4f; w.Beam(Gr.Drift, p + Vector3.down * .5f, p + new Vector3(H(i, 1, 353) * .1f - .05f, h, 0), .2f, .22f, C(.72f, .74f, .7f) * (.8f + .3f * H(i, 2, 353))); if (i == n) break; if (i == n / 2 || i == n / 2 + 1) continue; /* the sea has been through here, and so can you */ var q = V3(x + .95f, z); for (int b = 0; b < 2; b++) if (H(i, b + 3, 353) > .16f) w.Beam(Gr.Drift, p + new Vector3(0, .1f + b * .27f, .13f), q + new Vector3(0, .1f + b * .27f + H(i, b, 354) * .06f, .13f), .07f, .23f, C(.6f, .64f, .58f)); if (i % 2 == 0) w.Lay(Gr.Kelp, p + new Vector3(.4f, 0, .45f), .9f, .6f, i * 50, Bright, .06f); if (p.y > 3.8f) Block(p + new Vector3(.47f, -.1f, 0), new Vector3(1, .95f, .36f)); } }
        // stones big enough to walk round, on the crest of the banks. The feet of whoever comes by go between the small ones
        int big_ = 0, tries = 0; while (big_ < 150 && tries++ < 6000) { var p = P2(Random.Range(112f, 156), Random.Range(56f, 142)); if (Stony1(p) < .6f || r.Open(p) > 9 || StrandWay(p) < 2.2f || Y(p.x, p.y) < 4.5f || !StrandKeep.All(q => (P2(q.x, q.y) - p).magnitude > q.z * .55f) || Mathf.Sin((StrandShore(p.x, p.y) - p.x + Noise(p.x, p.y, 7) * 5) * .85f) < .2f) continue; big_++; for (int q = 0; q < 3; q++) { var at = p + Random.insideUnitCircle * .7f; var g = Prop(q == 0 ? "Rock7" : "Rock6", at.x, at.y, Random.Range(0, 360), Random.Range(.16f, .42f) * (q == 0 ? 1.3f : 1), .06f); foreach (var c in g.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c); } }
        Debug.Log($"[RPG] Long Strand: {laid} heaps of wrack, {big_} of stones");
    }
}
