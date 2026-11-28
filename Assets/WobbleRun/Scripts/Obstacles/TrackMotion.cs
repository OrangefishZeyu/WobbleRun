using UnityEngine;

namespace WobbleRun
{
    // The course supplies one clock so pausing and replaying a seed reset every obstacle together.
    public abstract class TrackMotion : MonoBehaviour
    {
        public float Difficulty { get; set; } = 1f;
        public abstract void Sample(float elapsed);
    }
}
