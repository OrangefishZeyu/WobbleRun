using UnityEngine;

namespace WobbleRun
{
    [RequireComponent(typeof(BoxCollider))]
    public class MovingBlock : TrackMotion
    {
        [SerializeField] float travel = 2.1f;
        [SerializeField] float cycleSeconds = 3.4f;
        [SerializeField, Min(.1f)] float bounceDistance = 3.2f;
        [SerializeField, Range(.1f, .6f)] float bounceDuration = .3f;
        Vector3 centre;
        Vector3 velocity;
        BoxCollider box;
        public float BounceDuration => Mathf.Max(.1f, bounceDuration);

        void Awake()
        {
            centre = transform.localPosition;
            box = GetComponent<BoxCollider>();
        }

        public override void Sample(float elapsed)
        {
            float frequency = 2f * Mathf.PI * Difficulty / Mathf.Max(.1f, cycleSeconds);
            float phase = elapsed * frequency;
            transform.localPosition = centre + Vector3.right * (travel * Mathf.Sin(phase));
            velocity = transform.parent.TransformVector(Vector3.right * (travel * frequency * Mathf.Cos(phase)));
        }

        public Vector3 BounceVelocity(Vector3 feet, Vector3 playerVelocity)
        {
            // Front and side faces respond differently, even when the trigger has already reached the player.
            var bounds = box.bounds;
            Vector3 offset = feet - bounds.center;
            Vector3 flatPosition = new Vector3(feet.x, bounds.center.y, feet.z);
            Vector3 normal = flatPosition - bounds.ClosestPoint(flatPosition);
            if (normal.sqrMagnitude < .00001f)
            {
                bool side = bounds.extents.x - Mathf.Abs(offset.x) < bounds.extents.z - Mathf.Abs(offset.z);
                normal = side ? Vector3.right * Mathf.Sign(offset.x) : Vector3.forward * Mathf.Sign(offset.z);
            }
            normal = normal.normalized;
            playerVelocity.y = 0;
            Vector3 incoming = playerVelocity - velocity;
            Vector3 outgoing = Vector3.Reflect(incoming, normal) + velocity;
            if (Vector3.Dot(incoming, normal) >= 0 || Vector3.Dot(outgoing, normal) <= .01f)
                outgoing = normal;
            return outgoing.normalized * (bounceDistance / BounceDuration);
        }
    }
}
