using UnityEngine;

namespace RPG
{
    /// Shows an item icon in the world, such as a shop sign or a sword on a wall rack.
    [ExecuteAlways, RequireComponent(typeof(SpriteRenderer))]
    public class IconSprite : MonoBehaviour { public string icon; void OnEnable() => GetComponent<SpriteRenderer>().sprite = UI.Icon(icon); }
}
