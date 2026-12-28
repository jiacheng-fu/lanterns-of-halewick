using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// A fire to sit by: cook what you have found, or sleep till morning or evening.
    public class Campfire : Attraction
    {
        public override string Prompt => "Sit by the fire"; public override void Interact() => Game.I.Run(Sit()); static bool Any(string item) => item == "fish";
        public static int Have(string item) => Any(item) ? GameData.Fish.Sum(f => S.Count(f.id)) : S.Count(item); public static bool Can(Recipe r) => r.needs.All(n => Have(n.item) >= n.n); static string Name(string item) => Any(item) ? "Any fish" : GameData.Items[item].name;
        /// The cheapest fish go in the pot first.
        public static void Cook(Recipe r) { foreach (var (item, n) in r.needs) for (int i = 0; i < n; i++) S.Remove(Any(item) ? GameData.Fish.Where(f => S.Count(f.id) > 0).OrderBy(f => f.price).First().id : item); S.Add(r.id); S.Count("cooked", 1); }
        System.Collections.IEnumerator Sit()
        {
            Face(transform.position); while (true)
            {
                bool day = DayNight.Hour >= 6 && DayNight.Hour < 17, rested = !S.Fresh("rest", 9); yield return UI.Choose(new[] { new Option("Cook"), new Option(day ? "Rest until evening" : "Sleep until morning", rested ? "Not tired" : "", !rested), new Option("Move on") }, new Rect(1090, 560, 600, 190)); int c = UI.Choice; if (c == 1) { yield return Rest(day ? 20 : 7); yield break; } if (c != 0) yield break; int at = 0;
                while (true)
                {
                    var pg = UI.Page("Kitchen"); UI.Backdrop(pg, .5f); var rs = GameData.Recipes.Where(r => r.id != Honey.Pot || Honey.Known).ToArray(); var box = new Rect(330, 200, 620, 420); var side = UI.Panel(pg, new Rect(980, 200, 600, 420)); var pic = UI.Picture(side, null, new Rect(40, 36, 96, 96)); var head = UI.Title(side, "", 36, new Rect(156, 40, 420, 50)); var sub = UI.Label(side, "", 24, new Rect(156, 92, 420, 40), TMPro.TextAlignmentOptions.TopLeft, UI.Dim); var text = UI.Label(side, "", 27, new Rect(44, 160, 520, 240));
                    yield return UI.Choose(rs.Select(r => new Option(GameData.Items[r.id].name, "", Can(r), r.id)).ToList(), box, true, i => { var r = rs[i]; var it = GameData.Items[r.id]; pic.sprite = UI.Icon(r.id); pic.enabled = true; head.text = it.name; sub.text = $"You have {S.Count(r.id)}"; text.text = it.desc + (string.IsNullOrEmpty(it.boon) ? "\n\n" : $"\n<color=#9FE8A0>{GameData.Boon(it.boon).name}: {GameData.Boon(it.boon).line}</color>\n\n") + string.Join("\n", r.needs.Select(n => $"{Name(n.item)}   <color={(Have(n.item) >= n.n ? "#FFD680" : "#F08A7A")}>{Have(n.item)}/{n.n}</color>")); }, "Over the fire", at, pg);
                    int k = UI.Choice; if (pg) Destroy(pg.gameObject); if (k < 0) break; at = k; Cook(rs[k]); Sound.Play("potion", .7f); Combat.Burst(transform.position + Vector3.up * .5f, new Color(1, .7f, .3f), 14, 2.4f, .16f); UI.Toast("Cooked " + GameData.Items[rs[k].id].name, rs[k].id);
                }
            }
        }
        System.Collections.IEnumerator Rest(float until)
        {
            yield return UI.Fade(1, .8f); S.Pass(Mathf.Repeat(until - S.hour, 24)); S.Stamp("rest"); foreach (var m in S.party) m.Restore(); foreach (var f in Combat.Foes.ToList()) if (f) Destroy(f.gameObject); yield return new WaitForSecondsRealtime(.7f); yield return UI.Fade(0, .8f); UI.Toast(until < 12 ? "Birdsong. The coals are still warm." : "The light has gone gold.", "t_save");
        }
    }
}
