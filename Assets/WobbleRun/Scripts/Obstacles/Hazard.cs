using UnityEngine;

namespace WobbleRun
{
    public class Hazard : MonoBehaviour
    {
        public const int Layer = 8;
        [SerializeField] float pushSpeed = 8.5f;

        public Vector3 PushAt(Vector3 feet)
        {
            float side = feet.x < transform.position.x ? -1 : 1;
            return new Vector3(side * .85f, 0, -.53f) * pushSpeed;
        }
    }
}
