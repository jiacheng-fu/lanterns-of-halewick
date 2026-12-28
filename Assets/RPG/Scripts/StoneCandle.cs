using UnityEngine;

namespace RPG
{
    /// The candle on the old hearth: it stands there from the day it is lit until its work is done.
    public class StoneCandle : MonoBehaviour
    {
        public GameObject show; public string from = "h13", until = "h14"; public bool Hold; float next; public void Now() { if (show) show.SetActive(true); next = 9; }
        void Update() { if ((next -= Time.unscaledDeltaTime) > 0 || !Game.I || !show) return; next = .5f; var s = Game.I.State; bool on = !Hold && s.Done(from) && !s.Done(until); if (show.activeSelf != on) show.SetActive(on); }
    }
}
