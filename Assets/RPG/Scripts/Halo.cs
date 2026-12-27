using UnityEngine;

namespace RPG
{
    /// The visible glow around a lamp. Follows the brightness of the light it belongs to.
    [ExecuteAlways]
    public class Halo : MonoBehaviour
    {
        public Light source; public float size = 3; public float power = 1, dim = 1; MeshRenderer r; static MaterialPropertyBlock block; static readonly int Col = Shader.PropertyToID("_Color"), Size = Shader.PropertyToID("_Size");
        void OnEnable() { r = GetComponent<MeshRenderer>(); LateUpdate(); }
        void LateUpdate()
        {
            if (!source || !r || !r.isVisible && Time.frameCount % 20 != 0 && Application.isPlaying) return; if (block == null) block = new MaterialPropertyBlock();
            float i = source.enabled ? source.intensity * power * dim : 0; block.SetColor(Col, Color.Lerp(source.color, source.color.linear, .35f) * i * .26f); block.SetFloat(Size, size * (.8f + .1f * Mathf.Min(i, 5))); r.SetPropertyBlock(block);
        }
    }
}
