using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// The page with every key and button. The keys of the keyboard can be changed here.
    public static partial class Menus
    {
        /// Set by tests: the key that is pressed next.
        public static KeyCode TestKey;
        static IEnumerator Controls()
        {
            int at = 0; string told = ""; while (true)
            {
                var pg = Frame("Controls", true, 8, false); Hint(pg, "Enter  Change a key        T  Put all back        Esc  Back", "A  Change a key        Y  Put all back        B  Back"); var b = UI.Panel(pg, Wide); UI.Label(b, "Keyboard", 23, new Rect(480, 20, 300, 34), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(b, "Controller", 23, new Rect(930, 20, 400, 34), TextAlignmentOptions.TopLeft, UI.Dim);
                var fix = new[] { ("Move", "W A S D or arrows", "Left stick"), ("Swap hero", "1  2  3  4", "R3") }; const float H = 34.6f; float y = 56; foreach (var (name, plain, pad) in fix) { UI.Label(b, name, 25, new Rect(74, y, 380, 38)); UI.Label(b, plain, 24, new Rect(480, y, 420, 38), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(b, Pads.Words(pad), 24, new Rect(930, y, 420, 38), TextAlignmentOptions.TopLeft, UI.Dim); y += H; }
                var rows = new List<(RectTransform r, Image wash, TMP_Text key)>(); foreach (var k in Keys.All)
                {
                    var r = UI.Node("Key", b); UI.Put(r, new Rect(44, y, 1322, H)); r.gameObject.AddComponent<Sheet>(); var w = UI.Block(r, new Rect(0, -2, 1322, H + 3), Wash, "brush"); UI.Label(r, k.name, 25, new Rect(30, 1, 380, 38)); string n = Keys.Name(k.Key) + (k.act == Act.Attack ? "" : ""); float wide = Mathf.Max(40, 22 + n.Length * 12.5f); var cap = UI.Key(r, n, new Rect(436, 1, wide, 34), 20); if (k.act == Act.Attack) UI.Label(r, Armoury.Holding.Value == 0 ? "or left click, hold for a heavy blow" : "or left click, hold to keep swinging", 22, new Rect(446 + wide, 3, 400, 34), TextAlignmentOptions.TopLeft, UI.Dim); if (k.Key != k.normal) UI.Label(r, "was " + Keys.Name(k.normal), 20, new Rect(452 + wide, 5, 240, 32), TextAlignmentOptions.TopLeft, UI.Dim); UI.Label(r, Pads.Words(k.pad), 24, new Rect(886, 1, 420, 38)); rows.Add((r, w, cap)); y += H;
                }
                UI.Divider(b, 50, y + 6, 1310); var say = Fit(UI.Label(b, told.Length > 0 ? told : $"{Comfort.Shapes} on the ground show where an attack will land. A dodge at the last moment opens a counter. Hits an enemy is weak to chip its guard, and at zero it breaks. The journal keeps every lesson.", 25, new Rect(60, y + 26, 1290, 76)), 18); var c = new Cells { at = at }; foreach (var r in rows) c.cells.Add(r.r); int shown = -1, got = 0; yield return null;
                while (pg) { got = c.Step(rows.Count); if (c.at != shown) { if (shown >= 0) Sound.Play("move", .5f); shown = c.at; for (int i = 0; i < rows.Count; i++) rows[i].wash.enabled = i == shown; } if (got == 1 || got < 0) break; if (UI.TakeBack) { got = 3; break; } yield return null; }
                if (!pg) yield break; at = c.at; if (got < 0) { Sound.Play("cancel", .7f); Object.Destroy(pg.gameObject); yield break; } if (got == 3) { Keys.Reset(); told = "Every key is back where it was."; Sound.Play("page", .7f); Object.Destroy(pg.gameObject); continue; }
                var bind = Keys.All[at]; rows[at].key.text = "..."; say.text = $"Press the new key for <color=#FFD680>{bind.name}</color>. {UI.K("Esc", "B")} leaves it as it is."; Sound.Play("confirm", .5f); yield return null; KeyCode key = KeyCode.None; while (pg)
                {
                    yield return null; key = TestKey != KeyCode.None ? TestKey : Keys.Any(); TestKey = KeyCode.None; if (key == KeyCode.None) continue; if (key == KeyCode.Escape || key >= KeyCode.JoystickButton0) { UI.Swallow(); break; } if (key == KeyCode.Mouse0 || key == KeyCode.Mouse1) continue; UI.Swallow(); if (Keys.Fixed(key)) { say.text = $"{Keys.Name(key)} is already used for moving, menus or heroes. Try another key."; Sound.Play("cancel", .5f); continue; }
                    var other = Keys.Give(bind.act, key); told = $"<color=#FFD680>{Keys.Name(bind.Key)}</color> is now {bind.name}." + (other != null ? $" {other.name} moved to <color=#FFD680>{Keys.Name(other.Key)}</color>." : ""); Sound.Play("equip", .7f); break;
                }
                if (pg) Object.Destroy(pg.gameObject); yield return null;
            }
        }
    }
}
