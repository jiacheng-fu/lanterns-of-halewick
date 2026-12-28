using TMPro;
using UnityEngine;

namespace RPG
{
    /// What kind of weapon a thing is, for the equipment page and the shops.
    public static partial class Menus
    {
        /// The family's name and three marks out of five: how fast, how far, how heavy. The marks of the one in hand stand behind as thin lines, to compare.
        static RectTransform Marks(Transform box, Family f, Family now, float x, float y)
        {
            var r = UI.Node("Family", box); UI.Put(r, new Rect(x, y, 624, 36)); One(UI.Label(r, f.name, 25, new Rect(0, 0, 178, 34), TextAlignmentOptions.TopLeft, UI.Gold), 17); int[] v = { f.quick, f.wide, f.weight }, w = now == null ? v : new[] { now.quick, now.wide, now.weight }; string[] n = { "Speed", "Reach", "Weight" };
            for (int i = 0; i < 3; i++) { float cx = 184 + i * 152 - (i == 2 ? 14 : 0), at = cx + (i == 2 ? 70 : 58); UI.Label(r, n[i], 20, new Rect(cx, 4, 70, 28), TextAlignmentOptions.TopLeft, UI.Dim); for (int k = 0; k < 5; k++) UI.Block(r, new Rect(at + k * 14, 10, 11, 14), k < v[i] ? k < w[i] || v[i] <= w[i] ? new Color(.82f, .52f, .24f) : new Color(.46f, .72f, .32f) : k < w[i] ? new Color(.72f, .26f, .2f, .45f) : new Color(.3f, .18f, .1f, .18f)); }
            return r;
        }
        /// The whole story of a family, where there is room for it.
        static void Kind(Transform box, ItemDef d, float y) { var f = Armoury.Of(d); if (f == null) return; UI.Divider(box, 36, y, 638); var who = S.Party(f.who); Marks(box, f, who == null ? null : Armoury.Of(who), 44, y + 18); var t = Fit(UI.Label(box, f.line, 25, new Rect(44, y + 60, 624, 70)), 19); var h = Fit(UI.Label(box, $"<color=#FFD680>{UI.K("Hold the left button", "Hold X")}:</color> {f.heavy}, {f.hold}.", 25, new Rect(44, y + 134, 624, 70)), 19); }
    }
}
