using System; using System.Collections; using System.Collections.Generic; using System.Linq; using System.Reflection; using RPG; using UnityEngine;
/// Every weapon and every newer monster is heard with sounds of its own: each blow is struck, each monster sees you, bites, is hurt and falls, and what was played is written down.
public static partial class PlayTest
{
    public static void Voices() => Begin("voices");
    static IEnumerator VoiceSteps()
    {
        yield return Ready(); var g = Game.I; var played = (Dictionary<string, float>)typeof(RPG.Sound).GetField("last", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null); yield return Go("Greenhollow", "TownRoad"); foreach (var e in UnityEngine.Object.FindObjectsOfType<EncounterArea>()) e.enabled = false; foreach (var l in Lair.Every.ToArray()) l.enabled = false; g.State.hour = 12; Armoury.Holding.Pretend(0); var spot = new Vector3(104, 7, 176); PlayerController P() => PlayerController.I;
        bool There(string n) => Resources.Load<AudioClip>("Audio/Sfx/" + n); bool Heard(string stem) => played.Keys.Any(k => k.StartsWith(stem)); string All() => string.Join(" ", played.Keys);
        var straw = new EnemyDef { id = "dummy", name = "Dummy", sprite = "dummy", hp = 900000000, atk = 1, shield = 0, weak = new Element[0], height = 1.75f, voice = "m_goblin", rooted = true }; Time.captureDeltaTime = 1 / 40f;
        foreach (var k in Armoury.All)
        {
            foreach (var n in new[] { "swing1", "swing2", "swing3", "heavy", "dash", "gather", "hit1", "hit2" }) if (!There($"w_{k.id}_{n}")) Check(false, $"there is a file w_{k.id}_{n}");
            var s = g.State; s.party.Clear(); var m = Member.Create(k.who, 10); m.weapon = GameData.Items.Values.First(i => Armoury.Of(i) == k).id; m.Restore(); s.party.Add(m); s.leader = k.who; P().Party(); GameState.Notify(); Combat.I.Clear(); var f = Combat.Spawn(straw, spot + Vector3.left * 4, null); f.enabled = false; f.hp = f.maxHp = 900000000; yield return null; yield return null; float gap = k.melee ? k.stand : k.arm == RPG.Arms.Knives ? 3 : 5; var h = P().Hero;
            void Stand(float d) { P().Agent.Warp(f.transform.position + Vector3.right * (f.Radius + d)); h.Look(Vector3.left); }
            IEnumerator Rest() { for (int i = 0; i < 30 || h.Busy && i < 300; i++) yield return null; }
            Stand(gap); yield return Rest(); played.Clear(); for (int i = 0; i < k.time.Length; i++) { h.Attack(Vector3.left, f); while (h.Busy) yield return null; } yield return Rest(); Check(Heard($"w_{k.id}_swing"), $"{k.id} swings with its own sound"); Check(Heard($"w_{k.id}_hit"), $"{k.id} lands with its own sound"); Check(!Heard("swing") && !Heard("swoosh") && !Heard("magic") && !Heard("hit"), $"{k.id}: nothing borrowed ({All()})");
            Stand(gap); played.Clear(); Hero.TestHold = true; for (int i = 0; i < 200 && !h.Full; i++) yield return null; Hero.TestHold = false; yield return Rest(); Check(Heard($"w_{k.id}_gather"), $"{k.id} gathers with its own sound"); Check(Heard($"w_{k.id}_heavy"), $"{k.id} strikes hard with its own sound ({All()})");
            Stand(gap); yield return Rest(); played.Clear(); h.Dodge(Vector3.forward); while (h.Dodging) yield return null; Stand(k.arm == RPG.Arms.Tome ? 1.6f : gap); h.Attack(Vector3.left, f); yield return Rest(); Check(Heard($"w_{k.id}_dash"), $"{k.id} out of a roll has its own sound ({All()})");
        }
        var mine = GameData.Enemies.Values.Where(e => e.voice != null && e.voice.StartsWith("v_")).ToList(); Check(mine.Select(e => e.voice).Distinct().Count() == 104, $"{mine.Select(e => e.voice).Distinct().Count()} voices among {mine.Count} monsters"); g.State.party.Clear(); var r = Member.Create("rowan", 60); r.Restore(); g.State.party.Add(r); g.State.leader = "rowan"; P().Party(); GameState.Notify();
        foreach (var e in mine.GroupBy(x => x.voice).Select(x => x.First()))
        {
            foreach (var n in new[] { "call", "bite", "hurt", "die" }) if (!There(e.voice + "_" + n)) Check(false, $"there is a file {e.voice}_{n}");
            Combat.I.Clear(); P().Warp(spot); r.Restore(); yield return null; played.Clear(); var f = Combat.Spawn(e.id, spot + Vector3.left * 4.5f, null, e.boss); yield return null; if (!f) { Check(false, e.id + " comes"); continue; } f.hp = f.maxHp = 900000; if (e.style == "burst") P().Agent.Warp(spot + Vector3.left * 3); for (int i = 0; i < 900 && !(Heard(e.voice + "_bite") && (e.boss || Heard(e.voice + "_call"))); i++) { r.hp = r.MaxHp; yield return null; }
            Check(e.boss || Heard(e.voice + "_call"), $"{e.id} calls when it sees you"); Check(Heard(e.voice + "_bite"), $"{e.id} is heard as it strikes"); if (!f || !f.Alive) { f = Combat.Spawn(e.id, spot + Vector3.left * 4.5f, null, e.boss); yield return null; f.hp = f.maxHp = 900000; } for (int i = 0; i < 400 && f && !Heard(e.voice + "_hurt"); i++) { r.hp = r.MaxHp; if (i % 20 == 0) f.Hit(5, Element.Sword, false, Vector3.zero, true, P().Hero); yield return null; } Check(Heard(e.voice + "_hurt"), $"{e.id} is heard when hurt");
            for (int i = 0; i < 400 && f && f.Alive; i++) { f.hp = 1; f.Hit(99, Element.Sword, false, Vector3.zero, true, P().Hero); yield return null; } Check(Heard(e.voice + "_die"), $"{e.id} is heard as it falls"); Check(!played.Keys.Any(x => x.StartsWith("m_")), $"{e.id} borrows no other voice");
        }
        Time.captureDeltaTime = 0; Combat.I.Clear();
    }
}
