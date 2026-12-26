using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    public class TitleScreen : MonoBehaviour
    {
        public AudioClip music;
        IEnumerator Start()
        {
            if (music) { var a = gameObject.AddComponent<AudioSource>(); a.clip = music; a.loop = true; a.volume = .3f; a.Play(); }
            UI.ClearToasts(); var pg = UI.Page("Title"); var bg = UI.Node("Back", pg); bg.anchorMin = bg.anchorMax = new Vector2(.5f, .5f); bg.sizeDelta = new Vector2(2560, 1440);
            var raw = bg.gameObject.AddComponent<RawImage>(); raw.texture = Resources.Load<Texture2D>("title"); raw.color = raw.texture ? new Color(.8f, .8f, .85f) : new Color(.08f, .1f, .16f);
            var t = Resources.Load<Texture2D>("logo"); if (t) UI.Picture(pg, Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one / 2), new Rect(660, 60, 600, 600));
            UI.Label(pg, "Art credits: see CREDITS.txt", 20, new Rect(40, 1030, 800, 40), TMPro.TextAlignmentOptions.BottomLeft, new Color(1, 1, 1, .6f));
            yield return UI.Fade(0, .5f);
            while (true)
            {
                yield return UI.Choose(new[] { new Option("New game"), new Option("Continue", null, GameState.HasSave), new Option("Quit") }, new Rect(760, 720, 400, 190), false, null, null, GameState.HasSave ? 1 : 0, pg);
                if (UI.Choice == 0) { Game.I.NewGame(); break; }
                if (UI.Choice == 1) { if (Game.I.Continue()) break; UI.Toast("That save could not be read."); continue; }
                Application.Quit(); yield return null;
            }
            yield return UI.Fade(1); if (pg) Destroy(pg.gameObject);
        }
    }
}
