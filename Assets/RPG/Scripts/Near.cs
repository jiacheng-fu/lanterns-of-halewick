using System.Collections.Generic;
using UnityEngine;

namespace RPG
{
    /// Decides which of the things within reach the button means. The nearest one wins, the one the hero looks at a little sooner, and when several are close together the player can go through them.
    public static class Near
    {
        /// Everything within reach, the likeliest first.
        public static readonly List<IInteractable> All = new List<IInteractable>();
        static readonly List<(IInteractable c, float d)> found = new List<(IInteractable, float)>(); static IInteractable last, chosen; static Vector3 chosenAt;
        /// Set by tests in place of the wheel or a key.
        public static int TestStep;
        public static IInteractable Pick(List<IInteractable> all, Vector3 me, Vector3 facing, float range, System.Predicate<IInteractable> want = null)
        {
            found.Clear(); All.Clear(); foreach (var c in all)
            {
                if (!c.Usable || want != null && !want(c)) continue; var to = Combat.Flat(c.Position - me); float d = Vector3.Distance(c.Position, me); if (d > (c is BossSpot ? range + 1.4f : range)) continue;   // they are big, and pace about
                if (c is Npc n && n.Mark != null) d -= n.Mark == "m_side" ? .8f : 2.6f;   // somebody the story is waiting for comes before everything
                else if (c is Npc k && (k.Def.inn || k.Def.shop != null && k.Def.shop.Length > 0)) d -= .9f;   // a shopkeeper comes before the customer standing in front of the counter
                if (c is Animal || c is HollinPot) d += 1.3f;   // a dog at your heels never takes the button from a person
                if (Guide.Target is Vector3 goal && Combat.Flat(goal - c.Position).sqrMagnitude < 1.2f) d -= 1.5f;   // what the arrows lead to comes before what happens to stand beside it
                if (c is Boat) d -= 1.6f;   // the boat comes before the fishing beside it
                if (to.sqrMagnitude > .1f) d -= Mathf.Max(0, Vector3.Dot(to.normalized, facing)) * .45f; if (ReferenceEquals(c, last)) d -= .3f;   // the prompt does not flicker between two things
                found.Add((c, d));
            }
            found.Sort((a, b) => a.d.CompareTo(b.d)); foreach (var f in found) All.Add(f.c); if (All.Count == 0) { chosen = last = null; return null; }
            if (chosen != null && (!All.Contains(chosen) || (me - chosenAt).sqrMagnitude > 9)) chosen = null; return last = chosen ?? All[0];
        }
        /// The next thing in the ring. The order is fixed by place, so going round always comes past everything.
        public static void Step(int by, Vector3 me)
        {
            if (All.Count < 2) return; var ring = new List<IInteractable>(All); ring.Sort((a, b) => Turn(a, me).CompareTo(Turn(b, me))); int at = ring.IndexOf(last); chosen = last = ring[((at + by) % ring.Count + ring.Count) % ring.Count]; chosenAt = me; Sound.Play("move", .5f);
        }
        static float Turn(IInteractable c, Vector3 me) { var d = c.Position - me; return Mathf.Atan2(d.x, d.z) * 1000 + (((Object)c).GetInstanceID() & 63) * .01f; }
        /// What else is here, for the line above the prompt.
        public static string Others { get { if (All.Count < 2) return ""; var s = ""; int n = 0; foreach (var c in All) { if (ReferenceEquals(c, last) || c.Prompt == null) continue; if (n++ == 2) { s += "   ..."; break; } s += (s.Length > 0 ? "   <color=#8A8FA0>or</color>   " : "") + c.Prompt; } return s; } }
    }
}
