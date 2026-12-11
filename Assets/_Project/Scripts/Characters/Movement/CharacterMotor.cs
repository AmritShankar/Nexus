
using UnityEngine;

namespace Nexus.Characters {
    [RequireComponent(typeof(CharacterController))]
    public sealed class CharacterMotor : MonoBehaviour {
        [Header("Movement")]
        [SerializeField, Min(0f)]
        private float moveSpeed = 5f;

        [SerializeField, Min(0f)]
        private float rotationSpeed = 720f;

        [Header("Gravity")]
        [SerializeField]
        private float gravity = -20f;

        [SerializeField, Min(0f)]
        private float groundedDownwardSpeed = 2f;

        private CharacterController characterController;
        private float verticalVelocity;

        public bool IsGrounded => characterController.isGrounded;

        private void Awake() {
            characterController = GetComponent<CharacterController>();
        }

        public void Move(Vector3 desiredDirection, float deltaTime) {
            desiredDirection.y = 0f;
            desiredDirection = Vector3.ClampMagnitude(desiredDirection, 1f);

            RotateTowards(desiredDirection, deltaTime);
            ApplyGravity(deltaTime);

            Vector3 velocity = desiredDirection * moveSpeed;
            velocity.y = verticalVelocity;

            CollisionFlags collisions =
                characterController.Move(velocity * deltaTime);

            if ((collisions & CollisionFlags.Below) != 0 &&
                verticalVelocity < 0f) {
                verticalVelocity = -groundedDownwardSpeed;
            }
        }

        private void RotateTowards(
            Vector3 direction,
            float deltaTime) 
        {
            if (direction.sqrMagnitude < 0.0001f)
                return;

            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * deltaTime);
        }

        private void ApplyGravity(float deltaTime) {
            if (IsGrounded && verticalVelocity <= 0f) {
                verticalVelocity = -groundedDownwardSpeed;
                return;
            }

            verticalVelocity += gravity * deltaTime;
        }
    }
}
