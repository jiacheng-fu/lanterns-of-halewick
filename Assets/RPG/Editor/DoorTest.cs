using System; using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using RPG; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.AI; using UnityEngine.SceneManagement;
/// Goes in and out of every building in every scene. RPG_ONLY=scene,scene for some of them, RPG_TAG=name to keep pictures by day and by night under that name.
public static partial class PlayTest
{
    public static void Doors() { SessionState.SetString("rpgdoors", "yes"); EditorSceneManager.OpenScene("Assets/Scenes/game.unity"); EditorUtility.audioMasterMute = true; EditorApplication.EnterPlaymode(); }
    [InitializeOnLoadMethod] static void DoorHook() => EditorApplication.playModeStateChanged += s => { if (s != PlayModeStateChange.EnteredPlayMode || SessionState.GetString("rpgdoors", "") == "") return; SessionState.SetString("rpgdoors", ""); Application.logMessageReceived += (m, st, t) => { if (t == LogType.Exception || t == LogType.Error) { fails.Add(m); Debug.Log("[RPG] FAIL Exception " + m + " " + st.Replace('\n', '|')); } }; Host.StartCoroutine(DoorGuard()); };
    static IEnumerator DoorGuard()
    {
        if (File.Exists(GameState.SavePath)) { saveBackup = GameState.SavePath + ".testbackup"; File.Copy(GameState.SavePath, saveBackup, true); } AudioListener.volume = 0; float t0 = Time.realtimeSinceStartup; bool done = false; Host.StartCoroutine(Flag(Host.StartCoroutine(DoorSteps()), () => done = true)); yield return Until(() => done, 900); if (!done) Check(false, "test finished in time");
        if (saveBackup != null) { File.Copy(saveBackup, GameState.SavePath, true); File.Delete(saveBackup); } else if (File.Exists(GameState.SavePath)) File.Delete(GameState.SavePath); File.Delete(GameState.SavePath + ".bak"); Debug.Log($"[RPG] DONE doors: {fails.Count} failures, {Time.realtimeSinceStartup - t0:0}s"); EditorApplication.Exit(fails.Count == 0 ? 0 : 2);
    }
    /// Which way out of the house this door looks: the wall right behind it is the nearest one.
    static Vector3 Faces(Vector3 p, out string house)
    { float best = 9; var way = Vector3.zero; house = "?"; for (int i = 0; i < 24; i++) { var d = Quaternion.Euler(0, i * 15, 0) * Vector3.forward; if (Physics.Raycast(p + Vector3.up * 1.3f, d, out var h, 5, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && h.distance < best - .02f && !(h.collider is TerrainCollider)) { best = h.distance; way = new Vector3(h.normal.x, 0, h.normal.z).normalized; house = Veil.Root(h.transform).name; } } return way; }
    /// What stands between the lens and a place on the ground, leaving out what has faded.
    static string Hidden(Vector3 at)
    { var c = Camera.main.transform.position; var gone = new HashSet<Transform>(Veil.Active.Where(v => v.hide).Select(v => v.root)); return string.Join("+", Physics.RaycastAll(c, at + Vector3.up * .15f - c, (at - c).magnitude - .5f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore).Select(h => Veil.Root(h.transform)).Where(t => !gone.Contains(t) && !t.name.StartsWith("Keep") && !t.name.StartsWith("Far ")).Select(t => t.name).Distinct()); }
    static void Hush() { foreach (var l in Lair.Every.ToArray()) l.enabled = false; foreach (var e in UnityEngine.Object.FindObjectsOfType<EncounterArea>()) e.enabled = false; Combat.I.Clear(); }

    /// Points of the picture that the light on the ground changes: the same view is drawn with it and without it.
    static int Lit(DoorMark m, Vector3 at, out float share)
    {
        var c = Camera.main; var r = m.GetComponent<MeshRenderer>(); bool was = r.enabled; const int W = 960, H = 540; var rt = new RenderTexture(W, H, 24); var a = new Texture2D(W, H, TextureFormat.RGB24, false); var b = new Texture2D(W, H, TextureFormat.RGB24, false); c.targetTexture = rt; r.enabled = false; c.Render(); foreach (var t in new[] { a, b }) { r.enabled = t == b; c.Render(); RenderTexture.active = rt; t.ReadPixels(new Rect(0, 0, W, H), 0, 0); } RenderTexture.active = null;
        var pa = a.GetPixels32(); var pb = b.GetPixels32(); int n = 0, on = 0, of = 0; for (int i = 0; i < pa.Length; i++) if (Mathf.Abs(pa[i].r - pb[i].r) + Mathf.Abs(pa[i].g - pb[i].g) + Mathf.Abs(pa[i].b - pb[i].b) > 24) n++;
        for (int i = 0; i < 48; i++) { var v = c.WorldToViewportPoint(at + Quaternion.Euler(0, i * 7.5f, 0) * Vector3.forward * .8f); int x = (int)(v.x * W), y = (int)(v.y * H); if (x < 1 || y < 1 || x > W - 2 || y > H - 2) continue; of++; int k = y * W + x; if (Mathf.Abs(pa[k].r - pb[k].r) + Mathf.Abs(pa[k].g - pb[k].g) + Mathf.Abs(pa[k].b - pb[k].b) > 24) on++; }
        share = of == 0 ? 0 : on / (float)of; c.targetTexture = null; r.enabled = was; UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(a); UnityEngine.Object.Destroy(b); return n;
    }
    /// Really walks there, the way a player would with the keys.
    static IEnumerator Stroll(Vector3 to, float near, float max)
    {
        var way = new List<Vector3>(); float t0 = Time.realtimeSinceStartup; string scene = SceneManager.GetActiveScene().name; while (SceneManager.GetActiveScene().name == scene && !Game.I.Busy && PlayerController.I && Combat.Flat(PlayerController.I.transform.position - to).magnitude > near && Time.realtimeSinceStartup - t0 < max)
        { var p = PlayerController.I; Zone.Route(p.transform.position, to, way); var next = way.FirstOrDefault(w => Combat.Flat(w - p.transform.position).magnitude > .3f); if (next == default) next = to; var d = Combat.Flat(next - p.transform.position).normalized; var f = Combat.Flat(Camera.main.transform.forward).normalized; var r = Combat.Flat(Camera.main.transform.right).normalized; p.TestInput = new Vector2(Vector3.Dot(d, r), Vector3.Dot(d, f)); yield return null; } if (PlayerController.I) PlayerController.I.TestInput = Vector2.zero;
    }
    static bool Grounded(Vector3 at) => Physics.Raycast(at + Vector3.up * 1.2f, Vector3.down, out var h, 3, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && Mathf.Abs(h.point.y - at.y) < .12f;

    static IEnumerator DoorSteps()
    {
        yield return Ready(); var g = Game.I; string only = Environment.GetEnvironmentVariable("RPG_ONLY"), tag = Environment.GetEnvironmentVariable("RPG_TAG"); bool looks = tag != null && tag.StartsWith("before"); Team(12, 3, "rowan", "lyra"); int all = 0; var hinted = 0; Lesson.Quiet = true;
        foreach (var scene in Zones.Where(z => z != "Interiors" && (string.IsNullOrEmpty(only) || only.Split(',').Contains(z))))
        {
            yield return Go(scene, null); Hush(); var home = PlayerController.I.transform.position; var boat = UnityEngine.Object.FindObjectOfType<Boat>(); var isle = boat ? boat.isleLand : home; var list = UnityEngine.Object.FindObjectsOfType<Door>().Where(d => d.scene == "Interiors" || d.label.StartsWith("Enter")).OrderBy(d => d.spawn).Select(d => (d.spawn, d.transform.position, d.label)).ToList(); Check(UnityEngine.Object.FindObjectsOfType<DoorMark>().Length == list.Count, $"{scene}: {list.Count} doors and as many lights, none on boats or roads");
            foreach (var (spawn, at, label) in list)
            {
                all++; string who = scene + " " + label; if (SceneManager.GetActiveScene().name != scene) { yield return Go(scene, null); } Hush(); var p = PlayerController.I; var face = Faces(at, out var house); float turn = Vector3.Angle(face, Vector3.forward); var way = new List<Vector3>(); bool walk = Zone.Route(home, at, way) || Zone.Route(isle, at, way); Check(walk, who + ": can be walked to"); var from = at; float left = 6; for (int i = way.Count - 1; i > 0 && left > 0; i--) { float l = Vector3.Distance(way[i], way[i - 1]); from = Vector3.Lerp(way[i], way[i - 1], l < .01f ? 0 : Mathf.Min(1, left / l)); left -= l; }
                var door = UnityEngine.Object.FindObjectsOfType<Door>().First(d => d.spawn == spawn); var m = door.GetComponentInChildren<DoorMark>();
                g.State.hour = 13; p.Warp(from); yield return Wait(1.6f); string far = Hidden(at); if (tag != null) Snap($"door_{tag}_{scene}_{spawn}_day.jpg"); float s0 = 0, s1 = 0; int n0 = looks ? 0 : Lit(m, m.transform.position, out s0); g.State.hour = 23; yield return Wait(.4f); if (tag != null) Snap($"door_{tag}_{scene}_{spawn}_night.jpg"); int n1 = looks ? 0 : Lit(m, m.transform.position, out s1); g.State.hour = 13;
                if (!looks)
                {
                    Check(m && Grounded(m.transform.position) && Combat.Flat(m.transform.position - at).magnitude < .1f, who + ": the light lies on the ground where the door is used"); Check(m.Shown && !m.Picked, who + ": it shows from 6 m away"); Check(s0 > .43f && s1 > .43f, $"{who}: seen from there by day ({n0} points, {s0:P0} of the ring) and by night ({n1}, {s1:P0}), hidden by [{far}]");
                    yield return Stroll(at, .5f, 14); Check(Combat.Flat(p.transform.position - at).magnitude < 1, $"{who}: walked onto it, {Combat.Flat(p.transform.position - at).magnitude:0.0} m off"); yield return Wait(.4f);
                }
                else p.Warp(at); yield return Wait(1.4f); if (tag != null) Snap($"door_{tag}_{scene}_{spawn}_at.jpg"); string close = Hidden(at);
                var near = PlayerController.Interactables.Where(c => c.Usable && !(c is Door q && q.spawn == spawn)).OrderBy(c => Vector3.Distance(c.Position, at)).FirstOrDefault(); float gap = near != null ? Vector3.Distance(near.Position, at) : 99;
                Debug.Log($"[RPG] DOOR {scene} {spawn} at {at} house {house} turned {turn:0} walk {walk} from 6 m hidden by [{far}] close [{close}] pitch {Camera.main.transform.eulerAngles.x:0} prompt '{p.Focus?.Prompt}' next thing {near?.Prompt} {gap:0.0} m"); if (looks) continue;
                Check(gap > 1.5f || near is Npc || near is Animal, $"{who}: room round it, the next thing is {near?.Prompt} at {gap:0.0} m"); foreach (var c in Physics.OverlapSphere(at + Vector3.up * .9f, .5f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore).Where(c => !(c is TerrainCollider) && !c.GetComponentInParent<NavMeshAgent>())) Check(false, $"{who}: {Veil.Root(c.transform).name} stands in the light");
                for (int i = 0; i < 8 && !ReferenceEquals(p.Focus, door); i++) { RPG.Near.TestStep = 1; yield return null; yield return null; } yield return Wait(.5f); Check(ReferenceEquals(p.Focus, door) && m.Picked, who + ": it is brighter when the button would use it"); int n2 = Lit(m, m.transform.position, out float s2); if (n2 <= 300) Snap($"doorlost_{scene}_{spawn}.jpg"); Check(n2 > 300, $"{who}: still seen with the hero in it ({n2} points, {s2:P0})");
                // the same door, shut
                door.needs = "m5"; door.locked = "Shut until the lamp is lit."; yield return Wait(.3f); Check(m.Shut && p.Focus.Prompt.Contains("Shut until") && p.Focus.Prompt.StartsWith(char.ToUpper(label[6]) + label.Substring(7)), $"{who}: when locked it says so: {p.Focus.Prompt}"); if (tag != null) Snap($"door_{tag}_{scene}_{spawn}_shut.jpg"); door.Interact(); yield return null; Check(g.Busy && SceneManager.GetActiveScene().name == scene, who + ": and does not open"); yield return Press(); door.needs = null; yield return Wait(.2f);
                door.Interact(); yield return Until(() => SceneManager.GetActiveScene().name == "Interiors" && !g.Busy, 25); yield return Wait(1); p = PlayerController.I; var room = Place.At(p.transform.position); string name = label.Substring(6), title = room ? room.title : "nowhere"; Check(room && title.ToLower().Split(' ').Intersect(name.ToLower().Split(' ')).Any(w => w.Length > 3), $"{who}: leads into {title}");
                var exit = Portal.all.OrderBy(x => (x.transform.position - p.transform.position).sqrMagnitude).First(); var em = exit.GetComponentInChildren<DoorMark>(); Check(em && em.Shown && Grounded(em.transform.position), who + ": the way out has the same light"); int n3 = Lit(em, em.transform.position, out float s3); Check(s3 > .5f, $"{who}: seen from inside ({n3} points, {s3:P0})"); if (tag != null) Snap($"door_{tag}_{scene}_{spawn}_in.jpg");
                yield return Stroll(exit.transform.position, .2f, 12); yield return Until(() => SceneManager.GetActiveScene().name == scene && !g.Busy, 25); yield return Wait(.3f); Check(SceneManager.GetActiveScene().name == scene && Combat.Flat(PlayerController.I.transform.position - at).magnitude < 2, $"{who}: and leads back to the same door ({SceneManager.GetActiveScene().name} {PlayerController.I.transform.position} from {at})");
                if (hinted++ == 0) { Lesson.Force = true; yield return Wait(.6f); Lesson.Force = false; Check(g.State.Flag("lesson_doors"), "the first light is explained in one line"); if (tag != null) Snap($"door_{tag}_hint.jpg"); }
            }
            if (!looks && list.Count > 0) { var ms = DoorMark.All.ToList(); Check(ms.Count(x => x.Shown) <= 4, $"{scene}: {ms.Count(x => x.Shown)} of {ms.Count} lights are on at once"); }
        }
        Debug.Log($"[RPG] {all} doors");
    }
}
