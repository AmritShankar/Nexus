using UnityEngine;

namespace Nexus.Characters {
    [RequireComponent(typeof(CharacterController))]
    public sealed class CharacterMotor : MonoBehaviour {
        [Header("Movement")]
        [SerializeField, Min(0f)]
        private float moveSpeed = 5f;

        [SerializeField, Min(0f)]
        private float sprintSpeed = 8f;

        [SerializeField, Min(0f)]
        private float acceleration = 28f;

        [SerializeField, Min(0f)]
        private float deceleration = 36f;

        [SerializeField, Min(0f)]
        private float airAcceleration = 10f;

        [SerializeField, Min(0f)]
        private float rotationSpeed = 720f;

        [Header("Jumping")]
        [SerializeField, Min(0.1f)]
        private float jumpHeight = 1.5f;

        [SerializeField, Min(0f)]
        private float coyoteTime = 0.12f;

        [SerializeField, Min(0f)]
        private float jumpBufferTime = 0.15f;

        [Header("Gravity")]
        [SerializeField, Min(0.1f)]
        private float gravityStrength = 20f;

        [SerializeField, Min(0.1f)]
        private float maximumFallSpeed = 30f;

        [SerializeField, Min(0.1f)]
        private float groundedDownwardSpeed = 2f;

        private CharacterController characterController;

        private Vector3 planarVelocity;
        private float verticalVelocity;

        private float coyoteTimeRemaining;
        private float jumpBufferRemaining;

        public bool IsGrounded =>
            characterController != null &&
            characterController.isGrounded &&
            verticalVelocity <= 0f;

        public float VerticalVelocity => verticalVelocity;

        public float PlanarSpeed => planarVelocity.magnitude;

        private void Awake() {
            characterController =
                GetComponent<CharacterController>();
        }

        public void Teleport(Vector3 position, Quaternion rotation) {
            characterController.enabled = false;

            transform.SetPositionAndRotation(position, rotation);

            planarVelocity = Vector3.zero;
            verticalVelocity = 0f;

            coyoteTimeRemaining = 0f;
            jumpBufferRemaining = 0f;

            characterController.enabled = true;
        }

        public void Move(
            Vector3 desiredDirection,
            bool jumpPressed,
            bool sprintHeld,
            float deltaTime) {
            if (deltaTime <= 0f)
                return;

            bool grounded = IsGrounded;

            desiredDirection.y = 0f;
            desiredDirection =
                Vector3.ClampMagnitude(desiredDirection, 1f);

            UpdateJumpTimers(
                grounded,
                jumpPressed,
                deltaTime);

            UpdatePlanarVelocity(
                desiredDirection,
                sprintHeld,
                grounded,
                deltaTime);

            RotateTowards(desiredDirection, deltaTime);

            bool jumped = TryJump(grounded, jumpPressed);

            float verticalDisplacement =
                CalculateVerticalDisplacement(
                    grounded && !jumped,
                    deltaTime);

            Vector3 displacement = planarVelocity * deltaTime;
            displacement.y = verticalDisplacement;

            CollisionFlags collisions =
                characterController.Move(displacement);

            ResolveVerticalCollisions(collisions);
        }

        private void UpdatePlanarVelocity(
            Vector3 direction,
            bool sprintHeld,
            bool grounded,
            float deltaTime) {
            float targetSpeed =
                sprintHeld ? sprintSpeed : moveSpeed;

            Vector3 targetVelocity = direction * targetSpeed;

            float changeRate;

            if (!grounded) {
                changeRate = airAcceleration;
            } else if (targetVelocity.sqrMagnitude <
                       planarVelocity.sqrMagnitude) {
                changeRate = deceleration;
            } else {
                changeRate = acceleration;
            }

            planarVelocity = Vector3.MoveTowards(
                planarVelocity,
                targetVelocity,
                changeRate * deltaTime);
        }

        private void RotateTowards(
            Vector3 direction,
            float deltaTime) {
            if (direction.sqrMagnitude < 0.0001f)
                return;

            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * deltaTime);
        }

        private void UpdateJumpTimers(
            bool grounded,
            bool jumpPressed,
            float deltaTime) {
            coyoteTimeRemaining = grounded
                ? coyoteTime
                : Mathf.Max(
                    0f,
                    coyoteTimeRemaining - deltaTime);

            jumpBufferRemaining = jumpPressed
                ? jumpBufferTime
                : Mathf.Max(
                    0f,
                    jumpBufferRemaining - deltaTime);
        }

        private bool TryJump(bool grounded, bool jumpPressed) {
            bool hasJumpRequest =
                jumpPressed || jumpBufferRemaining > 0f;

            bool canJump =
                grounded || coyoteTimeRemaining > 0f;

            if (!hasJumpRequest || !canJump)
                return false;

            verticalVelocity = Mathf.Sqrt(
                2f * gravityStrength * jumpHeight);

            coyoteTimeRemaining = 0f;
            jumpBufferRemaining = 0f;

            return true;
        }

        private float CalculateVerticalDisplacement(
            bool grounded,
            float deltaTime) {
            if (grounded) {
                verticalVelocity = -groundedDownwardSpeed;

                return verticalVelocity * deltaTime;
            }

            float previousVelocity = verticalVelocity;

            verticalVelocity = Mathf.Max(
                verticalVelocity - gravityStrength * deltaTime,
                -maximumFallSpeed);

            return (previousVelocity + verticalVelocity)
                * 0.5f * deltaTime;
        }

        private void ResolveVerticalCollisions(
            CollisionFlags collisions) {
            if ((collisions & CollisionFlags.Above) != 0 &&
                verticalVelocity > 0f) {
                verticalVelocity = 0f;
            }

            if ((collisions & CollisionFlags.Below) != 0 &&
                verticalVelocity <= 0f) {
                verticalVelocity = -groundedDownwardSpeed;
            }
        }
    }
}
