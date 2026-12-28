using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// How somebody who is no fighter takes it when monsters or a fight come near. The timid run, the bold keep their distance and shout, the watch wades in. Afterwards they get their breath back and say so.
    public class Nerve
    {
        public enum Kind { Timid, Bold, Watch } public Kind kind; public bool Rooted; public bool Scared { get; private set; } public bool Calmed { get; private set; }   // Calmed: true for the one frame it is over
        FieldEnemy foe; float look, calm, said, wait, react, hop, blow; Vector3 lifted;
        static readonly string[] Fright = { "Monsters!", "Run!", "Help!", "Not again!", "Oh no, oh no!", "Get inside!", "It's coming this way!" }, Brave = { "Behind you!", "Give it what for!", "That's it! Again!", "Mind its teeth!", "Go for the legs!", "Careful!", "You've got it now!" }, Guard = { "Stand back, everyone!", "Not in my street!", "To me! To me!" }, Relief = { "Is it over?", "You saved us!", "Well fought!", "I was just about to help.", "My legs are still shaking.", "Did you SEE that?", "Three cheers for you!" }, Quiet = { "Has it gone?", "I'm not moving until it's gone.", "Phew." };
        static float hush; static string last;
        static void Call(Transform t, string[] from, float gap, Color c)
        {
            if (Time.time < hush || !PlayerController.I || (PlayerController.I.transform.position - t.position).sqrMagnitude > 420) return; string s = from[Random.Range(0, from.Length)]; if (s == last) return; last = s; hush = Time.time + gap; CombatHud.Say(t.position + Vector3.up * 1.15f, s, c, .82f);
        }
        static FieldEnemy Threat(Vector3 at)
        {
            FieldEnemy best = null; float near = 999; foreach (var f in Combat.Foes) { if (!f || !f.Alive || f.Straw || Mathf.Abs(f.transform.position.y - at.y) > 7) continue; float d = Combat.Flat(f.transform.position - at).magnitude; if (d < (f.Boss ? 24 : f.Engaged ? 16 : 8.5f) && d < near) { near = d; best = f; } } return best;
        }
        /// Runs every frame. True while fear, not habit, decides what they do.
        public bool Step(NavMeshAgent a, CharacterSprite s, float dt)
        {
            Calmed = false; var body = a.transform; if (hop > 0) { hop -= dt; s.transform.localPosition = lifted + Vector3.up * Mathf.Abs(Mathf.Sin(hop * 9)) * .22f; if (hop <= 0) s.transform.localPosition = lifted; }
            if ((look -= dt) < 0) { look = .25f; foe = Threat(body.position); }
            if (foe && foe.Alive)
            {
                calm = Random.Range(.8f, 2.2f); if (!Scared) { Scared = true; react = Random.Range(.05f, .55f); wait = 0; said = Time.time + Random.Range(2.5f, 6); a.ResetPath(); s.Face(foe.transform.position - body.position); Call(body, kind == Kind.Watch ? Guard : kind == Kind.Bold && Random.value < .5f ? Brave : Fright, .45f, new Color(1, .82f, .62f)); }
                if ((react -= dt) > 0) return true; var away = Combat.Flat(body.position - foe.transform.position); float d = away.magnitude; away = d > .1f ? away / d : Vector3.right; wait -= dt;
                if (kind == Kind.Watch && !foe.Boss)
                {
                    a.speed = 3.6f; if (d > foe.Radius + 1.2f) { if (wait <= 0) { wait = .4f; if (Zone.Snap(foe.transform.position + away * (foe.Radius + .9f), 2, out var by)) a.SetDestination(by); } }
                    else { a.ResetPath(); s.Face(-away); if ((blow -= dt) < 0) { blow = Random.Range(1.3f, 1.9f); foe.Nick(Mathf.Max(1, foe.maxHp / 60)); Fx.Play("slash", foe.transform.position + Vector3.up * foe.Tall * .5f, .9f, new Color(1, .95f, .8f), 0, false, false, 20); } } return true;
                }
                if (Rooted) { s.Face(-away); s.Shape = Vector2.Lerp(s.Shape, d < 9 ? new Vector2(1.06f, .8f) : Vector2.one, dt * 8); Cheer(body); return true; }   // ducks behind the counter
                float keep = kind == Kind.Timid ? 15 : 9.5f; if (d < keep - 1.5f && wait <= 0)
                {
                    wait = Random.Range(.7f, 1.1f); a.speed = kind == Kind.Timid ? 4.6f : 3.8f; float best = d + .5f; Vector3? to = null; for (int i = 0; i < 7; i++) { float turn = (i + 1) / 2 * (i % 2 == 0 ? 28 : -28); if (!Zone.Snap(body.position + Quaternion.Euler(0, turn, 0) * away * 6.5f, 1.8f, out var q)) continue; float far = Combat.Flat(q - foe.transform.position).magnitude - i * .25f; if (far > best && Zone.Reachable(body.position, q)) { best = far; to = q; } }
                    if (to.HasValue) a.SetDestination(to.Value); else if (d < 5) s.Shape = new Vector2(1.06f, .82f);   // cornered
                }
                if (a.velocity.magnitude < .2f) { s.Face(-away); Cheer(body); if (kind == Kind.Timid) s.Shape = new Vector2(1 + Mathf.Sin(Time.time * 46) * .018f, s.Shape.y); } else s.Shape = Vector2.one; return true;
            }
            if (!Scared) return false; s.Shape = Vector2.Lerp(s.Shape, Vector2.one, dt * 6); if (a.velocity.magnitude < .2f && PlayerController.I) s.Face(PlayerController.I.transform.position - body.position); if ((calm -= dt) > 0) return true;
            Scared = false; Calmed = true; s.Shape = Vector2.one; a.ResetPath(); bool seen = PlayerController.I && (PlayerController.I.transform.position - body.position).sqrMagnitude < 330; Call(body, seen ? Relief : Quiet, 1.1f, new Color(1, .96f, .86f)); if (seen && kind != Kind.Watch && Random.value < .6f) { if (hop <= 0) lifted = s.transform.localPosition; hop = Mathf.PI / 9 * Random.Range(2, 4); } return false;
        }
        void Cheer(Transform body) { if (Time.time < said) return; said = Time.time + Random.Range(4f, 9); Call(body, kind == Kind.Timid ? Fright : Brave, 1.6f, new Color(1, .9f, .74f)); }
        /// Safely behind a door: nothing more to say.
        public bool Hides => Scared && kind == Kind.Timid;
    }

    /// Picks who walks by, so that nobody near looks like anybody else.
    public static class Looks
    {
        static readonly string[] Shades = { "", "d", "~1", "~2", "d~1", "d~2" }, Few = { "", "~1", "~2" };
        static string[] Of(string[] bases, string[] own) => bases.SelectMany(b => Shades.Select(s => b + s)).Concat(own.SelectMany(b => Few.Select(s => b + s))).ToArray();
        /// Which cuts of clothes are worn in which place, so that no two towns have the same people in them. The same list as in Tools/make_region_folk.py, which makes the sheets.
        static readonly Dictionary<string, string> cuts = new Dictionary<string, string>
        {
            { "port", "F-001 F-002 F-005 F-006 M-001 M-003 M-007 M-008" },
            { "farm", "F-002 F-004 F-006 M-002 M-006 M-009 M-007" },
            { "coast", "F-001 F-003 F-005 M-002 M-004 M-006 M-005" },
            { "peak", "F-003 F-002 F-005 M-001 M-006 M-003 M-008" },
            { "dune", "F-004 F-005 F-001 F-003 M-001 M-004 M-005 M-008" },
            { "fen", "F-002 F-003 F-004 F-006 M-003 M-007 M-009 M-002" },
            { "wood", "F-005 F-001 M-004 M-006 M-001" }
        };
        static string Cuts(string p) => cuts.TryGetValue(p, out var c) ? c : Land.All.First(l => l.Dress == p && l.Cuts != null).Cuts;
        static readonly Dictionary<string, string[]> made = new Dictionary<string, string[]>();
        static string[] In(string kind, string scene, System.Func<string, IEnumerable<string>> how) { string p = GameData.Dress(scene), k = kind + p; return made.TryGetValue(k, out var a) ? a : made[k] = how(p).ToArray(); }
        static IEnumerable<string> Local(string p, IEnumerable<string> bases, params string[] own) => bases.SelectMany(b => new[] { b, b + "d" }).Concat(own).SelectMany(b => new[] { b + "~" + p + "1", b + "~" + p + "2" });
        public static string[] Folk(string scene) => In("folk", scene, p => Local(p, Cuts(p).Split(' ').Select(c => "Adult-" + c).Append("Old-F-001").Append("Old-M-001"), "Adult-F-b", "Adult-F-b", "Adult-M-b", "Adult-M-b", "Old-F-b", "Old-M-b"));
        public static string[] Kids(string scene) => In("kids", scene, p => Local(p, new[] { "Child-F-001", "Child-F-002", "Child-M-001", "Child-M-002" }, "Child-F-b", "Child-M-b"));
        public static string[] Watch(string scene) => In("watch", scene, p => new[] { "Fighter-M-02", "Fighter-M-02d", "Fighter-M-02b", "Fighter-F-02", "Fighter-F-02d", "Fighter-F-02b" }.Select(b => b + "~" + p + "1"));
        public static readonly string[] Rich = { "Noble-F-01", "Noble-F-01d", "Noble-F-01d~1", "Noble-F-02", "Noble-F-02d", "Noble-F-02d~1", "Noble-F-03", "Noble-F-03d", "Noble-F-03d~1", "Noble-M-01", "Noble-M-01d", "Noble-M-01~1", "Noble-M-01d~1", "Noble-M-02", "Noble-M-02d", "Noble-M-02~1", "Noble-M-02d~1" };
        public static readonly string[] Road = new[] { "Ranger-M-01", "Ranger-F-01", "Healer-M-01", "Healer-F-01" }.SelectMany(b => new[] { b, b + "d", b + "b" }).Concat(new[] { "Bard-M-01", "Bard-M-01d" }).Concat(Of(new[] { "Adult-M-003", "Adult-M-007", "Adult-F-004", "Old-M-002" }, new[] { "Adult-M-b", "Adult-F-b" })).ToArray();
        /// The cut of somebody's clothes and hair, whatever the colours: Adult-M-006d~2 and Adult-M-006 are the same cut.
        public static string Cut(string sheet) { int i = sheet.IndexOf('~'); if (i >= 0) sheet = sheet.Substring(0, i); return sheet.TrimEnd('d', 'b'); }
        public static string Pick(string[] from, Vector3 at)
        {
            string best = from[Random.Range(0, from.Length)]; float cost = 99; var here = CharacterSprite.All; for (int i = 0; i < 9 && cost > 0; i++)
            {
                string s = from[Random.Range(0, from.Length)], cut = Cut(s); float c = 0; foreach (var o in here) { if (!o || o.sheet == null) continue; float d = (o.transform.position - at).magnitude; if (o.sheet == s) c += d < 60 ? 6 : 2; else if (d < 26 && Cut(o.sheet) == cut) c += d < 9 ? 3 : 1; } if (c < cost) { cost = c; best = s; }
            }
            return best;
        }
    }
}
