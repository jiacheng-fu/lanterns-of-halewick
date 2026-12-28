using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace RPG
{
    /// A straw man on a post that teaches fighting by doing it: hit, dodge, use a skill, break a guard. Nothing here can hurt you.
    public class Practice : Attraction
    {
        public static Practice I; public NavMeshObstacle post; public int Stage { get; private set; } = -1; SpriteRenderer straw; FieldEnemy foe; RectTransform page; TMP_Text head, body; Image[] pips; bool on; int hits, stunned; float shake; string note;
        public override string Prompt => "Practise with the straw man"; public override bool Usable => base.Usable && !on; public bool Running => on; public FieldEnemy Foe => foe;
        protected override void OnEnable() { base.OnEnable(); I = this; } protected override void OnDisable() { base.OnDisable(); if (page) Destroy(page.gameObject); if (I == this) I = null; }
        void Start() { straw = new GameObject("Straw man").AddComponent<SpriteRenderer>(); straw.transform.SetParent(transform, false); straw.sprite = SpriteBank.Monster("dummy"); straw.sharedMaterial = new Material(Shader.Find("RPG/SpriteLit")); straw.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; }
        protected override void Update() { base.Update(); var cam = Camera.main; if (!cam || !straw || !straw.sprite) return; float k = 1.75f / (straw.sprite.rect.height / SpriteBank.PixelsPerUnit); straw.transform.localScale = new Vector3(k, k * CameraRig.Tall(cam, transform.position), k); straw.transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0); straw.enabled = !on; }
        public override void Interact() => Game.I.Run(Ask());
        IEnumerator Ask()
        {
            Face(transform.position); yield return UI.Say("The straw man", null, new[] { S.Flag("practised") ? "The straw man has been restuffed. It looks ready. It looks smug." : "A sack of straw on a post, with a pot for a helmet. The harbour guard learns on it. It cannot hurt you, and you cannot hurt it." });
            yield return UI.Choose(new[] { new Option("Practise", "about a minute"), new Option("Not now") }, new Rect(1090, 620, 600, 130)); if (UI.Choice == 0) Begin();
        }
        public void Begin() { if (!on) StartCoroutine(Drill()); }

        void Board() { page = UI.Node("Practice", UI.Hud); page.anchorMin = page.anchorMax = page.pivot = new Vector2(.5f, 1); page.anchoredPosition = new Vector2(0, -120); page.sizeDelta = new Vector2(760, 176); var g = UI.Glass(page, new Rect(0, 0, 760, 176)); head = UI.Title(g, "", 30, new Rect(34, 16, 560, 46)); body = UI.Label(g, "", 27, new Rect(34, 62, 694, 100)); body.enableAutoSizing = true; body.fontSizeMin = 20; body.fontSizeMax = body.fontSize; pips = Enumerable.Range(0, 3).Select(i => UI.Block(g, new Rect(610 + i * 38, 24, 28, 28), Color.black, "disc")).ToArray(); }
        void Tell(int stage, string title, string text) { Stage = stage; note = null; head.text = $"{stage + 1} of 5   {title}"; body.text = Coach.Tint(text); Pips(0, 0); }
        void Pips(int n, int of) { for (int i = 0; i < 3; i++) { pips[i].enabled = i < of; pips[i].color = i < n ? UI.Gold : new Color(0, 0, 0, .55f); } }
        bool Gone => !foe || Far > 15 || !PlayerController.I; IEnumerator Beat(float t) { while (t > 0 && !Gone) { if (!Combat.Paused) t -= Time.deltaTime; yield return null; } }
        static string Key(string k, string pad) => $"<color=#FFD680>{Coach.Key(k, pad)}</color>";
        void Good() { Sound.Play("confirm", .7f); if (foe) CombatHud.Say(foe.transform.position + Vector3.up * 2.2f, "Good!", UI.Gold, 1.2f); }

        IEnumerator Drill()
        {
            on = true; post.enabled = false; hits = stunned = 0; for (float t = 0; t < .35f; t += Time.deltaTime) yield return null;
            var weak = new List<Element>(); foreach (var h in S.party.OrderBy(m => m.id != S.leader)) { weak.Add(string.IsNullOrEmpty(h.weapon) ? h.Def.weapon : GameData.Items[h.weapon].element); weak.AddRange(h.Skills.Where(s => s.power > 0 && !s.heal).Select(s => s.element)); }
            var def = new EnemyDef { id = "dummy", name = "The straw man", sprite = "dummy", hp = 9000, atk = 1, shield = 3, weak = weak.Distinct().Take(4).ToArray(), height = 1.75f, voice = "m_goblin" }; foe = Combat.Spawn(def, transform.position, null); if (!foe) { End(); yield break; } foe.Straw = true; foreach (var e in def.weak) foe.known.Add(e); foe.Struck = (by, broke) => { if (foe) Combat.Burst(foe.transform.position + Vector3.up * 1.05f, new Color(.86f, .7f, .36f), broke ? 14 : 8, 2.6f, .09f); if (!by || !by.Leader) return; hits++; if (broke) stunned++; };
            bool used = false; System.Action<Hero, SkillDef> cast = (h, s) => used |= h.Leader; Hero.Used += cast; Board(); foreach (var m in S.party) m.Restore();

            Tell(0, "Hit it", $"{Key("Left click", "X")} swings your weapon. {Armoury.How}."); while (!Gone && hits < 3) { Pips(hits, 3); foe.shield = 3; yield return null; } if (Gone) { End(cast); yield break; } Pips(3, 3); Good(); yield return Beat(.9f);

            Tell(1, "Get out of the way", $"A <color=#FF8A70>red shape</color> shows where a blow will land. Press {Key("Space", "B")} to roll out before it fills up. Nothing can touch you while you roll."); int clean = 0; yield return Beat(1.2f); while (!Gone && clean < 2)
            {
                var p = PlayerController.I; var d = Combat.Flat(p.transform.position - foe.transform.position); if (d.magnitude > 9) { if (note == null) body.text = note = "Come a little closer to it."; yield return Beat(.3f); continue; } bool hit = false, over = false, rolled = false; float time = clean == 0 ? 1.7f : 1.3f; foe.Swing(d.sqrMagnitude > .01f ? d.normalized : Vector3.forward, d.magnitude + 2.2f, time, m => { over = true; hit = PlayerController.I && m.Covers(PlayerController.I.transform.position) && !PlayerController.I.Hero.Dodging; });
                for (float t = 0; !over && !Gone && t < 6; t += Time.deltaTime) { rolled |= p && p.Hero.Dodging; foe.shield = 3; yield return null; } if (Gone) break;
                if (hit) { CameraRig.Kick(.15f); Sound.Any("hit", 3, .4f); CombatHud.Say(PlayerController.I.transform.position + Vector3.up, "Hit!", new Color(1, .5f, .4f), 1.2f); body.text = Coach.Tint($"That one would have hurt. Watch the red fill up, then press {Key("Space", "B")} and a direction."); } else if (rolled) { clean++; Good(); } else body.text = $"Walking away works too. Now try it with a roll: {Key("Space", "B")}."; Pips(clean, 2); yield return Beat(1.5f);
            }
            if (Gone) { End(cast); yield break; }

            var sk = PlayerController.I.Hero.M.Skills.FirstOrDefault(); Tell(2, "Use a skill", $"{Key("Q", "LB and X")} is {(sk != null ? sk.name : "your first skill")}. Skills use up SP, the blue bar. Hitting things fills it again."); used = false; while (!Gone && !used) { Pips(0, 1); foe.shield = 3; var m = PlayerController.I.Hero.M; if (m != null && sk != null && m.sp < m.Cost(sk)) m.sp = m.Cost(sk); yield return null; } if (Gone) { End(cast); yield break; } Pips(1, 1); Good(); yield return Beat(1.4f);

            Again: Tell(3, "Break its guard", "The <color=#FFD680>number</color> over its head is its guard. The small pictures are what it is weak to. Every hit of that kind takes 1 off. Get it to 0."); foe.shield = 3; while (!Gone && !foe.Broken) { Pips(3 - foe.shield, 3); yield return null; } if (Gone) { End(cast); yield break; } Pips(3, 3);
            Tell(4, "Now hit it hard", "Its guard is broken: it cannot move, and takes 80% more damage. This is the moment for your best skill. Every foe has a guard, and so does every boss."); stunned = 0; while (!Gone && foe.Broken && stunned < 3) { Pips(stunned, 3); yield return null; } if (Gone) { End(cast); yield break; } if (stunned == 0) { body.text = "Its guard is back up. Break it again, then strike while it cannot move."; yield return Beat(1.8f); goto Again; }
            Pips(3, 3); Good(); yield return Beat(1); bool first = !S.Flag("practised"); End(cast); foreach (var f in new[] { "practised", "lesson_fight", "lesson_break" }) S.SetFlag(f); foreach (var m in S.party) m.Restore(); Sound.Play("quest", .8f);
            if (first) { S.Add("potion", 2); foreach (var m in S.party) m.GainXp(25); UI.Toast("Practice done. +25 XP, 2 " + GameData.Items["potion"].name + "s", "t_skills"); } else UI.Toast("Practice done", "t_skills"); GameState.Notify();
        }
        void End(System.Action<Hero, SkillDef> cast = null) { if (cast != null) Hero.Used -= cast; on = false; Stage = -1; if (post) post.enabled = true; if (page) Destroy(page.gameObject); if (foe) Destroy(foe.gameObject); foe = null; }
    }
}
