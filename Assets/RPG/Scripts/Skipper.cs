using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// Leaving a story scene early takes a held key, so a stray press never throws a scene away. A small ring shows it filling.
    public static class Skipper
    {
        static RectTransform box; static CanvasGroup g; static Image ring; static TMP_Text key, text; static float held, shown; static int frame; static bool answer; public static bool TestHold; public static float Held => held;
        public static bool Now { get { if (frame != Time.frameCount) { frame = Time.frameCount; answer = Look(); } return answer; } }
        static bool Down => TestHold || Input.GetKey(KeyCode.Escape) || Pads.Held(KeyCode.JoystickButton1);
        static bool Look()
        {
            if (Comfort.Skip.Value == 1) return Input.GetKeyDown(KeyCode.Escape) || Pads.Down(KeyCode.JoystickButton1); if (Input.anyKeyDown || TestHold) shown = Time.unscaledTime + 2.6f; held = Down ? held + Time.unscaledDeltaTime / .75f : Mathf.MoveTowards(held, 0, Time.unscaledDeltaTime * 3); Draw(); if (held < 1) return false; held = 0; shown = 0; return true;
        }
        static void Draw()
        {
            if (!box)
            {
                box = UI.Node("Skip", UI.Top.parent); box.anchorMin = box.anchorMax = box.pivot = Vector2.one; box.anchoredPosition = new Vector2(-40, -34); box.sizeDelta = new Vector2(230, 60); g = box.gameObject.AddComponent<CanvasGroup>(); g.blocksRaycasts = false; g.alpha = 0; box.gameObject.AddComponent<Fades>().group = g;
                UI.Block(box, new Rect(0, 0, 60, 60), new Color(0, 0, 0, .55f), "disc"); ring = UI.Block(box, new Rect(0, 0, 60, 60), new Color(1, .84f, .5f), "disc"); ring.type = Image.Type.Filled; ring.fillMethod = Image.FillMethod.Radial360; ring.fillOrigin = 2; ring.fillAmount = 0; UI.Block(box, new Rect(6, 6, 48, 48), new Color(.1f, .08f, .08f, 1), "disc"); key = UI.Label(box, "", 20, new Rect(0, 16, 60, 30), TextAlignmentOptions.Center, UI.Gold); text = UI.Label(box, "Hold to skip", 24, new Rect(72, 12, 170, 38)); UI.Shadow(text);
            }
            key.text = UI.K("Esc", "B"); key.enableWordWrapping = false; ring.fillAmount = held; box.GetComponent<Fades>().until = Mathf.Max(shown, held > 0 ? Time.unscaledTime + .3f : 0);
        }
        /// Fades by itself, so the hint never outlives the scene it belongs to.
        class Fades : MonoBehaviour { public CanvasGroup group; public float until; int quiet; void Update() { group.alpha = Mathf.MoveTowards(group.alpha, Time.unscaledTime < until && Game.I && (Game.I.InCutscene || Time.frameCount - frame < 3) ? 1 : 0, Time.unscaledDeltaTime * 5); } }
    }
}
