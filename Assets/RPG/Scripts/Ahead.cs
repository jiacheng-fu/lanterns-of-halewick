using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG
{
    /// Knows what comes next: how strong the party should be for each quest, and what would make it stronger today.
    public static class Ahead
    {
        /// One thing worth doing. go: what choosing it does. menu: the page of the menu it opens instead.
        public class Step { public string icon, title, text, act = "Show me the way"; public Sprite face; public Action go; public int menu = -1; }
        static GameState S => Game.I.State;
        static readonly Dictionary<string, int> suits = new Dictionary<string, int>
        {
            { "m1", 1 }, { "m2", 2 }, { "m3", 5 }, { "m3b", 5 }, { "m4", 11 }, { "m5", 14 }, { "s1", 1 }, { "s2", 2 }, { "s3", 3 }, { "s4", 1 }, { "s5", 1 }, { "s6", 7 }, { "s7", 10 }, { "e1", 2 }, { "e2", 6 }, { "e3", 2 }, { "g1", 3 }, { "g2", 4 }, { "g3", 5 }, { "g4", 3 }, { "g5", 3 },
            { "c1", 8 }, { "c2", 7 }, { "c3", 8 }, { "c4", 10 }, { "c5", 4 }, { "f1", 11 }, { "f2", 11 }, { "f3", 13 }, { "f4", 18 }, { "f5", 11 }, { "d1", 9 }, { "d2", 10 }, { "d3", 11 }, { "d4", 12 }, { "n1", 8 }, { "n2", 7 }, { "n3", 10 }, { "n4", 11 }, { "i1", 3 }, { "i2", 12 }, { "h1", 2 }, { "h2", 9 }, { "h3", 13 }
        };
        public static int Suits(QuestDef q) => q != null && (suits.TryGetValue(q.id, out int n) || Land.All.Any(l => l.Suits != null && l.Suits.TryGetValue(q.id, out n))) ? n : 1;
        public static int Level => Mathf.RoundToInt((float)S.party.Average(m => m.level));
        /// Too much for the party as it is.
        public static bool Steep(QuestDef q) => Level < Suits(q) - 1;
        public static string Fits(QuestDef q) { int n = Suits(q); return n <= Level + 1 ? $"Suits level {n}" : $"<color=#F0B06A>Suits level {n}, you are {Level}</color>"; }

        /// The next part of the story: the one under way, or the one that can be started.
        public static QuestDef Story => GameData.Quests.FirstOrDefault(q => q.main && S.Active(q.id)) ?? GameData.Quests.FirstOrDefault(q => q.main && S.Available(q));
        static Sprite Face(string npc) => GameData.Npcs.TryGetValue(npc, out var n) ? SpriteBank.Face(n.sprite) : null;
        static string Name(string npc) => GameData.Npcs.TryGetValue(npc, out var n) ? n.name : "";
        static string Where(string npc)
        {
            var o = Atlas.I.spots.FirstOrDefault(p => p.kind == "npc" && p.id == npc); if (o == null) return ""; if (o.scene != "Interiors") return "in " + Atlas.Name(o.scene).Replace("The ", "the ");
            var door = Atlas.I.spots.FirstOrDefault(w => w.kind == "way" && w.id == "Interiors" && Atlas.I.spots.Any(q => q.kind == "spawn" && q.id == w.extra && Atlas.Node("Interiors", q.pos) == Atlas.Node("Interiors", o.pos))); return door == null ? "indoors" : "in " + Atlas.Name(door.scene).Replace("The ", "the ");
        }
        /// Whether the road to somebody is still shut.
        static bool Shut(string npc)
        {
            var o = Atlas.I.spots.FirstOrDefault(p => p.kind == "npc" && p.id == npc); if (o == null) return true; var open = new HashSet<string> { Atlas.Node("game", Vector3.zero) }; var todo = new Queue<string>(open);
            while (todo.Count > 0) { string n = todo.Dequeue(); foreach (var w in Atlas.I.spots) if (w.kind == "way" && Atlas.Node(w.scene, w.pos) == n && (string.IsNullOrEmpty(w.needs) || S.Done(w.needs))) { var to = Atlas.I.spots.FirstOrDefault(p => p.kind == "spawn" && p.scene == w.id && p.id == w.extra); string m = Atlas.Node(w.id, to?.pos ?? Vector3.zero); if (open.Add(m)) todo.Enqueue(m); } } return !open.Contains(Atlas.Node(o.scene, o.pos));
        }
        static void Send(string npc, string why) { Guide.Errand = (npc, why); GameState.Notify(); if (Guide.I) Guide.I.Ask(); }
        static void Follow(QuestDef q) { S.follow = q.id; Guide.Errand = null; GameState.Notify(); if (Guide.I) Guide.I.Ask(); }

        public static Step Next()
        {
            var q = Story; if (q == null) return new Step { icon = "m_goal", title = "The story is told", text = "The coast is safe. There are still people to help, beasts with names, and shadows where the great foes fell.", act = null };
            bool on = S.Active(q.id); string who = on && !S.Ready(q) ? q.goals.FirstOrDefault(g => g.goal == Goal.Talk)?.target ?? q.giver : on ? q.turnIn : q.giver; string foe = on && !S.Ready(q) ? q.goals.Where((g, i) => g.goal == Goal.Kill && S.Progress(q, i) < g.count).Select(g => g.target).FirstOrDefault() : null;
            if (on && !S.Ready(q) && q.goals[0].goal == Goal.Light && Tale.Step(S) is QuestDef lamp) who = lamp.giver; return new Step { icon = "m_main", face = foe != null ? SpriteBank.Monster(GameData.Enemies[foe].sprite) : Face(who), title = q.title, text = on ? S.Ready(q) ? "Go back to " + Name(q.turnIn) : string.Join("\n", q.goals.Where((g, i) => S.Progress(q, i) < g.count).Select(g => g.goal == Goal.Light ? $"{Tale.Burning} of {g.count} are burning. {Tale.StepText(S)}" : g.text)) : $"Speak with {Name(q.giver)} {Where(q.giver)}", go = () => { if (on) Follow(q); else Send(q.giver, q.title); } };
        }
        static int Worth(Member m, int[] n) => (m.Def.gMag > m.Def.gAtk ? n[3] : n[2]) * 2 + n[4] * 2 + n[0] / 8 + n[1] / 6 + n[5] / 2;
        /// How much better off the hero it suits best would be with it. 0 for anything that is not worn.
        public static int Gain(ItemDef d) { int slot = d.kind == ItemKind.Weapon ? 0 : d.kind == ItemKind.Armor ? 1 : d.kind == ItemKind.Charm ? 2 : -1, best = 0; if (slot >= 0) foreach (var m in S.party) if (GameState.CanEquip(m, d)) best = Mathf.Max(best, Worth(m, Menus.With(m, slot, d.id)) - Worth(m, Menus.Numbers(m))); return best; }
        public static int Gain(Member m, int slot, string id) => Worth(m, Menus.With(m, slot, id)) - Worth(m, Menus.Numbers(m));
        /// Something in the bag that somebody would be better off wearing.
        static (Member m, ItemDef d)? Unworn()
        {
            foreach (var m in S.party) foreach (var i in S.items) { var d = GameData.Items[i.id]; int slot = d.kind == ItemKind.Weapon ? 0 : d.kind == ItemKind.Armor ? 1 : d.kind == ItemKind.Charm ? 2 : -1; if (slot < 0 || !GameState.CanEquip(m, d) || !Armoury.Same(m, d)) continue; if (Worth(m, Menus.With(m, slot, d.id)) > Worth(m, Menus.Numbers(m)) + 3) return (m, d); } return null;
        }
        /// How far off somebody is: here, in the port, or somewhere else. The nearest seller is the one worth naming.
        static int Off(string npc) { var at = Atlas.I.spots.FirstOrDefault(o => o.kind == "npc" && o.id == npc); string now = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name; return at == null ? 3 : at.scene == now ? 0 : at.scene == "game" ? 1 : 2; }
        static (Member m, ItemDef d, NpcDef n)? Buy()
        {
            (Member, ItemDef, NpcDef)? best = null; float most = 0; foreach (var n in GameData.Npcs.Values.Where(n => n.shop != null && n.shop.Any(i => GameData.Items[i].kind == ItemKind.Weapon || GameData.Items[i].kind == ItemKind.Armor) && !Shut(n.id)).OrderBy(n => Off(n.id)))
                foreach (var i in n.shop) { var d = GameData.Items[i]; int slot = d.kind == ItemKind.Weapon ? 0 : d.kind == ItemKind.Armor ? 1 : -1; if (slot < 0 || d.price > S.gold) continue; foreach (var m in S.party) { if (!GameState.CanEquip(m, d) || !Armoury.Same(m, d)) continue; float gain = Worth(m, Menus.With(m, slot, i)) - Worth(m, Menus.Numbers(m)); if (gain > most + (n.id == best?.Item3.id ? 0 : 2)) { most = gain; best = (m, d, n); } } } return most > 3 ? best : null;
        }
        /// A weapon in somebody's hand that a smith within reach could make stronger today.
        static (ItemDef d, NpcDef n)? Forge() { foreach (var m in S.party) { if (string.IsNullOrEmpty(m.weapon)) continue; var d = GameData.Items[m.weapon]; if (d.price < 150 || !Temper.Can(d)) continue; foreach (var f in Temper.Forges.OrderBy(f => Off(f.Key))) if (f.Value.top > Temper.Step(d.id) && !Shut(f.Key)) return (d, GameData.Npcs[f.Key]); } return null; }
        /// Everything that would make the party stronger just now, the quickest first.
        public static List<Step> Stronger(int most = 7)
        {
            var l = new List<Step>(); int pts = S.party.Sum(m => m.Points); string here = SceneManager.GetActiveScene().name;
            if (pts > 0) { var m = S.party.OrderByDescending(x => x.Points).First(); l.Add(new Step { icon = "t/Ac_Medal01", title = pts == 1 ? "Spend your talent point" : $"Spend {pts} talent points", text = $"{m.Def.name} has {m.Points}. They make a hero stronger at once", menu = Menus.TalentTab, act = "Open the talents" }); }
            if (Unworn() is (Member um, ItemDef ud)) l.Add(new Step { icon = ud.id, title = "Put on the " + ud.name, text = $"It is in your bag, and better than what {um.Def.name} has", menu = Menus.GearTab, act = "Open the equipment" });
            if (!S.Flag("practised")) { var p = Practice.I; l.Add(new Step { icon = "m_drill", title = "Practise fighting", text = "Dodging, breaking and skills in one minute, on the quay", go = p ? (Action)(() => { Guide.Errand = null; Guide.Pin = (here, p.transform.position, "Practice post"); Guide.Plan(); Guide.I.Ask(); }) : () => Send("edric", "The practice post is close to Old Edric") }); }
            foreach (var q in GameData.Quests.Where(q => q.recruit != null && S.party.All(m => m.id != q.recruit) && !S.Done(q.id) && (S.Active(q.id) || S.Available(q)))) { bool on = S.Active(q.id); if (!on && Shut(q.giver)) continue; var who = GameData.Members[q.recruit]; l.Add(new Step { face = SpriteBank.Face(who.sprite), title = $"{who.name} could join you", text = on ? "Finish \"" + q.title + "\"" : $"{who.role}, {Where(q.giver)}. {Fits(q)}", go = () => { if (on) Follow(q); else Send(q.giver, "Meet " + who.name); } }); }
            if (Buy() is (Member bm, ItemDef bd, NpcDef bn)) l.Add(new Step { icon = bd.id, title = $"Buy the {bd.name} for {bm.Def.name}", text = $"{bd.price} gold from {bn.name}, {Where(bn.id)}", go = () => Send(bn.id, "Buy the " + bd.name) });
            if (Forge() is (ItemDef fd, NpcDef fn)) l.Add(new Step { icon = fd.id, title = $"Make the {fd.name} stronger", text = $"You have what it takes. {fn.name}, {Where(fn.id)}, {Temper.Cost(fd).gold} gold", go = () => Send(fn.id, $"Make the {fd.name} stronger") });
            if (!S.items.Any(i => GameData.Items[i.id].hp > 0 && GameData.Items[i.id].kind == ItemKind.Consumable)) l.Add(new Step { icon = "potion", title = "Buy something that heals", text = $"You have nothing left. {Name("grocer")} sells grapes", go = () => Send("grocer", "Buy something that heals") });
            foreach (var q in GameData.Quests.Where(q => !q.main && q.recruit == null && S.Active(q.id)).OrderByDescending(q => S.Ready(q)).ThenBy(Suits).Take(2)) l.Add(new Step { face = Face(q.giver), title = q.title, text = S.Ready(q) ? $"Finished. Go back to {Name(q.turnIn)} for {q.xp} XP and {q.gold} gold" : $"Under way. Worth {q.xp} XP to everyone. {Fits(q)}", go = () => Follow(q) });
            foreach (var q in GameData.Quests.Where(q => !q.main && q.recruit == null && S.Available(q) && Suits(q) <= Level + 1 && !Shut(q.giver)).OrderByDescending(q => Atlas.I.spots.Any(o => o.kind == "npc" && o.id == q.giver && o.scene == here)).ThenByDescending(Suits).Take(4)) l.Add(new Step { face = Face(q.giver), title = $"{Name(q.giver)} needs help", text = $"{q.xp} XP and {q.gold} gold, {Where(q.giver)}. {Fits(q)}", go = () => Send(q.giver, q.title) });
            if (Echo.Next() is (string eq, Atlas.Spot eo)) l.Add(new Step { icon = "m_echo", title = "Put out the shadow of " + Echo.Name(eq), text = $"In {Atlas.Name(eo.scene).Replace("The ", "the ")}. It leaves things a forge needs", go = () => { Guide.Errand = null; Guide.Pin = (eo.scene, eo.pos, "The shadow of " + Echo.Name(eq)); GameState.Notify(); if (Guide.I) Guide.I.Ask(); } });
            if (l.Count < 3) l.Add(new Step { icon = "m_board", title = "Look at a notice board", text = "Paid work beside the inns, new every day", act = null }); if (l.Count < 4) l.Add(new Step { icon = "m_camp", title = "Clear a camp or a nest", text = "They are on the map once you have seen them. Good gold and XP", act = null });
            return l.Take(most).ToList();
        }
        static float next; static string said = "";
        /// A line under the quest on the screen, only when there is something you would want to know.
        public static string Nudge()
        {
            if (Time.unscaledTime < next && next - Time.unscaledTime < 2) return said; next = Time.unscaledTime + 1; var q = S.Tracked(); string key = $"<color=#FFD680>{UI.K("Tab", "Start")}</color>"; int pts = S.party.Sum(m => m.Points); if (Game.I.Fighting) return said = "";
            if (q != null && Steep(q) && !S.Ready(q)) return said = $"<color=#F0B06A>Suits level {Suits(q)}. You are level {Level}.</color>\n{key} <color=#A9ACB8>Ways to get stronger</color>"; if (pts > 0) return said = $"{key} <color=#A9ACB8>{(pts == 1 ? "A talent point" : pts + " talent points")} to spend</color>"; return said = Unworn() != null ? $"{key} <color=#A9ACB8>There is better gear in your bag</color>" : "";
        }
    }
}
