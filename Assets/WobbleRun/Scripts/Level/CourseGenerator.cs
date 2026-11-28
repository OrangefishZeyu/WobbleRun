using System.Collections.Generic;
using UnityEngine;

namespace WobbleRun
{
    public class CourseGenerator : MonoBehaviour
    {
        [Tooltip("Start, Gap, Sweeper, Slider, Ferry, Finish in Section enum order.")]
        [SerializeField] GameObject[] sectionPrefabs;
        readonly List<TrackMotion> motions = new List<TrackMotion>();
        GameObject current;
        public int Count { get; private set; }

        public void Build(Section[] layout)
        {
            if (current)
            {
                // Destroy is deferred until end of frame. Remove old colliders immediately.
                current.SetActive(false);
                Destroy(current);
            }
            current = new GameObject("Course");
            current.transform.SetParent(transform, false);
            motions.Clear();
            Count = layout.Length;
            for (int i = 0; i < Count; i++)
            {
                var section = Instantiate(sectionPrefabs[(int)layout[i]], current.transform);
                section.transform.localPosition = Vector3.forward * (i * CourseLayout.Length);
                foreach (var motion in section.GetComponentsInChildren<TrackMotion>())
                {
                    motion.Difficulty = 1f + .25f * i / (Count - 1);
                    motions.Add(motion);
                }
            }
            Advance(0);
        }

        public void Advance(float time)
        {
            foreach (var motion in motions) motion.Sample(time);
            Physics.SyncTransforms();
        }
    }
}
