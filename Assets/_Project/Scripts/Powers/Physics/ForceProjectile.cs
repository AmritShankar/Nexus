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
        private Collider[] ownerColliders;

        [Header("Feedback")]
        [SerializeField]
        private ParticleSystem impactEffect;

        private float referenceSpeed;
        private float knockbackSpeed;
        private int baseDamage;

        private bool hasImpacted;
        public GameObject Owner => owner;
        public bool HasImpacted => hasImpacted;

        private void Awake() {
            body = GetComponent<Rigidbody>();
            projectileCollider = GetComponent<SphereCollider>();
        }

        public void Initialize(
            GameObject caster,
            Vector3 direction,
            float speed,
            float lifetime,
            float impactKnockback,
            int damage) {
            referenceSpeed = Mathf.Max(0.1f, speed);

            knockbackSpeed = impactKnockback;
            baseDamage = damage;

            TransferOwnership(caster);

            body.linearVelocity = direction.normalized * speed;

            Destroy(gameObject, lifetime);
        }

        public void TransferOwnership(GameObject newOwner) {
            if (newOwner == null ||
                newOwner == owner ||
                hasImpacted) {
                return;
            }

            SetOwnerCollisionIgnored(false);

            owner = newOwner;
            ownerColliders = owner.GetComponentsInChildren<Collider>();

            SetOwnerCollisionIgnored(true);
        }

        private void SetOwnerCollisionIgnored(bool ignored) {
            if (ownerColliders == null)
                return;

            foreach (Collider ownerCollider in ownerColliders) {
                if (ownerCollider == null)
                    continue;

                Physics.IgnoreCollision(
                    projectileCollider,
                    ownerCollider,
                    ignored);
            }
        }

        private void OnCollisionEnter(Collision collision) {
            if (hasImpacted)
                return;

            CharacterMotor target =
                collision.collider.GetComponentInParent<CharacterMotor>();

            if (target != null && target.isActiveAndEnabled)
                ApplyCharacterImpact(target, collision);

            if (impactEffect != null) {
                Vector3 impactPosition =
                    collision.contactCount > 0
                        ? collision.GetContact(0).point
                        : transform.position;

                Instantiate(
                    impactEffect,
                    impactPosition,
                    Quaternion.identity);
            }

            Destroy(gameObject);

            if (target != null && target.isActiveAndEnabled)
                ApplyCharacterImpact(target, collision);

            Destroy(gameObject);
        }

        private void ApplyCharacterImpact(
            CharacterMotor target,
            Collision collision) 
        {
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

            direction.Normalize();

            float impactSpeed = Mathf.Abs(
                Vector3.Dot(collision.relativeVelocity, direction));

            float impactMultiplier = Mathf.Clamp(
                impactSpeed / referenceSpeed,
                0f,
                2f);

            float knockback = knockbackSpeed * impactMultiplier;

            int damage = Mathf.RoundToInt(
                baseDamage * impactMultiplier);

            if (health == null) {
                target.AddKnockback(direction, knockback);
                return;
            }

            if (damage <= 0)
                return;

            DamageInfo damageInfo = new DamageInfo(
                damage,
                gameObject,
                knockback,
                0.035f);

            health.TryTakeDamage(damageInfo);
        }
    }
}