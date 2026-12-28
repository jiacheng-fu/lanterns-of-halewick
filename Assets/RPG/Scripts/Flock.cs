using UnityEngine;

namespace RPG
{
    /// A few birds that belong to a place: they circle over it, sit down on it, and go up again when somebody comes close. At night they stay down. Only for looking at.
    public class Flock : MonoBehaviour
    {
        public string kind = "gull"; public int count = 6; public float wide = 12, high = 8; public Vector3[] perches = new Vector3[0];
        class Bird { public Transform t; public SpriteRenderer sr; public Vector3 at, from; public float turn, speed, far, up, seed, clock, sit; public int perch = -1; }
        Bird[] birds; Sprite[] art; bool shown = true;
        bool Taken(int p) { foreach (var b in birds) if (b.perch == p) return true; return false; }
        void Make()
        {
            art = SpriteBank.Critter(kind); if (art == null || art.Length < 4) { enabled = false; return; }
            birds = new Bird[count]; for (int i = 0; i < count; i++)
            {
                var g = new GameObject(kind); g.transform.SetParent(transform, false); var sr = g.AddComponent<SpriteRenderer>(); sr.sprite = art[2]; sr.sharedMaterial = PlayerController.I.sprite.material; sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                birds[i] = new Bird { t = g.transform, sr = sr, turn = i * 6.28f / count + Random.value, speed = (i % 3 == 0 ? -1 : 1) * Random.Range(.24f, .4f), far = Random.Range(.55f, 1), up = Random.Range(.7f, 1.25f), seed = Random.value * 40, clock = Random.Range(0, 20f) }; birds[i].at = Ring(birds[i]);
            }
            for (int i = 0; i < count && i * 2 < perches.Length; i++) Land(birds[i], i * 2, true);
        }
        Vector3 Ring(Bird b) => transform.position + new Vector3(Mathf.Cos(b.turn) * wide * b.far, high * b.up + Mathf.Sin(b.turn * 2.3f + b.seed) * .8f, Mathf.Sin(b.turn) * wide * b.far * .6f);
        void Land(Bird b, int p, bool now = false) { b.perch = p; b.from = b.at; b.sit = now ? 1 : 0; b.clock = Random.Range(8, 26f); if (now) b.at = perches[p]; }
        void Update()
        {
            var p = PlayerController.I; var cam = Camera.main; if (!p || !cam) return; var me = p.transform.position; bool near = Combat.Flat(me - transform.position).sqrMagnitude < 46 * 46; if (birds == null) { if (!near) return; Make(); if (birds == null) return; }
            if (near != shown) { shown = near; foreach (var b in birds) b.sr.enabled = near; } if (!near) return; float dt = Combat.Paused ? 0 : Time.deltaTime; bool night = DayNight.IsNight;
            foreach (var b in birds)
            {
                b.clock -= dt; var was = b.at; Sprite s;
                if (b.perch >= 0 && b.sit >= 1)
                {
                    s = art[Mathf.Repeat(b.clock * .7f + b.seed, 5) < .5f && !night ? 1 : 0]; if (Combat.Flat(me - b.at).sqrMagnitude < 10 || b.clock < 0 && !night) { b.perch = -1; b.sit = 0; b.clock = Random.Range(9, 24f); b.turn = Mathf.Atan2(b.at.z - transform.position.z, b.at.x - transform.position.x); }
                }
                else if (b.perch >= 0) { b.sit += dt / 2.6f; float k = 1 - (1 - b.sit) * (1 - b.sit); b.at = Vector3.Lerp(b.from, perches[b.perch], k); s = art[(int)(Time.time * 11 + b.seed) % 2 + 2]; }
                else
                {
                    b.turn += b.speed * dt; b.at = Vector3.MoveTowards(b.at, Ring(b), dt * 7); s = art[Mathf.Repeat(Time.time * .4f + b.seed, 2) < .8f ? (int)(Time.time * 9 + b.seed) % 2 + 2 : 2];
                    if ((b.clock < 0 || night) && perches.Length > 0) { int to = Random.Range(0, perches.Length); if (Taken(to) || Combat.Flat(me - perches[to]).sqrMagnitude < 30) b.clock = 2; else Land(b, to); }
                }
                float x = Vector3.Dot(b.at - was, cam.transform.right); if (Mathf.Abs(x) > 1e-4f) b.sr.flipX = x < 0; b.sr.sprite = s; b.sr.enabled = Vector3.Dot(b.at - cam.transform.position, cam.transform.forward) > 9; b.t.position = b.at; b.t.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0); b.t.localScale = new Vector3(1, CameraRig.Tall(cam, b.at), 1);
            }
        }
    }
}
