using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// A rowing boat the party can steer across open water. It lands anywhere the shore is close enough to step onto.
    public class Boat : MonoBehaviour, IInteractable
    {
        public static Boat Current; public Vector3 dock, isle; public float isleLine = 215, water = 1.2f; public Rect sea, strait; public AudioClip[] splash; public Transform hull;
        public bool Sailing => Current == this; public static Vector3 SafeSpot => Current ? Current.left : PlayerController.I.transform.position;
        Vector3 vel, left, shore; bool canLand; float yaw, look, paddle, bob; PlayerController P => PlayerController.I; ParticleSystem wake; AudioSource sound; readonly List<Hero> crew = new List<Hero>(); static readonly Collider[] hit = new Collider[24]; Terrain ground; bool moored;
        public string Prompt => Sailing ? "Go ashore" : "Take the boat"; public bool Usable => Game.I != null && (Sailing ? canLand : Game.I.State.Q("m1") != null) && !Game.I.Fighting;
        public Vector3 Position => Sailing ? transform.position + Vector3.forward * 2.8f : P ? Vector3.MoveTowards(Flat(transform.position, P.transform.position.y), P.transform.position, 3.2f) : transform.position;
        static Vector3 Flat(Vector3 v, float y) => new Vector3(v.x, y, v.z);
        /// Where to stand to climb in.
        public Vector3 Shore(Vector3 from) => (transform.position - isle).sqrMagnitude < (transform.position - dock).sqrMagnitude ? isleLand : dockLand;
        void OnEnable() => PlayerController.Interactables.Add(this); void OnDisable() { PlayerController.Interactables.Remove(this); if (Current == this) Current = null; }
        void Start()
        {
            ground = FindObjectOfType<Terrain>(); yaw = transform.eulerAngles.y; sound = gameObject.AddComponent<AudioSource>(); sound.playOnAwake = false; var g = new GameObject("Wake"); g.transform.SetParent(transform, false); g.transform.localPosition = new Vector3(0, .12f, -1.6f); wake = g.AddComponent<ParticleSystem>(); wake.Stop();
            var m = wake.main; m.startLifetime = 1.5f; m.startSpeed = .5f; m.startSize = new ParticleSystem.MinMaxCurve(.25f, .6f); m.startColor = new Color(.8f, .95f, 1, .5f); m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 160; var e = wake.emission; e.rateOverTime = 0; e.rateOverDistance = 7; var s = wake.shape; s.shapeType = ParticleSystemShapeType.Box; s.scale = new Vector3(1.3f, .02f, .3f); s.rotation = new Vector3(0, 180, 0);
            var z = wake.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, .5f, 1, 1.7f)); var c = wake.colorOverLifetime; c.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(.9f, 0), new GradientAlphaKey(0, 1) }); c.color = gr; var r = g.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.HorizontalBillboard; r.sharedMaterial = Sparks.Soft; wake.Play();
        }
        void Update()
        {
            if (!moored && P && Game.I && Game.I.InWorld && !Game.I.Busy) { moored = true; transform.position = P.transform.position.z > isleLine ? isle : dock; if (Game.I.State.flags.Remove(Passage.Away)) UI.Toast("Somebody has rowed your boat home from the Point", "m_boat"); }   // after loading a game the boat waits on the party's side
            bob += Time.deltaTime; float lean = Sailing ? Mathf.Clamp(Mathf.DeltaAngle(yaw, look) * .12f, -7, 7) : 0; transform.position = Flat(transform.position, water + Mathf.Sin(bob * 1.3f) * .05f); transform.rotation = Quaternion.Euler(Mathf.Sin(bob * 1.1f) * 1.6f, yaw, Mathf.Sin(bob * .8f) * 2.2f - lean);
        }
        void LateUpdate() { if (Sailing) Seat(); }
        void Seat()
        {
            var up = Vector3.up * .3f; P.transform.position = transform.position + transform.forward * .75f + up; for (int i = 0; i < crew.Count; i++) if (crew[i]) { crew[i].transform.position = transform.position + transform.forward * (.1f - i * .62f) + transform.right * (i % 2 == 0 ? .22f : -.22f) + up; crew[i].sprite.Velocity = Vector3.zero; crew[i].sprite.Face(transform.forward); }
        }
        public void Interact() { if (Sailing) Land(); else Board(); }
        void Board()
        {
            left = P.transform.position; Current = this; vel = Vector3.zero; P.Agent.enabled = false; crew.Clear(); crew.AddRange(FindObjectsOfType<Hero>().Where(h => !h.Leader)); foreach (var h in crew) { h.GetComponent<NavMeshAgent>().enabled = false; h.enabled = false; } look = yaw; canLand = false; Seat(); Sound.Any("wood", 1, .8f); UI.Toast("Steer with the movement keys. Row close to land to go ashore."); if (Game.I.State.Done("m5") && !Game.I.State.Flag("told_north")) { Game.I.State.SetFlag("told_north"); UI.Toast("The fog is off the inlet. Hollin Point lies north, round the town", "m_boat"); }
        }
        void Land()
        {
            Current = null; P.Agent.enabled = true; P.Agent.Warp(shore); foreach (var h in crew) if (h) { h.GetComponent<NavMeshAgent>().enabled = true; h.enabled = true; } P.Warp(shore); left = shore; vel = Vector3.zero; Sound.Any("wood", 1, .8f);
        }
        /// Called by the player controller with the wanted direction.
        public void Steer(Vector3 dir, bool fast)
        {
            float dt = Time.deltaTime; if (dir.sqrMagnitude > .02f) look = Quaternion.LookRotation(dir).eulerAngles.y; yaw = Mathf.MoveTowardsAngle(yaw, look, 150 * dt); var want = dir * (fast ? 10.5f : 7); vel = Vector3.MoveTowards(vel, want, (dir.sqrMagnitude > .02f ? 8 : 9) * dt); var step = vel * dt;
            if (step.sqrMagnitude > 1e-8f) { bool moved = false; foreach (float a in new[] { 0f, 30, -30, 58, -58, 82, -82 }) { var t = Quaternion.Euler(0, a, 0) * step * Mathf.Cos(a * Mathf.Deg2Rad); if (!Free(transform.position + t)) continue; transform.position += t; moved = true; break; } if (!moved) vel *= .2f; }
            P.Hero.Look(transform.forward); P.sprite.Velocity = Vector3.zero; P.sprite.Face(transform.forward); canLand = FindShore(out shore);
            if ((paddle -= vel.magnitude * dt) < 0 && vel.magnitude > .5f) { paddle = 3.6f; if (splash != null && splash.Length > 0) { sound.pitch = Random.Range(.65f, .85f); sound.PlayOneShot(splash[Random.Range(0, splash.Length)], .5f * Settings.Volume(Settings.Sfx)); } }
        }
        /// Open water: deep enough, inside the bay, and nothing solid in the way.
        public bool Free(Vector3 p)
        {
            var at = new Vector2(p.x, p.z); if (!sea.Contains(at) && !strait.Contains(at)) return false; if (ground && ground.SampleHeight(p) + ground.transform.position.y > water - .3f) return false;
            int n = Physics.OverlapSphereNonAlloc(Flat(p, water + .55f), 1.15f, hit, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!(hit[i] is TerrainCollider) && !hit[i].transform.IsChildOf(transform) && hit[i].name != "Plane") return false; return true;
        }
        /// The way over water from the dock to the inlet, set down when the harbour is built.
        public Vector3[] course = new Vector3[0];
        bool Clear(Vector3 a, Vector3 b) { float l = Combat.Flat(b - a).magnitude; for (float d = 2; d < l; d += 2) if (!Free(Vector3.Lerp(a, b, d / l))) return false; return true; }
        /// The way to a place on the water. To the inlet it goes round the town, to anywhere else straight.
        public void Chart(Vector3 to, List<Vector3> way)
        {
            var at = transform.position; way.Clear(); way.Add(at); if (course.Length > 0 && Combat.Flat(to - course[course.Length - 1]).magnitude < 20 && !Clear(at, to)) { int i = course.Length - 1; while (i > 0 && !Clear(at, course[i])) i--; for (; i < course.Length; i++) way.Add(course[i]); } way.Add(to);
        }
        bool FindShore(out Vector3 best)
        {
            best = default; float near = 5.2f; for (int i = 0; i < 12; i++) { var q = transform.position + Quaternion.Euler(0, i * 30, 0) * Vector3.forward * 3.2f + Vector3.up; if (!NavMesh.SamplePosition(q, out var h, 2.6f, NavMesh.AllAreas) || h.position.y > water + 3.4f) continue; float d = Vector3.Distance(h.position, transform.position); if (d < near && (Zone.Reachable(h.position, dockLand) || Zone.Reachable(h.position, isleLand))) { near = d; best = h.position; } } return near < 5.2f;
        }
        public Vector3 dockLand, isleLand;
    }
}
