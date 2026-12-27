using System.Linq; using RPG; using UnityEditor; using UnityEngine;
/// Lists how large everything in the world is, in metres and in people, so nothing ends up the wrong size.
public static class Sizes
{
    static readonly string[] Scenes = { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere", "Interiors" };
    static string Kind(string n) => System.Text.RegularExpressions.Regex.Replace(n, @"( ?\(\d+\)| -?\d+ -?\d+)$", "");
    /// How much of a picture is really drawn on, bottom to top.
    static float Drawn(Sprite s) { var v = s.vertices; return v.Max(p => p.y) - v.Min(p => p.y); }
    /// The pack's goods are drawn for bigger people. These are the most they may keep of their own size: a barrel comes up to the chest, not over the head.
    static readonly (string name, float keep)[] Most = { ("Barrel1", .64f), ("Barrel2", .8f), ("Crate2", .74f), ("Cargo_group", .78f), ("Brazier", .66f), ("Bucket", .42f), ("Props1_Rope", .7f) };
    /// Brings every such thing down to size, then lets whatever stood on top of another settle onto it. Safe to run again.
    public static void Fit()
    {
        var done = new System.Collections.Generic.List<GameObject>(); foreach (var t in Object.FindObjectsOfType<Transform>())
        {
            var o = t.gameObject; if (!PrefabUtility.IsOutermostPrefabInstanceRoot(o) || o.GetComponentInParent<Pickup>()) continue; float keep = Most.Where(m => t.name.StartsWith(m.name)).Select(m => m.keep).FirstOrDefault(); if (keep == 0) continue;
            var own = PrefabUtility.GetCorrespondingObjectFromSource(o).transform.localScale.y; float k = t.lossyScale.y / own; if (k <= keep * 1.01f) continue; float Foot() => o.GetComponentsInChildren<Renderer>().Min(r => r.bounds.min.y); float was = Foot(); t.localScale *= keep / k; t.position += Vector3.up * (was - Foot()); done.Add(o);
        }
        Physics.SyncTransforms(); int fell = 0; foreach (var o in done.OrderBy(o => o.transform.position.y))
        {
            var rs = o.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); var hits = Physics.RaycastAll(new Vector3(b.center.x, b.min.y + .12f, b.center.z), Vector3.down, 1.3f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore).Where(h => !h.transform.IsChildOf(o.transform)).OrderBy(h => h.distance).ToArray();
            if (hits.Length > 0 && hits[0].distance > .2f) { o.transform.position += Vector3.down * (hits[0].distance - .12f); fell++; Physics.SyncTransforms(); }
        }
        if (done.Count > 0) Debug.Log($"[RPG] sizes: {done.Count} things brought down to size, {fell} settled");
    }
    public static void Run()
    {
        foreach (var s in Scenes)
        {
            Scout.Open(s); var solid = Object.FindObjectsOfType<MeshRenderer>().Where(r => r.enabled && r.name != "Halo").Select(r => { var o = PrefabUtility.GetOutermostPrefabInstanceRoot(r.gameObject); return (key: Kind(o ? o.name : r.name), root: o ? o : r.gameObject, r); }).GroupBy(x => x.root).Select(g => { var b = g.First().r.bounds; foreach (var x in g) b.Encapsulate(x.r.bounds); return (g.First().key, b, at: b.center); });
            foreach (var g in solid.GroupBy(x => x.key).OrderBy(g => g.Key)) { var h = g.OrderBy(x => x.b.size.y).ToArray(); var m = h[h.Length / 2].b.size; Debug.Log($"[RPG] SIZE {s} | {g.Key} | n {h.Length} | tall {h[0].b.size.y:0.00} {m.y:0.00} {h[h.Length - 1].b.size.y:0.00} | wide {m.x:0.0}x{m.z:0.0} | biggest at {h[h.Length - 1].at.x:0},{h[h.Length - 1].at.z:0}"); }
            foreach (var g in Object.FindObjectsOfType<SpriteRenderer>().Where(r => r.sprite).GroupBy(r => (r.GetComponentInParent<Npc>() ? "person" : r.GetComponentInParent<Animal>() ? "animal " + r.GetComponentInParent<Animal>().name : r.GetComponentInParent<FieldEnemy>() ? "foe " + r.sprite.name : "sprite " + Kind(r.name)))) { var h = g.Select(r => Drawn(r.sprite) * r.transform.lossyScale.y).OrderBy(x => x).ToArray(); Debug.Log($"[RPG] SIZE {s} | {g.Key} | n {h.Length} | tall {h[0]:0.00} {h[h.Length / 2]:0.00} {h[h.Length - 1]:0.00}"); }
        }
    }
}
