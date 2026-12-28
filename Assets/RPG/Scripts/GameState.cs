using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace RPG
{
    [Serializable] public class ItemStack { public string id; public int count; }
    [Serializable] public class QuestState { public string id; public int[] progress; public bool done; }

    [Serializable]
    public partial class Member
    {
        public string id; public int level = 1, xp, hp, sp; [NonSerialized] public float spart; public string weapon, armor, charm;
        public MemberDef Def => GameData.Members[id];
        IEnumerable<ItemDef> Gear() => new[] { weapon, armor, charm }.Where(g => !string.IsNullOrEmpty(g)).Select(g => GameData.Items[g]);
        int Stat(int b, float g, Func<ItemDef, int> f, string perk = null) { int v = b + Mathf.RoundToInt(g * (level - 1)) + Gear().Sum(f); return perk == null ? v : Mathf.RoundToInt(v * (1 + Perk(perk))); }
        public int MaxHp => Stat(Def.hp, Def.gHp, i => i.hp, "hp");
        public int MaxSp => Stat(Def.sp, Def.gSp, i => i.sp, "sp");
        public int Atk => Stat(Def.atk, Def.gAtk, i => i.atk);
        public int Mag => Stat(Def.mag, Def.gMag, i => i.mag);
        public int Defense => Stat(Def.def, Def.gDef, i => i.def);
        public int Spd => Stat(Def.spd, Def.gSpd, i => i.spd);
        public int NextXp => 40 + level * level * 22;
        public IEnumerable<SkillDef> Skills => Def.skills.Select(s => GameData.Skills[s]).Where(s => s.level <= level);
        public void Clamp() { hp = Mathf.Clamp(hp, 0, MaxHp); sp = Mathf.Clamp(sp, 0, MaxSp); }
        public void Restore() { hp = MaxHp; sp = MaxSp; }

        public static Member Create(string id, int level)
        {
            var d = GameData.Members[id];
            var m = new Member { id = id, level = Mathf.Max(1, level), weapon = d.startWeapon, armor = d.startArmor };
            m.Restore(); return m;
        }

        /// Adds XP and returns the number of levels gained.
        public int GainXp(int amount)
        {
            int ups = 0; xp += amount;
            while (level < 50 && xp >= NextXp)
            {
                xp -= NextXp; int oh = MaxHp, os = MaxSp; level++; ups++;
                if (hp > 0) hp += MaxHp - oh; sp += MaxSp - os;
            }
            return ups;
        }
    }

    /// A blessing or the glow of a good meal. One of each kind of source can last at a time.
    [Serializable] public class BoonState { public string id, slot; public float left; }
    /// Work taken from a notice board: so many of one creature, or one beast with a name.
    [Serializable] public class Contract { public string id, foe, name, trait; public int tier, need, start, gold, xp; }

    [Serializable]
    public class GameState
    {
        /// Hours of world time since the start. Wild food grows back by it.
        public float age; public string hunt = ""; public List<BoonState> boons = new List<BoonState>(); public List<Contract> contracts = new List<Contract>();
        public void Pass(float hours) { age += hours; hour = (hour + hours) % 24; }
        /// Used up a while ago, or never. The time of use is kept as a tally in tenths of an hour.
        public bool Fresh(string key, float hours) { int t = Tally("use_" + key); return t == 0 || age * 10 - (t - 1) >= hours * 10; }
        public void Stamp(string key) { int t = Tally("use_" + key); Count("use_" + key, Mathf.RoundToInt(age * 10) + 1 - t); }
        public void Best(string key, int v) { int t = Tally(key); if (v > t) Count(key, v - t); }
        public bool Has(string boon) => boons.Exists(b => b.id == boon && b.left > 0);
        public void Bless(string boon, string slot, float seconds) { boons.RemoveAll(b => b.slot == slot || b.id == boon); boons.Add(new BoonState { id = boon, slot = slot, left = seconds }); }
        public int Progress(Contract c) => Mathf.Min(c.need, c.name != null && c.name.Length > 0 ? Tally("wanted_" + c.id) : Tally("kill_" + c.foe) - c.start);
        public int gold = 100; public float playTime, hour = 16.5f; public string leader = "rowan"; public List<ItemStack> counts = new List<ItemStack>();
        /// Tallies such as defeated enemies.
        public void Count(string key, int add) { var c = counts.FirstOrDefault(i => i.id == key); if (c == null) counts.Add(new ItemStack { id = key, count = add }); else c.count += add; }
        public int Tally(string key) => counts.FirstOrDefault(i => i.id == key)?.count ?? 0; public int Total(string start) => counts.Where(i => i.id.StartsWith(start)).Sum(i => i.count);
        /// After a few wins the party remembers an enemy's weaknesses.
        public bool Knows(string foe) => Tally("kill_" + foe) >= 3;
        public List<Member> party = new List<Member>();
        public List<ItemStack> items = new List<ItemStack>();
        public List<QuestState> quests = new List<QuestState>();
        public List<string> flags = new List<string>();
        /// Things in the bag nobody has looked at yet.
        public List<string> news = new List<string>(); public string zone = "game"; public Vector3 pos; public bool hasPos;

        public static event Action Changed;
        public static void Notify() => Changed?.Invoke();

        public static GameState NewGame()
        {
            var s = new GameState(); s.party.Add(Member.Create("rowan", 1)); s.Add("potion", 3); s.news.Clear(); Armoury.Owed(s, true); Temper.Sync(s); return s;
        }

        public Member Party(string id) => party.FirstOrDefault(m => m.id == id);

        // ---- inventory ----
        public int Count(string id) => items.FirstOrDefault(i => i.id == id)?.count ?? 0;
        public void Add(string id, int n = 1)
        {
            if (!GameData.Items.ContainsKey(id)) throw new ArgumentException("Unknown item " + id);
            var s = items.FirstOrDefault(i => i.id == id);
            if (s == null) { items.Add(new ItemStack { id = id, count = n }); if (!news.Contains(id)) news.Add(id); } else s.count += n;
            Notify();
        }
        public bool Remove(string id, int n = 1)
        {
            var s = items.FirstOrDefault(i => i.id == id);
            if (s == null || s.count < n) return false;
            s.count -= n; if (s.count == 0) items.Remove(s);
            Notify(); return true;
        }

        public static bool CanEquip(Member m, ItemDef i) =>
            i.kind == ItemKind.Weapon ? i.onlyFor == m.id : i.kind == ItemKind.Armor || i.kind == ItemKind.Charm;

        public bool Equip(Member m, string id)
        {
            var it = GameData.Items[id];
            if (!CanEquip(m, it) || !Remove(id)) return false; news.Remove(id);
            string old;
            if (it.kind == ItemKind.Weapon) { old = m.weapon; m.weapon = id; }
            else if (it.kind == ItemKind.Armor) { old = m.armor; m.armor = id; }
            else { old = m.charm; m.charm = id; }
            if (!string.IsNullOrEmpty(old)) { Add(old); news.Remove(old); }
            m.Clamp(); Notify(); return true;
        }

        public static bool CanUse(ItemDef i, Member m)
        {
            if (i.kind != ItemKind.Consumable) return false;
            if (i.revive) return m.hp <= 0;
            return m.hp > 0 && (i.hp > 0 && m.hp < m.MaxHp || i.sp > 0 && m.sp < m.MaxSp || !string.IsNullOrEmpty(i.boon) && !Game.I.State.Has(i.boon));
        }
        public bool Use(string id, Member m)
        {
            var i = GameData.Items[id];
            if (!CanUse(i, m) || !Remove(id)) return false;
            m.hp += i.hp; m.sp += i.sp; m.Clamp(); if (!string.IsNullOrEmpty(i.boon)) { Bless(i.boon, "meal", 420); UI.Toast($"{GameData.Boon(i.boon).name} for a while. {GameData.Boon(i.boon).line}", i.id); } Notify(); return true;
        }

        // ---- quests ----
        public QuestState Q(string id) => quests.FirstOrDefault(q => q.id == id);
        public bool Done(string id) => Q(id)?.done ?? false;
        public bool Active(string id) { var q = Q(id); return q != null && !q.done; }
        public bool Available(QuestDef q) => Q(q.id) == null && (q.requires == null || Done(q.requires)) && (q.also == null || Done(q.also));
        public void Accept(QuestDef q) { if (Q(q.id) == null) { quests.Add(new QuestState { id = q.id, progress = new int[q.goals.Length] }); if (q.start != null) Add(q.start, q.start == Honey.Pot ? 3 : 1); Notify(); } }

        public int Progress(QuestDef q, int g)
        {
            var o = q.goals[g];
            return Mathf.Min(o.count, o.goal == Goal.Light ? Tale.Lamps.Count(l => Done(l.quest)) : o.goal == Goal.Collect ? Count(o.target) : Q(q.id)?.progress[g] ?? 0);
        }
        public bool Ready(QuestDef q) => Active(q.id) && Enumerable.Range(0, q.goals.Length).All(g => Progress(q, g) >= q.goals[g].count);

        public void Advance(Goal goal, string target)
        {
            foreach (var s in quests.Where(s => !s.done))
            {
                var d = GameData.Quest(s.id);
                for (int g = 0; g < d.goals.Length; g++)
                    if (d.goals[g].goal == goal && d.goals[g].target == target) s.progress[g] = Mathf.Min(s.progress[g] + 1, d.goals[g].count);
            }
            Notify();
        }

        /// Pays out a finished quest. Returns the lines to show the player.
        public List<string> Complete(QuestDef q)
        {
            var log = new List<string>();
            if (!Ready(q)) return log;
            foreach (var o in q.goals) if (o.goal == Goal.Collect) Remove(o.target, o.count);
            Q(q.id).done = true; gold += q.gold;
            log.Add($"Quest complete: {q.title}");
            log.Add($"Received {q.gold} gold and {q.xp} XP.");
            foreach (var i in q.items) { Add(i); log.Add($"Received {GameData.Items[i].name}."); }
            foreach (var m in party) if (m.GainXp(q.xp) > 0) log.Add($"{m.Def.name} reached level {m.level}! There is a talent point to spend.");
            if (q.recruit != null && party.All(m => m.id != q.recruit))
            {
                party.Add(Member.Create(q.recruit, party[0].level));
                log.Add($"{GameData.Members[q.recruit].name} joined the party!");
            }
            Notify(); return log;
        }

        public string follow;   // the quest picked in the menu; otherwise the story comes first
        public QuestDef Tracked()
        {
            var active = GameData.Quests.Where(q => Active(q.id)).ToList(); var pick = active.FirstOrDefault(q => q.id == follow); if (pick != null) return pick;
            return active.FirstOrDefault(q => q.main) ?? active.FirstOrDefault();
        }
        public bool Flag(string f) => flags.Contains(f);
        public void SetFlag(string f) { if (!flags.Contains(f)) flags.Add(f); }

        // ---- saving ----
        /// Runs inside the editor, tests included, keep their save in their own project folder. Only the finished game touches the player's file.
        /// The first game keeps the name it always had. The second and third have a number.
        public static string PathOf(int slot) { string n = slot > 1 ? slot.ToString() : ""; return Application.isEditor ? Path.Combine(Application.dataPath, "..", "Logs", "editor save" + n + ".json") : Path.Combine(Application.persistentDataPath, "save" + n + ".json"); }
        public static int Slot = 1; public static string SavePath => PathOf(Slot);
        public static DateTime? Written(int slot) { foreach (var p in new[] { PathOf(slot), PathOf(slot) + ".bak" }) if (File.Exists(p)) return File.GetLastWriteTime(p); return null; }
        public static void Erase(int slot) { foreach (var p in new[] { PathOf(slot), PathOf(slot) + ".bak" }) try { if (File.Exists(p)) File.Delete(p); } catch (Exception e) { Debug.LogWarning("Could not erase: " + e.Message); } }
        static string Spare => SavePath + ".bak"; public static bool HasSave => Slots.Used > 0;
        public void Save()
        {
            var tmp = SavePath + ".tmp"; File.WriteAllText(tmp, JsonUtility.ToJson(this, true));
            if (File.Exists(SavePath)) File.Replace(tmp, SavePath, Spare); else File.Move(tmp, SavePath);
        }
        public static GameState Load() => Load(Slot);
        public static GameState Load(int slot)
        {
            foreach (var path in new[] { PathOf(slot), PathOf(slot) + ".bak" })   // the one before last, if the last one is damaged
            {
                try { if (!File.Exists(path)) continue; var s = JsonUtility.FromJson<GameState>(File.ReadAllText(path)); if (s != null && s.party.Count > 0) { Tale.Mend(s); return s; } }
                catch (Exception e) { Debug.LogWarning("Could not read save: " + e.Message); }
            }
            return null;
        }
    }
}
