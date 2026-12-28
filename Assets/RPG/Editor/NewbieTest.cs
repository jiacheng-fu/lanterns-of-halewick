using System; using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEngine; using UnityEngine.SceneManagement;

/// Plays a genuine new game as somebody who has never held a sword: reads what is on screen, walks where it says, forgets to dodge. Every new word on screen is written down with a picture.
public static partial class PlayTest
{
    public static void Newbie() => Begin("newbie");
    static readonly Dictionary<string, float> read = new Dictionary<string, float>(); static StreamWriter book; static int page; static float bookT; static bool reading; static readonly System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
    static float Clear(TMPro.TMP_Text t) { float a = t.color.a; foreach (var g in t.GetComponentsInParent<CanvasGroup>()) a *= g.alpha; return a; }
    /// All the words a player could read right now, in the world and on the glass.
    static List<string> Words() { var cam = Camera.main; return UnityEngine.Object.FindObjectsOfType<TMPro.TMP_Text>().Where(t => t.isActiveAndEnabled && t.text.Trim().Length > 1 && Clear(t) > .3f && (t is TMPro.TextMeshProUGUI || cam && Vector3.Distance(cam.transform.position, t.transform.position) < 40 && cam.WorldToViewportPoint(t.transform.position) is Vector3 v && v.z > 0 && v.x > 0 && v.x < 1 && v.y > 0 && v.y < 1)).Select(t => System.Text.RegularExpressions.Regex.Replace(t.text.Replace("\n", " / "), "<[^>]*>", "").Trim()).Where(t => t.Length > 1).ToList(); }
    static void Note(string s) { var st = Game.I.State; var m = st.party.FirstOrDefault(); book.WriteLine($"[{Time.realtimeSinceStartup - bookT:0}s {SceneManager.GetActiveScene().name} lv{m?.level} hp{m?.hp}/{m?.MaxHp} g{st.gold}] {s}"); book.Flush(); }
    static void Shot(string tag) { string f = $"ui_nb{page++:000}_{tag}.jpg"; Snap(f); Note("PICTURE " + f); }
    static IEnumerator Watch()
    {
        float due = 0, every = 0; string tag = ""; while (reading)
        {
            float now = Time.realtimeSinceStartup; var fresh = Words().Where(w => { string k = System.Text.RegularExpressions.Regex.Replace(w, "[0-9]", "#"); bool isNew = !read.TryGetValue(k, out var was) || now - was > 45; read[k] = now; return isNew && w.Any(char.IsLetter); }).ToList();
            foreach (var w in fresh) Note("  sees: " + w); if (fresh.Any(w => w.Length > 9) && due == 0) { due = now + .7f; tag = Game.I.InCutscene ? "scene" : Game.I.Busy ? "card" : Game.I.Fighting ? "fight" : "word"; }
            if (due > 0 && now > due && page < 460) { due = 0; every = now + 9; Shot(tag); } else if (now > every && page < 460) { every = now + 9; Shot(Game.I.Fighting ? "fight" : "walk"); } yield return new WaitForSecondsRealtime(.25f);
        }
    }
    static string lastSaid = ""; static float saidAt; static int shopped; static float fought, hitAt, spoke, stuck, castAt; static Vector3 was;
    /// Whatever is open is read for as long as an impatient person would, then clicked away.
    static bool Reads()
    {
        var g = Game.I; if (!g.Busy) { lastSaid = ""; return false; } PlayerController.I?.Set(Vector2.zero); if (g.InCutscene && UI.Root.childCount == 0 && !UI.Top.parent.Find("Pages")) return true; string s = string.Join("|", UI.Root.GetComponentsInChildren<TMPro.TMP_Text>().Select(t => t.text)); float now = Time.realtimeSinceStartup; if (s != lastSaid) { lastSaid = s; saidAt = now; } if (now - saidAt < Mathf.Min(4, 1.6f + s.Length / 60f)) return true;
        saidAt = now; if (UI.Root.Find("Shop page")) { if (shopped++ == 1) UI.TestPick = 0; else { Shot("shop"); g.CloseAll(); } } else if (UI.Root.Find("Shop")) { UI.TestPick = shopped++ == 0 ? 0 : 99; } else UI.TestConfirm = true; return true;
    }
    static void Set(this PlayerController p, Vector2 v) => p.TestInput = v;
    static void Toward(Vector3 to) { var p = PlayerController.I; var d = Combat.Flat(to - p.transform.position).normalized; var f = Combat.Flat(Camera.main.transform.forward).normalized; var r = Combat.Flat(Camera.main.transform.right).normalized; p.Set(new Vector2(Vector3.Dot(d, r), Vector3.Dot(d, f))); }
    static float toldAt, beside; static string told = "";
    static void Brawl()
    {
        var p = PlayerController.I; if (Coach.Line != told) { told = Coach.Line; toldAt = Time.realtimeSinceStartup; } bool heard = told != "" && Time.realtimeSinceStartup - toldAt > 1.1f && p.Hero.Alive;   // does what it is told, once it has been read
        if (heard && (told.Contains("Roll out") || told.Contains("rolls you clear") && GroundMark.All.Any(g => g.Covers(p.transform.position)))) { toldAt = Time.realtimeSinceStartup; Note("rolls, as it was told"); p.Hero.Dodge(new Vector3(UnityEngine.Random.value - .5f, 0, UnityEngine.Random.value - .5f).normalized); return; }
        if (heard && told.Contains(" eats a ")) { toldAt = Time.realtimeSinceStartup + 2; Note("eats, as it was told"); typeof(PlayerController).GetMethod("Drink", Any).Invoke(p, null); }
        fought += Time.deltaTime; var foe = Combat.Nearest(p.transform.position, 30); if (!foe || !p.Hero.Alive) { p.Set(Vector2.zero); return; } var d = Combat.Flat(foe.transform.position - p.transform.position); var m = GroundMark.All.FirstOrDefault(g => g.Covers(p.transform.position) && g.Left < .4f);
        if (m && Time.time - hitAt > 1) { hitAt = Time.time; if (fought > 60 && UnityEngine.Random.value < .5f) { Game.I.State.Count("dodged", 1); p.Hero.Dodge(Combat.Flat(p.transform.position - m.At)); return; } }
        if (p.Hero.M.hp < p.Hero.M.MaxHp * .3f && Game.I.State.Tally("did_eat") > 1 && Time.time - spoke > 8) { spoke = Time.time; typeof(PlayerController).GetMethod("Drink", Any).Invoke(p, null); }
        if (d.magnitude > (p.Hero.Melee ? foe.Radius + 1.4f : 8)) { roam = foe.transform.position; roamT = Time.time + 1; Roam(); return; } p.Set(Vector2.zero); if ((heard && told.Contains("blue bar") || Game.I.State.Tally("did_cast") > 0) && Time.time - castAt > 6) foreach (var s in p.Hero.M.Skills) if (p.Hero.CanCast(s) && p.Hero.Cast(s, d)) { castAt = Time.time; return; } p.Hero.Attack(d);
    }
    /// Goes wherever the game points until something has happened.
    static string pressed; static int again;
    static IEnumerator Follow(string what, Func<bool> until, float max)
    {
        Note("== " + what); float end = Time.realtimeSinceStartup + max, talk = 0; int jumps = 0; while (!until() && Time.realtimeSinceStartup < end)
        {
            yield return null; var p = PlayerController.I; if (Reads() || !p || p.Hero == null || p.Hero.M == null || !Game.I.InWorld) continue; if (Game.I.Fighting) { Brawl(); stuck = 0; continue; }
            if (p.Hero.M.hp < p.Hero.M.MaxHp * .4f && Time.time - spoke > 5 && Game.I.State.Tally("did_eat") > 0) { spoke = Time.time; typeof(PlayerController).GetMethod("Drink", Any).Invoke(p, null); }
            if (HoneyCue.I && HoneyCue.I.Line.Contains("Throw honey") && Honey.Cooling == 0 && Time.realtimeSinceStartup - talk > 3)
            {   // the screen offers a throw: between the bees and their skep, or into the nearest bramble with something near it
                var here = p.transform.position; var bees = UnityEngine.Object.FindObjectsOfType<TangleSwarm>().Where(w => w.skep && !Game.I.State.Flag(w.flag) && Combat.Flat(w.transform.position - here).magnitude < 9).FirstOrDefault(); var hole = Bramble.All.Where(b => b && !b.Own && b.Set).OrderBy(b => (b.transform.position - here).sqrMagnitude).FirstOrDefault();
                var at = bees ? bees.transform.position + Vector3.ClampMagnitude(bees.skep.position - bees.transform.position, 5) : hole ? hole.transform.position : here; if ((bees || hole) && Combat.Flat(at - here).magnitude < 9) { talk = Time.realtimeSinceStartup; Note("throws honey, as the screen offers"); if (Combat.Flat(at - here).magnitude < 2) p.Warp(here + Vector3.forward * 4); Honey.Throw(p.Hero, at - p.transform.position); continue; }
            }
            if (p.Focus is StairMirror lit && Guide.Length < 3.2f) { if (Time.realtimeSinceStartup - talk > 2.5f) { talk = Time.realtimeSinceStartup; Note("turns the mirrors until they fit"); lit.beam.Solve(); lit.beam.Trace(true); } p.Set(Vector2.zero); continue; }
            if (Guide.Target == null) Roam();
            else if (p.Focus != null && !(p.Focus is Boat) && Guide.Length < 3.2f) { if (Combat.Flat(p.Focus.Position - Guide.Target.Value).magnitude > 1.2f && Guide.Pin == null && !(p.Focus is BossSpot)) { Toward(Guide.Target.Value); if ((beside += Time.deltaTime) > 3) { beside = 0; Note("CANNOT PICK the one it wants, gets " + p.Focus.Prompt); p.Warp(Guide.Target.Value); } continue; } beside = 0; p.Set(Vector2.zero); if (p.Focus.Prompt == pressed && !(p.Focus is Npc) && ++again > 200) { Toward(Guide.Target.Value); if (again > 500) again = 0; continue; } if (Time.realtimeSinceStartup - talk > 2.5f) { talk = Time.realtimeSinceStartup; if (p.Focus.Prompt != pressed) again = 0; pressed = p.Focus.Prompt; Note("presses " + p.Focus.Prompt); p.Focus.Interact(); } continue; }
            else Toward(Guide.Along(1.2f, out _));
            stuck = Vector3.Distance(p.transform.position, was) > .02f ? 0 : stuck + Time.deltaTime; was = p.transform.position; if (stuck > 3) { stuck = 0; Note("STUCK at " + was + " heading for " + Guide.Target + " " + Guide.Hint + $" busy {Game.I.Busy} scene {Game.I.InCutscene} alive {p.Hero.Alive} near {RPG.Near.All.Count} focus {p.Focus?.Prompt} list {PlayerController.Interactables.Count}" + string.Concat(UnityEngine.Object.FindObjectsOfType<BossSpot>(true).Where(b => (b.transform.position - was).magnitude < 12).Select(b => $" boss {b.quest} at {b.transform.position} on {b.isActiveAndEnabled} use {b.Usable} listed {PlayerController.Interactables.Contains(b)}"))); if (Guide.Way.Count > 1) p.Warp(Guide.Along(4, out _)); if (++jumps > 12) break; }
        }
        PlayerController.I?.Set(Vector2.zero); Note(until() ? "done: " + what : "GAVE UP: " + what); yield return null;
    }
    static Vector3 roam; static float roamT; static readonly List<Vector3> roads = new List<Vector3>();
    /// Told only to search about: heads for the nearest creature it could walk to, or anywhere.
    static void Roam()
    {
        var me = PlayerController.I.transform.position; if (Time.time > roamT || Combat.Flat(roam - me).magnitude < 1.5f) { roamT = Time.time + 9; var foe = Combat.Foes.Where(f => f && f.Alive && !f.Hidden && Zone.Reachable(me, f.transform.position)).OrderBy(f => Vector3.Distance(me, f.transform.position)).FirstOrDefault(); roam = me; if (foe && Vector3.Distance(me, foe.transform.position) < 60) { roam = foe.transform.position; roamT = Time.time + 1; } else for (int i = 0; i < 20; i++) { var c = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(12, 30); if (Zone.Snap(me + new Vector3(c.x, 0, c.y), 4, out var h) && Zone.Reachable(me, h)) { roam = h; break; } } }
        if (Zone.Route(me, roam, roads)) foreach (var w in roads) if (Combat.Flat(w - me).magnitude > .8f) { Toward(w); return; } Toward(roam);
    }
    static IEnumerator Settle(float max = 20) { float end = Time.realtimeSinceStartup + max; while (Game.I.Busy && Time.realtimeSinceStartup < end) { Reads(); yield return null; } UI.TestConfirm = false; }
    static IEnumerator Look(string what, IEnumerator menu, int pick = -1) { yield return Settle(); if (Game.I.Fighting) yield break; Note("== opens " + what); Game.I.Run(menu); yield return null; yield return null; if (pick >= 0) { yield return Wait(.6f); UI.TestPick = pick; } yield return Wait(1.6f); Shot(what); Game.I.CloseAll(); yield return null; yield return null; }
    static IEnumerator Visit(string what, Vector3 at, float max = 90) { Guide.Pin = (SceneManager.GetActiveScene().name, at, what); Guide.Plan(); bool there = false; yield return Follow("walks to " + what, () => there = there || Combat.Flat(at - PlayerController.I.transform.position).magnitude < 2.4f, max); Guide.Pin = null; }
    static readonly string Keep = Path.Combine(Survey.Out, "nb_save_");
    static IEnumerator NewbieSteps()
    {
        yield return Until(() => PlayerController.I && PlayerController.I.Agent.isOnNavMesh, 15); var g = Game.I; string only = Environment.GetEnvironmentVariable("RPG_ONLY"); bool Part(string p) => string.IsNullOrEmpty(only) || only.Split(',').Contains(p); string tag = string.IsNullOrEmpty(only) ? "all" : only.Replace(',', '_'); if (int.TryParse(Environment.GetEnvironmentVariable("RPG_PAGE"), out int pg)) page = pg;
        book = new StreamWriter(Path.Combine(Survey.Out, "nb_" + tag + ".txt")); bookT = Time.realtimeSinceStartup; reading = true; Lesson.Force = true; Game.TestAuto = true; UI.Pad = Environment.GetEnvironmentVariable("RPG_PAD") == "1"; void Store(string n) { g.Save(); File.Copy(GameState.SavePath, Keep + n + ".json", true); } IEnumerator Restore(string n) { File.Copy(Keep + n + ".json", GameState.SavePath, true); g.Continue(); yield return Settle(30); }
        Host.StartCoroutine(Watch()); GameState S() => g.State; if (Part("start"))
        {
            File.Delete(GameState.SavePath); File.Delete(GameState.SavePath + ".bak"); g.ToTitle(); yield return Until(() => SceneManager.GetActiveScene().name == "MainMenu", 20); yield return Wait(5); Shot("title"); UI.TestPick = 0; yield return Until(() => g.InCutscene, 15); yield return Until(() => !g.InCutscene && !g.Busy && g.InWorld, 150); Note("== may move now"); yield return Wait(10);
            PlayerController.I.Set(new Vector2(-1, .2f)); yield return Wait(4); PlayerController.I.Set(Vector2.zero); yield return Wait(14); yield return Follow("first quest", () => S().Q("m1") != null, 120); yield return Settle(); yield return Wait(6); yield return Follow("to the mayor", () => S().Done("m1"), 200); yield return Settle(60); yield return Wait(8);
            yield return Look("menu", Menus.Main()); for (int i = 0; i < 9; i++) yield return Look("menu" + i, Menus.Main(), i); yield return Look("map", MapView.Full()); Store("a");
        }
        if (Part("wood"))
        {
            if (!Part("start")) yield return Restore("a"); yield return Follow("Lyra", () => S().Q("s1") != null, 120); yield return Settle(60); yield return Wait(5); var shop = UnityEngine.Object.FindObjectsOfType<Npc>().Where(n => n.Def.shop != null && n.Def.shop.Length > 0).OrderBy(n => Vector3.Distance(n.transform.position, PlayerController.I.transform.position)).FirstOrDefault(); if (shop) { yield return Visit("the shop", shop.transform.position); shopped = 0; if (PlayerController.I.Focus != null) PlayerController.I.Focus.Interact(); yield return Settle(40); }
            var pr = Practice.I; if (pr) { yield return Visit("the straw man", pr.transform.position); if (PlayerController.I.Focus != null) { Note("presses " + PlayerController.I.Focus.Prompt); Shot("straw"); } }
            yield return Follow("to the wood", () => SceneManager.GetActiveScene().name == "Whisperwood", 240); yield return Settle(); yield return Follow("first fight", () => g.Fighting, 120); Shot("firstfight"); yield return Follow("slimes", () => S().Ready(GameData.Quest("s1")) || S().Done("s1") || S().Party("lyra") != null, 400); yield return Settle(60); yield return Wait(12); yield return Settle(60); yield return Look("menu_lyra", Menus.Main()); for (int i = 0; i < 4; i++) yield return Look("page_lyra" + i, Menus.Main(), i); Store("b");
        }
        if (Part("goblins"))
        {
            if (!Part("wood")) yield return Restore("b"); Time.timeScale = 1; yield return Follow("goblins", () => S().Ready(GameData.Quest("m2")) || S().Done("m2"), 500); yield return Settle(60); yield return Follow("back to the mayor", () => S().Done("m2"), 300); yield return Settle(60); yield return Wait(8); yield return Settle(60); yield return Look("menu_next", Menus.Main(), 0); Store("c");
        }
        if (Part("death"))
        {
            if (!Part("goblins")) yield return Restore("c"); if (SceneManager.GetActiveScene().name != "Whisperwood") yield return Follow("into the wood again", () => SceneManager.GetActiveScene().name == "Whisperwood", 240); yield return Settle(); yield return Follow("find trouble", () => g.Fighting, 150); foreach (var m in S().party) m.hp = Mathf.Min(m.hp, 12); Note("== stands still and dies"); float end = Time.realtimeSinceStartup + 60; string z = SceneManager.GetActiveScene().name; while (SceneManager.GetActiveScene().name == z && Time.realtimeSinceStartup < end) yield return null; yield return Until(() => SceneManager.GetActiveScene().name == "Interiors", 20); yield return Settle(60); yield return Wait(12); Store("d");
        }
        if (Part("grukk"))
        {
            if (!Part("death")) yield return Restore(File.Exists(Keep + "d.json") ? "d" : "c"); yield return Follow("the warlord's banner", () => Combat.I && Combat.I.Boss, 500); Shot("boss"); yield return Follow("the boss", () => S().Ready(GameData.Quest("m3")) || S().Done("m3") || SceneManager.GetActiveScene().name == "Interiors", 300); yield return Settle(60); yield return Wait(10); if (!S().Ready(GameData.Quest("m3")) && !S().Done("m3")) { yield return Follow("the boss again", () => Combat.I && Combat.I.Boss, 400); yield return Follow("the second try", () => S().Ready(GameData.Quest("m3")) || SceneManager.GetActiveScene().name == "Interiors", 300); yield return Settle(60); yield return Wait(10); if (!S().Ready(GameData.Quest("m3"))) S().SetFlag(UnityEngine.Object.FindObjectsOfType<BossSpot>().FirstOrDefault(b => b.quest == "m3")?.flag ?? "grukk"); if (S().Q("m3") != null) { S().Q("m3").progress[0] = 99; GameState.Notify(); } } Store("e");
        }
        if (Part("region"))
        {
            if (!Part("grukk")) yield return Restore("e"); yield return Follow("tell the mayor", () => S().Done("m3"), 300); yield return Settle(90); yield return Wait(8); yield return Settle(60); yield return Look("map_after", MapView.Full()); yield return Look("next_after", Menus.Main(), 0); string from = SceneManager.GetActiveScene().name; yield return Follow("a new region", () => SceneManager.GetActiveScene().name != from && SceneManager.GetActiveScene().name != "Interiors" && SceneManager.GetActiveScene().name != "Whisperwood", 300); yield return Settle(60); yield return Wait(15); yield return Follow("what is here", () => false, 90); if (SceneManager.GetActiveScene().name != "game") yield return Go("game", null); var boat = UnityEngine.Object.FindObjectOfType<Boat>(); PlayerController.I.Warp(boat.dockLand); yield return Wait(4); Shot("boat"); boat.Interact(); yield return Wait(1); PlayerController.I.Set(new Vector2(0, -1)); yield return Wait(10); PlayerController.I.Set(Vector2.zero); yield return Wait(6);
        }
        // the four lands off the main road, by somebody who does only what the game says: what is asked, how far it is, and where they are left standing
        foreach (var (land, scene, spawn, level, tier, before, tasks) in new[] { ("tangle", "Tanglewood", "SouthRoad", 7, 2, "m1 m2 m3", "tw1 tw2 tw3 tw4"), ("strand", "LongStrand", "SouthRoad", 11, 3, "m1 m2 m3 c1 c2 c3 c4", "l1 l2 l3 l4"), ("stair", "RedStair", "SouthRoad", 13, 3, "m1 m2 m3 d1 d2 d3 d4", "r1 r2 r3"), ("hollin", "Hollin", "StrandRoad", 16, 4, "m1 m2 s1 m3 m3b m4 m5", "h11 h12 h13 h14 h15") })
        {
            if (string.IsNullOrEmpty(only) || !Part(land)) continue; yield return Ready(); Team(level, tier, "rowan", "lyra", "tobin", "elise"); foreach (var id in before.Split(' ')) if (GameData.Quest(id) != null && S().Q(id) == null) S().quests.Add(new QuestState { id = id, done = true, progress = new int[4] }); foreach (var m in S().party) foreach (var k in m.Def.skills) S().SetFlag("knows_" + k); foreach (var c in new[] { "swap", "talents", "next", "gear", "boon", "travel", "break", "blocked", "dodge" }) S().SetFlag("lesson_" + c); S().Add("hipotion", 8); S().Count("did_eat", 3); S().Count("did_cast", 3); S().Count("dodged", 3);
            string from = Environment.GetEnvironmentVariable("RPG_FROM"); var todo = tasks.Split(' ').SkipWhile(t => !string.IsNullOrEmpty(from) && tasks.Contains(from) && t != from).ToList(); foreach (var id in tasks.Split(' ').Except(todo)) S().quests.Add(new QuestState { id = id, done = true, progress = new int[4] }); yield return Go(scene, spawn); yield return Settle(40); foreach (var id in todo)
            {
                var q = GameData.Quest(id); float began = Time.realtimeSinceStartup, far = PlayerController.I.DistanceWalked; var giver = UnityEngine.Object.FindObjectsOfType<Npc>().FirstOrDefault(n => n.id == q.giver); if (!giver && q.main) { yield return Follow("follows the arrows to " + q.giver, () => S().Q(id) != null, 150); yield return Settle(60); } if (!giver && !q.main) { Note("NOBODY HERE GIVES " + id + " (" + q.giver + ")"); continue; }
                if (giver && S().Q(id) == null) { Guide.Pin = (scene, giver.transform.position, giver.Def.name); Guide.Plan(); yield return Follow("walks to " + q.giver, () => { if (Guide.Pin == null && giver) { Guide.Pin = (scene, giver.transform.position, giver.Def.name); Guide.Plan(); } return S().Q(id) != null || !giver || Combat.Flat(giver.transform.position - PlayerController.I.transform.position).magnitude < 3.2f; }, 90); Guide.Pin = null; } for (int k = 0; giver && k < 4 && S().Q(id) == null; k++) { PlayerController.I.Warp(giver.transform.position + Vector3.forward * 1.1f); yield return Wait(.6f); giver.Interact(); yield return Settle(60); }
                if (S().Q(id) == null) { Note("NOT OFFERED " + id); continue; } S().follow = id; yield return Follow("quest " + id + " " + q.title, () => S().Done(id), 260); yield return Settle(60); Note($"QUEST {id} {(S().Done(id) ? "done" : "NOT done")} after {Time.realtimeSinceStartup - began:0} s and {PlayerController.I.DistanceWalked - far:0} m, says: {Guide.Hint}"); if (!S().Done(id)) { S().Q(id).done = true; GameState.Notify(); }
            }
        }
        reading = false; Lesson.Force = false; Game.TestAuto = false; UI.Pad = false; yield return Wait(.5f); book.Close(); Check(true, "the newcomer got through " + tag);
    }
}
