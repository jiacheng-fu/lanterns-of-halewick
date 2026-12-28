using System.Linq;
using UnityEngine;

namespace RPG
{
    /// The first pot: a sleepy ramson that sits in the road into Skepley and means no harm, with a bramble right beside it. It comes back until somebody has caught it.
    public class TangleFirst : MonoBehaviour
    {
        public Bramble hole; FieldEnemy beast; float wait; public FieldEnemy Beast => beast; bool Here => Game.I && Game.I.State.Active("tw1") && !Game.I.State.Flag("tw_first");
        bool hint1, hint2;   // a nudge is over for good once its puzzle is, so each one is made when its puzzle begins
        void Update()
        {
            if (Combat.Paused) return; if (Here && !hint1) { hint1 = true; Nudge.For(gameObject, "tw_first", "It isn't doing any harm. It's just in the way, and it looks hungry.", "Point at the bramble beside it and throw the honey in.", () => !Here, 24); }
            if (Game.I && Game.I.State.Active("tw1") && Game.I.State.Flag("tw_first") && !hint2) { hint2 = true; Nudge.For(gameObject, "tw_burr", "Those brambles only shut on something that stops to eat.", "Let a beast come close, then throw honey into the open bramble. It will do the rest.", () => !Game.I.State.Active("tw1") || Game.I.State.Count("burr") > 2, 200, 120); }
 if (!Here) { if (beast) { beast.Fade(); beast = null; } return; }
            if (beast && beast.Snapped) { Game.I.State.SetFlag("tw_first"); var b = beast; beast = null; Banter.Speak("tw_first_done", "Nobody got hurt. Not even the onion. I like this better than swords."); b.Meek = false; b.Fade(); return; }
            if (!beast && (wait -= Time.deltaTime) < 0) { wait = 2; var e = GameData.Enemies["ramson"].Copy(); e.name = "Sleepy Ramson"; e.style = null; e.xp = e.gold = 0; e.dropChance = 0; beast = Combat.Spawn(e, transform.position, null); if (beast) beast.Meek = true; }
            if (beast && PlayerController.I && Combat.Flat(PlayerController.I.transform.position - transform.position).magnitude < 13) Lesson.Want("honey");
        }
    }
}
