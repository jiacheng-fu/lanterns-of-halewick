using System.Globalization; using System.IO; using System.Linq; using RPG; using UnityEngine;
/// Writes down how every monster is drawn and how large it stands, for Tools/style_audit.py, which lines everything up beside a person.
public static class StyleAudit
{
    public static void Dump()
    {
        var c = CultureInfo.InvariantCulture; string to = System.Environment.GetEnvironmentVariable("RPG_OUT") ?? "."; Directory.CreateDirectory(to);
        File.WriteAllLines(to + "/monsters.txt", GameData.Enemies.Values.Where(e => e.id != null).Select(e => { var s = SpriteBank.Monster(e.sprite); return string.Join("\t", e.id, e.name, e.sprite, e.height.ToString(c), e.fill.ToString(c), e.foot.ToString(c), e.walk ?? "-", ColorUtility.ToHtmlStringRGB(e.tint.a > 0 ? e.tint : Color.white), e.boss ? "boss" : "-", s ? s.rect.height.ToString(c) : "0", e.place ?? "-"); }));
        Debug.Log($"[RPG] style: {GameData.Enemies.Count} monsters written down");
    }
}
