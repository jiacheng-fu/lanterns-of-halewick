using UnityEngine;

namespace RPG
{
    /// Makes something float on the water.
    public class Bob : MonoBehaviour
    { Vector3 home; float seed; void Start() { home = transform.position; seed = home.x + home.z; } void Update() { float t = Time.time + seed; transform.position = home + Vector3.up * Mathf.Sin(t * 1.2f) * .07f; transform.rotation = Quaternion.Euler(Mathf.Sin(t * .9f) * 5, seed * 40 + t * 3, Mathf.Sin(t * 1.1f) * 5); } }
}
