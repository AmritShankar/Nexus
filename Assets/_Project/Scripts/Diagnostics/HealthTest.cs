
using Nexus.Combat;
using UnityEngine;

namespace Nexus.Diagnostics {
    [RequireComponent(typeof(Health))]
    public sealed class HealthTest : MonoBehaviour {
        private Health health;

        private void Awake() {
            health = GetComponent<Health>();
        }

        private void OnEnable() {
            health.Damaged += OnDamaged;
            health.Defeated += OnDefeated;
        }

        private void OnDisable() {
            health.Damaged -= OnDamaged;
            health.Defeated -= OnDefeated;
        }

        [ContextMenu("Apply 25 Damage")]
        private void ApplyDamage() {
            if (!Application.isPlaying)
                return;

            bool accepted = health.TryTakeDamage(
                new DamageInfo(25));

            Debug.Log(
                $"Damage accepted: {accepted} | " +
                $"HP: {health.CurrentHealth}/{health.MaxHealth}",
                this);
        }

        private void OnDamaged(DamageResult result) {
            string hitType = result.WasReduced
                ? "Reduced"
                : "Normal";

            Debug.Log(
                $"{gameObject.name} | " +
                $"{hitType} hit | " +
                $"-{result.AppliedDamage} HP | " +
                $"{health.CurrentHealth}/{health.MaxHealth}",
                this);
        }

        [ContextMenu("Restore Health")]
        private void RestoreHealth() {
            if (!Application.isPlaying)
                return;

            health.RestoreFullHealth();

            Debug.Log(
                $"Health restored: {health.CurrentHealth}",
                this);
        }

        private void OnDefeated() {
            Debug.Log($"{gameObject.name} defeated.", this);
        }
    }
}
