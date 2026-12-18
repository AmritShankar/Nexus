using UnityEngine;
using UnityEngine.InputSystem;

namespace Nexus.Powers {
    [DefaultExecutionOrder(10)]
    [RequireComponent(typeof(PowerCaster))]
    public sealed class PlayerPowerInput : MonoBehaviour {
        [Header("Input Actions")]
        [SerializeField]
        private InputActionReference primaryAction;

        [SerializeField]
        private InputActionReference secondaryAction;

        private PowerCaster caster;

        private void Awake() {
            caster = GetComponent<PowerCaster>();
        }

        private void OnEnable() {
            primaryAction?.action?.Enable();
            secondaryAction?.action?.Enable();
        }

        private void OnDisable() {
            primaryAction?.action?.Disable();
            secondaryAction?.action?.Disable();
        }

        private void Update() {
            if (primaryAction?.action?.WasPressedThisFrame() == true) {
                if (caster.TryCastPrimary())
                    return;
            }

            if (secondaryAction?.action?.WasPressedThisFrame() == true) {
                caster.TryCastSecondary();
            }
        }
    }
}