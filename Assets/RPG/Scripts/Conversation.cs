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
            { yield return UI.Say(n.name, face, q.complete); yield return UI.Say(null, null, Won(q)); spoke = true; if (q.id == "m5") yield return Cutscene.Ending(); }

            var offer = GameData.Quests.FirstOrDefault(q => q.giver == n.id && S.Available(q));
            if (offer != null)
            {
                yield return UI.Say(n.name, face, offer.offer);
                yield return UI.Choose(new[] { new Option("Accept: " + offer.title), new Option("Not now") }, new Rect(1090, 620, 600, 130));
                if (UI.Choice == 0) { S.Accept(offer); UI.Toast("New quest: " + offer.title, "t_quests"); Sound.Play("quest", .8f); }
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
        static System.Collections.Generic.List<string> Won(QuestDef q) { Sound.Play("levelup", .8f); return S.Complete(q); }
        static IEnumerator Inn(NpcDef n, Sprite face)
        {
            yield return UI.Choose(new[] { new Option("Rest and save", "20", S.gold >= 20), new Option("Leave") }, new Rect(1090, 620, 600, 130));
            if (UI.Choice != 0) yield break;
            S.gold -= 20; S.Pass(Mathf.Repeat(8 - S.hour, 24)); yield return UI.Fade(1, .6f); foreach (var m in S.party) m.Restore(); Game.I.Save(); yield return new WaitForSecondsRealtime(.6f); yield return UI.Fade(0, .6f);
            yield return UI.Say(n.name, face, new[] { "Good morning! You look ten years younger. I look the same." });
        }
    }
}
