using System; using System.Collections; using System.IO; using System.Linq; using RPG; using UnityEngine; using UnityEngine.SceneManagement;
/// A story begun with an older version goes on in this one: RPG_SAVE is a saved game, opened as it is and then with the hero put down all over every land. Works on the editor's own save, never on the player's.
public static partial class PlayTest
{
    public static void Saves() => Begin("saves");
    static IEnumerator SaveSteps()
    {
        yield return Ready(); var g = Game.I; string file = Environment.GetEnvironmentVariable("RPG_SAVE"); if (string.IsNullOrEmpty(file)) { Check(false, "RPG_SAVE names a saved game"); yield break; } string text = File.ReadAllText(file); Check(!GameState.SavePath.Contains("LocalLow"), "the player's own save is left alone"); int errors = 0; Application.LogCallback hear = (m, t, k) => { if (k == LogType.Exception) errors++; }; Application.logMessageReceived += hear;
        IEnumerator Open(string json, string what)
        {
            g.ToTitle(); yield return Until(() => SceneManager.GetActiveScene().name == "MainMenu", 20); yield return Wait(.3f); Directory.CreateDirectory(Path.GetDirectoryName(GameState.SavePath)); File.WriteAllText(GameState.SavePath, json); var was = JsonUtility.FromJson<GameState>(json); Check(g.Continue(), what + ": it opens"); yield return Until(() => g.InWorld && PlayerController.I && SceneManager.GetActiveScene().name == was.zone, 30); yield return Press(40); yield return Wait(.6f); g.CloseAll();
            var p = PlayerController.I; if (!p) { Check(false, what + ": somebody is there"); yield break; } var at = p.transform.position; var home = g.Zone.defaultSpawn.position; Check(p.Agent.isOnNavMesh && Zone.Reachable(at, home), $"{what}: the hero stands at {at} and can walk away"); Check(g.State.party.Count == was.party.Count && g.State.gold == was.gold && g.State.party[0].level == was.party[0].level, what + ": nothing is lost");
        }
        yield return Open(text, "as it was"); Snap("save_open.jpg"); foreach (var m in g.State.party) Debug.Log($"[RPG] {m.id} level {m.level}, {m.Points} points, {m.weapon} {m.armor}"); for (int i = 0; i < 11; i++) { g.Run(Menus.Main()); yield return null; yield return null; UI.TestPick = i; yield return null; yield return null; yield return null; UI.TestPick = -1; yield return Wait(.2f); if (i == 0) Snap("save_next.jpg"); g.CloseAll(); yield return null; } Check(errors == 0, $"every page of the menu opens ({errors} errors)");
        g.Save(); var back = GameState.Load(); Check(back != null && back.party.Count == g.State.party.Count && back.quests.Count == g.State.quests.Count, "it can be saved again"); UnityEngine.Random.InitState(5);
        foreach (var s in Atlas.I.sheets.Where(s => s.scene != "World")) for (int i = 0; i < 3; i++) { var st = JsonUtility.FromJson<GameState>(text); st.zone = s.scene; st.hasPos = true; st.pos = new Vector3(s.x + s.w * UnityEngine.Random.Range(.1f, .9f), 8, s.z + s.h * UnityEngine.Random.Range(.1f, .9f)); yield return Open(JsonUtility.ToJson(st), $"{s.scene} at {st.pos.x:0} {st.pos.z:0}"); }
        Application.logMessageReceived -= hear; Check(errors == 0, $"no errors in any of it ({errors})");
    }
}
