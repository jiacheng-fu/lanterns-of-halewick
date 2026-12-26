using UnityEngine;

namespace RPG
{
    /// Makes a fire or candle light waver.
    public class Flicker : MonoBehaviour
    { Light l; float power, seed; void Awake() { l = GetComponent<Light>(); power = l.intensity; seed = Random.value * 50; } void Update() => l.intensity = power * (.86f + .28f * Mathf.PerlinNoise(Time.time * 4, seed)); }
}
