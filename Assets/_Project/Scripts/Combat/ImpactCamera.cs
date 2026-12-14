using Unity.Cinemachine;
using UnityEngine;

namespace Nexus.Combat {
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(MeleeAttack))]
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public sealed class ImpactCamera : MonoBehaviour {
        [SerializeField, Range(0f, 1f)]
        private float shakeIntensity = 0.5f;

        private Health health;
        private MeleeAttack melee;
        private CinemachineImpulseSource impulse;

        private void Awake() {
            health = GetComponent<Health>();
            melee = GetComponent<MeleeAttack>();

            impulse =
                GetComponent<CinemachineImpulseSource>();
        }

        private void OnEnable() {
            health.Damaged += OnDamaged;
            melee.HitConfirmed += OnHitConfirmed;
        }

        private void OnDisable() {
            health.Damaged -= OnDamaged;
            melee.HitConfirmed -= OnHitConfirmed;
        }

        private void OnDamaged(DamageResult result) {
            float strength =
                result.Damage.KnockbackSpeed;

            if (result.WasReduced)
                strength *= 0.4f;

            Shake(strength);
        }

        private void OnHitConfirmed(AttackData attack) {
            Shake(attack.KnockbackSpeed);
        }

        private void Shake(float strength) {
            if (strength <= 0f || shakeIntensity <= 0f)
                return;

            float force =
                Mathf.Clamp(strength * 0.025f, 0f, 0.2f);

            impulse.GenerateImpulseWithForce(
                force * shakeIntensity);
        }
    }
}