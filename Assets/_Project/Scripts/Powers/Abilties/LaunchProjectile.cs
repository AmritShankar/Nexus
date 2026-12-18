using UnityEngine;

namespace Nexus.Powers {
    [CreateAssetMenu(
        fileName = "LaunchProjectile",
        menuName = "NEXUS/Powers/Launch Projectile")]
    public sealed class LaunchProjectile : PowerAbility {
        [Header("Projectile")]
        [SerializeField]
        private ForceProjectile projectilePrefab;

        [SerializeField, Min(0.1f)]
        private float projectileSpeed = 10f;

        [SerializeField, Min(0.1f)]
        private float lifetime = 4f;

        [SerializeField, Min(0f)]
        private float impactKnockback = 8f;

        [SerializeField, Min(1)]
        private int impactDamage = 16;

        [Header("Spawn")]
        [SerializeField, Min(0f)]
        private float originHeight = 0.9f;

        [SerializeField, Min(0f)]
        private float spawnOffset = 0.65f;

        [SerializeField, Min(0.01f)]
        private float clearanceRadius = 0.15f;

        [SerializeField]
        private LayerMask obstacleLayers;

        public override bool TryExecute(GameObject caster) {
            if (projectilePrefab == null)
                return false;

            Vector3 direction = caster.transform.forward;

            Vector3 origin = caster.transform.position
                             + Vector3.up * originHeight;

            Vector3 spawnPosition =
                origin + direction * spawnOffset;

            if (IsSpawnObstructed(origin, direction, spawnPosition))
                return false;

            ForceProjectile projectile = Instantiate(
                projectilePrefab,
                spawnPosition,
                Quaternion.LookRotation(direction));

            projectile.Initialize(
                    caster,
                    direction,
                    projectileSpeed,
                    lifetime,
                    impactKnockback,
                    impactDamage);

            return true;
        }

        private bool IsSpawnObstructed(
            Vector3 origin,
            Vector3 direction,
            Vector3 spawnPosition) {
            if (Physics.CheckSphere(
                origin,
                clearanceRadius,
                obstacleLayers,
                QueryTriggerInteraction.Ignore)) {
                return true;
            }

            if (Physics.CheckSphere(
                spawnPosition,
                clearanceRadius,
                obstacleLayers,
                QueryTriggerInteraction.Ignore)) {
                return true;
            }

            return Physics.SphereCast(
                origin,
                clearanceRadius,
                direction,
                out _,
                spawnOffset,
                obstacleLayers,
                QueryTriggerInteraction.Ignore);
        }
    }
}