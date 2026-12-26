using UnityEngine;

namespace RPG
{
    /// Turning lighthouse beam. It stays dark until its quest is finished, and shows from dusk to dawn.
    public class Beacon : MonoBehaviour
    {
        public string quest; public Light lamp; public Transform beams; float k;
        void Update()
        {
            bool on = Game.I != null && (string.IsNullOrEmpty(quest) || Game.I.State.Done(quest)) && (DayNight.Hour > 18.2f || DayNight.Hour < 6.4f); k = Mathf.MoveTowards(k, on ? 1 : 0, Time.deltaTime * .6f); if (beams) { if (beams.gameObject.activeSelf != k > .01f) beams.gameObject.SetActive(k > .01f); beams.Rotate(0, 14 * Time.deltaTime, 0, Space.World); } if (lamp) lamp.intensity = 5 * k;
        }
    }
}
