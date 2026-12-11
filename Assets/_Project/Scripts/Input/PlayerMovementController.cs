
using Nexus.Characters;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Nexus.Input {
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class PlayerMovementController : MonoBehaviour {
        [SerializeField]
        private InputActionReference moveAction;

        private CharacterMotor characterMotor;

        private void Awake() {
            characterMotor = GetComponent<CharacterMotor>();
        }

        private void OnEnable() {
            if (moveAction == null || moveAction.action == null) {
                Debug.LogError(
                    "Move action is not assigned.",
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
            Vector2 moveInput = moveAction.action.ReadValue<Vector2>();

            Vector3 moveDirection = new Vector3(
                moveInput.x,
                0f,
                moveInput.y);

            characterMotor.Move(moveDirection, Time.deltaTime);
        }
    }
}
