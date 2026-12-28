using System.Collections;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// A stone lantern by the road. Once it has been lit you can come back to it from anywhere, by way of the map.
    public class Waylight : Attraction
    {
        public string title; public Light flame; float mote;
        public static bool IsLit(string id) => Game.I && Game.I.State.Flag("way_" + id); public bool Lit => IsLit(id);
        public override string Prompt => Lit ? "Travel by waylight" : "Light the waylight"; public override string Badge => Lit ? "m_light" : "m_light0";
        void Start() => Show(); void Show() { if (flame) flame.enabled = Lit; }
        protected override void Update()
        {
            base.Update(); if (!flame || !Game.I) return; if (flame.enabled != Lit) Show(); if (!Lit || Far > 30 || (mote -= Time.deltaTime) > 0) return; mote = Random.Range(.15f, .5f); Sparks.Emit(flame.transform.position + Random.insideUnitSphere * .35f, new Color(.7f, .9f, 1), 1, .5f, .13f, 1.3f);
        }
        public override void Interact() { if (Lit) { MapView.Abroad0 = true; Game.I.Run(MapView.Full()); } else Game.I.Run(Kindle()); }
        IEnumerator Kindle()
        {
            Face(transform.position); var p = PlayerController.I; p.sprite.Pose = 3; Sound.Play("spell", .6f); for (float t = 0; t < .5f; t += Time.unscaledDeltaTime) yield return null; p.sprite.Pose = -1; S.SetFlag("way_" + id); S.SetFlag("seen_" + id); Show(); var c = new Color(.72f, .9f, 1); Fx.Play("pillar", transform.position, 1.5f, c, 0, false, false, 13); Combat.Burst(flame.transform.position, c, 46, 4, .2f); Sound.Play("levelup", .7f);
            foreach (var h in Combat.Heroes.ToList()) if (h && h.M != null) Fx.Play("heal", h.transform.position, 1, null, 0, false, false, 12, 0, h.transform); foreach (var m in S.party) m.Restore(); for (float t = 0; t < .7f; t += Time.unscaledDeltaTime) yield return null;
            int n = Atlas.I.spots.Count(o => o.kind == "light" && IsLit(o.id)), of = Atlas.I.spots.Count(o => o.kind == "light"); UI.Toast($"{title} is lit. {n} of {Mathf.Max(n, of)} waylights", "m_light"); UI.Toast("Everyone feels rested", "t_save"); Lesson.Want("travel"); GameState.Notify();
        }
    }
}
