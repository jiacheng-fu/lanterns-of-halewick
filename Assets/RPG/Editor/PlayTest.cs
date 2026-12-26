using System; using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.AI; using UnityEngine.SceneManagement;
/// Plays the real game without a window and checks the things that used to be broken.
public static class PlayTest
{
    static MonoBehaviour host; static MonoBehaviour Host { get { if (!host) { var o = new GameObject("Test host"); UnityEngine.Object.DontDestroyOnLoad(o); host = o.AddComponent<UnityEngine.UI.LayoutElement>(); } return host; } }
    static readonly List<string> fails = new List<string>(); static string saveBackup;
    static void Check(bool ok, string what) { Debug.Log($"[RPG] {(ok ? "PASS" : "FAIL")} {what}"); if (!ok) fails.Add(what); }
    /// Whole main story plus fleeing, losing and hand-driven battles. The party is over-levelled so it finishes quickly; Balance() covers difficulty.
    public static void Story() { SessionState.SetBool("rpgstory", true); Run(); }
    static IEnumerator Fight(float max) { yield return Until(() => Game.I.Fighting, 15); for (float t = Time.realtimeSinceStartup; Game.I.Busy && Time.realtimeSinceStartup - t < max;) { UI.TestConfirm = true; yield return null; yield return null; } UI.TestConfirm = false; if (Game.I.Busy) Debug.Log("[RPG] still fighting: " + Game.I.Battle.Status); Check(!Game.I.Busy, "battle finishes"); }
    static IEnumerator Go(string scene, string at) { Game.I.Travel(scene, at); yield return Until(() => SceneManager.GetActiveScene().name == scene && !Game.I.Busy, 20); yield return null; }
    static IEnumerator Boss(string quest, bool auto)
    {
        var g = Game.I; yield return Go("Whisperwood", "TownSpawn"); var b = UnityEngine.Object.FindObjectsOfType<BossSpot>().First(x => x.quest == quest); Check(b.Usable, b.speaker + " is waiting"); Check(UnityEngine.Object.FindObjectsOfType<BossSpot>().Count(x => x.Usable && Vector3.Distance(x.transform.position, b.transform.position) < 5) == 1, "only one boss stands there");
        foreach (var m in g.State.party) m.Restore(); g.Battle.AutoPlay = auto; NavMesh.SamplePosition(b.transform.position + Vector3.back * 2, out var h, 4, NavMesh.AllAreas); PlayerController.I.Warp(h.position); Battle.TestSpeed = 8; b.Interact(); for (float t = Time.realtimeSinceStartup; !g.Fighting && Time.realtimeSinceStartup - t < 15;) { UI.TestConfirm = true; yield return null; yield return null; }
        float began = Time.realtimeSinceStartup; yield return Fight(90); Battle.TestSpeed = 1; Debug.Log($"[RPG] {b.speaker} took {Time.realtimeSinceStartup - began:0}s: {g.Battle.Status}"); Check(g.Battle.Won && !b.Usable, b.speaker + " is defeated and stays gone"); Check(g.State.Ready(GameData.Quest(quest)), quest + " ready to hand in"); yield return Go("game", "GateSpawn");
    }
    static IEnumerator StorySteps()
    {
        yield return Until(() => PlayerController.I != null && PlayerController.I.Agent.isOnNavMesh, 10); yield return null; var g = Game.I; g.State = GameState.NewGame();
        // lose with the menus: a level 1 hero against a boss
        g.State.gold = 100; g.State.party[0].hp = 1; g.Battle.AutoPlay = false; g.StartBattle(new[] { "demon" }, null); yield return Fight(40); Check(!g.Battle.Won && g.InWorld && g.State.gold == 80 && g.State.party[0].hp == g.State.party[0].MaxHp, "defeat sends you to the inn for a fifth of your gold"); Check(Vector3.Distance(PlayerController.I.transform.position, GameObject.Find("InnSpawn").transform.position) < 2, "you wake at the inn");
        // flee
        foreach (var id in new[] { "lyra", "tobin", "elise" }) g.State.party.Add(Member.Create(id, 1)); foreach (var m in g.State.party) { m.GainXp(400000); m.weapon = m.id == "rowan" ? "sword3" : m.id == "lyra" ? "staff3" : m.id == "tobin" ? "bow3" : "mace3"; m.armor = "armor3"; m.Restore(); }
        g.StartBattle(new[] { "slime" }, null); yield return Until(() => g.Fighting, 15); for (float t = Time.realtimeSinceStartup; g.Busy && Time.realtimeSinceStartup - t < 30;) { UI.TestPick = 4; yield return new WaitForSecondsRealtime(.1f); } UI.TestPick = -1; UI.TestConfirm = false; Check(!g.Busy && g.Battle.Fled && g.InWorld, "you can flee");
        // skill and item through the menus
        g.State.Add("potion"); int potions = g.State.Count("potion"), sp = g.State.party.Sum(m => m.sp); g.State.party[0].hp = 5; g.StartBattle(new[] { "golem" }, null); yield return Until(() => g.Fighting, 15); foreach (var pick in new[] { 1, 0, 0 }) { yield return new WaitForSecondsRealtime(1.6f); UI.TestPick = pick; } yield return new WaitForSecondsRealtime(1.5f); Check(g.State.party.Sum(m => m.sp) < sp, "skills spend SP"); g.CloseAll(); UI.TestPick = -1; UI.TestConfirm = false; yield return UI.Fade(0, .1f); foreach (var m in g.State.party) m.Restore();
        // story
        yield return Go("game", null); yield return TalkTo("edric"); yield return TalkTo("mayor"); if (!g.State.Active("m2")) yield return TalkTo("mayor"); for (int i = 0; i < 4; i++) g.State.Advance(Goal.Kill, "goblin");
        yield return TalkTo("mayor"); Check(g.State.Done("m2") && g.State.Active("m3"), "The Warlord's Banner starts"); yield return TalkTo("guard"); Check(g.State.Active("s6"), "Mossback bounty starts"); yield return Boss("s6", true); yield return TalkTo("guard"); Check(g.State.Done("s6"), "Mossback bounty pays");
        yield return Boss("m3", false); yield return TalkTo("mayor"); Check(g.State.Active("m4"), "The Robed Shadow starts"); yield return TalkTo("priest"); for (int i = 0; i < 6; i++) g.State.Advance(Goal.Kill, "skeleton"); yield return TalkTo("priest"); Check(g.State.Done("s7"), "Laid to Rest completes");
        yield return Boss("m4", true); yield return TalkTo("mayor"); Check(g.State.Active("m5"), "The Red Harvest starts"); yield return Boss("m5", false); yield return TalkTo("mayor"); yield return Until(() => !g.Busy, 10); Check(g.State.Done("m5"), "the story ends");
        foreach (var (who, item, n, q) in new[] { ("cook", "cap", 3, "s4"), ("bram", "net", 1, "s5") }) { yield return TalkTo(who); g.State.Add(item, n); yield return TalkTo(who); Check(g.State.Done(q), q + " completes"); }
    }
    public static void Run() { SessionState.SetBool("rpgtest", true); EditorSceneManager.OpenScene("Assets/Scenes/game.unity"); EditorApplication.EnterPlaymode(); }
    [InitializeOnLoadMethod] static void Hook()
    {
        EditorApplication.playModeStateChanged += s => { if (s == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("rpgtest", false)) { SessionState.SetBool("rpgtest", false); Application.logMessageReceived += (m, st, t) => { if (t == LogType.Exception) { fails.Add(m); Debug.Log("[RPG] FAIL Exception " + m + " " + st.Replace('\n', '|')); } }; Host.StartCoroutine(Guard()); } };
    }
    static IEnumerator Guard()
    {
        if (File.Exists(GameState.SavePath)) { saveBackup = GameState.SavePath + ".testbackup"; File.Copy(GameState.SavePath, saveBackup, true); }
        bool story = SessionState.GetBool("rpgstory", false); SessionState.SetBool("rpgstory", false); var go = Host.StartCoroutine(story ? StorySteps() : Steps()); float t0 = Time.realtimeSinceStartup; bool done = false; Host.StartCoroutine(Flag(go, () => done = true)); while (!done && Time.realtimeSinceStartup - t0 < (story ? 400 : 150)) yield return null; if (!done) Check(false, "test finished in time");
        if (saveBackup != null) { File.Copy(saveBackup, GameState.SavePath, true); File.Delete(saveBackup); } else if (File.Exists(GameState.SavePath)) File.Delete(GameState.SavePath);
        Debug.Log($"[RPG] DONE {fails.Count} failures"); EditorApplication.Exit(fails.Count == 0 ? 0 : 2);
    }
    static IEnumerator Flag(Coroutine c, Action a) { yield return c; a(); }
    static void Snap(string file)
    {   // draw the overlay UI through the game camera so it can be saved to a file
        var cv = Game.I.GetComponentInChildren<Canvas>(); var cam = Camera.main; if (!cam) return; var rt = new RenderTexture(1920, 1080, 24); cam.targetTexture = rt; cv.renderMode = RenderMode.ScreenSpaceCamera; cv.worldCamera = cam; cv.planeDistance = .5f; var pp = cam.GetComponent<UnityEngine.Rendering.PostProcessing.PostProcessLayer>(); if (pp) pp.enabled = file.StartsWith("ui_hud"); Canvas.ForceUpdateCanvases(); cam.Render();
        RenderTexture.active = rt; var t = new Texture2D(1920, 1080, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); File.WriteAllBytes(Path.Combine(Survey.Out, file), t.EncodeToJPG(88)); RenderTexture.active = null; cam.targetTexture = null; if (pp) pp.enabled = true; cv.renderMode = RenderMode.ScreenSpaceOverlay; UnityEngine.Object.Destroy(t); UnityEngine.Object.Destroy(rt);
    }
    static IEnumerator Until(Func<bool> f, float max) { for (float t = Time.realtimeSinceStartup; !f() && Time.realtimeSinceStartup - t < max;) yield return null; }
    static IEnumerator Press(int max = 400) { for (int i = 0; i < max * 8 && Game.I.Busy; i++) { UI.TestConfirm = true; yield return null; yield return null; } UI.TestConfirm = false; }
    static IEnumerator TalkTo(string id, string shot = null)
    {
        var n = UnityEngine.Object.FindObjectsOfType<Npc>().First(x => x.id == id); var p = PlayerController.I; NavMesh.SamplePosition(n.transform.position + Vector3.forward * 1.2f, out var h, 3, NavMesh.AllAreas); p.Warp(h.position); yield return null; n.Interact(); yield return null;
        if (shot != null) { yield return new WaitForSecondsRealtime(1.2f); Snap(shot); } yield return Press(); Check(!Game.I.Busy, "conversation with " + id + " ends");
    }
    static bool InHouse(Vector3 p)
    { foreach (var c in Physics.OverlapSphere(p + Vector3.up, .1f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) if (c.transform.root.name.StartsWith("House")) return true; return false; }

    static IEnumerator Steps()
    {
        yield return Until(() => PlayerController.I != null && PlayerController.I.Agent.isOnNavMesh, 10); yield return null; var g = Game.I; var p = PlayerController.I; Check(g.InWorld && p.Agent.isOnNavMesh, "town loads and player stands on a path"); Snap("ui_hud.jpg");
        Check(NavMesh.SamplePosition(p.transform.position, out _, .6f, NavMesh.AllAreas) && Zone.Reachable(p.transform.position, GameObject.Find("ToForest").transform.position), "you can walk from the dock to the forest gate");

        // people
        var npcs = UnityEngine.Object.FindObjectsOfType<Npc>(); var start = npcs.ToDictionary(n => n, n => n.transform.position); var far = npcs.ToDictionary(n => n, n => 0f); int bad = 0, wet = 0, off = 0, samples = 0; Time.timeScale = 10; float t0 = Time.time;
        while (Time.time - t0 < 150) { foreach (var n in npcs) { samples++; var q = n.transform.position; far[n] = Mathf.Max(far[n], Vector3.Distance(q, start[n])); if (InHouse(q)) bad++; if (q.y < 1) wet++; if (!n.GetComponent<NavMeshAgent>().isOnNavMesh) off++; } yield return null; }
        int walkers = npcs.Count(n => n.wander > 0), moved = npcs.Count(n => n.wander > 0 && far[n] > .8f); Check(bad == 0, $"nobody walks into a house ({samples} position checks, {bad} bad)"); Check(wet == 0 && off == 0, "nobody enters water or leaves the paths"); Check(moved >= walkers * .8f, $"{moved} of {walkers} wanderers actually stroll");

        // player pushes randomly into everything
        g.State = GameState.NewGame(); var starts = new[] { new Vector3(191.5f, 2.2f, 197), new Vector3(208, 4.2f, 163), new Vector3(255, 4.2f, 181), new Vector3(204, 4.2f, 145), new Vector3(190, 4.2f, 110) }; int inWater = 0, inHouse = 0, stuck = 0, legs = 0; UnityEngine.Random.InitState(7);
        foreach (var s in starts) { p.Warp(s); for (int k = 0; k < 14; k++) { var a = p.transform.position; var dir = UnityEngine.Random.insideUnitCircle.normalized; p.TestInput = dir; for (float e = Time.time; Time.time - e < 3;) { if (p.transform.position.y < 1) inWater++; if (InHouse(p.transform.position)) inHouse++; yield return null; } p.TestInput = -dir; for (float e = Time.time; Time.time - e < 1.2f;) yield return null; legs++; if (Vector3.Distance(a, p.transform.position) < .02f) stuck++; yield return Press(20); } }
        p.TestInput = Vector2.zero; Time.timeScale = 1; Check(inWater == 0, "player cannot enter the water"); Check(inHouse == 0, "player cannot enter walls"); Check(stuck == 0, $"player never gets stuck ({legs} random walks, {stuck} stuck)");

        // quests, party
        yield return TalkTo("edric", "ui_dialogue.jpg"); Check(g.State.Active("m1"), "Edric gives the first story quest"); yield return TalkTo("mayor"); Check(g.State.Done("m1") && g.State.Party("rowan").xp + g.State.party[0].level > 1, "Maren completes it and pays out"); if (!g.State.Active("m2")) yield return TalkTo("mayor"); Check(g.State.Active("m2"), "next story quest starts");
        yield return TalkTo("lyra"); for (int i = 0; i < 3; i++) g.State.Advance(Goal.Kill, "slime"); yield return TalkTo("lyra"); Check(g.State.party.Any(m => m.id == "lyra"), "Lyra joins the party");
        yield return TalkTo("elise"); g.State.Add("herb", 3); yield return TalkTo("elise"); Check(g.State.party.Count == 3 && g.State.Count("herb") == 0, "Elise joins and takes the herbs"); yield return TalkTo("tobin"); for (int i = 0; i < 3; i++) g.State.Advance(Goal.Kill, "spider"); yield return TalkTo("tobin"); Check(g.State.party.Count == 4, "Tobin joins the party");

        // shop: open, look, buy first item, leave
        g.State.gold = 500; g.Run(Menus.Shop(GameData.Npcs["grocer"])); yield return null; yield return null; UI.TestConfirm = true; yield return null; yield return null; yield return null; Snap("ui_shop.jpg"); int before = g.State.Count("potion"); UI.TestConfirm = true; yield return null; yield return null; yield return null; Check(g.State.Count("potion") == before + 1 && g.State.gold == 480, "buying takes gold and gives the item"); g.CloseAll(); yield return null;
        g.State.Add("sword2"); var rowan = g.State.party[0]; int atk = rowan.Atk; Check(g.State.Equip(rowan, "sword2") && rowan.Atk == atk + 7 && g.State.Count("sword1") == 1, "equipping swaps weapons and raises attack"); Check(!GameState.CanEquip(rowan, GameData.Items["staff2"]), "members only equip their own weapons");
        g.Run(Menus.Main()); yield return null; yield return null; yield return null; Snap("ui_menu.jpg"); g.CloseAll(); yield return null;

        // battle
        foreach (var m in g.State.party) m.GainXp(400); foreach (var m in g.State.party) m.Restore(); int xp = rowan.level * 10000 + rowan.xp; g.Battle.AutoPlay = false; g.StartBattle(new[] { "goblin", "shaman", "goblin" }, null); yield return new WaitForSecondsRealtime(3.2f); Snap("ui_battle.jpg"); g.Battle.AutoPlay = true; Time.timeScale = 1; for (float t = Time.realtimeSinceStartup; g.Busy && Time.realtimeSinceStartup - t < 45;) { UI.TestConfirm = true; yield return null; yield return null; } UI.TestConfirm = false;
        Check(!g.Busy && g.Battle.Won && rowan.level * 10000 + rowan.xp > xp, "battle can be won and gives XP"); int kills = g.State.Q("m2").progress[0]; Check(kills == 2, $"battle kills count for quests ({kills}/2)");

        // travel, save, load
        g.Travel("Whisperwood", "TownSpawn"); yield return Until(() => SceneManager.GetActiveScene().name == "Whisperwood" && !g.Busy, 20); yield return null; p = PlayerController.I; Check(p && p.Agent.isOnNavMesh && Vector3.Distance(p.transform.position, GameObject.Find("TownSpawn").transform.position) < 1.5f, "travel to the Whisperwood");
        foreach (var o in UnityEngine.Object.FindObjectsOfType<BossSpot>()) Check(Zone.Reachable(p.transform.position, o.transform.position), "path leads to " + o.speaker); foreach (var o in UnityEngine.Object.FindObjectsOfType<Pickup>()) Check(Zone.Reachable(p.transform.position, o.transform.position), "path leads to " + o.flag); Snap("ui_hud_wood.jpg");
        g.Save(); var pos = p.transform.position; int gold = g.State.gold, lv = rowan.level; g.State = GameState.NewGame(); Check(g.Continue(), "save loads"); yield return Until(() => !g.Busy, 20); yield return null; Check(g.State.gold == gold && g.State.party.Count == 4 && g.State.party[0].level == lv && g.State.Active("m2") && Vector3.Distance(PlayerController.I.transform.position, pos) < 1, "loaded game matches the save");
        g.Travel("game", "GateSpawn"); yield return Until(() => SceneManager.GetActiveScene().name == "game" && !g.Busy, 20); yield return new WaitForSecondsRealtime(.3f); Check(Vector3.Distance(PlayerController.I.transform.position, GameObject.Find("GateSpawn").transform.position) < 1.5f, "return to town by the gate");
        g.ToTitle(); yield return Until(() => SceneManager.GetActiveScene().name == "MainMenu", 20); yield return new WaitForSecondsRealtime(1.2f); Snap("ui_title.jpg"); Check(!g.InWorld, "title screen loads");
    }

    /// Plays thousands of fights with simple tactics to check difficulty.
    public static void Balance()
    {
        void Sim(string label, int lv, string[] ids, string[] foes, string[] w, string armor)
        {
            int wins = 0; float left = 0, rounds = 0; const int N = 400; for (int k = 0; k < N; k++)
            {
                var ms = ids.Select(i => Member.Create(i, lv)).ToList(); foreach (var m in ms) { var up = w.FirstOrDefault(x => GameData.Items[x].onlyFor == m.id); if (up != null) m.weapon = up; if (armor != null) m.armor = armor; m.Restore(); }
                var H = ms.Select(Unit.From).ToList(); var F = foes.Select(f => Unit.From(GameData.Enemies[f], f)).ToList(); int potions = 4, r = 0;
                for (; r < 60 && H.Any(h => h.Alive) && F.Any(f => f.Alive); r++)
                {
                    Rules.StartRound(H.Concat(F), r == 0); foreach (var u in Rules.Order(H.Concat(F)))
                    {
                        if (!u.Alive || u.broken > 0 || !H.Any(h => h.Alive) || !F.Any(f => f.Alive)) continue; float R() => UnityEngine.Random.Range(.92f, 1.08f);
                        if (!u.Hero) { bool sp = u.foe.special != null && UnityEngine.Random.value < (u.foe.boss ? .42f : .3f), mg = u.mag > u.atk; var live = H.Where(h => h.Alive).ToList(); if (sp && u.foe.specialAll) foreach (var h in live) Rules.Strike(u, h, u.foe.specialPower * .8f, null, mg, R(), out _, out _); else Rules.Strike(u, live[UnityEngine.Random.Range(0, live.Count)], sp ? u.foe.specialPower : 1, null, mg, R(), out _, out _); continue; }
                        var hurt = H.Where(h => h.Alive).OrderBy(h => (float)h.hp / h.maxHp).First(); if (hurt.hp < hurt.maxHp * .45f) { var heal = u.member.Skills.FirstOrDefault(s => s.heal); if (heal != null && u.member.sp >= heal.cost) { u.member.sp -= heal.cost; hurt.hp = Mathf.Min(hurt.maxHp, hurt.hp + (int)(u.mag * heal.power + 14)); continue; } if (potions-- > 0) { hurt.hp = Mathf.Min(hurt.maxHp, hurt.hp + 60); continue; } }
                        var t = F.Where(f => f.Alive).OrderBy(f => f.hp).First(); var sk = u.member.Skills.Where(s => !s.heal && s.power > 0 && s.cost <= u.member.sp).OrderByDescending(s => s.power * s.hits * (t.foe.weak.Contains(s.element) ? 1.5f : 1)).FirstOrDefault(); int b = t.broken > 0 ? Mathf.Min(3, u.bp) : 0; if (b > 0) { u.bp -= b; u.boosted = true; }
                        if (sk != null) { u.member.sp -= sk.cost; for (int i = 0; i < sk.hits; i++) foreach (var x in sk.target == Target.AllEnemies ? F.Where(f => f.Alive).ToList() : new List<Unit> { t }) if (x.Alive) Rules.Strike(u, x, sk.power * (1 + .75f * b), sk.element, sk.magic, R(), out _, out _); } else for (int i = 0; i <= b && t.Alive; i++) Rules.Strike(u, t, 1, GameData.Items[u.member.weapon].element, false, R(), out _, out _);
                    }
                }
                if (H.Any(h => h.Alive) && !F.Any(f => f.Alive)) wins++; left += H.Sum(h => (float)h.hp) / H.Sum(h => h.maxHp); rounds += r;
            }
            Debug.Log($"[RPG] BAL {label,-26} lv{lv} win {wins * 100 / N}% hp left {left * 100 / N:0}% rounds {rounds / N:0.0}");
        }
        string[] solo = { "rowan" }, duo = { "rowan", "lyra" }, all = { "rowan", "lyra", "tobin", "elise" }, t1 = new string[0], t2 = { "sword2", "staff2", "bow2", "mace2" }, t3 = { "sword3", "staff3", "bow3", "mace3" };
        foreach (var e in GameData.Encounters[0]) Sim("solo " + string.Join("+", e), 1, solo, e, t1, null); foreach (var e in GameData.Encounters[1]) Sim("duo " + string.Join("+", e), 4, duo, e, t1, null); foreach (var e in GameData.Encounters[2]) Sim("all " + string.Join("+", e), 7, all, e, t2, "armor2");
        Sim("BOSS warlord", 6, all, new[] { "goblin", "warlord", "shaman" }, t2, "armor2"); Sim("BOSS golem", 7, all, new[] { "golem" }, t2, "armor2"); Sim("BOSS witch", 9, all, new[] { "cultist", "witch", "cultist" }, t2, "armor3"); Sim("BOSS demon", 11, all, new[] { "demon" }, t3, "armor3");
        foreach (var n in GameData.Npcs.Values) { if (!Resources.Load<Texture2D>("Characters/" + n.sprite)) Debug.Log("[RPG] FAIL missing sprite " + n.sprite); if (!Resources.Load<Texture2D>("Faces/" + n.sprite)) Debug.Log("[RPG] FAIL missing face " + n.sprite); foreach (var i in n.shop ?? new string[0]) if (!GameData.Items.ContainsKey(i)) Debug.Log("[RPG] FAIL shop item " + i); }
        foreach (var e in GameData.Enemies.Values) if (!Resources.Load<Texture2D>("Monsters/" + e.sprite) || !GameData.Items.ContainsKey(e.drop)) Debug.Log("[RPG] FAIL enemy " + e.id); foreach (var q in GameData.Quests) { if (!GameData.Npcs.ContainsKey(q.giver) || !GameData.Npcs.ContainsKey(q.turnIn) || q.items.Any(i => !GameData.Items.ContainsKey(i))) Debug.Log("[RPG] FAIL quest " + q.id); foreach (var o in q.goals) if (!(o.goal == Goal.Kill ? GameData.Enemies.ContainsKey(o.target) : o.goal == Goal.Talk ? GameData.Npcs.ContainsKey(o.target) : GameData.Items.ContainsKey(o.target))) Debug.Log("[RPG] FAIL goal " + q.id); }
        Debug.Log("[RPG] content check finished");
    }
}
