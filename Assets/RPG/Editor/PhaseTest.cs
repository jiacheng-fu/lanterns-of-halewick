using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RPG;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;

public static partial class PlayTest
{
    public static void Phases() => Begin("phases");
    static readonly (string quest, string scene, string spawn, int lv, int tier, string id)[] greats = { ("e2", "game", "GateSpawn", 6, 2, "rusk"), ("g3", "Greenhollow", "TownRoad", 5, 1, "crow"), ("m3", "Whisperwood", "TownSpawn", 6, 2, "warlord"), ("s6", "Whisperwood", "TownSpawn", 7, 2, "golem"), ("tw3", "Tanglewood", "SouthRoad", 7, 2, "crabtree"), ("c4", "Saltcove", "Pier", 10, 3, "kraken"), ("m4", "Whisperwood", "TownSpawn", 11, 2, "witch"), ("n4", "Fenmere", "WoodRoad", 11, 3, "mirelord"), ("i2", "game", "AtIsleDoor", 12, 3, "drowned"), ("d4", "Suncleft", "PassRoad", 12, 3, "sunwyrm"), ("l3", "LongStrand", "SouthRoad", 12, 3, "lodger"), ("f3", "Frostpeak", "ValleyRoad", 13, 3, "reddrake"), ("m5", "Whisperwood", "TownSpawn", 14, 3, "demon"), ("f4", "Frostpeak", "ValleyRoad", 18, 4, "dragon"), ("r3", "RedStair", "SouthRoad", 14, 3, "porter"), ("h14", "Hollin", "AtHollinDoor", 18, 4, "douter") };
    /// The second half of every great fight, in its own arena: the cry comes once and is short; the new move hurts who stands there, can be avoided, takes a fair share, and everybody is on the ground again afterwards.
    /// RPG_ONLY: quests. RPG_HOUR: the time of day for the pictures.
    static IEnumerator PhaseSteps()
    {
        yield return Ready(); string only = Environment.GetEnvironmentVariable("RPG_ONLY"); float hour = float.TryParse(Environment.GetEnvironmentVariable("RPG_HOUR"), out var hr) ? hr : 12; var g = Game.I; float hurt = 0; Action<string, float> told = (id, part) => hurt += part; string tag = hour > 20 ? "n" : "d";
        foreach (var (quest, scene, spawn, lv, tier, id) in greats)
        {
            if (!string.IsNullOrEmpty(only) && !only.Split(',').Contains(quest)) continue; yield return Go(scene, spawn); var s = g.State; s.quests.Clear(); s.flags.Clear(); if (quest == "h14") foreach (var had in new[] { "h11", "h12", "h13" }) { s.Accept(GameData.Quest(had)); s.Q(had).done = true; } s.Accept(GameData.Quest(quest)); s.hour = hour; Team(lv, tier, "rowan"); foreach (var l in Lair.Every.ToArray()) l.enabled = false; foreach (var e in Object.FindObjectsOfType<EncounterArea>()) e.enabled = false; Combat.I.Clear(); Combat.Bot = false; yield return null;
            var spot = Object.FindObjectsOfType<BossSpot>().First(x => x.quest == quest); var p = PlayerController.I; p.Warp(spot.transform.position + Vector3.forward * 4); yield return null; spot.Begin(); yield return null; foreach (var o in Combat.Foes.ToArray()) if (!o.Boss) Object.Destroy(o.gameObject); var f = Combat.I.Boss; Check(f && FieldEnemy.HasHalf(id), id + " has a second half"); if (!f) continue; f.maxHp = f.hp = 999999; var home = f.transform.position; CameraRig.I.Snap(); yield return Wait(.6f); Rules.Told = told;
            float still = 0, off = 0, longest = 0; int hits = 0; bool sound = true; for (int go = 0; go < 4; go++)
            {
                foreach (var h in Object.FindObjectsOfType<Hazard>()) Object.Destroy(h.gameObject); f.GetComponent<NavMeshAgent>().Warp(home); p.Warp(home + Vector3.forward * 4.2f); p.Hero.M.Restore(); hurt = 0; yield return Wait(.3f); float t0 = Time.time; int which = go == 0 ? 0 : 1; bool moving = go == 3, turn = go == 1; bool glass = go == 2 && id == "porter"; if (glass) { var court = Object.FindObjectOfType<StairGuard>(); court.Turn(court.mirrors[0]); }   // once with a mirror on him, to see the shadow fall away from it
                 f.Act(turn ? 2 : which, p.Hero); int shot = 0; float next = turn ? .45f : .55f; bool gone = false;
                while (f && f.Striking && Time.time - t0 < 14)
                {
                    if (moving) { var d = Vector3.zero; if (id == "sunwyrm") d = Vector3.zero; else if (FieldEnemy.Cue(p.Hero, out var cue)) d = cue; else d = Leave(p.transform.position); p.TestInput = new Vector2(-d.x, -d.z); }   // the camera looks down -z
                    if (id == "sunwyrm" && !moving && go > 0 && f.Hidden) p.TestInput = new Vector2(Mathf.Sign(Mathf.Sin(Time.time * 8)), 0); if (p.Hero.M.hp < p.Hero.M.MaxHp / 2) p.Hero.M.hp = p.Hero.M.MaxHp; float now = Time.time - t0; if ((go < 2 || glass) && shot < 6 && now > next) { Snap($"ph_{tag}_{id}_{(go == 0 ? "a" : glass ? "c" : "b")}{shot++}.jpg"); next = now + (turn && shot == 1 ? .9f : .62f); } gone |= f.Hidden; yield return null;
                }
                float took = Time.time - t0; longest = Mathf.Max(longest, turn ? took - 1.15f : took); yield return Wait(.5f); p.TestInput = Vector2.zero; if (go == 0) Debug.Log($"[RPG] PHASE {id} first move: {hurt:0%} of health standing still, {took:0.0} s"); else if (moving) off = hurt; else { still += hurt / 2; if (hurt > 0) hits++; }
                sound &= f && !f.Striking && !f.Hidden && f.GetComponent<NavMeshAgent>().isOnNavMesh && f.GetComponentsInChildren<SpriteRenderer>().First(r => r.name == "Sprite").enabled && p.Agent.isOnNavMesh;
            }
            Debug.Log($"[RPG] PHASE {id} second move: standing still {still:0%} of health, moving {off:0%}, {longest:0.0} s"); Check(hits >= 1, id + "'s new move can hurt"); Check(off <= Mathf.Max(.05f, still * .67f), $"{id}'s new move can be avoided: {off:0%} against {still:0%}"); Check(still < 2.6f, $"{id}'s new move is not too much: {still:0%}"); Check(longest < 13, $"{id}'s new move is over in good time: {longest:0.0} s"); Check(sound, id + ": everybody is back on the ground");
            yield return Wait(1.2f); int left = Object.FindObjectsOfType<BossProp>().Count(b => b.left > 6); Check(left == 0 && BossProp.All.Count(b => b.held) == 0, $"{id} leaves nothing lying about ({string.Join(" ", BossProp.All.Select(b => b.name))})");
            // the real thing: once, at half health, and guard breaks in the middle of the new move leave nothing hanging
            f.maxHp = 100000; f.hp = 49000; FieldEnemy.TurnedAt = -99; f.Act(1, p.Hero); yield return Wait(1.6f); if (!f.Hidden) { for (int i = 0; i < 14 && !f.Broken; i++) f.Chip(); yield return Wait(.4f); Check(f.Broken && BossProp.All.Count(b => b.held) == 0 && f.GetComponentsInChildren<SpriteRenderer>().First(r => r.name == "Sprite").enabled, id + ": a broken guard ends the new move cleanly"); }
            Rules.Told = null; Combat.I.Clear(); yield return Wait(.3f);
        }
    }
    /// Out of the nearest mark, and never into the next.
    static Vector3 Leave(Vector3 at)
    {
        if (!GroundMark.All.Any(m => m.Left < 1.7f && m.Covers(at, .35f))) return Vector3.zero; Vector3 best = Vector3.zero; float score = 99; for (int i = 0; i < 24; i++) for (float r = .6f; r < 8; r += .6f) { var d = Quaternion.Euler(0, i * 15, 0) * Vector3.forward; var q = at + d * r; if (NavMesh.Raycast(at, q, out _, -1)) break; float soon = 99; foreach (var m in GroundMark.All) if (m.Covers(q, .4f)) soon = Mathf.Min(soon, m.Left); float v = r + (soon < 99 ? 9 - soon : 0); if (v < score) { score = v; best = d; } } return best;
    }
}
