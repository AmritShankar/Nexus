using UnityEngine;

namespace Nexus.Powers {
    [CreateAssetMenu(
        fileName = "ForcePull",
        menuName = "NEXUS/Powers/Force Pull")]
    public sealed class ForcePull : PowerAbility {
        [Header("Pull")]
        [SerializeField, Min(0.1f)]
        private float range = 8f;

        [SerializeField, Range(1f, 180f)]
        private float targetingAngle = 90f;

        [SerializeField, Min(0f)]
        private float pullSpeed = 12f;

        [SerializeField, Min(0f)]
        private float originHeight = 0.9f;

        [Header("Physics Objects")]
        [SerializeField, Min(0f)]
        private float physicsImpulse = 3f;

        [SerializeField]
        private LayerMask physicsLayers;

        [Header("Filtering")]
        [SerializeField]
        private LayerMask targetLayers;

        [SerializeField]
        private LayerMask obstacleLayers;

        public override bool TryExecute(GameObject caster) {
            PowerTargeting.ForceTarget target =
                PowerTargeting.FindClosestForceTarget(
                    caster,
                    range,
                    targetingAngle,
                    originHeight,
                    targetLayers,
                    physicsLayers,
                    obstacleLayers);

            if (!target.IsValid)
                return false;

            Vector3 direction =
                caster.transform.position - target.Position;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                return false;

            direction.Normalize();

            if (target.Character != null) {
                target.Character.AddKnockback(
                    direction,
                    pullSpeed);
            } else {
                PhysicsForce.ApplyImpulse(
                    target.Body,
                    direction,
                    physicsImpulse,
                    caster);
            }

            return true;
        }
    }
}