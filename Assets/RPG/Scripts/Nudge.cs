using System;
using UnityEngine;

namespace RPG
{
    /// Help for somebody who is stuck, and only then. It waits beside a puzzle: after a while without progress a friend drops a hint, and after as long again says it outright. Made while the game runs, by the puzzle it belongs to.
    public class Nudge : MonoBehaviour
    {
        public string id, soft, clear; public float reach = 26, wait = 75; public Func<bool> done; public int Said { get; private set; } float t; int fails;
        public static Nudge For(GameObject on, string id, string soft, string clear, Func<bool> done, float reach = 26, float wait = 75) { var n = on.AddComponent<Nudge>(); n.id = id; n.soft = soft; n.clear = clear; n.done = done; n.reach = reach; n.wait = wait; return n; }
        /// Something moved on: the waiting starts afresh.
        public void Progress() { t = 0; fails = 0; }
        /// It went wrong. The second time brings the hint at once.
        public void Failed() { if (++fails >= 2) { t = Mathf.Max(t, Said == 0 ? wait : wait * 2); fails = 0; } }
        void Update()
        {
            if (!Game.I || !Game.I.InWorld || Game.I.Busy || Game.I.InCutscene || Game.I.Fighting || Coach.Hints.Value == 0 || Said > 1 || !PlayerController.I) return; if (done != null && done()) { enabled = false; return; }
            if ((PlayerController.I.transform.position - transform.position).sqrMagnitude > reach * reach) return; t += Time.deltaTime; if (t < wait * (Said + 1) || !Banter.Speak(id + Said, Said == 0 ? soft : clear)) return; Said++;
        }
    }
}
