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
        NavMeshAgent agent; Vector3 home; float wait, stuck; bool talking; TextMesh mark;
        public NpcDef Def => GameData.Npcs[id];
        public string Prompt => "Talk to " + Def.name; public bool Usable => isActiveAndEnabled && !talking; public Vector3 Position => transform.position;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>(); agent.updateRotation = false; agent.speed = speed; agent.acceleration = 8; agent.stoppingDistance = .25f; sprite.Glances = true;
            agent.avoidancePriority = Random.Range(30, 70);
            var g = new GameObject("Marker"); g.transform.SetParent(transform, false); g.transform.localPosition = Vector3.up * 2.05f;
            mark = g.AddComponent<TextMesh>(); mark.anchor = TextAnchor.LowerCenter; mark.characterSize = .09f; mark.fontSize = 110; mark.fontStyle = FontStyle.Bold;
        }
        void Start() { home = transform.position; if (Zone.Snap(home, 6, out var h)) { agent.Warp(h); home = h; } wait = Random.Range(0f, 4f); Refresh(); }
        void OnEnable() { PlayerController.Interactables.Add(this); GameState.Changed += Refresh; }
        void OnDisable() { PlayerController.Interactables.Remove(this); GameState.Changed -= Refresh; }

        void Refresh()
        {
            if (Game.I == null || mark == null) return; var s = Game.I.State;
            // Recruited friends travel with you instead of standing in town.
            bool gone = s.party.Any(m => m.id == id);
            foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = !gone; if (gone) { PlayerController.Interactables.Remove(this); mark.text = ""; return; }
            bool turn = GameData.Quests.Any(q => s.Active(q.id) && q.turnIn == id && (s.Ready(q) || q.goals.Any(g => g.goal == Goal.Talk && g.target == id)));
            var offer = GameData.Quests.FirstOrDefault(q => q.giver == id && s.Available(q));
            mark.text = turn ? "?" : offer != null ? "!" : ""; mark.color = turn || offer != null && offer.main ? new Color(1, .82f, .25f) : new Color(.55f, .85f, 1);
        }
        void Update()
        {
            if (mark.gameObject.activeSelf == (Game.I && Game.I.InCutscene)) mark.gameObject.SetActive(!Game.I.InCutscene); if (Camera.main) mark.transform.rotation = Camera.main.transform.rotation;
            bool hold = talking || Game.I == null || Game.I.Busy; if (!agent.isOnNavMesh) return;
            agent.isStopped = hold; sprite.Velocity = hold ? Vector3.zero : agent.velocity; if (hold || wander <= 0) return;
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
        IEnumerator Talk() { talking = true; yield return Conversation.With(Def); talking = false; Refresh(); }
    }
}
