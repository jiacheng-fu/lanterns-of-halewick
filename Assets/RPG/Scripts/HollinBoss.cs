using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RPG
{
    public partial class FieldEnemy
    {
        int douts;
        /// The Douter does three things nobody else does, in turn, and all of them are about your lantern. In the dark it can hardly be hurt: keep a light on it.
        IEnumerator Douter(Hero hero, float q) { switch (douts++ % 3) { case 0: return BiteTheWick(q); case 1: return LightsOut(q); default: return EyesInTheDark(q); } }

        /// It goes for the lantern. If it catches whoever carries it, the light is gone until it is lit again at a stone.
        IEnumerator BiteTheWick(float q)
        {
            Shout("It wants the lantern"); for (int k = 0; k < (fury ? 2 : 1); k++)
            {
                var p = PlayerController.I; if (!p || !p.Hero.Alive) break; var d = aim = Combat.Flat(p.transform.position - transform.position).normalized; float len = Mathf.Clamp(Combat.Flat(p.transform.position - transform.position).magnitude + 2.5f, 6, 13), time = (k == 0 ? 1.05f : .8f) * q; Turn(d); GroundMark m = null;
                m = GroundMark.Line(transform.position, d, len, 2.7f, time, this, () => { bool caught = m.Covers(p.transform.position) && !p.Hero.Dodging; Land(m, .85f); Claw(aim, Mathf.Min(len - 1, 4), 1.9f, Shot); Sound.Any("swing", 3, .7f); if (caught && HollinLamp.I) HollinLamp.I.Snuff(); }); yield return Windup(time); yield return Dash(d, len * .85f, .24f); yield return Wait(.25f);
            }
            yield return Wait(1);
        }

        /// The dark comes in over the whole ring and bites. Your lantern keeps it off where you stand. Without it, only the burning stones do, and each time one of those goes out.
        IEnumerator LightsOut(float q)
        {
            Shout("Lights out"); Sound.Play("spell", .8f); var p = PlayerController.I; if (!p) yield break; var burning = HollinStone.All.Where(s => s.Burning).OrderBy(s => (s.transform.position - p.transform.position).sqrMagnitude).ToList(); if (burning.Count > 1) { burning[burning.Count - 1].Light(false); burning.RemoveAt(burning.Count - 1); }
            var pools = burning.Select(s => Ground(s.transform.position)).ToList(); bool lamp = HollinLamp.I && HollinLamp.I.Lit; if (lamp) pools.Add(Ground(p.transform.position)); if (pools.Count == 0) pools.Add(Ground(p.transform.position + p.Hero.Facing * 2)); var c = Ground(p.transform.position); float time = (lamp ? 2.2f : 3) * Mathf.Lerp(1, q, .5f); GroundMark m = null;
            m = GroundMark.Dark(c, 15, pools, HollinStone.Wide, time, this, () => { Land(m, 1.25f); CameraRig.Kick(.5f); Sound.Cry(def.voice, .7f, .05f, .9f, "bite"); for (int i = 0; i < 16; i++) { var o = c + Way(i * 22.5f) * (4 + i % 3 * 2.6f); if (m.Covers(o)) Fx.Play("darkburst", o + Vector3.up * .6f, 1.5f, new Color(.4f, .34f, .5f), 0, false, false, 17); } if (fury && HollinLamp.I) HollinLamp.I.Snuff(); });
            foreach (var o in pools) Combat.Burst(o + Vector3.up * .5f, new Color(1, .8f, .4f), 12, 2, .2f); yield return Windup(time); yield return Wait(1.5f);
        }

        /// It goes out like a lamp. Pairs of eyes open round you, and it comes from each of them in the order they opened.
        IEnumerator EyesInTheDark(float q)
        {
            Shout("Eyes in the dark"); yield return Windup(.4f * q); Fx.Play("darkburst", transform.position + Vector3.up, 2.4f, new Color(.35f, .3f, .45f), 0, false, false, 14); Hidden = true; sr.enabled = false; var hero = Combat.NearestHero(transform.position); if (!hero) { Up(); yield break; }
            var c = hero.transform.position; var eyes = new List<Vector3>(); float a = Random.Range(0, 360f); int n = fury ? 4 : 3; for (int i = 0; i < 24 && eyes.Count < n; i++) { var p = Ground(c + Way(a + i * 83) * 6.4f, 1); if (Combat.Clear(c, p) && !eyes.Exists(o => (o - p).magnitude < 3.4f)) eyes.Add(p); }
            for (int i = 0; i < eyes.Count; i++) { Sound.Cry(def.voice, .3f + .1f * i, .2f); yield return Stare(eyes, i + 1, .42f * q); }
            for (int i = 0; i < eyes.Count; i++)
            {
                hero = Combat.NearestHero(eyes[i]); if (!hero) break; if (agent.isOnNavMesh) agent.Warp(eyes[i]); var d = aim = To(hero); Turn(d); Beam(transform.position, d, 12, 2.5f, .72f * q, 1); yield return Stare(eyes.GetRange(i, eyes.Count - i), eyes.Count - i, .6f * q); sr.enabled = true; yield return Dash(d, 11, .28f); if (i < eyes.Count - 1) { sr.enabled = false; Fx.Play("darkburst", transform.position + Vector3.up, 1.6f, new Color(.35f, .3f, .45f), 0, false, false, 16); }
            }
            lean = 0; Up(); yield return Wait(1.5f);   // out of breath: hit it now
        }
        /// The first of these eyes stay open for a while.
        IEnumerator Stare(List<Vector3> eyes, int open, float time)
        {
            var side = Camera.main ? Camera.main.transform.right : Vector3.right; float spark = 0; for (float t = 0; t < time;) { if (!Combat.Paused) { t += Time.deltaTime; if ((spark -= Time.deltaTime) < 0) { spark = .05f; for (int i = 0; i < open; i++) foreach (int s in new[] { -1, 1 }) Sparks.Emit(eyes[i] + Vector3.up * 1.7f + side * .3f * s, new Color(1, .62f, .2f), 1, .05f, .3f, .16f); } } yield return null; }
        }
    }
}
