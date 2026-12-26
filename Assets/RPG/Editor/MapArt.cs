using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEngine; using UnityEngine.AI;

/// Draws the in-game maps and notes where everyone and everything is. Run it after changing any scene.
public static class MapArt
{
    [MenuItem("RPG/Draw maps")] public static void Run()
    {
        var a = new Atlas(); const string Dir = "Assets/RPG/Resources/Maps"; Directory.CreateDirectory(Dir); var names = new HashSet<string>(); var here = new List<Atlas.Spot>();
        foreach (string s in new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Interiors" })
        {
            Scout.Open(s); void Add(string kind, string id, Vector3 p, string extra = "", string needs = "", string label = "", Vector3 size = default) => a.spots.Add(new Atlas.Spot { scene = s, kind = kind, id = id ?? "", pos = p, extra = extra ?? "", needs = needs ?? "", label = label ?? "", size = size });
            foreach (var n in Object.FindObjectsOfType<Npc>()) Add("npc", n.id, n.transform.position); foreach (var p in Object.FindObjectsOfType<Pickup>()) if (!string.IsNullOrEmpty(p.item)) Add("item", p.item, p.transform.position, p.flag); foreach (var n in Object.FindObjectsOfType<Animal>()) if (!string.IsNullOrEmpty(n.questItem)) Add("item", n.questItem, n.transform.position, n.flag); foreach (var b in Object.FindObjectsOfType<BossSpot>()) Add("boss", b.quest, b.transform.position, string.Join(",", b.group)); foreach (var e in Object.FindObjectsOfType<EncounterArea>()) Add("area", e.tier.ToString(), e.transform.position, size: e.size);
            foreach (var p in Object.FindObjectsOfType<Portal>()) { Add("way", p.scene, p.transform.position, p.spawn, p.needs, p.label); names.Add(p.spawn); } foreach (var d in Object.FindObjectsOfType<Door>()) { Add("way", d.scene, d.transform.position, d.spawn, d.needs, d.label); names.Add(d.spawn); }
            foreach (var t in Object.FindObjectsOfType<Transform>()) if (t.childCount == 0 && t.GetComponents<Component>().Length == 1) here.Add(new Atlas.Spot { scene = s, kind = "spawn", id = t.name, pos = t.position, extra = "", needs = "", label = "" });
            if (s != "Interiors") a.sheets.Add(Draw(s, Dir));
        }
        a.spots.AddRange(here.Where(t => names.Contains(t.id))); foreach (var w in a.spots.Where(w => w.kind == "way" && !a.spots.Any(p => p.kind == "spawn" && p.scene == w.id && p.id == w.extra))) Debug.Log($"[RPG] FAIL no spawn {w.extra} in {w.id}");
        File.WriteAllText(Dir + "/atlas.json", JsonUtility.ToJson(a, true)); AssetDatabase.Refresh(); foreach (var s in a.sheets) { var i = (TextureImporter)AssetImporter.GetAtPath($"{Dir}/{s.scene}.jpg"); i.wrapMode = TextureWrapMode.Clamp; i.npotScale = TextureImporterNPOTScale.None; i.maxTextureSize = 2048; i.mipmapEnabled = true; i.SaveAndReimport(); } Debug.Log($"[RPG] atlas: {a.spots.Count} spots, {a.sheets.Count} maps");
    }
    static Atlas.Sheet Draw(string scene, string dir)
    {
        var v = NavMesh.CalculateTriangulation().vertices; float x0 = v.Min(p => p.x) - 14, x1 = v.Max(p => p.x) + 14, z0 = v.Min(p => p.z) - 14, z1 = v.Max(p => p.z) + 14; int H = 1536, W = Mathf.RoundToInt(H * (x1 - x0) / (z1 - z0)); if (W > 1900) { H = H * 1900 / W; W = 1900; }
        bool fog = RenderSettings.fog; RenderSettings.fog = false; var amb = RenderSettings.ambientLight; var cam = new GameObject("map cam").AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = (z1 - z0) / 2; cam.aspect = (float)W / H; cam.farClipPlane = 400; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.1f, .2f, .26f); cam.transform.SetPositionAndRotation(new Vector3((x0 + x1) / 2, 150, (z0 + z1) / 2), Quaternion.LookRotation(Vector3.down, Vector3.back));
        foreach (var s in Object.FindObjectsOfType<SpriteRenderer>()) s.enabled = false; foreach (var p in Object.FindObjectsOfType<ParticleSystemRenderer>()) p.enabled = false; var rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var t = new Texture2D(W, H, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, W, H), 0, 0); RenderTexture.active = null;
        // where you can walk is drawn light and warm, everything else dark and cool
        var start = GameObject.Find("Player").transform.position; NavMesh.SamplePosition(start, out var o, 5, NavMesh.AllAreas); const int C = 3; int gw = W / C + 1, gh = H / C + 1; var walk = new float[gw, gh]; int mask = ~(1 << 2 | 1 << 4); var boat = Object.FindObjectOfType<Boat>();
        for (int i = 0; i < gw; i++) for (int j = 0; j < gh; j++) { var p = new Vector3(x1 - (i + .5f) * C / W * (x1 - x0), 150, z1 - (j + .5f) * C / H * (z1 - z0)); if (Physics.Raycast(p, Vector3.down, out var h, 300, mask, QueryTriggerInteraction.Ignore) && NavMesh.SamplePosition(h.point, out var n, .7f, NavMesh.AllAreas) && Mathf.Abs(n.position.y - h.point.y) < .7f && (Zone.Reachable(o.position, n.position) || boat && Zone.Reachable(boat.isleLand, n.position))) walk[i, j] = 1; }
        var px = t.GetPixels(); for (int j = 0; j < H; j++) for (int i = 0; i < W; i++)
            {
                float gx = Mathf.Clamp((i + .5f) / C - .5f, 0, gw - 1.01f), gy = Mathf.Clamp((j + .5f) / C - .5f, 0, gh - 1.01f); int a = (int)gx, b = (int)gy; float fx = gx - a, fy = gy - b, w = Mathf.SmoothStep(0, 1, Mathf.Lerp(Mathf.Lerp(walk[a, b], walk[a + 1, b], fx), Mathf.Lerp(walk[a, b + 1], walk[a + 1, b + 1], fx), fy));
                var c = px[j * W + i]; float g = c.grayscale; var dark = Color.Lerp(new Color(g, g, g), c, .7f) * .62f * new Color(.85f, .95f, 1.1f); var light = Color.Lerp(c, new Color(.93f, .82f, .6f) * (.55f + g * .75f), .62f); c = Color.Lerp(dark, light, w); c.a = 1; px[j * W + i] = c;
            }
        t.SetPixels(px); t.Apply(); File.WriteAllBytes($"{dir}/{scene}.jpg", t.EncodeToJPG(88)); Object.DestroyImmediate(cam.gameObject); RenderSettings.fog = fog; return new Atlas.Sheet { scene = scene, x = x0, z = z0, w = x1 - x0, h = z1 - z0 };
    }
}
