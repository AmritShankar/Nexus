
using Nexus.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Nexus.Input {
    [RequireComponent(typeof(MeleeAttack))]
    public sealed class PlayerAttackInput : MonoBehaviour {
        [SerializeField]
        private InputActionReference attackAction;

        private MeleeAttack meleeAttack;
        private InputAction inputAction;

        private void Awake() {
            meleeAttack = GetComponent<MeleeAttack>();
        }

        private void OnEnable() {
            inputAction = attackAction != null
                ? attackAction.action
                : null;

            if (inputAction == null) {
                Debug.LogError(
                    "Attack action is not assigned.",
                    this);

                enabled = false;
                return;
            }

            inputAction.Enable();
        }

        private void OnDisable() {
            if (inputAction != null)
                inputAction.Disable();
        }

        private void Update() {
            if (inputAction.WasPressedThisFrame())
                meleeAttack.RequestAttack();
        }
    }
}
