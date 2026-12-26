using System.Collections;
using System.IO;
using UnityEngine;

namespace RPG
{
    /// Checks a finished build: "Lanterns of Halewick.exe" -batchmode -selftest FOLDER. Does nothing in normal play.
    public class SelfTest : MonoBehaviour
    {
        static string folder; int errors;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-selftest"); if (i < 0 || i + 1 >= a.Length) return;
            folder = a[i + 1]; var g = new GameObject("Self test"); DontDestroyOnLoad(g); g.AddComponent<SelfTest>();
        }
        IEnumerator Start()
        {
            AudioListener.volume = 0; Application.logMessageReceived += (m, s, t) => { if (t == LogType.Exception || t == LogType.Error) errors++; };
            yield return new WaitForSecondsRealtime(2); Shot("exe_title.png"); Game.I.State = GameState.NewGame(); Game.I.CloseAll();
            foreach (var z in new[] { "game", "Whisperwood", "Greenhollow", "Saltcove", "Frostpeak", "Interiors" })
            {
                Game.I.Travel(z, null); yield return new WaitForSecondsRealtime(8);
                Debug.Log($"[RPG] build zone {z}: loaded={Game.I.InWorld} onPath={PlayerController.I && PlayerController.I.Agent.isOnNavMesh}"); Shot("exe_" + z + ".png");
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
