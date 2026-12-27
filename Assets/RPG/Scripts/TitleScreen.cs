using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// Title menu over a live night-time harbour. The camera drifts slowly.
    public class TitleScreen : MonoBehaviour
    {
        public Transform cam, look; Vector3 home;
        void LateUpdate() { if (!cam) return; if (home == default) home = cam.position; float t = Time.time * .12f; cam.position = home + cam.right * Mathf.Sin(t) * 2.2f + Vector3.up * Mathf.Sin(t * .7f) * .5f; if (look) cam.rotation = Quaternion.LookRotation(look.position - cam.position); }
        IEnumerator Start()
        {
            UI.ClearToasts(); Sound.Music("title"); Sound.Ambience("waves"); var pg = UI.Page("Title"); var shade = UI.Block(pg, new Rect(-700, -300, 1900, 1700), new Color(.02f, .03f, .08f, .88f), "fade_right"); var v = UI.Block(pg, new Rect(-320, -110, 2560, 1300), new Color(1, 1, 1, .7f), "vignette");
            var t = Resources.Load<Texture2D>("logo"); Image logo = null; if (t) logo = UI.Picture(pg, Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one / 2), new Rect(130, 30, 600, 600)); UI.Label(pg, "A game by Brian Fu", 28, new Rect(130, 978, 900, 44), TMPro.TextAlignmentOptions.TopLeft, UI.Gold); UI.Label(pg, $"Version {Application.version}    Art and music credits are in the credits and CREDITS.txt", 20, new Rect(130, 1020, 900, 40), TMPro.TextAlignmentOptions.TopLeft, new Color(1, 1, 1, .5f));
            StartCoroutine(UI.Fade(0, 1.2f)); int at = GameState.HasSave ? 1 : 0; if (logo) for (float e = 0; e < 1; e += Time.unscaledDeltaTime) { logo.color = new Color(1, 1, 1, e); logo.rectTransform.anchoredPosition = new Vector2(130, -30 - 24 * (1 - e) * (1 - e)); if (UI.Confirm) break; yield return null; } if (logo) logo.color = Color.white;
            while (true)
            {
                var s = GameState.HasSave ? GameState.Load() : null; string when = s != null ? $"Lv {s.party[0].level}   {(int)(s.playTime / 3600)}:{(int)(s.playTime / 60) % 60:00}" : null; yield return UI.Choose(new[] { new Option("New game"), new Option("Continue", when, s != null), new Option("Settings"), new Option("Credits"), new Option("Quit") }, new Rect(150, 640, 560, 330), false, null, null, at, pg, null, true); if (!pg) yield break; at = UI.Choice;
                if (at == 0 && s != null) { yield return UI.Choose(new[] { new Option("Go back"), new Option("Start over") }, new Rect(610, 420, 700, 220), true, null, "Your old game will be replaced once the new one saves.", 0, pg); if (UI.Choice != 1) continue; at = 0; }
                if (at == 0) { Game.I.NewGame(); break; } if (at == 1) { if (Game.I.Continue()) break; UI.Toast("That save could not be read."); continue; }
                if (at == 2) { pg.gameObject.SetActive(false); yield return Menus.SettingsPage(false); if (!pg) yield break; pg.gameObject.SetActive(true); continue; } if (at == 3) { yield return UI.Fade(1, .6f); yield return Cutscene.Credits(); yield return UI.Fade(0, .6f); continue; } if (at == 4) Application.Quit(); yield return null;
            }
            for (float e = 0; e < .8f; e += Time.unscaledDeltaTime) yield return null; if (pg) Destroy(pg.gameObject);
        }
    }
}
