using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG
{
    /// The lantern lit from the great lamp. It opens the dark round you for as long as the flame lasts. When it goes out you are back at the last light you stood in, and nothing is lost.
    public class HollinLamp : MonoBehaviour
    {
        public static HollinLamp I; public static bool Strict; public const float Life = 34; public float Flame = 1; public bool Out; public HollinPost Stand; public Transform hand; public Light glow; Vector3 safe; bool placed, walking; float lost, low, cold, told, bare; int had = -1; int hp = -1; string who;
        /// From the day Gran puts it in your hands.
        public static bool Carried => Game.I && Game.I.State != null && Game.I.State.Q("h12") != null; void Awake() => I = this; void OnDestroy() { if (I == this) I = null; }
        static bool Quiet => !Strict && Application.isBatchMode; public bool Lit => Carried && !Out && !Stand; public float Wide => Combat.I && Combat.I.Boss ? 4.4f : Mathf.Lerp(2.3f, 6, Mathf.Sqrt(Flame));
        public void Shine(List<Vector4> to)
        {
            var p = PlayerController.I; if (!p) return; if (Lit) to.Add(Round(p.transform.position, Wide)); if (Stand) to.Add(Round(Stand.transform.position, Stand.Wide)); foreach (var s in HollinStone.All) if (s.Shining) to.Add(Round(s.transform.position, HollinStone.Wide)); foreach (var b in BossProp.All) if (b.shine > 0) to.Add(Round(b.At, b.shine));
        }
        static Vector4 Round(Vector3 p, float r) => new Vector4(p.x, 0, p.z, r);
        void LateUpdate()
        {
            var p = PlayerController.I; bool live = p && Game.I && Game.I.InWorld && !Game.I.InCutscene && !Cutscene.Alone; float deep = live ? HollinDark.Deep(p.transform.position) : 0; bool show = live && Lit && (deep > .05f || HollinDark.Close(p.transform.position, 9) || DayNight.Hour > 18.5f || DayNight.Hour < 6);
            if (hand.gameObject.activeSelf != show) hand.gameObject.SetActive(show); if (show && Camera.main) { var side = Camera.main.transform.right * (Vector3.Dot(p.Hero.Facing, Camera.main.transform.right) < -.2f ? -.42f : .42f); hand.position = p.transform.position + side + Vector3.up * (.72f + .03f * Mathf.Sin(Time.time * 5)) + Combat.Flat(-Camera.main.transform.forward).normalized * .12f; hand.rotation = Camera.main.transform.rotation; glow.intensity = (.9f + 1.3f * Flame) * (.92f + .16f * Mathf.PerlinNoise(Time.time * 6, 3)) * (Flame < .25f ? .6f + .4f * Mathf.PerlinNoise(Time.time * 14, 8) : 1); glow.range = Wide + 2.5f; }
            if (!live || Combat.Paused || walking) return; float dt = Time.deltaTime; var m = p.Hero.M; if (Combat.I.Boss) { Ring(p, dt); return; } if (Out) Out = false; if (!placed) { placed = true; safe = deep > 0 ? Game.I.Zone.defaultSpawn.position : p.transform.position; }
            if (Stand) { Flame = 1; lost = 0; return; } if (deep > .1f && !Carried && Time.time > told) { told = Time.time + 6; CombatHud.Say(p.transform.position + Vector3.up * 1.5f, "Too dark. You need a light from Gran's lamp", new Color(1, .8f, .5f), 1.2f); } Help(); if (deep <= 0) { if (!Game.I.Fighting) safe = p.transform.position; Flame = Mathf.Min(1, Flame + dt * .6f); lost = low = 0; hp = -1; return; } if (deep < .5f) return;
            if (!Carried) { if ((lost += dt) > 4 && !Quiet && !Boat.Current) Game.I.Run(Back("You can't see your own hand in here, so you turn back. " + (Game.I.State.Done("h11") ? "Gran has a lantern for you, up at the lighthouse." : "It needs a lantern lit from the great lamp. Gran keeps that, up at the lighthouse."))); return; }
            Flame -= dt / Life * (Game.I.Fighting ? .4f : 1); if (m != null) { if (who == m.id && hp > 0 && m.hp < hp) { Flame -= .05f; Combat.Burst(hand.position, new Color(1, .7f, .3f), 6, 3, .12f); } who = m.id; hp = m.hp; } if (Flame < .25f && (low -= dt) < 0) { low = 4; CombatHud.Say(p.transform.position + Vector3.up * 1.4f, "The flame is low", new Color(1, .75f, .4f)); Sound.Play("cancel", .3f); }
            if (Flame <= 0) { Flame = 0; if (Quiet) Flame = 1; else Game.I.Run(Back(Game.I.State.Flag("hollinout") ? null : "The flame has burned down. You feel your way back along the wall to the last light, and it catches again. Nothing is lost. Each post you light is a place to start from.")); }
        }
        /// The lesson comes once, by the first post. After that nobody says anything, unless you have been getting nowhere for a while.
        void Help()
        {
            if (!Carried) return; var s = Game.I.State; int now = 0; foreach (var x in HollinPost.All) if (s.Flag(x.flag)) now++; if (now != had) { had = now; if (nudge) nudge.Progress(); } string q = s.Active("h12") ? "h12" : s.Active("h13") ? "h13" : s.Active("h15") && !s.Flag("hl_south") ? "h15" : null; if (q == null || q != "h15" && s.Ready(GameData.Quest(q))) return;
            if (HollinPost.All.Any(x => !s.Flag(x.flag) && Combat.Flat(x.transform.position - PlayerController.I.transform.position).magnitude < 16)) Lesson.Want("hollinlamp"); if (nudge && nudge.id == "hollin" + q) return; if (nudge) Destroy(nudge);
            nudge = Nudge.For(gameObject, "hollin" + q, q == "h15" ? "There's one more blue light. It looks out south, over the water." : "See that blue glow, out in the dark? That's a post nobody has lit.", $"Walk to a blue post and stand the lantern in it. {UI.K("G", "L3")} shows us the way to one.", () => Game.I.State.Done(q), 999);
        }
        public Nudge nudge;
        IEnumerator Back(string say)
        {
            walking = true; Sound.Play("cancel", .6f); yield return UI.Fade(1, .7f); foreach (var f in Combat.Foes.ToList()) if (f && HollinDark.Deep(f.transform.position) > .3f) Destroy(f.gameObject); PlayerController.I.Warp(safe); foreach (var m in Game.I.State.party) if (m.hp <= 0) m.hp = Mathf.Max(1, m.MaxHp / 6); Flame = 1; lost = 0; hp = -1; if (Carried) { Game.I.State.SetFlag("hollinout"); if (nudge) nudge.Failed(); } yield return new WaitForSecondsRealtime(.2f); yield return UI.Fade(0, .7f); if (say != null) yield return UI.Say(null, null, new[] { say }); else UI.Toast("The flame went out. You are back at the last light."); walking = false;
        }

        // ---------------------------------------------------------------- in the ring, against the Douter
        /// It has bitten the wick off. Any stone that still burns will light it again.
        public void Snuff() { if (Out || !Combat.I.Boss) return; Out = true; var p = PlayerController.I.transform.position; Fx.Play("darkburst", p + Vector3.up, 1.6f, new Color(.4f, .34f, .5f), 0, false, false, 16); CombatHud.Say(p + Vector3.up * 1.4f, "Your lantern is out! Light it at a stone", new Color(1, .75f, .4f), 1.3f); Sound.Play("cancel", .8f); }
        void Ring(PlayerController p, float dt)
        {
            Flame = 1; HollinStone at = null; foreach (var s in HollinStone.All) if (Combat.Flat(s.transform.position - p.transform.position).magnitude < 2.3f) at = s;
            if (Out && (bare += dt) > 7) { bare = 0; CombatHud.Say(p.transform.position + Vector3.up * 1.5f, "Your lantern is out. Light it at a burning stone", new Color(1, .75f, .4f), 1.3f); } if (!Combat.Bot) at = null; if (at && at.Burning && Out) { Relit(p); } else if (at && !at.Burning && Lit) at.Warm(dt);
            if (Out && HollinStone.All.All(s => !s.Burning)) { if ((cold += dt) > 3.5f) { cold = 0; foreach (var s in HollinStone.All) s.Light(true); Shake(); } } else cold = 0;
        }
        public void Relit(PlayerController p)
        {
            Out = false; bare = 0; { Sound.Play("spell", .7f); Combat.Burst(p.transform.position + Vector3.up, new Color(1, .76f, .36f), 26, 4, .2f); CombatHud.Say(p.transform.position + Vector3.up * 1.4f, "Lit again", UI.Gold); }
        }
        void Shake() { CameraRig.Kick(.3f); Sound.Play("spell", 1); CombatHud.Say(transform.position + Vector3.up * 3, "The first fire remembers", UI.Gold, 1.3f); }
        /// Where a player who knows the fight would go now. The automatic one asks.
        public static bool Bot(Vector3 from, out Vector3 way)
        {
            way = Vector3.zero; if (I && I.Stand) { var o = Combat.Flat(I.Stand.transform.position - from); var foe = Combat.Nearest(from, 30); if (o.magnitude < 3 || foe && Combat.Flat(foe.transform.position - I.Stand.transform.position).magnitude < 10 && o.magnitude < 9) return false; way = o.normalized; return true; } if (!I || !I.Out || !Combat.I.Boss) return false; var s = HollinStone.All.Where(x => x.Burning).OrderBy(x => (x.transform.position - from).sqrMagnitude).FirstOrDefault(); if (!s) return false; way = Combat.Flat(s.transform.position - from).normalized; return true;
        }
    }
}
