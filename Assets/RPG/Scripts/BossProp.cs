using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RPG
{
    /// Something a great foe has thrown, dropped or swings: an oil barrel, a boulder, an anchor. Lit like everything else that stands there. It goes when its time is up, when its owner falls, and, if it is held, when its owner's guard breaks.
    public class BossProp : MonoBehaviour
    {
        public static readonly List<BossProp> All = new List<BossProp>(); static Material lit; public float left, roll, spin, still = -1; public bool held, rolls; /* how far it lights up the dark on the moor */ public float shine; public Vector3 At => transform.position; public bool Down => fly >= flight;
        /// Asked every frame while it lies on the ground. When it says yes the thing is used up.
        public Func<BossProp, bool> touched; SpriteRenderer sr; Sprite[] pics; Transform stretch; FieldEnemy owner; float clock, fly = 1, flight = 1, arc, high; Vector3 from, to; Renderer plate; Transform pin; float fade = -1;
        void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this);
        public static BossProp Put(string art, Vector3 at, float high, FieldEnemy owner, float time, bool held = true)
        {
            var g = new GameObject("Prop " + art); g.transform.position = at; var p = g.AddComponent<BossProp>(); p.owner = owner; p.left = time; p.held = held; p.high = high; p.stretch = new GameObject("Stretch").transform; p.stretch.SetParent(g.transform, false); var s = new GameObject("Picture", typeof(SpriteRenderer)); s.transform.SetParent(p.stretch, false); p.sr = s.GetComponent<SpriteRenderer>(); p.pics = Fx.Art(art); p.sr.sprite = p.pics[0]; if (!lit) lit = new Material(Shader.Find("RPG/SpriteLit")); p.sr.sharedMaterial = lit; p.sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; p.sr.receiveShadows = true;
            var b = p.pics[0]; s.transform.localScale = Vector3.one * high / (b.rect.height / b.pixelsPerUnit); s.transform.localPosition = Vector3.up * (b.pivot.y < 1 ? 0 : high * .5f); p.Turn(); return p;
        }
        /// A coloured disc on the ground, for what is not a danger. It can follow somebody.
        public static BossProp Plate(Vector3 at, float r, Color c, FieldEnemy owner, float time, Transform follow = null) { var g = new GameObject("Prop plate"); g.transform.position = at; var p = g.AddComponent<BossProp>(); p.owner = owner; p.left = time; p.held = true; p.pin = follow; p.plate = GroundMark.Disc(g.transform, c); p.plate.transform.localPosition = Vector3.up * .1f; p.plate.transform.localScale = Vector3.one * r * 2; return p; }
        public void Paint(Color c) { if (plate) plate.material.color = c; }
        /// Through the air to another place.
        public BossProp Throw(Vector3 a, Vector3 b, float time, float height) { from = a; to = b; flight = time; fly = 0; arc = height; transform.position = a; return this; }
        void Update()
        {
            if (Combat.Paused) return; float dt = Time.deltaTime; if (!owner || !owner.Alive || held && owner.Broken) { Break(); return; }
            clock += dt; if (fly < flight) { fly += dt; float k = Mathf.Clamp01(fly / flight); transform.position = Vector3.Lerp(from, to, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * arc; if (spin != 0) roll += spin * dt; } else if (pin) transform.position = pin.position;
            if (pics != null) { int n = pics.Length; sr.sprite = pics[still >= 0 ? Mathf.Min(n - 1, (int)still) : rolls ? (int)Mathf.Repeat(roll / 90, n) : (int)(clock * 8) % n]; }
            if ((left -= dt) <= 0) { Destroy(gameObject); return; } if (Down && touched != null && touched(this)) Destroy(gameObject);
        }
        void LateUpdate() { if (sr) Turn(); }
        void Turn() { var c = Camera.main; if (!c) return; stretch.localScale = new Vector3(1, CameraRig.Tall(c, transform.position), 1); sr.transform.rotation = Quaternion.Euler(0, c.transform.eulerAngles.y, rolls ? 0 : roll); }
        /// Falls to pieces.
        public void Break() { if (sr) { Fx.Play("dust", transform.position + Vector3.up * high * .4f, high * .7f, null, 0, false, false, 16); Combat.Burst(transform.position + Vector3.up * high * .4f, new Color(.75f, .68f, .6f), 8, 3, .16f); } Destroy(gameObject); }
    }

    /// One flare of light that is gone again after a moment.
    public class Flare : MonoBehaviour
    {
        Light l; float t, time, power; Transform on; Vector3 off;
        public static void Up(Transform on, float high, Color c, float range, float power, float time) { var g = new GameObject("Flare"); g.transform.position = on.position + Vector3.up * high; var f = g.AddComponent<Flare>(); f.on = on; f.off = Vector3.up * high + Vector3.forward * .8f; f.time = time; f.power = power; f.l = g.AddComponent<Light>(); f.l.type = LightType.Point; f.l.color = c; f.l.range = range; f.l.intensity = 0; f.l.shadows = LightShadows.None; }
        void Update() { t += Time.deltaTime; if (t >= time || !on) { Destroy(gameObject); return; } float k = t / time; l.intensity = power * Mathf.Min(1, k * 6) * (1 - k) * (.88f + .12f * Mathf.Sin(t * 43)); transform.position = on.position + off; }
    }
}
