using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RPG
{
    /// Draws the world smaller than the screen and stretches it to fit, which is what a weak graphics chip needs most. Text and menus are drawn over it at full size, so they stay crisp.
    /// On "Automatic" the size follows the frame rate: down when the game cannot keep up, up again when there is time to spare.
    public class Sharpness : MonoBehaviour
    {
        public static Sharpness I; /// Share of the screen's height the world is drawn at.
        public static float Scale { get; private set; } = 1; /// Tests draw into this instead of the screen.
        public static RenderTexture Onto; public static bool Test;
        Camera screen, world; RawImage sheet; Canvas over; RenderTexture small; CommandBuffer copy; RenderTexture onto; float k = 1, sum, quiet, good, ceiling = 1, ceilingFor, before; int n, slow, helped;
        static bool Off => (Application.isBatchMode || Application.isEditor) && !Test;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot() { if (I) return; var g = new GameObject("Sharpness"); DontDestroyOnLoad(g); I = g.AddComponent<Sharpness>(); }
        void OnEnable() => SceneManager.sceneLoaded += Fresh; void OnDisable() { SceneManager.sceneLoaded -= Fresh; Free(); } void Fresh(Scene s, LoadSceneMode m) { quiet = 3; n = 0; sum = 0; good = 0; slow = 0; }
        /// Settings changed: start again from the size that suits them.
        public static void Reset() { if (!I) return; I.k = 1; I.ceiling = 1; I.ceilingFor = 0; I.quiet = 1.5f; I.n = I.slow = I.helped = 0; I.sum = I.good = 0; }

        /// Without a window nothing is drawn by itself, so tests ask for the last step here.
        public static void Draw() { if (I && I.world && I.screen && I.screen.enabled) I.screen.Render(); }

        static float High => Onto ? Onto.height : Screen.height; static float Wide => Onto ? Onto.width : Screen.width;
        void LateUpdate()
        {
            if (Off) return; float most = Mathf.Min(1, Settings.Lines / High), least = Mathf.Min(most, Settings.LeastLines / High); if (Settings.Scale.Value == 0) Follow(least / most); else { most = Settings.FixedScale; k = 1; } Scale = Mathf.Clamp(most * k, Mathf.Min(least, most), 1);
            var cam = Camera.main; if (cam && cam.targetTexture && cam.targetTexture != small && cam.targetTexture != Onto) { world = null; return; }   // somebody is taking a picture
            if (Scale > .97f || !cam) { if (world && world.targetTexture == small) world.targetTexture = Onto; if (screen) screen.enabled = false; if (over) over.enabled = false; world = null; if (cam && Onto) cam.targetTexture = Onto; if (small) { small.Release(); Destroy(small); small = null; } return; }
            int h = Mathf.Max(180, Mathf.RoundToInt(High * Scale / 2) * 2), w = Mathf.RoundToInt(h * Wide / High / 2) * 2; if (!small || small.width != w || small.height != h || onto != Onto)
            {
                if (cam.targetTexture == small) cam.targetTexture = null; if (small) { small.Release(); Destroy(small); } small = new RenderTexture(w, h, 24, RenderTextureFormat.Default) { name = "World", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; small.Create(); onto = Onto;
                if (!Onto)
                {   // the ordinary way: a sheet under the interface
                    if (!over) { over = new GameObject("World picture").AddComponent<Canvas>(); over.transform.SetParent(transform, false); over.renderMode = RenderMode.ScreenSpaceOverlay; over.sortingOrder = -1000; sheet = new GameObject("Picture").AddComponent<RawImage>(); sheet.transform.SetParent(over.transform, false); var r = sheet.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; sheet.raycastTarget = false; sheet.material = new Material(Resources.Load<Shader>("Shaders/Stretch")); }
                    sheet.texture = small;
                }
                else if (!screen) { screen = new GameObject("Screen").AddComponent<Camera>(); screen.transform.SetParent(transform, false); screen.cullingMask = 0; screen.clearFlags = CameraClearFlags.Nothing; screen.depth = 90; screen.renderingPath = RenderingPath.Forward; screen.useOcclusionCulling = false; screen.allowHDR = screen.allowMSAA = false; copy = new CommandBuffer { name = "World to screen" }; screen.AddCommandBuffer(CameraEvent.AfterEverything, copy); }
                if (Onto) { copy.Clear(); copy.Blit(small, BuiltinRenderTextureType.CameraTarget); screen.targetTexture = Onto; }
            }
            if (cam.targetTexture != small) cam.targetTexture = small; world = cam; if (screen) screen.enabled = Onto; if (over) over.enabled = !Onto;
        }
        /// Watches the frame rate, a second at a time.
        void Follow(float least)
        {
            float dt = Time.unscaledDeltaTime; if (!Application.isFocused && !Test || dt > .4f) { quiet = Mathf.Max(quiet, 1); return; } if ((quiet -= dt) > 0) return; if (ceilingFor > 0 && (ceilingFor -= dt) <= 0) ceiling = 1; sum += dt; n++; if (sum < 1) return;
            float fps = n / sum, want = Settings.Wanted; sum = 0; n = 0; if (fps < want * .88f)
            {
                good = 0; if (++slow < 2) return; slow = 0; if (helped > 0 && fps < before * 1.04f) helped++; else helped = 1; before = fps;   // three steps that change nothing: the graphics chip is not what is slow
                if (k > least + .01f && helped < 4) { ceiling = Mathf.Max(least, k * .93f); ceilingFor = 45; k = Mathf.Max(least, k * (fps < want * .6f ? .75f : .87f)); quiet = .6f; } else Settings.TooSlow(fps);
            }
            else { slow = 0; if (fps > want * .97f && k < ceiling) { if (++good >= 8) { good = 0; helped = 0; k = Mathf.Min(ceiling, k * 1.1f); quiet = .6f; } } else good = 0; }
        }
        void Free() { if (world && world.targetTexture == small) world.targetTexture = null; if (small) { small.Release(); Destroy(small); } copy?.Release(); }
    }
}
