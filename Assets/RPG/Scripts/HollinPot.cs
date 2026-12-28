using System.Collections;
using UnityEngine;

namespace RPG
{
    /// Two small things that stay useful: the soup on Gran's fire, and the bees, who like to be told the news. Each works once a day.
    public class HollinPot : MonoBehaviour, IInteractable
    {
        public bool bees; string Key => bees ? "hollinbees" : "hollinpot"; public string Prompt => bees ? "Tell the bees" : Game.I != null && Game.I.State != null && !Game.I.State.Fresh(Key, 20) ? "Look in the pot" : "Have some soup"; public Vector3 Position => transform.position; public bool Usable => Game.I != null && !Game.I.Fighting && (bees || Game.I.State.Done("h11")); void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public void Interact() => Game.I.Run(bees ? Tell() : Eat());
        IEnumerator Eat()
        {
            var s = Game.I.State; if (!s.Fresh(Key, 20)) { yield return UI.Say(null, null, new[] { "You have had yours. It will be ready again tomorrow. It is always ready again tomorrow." }); yield break; } s.Stamp(Key); foreach (var m in s.party) m.Restore(); s.Bless("vigour", "meal", 900); s.Add("stew", 2); Sound.Play("heal", .8f); GameState.Notify(); UI.Toast("Everybody is well, and your wounds will close by themselves for a while.", "stew"); yield return UI.Say(null, null, new[] { "Fish soup. She fills two more bowls for the road without asking." });
        }
        IEnumerator Tell()
        {
            var s = Game.I.State; yield return UI.Say("The bee wall", null, new[] { "You have to tell the bees everything that happens, or they leave. Everybody on the moor knows that." }); if (!s.Fresh(Key, 20)) { yield return UI.Say(null, null, new[] { "They have heard today's. They are still talking about it." }); yield break; }
            yield return UI.Choose(new[] { new Option("Tell them where you've been", "you learn more"), new Option("Tell them who you fought", "you hit harder"), new Option("Tell them what you found", "better finds"), new Option("Say good morning and go") }, new Rect(1090, 520, 640, 256)); int k = UI.Choice; if (k < 0 || k > 2) yield break; s.Stamp(Key); s.Bless(new[] { "wisdom", "might", "fortune" }[k], "shrine", 1200); Sound.Play("buff", .7f); GameState.Notify(); yield return UI.Say(null, null, new[] { new[] { "The hum goes up a little at the part with the boat, and down again when you are home.", "They go very quiet, and then all start at once. It sounds like clapping.", "One of them walks round your thumb twice, and flies off to tell the others." }[k] });
        }
    }
}
