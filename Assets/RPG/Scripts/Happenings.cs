using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Things that happen to you in a town: children who want to play, and now and then a pickpocket with somebody's purse.
    public class Happenings : MonoBehaviour
    {
        public static Happenings I; public static bool Quiet; float wait; Vector3[] doors; public Runner Thief { get; private set; } public Seeker Child { get; private set; } GameState S => Game.I.State;
        void Awake() { I = this; wait = Random.Range(28, 75); }
        void Start()
        {
            doors = FindObjectsOfType<Door>().Select(d => d.transform.position).ToArray(); var boards = Attraction.All.OfType<Board>().ToArray(); if (boards.Length == 0) return; var hub = boards[Random.Range(0, boards.Length)].transform.position;
            for (int i = 0; i < 160; i++) { var o = Random.insideUnitCircle.normalized * Random.Range(4, 13f); if (!Free(hub + new Vector3(o.x, 0, o.y), i < 50 ? .9f : i < 100 ? .5f : .2f, out var at) || !Zone.Reachable(hub + Vector3.forward, at)) continue; var g = new GameObject("Child who wants to play"); g.transform.SetParent(transform); g.transform.position = at; Child = g.AddComponent<Seeker>(); break; }
        }
        public bool Free(Vector3 near, float gap, out Vector3 at) => Crowd.Roomy(near, 3, gap, out at) && Crowd.Town(at) && !Portal.Near(at, 6) && !Near(at, 1.8f);
        bool Near(Vector3 at, float r) => doors.Any(d => (d - at).sqrMagnitude < r * r) || Attraction.All.Any(a => (a.Position - at).sqrMagnitude < r * r);
        void Update()
        {
            var p = PlayerController.I; if (!p || Quiet || !S.Done("m2") || Game.I.Busy || Game.I.Fighting || Boat.Current || Thief || Seeker.Playing || (wait -= Time.deltaTime) > 0) return; wait = 6; if (!Crowd.Town(p.transform.position)) { if (!Trader && S.Fresh("packman", 7) && Random.value < .4f) Peddle(); return; } if (S.gold < 30 || DayNight.Hour < 7 || DayNight.Hour > 21 || !S.Fresh("pick", 11)) return; Robbery();
        }
        public Packman Trader { get; private set; }
        /// A packman comes along the road.
        public bool Peddle() { for (int i = 0; i < 6; i++) { if (!Crowd.I || !Crowd.I.OnRoad(PlayerController.I.transform.position, out var at, out var to)) continue; S.Stamp("packman"); var g = new GameObject("Packman"); g.transform.SetParent(transform); g.transform.position = at; Trader = g.AddComponent<Packman>(); Trader.to = to; return true; } return false; }
        /// Somebody shouts, and somebody runs.
        public bool Robbery()
        {
            var me = PlayerController.I.transform.position; for (int i = 0; i < 90; i++)
            {
                var o = Random.insideUnitCircle.normalized * Random.Range(5, 13f); if (!Free(me + new Vector3(o.x, 0, o.y), i < 40 ? .5f : .2f, out var at) || !Zone.Reachable(me, at)) continue; S.Stamp("pick"); var victim = Person("Robbed", Looks.Pick(Attraction.Region == "game" && Random.value < .4f ? Looks.Rich : Looks.Folk(Attraction.Region), at), at, transform, out _); Destroy(victim.gameObject, 70);
                var g = new GameObject("Pickpocket"); g.transform.SetParent(transform); g.transform.position = Zone.Snap(at + (at - me).normalized * 1.8f, 1, out var off) && Combat.Clear(at, off) ? off : at; Thief = g.AddComponent<Runner>(); Thief.from = at; Thief.crier = victim; CombatHud.Say(at + Vector3.up * 1.2f, "My purse! Stop them!", new Color(1, .75f, .55f)); Sound.Play("encounter", .45f); UI.Toast("Stop the pickpocket!", "gold"); return true;
            }
            return false;
        }
        public static CharacterSprite Person(string name, string sheet, Vector3 at, Transform under, out NavMeshAgent feet, float speed = 0)
        {
            var g = new GameObject(name); g.transform.SetParent(under); g.transform.position = at; feet = null; if (speed > 0) { feet = g.AddComponent<NavMeshAgent>(); feet.radius = .28f; feet.height = 1.7f; feet.updateRotation = false; feet.speed = speed; feet.acceleration = 26; feet.autoBraking = false; feet.avoidancePriority = 30; feet.Warp(at); }
            var v = new GameObject("Sprite", typeof(SpriteRenderer)); v.transform.SetParent(g.transform, false); var c = v.AddComponent<CharacterSprite>(); c.material = PlayerController.I.sprite.material; c.sheet = sheet; c.Reload(); return c;
        }
    }
}
