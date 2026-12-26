using UnityEngine;

namespace RPG
{
    /// Keeps falling snow around the camera so it fills the view without covering the whole map.
    public class Weather : MonoBehaviour
    { ParticleSystem p; void Awake() { p = GetComponent<ParticleSystem>(); var s = p.shape; s.scale = new Vector3(34, 1, 30); var e = p.emission; e.rateOverTime = 90; } void LateUpdate() { if (PlayerController.I) transform.position = PlayerController.I.transform.position + new Vector3(0, 13, 4); } }
}
