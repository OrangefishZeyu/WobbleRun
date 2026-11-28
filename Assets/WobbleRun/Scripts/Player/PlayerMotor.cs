using UnityEngine;

namespace WobbleRun
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        [SerializeField] float speed = 6.5f;
        [SerializeField] float gravity = 23f;
        [SerializeField] float jumpHeight = 1.5f;
        [SerializeField] float airAcceleration = 15f;
        [SerializeField] Transform body;
        CharacterController controller;
        MovingPlatform support;
        Vector3 horizontal;
        Vector3 push;
        float vertical;
        float jumpBuffer;
        float groundGrace;
        float hitGrace;
        float bounceRemaining;
        Vector3 bounceVelocity;
        public bool Grounded => controller.isGrounded;

        void Awake() => controller = GetComponent<CharacterController>();

        public void Step(Vector2 input, bool jump, float dt)
        {
            // The slider owns horizontal movement briefly, while gravity and collisions stay active.
            bool bouncing = bounceRemaining > 0;
            if (bouncing) { input = Vector2.zero; jump = false; }
            float bounceStep = Mathf.Min(bounceRemaining, dt);
            bounceRemaining -= bounceStep;
            Vector3 wish = Vector3.ClampMagnitude(new Vector3(input.x, 0, input.y), 1f);
            horizontal = Vector3.MoveTowards(horizontal, wish * speed, (Grounded ? 58f : airAcceleration) * dt);
            jumpBuffer = jump ? .12f : Mathf.Max(0, jumpBuffer - dt);
            groundGrace = Grounded ? .08f : Mathf.Max(0, groundGrace - dt);
            if (Grounded && vertical <= 0) vertical = -2f;
            if (jumpBuffer > 0 && groundGrace > 0)
            {
                vertical = Mathf.Sqrt(2f * gravity * jumpHeight);
                jumpBuffer = groundGrace = 0;
            }
            // Remember the previous supporting surface until Move reports the new contact.
            Vector3 carry = support ? support.Delta : Vector3.zero;
            support = null;
            vertical -= gravity * dt;
            Vector3 beforeMove = transform.position;
            var flags = controller.Move(carry + bounceVelocity * bounceStep +
                (horizontal + push + Vector3.up * vertical) * dt);
            if ((flags & CollisionFlags.Above) != 0) vertical = Mathf.Min(0, vertical);
            push = Vector3.MoveTowards(push, Vector3.zero, 15f * dt);
            hitGrace = Mathf.Max(0, hitGrace - dt);
            if (wish.sqrMagnitude > .01f && body)
                body.rotation = Quaternion.RotateTowards(body.rotation, Quaternion.LookRotation(wish), 720f * dt);
            // A rendered frame can contain several simulation steps. Use this step's actual speed.
            ApplyObstacleContact((transform.position - beforeMove) / dt);
        }

        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.normal.y > .65f) support = hit.collider.GetComponent<MovingPlatform>();
        }

        readonly Collider[] contacts = new Collider[4];
        void ApplyObstacleContact(Vector3 stepVelocity)
        {
            if (hitGrace > 0) return;
            Vector3 feet = transform.position;
            float radius = controller.radius;
            int count = Physics.OverlapCapsuleNonAlloc(feet + Vector3.up * radius,
                feet + Vector3.up * (controller.height - radius), radius, contacts,
                1 << Hazard.Layer, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                if (contacts[i].TryGetComponent<MovingBlock>(out var slider))
                {
                    bounceVelocity = slider.BounceVelocity(feet, stepVelocity);
                    bounceRemaining = slider.BounceDuration;
                    horizontal = push = Vector3.zero;
                    jumpBuffer = groundGrace = 0;
                    hitGrace = bounceRemaining + .25f;
                    return;
                }
                if (contacts[i].TryGetComponent<Hazard>(out var hazard))
                {
                    push = hazard.PushAt(feet);
                    vertical = 3.6f;
                    hitGrace = .75f;
                    return;
                }
            }
        }

        public void Warp(Vector3 feet)
        {
            controller.enabled = false;
            transform.position = feet;
            controller.enabled = true;
            horizontal = push = bounceVelocity = Vector3.zero;
            vertical = jumpBuffer = groundGrace = hitGrace = bounceRemaining = 0;
            support = null;
            if (body) body.rotation = Quaternion.identity;
        }
    }
}
