using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// A buried box. Nobody would find it without a torn map; the cross marks it once one turns up.
    public class Cache : Attraction
    {
        public override string Prompt => "Dig"; bool Here => Game.I && S.hunt == id; public override bool Usable => base.Usable && Here; public override string Badge => Here ? "m_dig" : null; float shine; Renderer[] looks; bool shown = true;
        void LateUpdate() { bool on = Here; if (looks == null || on != shown) { looks = looks ?? GetComponentsInChildren<Renderer>(true); shown = on; foreach (var r in looks) if (r) r.enabled = on; } if (on && (shine -= Time.deltaTime) < 0 && Far < 30) { shine = .35f; Sparks.Emit(transform.position + Vector3.up * .3f, UI.Gold, 1, .8f, .2f, .9f); } }
        /// A torn map comes to hand: the nearest place that has not been dug up yet gets a cross.
        public static void Map() { S.Add("oldmap"); S.Count("maps", 1); if (string.IsNullOrEmpty(S.hunt)) Next(true); else UI.Toast("Another torn map. One dig at a time.", "oldmap"); }
        /// Is there anything left to dig up?
        public static bool Left => Atlas.I.spots.Any(o => o.kind == "cache" && !S.Flag("dug_" + o.id));
        static void Next(bool tell)
        {
            var open = Atlas.I.spots.Where(o => o.kind == "cache" && !S.Flag("dug_" + o.id)).ToList(); if (open.Count == 0) { S.Remove("oldmap", S.Count("oldmap")); int pay = S.Flag("maps_all") ? 30 : 150; S.SetFlag("maps_all"); S.gold += pay; UI.Toast($"Every cross on this map has been dug. A collector would pay {pay} gold for it.", "gold"); return; }
            string here = Region; var near = open.Where(o => o.scene == here).ToList(); var pick = near.Count > 0 ? near[Random.Range(0, near.Count)] : open.Where(o => Known(o.scene)).DefaultIfEmpty(open[0]).First(); S.hunt = pick.id; if (tell) UI.Toast($"A torn map! There is a cross on the map of {Atlas.Name(pick.scene).Replace("The ", "the ")}", "oldmap");
        }
        static bool Known(string scene) => scene == "game" || scene == "Whisperwood" || S.flags.Any(f => f.StartsWith("seen_" + scene));
        public override void Interact() => Game.I.Run(Dig());
        System.Collections.IEnumerator Dig()
        {
            Face(transform.position); for (int i = 0; i < 4; i++) { Fx.Play("dust", transform.position + Vector3.up * .2f, .8f, null, 0, false, false, 14); Combat.Burst(transform.position + Vector3.up * .2f, new Color(.5f, .36f, .22f), 10, 3.4f, .2f); Sound.Any("hit", 3, .35f); PlayerController.I.sprite.Pose = i % 2 == 0 ? 3 : 1; yield return new WaitForSecondsRealtime(.28f); }
            PlayerController.I.sprite.Pose = -1; Sound.Play("open", .9f); S.SetFlag("dug_" + id); S.hunt = ""; S.Remove("oldmap"); S.Count("dug", 1); int t = Tier(transform.position); Prize(t, 2, "Buried here:"); string stone = t >= 5 ? "w_quartz" : "w_ore"; S.Add(stone, 2); UI.Toast($"Found {GameData.Items[stone].name} x2", stone); if (S.Count("oldmap") > 0) Next(true); GameState.Notify();
        }
    }
}
