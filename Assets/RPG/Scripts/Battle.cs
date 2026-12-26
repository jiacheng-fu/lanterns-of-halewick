using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG
{
    /// One combatant. Rules only, no visuals, so battles can be simulated in tests.
    public class Unit
    {
        public string name; public Member member; public EnemyDef foe; public int hp, maxHp, atk, mag, def, spd, shield, bp = 1, broken, atkTurns, defTurns; public float atkUp, defUp; public bool guard, boosted;
        public HashSet<Element> known = new HashSet<Element>();
        public bool Alive => hp > 0; public bool Hero => member != null;
        // view
        public Image img, bar; public TMP_Text label, weak; public Vector2 home;
        public static Unit From(Member m) => new Unit { member = m, name = m.Def.name, hp = m.hp, maxHp = m.MaxHp, atk = m.Atk, mag = m.Mag, def = m.Defense, spd = m.Spd };
        public static Unit From(EnemyDef e, string n) => new Unit { foe = e, name = n, hp = e.hp, maxHp = e.hp, atk = e.atk, mag = e.mag, def = e.def, spd = e.spd, shield = e.shield };
    }

    public static class Rules
    {
        /// Damage for one hit. Also chips the shield and triggers a Break.
        public static int Strike(Unit a, Unit t, float power, Element? e, bool magic, float roll, out bool weak, out bool broke)
        {
            weak = broke = false; float stat = magic ? a.mag : a.atk; if (a.atkTurns > 0) power *= 1 + a.atkUp;
            float d = Mathf.Max(1, stat * 2.1f - t.def * 1.05f) * power * roll;
            if (t.foe != null && e.HasValue && t.foe.weak.Contains(e.Value))
            {
                weak = true; t.known.Add(e.Value); d *= 1.35f;
                if (t.broken == 0 && t.shield > 0 && --t.shield == 0) { t.broken = 2; broke = true; }
            }
            if (t.broken > 0) d *= 1.8f; if (t.guard) d *= .5f; if (t.defTurns > 0) d *= 1 - t.defUp;
            int n = Mathf.Max(1, Mathf.RoundToInt(d)); t.hp = Mathf.Max(0, t.hp - n); return n;
        }
        public static List<Unit> Order(IEnumerable<Unit> u) => u.Where(x => x.Alive).OrderByDescending(x => x.spd + Random.Range(0f, 4f)).ToList();
        public static void StartRound(IEnumerable<Unit> us, bool first)
        {
            foreach (var u in us)
            {
                if (!u.Alive) continue; if (first) continue;
                if (u.Hero && !u.boosted) u.bp = Mathf.Min(5, u.bp + 1); u.boosted = false; u.guard = false;
                if (u.atkTurns > 0) u.atkTurns--; if (u.defTurns > 0) u.defTurns--;
                if (u.broken > 0 && --u.broken == 0) u.shield = u.foe.shield;
            }
        }
    }

    public class Battle : MonoBehaviour
    {
        public static Battle I; public bool Won { get; private set; } public bool AutoPlay;
        List<Unit> heroes, foes; RectTransform page, stage; TMP_Text banner, turns; readonly Dictionary<Unit, (TMP_Text hp, Image bar, Image sp, TMP_Text bp)> cards = new Dictionary<Unit, (TMP_Text, Image, Image, TMP_Text)>();
        bool over, fled; RenderTexture back; int boost;
        GameState S => Game.I.State;
        static WaitForSecondsRealtime Wait(float t) => new WaitForSecondsRealtime(t / TestSpeed);
        /// Tests only: shortens the pauses between actions.
        public static float TestSpeed = 1; public string Status => string.Join(", ", (foes ?? new List<Unit>()).Concat(heroes ?? new List<Unit>()).Select(u => $"{u.name} {u.hp}/{u.maxHp}"));

        public IEnumerator Fight(string[] group, bool boss)
        {
            I = this; heroes = S.party.Select(Unit.From).ToList();
            foes = group.Select((g, i) => { var d = GameData.Enemies[g]; bool dup = group.Count(x => x == g) > 1; return Unit.From(d, dup ? $"{d.name} {(char)('A' + group.Take(i).Count(x => x == g))}" : d.name); }).ToList();
            over = fled = Won = false; Build(); yield return UI.Fade(0, .3f); banner.text = boss ? foes[0].name : "Enemies approach!"; yield return Wait(1.1f);
            for (int round = 0; !over; round++)
            {
                Rules.StartRound(heroes.Concat(foes), round == 0); Refresh(); var order = Rules.Order(heroes.Concat(foes));
                for (int k = 0; k < order.Count && !over; k++)
                {
                    var u = order[k]; if (!u.Alive) continue;
                    turns.text = string.Join("   ", order.Skip(k).Where(x => x.Alive).Select((x, i) => $"<color={(x.Hero ? "#9FD3FF" : "#FFB0A0")}>{(i == 0 ? "<b>" + x.name + "</b>" : x.name)}</color>"));
                    if (u.broken > 0) { banner.text = $"{u.name} is broken!"; yield return Wait(.5f); continue; }
                    if (u.Hero) yield return HeroTurn(u); else yield return FoeTurn(u);
                    Refresh(); if (foes.All(f => !f.Alive)) { Won = true; over = true; } else if (heroes.All(h => !h.Alive) || fled) over = true;
                }
            }
            foreach (var h in heroes) { h.member.hp = h.hp; h.member.Clamp(); }
            if (Won) yield return Victory(); else if (!fled) { banner.text = "The party has fallen..."; yield return Wait(1.8f); }
            yield return UI.Fade(1, .3f); Destroy(page.gameObject); if (back) { back.Release(); Destroy(back); }
        }
        public bool Fled => fled;

        void Build()
        {
            cards.Clear(); page = UI.Page("Battle"); var cam = Camera.main;
            var bg = UI.Node("Back", page); bg.anchorMin = bg.anchorMax = new Vector2(.5f, .5f); bg.sizeDelta = new Vector2(3840, 1080); bg.gameObject.AddComponent<Image>().color = new Color(.05f, .06f, .1f);
            var view = UI.Node("View", page); view.anchorMin = view.anchorMax = new Vector2(.5f, .5f); view.sizeDelta = new Vector2(2560, 1440); var raw = view.gameObject.AddComponent<RawImage>();
            if (cam != null)
            {
                back = new RenderTexture(480, 270, 24) { filterMode = FilterMode.Bilinear }; var old = cam.targetTexture;
                var vis = PlayerController.I ? PlayerController.I.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToArray() : new Renderer[0]; foreach (var r in vis) r.enabled = false;
                cam.targetTexture = back; cam.Render(); cam.targetTexture = old; foreach (var r in vis) r.enabled = true; raw.texture = back;
            }
            raw.color = new Color(.62f, .62f, .72f);
            var ground = UI.Node("Shade", page); ground.anchorMin = ground.anchorMax = new Vector2(.5f, 0); ground.pivot = new Vector2(.5f, 0); ground.sizeDelta = new Vector2(3840, 330); ground.gameObject.AddComponent<Image>().color = new Color(.03f, .04f, .08f, .72f);
            stage = UI.Node("Stage", page); UI.Stretch(stage);
            for (int i = 0; i < foes.Count; i++)
            {
                var f = foes[i]; var sp = SpriteBank.Monster(f.foe.sprite); float sc = f.foe.boss ? 6.2f : 4.6f; var size = sp ? new Vector2(sp.rect.width, sp.rect.height) * sc : new Vector2(200, 200);
                f.home = new Vector2(f.foe.boss ? 560 : 330 + i * 300 - (i % 2) * 40, 700 - (i % 2) * 70); Shade(f.home, size.x * .8f); f.img = Pic(sp, f.home, size);
                f.label = UI.Label(stage, f.name, 25, new Rect(f.home.x - 200, f.home.y + 10, 400, 34), TextAlignmentOptions.Center); f.bar = UI.Bar(stage, new Rect(f.home.x - 75, f.home.y + 46, 150, 9), 1, new Color(.9f, .38f, .32f));
                f.weak = UI.Label(stage, "", 23, new Rect(f.home.x - 220, f.home.y + 58, 440, 34), TextAlignmentOptions.Center, UI.Gold);
            }
            for (int i = 0; i < heroes.Count; i++)
            {
                var h = heroes[i]; var sp = SpriteBank.Walk(h.member.Def.sprite)[10]; h.home = new Vector2(1310 + i * 135, 610 + (i % 2) * 105); Shade(h.home, 110); h.img = Pic(sp, h.home, new Vector2(24, 32) * 5.4f);
                var b = UI.Panel(page, new Rect(1130 + (i % 2) * 385, 822 + (i / 2) * 124, 372, 116)); UI.Label(b, h.name, 27, new Rect(16, 6, 180, 36), TextAlignmentOptions.TopLeft, UI.Gold);
                var t = UI.Label(b, "", 23, new Rect(16, 40, 340, 32)); var bp = UI.Label(b, "", 25, new Rect(180, 7, 174, 34), TextAlignmentOptions.TopRight, new Color(1, .6f, .25f));
                cards[h] = (t, UI.Bar(b, new Rect(16, 76, 334, 11), 1, new Color(.4f, .8f, .42f)), UI.Bar(b, new Rect(16, 92, 334, 8), 1, new Color(.4f, .62f, .95f)), bp);
            }
            banner = UI.Label(page, "", 38, new Rect(360, 84, 1200, 56), TextAlignmentOptions.Center, UI.Gold); turns = UI.Label(page, "", 25, new Rect(160, 34, 1600, 40), TextAlignmentOptions.Center); Refresh();
        }
        Image Pic(Sprite s, Vector2 foot, Vector2 size) => UI.Picture(stage, s, new Rect(foot.x - size.x / 2, foot.y - size.y, size.x, size.y));
        void Shade(Vector2 foot, float w) { var r = UI.Node("Shadow", stage); UI.Put(r, new Rect(foot.x - w / 2, foot.y - 9, w, 16)); r.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, .35f); }
        void Refresh()
        {
            foreach (var f in foes)
            {
                f.img.color = f.Alive ? f.broken > 0 ? new Color(.55f, .6f, .85f) : Color.white : Color.clear; UI.SetBar(f.bar, (float)f.hp / f.maxHp); f.bar.transform.parent.gameObject.SetActive(f.Alive); f.label.enabled = f.weak.enabled = f.Alive;
                f.weak.text = f.broken > 0 ? "BREAK" : $"Shield {f.shield}   " + string.Join(" ", f.foe.weak.Select(w => f.known.Contains(w) ? w.ToString() : "?"));
            }
            foreach (var h in heroes) { var c = cards[h]; c.hp.text = $"HP {h.hp}/{h.maxHp}   SP {h.member.sp}/{h.member.MaxSp}"; UI.SetBar(c.bar, (float)h.hp / h.maxHp); UI.SetBar(c.sp, (float)h.member.sp / h.member.MaxSp); c.bp.text = "BP " + new string('|', h.bp); h.img.color = h.Alive ? Color.white : new Color(.4f, .4f, .5f, .6f); }
        }

        IEnumerator HeroTurn(Unit u)
        {
            boost = 0; var m = u.member; yield return Slide(u, -46);
            if (AutoPlay) { yield return Hit(u, foes.First(f => f.Alive), 1, m.Def.weapon, false, 1); yield return Slide(u, 0); yield break; }
            var area = new Rect(140, 790, 440, 280); int at = 0;
            while (true)
            {
                void Show() => banner.text = $"{u.name}'s turn    Boost {boost}/{Mathf.Min(3, u.bp)}  (Q / R)"; Show();
                bool Extra() { if (Input.GetKeyDown(KeyCode.R) && boost < Mathf.Min(3, u.bp)) { boost++; Show(); } if (Input.GetKeyDown(KeyCode.Q) && boost > 0) { boost--; Show(); } return false; }
                bool boss = foes.Any(f => f.foe.boss);
                yield return UI.Choose(new[] { new Option("Attack", Weapon(m).ToString()), new Option("Skills"), new Option("Items"), new Option("Defend"), new Option("Flee", null, !boss) }, area, false, null, null, at, page, Extra); at = UI.Choice;
                if (at == 0)
                {
                    yield return PickFoe(); if (UI.Choice < 0) continue; var t = foes.Where(f => f.Alive).ElementAt(UI.Choice); int n = 1 + boost; Spend(u);
                    for (int i = 0; i < n && t.Alive; i++) yield return Hit(u, t, 1, Weapon(m), false, 1); break;
                }
                if (at == 1)
                {
                    var sk = m.Skills.ToList(); yield return UI.Choose(sk.Select(s => new Option(s.name, s.cost + " SP", m.sp >= s.cost)).ToList(), new Rect(140, 790, 600, 280), true, i => banner.text = sk[i].desc, null, 0, page, Extra); if (UI.Choice < 0) continue;
                    var k = sk[UI.Choice]; List<Unit> ts;
                    if (k.target == Target.Enemy) { yield return PickFoe(); if (UI.Choice < 0) continue; ts = new List<Unit> { foes.Where(f => f.Alive).ElementAt(UI.Choice) }; }
                    else if (k.target == Target.Ally) { yield return PickHero(h => h.Alive); if (UI.Choice < 0) continue; ts = new List<Unit> { heroes[UI.Choice] }; }
                    else ts = (k.target == Target.AllEnemies ? foes : heroes).Where(x => x.Alive).ToList();
                    m.sp -= k.cost; float mul = 1 + .75f * boost; int extraTurns = boost; Spend(u); banner.text = k.name; Refresh(); yield return Wait(.35f);
                    if (k.heal) foreach (var t in ts) { int v = Mathf.RoundToInt((u.mag * k.power + 14) * mul); t.hp = Mathf.Min(t.maxHp, t.hp + v); Pop(t, "+" + v, new Color(.5f, 1, .55f)); }
                    else if (k.buffAtk > 0 || k.buffDef > 0) foreach (var t in ts) { if (k.buffAtk > 0) { t.atkUp = k.buffAtk; t.atkTurns = 3 + extraTurns; } else { t.defUp = k.buffDef; t.defTurns = 3 + extraTurns; } Pop(t, k.buffAtk > 0 ? "Attack up" : "Defence up", UI.Gold); }
                    else for (int i = 0; i < k.hits; i++) foreach (var t in ts.Where(x => x.Alive)) yield return Hit(u, t, k.power * mul, k.element, k.magic, ts.Count);
                    yield return Wait(.4f); break;
                }
                if (at == 2)
                {
                    var its = S.items.Where(i => GameData.Items[i.id].kind == ItemKind.Consumable).ToList(); yield return UI.Choose(its.Select(i => new Option(GameData.Items[i.id].name, "x" + i.count)).ToList(), new Rect(140, 790, 600, 280), true, i => banner.text = GameData.Items[its[i].id].desc, null, 0, page); if (UI.Choice < 0) continue; var it = GameData.Items[its[UI.Choice].id];
                    yield return PickHero(h => it.revive ? !h.Alive : h.Alive); if (UI.Choice < 0) continue; var t = heroes[UI.Choice]; S.Remove(it.id); t.hp = Mathf.Min(t.maxHp, t.hp + it.hp); t.member.sp = Mathf.Min(t.member.MaxSp, t.member.sp + it.sp); Pop(t, it.name, new Color(.5f, 1, .55f)); yield return Wait(.5f); break;
                }
                if (at == 3) { u.guard = true; banner.text = u.name + " defends."; yield return Wait(.4f); break; }
                if (at == 4) { if (Random.value < .65f) { fled = true; banner.text = "Got away!"; } else banner.text = "Couldn't escape!"; yield return Wait(.8f); break; }
            }
            yield return Slide(u, 0);
        }
        static Element Weapon(Member m) => string.IsNullOrEmpty(m.weapon) ? m.Def.weapon : GameData.Items[m.weapon].element;
        void Spend(Unit u) { if (boost > 0) { u.bp -= boost; u.boosted = true; } }
        IEnumerator PickFoe() { var l = foes.Where(f => f.Alive).ToList(); yield return UI.Choose(l.Select(f => new Option(f.name, "Shield " + f.shield)).ToList(), new Rect(140, 790, 600, 280), true, i => { Refresh(); l[i].img.color = new Color(1, .85f, .45f); }, null, 0, page); Refresh(); }
        IEnumerator PickHero(System.Func<Unit, bool> ok) { yield return UI.Choose(heroes.Select(h => new Option(h.name, $"HP {h.hp}/{h.maxHp}", ok(h))).ToList(), new Rect(140, 790, 600, 280), true, null, null, 0, page); }

        IEnumerator FoeTurn(Unit u)
        {
            yield return Slide(u, 50); var live = heroes.Where(h => h.Alive).ToList(); bool sp = u.foe.special != null && Random.value < (u.foe.boss ? .42f : .3f);
            banner.text = sp ? $"{u.name}: {u.foe.special}" : u.name + " attacks!"; yield return Wait(.45f); bool magic = u.mag > u.atk;
            if (sp && u.foe.specialAll) foreach (var h in live) yield return Hit(u, h, u.foe.specialPower * .8f, null, magic, live.Count); else yield return Hit(u, live[Random.Range(0, live.Count)], sp ? u.foe.specialPower : 1, null, magic, 1);
            yield return Slide(u, 0);
        }
        IEnumerator Hit(Unit a, Unit t, float power, Element? e, bool magic, int crowd)
        {
            int n = Rules.Strike(a, t, power, e, magic, Random.Range(.92f, 1.08f), out bool weak, out bool broke); Pop(t, n.ToString(), weak ? UI.Gold : Color.white, weak ? 56 : 44);
            Refresh(); t.img.color = new Color(1, .35f, .3f); var r = t.img.rectTransform; var p = r.anchoredPosition; for (float s = 0; s < .16f; s += Time.unscaledDeltaTime) { r.anchoredPosition = p + Random.insideUnitCircle * 12; yield return null; } r.anchoredPosition = p; Refresh();
            if (broke) { banner.text = "BREAK!"; yield return Wait(.45f); } yield return Wait(crowd > 1 ? .06f : .22f);
        }
        IEnumerator Slide(Unit u, float dx) { var r = u.img.rectTransform; float from = r.anchoredPosition.x, to = u.home.x - r.sizeDelta.x / 2 + dx; for (float t = 0; t < .14f; t += Time.unscaledDeltaTime) { r.anchoredPosition = new Vector2(Mathf.Lerp(from, to, t / .14f), r.anchoredPosition.y); yield return null; } r.anchoredPosition = new Vector2(to, r.anchoredPosition.y); }
        void Pop(Unit t, string s, Color c, float size = 40) => StartCoroutine(Float(UI.Label(stage, s, size, new Rect(t.home.x - 200 + Random.Range(-25, 25), t.home.y - 230, 400, 70), TextAlignmentOptions.Center, c)));
        IEnumerator Float(TMP_Text l) { for (float t = 0; t < .9f && l; t += Time.unscaledDeltaTime) { l.rectTransform.anchoredPosition += Vector2.up * 75 * Time.unscaledDeltaTime; l.alpha = Mathf.Clamp01((.9f - t) * 3); yield return null; } if (l) Destroy(l.gameObject); }

        IEnumerator Victory()
        {
            int xp = foes.Sum(f => f.foe.xp), gold = foes.Sum(f => f.foe.gold); S.gold += gold; var log = new List<string> { $"Victory! Gained {xp} XP and {gold} gold." };
            foreach (var f in foes) { S.Advance(Goal.Kill, f.foe.id); if (f.foe.drop != null && Random.value <= f.foe.dropChance) { S.Add(f.foe.drop); log.Add($"{f.name} dropped {GameData.Items[f.foe.drop].name}."); } }
            foreach (var m in S.party) { if (m.hp <= 0) m.hp = 1; if (m.GainXp(xp) > 0) log.Add($"{m.Def.name} reached level {m.level}!"); }
            GameState.Notify(); banner.text = "Victory!"; if (AutoPlay) { yield return Wait(.2f); yield break; } yield return UI.Say(null, null, log);
        }
    }
}
