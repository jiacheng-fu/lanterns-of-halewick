using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace RPG
{
    public static class Menus
    {
        static GameState S => Game.I.State;
        static readonly Rect List = new Rect(460, 130, 660, 780), Side = new Rect(1140, 130, 640, 780);
        static string Stats(ItemDef i)
        {
            var p = new List<string>(); void A(string n, int v) { if (v != 0) p.Add($"{n} {(v > 0 ? "+" : "")}{v}"); }
            if (i.kind != ItemKind.Consumable) { A("HP", i.hp); A("SP", i.sp); } A("Attack", i.atk); A("Magic", i.mag); A("Defence", i.def); A("Speed", i.spd);
            if (i.onlyFor != null) p.Add("For " + GameData.Members[i.onlyFor].name); return string.Join("\n", p);
        }

        public static IEnumerator Main()
        {
            int at = 0;
            while (true)
            {
                var pg = UI.Page("Party"); DrawParty(pg);
                yield return UI.Choose(new[] { new Option("Items"), new Option("Equipment"), new Option("Skills"), new Option("Quests"), new Option("Save"), new Option("Quit to title"), new Option("Close") }, new Rect(140, 130, 300, 380), true, null, null, at);
                Object.Destroy(pg.gameObject); at = Mathf.Max(0, UI.Choice);
                switch (UI.Choice)
                {
                    case 0: yield return Items(); break;
                    case 1: yield return Equipment(); break;
                    case 2: yield return Skills(); break;
                    case 3: yield return Quests(); break;
                    case 4: Game.I.Save(); UI.Toast("Game saved."); break;
                    case 5:
                        yield return UI.Choose(new[] { new Option("Keep playing"), new Option("Quit without saving") }, new Rect(710, 460, 500, 190), true, null, "Unsaved progress is lost.");
                        if (UI.Choice == 1) { Game.I.ToTitle(); yield break; }
                        break;
                    default: yield break;
                }
            }
        }
        static void DrawParty(Transform pg)
        {
            var b = UI.Panel(pg, new Rect(460, 130, 1320, 780)); int k = 0;
            foreach (var m in S.party)
            {
                float y = 20 + 186 * k++; UI.Picture(b, SpriteBank.Face(m.Def.sprite), new Rect(24, y, 150, 160));
                UI.Label(b, $"{m.Def.name}  <size=26><color=#999>{m.Def.role}</color></size>", 38, new Rect(200, y, 600, 50), TextAlignmentOptions.TopLeft, UI.Gold);
                UI.Label(b, $"Level {m.level}     Next level in {m.NextXp - m.xp} XP", 26, new Rect(200, y + 48, 700, 36));
                UI.Label(b, $"HP {m.hp}/{m.MaxHp}", 26, new Rect(200, y + 86, 240, 34)); UI.Bar(b, new Rect(430, y + 94, 330, 16), (float)m.hp / m.MaxHp, new Color(.4f, .8f, .42f));
                UI.Label(b, $"SP {m.sp}/{m.MaxSp}", 26, new Rect(200, y + 120, 240, 34)); UI.Bar(b, new Rect(430, y + 128, 330, 16), (float)m.sp / m.MaxSp, new Color(.4f, .62f, .95f));
                UI.Label(b, $"Attack {m.Atk}\nMagic {m.Mag}\nDefence {m.Defense}\nSpeed {m.Spd}", 26, new Rect(850, y + 4, 400, 150));
            }
            UI.Label(pg, $"{S.gold} gold", 32, new Rect(140, 530, 300, 50), TextAlignmentOptions.TopLeft, UI.Gold);
        }
        static IEnumerator PickMember(string title, System.Func<Member, bool> ok)
        { yield return UI.Choose(S.party.Select(m => new Option(m.Def.name, $"HP {m.hp}/{m.MaxHp}", ok(m))).ToList(), new Rect(660, 380, 600, 300), true, null, title); }

        static IEnumerator Items()
        {
            int at = 0;
            while (true)
            {
                var st = S.items.OrderBy(i => GameData.Items[i.id].kind).ToList(); var pg = UI.Page("Info"); var side = UI.Panel(pg, Side); var info = UI.Label(side, "", 30, new Rect(30, 24, 580, 700));
                yield return UI.Choose(st.Select(i => new Option(GameData.Items[i.id].name, "x" + i.count, GameData.Items[i.id].kind == ItemKind.Consumable)).ToList(), List, true,
                    i => { var d = GameData.Items[st[i].id]; info.text = $"<color=#F2CC73>{d.name}</color>\n{d.kind}\n\n{d.desc}\n\n{Stats(d)}"; }, "Items", at);
                Object.Destroy(pg.gameObject); if (UI.Choice < 0) yield break; at = UI.Choice; var id = st[at].id;
                yield return PickMember("Use on whom?", m => GameState.CanUse(GameData.Items[id], m)); if (UI.Choice >= 0) S.Use(id, S.party[UI.Choice]);
            }
        }
        static IEnumerator Equipment()
        {
            while (true)
            {
                yield return PickMember("Equip whom?", m => true); if (UI.Choice < 0) yield break; var who = S.party[UI.Choice]; int at = 0;
                while (true)
                {
                    var pg = UI.Page("Info"); var side = UI.Panel(pg, Side); var info = UI.Label(side, "", 30, new Rect(30, 24, 580, 700));
                    string N(string g) => string.IsNullOrEmpty(g) ? "None" : GameData.Items[g].name; string Now() => $"<color=#F2CC73>{who.Def.name}</color>\n\nHP {who.MaxHp}\nSP {who.MaxSp}\nAttack {who.Atk}\nMagic {who.Mag}\nDefence {who.Defense}\nSpeed {who.Spd}";
                    yield return UI.Choose(new[] { new Option("Weapon", N(who.weapon)), new Option("Armour", N(who.armor)), new Option("Charm", N(who.charm)) }, List, true, _ => info.text = Now(), who.Def.name, at);
                    if (UI.Choice < 0) { Object.Destroy(pg.gameObject); break; }
                    at = UI.Choice; var kind = at == 0 ? ItemKind.Weapon : at == 1 ? ItemKind.Armor : ItemKind.Charm;
                    var fit = S.items.Select(i => GameData.Items[i.id]).Where(i => i.kind == kind && GameState.CanEquip(who, i)).ToList();
                    yield return UI.Choose(fit.Select(i => new Option(i.name)).ToList(), List, true, i => info.text = $"<color=#F2CC73>{fit[i].name}</color>\n{fit[i].desc}\n\n{Stats(fit[i])}\n\n{Now()}", kind.ToString());
                    if (UI.Choice >= 0) S.Equip(who, fit[UI.Choice].id); Object.Destroy(pg.gameObject);
                }
            }
        }
        static IEnumerator Skills()
        {
            yield return PickMember("Whose skills?", m => true); if (UI.Choice < 0) yield break; var who = S.party[UI.Choice]; var all = who.Def.skills.Select(s => GameData.Skills[s]).ToList();
            var pg = UI.Page("Info"); var side = UI.Panel(pg, Side); var info = UI.Label(side, "", 30, new Rect(30, 24, 580, 700));
            while (true)
            {
                yield return UI.Choose(all.Select(s => new Option(s.name, s.level <= who.level ? s.cost + " SP" : "Level " + s.level, s.heal && s.level <= who.level && who.sp >= s.cost && who.hp > 0)).ToList(), List, true,
                    i => info.text = $"<color=#F2CC73>{all[i].name}</color>\n\n{all[i].desc}", who.Def.name);
                if (UI.Choice < 0) break; var sk = all[UI.Choice]; int pow = Mathf.RoundToInt(who.Mag * sk.power + 14);
                if (sk.target == Target.AllAllies) { who.sp -= sk.cost; foreach (var m in S.party.Where(m => m.hp > 0)) { m.hp += pow; m.Clamp(); } }
                else { yield return PickMember("Heal whom?", m => m.hp > 0 && m.hp < m.MaxHp); if (UI.Choice >= 0) { who.sp -= sk.cost; var m = S.party[UI.Choice]; m.hp += pow; m.Clamp(); } }
                GameState.Notify();
            }
            Object.Destroy(pg.gameObject);
        }
        static IEnumerator Quests()
        {
            var qs = GameData.Quests.Where(q => S.Q(q.id) != null).OrderBy(q => S.Done(q.id)).ThenBy(q => !q.main).ToList();
            var pg = UI.Page("Info"); var side = UI.Panel(pg, Side); var info = UI.Label(side, "", 30, new Rect(30, 24, 580, 700));
            while (true)
            {
                yield return UI.Choose(qs.Select(q => new Option(q.title, S.Done(q.id) ? "Done" : S.Ready(q) ? "Ready" : q.main ? "Story" : "")).ToList(), List, true, i =>
                { var q = qs[i]; info.text = $"<color=#F2CC73>{q.title}</color>\n\n{q.summary}\n\n" + (S.Done(q.id) ? "Complete." : string.Join("\n", q.goals.Select((o, g) => $"{o.text}  {S.Progress(q, g)}/{o.count}")) + $"\n\nReward: {q.gold} gold, {q.xp} XP"); }, "Quests");
                if (UI.Choice < 0) break;
            }
            Object.Destroy(pg.gameObject);
        }

        public static int SellPrice(ItemDef i) => i.price / 2;
        public static IEnumerator Shop(NpcDef n)
        {
            while (true)
            {
                yield return UI.Choose(new[] { new Option("Buy"), new Option("Sell"), new Option("Leave") }, new Rect(140, 130, 300, 190)); int mode = UI.Choice; if (mode != 0 && mode != 1) yield break; int at = 0;
                while (true)
                {
                    var stock = mode == 0 ? n.shop.Select(i => GameData.Items[i]).ToList() : S.items.Select(i => GameData.Items[i.id]).Where(i => i.kind != ItemKind.Key && i.price > 0).ToList();
                    var pg = UI.Page("Info"); var side = UI.Panel(pg, Side); var info = UI.Label(side, "", 30, new Rect(30, 24, 580, 700));
                    yield return UI.Choose(stock.Select(i => new Option(i.name, (mode == 0 ? i.price : SellPrice(i)).ToString(), mode == 1 || S.gold >= i.price)).ToList(), List, true,
                        i => info.text = $"<color=#F2CC73>{stock[i].name}</color>\n\n{stock[i].desc}\n\n{Stats(stock[i])}\n\nYou own {S.Count(stock[i].id)}\nYour purse: {S.gold} gold", mode == 0 ? n.name : "Sell", at);
                    Object.Destroy(pg.gameObject); if (UI.Choice < 0) break; at = UI.Choice; var it = stock[at];
                    if (mode == 0) { if (S.gold >= it.price) { S.gold -= it.price; S.Add(it.id); UI.Toast("Bought " + it.name); } }
                    else if (S.Remove(it.id)) { S.gold += SellPrice(it); UI.Toast("Sold " + it.name); }
                }
            }
        }
    }
}
