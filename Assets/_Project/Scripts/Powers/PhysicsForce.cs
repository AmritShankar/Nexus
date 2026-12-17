using UnityEngine;

namespace Nexus.Powers {
    public static class PhysicsForce {
        public static void ApplyImpulse(
            Rigidbody body,
            Vector3 direction,
            float impulse,
            GameObject caster) {
            if (body == null ||
                body.isKinematic ||
                impulse <= 0f ||
                direction.sqrMagnitude < 0.0001f) {
                return;
            }

            if (body.TryGetComponent(out ForceProjectile projectile)) {
                projectile.TransferOwnership(caster);
            }

            body.AddForce(
                direction.normalized * impulse,
                ForceMode.Impulse);
        }
    }
}