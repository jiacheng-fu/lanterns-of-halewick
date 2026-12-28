using System.Linq;
using System.Collections;
using System.IO;
using UnityEngine;

namespace RPG
{
    /// Checks a finished build: "Lanterns of Halewick.exe" -batchmode -selftest FOLDER. Does nothing in normal play.
    public class SelfTest : MonoBehaviour
    {
        static string folder; int errors;
        /// Silent from before the first scene, so checking a build never makes a sound.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Hush() { if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-selftest") >= 0) { AudioListener.volume = 0; AudioListener.pause = true; } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-selftest"); if (i < 0 || i + 1 >= a.Length) return;
            folder = a[i + 1]; var g = new GameObject("Self test"); DontDestroyOnLoad(g); g.AddComponent<SelfTest>(); Lesson.Quiet = true;
        }
        IEnumerator Start()
        {
            AudioListener.volume = 0; Application.logMessageReceived += (m, s, t) => { if (t == LogType.Exception || t == LogType.Error) errors++; };
            yield return new WaitForSecondsRealtime(2); Shot("exe_title.png"); Game.I.State = GameState.NewGame(); Game.I.CloseAll();
            if (!Shader.Find("RPG/Ghost") || !Shader.Find("RPG/Vanish")) { errors++; Debug.Log("[RPG] build FAIL: a fading shader is missing"); }
            foreach (var z in new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Suncleft", "Fenmere" }.Concat(Land.All.Select(l => l.Id)).Append("Interiors"))
            {
                float t0 = Time.realtimeSinceStartup; Game.I.Travel(z, null); while (Time.realtimeSinceStartup - t0 < 25 && (Game.I.Busy || !Game.I.InWorld || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != z)) yield return null; float load = Time.realtimeSinceStartup - t0;
                yield return new WaitForSecondsRealtime(2); int f0 = Time.frameCount; float t1 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(3); float ms = (Time.realtimeSinceStartup - t1) * 1000 / Mathf.Max(1, Time.frameCount - f0); bool ok = Game.I.InWorld && Game.I.State.zone == z && PlayerController.I && PlayerController.I.Agent.isOnNavMesh; if (!ok) errors++;
                Debug.Log($"[RPG] build zone {z}: {(ok ? "PASS" : "FAIL")} loaded in {load:0.0}s, {ms:0.0} ms a frame, map={(z == "Interiors" || Atlas.Art(z) ? "yes" : "MISSING")}"); Shot("exe_" + z + ".png");
            }
            Debug.Log($"[RPG] build self test finished, {errors} errors"); Application.Quit(errors);
        }
        static void Shot(string file)
        {
            var cam = Camera.main; if (!cam) return; var cv = Game.I.GetComponentInChildren<Canvas>(); var rt = new RenderTexture(1600, 900, 24);
            cv.renderMode = RenderMode.ScreenSpaceCamera; cv.worldCamera = cam; cv.planeDistance = .5f; cam.targetTexture = rt; Canvas.ForceUpdateCanvases(); cam.Render(); RenderTexture.active = rt;
            var t = new Texture2D(1600, 900, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); File.WriteAllBytes(Path.Combine(folder, file), t.EncodeToPNG());
            RenderTexture.active = null; cam.targetTexture = null; cv.renderMode = RenderMode.ScreenSpaceOverlay;
        }
    }
}
