using UnityEngine;

namespace RPG
{
    [ExecuteAlways, RequireComponent(typeof(SpriteRenderer))]
    public class MonsterSprite : MonoBehaviour
    {
        public string monster;
        void OnEnable() => GetComponent<SpriteRenderer>().sprite = SpriteBank.Monster(monster);
    }
}
