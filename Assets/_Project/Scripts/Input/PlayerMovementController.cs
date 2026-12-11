
using Nexus.Characters;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Nexus.Input {
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class PlayerMovementController : MonoBehaviour {
        [Header("Input")]
        [SerializeField]
        private InputActionReference moveAction;

        [SerializeField]
        private InputActionReference jumpAction;

        [SerializeField]
        private InputActionReference sprintAction;

        [Header("Camera")]
        [SerializeField]
        private Transform movementCamera;

        private CharacterMotor characterMotor;
        private bool inputsEnabled;

        private void Awake() {
            characterMotor = GetComponent<CharacterMotor>();

            if (movementCamera == null) {
                Camera mainCamera = Camera.main;

                if (mainCamera != null)
                    movementCamera = mainCamera.transform;
            }
        }

        private void OnEnable() {
            if (!HasValidInputActions()) {
                Debug.LogError(
                    "One or more movement input actions are missing.",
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
            jumpAction.action.Enable();
            sprintAction.action.Enable();

            inputsEnabled = true;
        }

        private void OnDisable() {
            if (!inputsEnabled)
                return;

            moveAction.action.Disable();
            jumpAction.action.Disable();
            sprintAction.action.Disable();

            inputsEnabled = false;
        }

        private void Update() {
            Vector2 moveInput =
                moveAction.action.ReadValue<Vector2>();

            Vector3 moveDirection =
                CalculateMoveDirection(moveInput);

            bool jumpPressed =
                jumpAction.action.WasPressedThisFrame();

            bool sprintHeld =
                sprintAction.action.IsPressed();

            characterMotor.Move(
                moveDirection,
                jumpPressed,
                sprintHeld,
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

        private bool HasValidInputActions() {
            return IsValidAction(moveAction) &&
                   IsValidAction(jumpAction) &&
                   IsValidAction(sprintAction);
        }

        private static bool IsValidAction(
            InputActionReference actionReference) {
            return actionReference != null &&
                   actionReference.action != null;
        }
    }
}
