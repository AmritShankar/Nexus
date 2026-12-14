
using Nexus.Characters;
using Nexus.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Nexus.Input {
    [DefaultExecutionOrder(-10)]
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class PlayerMovementController : MonoBehaviour {
        [Header("Movement Input")]
        [SerializeField]
        private InputActionReference moveAction;

        [SerializeField]
        private InputActionReference jumpAction;

        [SerializeField]
        private InputActionReference sprintAction;

        [Header("Defense Input")]
        [SerializeField]
        private InputActionReference dodgeAction;

        [SerializeField]
        private InputActionReference blockAction;

        [Header("Camera")]
        [SerializeField]
        private Transform movementCamera;

        private CharacterMotor characterMotor;
        private CombatDefense defense;
        private PlayerTargeting targeting;

        private bool inputsEnabled;

        private void Awake() {
            characterMotor =
                GetComponent<CharacterMotor>();

            defense =
                GetComponent<CombatDefense>();

            targeting = 
                GetComponent<PlayerTargeting>();

            if (movementCamera == null) {
                Camera mainCamera = Camera.main;

                if (mainCamera != null)
                    movementCamera = mainCamera.transform;
            }
        }

        private void OnEnable() {
            if (!HasValidInputActions()) {
                Debug.LogError(
                    "One or more movement or defense " +
                    "input actions are missing.",
                    this);

                enabled = false;
                return;
            }

            if (movementCamera == null) {
                Debug.LogError(
                    "Movement camera is not available.",
                    this);

                enabled = false;
                return;
            }

            moveAction.action.Enable();
            jumpAction.action.Enable();
            sprintAction.action.Enable();

            if (defense != null) {
                dodgeAction.action.Enable();
                blockAction.action.Enable();
            }

            inputsEnabled = true;
        }

        private void OnDisable() {
            if (!inputsEnabled)
                return;

            moveAction.action.Disable();
            jumpAction.action.Disable();
            sprintAction.action.Disable();

            if (defense != null) {
                dodgeAction.action.Disable();
                blockAction.action.Disable();

                defense.SetBlockRequested(false);
            }

            inputsEnabled = false;
        }

        private void Update() {
            Vector2 moveInput = moveAction.action.ReadValue<Vector2>();

            Vector3 lockDirection = Vector3.zero;

            bool hasLock =
                targeting != null &&
                targeting.isActiveAndEnabled &&
                targeting.TryGetDirection(out lockDirection);

            Vector3 moveDirection = hasLock
                ? Quaternion.LookRotation(lockDirection) *
                  new Vector3(moveInput.x, 0f, moveInput.y)
                : CalculateMoveDirection(moveInput);

            bool jumpPressed =
                jumpAction.action.WasPressedThisFrame();

            bool sprintHeld =
                sprintAction.action.IsPressed();

            if (defense != null &&
                defense.isActiveAndEnabled) {
                if (!defense.IsAlive) {
                    characterMotor.Move(
                        Vector3.zero,
                        false,
                        false,
                        Time.deltaTime);

                    return;
                }

                defense.SetBlockRequested(
                    blockAction.action.IsPressed());

                if (dodgeAction.action.WasPressedThisFrame())
                    defense.TryDodge(moveDirection);

                if (defense.IsBlocking) {
                    moveDirection *=
                        defense.BlockMoveMultiplier;

                    jumpPressed = false;
                    sprintHeld = false;
                }

                if (defense.IsDodging) {
                    jumpPressed = false;
                    sprintHeld = false;
                }
            }

            if (hasLock) {
                characterMotor.FaceDirection(
                    lockDirection,
                    Time.deltaTime);
            }

            characterMotor.Move(
                moveDirection,
                jumpPressed,
                sprintHeld,
                Time.deltaTime,
                !hasLock);
        }

        private Vector3 CalculateMoveDirection(Vector2 input) {
            Quaternion cameraYaw = Quaternion.Euler(
                0f,
                movementCamera.eulerAngles.y,
                0f);

            Vector3 localDirection =
                new Vector3(input.x, 0f, input.y);

            return cameraYaw * localDirection;
        }

        private bool HasValidInputActions() {
            bool movementValid =
                IsValidAction(moveAction) &&
                IsValidAction(jumpAction) &&
                IsValidAction(sprintAction);

            bool defenseValid =
                defense == null ||
                (IsValidAction(dodgeAction) &&
                 IsValidAction(blockAction));

            return movementValid && defenseValid;
        }

        private static bool IsValidAction(
            InputActionReference actionReference) {
            return actionReference != null &&
                   actionReference.action != null;
        }
    }
}
