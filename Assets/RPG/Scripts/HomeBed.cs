using System.Collections;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Rowan's own bed. It costs nothing, and it can be used at any time of the day.
    public class HomeBed : MonoBehaviour, IInteractable
    {
        public string Prompt => "Lie down in your own bed"; public Vector3 Position => transform.position; public bool Usable => Game.I != null && !Game.I.Fighting; void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public void Interact() => Game.I.Run(Lie());
        IEnumerator Lie() { bool day = DayNight.Hour >= 6 && DayNight.Hour < 17; yield return UI.Choose(new[] { new Option(day ? "Sleep until evening" : "Sleep until morning"), new Option("Not yet") }, new Rect(1090, 620, 600, 130)); if (UI.Choice == 0) yield return Sleep(day ? 20 : 7); }
        /// Whoever falls, anywhere in the country, is brought home and wakes here. It costs nothing: a light was left on.
        public static IEnumerator Wake()
        {
            var g = Game.I; foreach (var m in g.State.party) m.Restore(); g.State.Pass(Mathf.Repeat(8 - g.State.hour, 24)); yield return UI.Fade(1, .6f); yield return g.Bring("Interiors", "HollinDoor"); yield return UI.Fade(0, .8f); yield return UI.Say("Gran", SpriteBank.Face("Old-F-001"), new[] { "There you are. Somebody saw the light and brought you up the hill. They wouldn't take anything for it. They took some soup." });
        }
        public static IEnumerator Sleep(float until)
        {
            var s = Game.I.State; yield return UI.Fade(1, .8f); s.Pass(Mathf.Repeat(until - s.hour, 24)); s.Stamp("rest"); foreach (var m in s.party) m.Restore(); foreach (var f in Combat.Foes.ToList()) if (f) Destroy(f.gameObject); Sound.Play("quest", .4f); yield return new WaitForSecondsRealtime(.7f); GameState.Notify(); yield return UI.Fade(0, .8f);
            UI.Toast(until < 12 ? "Somebody has put another blanket on you." : "It smells of soup. It always smells of soup.", "t_save");
        }
    }
}
