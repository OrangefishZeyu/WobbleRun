using UnityEngine;

namespace WobbleRun
{
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField] Vector3 offset = new Vector3(0, 6.8f, -9f);
        [SerializeField] float response = 11f;
        public Transform Target { get; set; }
        Vector3 Anchor => Target.position + new Vector3(-Target.position.x * .37f, 0, 0);

        public void Snap()
        {
            transform.position = Anchor + offset;
            transform.rotation = Quaternion.LookRotation(new Vector3(0, -5.5f, 12f));
        }

        void LateUpdate()
        {
            if (Target)
                transform.position = Vector3.Lerp(transform.position, Anchor + offset,
                    1f - Mathf.Exp(-response * Time.deltaTime));
        }
    }
}
