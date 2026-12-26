using UnityEngine;

namespace RPG
{
    /// Turns something steadily, such as windmill sails.
    public class Spin : MonoBehaviour { public Vector3 axis = Vector3.forward; public float speed = 14; void Update() => transform.Rotate(axis, speed * Time.deltaTime, Space.Self); }
}
