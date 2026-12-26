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
        public static IEnumerator With(NpcDef n)
        {
            var face = SpriteBank.Face(n.sprite); S.Advance(Goal.Talk, n.id); bool spoke = false;
            foreach (var q in GameData.Quests.Where(q => q.turnIn == n.id && S.Ready(q)).ToList())
            { yield return UI.Say(n.name, face, q.complete); yield return UI.Say(null, null, S.Complete(q)); spoke = true; if (q.id == "m5") yield return Ending(); }

            var offer = GameData.Quests.FirstOrDefault(q => q.giver == n.id && S.Available(q));
            if (offer != null)
            {
                yield return UI.Say(n.name, face, offer.offer);
                yield return UI.Choose(new[] { new Option("Accept: " + offer.title), new Option("Not now") }, new Rect(1090, 620, 600, 130));
                if (UI.Choice == 0) { S.Accept(offer); UI.Toast("New quest: " + offer.title); }
                spoke = true;
            }
            if (!spoke)
            {
                var act = GameData.Quests.FirstOrDefault(q => q.giver == n.id && S.Active(q.id));
                if (act != null) yield return UI.Say(n.name, face, act.progress);
                else
                {
                    var l = n.afterQuest != null && S.Done(n.afterQuest) ? n.afterLines : n.lines;
                    yield return UI.Say(n.name, face, new[] { l[Random.Range(0, l.Length)] });
                }
            }
            if (n.shop != null) yield return Menus.Shop(n);
            if (n.inn) yield return Inn(n, face);
        }
        static IEnumerator Ending()
        {
            yield return UI.Fade(1, 1.2f); Game.I.Save(); yield return UI.Fade(0, 1.2f);
            yield return UI.Say(null, null, new[] { "That night every lantern in Port Halewick was lit, from the market to the last plank of the pier.",
                "Nobody asked what the heroes would do next. For once, nobody needed them to do anything at all.", "THE END",
                "Thank you for playing Financial Quest. You can keep exploring and finish any quests you have left." });
        }
        static IEnumerator Inn(NpcDef n, Sprite face)
        {
            yield return UI.Choose(new[] { new Option("Rest and save", "20", S.gold >= 20), new Option("Leave") }, new Rect(1090, 620, 600, 130));
            if (UI.Choice != 0) yield break;
            S.gold -= 20; yield return UI.Fade(1, .6f); foreach (var m in S.party) m.Restore(); Game.I.Save(); yield return new WaitForSecondsRealtime(.6f); yield return UI.Fade(0, .6f);
            yield return UI.Say(n.name, face, new[] { "Good morning! You look ten years younger. I look the same." });
        }
    }
}
