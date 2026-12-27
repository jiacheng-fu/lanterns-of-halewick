using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RPG
{
    /// A child who wants to play hide and seek. Three hide, you look, and they are bad at keeping quiet.
    public class Seeker : Attraction
    {
        public static bool Playing; const float Limit = 80; class Kid { public CharacterSprite s; public NavMeshAgent a; public bool found; public float hint; } readonly List<Kid> kids = new List<Kid>(); CharacterSprite me; float left, call = 3; RectTransform sheet; TMPro.TMP_Text text;
        public IEnumerable<Vector3> Hiding => kids.Where(k => !k.found && k.s).Select(k => k.s.transform.parent.position); static readonly string[] Sheets = { "Child-F-001", "Child-M-001", "Child-F-002", "Child-M-002" }, Giggles = { "Hihi!", "Shh!", "*giggle*", "Don't breathe!" };
        bool Day => DayNight.Hour > 7 && DayNight.Hour < 19.5f; public override string Prompt => "Play hide and seek"; public override string Badge => null; public override bool Usable => base.Usable && !Playing && Day && S.Fresh(id, 12) && Happenings.I && !Happenings.I.Thief; public override bool Waiting => Usable;
        void Awake() { id = Region + "_seek"; kind = "seek"; } void Start() { me = Happenings.Person("Child", Sheets[Random.Range(0, 4)], transform.position, transform, out _); me.Glances = true; }
        protected override void OnDisable() { base.OnDisable(); if (sheet) Destroy(sheet.gameObject); if (kids.Count > 0) Playing = false; }
        public override void Interact() => Game.I.Run(Ask());
        IEnumerator Ask()
        {
            Face(transform.position); me.Face(PlayerController.I.transform.position - transform.position); var face = SpriteBank.Face(me.sheet); yield return UI.Say("Child", face, new[] { "Do you want to play hide and seek? There are three of us and we are EXTREMELY good at it." }); yield return UI.Choose(new[] { new Option("Count to ten"), new Option("Not now") }, new Rect(1090, 620, 600, 130)); if (UI.Choice != 0) yield break;
            if (!Hide()) { yield return UI.Say("Child", face, new[] { "Oh. Everywhere good is taken. Later!" }); yield break; } yield return UI.Say("Child", face, new[] { "No peeking! One, two, three, seven, TEN!" }); Playing = true; left = Limit; Sound.Play("quest", .6f); sheet = UI.Page("Seek"); var box = UI.Panel(sheet, new Rect(770, 40, 380, 66)); text = UI.Label(box, "", 28, new Rect(0, 14, 380, 40), TMPro.TextAlignmentOptions.Center);
        }
        bool Hide()
        {
            kids.Clear(); var at = new List<(Vector3 p, float good)>(); for (int i = 0; i < 400 && at.Count < 26; i++)
            {
                var o = Random.insideUnitCircle.normalized * Random.Range(8, 26f); if (!NavMesh.SamplePosition(transform.position + new Vector3(o.x, 0, o.y), out var h, 3, NavMesh.AllAreas) || !Crowd.Town(h.position) || !Happenings.I.Free(h.position, .05f, out _) || !Zone.Route(transform.position, h.position, way) || Length() > 38) continue;
                NavMesh.FindClosestEdge(h.position, out var e, NavMesh.AllAreas); int snug = Physics.OverlapSphereNonAlloc(h.position + Vector3.up, 1.5f, touch, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore); at.Add((h.position, snug * 2 - e.distance * 3 + Random.value * 2));
            }
            foreach (var (p, _) in at.OrderByDescending(a => a.good)) { if (kids.Count == 3) break; if (kids.Any(k => (k.s.transform.parent.position - p).sqrMagnitude < 60)) continue; var c = Happenings.Person("Hiding child", Sheets[kids.Count + (Sheets[kids.Count] == me.sheet ? 1 : 0) & 3], p, transform, out var a, 3.4f); c.Shape = new Vector2(1.05f, .82f); kids.Add(new Kid { s = c, a = a, hint = Random.Range(3, 7f) }); }
            if (kids.Count == 3) return true; foreach (var k in kids) Destroy(k.s.transform.parent.gameObject); kids.Clear(); return false;
        }
        readonly List<Vector3> way = new List<Vector3>(); float Length() { float l = 0; for (int i = 1; i < way.Count; i++) l += (way[i] - way[i - 1]).magnitude; return l; }
        static readonly Collider[] touch = new Collider[24];
        protected override void Update()
        {
            base.Update(); if (!me || !PlayerController.I) return; var p = PlayerController.I.transform.position; bool open = Playing && kids.Count > 0 || Day; me.GetComponent<Renderer>().enabled = open; if (Combat.Paused) { if (sheet) sheet.gameObject.SetActive(false); return; } float dt = Time.deltaTime;
            if (kids.Count == 0 || !Playing) { if (open && Usable && Far < 13 && (call -= dt) < 0) { call = Random.Range(7, 13f); CombatHud.Say(transform.position + Vector3.up, "Do you want to play?", new Color(1, .96f, .86f), .85f); } foreach (var k in kids) if (k.s) k.s.Velocity = k.a.velocity; return; }
            if (sheet) sheet.gameObject.SetActive(true); left -= dt; int hid = kids.Count(k => !k.found); if (text) text.text = $"Still hiding: {hid}    <color=#8F2F22>{Mathf.CeilToInt(Mathf.Max(0, left))}</color>";
            foreach (var k in kids)
            {
                k.s.Velocity = k.a.velocity; if (k.found) continue; var at = k.s.transform.parent.position; float d = (at - p).magnitude; if (d < 1.9f) { k.found = true; k.s.Shape = Vector2.one; k.a.SetDestination(transform.position + (at - transform.position).normalized * 1.4f); CombatHud.Say(at + Vector3.up, "You found me!", new Color(1, .95f, .7f)); Sound.Play("pickup", .7f); Combat.Burst(at + Vector3.up * .7f, UI.Gold, 14, 2, .15f); continue; }
                if ((k.hint -= dt) < 0) { k.hint = Random.Range(4, 8f) * (left < 30 ? .6f : 1); if (d < 19) CombatHud.Say(at + Vector3.up * .8f, Giggles[Random.Range(0, Giggles.Length)], new Color(1, .96f, .86f), .8f); }
            }
            if (hid > 0 && left > 0 && Far < 62 && !Game.I.Fighting) return; Playing = false; Destroy(sheet.gameObject); if (hid > 0) foreach (var k in kids.Where(k => !k.found)) { k.s.Shape = Vector2.one; k.a.SetDestination(transform.position); } StartCoroutine(Over(hid == 0));
        }
        IEnumerator Over(bool won)
        {
            var face = SpriteBank.Face(me.sheet); S.Stamp(id); if (won) { S.Count("seek", 1); S.Best("seektime", Mathf.CeilToInt(left)); while (Game.I.Busy) yield return null; Game.I.Run(Reward(face)); } else UI.Toast("The children win this time", "t_save"); yield return new WaitForSeconds(14); foreach (var k in kids) if (k.s) Destroy(k.s.transform.parent.gameObject); kids.Clear();
        }
        IEnumerator Reward(Sprite face) { yield return UI.Say("Child", face, new[] { "You found ALL of us! Nobody ever looks there.", "You can have this. It was in a drain, but we washed it." }); Prize(Tier(transform.position), left > Limit / 2 ? 2 : 1, "The children give you"); }
    }
}
