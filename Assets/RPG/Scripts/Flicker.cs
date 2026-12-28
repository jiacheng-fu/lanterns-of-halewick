using UnityEngine;

namespace RPG
{
    /// Makes a fire or candle light waver.
    public class Flicker : MonoBehaviour
    { Light l; float power, seed, calm = 1; void Awake() { l = GetComponent<Light>(); power = l.intensity; seed = Random.value * 50; } void Update()
        {   // a fire burns lower while a warning lies on the ground beside it, so the red still shows
            float to = 1; foreach (var m in GroundMark.All) if (m && (m.transform.position - transform.position).sqrMagnitude < 196) { to = .45f; break; } calm = Mathf.MoveTowards(calm, to, Time.deltaTime * 4); l.intensity = power * calm * (.86f + .28f * Mathf.PerlinNoise(Time.time * 4, seed));
        } }
}
