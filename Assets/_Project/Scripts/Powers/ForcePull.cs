using Nexus.Characters;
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

        [Header("Filtering")]
        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private LayerMask obstacleLayers;

        public override bool TryExecute(GameObject caster) {
            CharacterMotor target =
                PowerTargeting.FindClosestInCone(
                    caster,
                    range,
                    targetingAngle,
                    originHeight,
                    targetLayers,
                    obstacleLayers);

            if (target == null)
                return false;

            Vector3 direction =
                caster.transform.position - target.transform.position;

            direction.y = 0f;

            target.AddKnockback(
                direction.normalized,
                pullSpeed);

            return true;
        }
    }
}