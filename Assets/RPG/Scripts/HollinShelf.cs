using System.Collections;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// The shelf by Gran's hearth. What came back from the moor stands on it, and she will tell you about any of it.
    public class HollinShelf : MonoBehaviour, IInteractable
    {
        public Renderer[] things; public string Prompt => "Look along the shelf"; public Vector3 Position => transform.position; public bool Usable => Game.I != null && Any; static bool Any => Kept.Any(k => Game.I.State.Flag(k.flag));
        void OnEnable() { PlayerController.Interactables.Add(this); GameState.Changed += Show; } void Start() => Show(); void OnDisable() { PlayerController.Interactables.Remove(this); GameState.Changed -= Show; } void Show() { if (Game.I == null) return; for (int i = 0; i < things.Length && i < Kept.Length; i++) if (things[i]) things[i].enabled = Game.I.State.Flag(Kept[i].flag); }
        /// What stands there, the post that gave it back, and what Gran says.
        public static readonly (string flag, string icon, string name, string say)[] Kept =
        {
            ("hl_path", "bone", "A small shoe", "You lost the other one in the gorse, the day you learned to run. You didn't cry until you saw me looking."), ("hl_bench", "sword1", "A pocket knife", "Your grandfather's. He cut our letters in that bench with it, and he made the A like a tent. I'd stopped saying his name, love. I hadn't got it any more. It's Anders. It's Anders!"),
            ("hl_row", "w_nut", "Seven acorn cups", "One for each stone. You always hid behind the fourth. I always looked there last."), ("hl_law", "stew", "The big ladle", "Nineteen people in this room, the night the roofs came off. I put water in the soup till it was mostly weather. Nobody said a word."),
            ("hl_larder", "coldwick", "A very old lantern", "My first watch. I was seventeen, and I sang all night so I wouldn't fall asleep. I've never told anybody that. Well. I'd told myself."), ("hl_barrow", "w_berry", "A black ribbon", "The day we carried him up. I don't mind having it back. You'd think I would."), ("boss_douter", "bread", "Half a biscuit", "Less than half. You'd had most of it on the way up. Don't touch it. It's the best thing in the house."),
        };
        public void Interact() => Game.I.Run(Talk());
        IEnumerator Talk()
        {
            var have = Kept.Where(k => Game.I.State.Flag(k.flag)).ToArray(); var o = have.Select(k => new Option(k.name)).Append(new Option("Leave it be")).ToArray(); yield return UI.Choose(o, new Rect(1090, 760 - o.Length * 64, 600, o.Length * 64)); if (UI.Choice < 0 || UI.Choice >= have.Length) yield break; yield return UI.Say("Gran", SpriteBank.Face("Old-F-001"), new[] { have[UI.Choice].say });
        }
    }
}
