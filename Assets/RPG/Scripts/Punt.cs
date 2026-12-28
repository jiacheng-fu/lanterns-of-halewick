using UnityEngine;

namespace RPG
{
    /// A small boat that somebody poles round and round the waterways of a village.
    public class Punt : MonoBehaviour
    {
        public Vector3[] way; public float speed = 1.1f; public int next; CharacterSprite who; float yaw, seed, home;
        void Start() { who = GetComponentInChildren<CharacterSprite>(); yaw = transform.eulerAngles.y; seed = transform.position.x; home = transform.position.y; }
        void Update()
        {
            if (way == null || way.Length < 2) return; var p = transform.position; var d = way[next] - p; d.y = 0; if (d.magnitude < 1.6f) { next = (next + 1) % way.Length; return; }
            float want = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, off = Mathf.Abs(Mathf.DeltaAngle(yaw, want)), push = .75f + .25f * Mathf.Sin(Time.time * 1.9f + seed); yaw = Mathf.MoveTowardsAngle(yaw, want, 38 * Time.deltaTime); var f = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
            p += f * (speed * push * Mathf.Clamp(1 - off / 70, .12f, 1) * Time.deltaTime); p.y = home + Mathf.Sin(Time.time * 1.3f + seed) * .035f; transform.SetPositionAndRotation(p, Quaternion.Euler(Mathf.Sin(Time.time * 1.1f + seed) * 1.2f, yaw, Mathf.Sin(Time.time * .9f + seed) * 2)); if (who) { who.Face(f); float lean = Mathf.Sin(Time.time * 1.9f + seed); who.Hold(lean > .5f ? Gait.Crouch : lean > 0 ? Gait.Sink : lean > -.6f ? Gait.Stand : Gait.Up, .2f); }
        }
    }
}
