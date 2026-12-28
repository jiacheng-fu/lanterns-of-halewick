using UnityEngine;

namespace RPG
{
    /// Saint Ambry's altar: the rent of Skepley is two candles, and somebody has to light them.
    public class TangleAltar : MonoBehaviour, IInteractable
    {
        public const string Lit = "tw_rent", Paid = "rentpaid"; bool busy; static GameState S => Game.I.State;
        public string Prompt => "Light the two candles"; public Vector3 Position => transform.position; public bool Usable => !busy && Game.I != null && S.Active("tw3") && S.Flag("crabtree") && !S.Flag(Lit) && !Game.I.Fighting;
        void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() => PlayerController.Interactables.Remove(this);
        public void Interact() => Game.I.Run(Light());
        System.Collections.IEnumerator Light()
        {
            busy = true; yield return UI.Say(null, null, new[] { "There are two hollows in the wax, a little deeper than the rest. Two winters. You set the candles in them." }); S.SetFlag(Lit); S.Remove("rent"); S.Add(Paid); GameState.Notify(); Sound.Play("spell", .6f, 0, 1.2f); Combat.Burst(transform.position + Vector3.up * .8f, UI.Gold, 22, 2.4f, .16f);
            yield return new WaitForSecondsRealtime(.9f); yield return UI.Say(null, null, new[] { "They catch at once, both of them, and burn very straight. Somewhere behind you, something that has been counting for two hundred years stops counting." }); busy = false;
        }
    }
}
