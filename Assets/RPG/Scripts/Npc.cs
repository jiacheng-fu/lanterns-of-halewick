using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Townsperson. Strolls between reachable points around home and never leaves the walkable area.
    [RequireComponent(typeof(NavMeshAgent))]
    public class Npc : MonoBehaviour, IInteractable
    {
        public string id; public CharacterSprite sprite; public float wander = 7, speed = 1.5f;
        NavMeshAgent agent; Vector3 home; float wait, stuck; bool talking; readonly Nerve nerve = new Nerve(); public bool Scared => nerve.Scared; SpriteRenderer mark; static Material over;
        /// The sign over their head: a gold ! for the story, a blue ! for a favour, a ? when they wait for you. Null when there is nothing.
        public string Mark { get; private set; }
        public NpcDef Def => GameData.Npcs[id];
        public string Prompt => "Talk to " + Def.name; public bool Usable => isActiveAndEnabled && !talking; public Vector3 Position => transform.position;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>(); agent.updateRotation = false; agent.speed = speed; agent.acceleration = 8; agent.stoppingDistance = .25f; sprite.Glances = true;
            agent.avoidancePriority = Random.Range(30, 70);
            var g = new GameObject("Marker"); g.transform.SetParent(transform, false); g.transform.localPosition = Vector3.up * 2.05f;
            mark = g.AddComponent<SpriteRenderer>(); g.transform.localScale = Vector3.one * .85f; if (!over) { over = new Material(Canvas.GetDefaultCanvasMaterial()); over.SetInt("unity_GUIZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always); } mark.sharedMaterial = over;   // seen over walls
        }
        void Start() { home = transform.position; if (Zone.Snap(home, 6, out var h)) { agent.Warp(h); home = h; } wait = Random.Range(0f, 4f); nerve.Rooted = wander <= 0; nerve.kind = sprite.sheet.StartsWith("Fighter") ? Nerve.Kind.Watch : sprite.sheet.StartsWith("Child") || (id.GetHashCode() & 7) < 4 ? Nerve.Kind.Timid : Nerve.Kind.Bold; Refresh(); }
        void OnEnable() { PlayerController.Interactables.Add(this); GameState.Changed += Refresh; }
        void OnDisable() { PlayerController.Interactables.Remove(this); GameState.Changed -= Refresh; }

        public void Settle(Vector3 at) { if (!Zone.Snap(at, 6, out var h)) return; agent.Warp(h); home = h; }   // lives somewhere else from now on
        void Refresh()
        {
            if (Game.I == null || mark == null) return; var s = Game.I.State;
            // Recruited friends travel with you instead of standing in town.
            bool gone = s.party.Any(m => m.id == id);
            foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = !gone; if (gone) { PlayerController.Interactables.Remove(this); Mark = null; mark.sprite = null; return; }
            bool turn = GameData.Quests.Any(q => s.Active(q.id) && q.turnIn == id && (s.Ready(q) || q.goals.Any(g => g.goal == Goal.Talk && g.target == id)));
            var offer = GameData.Quests.FirstOrDefault(q => q.giver == id && s.Available(q));
            Mark = turn ? "m_turn" : offer == null ? null : offer.main ? "m_main" : "m_side"; mark.sprite = Mark == null ? null : UI.Skin(Mark);
        }
        void Update()
        {
            if (mark.gameObject.activeSelf == (Game.I && Game.I.InCutscene)) mark.gameObject.SetActive(!Game.I.InCutscene); if (Camera.main) { mark.transform.rotation = Camera.main.transform.rotation; var at = mark.transform.localPosition; at.y = 2.05f * CameraRig.Tall(Camera.main, transform.position) + .5f + Mathf.Sin(Time.time * 2.6f + home.x) * .06f; mark.transform.localPosition = at; }
            bool hold = talking || Game.I == null || Game.I.Busy; if (!agent.isOnNavMesh) return;
            agent.isStopped = hold; sprite.Velocity = hold ? Vector3.zero : agent.velocity; if (hold) return; if (nerve.Step(agent, sprite, Time.deltaTime)) return; if (nerve.Calmed) { agent.speed = speed; wait = 1.5f; if ((home - transform.position).magnitude > 1 && !nerve.Rooted) agent.SetDestination(home); } if (wander <= 0) return;
            if (agent.pathPending) return;
            if (agent.hasPath && agent.remainingDistance > .4f)
            {
                stuck = agent.velocity.magnitude < .15f ? stuck + Time.deltaTime : 0;
                if (stuck > 1.5f) { agent.ResetPath(); stuck = 0; wait = Random.Range(.5f, 2); }
                return;
            }
            wait -= Time.deltaTime; if (wait > 0) return;
            wait = Random.Range(2f, 6f);
            for (int i = 0; i < 8; i++)
            {
                var c = Random.insideUnitCircle * wander; var p = home + new Vector3(c.x, 0, c.y);
                if (Zone.Snap(p, 1.5f, out var h) && Vector3.Distance(h, home) <= wander + 1 && NavMesh.FindClosestEdge(h, out var e, NavMesh.AllAreas) && e.distance > .35f && Zone.Reachable(transform.position, h))
                { agent.SetDestination(h); break; }
            }
        }
        public void Interact()
        {
            sprite.Face(PlayerController.I.transform.position - transform.position); PlayerController.I.sprite.Face(transform.position - PlayerController.I.transform.position);
            Game.I.Run(Talk());
        }
        IEnumerator Talk() { talking = sprite.Talks = true; yield return Conversation.With(Def, sprite.sheet); talking = sprite.Talks = false; Refresh(); }
    }
}
