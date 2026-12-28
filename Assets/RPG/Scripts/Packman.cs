using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// A packman on the country roads, with odd wares, torn maps and an eye for things others walk past.
    public class Packman : Attraction
    {
        public Vector3 to; NavMeshAgent feet; CharacterSprite body; Light lamp; string[] wares; float said = 2, still, checkedAt; bool told, near;
        static readonly string[] Calls = { "Pins, pots, potions!", "Mind the cart ruts!", "Everything must go. Mostly downhill.", "Maps! Some of them true!" };
        public override string Prompt => "Talk to the packman"; public override string Badge => null; public override bool Waiting => false;
        void Awake() { id = Region + "_packman"; kind = "packman"; }
        void Start()
        {
            body = Happenings.Person("Packman", "Adult-M-008", transform.position, transform.parent, out feet, 1.5f); feet.autoBraking = true; feet.SetDestination(to); var l = new GameObject("Lamp"); l.transform.SetParent(transform, false); l.transform.localPosition = new Vector3(.3f, 1.2f, .3f); lamp = l.AddComponent<Light>(); lamp.color = new Color(1, .74f, .4f); lamp.range = 8; lamp.shadows = LightShadows.None;
            int t = Tier(transform.position); var pool = (t < 3 ? new[] { "potion", "ether", "bread", "stew", "c_skewer", "c_pie", "hipotion", "charm1", "charm2" } : new[] { "hipotion", "ether", "tonic", "revive", "c_chowder", "c_cake", "c_pie", "elixir", "charm2", "charm3", "charm4" }).Where(GameData.Items.ContainsKey).Where(i => GameData.Items[i].price > 0).ToList(); while (pool.Count > 6) pool.RemoveAt(Random.Range(0, pool.Count)); wares = pool.ToArray();
        }
        protected override void Update()
        {
            base.Update(); if (!feet) return; transform.position = feet.transform.position; float d = Far, dt = Time.deltaTime; lamp.intensity = DayNight.IsNight ? 1.7f : 0; near = d < (near ? 5 : 3.6f); bool halt = near || Game.I.Busy || Game.I.Fighting && d < 14; feet.isStopped = halt; body.Velocity = halt ? Vector3.zero : feet.velocity; if (near) body.Face(PlayerController.I.transform.position - transform.position);
            if (Combat.Paused) return; if ((said -= dt) < 0 && d < 13 && !Game.I.Fighting) { said = Random.Range(9, 16f); CombatHud.Say(transform.position + Vector3.up * 1.1f, Calls[Random.Range(0, Calls.Length)], new Color(1, .95f, .82f), .85f); }
            if ((checkedAt -= dt) > 0) return; checkedAt = 1; still = !halt && feet.velocity.magnitude < .15f ? still + 1 : 0; if (d > 75 || d > 24 && still > 5) Away();
        }
        public void Away() { if (feet) Destroy(feet.gameObject); Destroy(gameObject); }
        /// The nearest place of note here that has not been come across yet.
        static Attraction Unknown(Vector3 at) => All.Where(a => a && a.isActiveAndEnabled && a.Badge != null && !(a is Cache) && !(a is Runner) && !a.Seen).OrderBy(a => (a.transform.position - at).sqrMagnitude).FirstOrDefault();
        static string Where(Vector3 v) { string ns = v.z < -6 ? "north" : v.z > 6 ? "south" : "", ew = v.x < -6 ? "east" : v.x > 6 ? "west" : ""; if (Mathf.Abs(v.z) > Mathf.Abs(v.x) * 2.4f) ew = ""; if (Mathf.Abs(v.x) > Mathf.Abs(v.z) * 2.4f) ns = ""; return ns + ew == "" ? "right here" : ns + (ns != "" && ew != "" ? "-" : "") + ew + " of here"; }
        static string Thing(string kind) => kind == "camp" ? "a camp of rough sorts, with a full chest" : kind == "nest" ? "a nest. Something large sits on it" : kind == "trial" ? "a ring of stones that hums if you stand in it" : kind == "rescue" ? "some poor soul in trouble" : kind == "shrine" ? "an old shrine, and it still answers" : kind == "fire" ? "a good fire to cook on" : kind == "fish" ? "water where the fish are bored enough to bite" : kind == "board" ? "a notice board with paid work" : kind == "range" ? "an archery butt, and prizes" : kind == "music" ? "a musician worth stopping for" : "something worth a look";
        public override void Interact() => Game.I.Run(Talk());
        IEnumerator Talk()
        {
            Face(transform.position); var face = SpriteBank.Face(body.sheet); int fee = Gold(Tier(transform.position), .9f); yield return UI.Say("Packman", face, new[] { "Ho there! Sit, stand, buy something. I walk these roads so that others needn't." });
            while (true)
            {
                yield return UI.Choose(new[] { new Option("See the wares"), new Option("Buy a torn map", Cache.Left ? fee.ToString() : "none left", Cache.Left && S.gold >= fee), new Option("Any news of the road?"), new Option("Leave") }, new Rect(1050, 480, 640, 270)); int c = UI.Choice;
                if (c == 0) yield return Menus.Shop(new NpcDef { id = "packman", name = "The Packman", sprite = body.sheet, shop = wares });
                else if (c == 1 && Cache.Left && S.gold >= fee) { S.gold -= fee; Cache.Map(); Sound.Play("buy"); }
                else if (c == 2)
                {
                    var a = told ? null : Unknown(transform.position); if (a == null) { yield return UI.Say("Packman", face, new[] { told ? "One bit of news a day. I have to keep some back for the inns." : "You know this country better than I do. Have you thought of selling pots?" }); continue; }
                    told = true; S.SetFlag("seen_" + a.id); yield return UI.Say("Packman", face, new[] { $"Going {Where(a.transform.position - transform.position)} there's {Thing(a.kind)}.", "Here, I'll put it on your map." }); UI.Toast("Marked on your map", "m_" + a.kind); Sound.Play("quest", .5f); GameState.Notify();
                }
                else yield break;
            }
        }
    }
}
