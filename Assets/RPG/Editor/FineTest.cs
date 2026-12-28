using System.Collections;
using System.Linq;
using UnityEngine;
using RPG;

public static partial class PlayTest
{
    public static void Fine() => Begin("fine");
    /// Every land by day and by night: its bed is heard and the other is not, something drifts in the air, and every effect draws and speaks. RPG_ONLY picks lands, "fx" is the effects alone.
    static IEnumerator FineSteps()
    {
        yield return Ready(); var g = Game.I; string only = System.Environment.GetEnvironmentVariable("RPG_ONLY"); bool Want(string s) => string.IsNullOrEmpty(only) || only.Split(',').Contains(s); Team(12, 3, "rowan", "lyra"); void Bare(string f) { var c = g.GetComponentInChildren<Canvas>(); c.enabled = false; Snap(f); c.enabled = true; }
        if (Want("fx"))
        {
            var p = PlayerController.I; g.State.hour = 12; p.Warp(new Vector3(211, 4.2f, 167)); CameraRig.I.Snap(); yield return Wait(.8f); foreach (float h in new[] { 12f, 22f })
            {
                g.State.hour = h; yield return Wait(.5f); var at = p.transform.position; var c = Camera.main.transform; var side = c.right; var back = Vector3.ProjectOnPlane(c.forward, Vector3.up).normalized; int was = FineFx.Heard, n = 0;
                foreach (var row in new[] { new[] { "flame", "flame", "flame", "fireburst", "darkburst" }, new[] { "icespike", "icespike", "icespike", "pillar", "heal" }, new[] { "smoke", "dust", "hit", "crater", "ward" } })
                { for (int i = 0; i < row.Length; i++) Fx.Play(row[i], at + side * (i - 2) * 2.3f + back * 1.5f + Vector3.up * (row[i] == "fireburst" || row[i] == "darkburst" || row[i] == "smoke" || row[i] == "dust" || row[i] == "hit" ? .8f : 0)); yield return Wait(.22f); Bare($"fx{++n}_{h:00}.jpg"); yield return Wait(1.2f); }
                Check(FineFx.Heard > was + 5, $"effects are heard at {h}: {FineFx.Heard - was}"); var left = Object.FindObjectsOfType<Fx>().Where(f => f.name != "Fx rune").ToArray(); Check(left.Length == 0, "every effect ends: " + string.Join(",", left.Select(f => f.name)));   // the town has a rune of its own
            }
            foreach (var f in new[] { "flame", "icespike", "pillar", "fireburst", "darkburst", "crater", "cage", "bramble", "dawn", "rally", "banner", "ward", "dome", "bulwark", "smoke", "gust", "wave", "bolt" }) { int was = FineFx.Heard; if (f == "bolt") Fx.Between(f, p.transform.position, p.transform.position + Vector3.right * 3); else Fx.Play(f, p.transform.position); Check(FineFx.Heard == was + 1, f + " has a sound"); yield return Wait(.2f); }
        }
        if (only == "water") foreach (var (s, spawn) in new[] { ("game", (string)null), ("Saltcove", "Pier"), ("LongStrand", null) })
            {
                if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != s) yield return Go(s, spawn); var b = Object.FindObjectOfType<Boat>(); if (s == "game" && b) PlayerController.I.Warp(b.dockLand); if (s == "LongStrand") { var here = PlayerController.I.transform.position; PlayerController.I.Warp(UnityEngine.AI.NavMesh.CalculateTriangulation().vertices.Where(q => (q - here).magnitude < 90).OrderBy(q => q.y).First()); } CameraRig.I.Snap();
                foreach (float h in new[] { 12f, 18.4f, 22f }) { g.State.hour = h; yield return Wait(.8f); Bare($"water_{s}_{h:00}_{System.Environment.GetEnvironmentVariable("RPG_TAG")}.jpg"); }
            }
        foreach (var s in WorldBuilder.Outdoors)
        {
            if (!Want(s)) continue; if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != s) yield return Go(s, null); var npc = Object.FindObjectsOfType<Npc>().OrderBy(x => x.id).FirstOrDefault(); if (npc) PlayerController.I.Warp(npc.transform.position + new Vector3(1.5f, 0, 1.5f)); CameraRig.I.Snap();
            foreach (float h in new[] { 12f, 23f })
            {
                g.State.hour = h; yield return Wait(8.5f); var i = Soundscape.I; Debug.Log("[RPG] heard " + (i ? i.State : "nothing") + " under " + Soundscape.Under.ToString("0.00") + ", steps on " + (Footfall.Under(PlayerController.I.transform.position) ?? "usual")); if (h == 12) Debug.Log("[RPG] players: " + string.Join(", ", Object.FindObjectsOfType<AudioSource>().Where(a => a.loop && a.clip).Select(a => $"{a.clip.name} {(a.isPlaying ? "on" : "off")} {a.clip.loadState} {a.time:0.0}"))); var beds = i ? i.GetComponents<AudioSource>().Where(a => a.clip && a.clip.loadState != AudioDataLoadState.Failed && a.volume > .05f && !a.clip.name.Contains("fire") && !a.clip.name.Contains("fountain")).ToArray() : new AudioSource[0];
                Check(beds.Length == 1 || h == 12 && beds.Length == 0 && (s == "game" || s == "Saltcove"), $"{s} at {h}: one bed, " + string.Join(",", beds.Select(b => b.clip.name))); var air = Object.FindObjectOfType<Airborne>(); int bits = air ? air.GetComponent<ParticleSystem>().particleCount : 0; Check(bits > 3 && bits <= 220, $"{s} at {h}: {bits} bits in the air"); Bare($"air_{s}_{h:00}.jpg");
            }
        }
        if (Want("Interiors")) { yield return Go("Interiors", "InnBed"); yield return Wait(2); Check(Soundscape.I, "a soundscape indoors"); Debug.Log("[RPG] heard " + Soundscape.I?.State); Check(!Object.FindObjectOfType<Airborne>(), "no leaves indoors"); }
    }
}
