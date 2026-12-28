using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// Clears the screen while nothing is going on. Each part of the display fades by itself and comes back when it has something to say; the small map and the button prompt always stay.
    public static class Calm
    {
        public enum Part { Info, Quest, Party, Skills, Help }
        static readonly CanvasGroup[] on = new CanvasGroup[5]; static readonly float[] until = new float[5]; static string place, quest; static int gold = -1, health = -1, frame; static bool low;
        /// The parent for everything that belongs to one part.
        public static RectTransform Layer(Part p, Transform hud) { var r = UI.Node(p.ToString(), hud); UI.Stretch(r); var g = r.gameObject.AddComponent<CanvasGroup>(); g.blocksRaycasts = false; g.interactable = false; on[(int)p] = g; return r; }
        public static void Wake(Part p, float seconds) => until[(int)p] = Mathf.Max(until[(int)p], Time.unscaledTime + seconds);
        public static float Shown(Part p) => on[(int)p] ? on[(int)p].alpha : 0;
        public static void Tick(string placeNow, string questNow)
        {
            var g = Game.I; var s = g.State; bool back = Time.frameCount - frame > 2; frame = Time.frameCount; int hp = s.party.Sum(m => m.hp), sp = s.party.Sum(m => m.sp);
            if (back) foreach (var p in new[] { Part.Info, Part.Quest, Part.Party, Part.Skills }) Wake(p, 3.5f);   // after a menu, a talk or a loading screen
            if (place != placeNow) { place = placeNow; Wake(Part.Info, 5); } if (gold != s.gold) { gold = s.gold; Wake(Part.Info, 4); } if (quest != questNow) { quest = questNow; Wake(Part.Quest, 8); } if (Guide.Showing || s.playTime < 900 && !g.Fighting) Wake(Part.Quest, 1);   // while you are new, what to do stays on the screen
            if (health >= 0 && hp < health) Wake(Part.Party, 5); health = hp; low = s.party.Any(m => m.hp < m.MaxHp * .35f); if (low) Wake(Part.Party, 1);
            if (g.Fighting) { Wake(Part.Party, 4); Wake(Part.Skills, 4); until[(int)Part.Info] = 0; until[(int)Part.Quest] = Mathf.Min(until[(int)Part.Quest], Time.unscaledTime + 2); }
            var hero = PlayerController.I ? PlayerController.I.Hero : null; if (hero && hero.Busy) { Wake(Part.Party, 3); Wake(Part.Skills, 3); } if (s.playTime < 300) Wake(Part.Help, 1);
            for (int i = 0; i < on.Length; i++) { if (!on[i]) continue; bool show = until[i] > Time.unscaledTime || Settings.Hud.Value == 0 && i != (int)Part.Help; on[i].alpha = Mathf.MoveTowards(on[i].alpha, show ? 1 : 0, Time.unscaledDeltaTime * (show ? 6 : 1.4f)); }
        }
    }
}
