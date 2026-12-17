using Nexus.Characters;
using Nexus.Combat;
using UnityEngine;

namespace Nexus.Powers {
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(SphereCollider))]
    public sealed class ForceProjectile : MonoBehaviour {
        private Rigidbody body;
        private SphereCollider projectileCollider;

        private GameObject owner;
        private float knockbackSpeed;
        private bool hasImpacted;

        private void Awake() {
            body = GetComponent<Rigidbody>();
            projectileCollider = GetComponent<SphereCollider>();
        }

        public void Initialize(
            GameObject caster,
            Vector3 direction,
            float speed,
            float lifetime,
            float impactKnockback) {
            owner = caster;
            knockbackSpeed = impactKnockback;

            IgnoreOwnerCollisions();

            body.linearVelocity = direction.normalized * speed;

            Destroy(gameObject, lifetime);
        }

        private void IgnoreOwnerCollisions() {
            Collider[] ownerColliders =
                owner.GetComponentsInChildren<Collider>();

            foreach (Collider ownerCollider in ownerColliders) {
                Physics.IgnoreCollision(
                    projectileCollider,
                    ownerCollider);
            }
        }

        private void OnCollisionEnter(Collision collision) {
            if (hasImpacted)
                return;

            CharacterMotor target =
                collision.collider.GetComponentInParent<CharacterMotor>();

            if (target != null && target.gameObject == owner)
                return;

            hasImpacted = true;

            if (target != null)
                ApplyCharacterImpact(target, collision);

            Destroy(gameObject);
        }

        private void ApplyCharacterImpact(
            CharacterMotor target,
            Collision collision) {
            Health health = target.GetComponent<Health>();

            if (health != null && !health.IsAlive)
                return;

            Vector3 direction =
                collision.contactCount > 0
                    ? -collision.GetContact(0).normal
                    : target.transform.position - transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                return;

            target.AddKnockback(
                direction.normalized,
                knockbackSpeed);
        }
    }
}