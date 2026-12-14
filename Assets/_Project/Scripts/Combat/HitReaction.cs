using Nexus.Characters;
using UnityEngine;

namespace Nexus.Combat {
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class HitReaction : MonoBehaviour {
        [SerializeField, Range(0f, 1f)]
        private float reducedHitMultiplier = 0.35f;

        private Health health;
        private CharacterMotor motor;

        private void Awake() {
            health = GetComponent<Health>();
            motor = GetComponent<CharacterMotor>();
        }

        private void OnEnable() {
            health.Damaged += OnDamaged;
        }

        private void OnDisable() {
            health.Damaged -= OnDamaged;
        }

        private void OnDamaged(DamageResult result) {
            DamageInfo damage = result.Damage;

            if (damage.Source == null ||
                damage.KnockbackSpeed <= 0f) {
                return;
            }

            Vector3 direction =
                transform.position -
                damage.Source.transform.position;

            float speed = damage.KnockbackSpeed;

            if (result.WasReduced)
                speed *= reducedHitMultiplier;

            motor.AddKnockback(direction, speed);
        }
    }
}