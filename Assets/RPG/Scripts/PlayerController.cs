using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController I; public float walk = 4.2f, run = 7f; public CharacterSprite sprite;
        public AudioSource steps; public AudioClip[] stepClips;
        public NavMeshAgent Agent { get; private set; }
        public float DistanceWalked { get; private set; }
        public IInteractable Focus { get; private set; }
        public Vector2 TestInput;     // lets automated tests drive the player
        float stepAt; Vector3 vel;

        void Awake()
        {
            I = this; Agent = GetComponent<NavMeshAgent>();
            Agent.updateRotation = false; Agent.acceleration = 100; Agent.autoBraking = false; Agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
        }
        public void Warp(Vector3 p) { if (Zone.Snap(p, 12, out var h)) Agent.Warp(h); vel = Vector3.zero; if (CameraRig.I) CameraRig.I.Snap(); }

        void Update()
        {
            Focus = null;
            if (Game.I == null || Game.I.Busy) { vel = Vector3.zero; sprite.Velocity = Vector3.zero; return; }
            var inp = TestInput + new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")); inp = Vector2.ClampMagnitude(inp, 1);
            var cam = Camera.main.transform; var f = cam.forward; f.y = 0; f.Normalize(); var r = cam.right; r.y = 0; r.Normalize();
            var want = (r * inp.x + f * inp.y) * (Input.GetKey(KeyCode.LeftShift) ? run : walk);
            vel = Vector3.MoveTowards(vel, want, 45 * Time.deltaTime);
            var before = transform.position;
            if (vel.sqrMagnitude > .001f && Agent.isOnNavMesh) Agent.Move(vel * Time.deltaTime);   // cannot leave the walkable area
            var moved = transform.position - before; moved.y = 0;
            DistanceWalked += moved.magnitude;
            sprite.Velocity = inp.sqrMagnitude > .01f ? want.normalized * Mathf.Max(moved.magnitude / Mathf.Max(Time.deltaTime, 1e-4f), .2f) : Vector3.zero;
            stepAt += moved.magnitude;
            if (stepAt > 1.5f && steps != null && stepClips.Length > 0) { stepAt = 0; steps.pitch = Random.Range(.92f, 1.08f); steps.PlayOneShot(stepClips[Random.Range(0, stepClips.Length)], .45f); }

            float best = 2.6f;
            foreach (var c in Interactables) { if (!c.Usable) continue; float d = Vector3.Distance(c.Position, transform.position); if (d < best) { best = d; Focus = c; } }
            if (Focus != null && UI.Confirm) Focus.Interact();
        }
        public static readonly List<IInteractable> Interactables = new List<IInteractable>();
    }
}
