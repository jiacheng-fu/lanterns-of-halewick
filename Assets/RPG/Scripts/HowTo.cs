using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    public static partial class Menus
    {
        /// Everything the game ever explains, in one place, whether it has come up yet or not. The keys and buttons are the first entry.
        static IEnumerator HowTo()
        {
            var o = new List<Option> { new Option("All the keys and buttons", null, true, "t_settings") }; var on = new List<Lesson.Card> { null }; for (int k = 0; k < Lesson.Groups.Length; k++) { o.Add(new Option(Lesson.Groups[k]) { header = true }); on.Add(null); foreach (var c in Lesson.Pages(k)) { o.Add(new Option(c.title, null, true, c.icon)); on.Add(c); } }
            int at = 2; while (true)
            {
                var pg = Frame("How to play", true, 8); RectTransform box = null; yield return UI.Choose(o, List, true, i =>
                {
                    if (box) Object.Destroy(box.parent.gameObject); box = UI.Panel(pg, Side); if (on[i] != null) { Lesson.Draw(box, on[i], Side.width); return; }
                    UI.Title(box, "All the keys and buttons", 34, new Rect(40, 52, 620, 54)); UI.Divider(box, 36, 128, 638); UI.Label(box, UI.K("Enter", "A") + "  Open the list", 27, new Rect(44, 160, 620, 44));
                }, null, at, pg); if (pg) Object.Destroy(pg.gameObject); if (UI.Choice < 0) yield break; at = UI.Choice; if (at == 0) { Sound.Play("page", .5f); yield return Controls(); }
            }
        }
    }
}
