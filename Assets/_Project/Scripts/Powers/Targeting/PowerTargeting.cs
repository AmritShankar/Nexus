using Nexus.Characters;
using Nexus.Combat;
using UnityEngine;

namespace Nexus.Powers {
    public static class PowerTargeting {
        public readonly struct ForceTarget {
            public CharacterMotor Character { get; }

            public Rigidbody Body { get; }

            public bool IsValid =>
                Character != null || Body != null;

            public Vector3 Position =>
                Character != null
                    ? Character.transform.position
                    : Body != null
                        ? Body.worldCenterOfMass
                        : Vector3.zero;

            public ForceTarget(CharacterMotor character) {
                Character = character;
                Body = null;
            }

            public ForceTarget(Rigidbody body) {
                Character = null;
                Body = body;
            }
        }

        public static CharacterMotor FindClosestInCone(
            GameObject caster,
            float range,
            float targetingAngle,
            float originHeight,
            LayerMask targetLayers,
            LayerMask obstacleLayers) {
            return FindClosestForceTarget(
                caster,
                range,
                targetingAngle,
                originHeight,
                targetLayers,
                0,
                obstacleLayers).Character;
        }

        public static ForceTarget FindClosestForceTarget(
            GameObject caster,
            float range,
            float targetingAngle,
            float originHeight,
            LayerMask targetLayers,
            LayerMask physicsLayers,
            LayerMask obstacleLayers) {
            Vector3 casterPosition = caster.transform.position;
            Vector3 forward = caster.transform.forward;
            Vector3 origin = casterPosition + Vector3.up * originHeight;

            int combinedLayers =
                targetLayers.value | physicsLayers.value;

            Collider[] colliders = Physics.OverlapSphere(
                origin,
                range,
                combinedLayers,
                QueryTriggerInteraction.Ignore);

            ForceTarget bestTarget = default;

            float bestDistanceSquared = float.PositiveInfinity;
            float rangeSquared = range * range;
            float halfAngle = targetingAngle * 0.5f;

            foreach (Collider hit in colliders) {
                ForceTarget candidate = GetCandidate(
                    caster,
                    hit,
                    targetLayers,
                    physicsLayers);

                if (!candidate.IsValid)
                    continue;

                Vector3 direction =
                    candidate.Position - casterPosition;

                float distanceSquared = direction.sqrMagnitude;

                if (distanceSquared > rangeSquared ||
                    distanceSquared >= bestDistanceSquared) {
                    continue;
                }

                direction.y = 0f;

                if (direction.sqrMagnitude < 0.0001f)
                    continue;

                if (Vector3.Angle(forward, direction) > halfAngle)
                    continue;

                if (Physics.Linecast(
                    origin,
                    hit.bounds.center,
                    obstacleLayers,
                    QueryTriggerInteraction.Ignore)) {
                    continue;
                }

                bestTarget = candidate;
                bestDistanceSquared = distanceSquared;
            }

            return bestTarget;
        }

        private static ForceTarget GetCandidate(
            GameObject caster,
            Collider hit,
            LayerMask targetLayers,
            LayerMask physicsLayers) {
            int colliderLayer = hit.gameObject.layer;

            if (ContainsLayer(targetLayers, colliderLayer)) {
                CharacterMotor character =
                    hit.GetComponentInParent<CharacterMotor>();

                if (character != null &&
                    character.gameObject != caster &&
                    character.isActiveAndEnabled &&
                    !character.transform.IsChildOf(caster.transform)) {
                    Health health = character.GetComponent<Health>();

                    if (health == null || health.IsAlive)
                        return new ForceTarget(character);
                }
            }

            if (ContainsLayer(physicsLayers, colliderLayer)) {
                Rigidbody body = hit.attachedRigidbody;

                if (body != null &&
                    !body.isKinematic &&
                    body.gameObject != caster &&
                    !body.transform.IsChildOf(caster.transform)) {
                    return new ForceTarget(body);
                }
            }

            return default;
        }

        private static bool ContainsLayer(
            LayerMask mask,
            int layer) {
            return (mask.value & (1 << layer)) != 0;
        }
    }
}