using UnityEngine;

namespace RPG
{
    /// Birds on a rock, seals on a bank: they live where they are put. Come too close and they are off, gulls into the air and seals into the water, and when you have gone they come back.
    public class StrandColony : MonoBehaviour
    {
        public string kind = "gull"; public Vector3[] at; public float near = 5; public bool swims;
        Transform[] who; SpriteRenderer[] pic; float[] gone, seed; Sprite[] art; int up; const float Out = 1.9f;
        void Start() => Place();
        /// Puts them down. Also used to take pictures of a place that is not being played.
        public void Place()
        {
            art = SpriteBank.Critter(kind); if (art == null || who != null && who.Length > 0 && who[0]) return; var p = PlayerController.I; who = new Transform[at.Length]; pic = new SpriteRenderer[at.Length]; gone = new float[at.Length]; seed = new float[at.Length]; var cam = Camera.main;
            for (int i = 0; i < at.Length; i++) { who[i] = new GameObject(kind).transform; who[i].SetParent(transform); who[i].position = at[i]; if (swims) who[i].localScale = Vector3.one * 1.45f; if (cam) who[i].rotation = cam.transform.rotation; pic[i] = who[i].gameObject.AddComponent<SpriteRenderer>(); if (p) pic[i].sharedMaterial = p.sprite.material; pic[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; pic[i].receiveShadows = true; seed[i] = Mathf.Repeat(at[i].x * 7.3f + at[i].z * 3.1f + i * 1.7f, 10); pic[i].flipX = seed[i] > 5; gone[i] = -1; pic[i].sprite = Still(i, 0); }
        }
        Sprite Still(int i, float t) { float q = Mathf.Repeat(t * .35f + seed[i], 6); return swims ? art[q < 3.6f ? 0 : q < 5.4f ? 1 : 2] : art[q < .9f && Mathf.Repeat(t * 5 + seed[i], 1) < .5f ? 1 : 0]; }
        void Update()
        {
            var p = PlayerController.I; var cam = Camera.main; if (!p || !cam || who == null) return; var me = p.transform.position; float dt = Combat.Paused ? 0 : Time.deltaTime; if (Combat.Flat(transform.position - me).sqrMagnitude > 1600) return; bool tide = swims && StrandTide.In;
            for (int i = 0; i < who.Length; i++)
            {
                who[i].rotation = cam.transform.rotation; float d = Combat.Flat(at[i] - me).sqrMagnitude; bool close = d < near * near;
                if (gone[i] < 0) { if (!close && !tide) { pic[i].sprite = Still(i, Time.time); continue; } gone[i] = 0; if (!tide && up++ % 4 == 0) Sparks.Emit(at[i] + Vector3.up * .3f, new Color(1, 1, 1, .7f), 1, 1, .1f, .8f); }
                if (gone[i] <= Out)
                {   // away
                    gone[i] += dt; float k = Mathf.Clamp01(gone[i] / Out), side = seed[i] > 5 ? 1 : -1;
                    if (swims) { who[i].position = at[i] + new Vector3(3.2f * k, -.3f * k, 0); pic[i].flipX = true; pic[i].sprite = art[(int)(gone[i] * 7) % 2]; } else { who[i].position = at[i] + new Vector3(side * 13 * k, 10 * k * k + k * 2, -5 * k); pic[i].flipX = side > 0; pic[i].sprite = art[2 + (int)(gone[i] * 12) % 2]; }
                    if (gone[i] > Out) pic[i].enabled = swims; continue;
                }
                if (swims) { float sea = StrandTide.I ? StrandTide.I.sea.position.y : 4; pic[i].sprite = art[3]; who[i].position = new Vector3(at[i].x + 3.4f + Mathf.Sin(Time.time * .3f + seed[i]) * .8f, sea - .12f + Mathf.Sin(Time.time * 1.4f + seed[i]) * .05f, at[i].z + Mathf.Cos(Time.time * .2f + seed[i]) * .6f); }
                gone[i] += dt; if (d < near * near * 3.2f || tide || gone[i] < 7 + seed[i]) continue; gone[i] = -1; pic[i].enabled = true; who[i].position = at[i];
            }
        }
    }
}
