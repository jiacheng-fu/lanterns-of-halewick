using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG
{
    /// Something to do that is not a quest. It goes on the map once you have come near it.
    public abstract class Attraction : MonoBehaviour, IInteractable
    {
        public string id, kind; public static readonly List<Attraction> All = new List<Attraction>(); float look; bool seen; protected static GameState S => Game.I.State;
        public abstract string Prompt { get; } public virtual bool Usable => Game.I != null && !Game.I.Fighting; public virtual Vector3 Position => transform.position; public abstract void Interact();
        /// The badge on the map, and whether there is anything to do here at the moment.
        public virtual string Badge => "m_" + kind; public virtual bool Waiting => true; public bool Seen => seen || Game.I && (seen = S.Flag("seen_" + id));
        protected virtual void OnEnable() { All.Add(this); PlayerController.Interactables.Add(this); } protected virtual void OnDisable() { All.Remove(this); PlayerController.Interactables.Remove(this); }
        protected float Far => PlayerController.I ? Vector3.Distance(PlayerController.I.transform.position, transform.position) : 999;
        protected virtual void Update() { if ((look -= Time.deltaTime) > 0) return; look = .5f; if (Game.I && !Seen && Far < 17 && !Combat.Paused) { S.SetFlag("seen_" + id); seen = true; } }
        public static string Region => SceneManager.GetActiveScene().name;
        /// How hard the country round here is, for prizes and for who turns up.
        public static int Tier(Vector3 at) { string r = Region; return r == "Whisperwood" ? at.z > 194 ? 0 : at.z > 76 ? 1 : 2 : r == "Greenhollow" ? 3 : r == "Saltcove" ? 4 : r == "Frostpeak" ? 5 : r == "Suncleft" ? 6 : r == "Fenmere" ? 7 : Land.Of(r)?.Tier ?? 0; }
        static readonly int[] Purse = new[] { 26, 48, 110, 56, 100, 170, 150, 115 }.Concat(Land.All.Select(l => l.Purse)).ToArray(); public static int Gold(int tier, float times) => Mathf.RoundToInt(Purse[tier] * times * (S.Has("fortune") ? 1.4f : 1) * Random.Range(.9f, 1.1f) / 5) * 5;
        static readonly string[] Small = { "potion", "bread", "ether", "stew", "w_nut", "w_berry" }, Mid = { "hipotion", "ether", "stew", "revive", "c_skewer", "c_pie" }, Fine = { "hipotion", "tonic", "revive", "c_chowder", "c_cake", "elixir" };
        /// Gold and a few useful things, by tier. rich 0 to 2.
        public static void Prize(int tier, int rich, string why = null)
        {
            int g = Gold(tier, 1.2f + rich * 1.6f); S.gold += g; Sound.Play("coin", .8f); UI.Toast((why ?? "Found") + $" {g} gold", "gold"); var bag = tier <= 1 ? Small : tier <= 4 ? Mid : Fine; for (int i = 0; i < 1 + rich; i++) { var it = i == 1 && tier < 5 ? Mid[Random.Range(0, Mid.Length)] : bag[Random.Range(0, bag.Length)]; S.Add(it); UI.Toast("Found " + GameData.Items[it].name, it); }
            if (rich > 0 && Random.value < .3f) Cache.Map(); GameState.Notify();
        }
        protected static void Face(Vector3 at) { var p = PlayerController.I; if (p) { p.sprite.Face(at - p.transform.position); p.Hero.Look(Combat.Flat(at - p.transform.position)); } }
    }
}
