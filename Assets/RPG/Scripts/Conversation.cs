using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Decides what a townsperson says: quest turn-in, new quest, shop, inn or small talk.
    public static class Conversation
    {
        static GameState S => Game.I.State;
        public static IEnumerator With(NpcDef n, string sheet = null)
        {
            var face = SpriteBank.Face(sheet ?? n.sprite); S.Advance(Goal.Talk, n.id); if (Guide.Errand?.npc == n.id) Guide.Errand = null; bool spoke = false;
            foreach (var q in GameData.Quests.Where(q => q.turnIn == n.id && S.Ready(q)).ToList())
            { yield return UI.Say(n.name, face, q.complete); yield return Voices(q.id, false); yield return Cheer.Quest(q); spoke = true; if (S.follow == q.id) S.follow = null; yield return Tale.After(q.id); if (q.id == "m5") { yield return Cutscene.Ending(); yield break; } }

            var offer = GameData.Quests.FirstOrDefault(q => q.giver == n.id && S.Available(q));
            if (offer != null)
            {
                yield return UI.Say(n.name, face, offer.offer);
                yield return UI.Choose(new[] { new Option("Accept: " + offer.title, "suits level " + Ahead.Suits(offer)), new Option("Not now") }, new Rect(1090, 620, 600, 130));
                if (UI.Choice == 0) { S.Accept(offer); UI.Toast("New quest: " + offer.title, "t_quests"); Sound.Play("quest", .8f); if (offer.id == "s1" && S.Active("m2")) S.follow = "s1"; if (offer.id == "m1" || offer.id == "m2") yield return Practise(n, face); if (offer.id == "m2" && S.Party("lyra") == null && !S.Done("s1")) { if (S.Active("s1")) S.follow = "s1"; else Guide.Errand = ("lyra", "Not alone"); } }
                spoke = true;
            }
            if (!spoke)
            {
                var act = GameData.Quests.FirstOrDefault(q => q.giver == n.id && S.Active(q.id));
                if (act != null) yield return UI.Say(n.name, face, act.progress);
                else
                {
                    var now = GameData.Later(n.id, S.Done, id => S.quests.FindIndex(o => o.id == id)); var l = now != null ? new[] { now } : n.afterQuest != null && S.Done(n.afterQuest) ? n.afterLines : n.lines;
                    yield return UI.Say(n.name, face, new[] { l[Random.Range(0, l.Length)] });
                }
            }
            if (n.shop != null) yield return Menus.Shop(n);
            if (n.inn) yield return Inn(n, face);
        }
        /// Before the first fights, somebody points out the straw man.
        static IEnumerator Practise(NpcDef n, Sprite face)
        {
            var post = Practice.I; if (!Lesson.On || !post || S.Flag("practised")) yield break; yield return UI.Say(n.name, face, new[] { n.id == "edric" ? "One more thing. Did Hanne ever teach you to use that sword, or only to polish it? The roads aren't safe in the dark. There's a straw man on a post just along the quay. Give it a minute." : "Before you go. If that sword is new to you, the straw man on the quay is a kinder teacher than a goblin." });
            yield return UI.Choose(new[] { new Option("Show me the straw man", "a minute"), new Option("I know how to fight") }, new Rect(1090, 620, 600, 130)); if (UI.Choice != 0) yield break; Guide.Pin = (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, post.transform.position, "Practise with the straw man"); Guide.Plan(); Guide.I.Ask();
        }
        /// Friends in the party have their say.
        public static IEnumerator Voices(string quest, bool before) { bool big = GameData.Quest(quest)?.main ?? false; foreach (var v in GameData.Voices(quest, before, S.party.Select(m => m.id), big ? 3 : 2).ToList()) yield return UI.Say(v.name, SpriteBank.Face(v.sprite), new[] { v.line }); }
        static IEnumerator Inn(NpcDef n, Sprite face)
        {
            yield return UI.Choose(new[] { new Option("Rest and save", "20", S.gold >= 20), new Option("Leave") }, new Rect(1090, 620, 600, 130));
            if (UI.Choice != 0) yield break;
            S.gold -= 20; S.Pass(Mathf.Repeat(8 - S.hour, 24)); yield return UI.Fade(1, .6f); foreach (var m in S.party) m.Restore(); Game.I.Save(); yield return new WaitForSecondsRealtime(.6f); yield return UI.Fade(0, .6f);
            yield return UI.Say(n.name, face, new[] { "Good morning! You look ten years younger. I look the same." });
        }
    }
}
