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

        [Header("Knockback")]
        [SerializeField, Min(0.1f)]
        private float knockbackDeceleration = 24f;

        [SerializeField, Min(0.1f)]
        private float maxKnockbackSpeed = 12f;

        private CharacterController characterController;
        private CharacterModifiers modifiers;

        private Vector3 planarVelocity;
        private float verticalVelocity;
        private Vector3 knockbackVelocity;

        private float coyoteTimeRemaining;
        private float jumpBufferRemaining;
        private float dodgeTimeRemaining;

        public bool IsGrounded =>
            characterController != null &&
            characterController.isGrounded &&
            verticalVelocity <= 0f;

        public bool IsDodging => dodgeTimeRemaining > 0f;
        public Vector3 DodgeDirection =>
            IsDodging ? planarVelocity.normalized : Vector3.zero;

        public float MovementSpeedMultiplier =>
            modifiers != null && modifiers.isActiveAndEnabled
                ? modifiers.MovementSpeedMultiplier
                : 1f;

        public float KnockbackReceivedMultiplier =>
            modifiers != null && modifiers.isActiveAndEnabled
                ? modifiers.KnockbackReceivedMultiplier
                : 1f;

        public float VerticalVelocity => verticalVelocity;

        public float PlanarSpeed => planarVelocity.magnitude;

        private void Awake() {
            characterController =
                GetComponent<CharacterController>();
            modifiers = GetComponent<CharacterModifiers>();
        }

        public void Teleport(Vector3 position, Quaternion rotation) {
            characterController.enabled = false;

            transform.SetPositionAndRotation(position, rotation);

            planarVelocity = Vector3.zero;
            verticalVelocity = 0f;

            coyoteTimeRemaining = 0f;
            jumpBufferRemaining = 0f;
            dodgeTimeRemaining = 0f;
            knockbackVelocity = Vector3.zero;

            characterController.enabled = true;
        }

        public void Move(
            Vector3 desiredDirection,
            bool jumpPressed,
            bool sprintHeld,
            float deltaTime,
            bool rotateToMovement = true) 
        {
            if (deltaTime <= 0f)
                return;

            if (IsDodging) {
                MoveDodge(deltaTime);
                return;
            }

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

            if (rotateToMovement)
                RotateTowards(desiredDirection, deltaTime);

            bool jumped = TryJump(grounded, jumpPressed);

            float verticalDisplacement =
                CalculateVerticalDisplacement(
                    grounded && !jumped,
                    deltaTime);

            Vector3 displacement = 
                planarVelocity * deltaTime + CalculateKnockbackDisplacement(deltaTime);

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
                 (sprintHeld ? sprintSpeed : moveSpeed)
                 * MovementSpeedMultiplier;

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

        public bool TryStartDodge(
            Vector3 direction,
            float speed,
            float duration) {
            if (IsDodging || !IsGrounded ||
                speed <= 0f || duration <= 0f) {
                return false;
            }

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                return false;

            planarVelocity = direction.normalized * speed;

            dodgeTimeRemaining = duration;

            coyoteTimeRemaining = 0f;
            jumpBufferRemaining = 0f;

            return true;
        }

        private void MoveDodge(float deltaTime) {
            float dodgeStep = Mathf.Min(
                deltaTime,
                dodgeTimeRemaining);

            Vector3 displacement =
                    planarVelocity * dodgeStep +
                    CalculateKnockbackDisplacement(deltaTime);

            displacement.y = CalculateVerticalDisplacement(
                IsGrounded,
                deltaTime);

            CollisionFlags collisions =
                characterController.Move(displacement);

            ResolveVerticalCollisions(collisions);

            dodgeTimeRemaining = Mathf.Max(
                0f,
                dodgeTimeRemaining - deltaTime);

            if (!IsDodging)
                planarVelocity = Vector3.zero;
        }

        public void CancelDodge() {
            if (!IsDodging)
                return;

            dodgeTimeRemaining = 0f;
            planarVelocity = Vector3.zero;
        }

        public void FaceDirection(
            Vector3 direction,
            float deltaTime)
        {
            if (IsDodging || deltaTime <= 0f)
                return;

            direction.y = 0f;

            RotateTowards(direction, deltaTime);
        }

        public void SnapFacing(Vector3 direction) {
            if (IsDodging)
                return;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                return;

            transform.rotation =
                Quaternion.LookRotation(direction);
        }

        public void AddKnockback(
        Vector3 direction,
        float speed) {
            direction.y = 0f;

            if (speed <= 0f ||
                direction.sqrMagnitude < 0.0001f) {
                return;
            }

            speed *= KnockbackReceivedMultiplier;

            knockbackVelocity +=
                direction.normalized * speed;

            knockbackVelocity = Vector3.ClampMagnitude(
                knockbackVelocity,
                maxKnockbackSpeed);
        }

        private Vector3 CalculateKnockbackDisplacement(
            float deltaTime) {
            float speed = knockbackVelocity.magnitude;

            if (speed <= 0.0001f) {
                knockbackVelocity = Vector3.zero;
                return Vector3.zero;
            }

            float deceleration = Mathf.Max(
                0.1f,
                knockbackDeceleration);

            float movementTime = Mathf.Min(
                deltaTime,
                speed / deceleration);

            Vector3 direction = knockbackVelocity / speed;

            float distance =
                speed * movementTime -
                0.5f * deceleration *
                movementTime * movementTime;

            float remainingSpeed = Mathf.Max(
                0f,
                speed - deceleration * movementTime);

            knockbackVelocity =
                direction * remainingSpeed;

            return direction * distance;
        }
    }
}
