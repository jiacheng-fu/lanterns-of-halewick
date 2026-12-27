using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// The notice board of a town: hunting work that changes every day, paid at any board.
    public class Board : Attraction
    {
        public int tier; public override string Prompt => "Read the notices"; public override void Interact() => Game.I.Run(Read()); static int Day => (int)(S.age / 24);
        /// Three notices a day: two for the common creatures near here, one for a beast with a name.
        public static List<Contract> Offers(string id, int tier)
        {
            var r = new System.Random(Day * 131 + id.Sum(c => c * 7) * 17); var l = new List<Contract>(); int low = Mathf.Max(0, tier == 3 ? 0 : tier - 1); for (int i = 0; i < 2; i++) { int t = i == 0 ? tier : low; var kinds = GameData.Encounters[t].SelectMany(g => g).Distinct().Where(k => GameData.Enemies[k].style != "burst" && l.All(o => o.foe != k)).ToArray(); string foe = kinds[r.Next(kinds.Length)]; var e = GameData.Fit(foe, t); int need = e.hp > 900 ? 2 : 3 + r.Next(4); l.Add(new Contract { id = $"{id}{Day}{i}", foe = foe, tier = t, need = need, gold = Round(e.gold * need * 1.3f + 20), xp = Round(e.xp * need * .7f), name = "" }); }
            var w = GameData.Wanted[tier][r.Next(GameData.Wanted[tier].Length)]; var b = GameData.Fit(w.foe, tier); l.Add(new Contract { id = $"{id}{Day}w", foe = w.foe, trait = w.trait, name = w.name, tier = tier, need = 1, gold = Round(b.gold * 7 + 60), xp = Round(b.xp * 5) }); return l.Where(c => !S.Flag("job_" + c.id) && S.contracts.All(o => o.id != c.id)).ToList();
        }
        static int Round(float v) => Mathf.RoundToInt(v / 5) * 5; public static string Head(Contract c) => !string.IsNullOrEmpty(c.name) ? "Wanted: " + c.name : GameData.Enemies[c.foe].name + (c.need > 1 ? " x" + c.need : "");
        public static bool Done(Contract c) => S.Progress(c) >= c.need;
        public static string Text(Contract c) => (!string.IsNullOrEmpty(c.name) ? $"{(c.trait == "Swift" ? "Quicker than it looks." : c.trait == "Stoneclad" ? "Hide like a cellar door." : c.trait == "Ember" ? "The ground burns where it has been." : c.trait == "Splitting" ? "Cut it and there are two." : c.trait == "Bloodfed" ? "It mends when it bites." : "Lightning follows it about.")}\nA {GameData.Enemies[c.foe].name.ToLower()} out of the ordinary, last seen in {GameData.Lands[c.tier]}. Walk there and it will find you." : $"Too many of them in {GameData.Lands[c.tier]}. Thin them out.") + $"\n\n<color=#FFD680>{S.Progress(c)}/{c.need}</color>\n\n<color=#8FA3C8>Pays {c.gold} gold and {c.xp} XP, at any notice board</color>";
        public static void Take(Contract c) { c.start = S.Tally("kill_" + c.foe); S.contracts.Add(c); GameState.Notify(); }
        public static void Pay(Contract c) { S.contracts.Remove(c); S.SetFlag("job_" + c.id); S.flags.RemoveAll(f => f.StartsWith("job_") && f != "job_" + c.id && !f.Contains(Day.ToString())); S.gold += c.gold; S.Count("contracts", 1); foreach (var m in S.party) if (m.GainXp(c.xp) > 0) UI.Toast($"{m.Def.name} reached level {m.level}. +1 talent point", "t_skills"); Sound.Play("coin", .9f); UI.Toast($"Paid {c.gold} gold for {(string.IsNullOrEmpty(c.name) ? Head(c) : c.name)}", "gold"); GameState.Notify(); }
        IEnumerator Read()
        {
            Face(transform.position); Sound.Play("page", .7f); int at = 0; while (true)
            {
                var list = S.contracts.ToList(); int mine = list.Count; list.AddRange(Offers(id, tier)); var pg = UI.Page("Notices"); UI.Backdrop(pg, .6f); var side = UI.Panel(pg, new Rect(1010, 230, 640, 520)); var pic = UI.Picture(side, null, new Rect(430, 30, 170, 150)); var head = UI.Title(side, "", 34, new Rect(44, 44, 400, 100)); var text = UI.Label(side, "", 27, new Rect(44, 190, 550, 320)); text.lineSpacing = 6;
                yield return UI.Choose(list.Select((c, i) => new Option(Head(c), i < mine ? Done(c) ? "Collect" : $"{S.Progress(c)}/{c.need}" : c.gold.ToString(), true, i < mine ? "t_save" : "t_quests")).ToList(), new Rect(270, 230, 720, 520), true, i => { var c = list[i]; head.text = string.IsNullOrEmpty(c.name) ? GameData.Enemies[c.foe].name : c.name; text.text = Text(c) + (i < mine ? Done(c) ? "\n\n<color=#9FE8A0>Done. Take your money.</color>" : "\n\nYou have taken this work." : S.contracts.Count >= 3 ? "\n\nYou have three jobs already." : ""); pic.sprite = SpriteBank.Monster(GameData.Enemies[c.foe].sprite); pic.enabled = true; pic.color = GameData.Enemies[c.foe].tint == default ? Color.white : GameData.Enemies[c.foe].tint; }, "Notices", at, pg);
                int k = UI.Choice; if (pg) Destroy(pg.gameObject); if (k < 0 || k >= list.Count) yield break; at = k; var j = list[k]; if (k < mine) { if (Done(j)) Pay(j); else { yield return UI.Choose(new[] { new Option("Keep at it"), new Option("Give it up") }, new Rect(1090, 620, 600, 130)); if (UI.Choice == 1) S.contracts.Remove(j); } } else if (S.contracts.Count < 3) { Take(j); Sound.Play("quest", .8f); UI.Toast("Taken: " + Head(j), "t_quests"); } else Sound.Play("cancel", .6f);
            }
        }
    }
}
