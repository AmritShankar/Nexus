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

        [SerializeField]
        private Material hitMaterial;

        [SerializeField, Min(0f)]
        private float hitFlashDuration = 0.12f;

        private MeleeAttack melee;
        private CombatDefense defense;
        private Health health;

        private Material normalMaterial;
        private Material currentMaterial;

        private float flashUntil;

        private void Awake() {
            melee = GetComponent<MeleeAttack>();
            defense = GetComponent<CombatDefense>();
            health = GetComponent<Health>();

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

        private void OnEnable() {
            if (health != null)
                health.Damaged += OnDamaged;
        }

        private void OnDamaged(DamageResult result) {
            if (result.WasReduced &&
                guardMaterial != null) {
                SetMaterial(guardMaterial);
            } else {
                SetMaterial(hitMaterial);
            }

            flashUntil =
                Time.unscaledTime + hitFlashDuration;
        }

        private void LateUpdate() {
            if (Time.unscaledTime < flashUntil)
                return;

            Material desiredMaterial = normalMaterial;

            if (melee.IsWindingUp &&
                windUpMaterial != null) {
                desiredMaterial = windUpMaterial;
            } else if (defense != null &&
                       defense.IsBlocking &&
                       guardMaterial != null) {
                desiredMaterial = guardMaterial;
            }

            SetMaterial(desiredMaterial);
        }

        private void SetMaterial(Material material) {
            if (visual == null ||
                material == null ||
                material == currentMaterial) {
                return;
            }

            visual.sharedMaterial = material;
            currentMaterial = material;
        }

        private void OnDisable() {
            if (health != null)
                health.Damaged -= OnDamaged;

            flashUntil = 0f;

            SetMaterial(normalMaterial);
        }
    }
}