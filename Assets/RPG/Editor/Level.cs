using System.Collections.Generic; using System.Linq; using RPG; using UnityEngine;

/// Finds buildings that stand on uneven ground: where the land falls away under them, buries them, or slopes too much along their walls. -executeMethod Level.All
public static class Level
{
    static readonly string[] Kinds = { "House", "Outhouse", "Shed", "Mill", "Barn", "Hall", "Lighthouse" };
    public static void All()
    {
        string only = System.Environment.GetEnvironmentVariable("RPG_ONLY"); foreach (var s in new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere" })
        {
            if (!string.IsNullOrEmpty(only) && !only.Split(',').Contains(s)) continue; Scout.Open(s); Physics.SyncTransforms(); var bad = new List<(float how, string what)>(); int n = 0, stepped = 0; float sum = 0;
            foreach (var t in Object.FindObjectsOfType<Transform>().Where(t => Kinds.Any(k => t.name.StartsWith(k)) && !(t.parent && Kinds.Any(k => t.parent.name.StartsWith(k))) && t.gameObject.activeInHierarchy))
            {
                var cs = t.GetComponentsInChildren<Collider>().Where(c => !c.isTrigger && !(c is TerrainCollider)).ToList(); if (cs.Count == 0) continue; float low = cs.Min(c => c.bounds.min.y); cs = cs.Where(c => c.bounds.min.y < low + 1.6f && c.bounds.size.y > 1).ToList(); if (cs.Count == 0) continue; var b = cs[0].bounds; foreach (var c in cs) b.Encapsulate(c.bounds); if (b.size.x * b.size.z < 5) continue; n++;
                // the land itself, all round the walls and a step beyond them
                float top = -99, under = 99; int on = 0, all = 0, tilt = 0; for (int i = 0; i <= 8; i++) for (int j = 0; j <= 8; j++) { if (i > 0 && i < 8 && j > 0 && j < 8) continue; var p = new Vector3(Mathf.Lerp(b.min.x - 1, b.max.x + 1, i / 8f), 200, Mathf.Lerp(b.min.z - 1, b.max.z + 1, j / 8f)); all++; foreach (var h in Physics.RaycastAll(p, Vector3.down, 400, ~(1 << 4), QueryTriggerInteraction.Ignore)) if (h.collider is TerrainCollider) { on++; top = Mathf.Max(top, h.point.y); under = Mathf.Min(under, h.point.y); if (h.normal.y < .989f && h.normal.y > .7f) tilt++; break; } }
                if (on < all || s == "game" && b.center.x < 296 && b.center.z > 60) continue;   // the port stands on its own stone
                if (top - under > .9f && tilt < all * .3f) { stepped++; continue; }   // a town built in steps: flat above, flat below, and a wall between
                float fall = top - under, buried = top - b.min.y; sum += fall; float f0 = 99, f1 = -99; for (int i = 0; i <= 8; i++) foreach (var h in Physics.RaycastAll(new Vector3(Mathf.Lerp(b.min.x, b.max.x, i / 8f), 200, b.max.z + 1), Vector3.down, 400, ~(1 << 4), QueryTriggerInteraction.Ignore)) if (h.collider is TerrainCollider) { f0 = Mathf.Min(f0, h.point.y); f1 = Mathf.Max(f1, h.point.y); break; }   // the side that is seen: its foot has to be level
                if (f1 - f0 > .45f || fall > 1 && tilt > all * .9f) bad.Add((fall, $"{t.name} at {b.center.x:0},{b.center.z:0} size {b.size.x:0}x{b.size.z:0}: the ground falls {fall:0.0} m, {f1 - f0:0.0} m along the front, sloping along {100 * tilt / all}% of its walls, up to {buried:0.0} m above its foot"));
            }
            Debug.Log($"[RPG] level {s}: {(bad.Count == 0 ? "PASS" : "FAIL")} {bad.Count} of {n} buildings on uneven ground, {sum / Mathf.Max(1, n):0.00} m on average, {stepped} beside a retaining wall"); foreach (var (_, w) in bad.OrderByDescending(x => x.how).Take(14)) Debug.Log("[RPG]    level " + s + " " + w);
        }
    }
}
