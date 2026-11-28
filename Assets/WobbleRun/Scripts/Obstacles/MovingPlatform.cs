using UnityEngine;

namespace WobbleRun
{
    public class MovingPlatform : TrackMotion
    {
        [SerializeField] float travel = 2.3f;
        [SerializeField] float cycleSeconds = 5f;
        Vector3 centre;
        public Vector3 Delta { get; private set; }
        void Awake() => centre = transform.localPosition;

        public override void Sample(float elapsed)
        {
            Vector3 before = transform.position;
            float phase = 2f * Mathf.PI * elapsed * Difficulty / Mathf.Max(.1f, cycleSeconds);
            transform.localPosition = centre - Vector3.forward * (travel * Mathf.Cos(phase));
            Delta = transform.position - before;
        }
    }
}
