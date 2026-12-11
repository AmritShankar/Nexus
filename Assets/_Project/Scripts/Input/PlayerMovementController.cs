
using Nexus.Characters;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Nexus.Input {
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class PlayerMovementController : MonoBehaviour {
        [Header("Input")]
        [SerializeField]
        private InputActionReference moveAction;

        [Header("Camera")]
        [SerializeField]
        private Transform movementCamera;

        private CharacterMotor characterMotor;

        private void Awake() {
            characterMotor = GetComponent<CharacterMotor>();

            if (movementCamera == null) {
                Camera mainCamera = Camera.main;

                if (mainCamera != null)
                    movementCamera = mainCamera.transform;
            }
        }

        private void OnEnable() {
            if (moveAction == null || moveAction.action == null) {
                Debug.LogError(
                    "Move action is not assigned.",
                    this);

                enabled = false;
                return;
            }

            if (movementCamera == null) {
                Debug.LogError(
                    "Movement camera is not assigned or available.",
                    this);

                enabled = false;
                return;
            }

            moveAction.action.Enable();
        }

        private void OnDisable() {
            if (moveAction != null && moveAction.action != null)
                moveAction.action.Disable();
        }

        private void Update() {
            Vector2 moveInput =
                moveAction.action.ReadValue<Vector2>();

            Vector3 moveDirection =
                CalculateMoveDirection(moveInput);

            characterMotor.Move(
                moveDirection,
                Time.deltaTime);
        }

        private Vector3 CalculateMoveDirection(Vector2 input) {
            Quaternion cameraYaw = Quaternion.Euler(
                0f,
                movementCamera.eulerAngles.y,
                0f);

            Vector3 localDirection = new Vector3(
                input.x,
                0f,
                input.y);

            return cameraYaw * localDirection;
        }
    }
}
