using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// Keeps a stretch of wilderness stocked with visible enemies, out of sight of the player.
    public class EncounterArea : MonoBehaviour
    {
        public int tier; public Vector3 size = new Vector3(40, 30, 40); public int crowd = 9; readonly List<FieldEnemy> mine = new List<FieldEnemy>(); float next; bool first = true; int mark;
        public bool Has(Vector3 p) { var d = p - transform.position; return Mathf.Abs(d.x) <= size.x / 2 && Mathf.Abs(d.z) <= size.z / 2; }
        void Update()
        {
            var p = PlayerController.I; if (!p || Combat.Paused || (next -= Time.deltaTime) > 0) return; next = first ? .05f : 1.4f; mine.RemoveAll(e => !e); var me = p.transform.position;
            foreach (var e in mine) if (!e.Engaged && Vector3.Distance(e.transform.position, me) > 62) Destroy(e.gameObject);
            var near = new Bounds(transform.position, new Vector3(size.x + 70, 200, size.z + 70)); if (!near.Contains(me) || mine.Count >= crowd || Combat.I.Boss) { first = false; return; }
            for (int i = 0; i < 8; i++)
            {
                var o = Random.insideUnitCircle.normalized * Random.Range(first ? 17f : 25f, 46f); var at = me + new Vector3(o.x, 0, o.y); if (!Has(at)) continue; at.y = me.y; if (Physics.Raycast(new Vector3(at.x, 200, at.z), Vector3.down, out var g, 400, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) at.y = g.point.y;
                if (!NavMesh.SamplePosition(at, out var h, 2.5f, NavMesh.AllAreas) || !Zone.Reachable(me, h.position) || Portal.Near(h.position, 13) || Place.At(h.position) || Lair.Near(h.position, 24)) continue; var set = DayNight.IsNight && Random.value < .4f ? GameData.Nights[tier] : GameData.Encounters[tier]; var ids = set[Random.Range(0, set.Length)]; var b = new Bounds(transform.position, new Vector3(size.x, 400, size.z));
                var s = Game.I.State; var hunted = s.contracts.Find(c => !string.IsNullOrEmpty(c.name) && c.tier == tier && s.Progress(c) < c.need && !mine.Exists(e => e && e.bounty == c.id)); bool chief = s.party[0].level > 2 && Random.value < .08f;
                if (!first && !Happenings.Quiet && s.party[0].level >= GameData.Legends[tier].level && Random.value < .04f && s.Fresh("legend" + tier, 70) && !Combat.Foes.Exists(f => f && f.bounty == "legend" + tier)) { var old = Legend(tier, h.position, b); if (old) mine.Add(old); return; }
                if (hunted != null && ++mark % 3 == 1) { var beast = Combat.Spawn(GameData.Champion(GameData.Fit(hunted.foe, tier), hunted.trait, hunted.name, tier == 0 ? 2.2f : 3.4f), h.position, b); if (beast) { beast.bounty = hunted.id; mine.Add(beast); return; } }
                if (!first && s.gold > 80 && Random.value < .035f && s.Fresh("thief", 7)) { s.Stamp("thief"); var t = Combat.Spawn(GameData.Fit("thief", tier), h.position, null); if (t) mine.Add(t); return; }
                for (int k = 0; k < ids.Length; k++) { var c = Random.insideUnitCircle * 2.4f; var def = GameData.Fit(ids[k], tier); if (chief && k == 0) def = GameData.Champion(def, GameData.Traits[Random.Range(0, GameData.Traits.Length)], null, tier == 0 ? 1.8f : 2.6f); var e = Combat.Spawn(def, h.position + new Vector3(c.x, 0, c.y), b); if (e) mine.Add(e); } return;
            }
            first = false;
        }
        /// A beast with a name of its own. Beating it is remembered in the journal.
        public static FieldEnemy Legend(int tier, Vector3 at, Bounds? b)
        {
            var f = Combat.Spawn(GameData.Legend(tier), at, b); if (!f) return null; f.bounty = "legend" + tier; UI.Toast("The birds have gone quiet", "t_beasts"); Sound.Play("m_giant", .35f);
            f.Died += () => { var s = Game.I.State; s.Stamp("legend" + tier); s.Count("legendwon_" + tier, 1); Attraction.Prize(tier, 2, GameData.Legends[tier].name + " leaves behind"); string c = "charm" + (1 + Random.Range(0, tier >= 4 ? 8 : 4)); if (GameData.Items.ContainsKey(c)) { s.Add(c); UI.Toast("Found " + GameData.Items[c].name, c); } }; return f;
        }
        void OnDrawGizmosSelected() { Gizmos.color = new Color(1, 0, 0, .3f); Gizmos.DrawWireCube(transform.position, size); }
    }
}
