using System; using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEngine; using UnityEngine.AI;
/// Looks at how everybody moves. Film: rows of pictures of people, animals and monsters doing one thing each (RPG_ONLY=film_people, film_animals, film_foes:0/3). Without RPG_ONLY: the checks.
public static partial class PlayTest
{
    public static void Motion() => Begin("motion");
    static RenderTexture filmed; static Texture2D strip; const int FilmW = 150, FilmH = 170, FilmN = 14;
    /// One row: what the camera sees around somebody, n times. The cut-out follows them; the ground shows whether the feet slide.
    static IEnumerator Row(string file, Func<Vector3> at, int every, Action<int> each = null, int w = FilmW, int h = FilmH, float up = .8f)
    {
        if (!filmed) filmed = new RenderTexture(1920, 1080, 24); var page = new Texture2D(w * FilmN, h, TextureFormat.RGB24, false);
        for (int i = 0; i < FilmN; i++)
        {
            var cam = Camera.main; cam.targetTexture = filmed; var p = cam.WorldToScreenPoint(at() + Vector3.up * up); cam.Render(); RenderTexture.active = filmed; int x = Mathf.Clamp((int)p.x - w / 2, 0, 1920 - w), y = Mathf.Clamp((int)p.y - h / 2, 0, 1080 - h);
            page.ReadPixels(new Rect(x, y, w, h), i * w, 0); RenderTexture.active = null; cam.targetTexture = null; for (int k = 0; k < every; k++) { each?.Invoke(i * every + k); yield return null; }
        }
        page.Apply(); File.WriteAllBytes(Path.Combine(Survey.Out, file + ".png"), page.EncodeToPNG()); UnityEngine.Object.Destroy(page);
    }
    static CharacterSprite Extra(string sheet, Vector3 at) { var c = Happenings.Person("Extra", sheet, at, null, out var a, 3); a.enabled = false; c.transform.parent.position = at; return c; }
    static IEnumerator MotionSteps()
    {
        yield return Ready(); var g = Game.I; string part = Environment.GetEnvironmentVariable("RPG_ONLY") ?? ""; yield return Go("Greenhollow", "TownRoad"); foreach (var e in UnityEngine.Object.FindObjectsOfType<EncounterArea>()) e.enabled = false; foreach (var l in Lair.Every.ToArray()) l.enabled = false; g.State.hour = Environment.GetEnvironmentVariable("RPG_NIGHT") == "1" ? 23 : 12; int shake = Settings.Shake.Value; Settings.Shake.Value = 0; Time.captureDeltaTime = 1 / 30f; Lesson.Quiet = true;
        var spot = new Vector3(104, 7, 176); if (NavMesh.SamplePosition(spot, out var nh, 5, -1)) spot = nh.position;
        if (part.StartsWith("film")) { foreach (var n in UnityEngine.Object.FindObjectsOfType<Npc>()) n.gameObject.SetActive(false); foreach (var n in UnityEngine.Object.FindObjectsOfType<Animal>()) n.gameObject.SetActive(false); }
        if (part.StartsWith("film_people")) yield return FilmPeople(spot); else if (part.StartsWith("film_animals")) yield return FilmAnimals(spot); else if (part.StartsWith("film_foes")) yield return FilmFoes(spot, part); else yield return MotionChecks(spot);
        Time.captureDeltaTime = 0; Settings.Shake.Value = shake;
    }
    static IEnumerator FilmPeople(Vector3 spot)
    {
        var p = PlayerController.I; Team(20, 2, "rowan"); var ways = new[] { ("side", new Vector2(1, 0)), ("front", new Vector2(0, -1)), ("back", new Vector2(0, 1)) };
        foreach (var id in new[] { "rowan", "lyra" }) { Team(20, 2, id); foreach (bool fast in new[] { false, true }) foreach (var (n, w) in ways) { p.Warp(spot); int was = Settings.Run.Value; Settings.Run.Value = fast ? 1 : 0; p.TestInput = w; for (int i = 0; i < 12; i++) yield return null; yield return Row($"p_{id}_{(fast ? "run" : "walk")}_{n}", () => p.transform.position, 1); p.TestInput = Vector2.zero; Settings.Run.Value = was; yield return null; } }
        Team(20, 2, "rowan"); p.Warp(spot); p.TestInput = Vector2.right; for (int i = 0; i < 12; i++) yield return null; yield return Row("p_rowan_turn", () => p.transform.position, 1, i => p.TestInput = i < 4 ? Vector2.right : i < 8 ? Vector2.up : Vector2.left); p.TestInput = Vector2.right; for (int i = 0; i < 9; i++) yield return null; yield return Row("p_rowan_stop", () => p.transform.position, 1, i => p.TestInput = i < 4 ? Vector2.right : Vector2.zero); yield return Row("p_rowan_start", () => p.transform.position, 1, i => p.TestInput = Vector2.right); p.TestInput = Vector2.zero; for (int i = 0; i < 20; i++) yield return null;
        yield return Row("p_rowan_idle", () => p.transform.position, 6); p.Hero.Dodge(p.transform.right); yield return Row("p_rowan_dodge", () => p.transform.position, 1); for (int i = 0; i < 30; i++) yield return null; p.Hero.Hurt(5, p.transform.position + Vector3.right, false); yield return Row("p_rowan_hurt", () => p.transform.position, 1);
        Team(20, 2, "rowan", "lyra"); yield return null; var l = Combat.Heroes.First(h => h.id == "lyra"); for (int i = 0; i < 20; i++) yield return null; l.sprite.Lying = true; yield return null; var ls = Extra("Fighter-F-01", spot + Vector3.right * 2); for (int i = 0; i < 12; i++) yield return null; ls.Lying = true; yield return Row("p_lyra_down", () => ls.transform.position, 2); ls.Lying = false; yield return Row("p_lyra_up", () => ls.transform.position, 2); ls.Talks = true; yield return Row("p_talk", () => ls.transform.position, 6); UnityEngine.Object.Destroy(ls.transform.parent.gameObject); l.sprite.Lying = false; Team(20, 2, "rowan");
        foreach (var sheet in new[] { "Adult-M-002", "Adult-F-005", "Old-M-001", "Child-F-001", "Child-M-001", "Adult-M-b", "Noble-F-02", "Fighter-M-02" })
        {
            p.Warp(spot + new Vector3(0, 0, -1.6f)); foreach (var (n, w, v) in new[] { ("side", new Vector2(1, 0), sheet.StartsWith("Child") ? 3.4f : 1.5f), ("front", new Vector2(0, -1), 1.5f) }) { var c = Extra(sheet, spot); var body = c.transform.parent; var cam = Camera.main.transform; var ahead = cam.forward; ahead.y = 0; var d = (cam.right * w.x + ahead.normalized * w.y).normalized * v; void Step(int i) { c.Velocity = d; body.position += d * Time.deltaTime; if (NavMesh.SamplePosition(body.position, out var h, 1, -1)) body.position = new Vector3(body.position.x, h.position.y, body.position.z); } for (int i = 0; i < 10; i++) { Step(0); yield return null; } yield return Row($"v_{sheet}_{n}", () => body.position, 2, Step); if (n == "side") { c.Velocity = Vector3.zero; c.Glances = true; for (int i = 0; i < 20; i++) yield return null; yield return Row($"v_{sheet}_idle", () => body.position, 7); } UnityEngine.Object.Destroy(body.gameObject); }
        }
    }
    static IEnumerator FilmAnimals(Vector3 spot)
    {
        var p = PlayerController.I; Team(20, 2, "rowan"); p.Warp(spot + new Vector3(0, 0, -1.6f));
        foreach (var (kind, sheet) in new[] { ("cow", "cow"), ("sheep", "sheep"), ("pig", "pig"), ("dog", "dog_brown"), ("cat", "cat_brown"), ("chicken", "chicken"), ("camel", "camel_red") })
        {
            var o = new GameObject("Beast"); o.SetActive(false); o.transform.position = spot; var a = o.AddComponent<NavMeshAgent>(); a.speed = kind == "dog" ? 2.2f : .9f; a.radius = .3f; var s = new GameObject("Sprite", typeof(SpriteRenderer)); s.transform.SetParent(o.transform, false); s.GetComponent<SpriteRenderer>().sharedMaterial = p.sprite.material; var an = o.AddComponent<Animal>(); an.kind = kind; an.sheet = sheet; an.wander = 0; o.SetActive(true); yield return null; yield return null; var wait = typeof(Animal).GetField("wait", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); wait.SetValue(an, 999f);
            yield return Row($"a_{kind}_idle", () => o.transform.position, 9, null, 170, 150, .5f); a.SetDestination(spot + Vector3.right * 9); for (int i = 0; i < 20; i++) yield return null; yield return Row($"a_{kind}_side", () => o.transform.position, 3, null, 170, 150, .5f); a.Warp(spot); a.SetDestination(spot + Vector3.forward * 9); for (int i = 0; i < 20; i++) yield return null; yield return Row($"a_{kind}_front", () => o.transform.position, 3, null, 170, 150, .5f); UnityEngine.Object.Destroy(o);
        }
    }
    static IEnumerator FilmFoes(Vector3 spot, string part)
    {
        var p = PlayerController.I; Team(30, 3, "rowan"); var ids = GameData.Enemies.Keys.Where(k => k != "dummy").ToList(); var bit = part.Split(':'); if (bit.Length > 1 && bit[1].Contains("/")) { var q = bit[1].Split('/'); int m = int.Parse(q[0]), n = int.Parse(q[1]); ids = ids.Where((_, i) => i % n == m).ToList(); } else if (bit.Length > 1) ids = bit[1].Split('+').ToList(); var acting = typeof(FieldEnemy).GetField("acting", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        foreach (var id in ids)
        {
            Combat.I.Clear(); p.Warp(spot); yield return null; var f = Combat.Spawn(GameData.Enemies[id], spot + Vector3.left * 3.6f, null); if (!f) { Debug.Log("[RPG] no room for " + id); continue; } f.hp = f.maxHp = 99999; int w = (int)Mathf.Clamp(f.Tall * 125, 150, 420), h = (int)Mathf.Clamp(f.Tall * 125, 150, 400); float up = f.Tall * .5f; Vector3 At() { if (f) last_ = f.transform.position; return last_; }
            void Keep(int _) { foreach (var m in Game.I.State.party) m.hp = m.MaxHp; if (f && f.hp > 0) f.hp = f.maxHp; } for (int i = 0; i < 25; i++) { Keep(0); yield return null; } yield return Row($"m_{id}_1walk", At, 2, Keep, w, h, up); for (int n = 0; n < 300 && f && !(bool)acting.GetValue(f); n++) { Keep(0); yield return null; } yield return Row($"m_{id}_2hit", At, 2, Keep, w, h, up);
            for (int n = 0; n < 200 && f && (bool)acting.GetValue(f); n++) { Keep(0); yield return null; } if (!f) continue; f.Hit(1, Element.Sword, false, Vector3.right * .5f, true, null); yield return Row($"m_{id}_3hurt", At, 1, Keep, w, h, up); if (f) { f.hp = 1; f.Hit(99999, Element.Sword, false, Vector3.right * .5f, true, null); yield return Row($"m_{id}_4fall", At, f.Boss ? 4 : 2, null, w, h, up); }
        }
        Combat.I.Clear();
    }
    static Vector3 last_;
    /// Watches everybody the camera sees for a while. Whoever moves may not show the same picture for more than a second, whoever stands not for more than six, and the rounds of their steps have to come to the ground they covered.
    class Seen { public Vector3 at; public Sprite pic; public float same, still, ground, steps, rounds, worst, worstStill; public int pics; }
    /// Where everybody was and how far their steps had come, noted together right after they worked it out: monsters in Update, the others in LateUpdate. Read later, a dash of the same frame would already be in the one and not in the other. -1: not walking just now, or thrown back by a blow. The count starts afresh with every walk, so the frame it begins in is left out on both sides.
    static readonly Dictionary<Component, (Vector3 at, float rounds)> noted = new Dictionary<Component, (Vector3, float)>(); class Notes { }
    static void Note(bool late)
    {
        if (!late) { foreach (var f in Combat.Foes) if (f) noted[f] = (f.transform.position, f.Shoved == Time.frameCount || !f.Walks ? -1 : f.Rounds); return; } foreach (var c in CharacterSprite.All) if (c) noted[c] = (c.transform.parent ? c.transform.parent.position : c.transform.position, c.Going ? c.Rounds : -1); foreach (var a in UnityEngine.Object.FindObjectsOfType<Animal>()) noted[a] = (a.transform.position, a.Rounds);
    }
    static void Hook(bool on)
    {
        var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop(); for (int i = 0; i < loop.subSystemList.Length; i++)
        {
            var l = loop.subSystemList[i].subSystemList; if (l == null) continue; var n = l.Where(x => x.type != typeof(Notes)).ToList(); if (on) for (int k = n.Count - 1; k >= 0; k--) { bool late = n[k].type == typeof(UnityEngine.PlayerLoop.PreLateUpdate.ScriptRunBehaviourLateUpdate); if (late || n[k].type == typeof(UnityEngine.PlayerLoop.Update.ScriptRunBehaviourUpdate)) n.Insert(k + 1, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(Notes), updateDelegate = () => Note(late) }); } loop.subSystemList[i].subSystemList = n.ToArray();
        }
        UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(loop); noted.Clear();
    }
    static IEnumerator Watch(string what, float seconds, bool walkers, Action<int> each = null)
    {
        var all = new Dictionary<Component, Seen>(); var plane = new Plane[6]; int n = 0; Hook(true); float dt = Time.captureDeltaTime;
        for (float t = 0; t < seconds; t += dt, n++)
        {
            each?.Invoke(n); yield return null; GeometryUtility.CalculateFrustumPlanes(Camera.main, plane);
            foreach (var c in CharacterSprite.All.Where(c => c).Cast<Component>().Concat(Combat.Foes.Where(f => f)).Concat(UnityEngine.Object.FindObjectsOfType<Animal>()))
            {
                var r = c.GetComponentInChildren<SpriteRenderer>(); if (!r || !r.enabled || !r.sprite || !GeometryUtility.TestPlanesAABB(plane, r.bounds)) { all.Remove(c); continue; } if (!noted.TryGetValue(c, out var note)) continue; var at = note.at; if (!all.TryGetValue(c, out var s)) { all[c] = new Seen { at = at, pic = r.sprite, rounds = note.rounds }; continue; }
                float far = Combat.Flat(at - s.at).magnitude, now = note.rounds, v = far / dt; bool moves = v > .25f && v < 14; if (r.sprite != s.pic) { s.pics++; s.same = s.still = 0; } else if (moves) { s.same += dt; s.still = 0; } else { s.same = 0; s.still += dt; } s.worst = Mathf.Max(s.worst, s.same); s.worstStill = Mathf.Max(s.worstStill, s.still);
                if (moves && Stepping(c) && s.rounds >= 0 && now > s.rounds && now - s.rounds < .6f) { s.ground += far; s.steps += (now - s.rounds) * Length(c); } s.at = at; s.rounds = now; s.pic = r.sprite;
            }
        }
        Hook(false); string Name(Component c) => c is CharacterSprite p ? p.sheet : c is FieldEnemy e ? e.def.id : c.name; var slow = all.Where(k => k.Key && k.Value.worst > 1).ToList(); var stiff = all.Where(k => k.Key && k.Value.worstStill > 6).ToList(); var walked = all.Where(k => k.Key && k.Value.ground > 1).ToList(); var slip = walked.Where(k => Mathf.Abs(k.Value.steps / k.Value.ground - 1) > .12f).ToList();
        Debug.Log($"[RPG] {what}: {all.Count} in view, {walked.Count} walked, steps to ground " + string.Join(", ", walked.Select(k => $"{Name(k.Key)} {k.Value.steps / k.Value.ground:0.00}")));
        Check(all.Count > 0 && slow.Count == 0, $"{what}: nobody moves as a still picture ({string.Join(", ", slow.Select(k => $"{Name(k.Key)} {k.Value.worst:0.0} s"))})"); Check(stiff.Count == 0, $"{what}: nobody stands like a picture ({string.Join(", ", stiff.Select(k => $"{Name(k.Key)} {k.Value.worstStill:0.0} s"))})");
        if (walkers) Check(walked.Count > 0 && slip.Count == 0, $"{what}: feet keep up with the ground ({string.Join(", ", slip.Select(k => $"{Name(k.Key)} {k.Value.steps / k.Value.ground:0.00}"))})");
    }
    static float Length(Component c) => c is CharacterSprite p ? p.Stride : c is FieldEnemy f ? f.Stride : ((Animal)c).Running ? Animal.Strides(((Animal)c).kind).y : Animal.Strides(((Animal)c).kind).x;
    static bool Stepping(Component c) => c is CharacterSprite p ? p.Going : !(c is FieldEnemy f) || f.Walks;
    static IEnumerator MotionChecks(Vector3 spot)
    {
        var p = PlayerController.I; Team(20, 2, "rowan", "lyra", "tobin"); p.Warp(spot); for (int i = 0; i < 40; i++) yield return null;
        Vector2 Round_(int i, int side) => (i / side % 4) switch { 0 => Vector2.right, 1 => Vector2.up, 2 => Vector2.left, _ => Vector2.down };
        int was = Settings.Run.Value; Settings.Run.Value = 0; yield return Watch("walking heroes", 8, true, i => p.TestInput = Round_(i, 30)); Settings.Run.Value = 1; yield return Watch("running heroes", 8, true, i => p.TestInput = Round_(i, 24)); Settings.Run.Value = was; p.TestInput = Vector2.zero; yield return Watch("standing about", 14, false);
        foreach (var town in new[] { ("game", "GateSpawn"), ("Saltcove", "Pier") }) { yield return Go(town.Item1, town.Item2); for (int i = 0; i < 60; i++) yield return null; yield return Watch("folk of " + town.Item1, 14, true); }
        Debug.Log($"[RPG] in-between pictures: {RPG.Motion.Drawn} pages, {RPG.Motion.Total:0} ms in all, worst {RPG.Motion.Worst:0.0} ms, {RPG.Motion.Bytes / 1048576f:0.0} MB held");
        yield return Go("Greenhollow", "TownRoad"); foreach (var e in UnityEngine.Object.FindObjectsOfType<EncounterArea>()) e.enabled = false; foreach (var l in Lair.Every.ToArray()) l.enabled = false; Team(40, 3, "rowan", "lyra"); p = PlayerController.I; var ids = GameData.Enemies.Keys.Where(k => k != "dummy" && !GameData.Enemies[k].boss).ToList(); for (int i = 0; i < ids.Count; i += 6)
        {
            Combat.I.Clear(); p.Warp(spot); yield return null; var some = ids.Skip(i).Take(6).ToList(); for (int k = 0; k < some.Count; k++) { var f = Combat.Spawn(GameData.Enemies[some[k]], spot + Quaternion.Euler(0, k * 60, 0) * Vector3.forward * 6, null); if (f) f.hp = f.maxHp = 99999; }
            yield return Watch("foes " + string.Join(" ", some), 6, true, _ => { foreach (var m in Game.I.State.party) m.hp = m.MaxHp; });
        }
        Combat.I.Clear();
    }
}
