using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEngine;

/// Draws the in-game maps and notes where everyone and everything is. Run it after changing any scene.
public static class MapArt
{
    [MenuItem("RPG/Draw maps")] public static void Run()
    {
        var a = new Atlas(); const string Dir = "Assets/RPG/Resources/Maps"; Directory.CreateDirectory(Dir); var names = new HashSet<string>(); var here = new List<Atlas.Spot>(); var facing = new Dictionary<(string, string), (Vector3 way, Vector3 at, string spawn)>();
        string only = System.Environment.GetEnvironmentVariable("RPG_ONLY"); if (!string.IsNullOrEmpty(only)) { foreach (string s in only.Split(',')) { Scout.Open(s); MapPaint.Draw(s, Dir); } if (only.Contains("Frostpeak") && only.Split(',').Length == 6) { var old = JsonUtility.FromJson<Atlas>(File.ReadAllText(Dir + "/atlas.json")); old.sheets.RemoveAll(o => o.scene == "World"); MapPaint.Country(old, Dir); } return; }   // a quick look at one map
        foreach (string s in new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere", "Interiors" })
        {
            Scout.Open(s); void Add(string kind, string id, Vector3 p, string extra = "", string needs = "", string label = "", Vector3 size = default) => a.spots.Add(new Atlas.Spot { scene = s, kind = kind, id = id ?? "", pos = p, extra = extra ?? "", needs = needs ?? "", label = label ?? "", size = size });
            foreach (var n in Object.FindObjectsOfType<Npc>()) Add("npc", n.id, n.transform.position); foreach (var p in Object.FindObjectsOfType<Pickup>()) if (!string.IsNullOrEmpty(p.item)) Add("item", p.item, p.transform.position, p.flag); foreach (var n in Object.FindObjectsOfType<Animal>()) if (!string.IsNullOrEmpty(n.questItem)) Add("item", n.questItem, n.transform.position, n.flag); foreach (var b in Object.FindObjectsOfType<BossSpot>()) Add("boss", b.quest, b.transform.position, string.Join(",", b.group)); foreach (var c in Object.FindObjectsOfType<RPG.Cache>()) Add("cache", c.id, c.transform.position); foreach (var c in Object.FindObjectsOfType<Shrine>()) Add("shrine", c.id, c.transform.position); foreach (var c in Object.FindObjectsOfType<Waylight>()) Add("light", c.id, c.transform.position, label: c.title); foreach (var e in Object.FindObjectsOfType<EncounterArea>()) Add("area", e.tier.ToString(), e.transform.position, size: e.size);
            foreach (var p in Object.FindObjectsOfType<Portal>()) { Add("way", p.scene, p.transform.position, p.spawn, p.needs, p.label); names.Add(p.spawn); if (p.scene != "Interiors" && s != "Interiors") facing[(s, p.scene)] = (p.way, p.transform.position, p.spawn); } foreach (var d in Object.FindObjectsOfType<Door>()) { Add("way", d.scene, d.transform.position, d.spawn, d.needs, d.label); names.Add(d.spawn); }
            foreach (var t in Object.FindObjectsOfType<Transform>()) if (t.childCount == 0 && t.GetComponents<Component>().Length == 1) here.Add(new Atlas.Spot { scene = s, kind = "spawn", id = t.name, pos = t.position, extra = "", needs = "", label = "" });
            if (s != "Interiors") { a.sheets.Add(MapPaint.Draw(s, Dir)); }
        }
        a.spots.AddRange(here.Where(t => names.Contains(t.id))); foreach (var w in a.spots.Where(w => w.kind == "way" && !a.spots.Any(p => p.kind == "spawn" && p.scene == w.id && p.id == w.extra))) Debug.Log($"[RPG] FAIL no spawn {w.extra} in {w.id}");
        foreach (var g in facing)
        {   // leaving through one gate and coming in by the other must feel like one straight road
            if (!facing.TryGetValue((g.Key.Item2, g.Key.Item1), out var back)) { Debug.Log($"[RPG] FAIL no way back from {g.Key.Item2} to {g.Key.Item1}"); continue; } var land = a.spots.FirstOrDefault(p => p.kind == "spawn" && p.scene == g.Key.Item2 && p.id == g.Value.spawn); bool ok = Vector3.Dot(g.Value.way, back.way) < -.99f && land != null && Combat.Flat(land.pos - back.at).magnitude < 16; Debug.Log($"[RPG] {(ok ? "PASS" : "FAIL")} the road from {g.Key.Item1} to {g.Key.Item2} carries straight on");
        }
        MapPaint.Country(a, Dir); File.WriteAllText(Dir + "/atlas.json", JsonUtility.ToJson(a, true)); AssetDatabase.Refresh(); foreach (var s in a.sheets) { var i = (TextureImporter)AssetImporter.GetAtPath($"{Dir}/{s.scene}.jpg"); i.wrapMode = TextureWrapMode.Clamp; i.npotScale = TextureImporterNPOTScale.None; i.maxTextureSize = 2048; i.mipmapEnabled = true; i.SaveAndReimport(); if (AssetImporter.GetAtPath($"{Dir}/{s.scene} walk.png") is TextureImporter w) { w.wrapMode = TextureWrapMode.Clamp; w.npotScale = TextureImporterNPOTScale.None; w.alphaIsTransparency = true; w.mipmapEnabled = false; w.SaveAndReimport(); } } Debug.Log($"[RPG] atlas: {a.spots.Count} spots, {a.sheets.Count} maps");
    }
}
