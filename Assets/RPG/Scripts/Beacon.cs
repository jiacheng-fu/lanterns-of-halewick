using UnityEngine;

namespace RPG
{
    /// Turning lighthouse beam. It stays dark until its quest is finished, and shows from dusk to dawn.
    public class Beacon : MonoBehaviour
    {
        public string quest; public Light lamp; public Transform beams; float k; readonly System.Collections.Generic.List<(Light l, float full)> own = new System.Collections.Generic.List<(Light, float)>();
        /// The tower came with a lamp of its own that never went out: it belongs to the beacon now, so a cold lamp is dark inside as well.
        void Start() { foreach (var l in FindObjectsOfType<Light>()) if (l != lamp && l.type == LightType.Point && Vector3.Distance(l.transform.position, transform.position) < 12 && Tower(l.transform)) own.Add((l, l.intensity)); }
        static bool Tower(Transform t) { for (; t; t = t.parent) if (t.name.StartsWith("Lighthouse")) return true; return false; }
        void Update()
        {
            bool on = Game.I != null && (string.IsNullOrEmpty(quest) || Game.I.State.Done(quest)) && (DayNight.Hour > 18.2f || DayNight.Hour < 6.4f); k = Mathf.MoveTowards(k, on ? 1 : 0, Time.deltaTime * .6f); if (beams) { if (beams.gameObject.activeSelf != k > .01f) beams.gameObject.SetActive(k > .01f); beams.Rotate(0, 14 * Time.deltaTime, 0, Space.World); } if (lamp) lamp.intensity = 5 * k; foreach (var (l, full) in own) if (l) { l.intensity = full * k; l.enabled = k > .01f; }
        }
    }
}
