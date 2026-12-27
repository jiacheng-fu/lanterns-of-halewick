using UnityEngine;

namespace RPG
{
    /// Still picture of a boss waiting for a challenger. Breathes slowly.
    [ExecuteAlways, RequireComponent(typeof(SpriteRenderer))]
    public class MonsterSprite : MonoBehaviour
    {
        public string monster; float size = 1;
        void OnEnable() { var r = GetComponent<SpriteRenderer>(); r.sprite = SpriteBank.Monster(monster); if (r.sprite) size = GameData.Enemies[monster].height / (r.sprite.rect.height / SpriteBank.PixelsPerUnit); transform.localScale = Vector3.one * size; }
        void Update() { if (Application.isPlaying) { float p = Mathf.Sin(Time.time * 1.7f) * .022f; transform.localScale = new Vector3(size * (1 - p * .5f), size * (1 + p) * CameraRig.Tall(Camera.main, transform.position), size); } }
    }
}
