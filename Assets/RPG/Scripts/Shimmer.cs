using UnityEngine;

namespace RPG
{
    /// Lamp light on moving water: it sways and breathes a little.
    public class Shimmer : MonoBehaviour
    {
        float at; void Start() => at = transform.position.x * 3.1f + GetComponent<Renderer>().bounds.center.x;
        void Update() { float t = Time.time * 1.3f + at; transform.position = new Vector3(Mathf.Sin(t) * .09f + Mathf.Sin(t * 2.3f) * .04f, Mathf.Sin(t * .8f) * .015f, 0); }
    }
}
