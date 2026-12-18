using Nexus.Characters;
using Nexus.Combat;
using UnityEngine;

namespace Nexus.World {
    [RequireComponent(typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public sealed class EnvironmentalImpact : MonoBehaviour {
        [Header("Impact")]
        [SerializeField, Min(0f)]
        private float minimumImpactSpeed = 2.5f;

        [SerializeField, Min(0f)]
        private float knockbackMultiplier = 1.5f;

        [SerializeField, Min(0f)]
        private float maximumKnockback = 8f;

        [Header("Damage")]
        [SerializeField, Min(0f)]
        private float damagePerMomentum = 4f;

        [SerializeField, Min(1)]
        private int maximumDamage = 25;

        private Rigidbody body;
        private Vector3 incomingVelocity;

        private void Awake() {
            body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate() {
            incomingVelocity = body.linearVelocity;
        }

        private void OnCollisionEnter(Collision collision) {
            CharacterMotor target =
                collision.collider.GetComponentInParent<CharacterMotor>();

            if (target == null ||
                !target.isActiveAndEnabled ||
                collision.contactCount == 0) {
                return;
            }

            Health health = target.GetComponent<Health>();

            if (health != null && !health.IsAlive)
                return;

            Vector3 direction = -collision.GetContact(0).normal;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                return;

            direction.Normalize();

            float approachSpeed =
                Vector3.Dot(incomingVelocity, direction);

            float relativeSpeed = Mathf.Abs(
                Vector3.Dot(collision.relativeVelocity, direction));

            float impactSpeed =
                Mathf.Min(approachSpeed, relativeSpeed);

            if (impactSpeed < minimumImpactSpeed)
                return;

            float momentum = body.mass * impactSpeed;

            float knockback = Mathf.Min(
                momentum * knockbackMultiplier,
                maximumKnockback);

            if (health == null) {
                target.AddKnockback(direction, knockback);
                return;
            }

            int damage = Mathf.Min(
                Mathf.RoundToInt(momentum * damagePerMomentum),
                maximumDamage);

            if (damage <= 0)
                return;

            DamageInfo damageInfo = new DamageInfo(
                damage,
                gameObject,
                knockback,
                0.025f);

            health.TryTakeDamage(damageInfo);
        }
    }
}