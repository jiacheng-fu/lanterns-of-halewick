using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Something growing or lying about that comes back after a while.
    public class Forage : Attraction
    {
        public string item, verb = "Pick"; public int count = 1; public float hours = 22; Renderer[] rs; bool shown = true; Vector3 size;
        public override string Prompt => $"{verb} {GameData.Items[item].name}"; bool Ripe => S.Fresh(id, hours); public override bool Usable => base.Usable && shown; public override string Badge => null;
        void Start() { rs = GetComponentsInChildren<Renderer>(); size = transform.localScale; }
        protected override void Update()
        {
            if (!Game.I || Time.frameCount % 20 != GetInstanceID() % 20 && Time.frameCount > 3) return; bool now = Ripe; if (now == shown) return; if (now && Far < 14) return;   // never pops up while you watch
            shown = now; foreach (var r in rs) r.enabled = now;
        }
        public override void Interact()
        {
            Face(transform.position); S.Stamp(id); shown = false; foreach (var r in rs) r.enabled = false; int n = count + (S.Has("fortune") && Random.value < .5f ? 1 : 0); S.Add(item, n); S.Count("foraged", n); bool stone = item == "w_ore" || item == "w_quartz"; if (stone) Sound.Any("hit", 3, .5f); else Sound.Play("open", .5f);
            Combat.Burst(transform.position + Vector3.up * .5f, stone ? new Color(.8f, .85f, 1) : new Color(.6f, .9f, .4f), 9, 2.2f, .15f); CombatHud.Say(transform.position, $"+{n} {GameData.Items[item].name}", UI.Cream, .85f);
        }
    }
}
