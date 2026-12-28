using UnityEngine;

namespace RPG
{
    /// People and sheep who are out on the moor again once the light there is lit, and whoever has come to see Gran today.
    public class HollinShow : MonoBehaviour
    {
        public string flag, quest; public GameObject[] things; /// Only one of them at a time, a different one each day.
        public bool turns; float next;
        void Update()
        {
            if ((next -= Time.unscaledDeltaTime) > 0 || !Game.I || Game.I.State == null) return; next = 1; var s = Game.I.State; bool on = (string.IsNullOrEmpty(flag) || s.Flag(flag)) && (string.IsNullOrEmpty(quest) || s.Done(quest)); int day = (int)(s.age / 24) % Mathf.Max(1, things.Length);
            for (int i = 0; i < things.Length; i++) if (things[i]) { bool want = on && (!turns || i == day); if (things[i].activeSelf != want && !(Game.I.Busy && Time.timeSinceLevelLoad > 2)) things[i].SetActive(want); }
        }
    }
}
