using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Walk into it to travel to another scene. A gatehouse stands over it, arrows on the ground point through it, and bars close it while the way is shut.
    public class Portal : MonoBehaviour
    {
        public string scene, spawn, label, needs, locked; public float radius = 2.2f; public Vector3 way; public GameObject bars; float armed; public static readonly List<Portal> all = new List<Portal>(); readonly SpriteRenderer[] marks = new SpriteRenderer[3];
        void OnEnable() { armed = 0; all.Add(this); GameState.Changed += Look; } void OnDisable() { all.Remove(this); GameState.Changed -= Look; }
        public static bool Near(Vector3 p, float r) => all.Any(a => Vector3.Distance(a.transform.position, p) < r);
        public bool Shut => Game.I != null && Game.I.State != null && !string.IsNullOrEmpty(needs) && !Game.I.State.Done(needs);
        /// What the player reads when coming close to a way out.
        public static string Sign(Vector3 p) { var a = all.Where(x => Combat.Flat(x.transform.position - p).magnitude < 9).OrderBy(x => (x.transform.position - p).sqrMagnitude).FirstOrDefault(); return a ? (a.Shut ? "The way is shut: " : "To ") + Atlas.Name(a.scene) : null; }
        void Look() { if (bars && bars.activeSelf != Shut) bars.SetActive(Shut); }
        void Start()
        {
            Look(); if (way == Vector3.zero) { DoorMark.On(this); radius = .5f; return; }   // the way out of a room: you stand close to it when you come in, and must be able to turn straight round
            for (int i = 0; i < marks.Length; i++) { var g = new GameObject("Way out"); g.transform.SetParent(transform, false); var at = transform.position - way * (4.8f - i * 1.25f); if (UnityEngine.AI.NavMesh.SamplePosition(at, out var h, 2, UnityEngine.AI.NavMesh.AllAreas)) at.y = h.position.y; g.transform.SetPositionAndRotation(at + Vector3.up * .14f, Quaternion.LookRotation(Vector3.down, way)); g.transform.localScale = Mathf.Abs(way.z) > .5f ? new Vector3(1.5f, 2, 1) : new Vector3(1.9f, 1.5f, 1); marks[i] = g.AddComponent<SpriteRenderer>(); marks[i].sprite = MapView.Chevron; }
        }
        void Update()
        {
            var p = PlayerController.I; if (p == null || Game.I == null) return; var d = p.transform.position - transform.position; d.y = 0;
            if (marks[0]) { float near = Mathf.Clamp01((17 - d.magnitude) / 5); var c = Shut ? new Color(1, .4f, .3f) : new Color(.8f, 1, .75f); for (int i = 0; i < marks.Length; i++) { c.a = near * (.3f + .5f * Mathf.Clamp01(Mathf.Sin(Time.time * 4 - i * 1.1f))); marks[i].color = c; } }
            if (Game.I.Busy) return;
            if (d.magnitude > radius + (way == Vector3.zero ? .1f : 1)) armed = 1; else if (armed > 0 && d.magnitude < radius) { if (Shut && Game.I.Fighting) return; /* it says why once the fight is over */ armed = 0; if (Shut) Game.I.Run(UI.Say(null, null, new[] { locked })); else Game.I.Travel(scene, spawn); }
        }
    }
}
