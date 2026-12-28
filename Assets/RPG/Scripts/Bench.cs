using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

namespace RPG
{
    /// Times a finished build: "Lanterns of Halewick.exe" -batchmode -bench FOLDER [-width 1920 -height 1080 -rain -ablate -scenes game,Saltcove -shots]. Does nothing in normal play.
    /// One dot of every picture is read back, so the time from one picture to the next covers the scripts, the processor and the graphics chip together.
    public class Bench : MonoBehaviour
    {
        static string folder; static string[] args; int w = 1920, h = 1080; readonly List<string> lines = new List<string>(); Texture2D dot; RenderTexture rt;
        static string Arg(string n, string or = null) { int i = System.Array.IndexOf(args, n); return i >= 0 && i + 1 < args.Length ? args[i + 1] : or; } static bool Has(string n) => System.Array.IndexOf(args, n) >= 0;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Hush() { args = System.Environment.GetCommandLineArgs(); if (Has("-bench")) { AudioListener.volume = 0; AudioListener.pause = true; } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { folder = Arg("-bench"); if (folder == null) return; var g = new GameObject("Bench"); DontDestroyOnLoad(g); g.AddComponent<Bench>(); Lesson.Quiet = true; }
        void Say(string s) { lines.Add(s); Debug.Log("[RPG] BENCH " + s); File.WriteAllLines(Path.Combine(folder, "bench.txt"), lines); }

        ProfilerRecorder draws, tris, casters, passes, garbage, memory, gfx; static ProfilerRecorder Rec(ProfilerCategory c, string n) => ProfilerRecorder.StartNew(c, n);
        readonly System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch(); float Frame(Camera cam) { cam.Render(); Sharpness.Draw(); var was = RenderTexture.active; RenderTexture.active = rt; dot.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = was; float t = (float)watch.Elapsed.TotalMilliseconds; watch.Restart(); return t; }
        /// The middle of so many pictures, in milliseconds.
        IEnumerator Time_(Camera cam, int warm, int n) { for (int i = 0; i < warm; i++) { Frame(cam); yield return null; } var l = new List<float>(); for (int i = 0; i < n; i++) { l.Add(Frame(cam)); yield return null; } l.Sort(); ms = l[l.Count / 4];   /* the quicker part: other programs only ever make a picture slower */ high = l[Mathf.Min(l.Count - 1, l.Count * 9 / 10)]; }
        float ms, high;
        void Shot(string file, Camera cam) { Sharpness.Draw(); RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); File.WriteAllBytes(Path.Combine(folder, file), t.EncodeToJPG(88)); RenderTexture.active = null; Destroy(t); }

        IEnumerator Start()
        {
            w = int.Parse(Arg("-width", "1920")); h = int.Parse(Arg("-height", "1080")); dot = new Texture2D(1, 1, TextureFormat.RGB24, false); rt = new RenderTexture(w, h, 24); AudioListener.volume = 0;
            Say($"{SystemInfo.graphicsDeviceName} | {SystemInfo.graphicsDeviceType} | {SystemInfo.graphicsMemorySize} MB | {SystemInfo.processorType} | {w}x{h}");
            draws = Rec(ProfilerCategory.Render, "Draw Calls Count"); tris = Rec(ProfilerCategory.Render, "Triangles Count"); casters = Rec(ProfilerCategory.Render, "Shadow Casters Count"); passes = Rec(ProfilerCategory.Render, "SetPass Calls Count"); garbage = Rec(ProfilerCategory.Memory, "GC Allocated In Frame"); memory = Rec(ProfilerCategory.Memory, "System Used Memory"); gfx = Rec(ProfilerCategory.Memory, "Gfx Used Memory");
            if (Has("-window")) { yield return Window(); yield break; } yield return new WaitForSecondsRealtime(1); foreach (var e in Settings.All) e.Pretend(e.normal); Settings.Quality.Pretend(int.Parse(Arg("-quality", "3"))); Settings.Vsync.Pretend(0); Settings.Apply(); Application.targetFrameRate = -1; Game.I.State = GameState.NewGame(); Game.I.CloseAll(); if (Has("-rain")) Shower.Force = 1; var all = new List<float>();
            foreach (var z in Arg("-scenes", "game,Whisperwood,Greenhollow,Saltcove,Frostpeak,Suncleft,Fenmere,Interiors").Split(','))
            {
                float t0 = Time.realtimeSinceStartup; Game.I.Travel(z, null); while (Time.realtimeSinceStartup - t0 < 40 && (Game.I.Busy || !Game.I.InWorld || SceneManager.GetActiveScene().name != z)) yield return null; float load = Time.realtimeSinceStartup - t0; yield return new WaitForSecondsRealtime(1.5f);
                var cam = Camera.main; var me = PlayerController.I; Game.I.State.hour = 11; Sharpness.Test = true; Sharpness.Onto = rt; cam.targetTexture = rt; if (Has("-scale")) Settings.Scale.Pretend(int.Parse(Arg("-scale"))); yield return null; yield return null; foreach (var l in Lair.Every.ToArray()) l.enabled = false;
                // the processor's own work with nothing drawn
                int mask = cam.cullingMask; cam.cullingMask = 0; var post = cam.GetComponent<PostProcessLayer>(); post.enabled = false; var idle = new List<float>(); long gc = 0; for (int i = 0; i < 60; i++) { yield return null; idle.Add(Time.unscaledDeltaTime * 1000); gc += garbage.LastValue; } cam.cullingMask = mask; post.enabled = true; idle.Sort(); Say($"{z}: loaded in {load:0.0} s, scripts {idle[30]:0.00} ms (slow ones {idle[54]:0.0}), {gc / 60} bytes of garbage a frame, memory {memory.LastValue >> 20} MB, pictures {gfx.LastValue >> 20} MB, {FindObjectsOfType<Light>().Count(l => l.enabled)} lights, {FindObjectsOfType<Renderer>().Length} renderers");
                var spots = new List<(string n, Vector3 at)> { ("start", me.transform.position) }; if (z != "Interiors") { foreach (var a in Attraction.All.OfType<Waylight>()) spots.Add((a.title, a.transform.position)); foreach (var p in FindObjectsOfType<Place>()) spots.Add((p.title, p.transform.position)); } else foreach (var d in FindObjectsOfType<Door>()) spots.Add((d.name, d.transform.position));
                float worst = 0, sum = 0; int count = 0; string where = ""; Vector3 bad = me.transform.position; foreach (var (n, at) in spots.Take(16))
                {
                    if (!Zone.Snap(at + Vector3.forward * 1.5f, 6, out var on)) continue; me.Warp(on); CameraRig.I.Snap(); yield return null; yield return null; yield return Time_(cam, 3, 12); all.Add(ms); sum += ms; count++; if (Has("-shots")) Shot($"{z}_{n.Replace(' ', '_')}_q{Settings.Quality.Value}.jpg", cam); if (ms > worst) { worst = ms; where = n; bad = on; }
                }
                me.Warp(bad); CameraRig.I.Snap(); yield return null; yield return Time_(cam, 5, 30); Say($"{z}: mean {sum / Mathf.Max(1, count):0.0} ms, worst {ms:0.0} ms at {where} (slow tenth {high:0.0}) drawn at {Sharpness.Scale * 100:0}%; {draws.LastValue} draws, {passes.LastValue} passes, {tris.LastValue / 1000}k triangles, {casters.LastValue} casters");
                if (Has("-ablate")) yield return Ablate(cam, z); if (Has("-minds")) yield return Minds(cam, z);
                if (z == "game" || z == "Whisperwood")
                {
                    if (z == "game") Zone.Snap(new Vector3(120, 8, 200), 60, out bad); Game.I.State.hour = 21; yield return null; yield return Time_(cam, 5, 20); Say($"{z}: at night {ms:0.0} ms"); Game.I.State.hour = 11;
                    for (int i = 0; i < 8; i++) { var f = Combat.Spawn(i % 3 == 0 ? "shaman" : "goblin", me.transform.position + Quaternion.Euler(0, i * 45, 0) * Vector3.forward * 5, null); if (f) f.Rouse(); } Combat.Bot = true; foreach (var m in Game.I.State.party) m.Restore();
                    yield return new WaitForSecondsRealtime(1.5f); idle.Clear(); for (int i = 0; i < 90; i++) { yield return null; idle.Add(Time.unscaledDeltaTime * 1000); } idle.Sort(); yield return Time_(cam, 3, 40); if (Has("-shots")) Shot($"{z}_fight_q{Settings.Quality.Value}.jpg", cam); Say($"{z}: a fight with eight foes {ms:0.0} ms (slow tenth {high:0.0}), scripts {idle[45]:0.00} ms (slow ones {idle[81]:0.0})"); Combat.Bot = false; Combat.I.Clear();
                }
                cam.targetTexture = null; Sharpness.Onto = null; Sharpness.Test = false;
            }
            all.Sort(); if (all.Count > 0) Say($"ALL {all.Count} places: middle {all[all.Count / 2]:0.0} ms, slowest {all[all.Count - 1]:0.0} ms"); Application.Quit(0);
        }

        /// The real thing in a real window, for the last step to the screen and the automatic size. Only for a test build with a name of its own.
        IEnumerator Window()
        {
            Application.runInBackground = true; foreach (var e in Settings.All) e.Pretend(e.normal); Settings.Auto.Pretend(0); Settings.Fullscreen.Pretend(0); Settings.Vsync.Pretend(0); Sharpness.Test = true; yield return new WaitForSecondsRealtime(2); Shut("title"); Game.I.State = GameState.NewGame(); Game.I.CloseAll(); Game.I.Travel("game", null); yield return new WaitForSecondsRealtime(5); if (Zone.Snap(new Vector3(212, 4.2f, 171), 6, out var on)) { PlayerController.I.Warp(on); CameraRig.I.Snap(); }
            for (int q = 0; q < 4; q++) { Settings.Quality.Pretend(q); Settings.Apply(); for (int s = 0; s < 4; s++) { int f = Time.frameCount; float t = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(4); Say($"window {Screen.width}x{Screen.height} {Settings.Quality.Text}: {(Time.frameCount - f) / (Time.realtimeSinceStartup - t):0} pictures a second at {Sharpness.Scale * 100:0}%"); } yield return new WaitForEndOfFrame(); Shut("window" + q); }
            Application.Quit(0);
        }
        void Shut(string n) { var t = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Path.Combine(folder, n + ".jpg"), t.EncodeToJPG(90)); Destroy(t); }

        /// What each kind of script costs, with nothing drawn.
        IEnumerator Minds(Camera cam, string z)
        {
            int mask = cam.cullingMask; cam.cullingMask = 0; var l = new List<float>(); IEnumerator Run(int n) { l.Clear(); for (int i = 0; i < n; i++) { yield return null; l.Add(Time.unscaledDeltaTime * 1000); } l.Sort(); ms = l.Take(l.Count * 3 / 4).Average(); } yield return Run(400); float full = ms; var o = new List<(float, string)>();
            foreach (var g in FindObjectsOfType<MonoBehaviour>().Where(b => b.enabled && b != this).GroupBy(b => b.GetType()).ToList()) { var on = g.ToList(); if (g.Key.GetMethod("Update", (System.Reflection.BindingFlags)52) == null && g.Key.GetMethod("LateUpdate", (System.Reflection.BindingFlags)52) == null) continue; try { on.ForEach(b => b.enabled = false); } catch { } yield return Run(160); o.Add((full - ms, $"{g.Key.Name} x{on.Count}")); try { on.ForEach(b => { if (b) b.enabled = true; }); } catch { } yield return null; }
            var agents = FindObjectsOfType<UnityEngine.AI.NavMeshAgent>().Where(a => a.enabled).ToList(); Say($"{z}: {agents.Count} walkers, {FindObjectsOfType<Rigidbody>().Length} bodies, {FindObjectsOfType<Collider>().Length} colliders, {FindObjectsOfType<ParticleSystem>().Length} particle systems, {FindObjectsOfType<Animator>().Length} animators, textures {Texture.currentTextureMemory >> 20} MB (all sizes {Texture.totalTextureMemory >> 20} MB)");
            Say($"{z}: scripts {full:0.00} ms, of which " + string.Join(", ", o.OrderByDescending(x => x.Item1).Take(16).Select(x => $"{x.Item2} {x.Item1:0.00}"))); cam.cullingMask = mask;
        }

        /// Takes one thing away at a time, to see what it costs.
        IEnumerator Ablate(Camera cam, string z)
        {
            yield return Time_(cam, 5, 20); float full = ms; var layer = cam.GetComponent<PostProcessLayer>(); var p = FindObjectOfType<PostProcessVolume>()?.profile; var o = new List<string>(); void Note(string n) => o.Add($"{n} {full - ms:+0.0;-0.0}");
            IEnumerator Try(string n, System.Action off, System.Action on) { off(); yield return null; yield return Time_(cam, 4, 16); Note(n); on(); yield return null; }
            void Fx<T>(bool on) where T : PostProcessEffectSettings { if (p && p.TryGetSettings<T>(out var s)) s.enabled.value = on; }
            float d = QualitySettings.shadowDistance; yield return Try("shadows", () => QualitySettings.shadowDistance = 0, () => QualitySettings.shadowDistance = d); int c = QualitySettings.shadowCascades; yield return Try("cascades to 1", () => QualitySettings.shadowCascades = 1, () => QualitySettings.shadowCascades = c); var r = QualitySettings.shadowResolution; yield return Try("shadow map low", () => QualitySettings.shadowResolution = ShadowResolution.Low, () => QualitySettings.shadowResolution = r);
            if (layer) yield return Try("all post", () => layer.enabled = false, () => layer.enabled = true); yield return Try("blur", () => Fx<DepthOfField>(false), () => Fx<DepthOfField>(true)); yield return Try("bloom", () => Fx<Bloom>(false), () => Fx<Bloom>(true)); yield return Try("occlusion", () => Fx<AmbientOcclusion>(false), () => Fx<AmbientOcclusion>(true));
            if (layer) { var aa = layer.antialiasingMode; yield return Try("antialiasing", () => layer.antialiasingMode = PostProcessLayer.Antialiasing.None, () => layer.antialiasingMode = aa); }
            var ls = FindObjectsOfType<Light>().Where(l => l.enabled && l.type != LightType.Directional).ToList(); yield return Try($"{ls.Count} lamps", () => ls.ForEach(l => l.enabled = false), () => ls.ForEach(l => l.enabled = true)); var sh = ls.Where(l => l.shadows != LightShadows.None).ToDictionary(l => l, l => l.shadows); yield return Try($"{sh.Count} lamp shadows", () => { foreach (var l in sh.Keys) l.shadows = LightShadows.None; }, () => { foreach (var k in sh) k.Key.shadows = k.Value; });
            var cv = Game.I.GetComponentInChildren<Canvas>(); yield return Try("interface (minus is its cost)", () => { cv.renderMode = RenderMode.ScreenSpaceCamera; cv.worldCamera = cam; cv.planeDistance = .5f; }, () => cv.renderMode = RenderMode.ScreenSpaceOverlay); var ter = FindObjectsOfType<Terrain>(); yield return Try("land", () => { foreach (var t in ter) t.enabled = false; }, () => { foreach (var t in ter) t.enabled = true; }); yield return Try("grass", () => { foreach (var t in ter) t.drawTreesAndFoliage = false; }, () => { foreach (var t in ter) t.drawTreesAndFoliage = true; });
            foreach (var g in FindObjectsOfType<Renderer>().Where(x => x.enabled && x.sharedMaterial).GroupBy(x => x.sharedMaterial.shader.name).ToList()) { var rs = g.ToList(); yield return Try($"[{g.Key} {rs.Count}]", () => rs.ForEach(x => { if (x) x.enabled = false; }), () => rs.ForEach(x => { if (x) x.enabled = true; })); }
            int was = Settings.Scale.Value; foreach (int k in new[] { 4, 3, 2, 1 }) yield return Try(Settings.Scale.show(k) + " size", () => Settings.Scale.Pretend(k), () => Settings.Scale.Pretend(was));
            Say($"{z}: saved in ms of {full:0.0}: " + string.Join(", ", o));
        }
    }
}
