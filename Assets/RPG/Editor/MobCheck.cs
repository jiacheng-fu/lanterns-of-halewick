using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEngine;

/// Fails if any enemy lacks moving pictures, or has some that hardly move. -executeMethod MobCheck.All
public static class MobCheck
{
    /// How much of the drawn picture is different between two frames of a sheet.
    static float Change(Texture2D t, int a, int b)
    {
        const int A = SpriteBank.Across; int w = t.width / A, h = t.height / SpriteBank.Rows, all = 0, moved = 0; var p = t.GetPixels(a % A * w, t.height - (a / A + 1) * h, w, h, 0); var q = t.GetPixels(b % A * w, t.height - (b / A + 1) * h, w, h, 0);
        for (int i = 0; i < p.Length; i++) { bool x = p[i].a > .4f, y = q[i].a > .4f; if (!x && !y) continue; all++; if (x != y || Mathf.Abs(p[i].r - q[i].r) + Mathf.Abs(p[i].g - q[i].g) + Mathf.Abs(p[i].b - q[i].b) > .16f) moved++; } return all == 0 ? 0 : moved / (float)all;
    }
    public static void All()
    {
        int bad = 0; var seen = new HashSet<string>(); void No(string s) { bad++; Debug.Log("[RPG] MOBS FAIL " + s); }
        foreach (var e in GameData.Enemies.Values)
        {
            if (e.walk != null) { if (!Resources.Load<Texture2D>("Characters/" + e.walk)) No($"{e.id}: no walking sheet {e.walk}"); continue; }
            string file = $"Assets/RPG/Resources/Monsters/Moves/{e.sprite}.png"; if (!File.Exists(file)) { No($"{e.id}: no moving pictures for {e.sprite}"); continue; } if (!seen.Add(e.sprite)) continue;
            var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(file)); float Most(int from, int n) { float m = 0; for (int i = 0; i < n; i++) for (int j = i + 1; j < n; j++) m = Mathf.Max(m, Change(t, from + i, from + j)); return m; }
            int steps = 0; for (int i = 0; i < 8; i++) if (Change(t, SpriteBank.Go + i, SpriteBank.Go + (i + 1) % 8) > .04f) steps++; float stand = Most(SpriteBank.Stand, 8), go = Most(SpriteBank.Go, 8), hit = Change(t, SpriteBank.Draw + 2, SpriteBank.Strike + 1), hurt = Change(t, SpriteBank.Stand, SpriteBank.Struck + 1), fall = Change(t, SpriteBank.Stand, SpriteBank.Fall + 3);
            Debug.Log($"[RPG] MOBS {e.sprite}: stand {stand:0.00} walk {go:0.00} ({steps} steps) strike {hit:0.00} hurt {hurt:0.00} fall {fall:0.00}"); if (stand < .06f || go < .2f || steps < 4 || hit < .25f || hurt < .15f || fall < .3f) No($"{e.sprite} hardly moves"); Object.DestroyImmediate(t);
        }
        Debug.Log($"[RPG] MOBS {GameData.Enemies.Count} enemies, {seen.Count} sheets, {bad} without real moving pictures"); if (Application.isBatchMode) EditorApplication.Exit(bad == 0 ? 0 : 2);
    }
}

public static partial class PlayTest
{
    public static void Mobs() => Begin("mobs");
    /// Every enemy in the game, a few at a time and close by: each must change its picture as it stands, walks and strikes. Takes a row of pictures of each group.
    static IEnumerator MobSteps()
    {
        yield return Ready(); yield return Go("Greenhollow", "TownRoad"); var ids = GameData.Enemies.Keys.Where(k => k != "dummy").ToList(); var field = Ground(3); var spot = field.OrderByDescending(p => UnityEngine.AI.NavMesh.FindClosestEdge(p, out var e, -1) ? e.distance : 0).First(); foreach (var l in Lair.Every.ToArray()) l.enabled = false; foreach (var e in Object.FindObjectsOfType<EncounterArea>()) e.enabled = false; Game.I.State.hour = 12;
        for (int i = 0; i < ids.Count; i += 4)
        {
            Combat.I.Clear(); Team(30, 3, "rowan"); PlayerController.I.Warp(spot); yield return null; var set = ids.Skip(i).Take(4).ToList(); var foes = new List<(string id, FieldEnemy f, SpriteRenderer r, HashSet<Sprite> had)>(); for (int k = 0; k < set.Count; k++) { var f = Combat.Spawn(GameData.Enemies[set[k]], spot + new Vector3((k - 1.5f) * 3.6f, 0, -3.5f), null); if (!f) { Check(false, set[k] + " can be put in the field"); continue; } f.hp = f.maxHp = 99999; foes.Add((set[k], f, f.GetComponentsInChildren<SpriteRenderer>().First(r => r.name == "Sprite"), new HashSet<Sprite>())); }
            float t0 = Time.time, snap = t0 + .5f; int shot = 0; while (Time.time - t0 < 6) { foreach (var m in Game.I.State.party) m.hp = m.MaxHp; foreach (var x in foes) if (x.r) x.had.Add(x.r.sprite); if (shot < 4 && Time.time > snap) { Snap($"mob_{i / 4:00}_{shot++}.jpg"); snap = Time.time + .45f; } yield return null; }
            foreach (var x in foes) { if (x.f) x.f.Hit(1, Element.Sword, false, Vector3.zero, false, null); } yield return null; foreach (var x in foes) if (x.r) x.had.Add(x.r.sprite); foreach (var x in foes) Check(x.had.Count >= 7, $"{x.id} moves ({x.had.Count} pictures)");
        }
        Combat.I.Clear();
    }
}
