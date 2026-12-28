using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using RPG;

public static partial class PlayTest
{
    /// All of it takes longer than one run may. RPG_ONLY=0/2 and 1/2 do half of the moves each, and the last part of a run cleans up and counts what is left behind.
    public static void Specials() => Begin("specials");
    /// Every named move of an ordinary creature, one at a time, against somebody who stands still and then against somebody who moves out of the way: it hurts the one, it can be avoided, it takes a fair share of health, and its owner is back on its feet afterwards.
    static IEnumerator SpecialSteps()
    {
        yield return Ready(); yield return Go("Greenhollow", "TownRoad"); foreach (var l in Lair.Every.ToArray()) l.enabled = false; foreach (var e in Object.FindObjectsOfType<EncounterArea>()) e.enabled = false; Game.I.State.hour = 12; var field = Ground(3); var spot = field.OrderByDescending(p => NavMesh.FindClosestEdge(p, out var e, -1) ? e.distance : 0).First();
        var all = GameData.Enemies.Values.Where(e => !e.boss && e.special != null).ToList(); foreach (var e in all) Check(FieldEnemy.Kinds.ContainsKey(e.special), $"{e.id}: \"{e.special}\" has a move of its own");
        var part_ = (System.Environment.GetEnvironmentVariable("RPG_ONLY") ?? "").Split('/'); int nth = 0, half = 0, of = 1; if (part_.Length == 2) { half = int.Parse(part_[0]); of = int.Parse(part_[1]); } var seen = new HashSet<string>(); float hurt = 0; System.Action<string, float> told = (id, part) => hurt += part; Rules.Told += told;
        foreach (var e in all.OrderBy(x => x.style == null ? 0 : 1))
        {
            if (!FieldEnemy.Kinds.TryGetValue(e.special, out var kind) || !seen.Add(e.special) || nth++ % of != half) continue; float still = 0, off = 0, longest = 0; int hits = 0; bool sound = true; FieldEnemy f = null;
            for (int go = 0; go < 4; go++)
            {
                Combat.I.Clear(); foreach (var h in Object.FindObjectsOfType<Hazard>()) Object.Destroy(h.gameObject); int level = Suited(e); Team(level, Mathf.Clamp(1 + level / 6, 1, 3), "rowan"); var p = PlayerController.I; p.Warp(spot); Combat.Bot = false; yield return null; var m = Game.I.State.party[0]; m.hp = m.MaxHp; f = Combat.Spawn(e, spot + new Vector3(0, 0, -2.6f), null); if (!f) { Check(false, e.id + " can be put in the field"); break; } f.hp = f.maxHp = 99999; hurt = 0; float t0 = Time.time; bool moving = go == 3; int was = m.hp; yield return null; f.Show(p.Hero);
                while (f && f.Striking && Time.time - t0 < 9) { if (moving) { var d = Dodge(p.transform.position); p.TestInput = new Vector2(-d.x, -d.z); } if (m.hp < m.MaxHp / 2) m.hp = m.MaxHp; if (go == 0 && !f.Hidden && Time.time - t0 > .7f && longest == 0) { longest = .01f; Snap($"special_{kind}_{e.id}.jpg"); } yield return null; }
                longest = Mathf.Max(longest, Time.time - t0); yield return Wait(.7f); p.TestInput = Vector2.zero; if (moving) off = hurt; else { still += hurt / 3; if (hurt > 0) hits++; } sound &= f && !f.Striking && f.GetComponent<NavMeshAgent>().isOnNavMesh && f.GetComponentsInChildren<SpriteRenderer>().First(r => r.name == "Sprite").enabled && p.Agent.isOnNavMesh;
            }
            bool wait = kind == "hex" || kind == "cloud"; Check(wait || hits >= 2, $"{e.special} ({kind}, {e.id}) hits who stands still: {hits} of 3, {still:0%} of health"); Check(still < .75f, $"{e.special} ({kind}, {e.id}) is not too much: {still:0%}"); Check(off <= Mathf.Max(.02f, still * .67f) || wait, $"{e.special} ({kind}, {e.id}) can be avoided: {off:0%}"); Check(longest < 6, $"{e.special} is over in good time: {longest:0.0} s"); Check(sound, $"{e.special}: everybody is back on the ground");
        }
        Rules.Told -= told; Combat.I.Clear();
        // nothing is left behind by all of that: marks and shots clean up after themselves
        foreach (var h in Object.FindObjectsOfType<Hazard>()) Object.Destroy(h.gameObject); yield return Wait(1.5f); int Paint() => Resources.FindObjectsOfTypeAll<Material>().Count(m => m && m.shader && (m.shader.name.StartsWith("RPG/GroundMark") || m.shader.name == "Sprites/Default")); int had = Paint(), most = 0; var me = PlayerController.I.transform; Team(20, 3, "rowan"); var foe = Combat.Spawn("jack", spot + new Vector3(0, 0, -5), null); yield return null;
        for (int k = 0; k < 6; k++) { for (int i = 0; i < 18; i++) Projectile.Fire(spot, Quaternion.Euler(0, i * 20, 0) * Vector3.forward, 6, 5, .4f, Color.magenta, false, false, null, h => { }); for (int i = 0; i < 10; i++) GroundMark.Circle(spot + Quaternion.Euler(0, i * 36, 0) * Vector3.forward * 3, 1, .3f, foe, () => { }); yield return null; most = Mathf.Max(most, Projectile.Live.Count(b => b.GetComponent<Light>())); yield return Wait(1.3f); }
        Check(most <= 4 && most > 0, $"a ring of shots has only a few real lights ({most})"); Combat.I.Clear(); foreach (var h in Object.FindObjectsOfType<Hazard>()) Object.Destroy(h.gameObject); yield return Wait(1.5f); int now = Paint(); Check(now <= had + 4, $"shots and marks leave no materials behind ({had} before, {now} after)"); Combat.I.Clear();
    }
    /// The level at which people usually meet it.
    static int Suited(EnemyDef e) { var at = new[] { 2, 4, 8, 5, 8, 13, 11, 10 }; for (int t = 0; t < at.Length; t++) if (GameData.Encounters[t].Concat(GameData.Nights[t]).Any(g => g.Contains(e.id))) return at[t]; return e.hp < 200 ? 4 : e.hp < 700 ? 10 : e.atk < 65 ? 13 : 17; }
    /// The nearest way out of whatever is about to land.
    static Vector3 Dodge(Vector3 at)
    {
        var marks = GroundMark.All.Where(g => g.Left < .9f && g.Covers(at, .45f)).ToList(); var bolts = Projectile.Live.Where(b => b.Hostile && Vector3.Dot(Combat.Flat(at - b.transform.position), b.Velocity) > 0 && Vector3.Cross(b.Velocity.normalized, Combat.Flat(at - b.transform.position)).magnitude < 1 && Combat.Flat(at - b.transform.position).magnitude < 6).ToList(); if (marks.Count == 0 && bolts.Count == 0) return Vector3.zero;
        Vector3 best = Vector3.zero; float score = 99; for (int i = 0; i < 16; i++) for (float r = .8f; r < 5; r += .7f) { var d = Quaternion.Euler(0, i * 22.5f, 0) * Vector3.forward; var q = at + d * r; if (GroundMark.All.Any(g => g.Covers(q, .45f)) || bolts.Any(b => Vector3.Cross(b.Velocity.normalized, Combat.Flat(q - b.transform.position)).magnitude < 1)) continue; if (r < score) { score = r; best = d; } } return best;
    }
}
