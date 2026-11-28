using UnityEngine;

namespace WobbleRun
{
    public class RotatingBar : TrackMotion
    {
        [SerializeField] float degreesPerSecond = 75f;
        public override void Sample(float elapsed)
        {
            transform.localRotation = Quaternion.Euler(0, elapsed * Difficulty * degreesPerSecond, 0);
        }
    }
}
