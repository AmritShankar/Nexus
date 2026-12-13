
using Nexus.Combat;
using UnityEngine;

namespace Nexus.Diagnostics {
    [RequireComponent(typeof(MeleeAttack))]
    public sealed class CombatCue : MonoBehaviour {
        [SerializeField]
        private Renderer visual;

        [SerializeField]
        private Material windUpMaterial;

        [SerializeField]
        private Material guardMaterial;

        private MeleeAttack melee;
        private CombatDefense defense;

        private Material normalMaterial;
        private Material currentMaterial;

        private void Awake() {
            melee = GetComponent<MeleeAttack>();
            defense = GetComponent<CombatDefense>();

            if (visual == null) {
                Debug.LogError(
                    "Combat cue visual is missing.",
                    this);

                enabled = false;
                return;
            }

            normalMaterial = visual.sharedMaterial;
            currentMaterial = normalMaterial;
        }

        private void LateUpdate() {
            Material desiredMaterial = normalMaterial;

            if (melee.IsWindingUp &&
                windUpMaterial != null) {
                desiredMaterial = windUpMaterial;
            } else if (defense != null &&
                       defense.IsBlocking &&
                       guardMaterial != null) {
                desiredMaterial = guardMaterial;
            }

            if (desiredMaterial == currentMaterial)
                return;

            visual.sharedMaterial = desiredMaterial;
            currentMaterial = desiredMaterial;
        }

        private void OnDisable() {
            if (visual != null &&
                normalMaterial != null) {
                visual.sharedMaterial = normalMaterial;
                currentMaterial = normalMaterial;
            }
        }
    }
}
