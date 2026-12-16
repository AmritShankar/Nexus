using Nexus.Characters;
using Nexus.Combat;
using UnityEngine;

namespace Nexus.Powers {
    public static class PowerTargeting {
        public static CharacterMotor FindClosestInCone(
            GameObject caster,
            float range,
            float targetingAngle,
            float originHeight,
            LayerMask targetLayers,
            LayerMask obstacleLayers) {
            Vector3 casterPosition = caster.transform.position;
            Vector3 origin = casterPosition + Vector3.up * originHeight;
            Vector3 forward = caster.transform.forward;

            Collider[] colliders = Physics.OverlapSphere(
                origin,
                range,
                targetLayers,
                QueryTriggerInteraction.Ignore);

            CharacterMotor bestTarget = null;
            float bestDistanceSquared = float.PositiveInfinity;
            float rangeSquared = range * range;

            foreach (Collider hit in colliders) {
                CharacterMotor target =
                    hit.GetComponentInParent<CharacterMotor>();

                if (target == null ||
                    target.gameObject == caster ||
                    !target.isActiveAndEnabled) {
                    continue;
                }

                Health health = target.GetComponent<Health>();

                if (health != null && !health.IsAlive)
                    continue;

                Vector3 direction =
                    target.transform.position - casterPosition;

                float distanceSquared = direction.sqrMagnitude;

                if (distanceSquared > rangeSquared ||
                    distanceSquared >= bestDistanceSquared) {
                    continue;
                }

                direction.y = 0f;

                if (direction.sqrMagnitude < 0.0001f)
                    continue;

                if (Vector3.Angle(forward, direction) >
                    targetingAngle * 0.5f) {
                    continue;
                }

                if (Physics.Linecast(
                    origin,
                    hit.bounds.center,
                    obstacleLayers,
                    QueryTriggerInteraction.Ignore)) {
                    continue;
                }

                bestTarget = target;
                bestDistanceSquared = distanceSquared;
            }

            return bestTarget;
        }
    }
}