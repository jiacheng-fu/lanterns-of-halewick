using UnityEngine;

namespace RPG
{
    /// Grows and fades an effect, then removes it.
    public class Fader : MonoBehaviour
    {
        float t, life, size; Renderer r; Color c;
        public void Begin(float time, float scale) { life = time; size = scale; r = GetComponent<Renderer>(); c = r.material.color; transform.localScale = Vector3.one * size * .8f; }
        void Update() { t += Time.deltaTime; float k = t / life; if (k >= 1) { Destroy(gameObject); return; } transform.localScale = Vector3.one * size * Mathf.Lerp(.8f, 1.1f, k); r.material.color = new Color(c.r, c.g, c.b, c.a * (1 - k * k)); }
        void OnDestroy() { if (r) Destroy(r.material); }
    }
}
