using UnityEngine;

namespace RPG
{
    /// A light somebody has to light again: Una's candle in the chapel window, and the lamp on the north head.
    public class StrandCandle : MonoBehaviour
    {
        public string quest = "l3"; public GameObject flame; void OnEnable() => GameState.Changed += Refresh; void OnDisable() => GameState.Changed -= Refresh; void Start() => Refresh();
        void Refresh() { if (flame) flame.SetActive(Game.I != null && Game.I.State.Done(quest)); }
    }
}
