using UnityEngine;

namespace WobbleRun
{
    public class JumpGap : MonoBehaviour
    {
        [SerializeField, Range(1.5f, 2.8f)] float width = 2.4f;
        [SerializeField] Transform takeoff;
        [SerializeField] Transform landing;
        const float AuthoredDeckLength = 6.8f;

        void Awake()
        {
            // Stretch each deck inward from its outer edge. Neighbouring modules still meet at 0 and 16.
            float deckLength = (CourseLayout.Length - Mathf.Clamp(width, 1.5f, 2.8f)) * .5f;
            Vector3 scale = new Vector3(1, 1, deckLength / AuthoredDeckLength);
            takeoff.localScale = landing.localScale = scale;
        }
    }
}
