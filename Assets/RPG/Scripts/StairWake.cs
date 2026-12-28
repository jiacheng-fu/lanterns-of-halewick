using System.Linq;
using UnityEngine;

namespace RPG
{
    /// What is different once something has happened here: lamps that burn, water that runs, a door that has gone down, what lay behind it.
    public class StairWake : MonoBehaviour
    {
        public string flag; public GameObject[] on = new GameObject[0], off = new GameObject[0]; public Pickup[] finds = new Pickup[0]; public bool Awake_ => Game.I != null && Game.I.State.Flag(flag);
        void OnEnable() => GameState.Changed += Show; void OnDisable() => GameState.Changed -= Show; void Start() => Show();
        void Show() { bool a = Awake_; foreach (var g in on) if (g && g.activeSelf != a) g.SetActive(a); foreach (var g in off) if (g && g.activeSelf == a) g.SetActive(!a); foreach (var p in finds) if (p) { if (!a) foreach (var r in p.GetComponentsInChildren<Renderer>()) r.enabled = false; foreach (var l in p.GetComponentsInChildren<Light>(true)) l.enabled = a && p.Usable; if (p.enabled != a) p.enabled = a; } }
    }
}
