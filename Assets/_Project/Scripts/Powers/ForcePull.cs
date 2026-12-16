using Nexus.Characters;
using Nexus.Combat;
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
            CharacterMotor target = FindTarget(caster);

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

        private CharacterMotor FindTarget(GameObject caster) {
            Vector3 origin = caster.transform.position
                             + Vector3.up * originHeight;

            Collider[] colliders = Physics.OverlapSphere(
                origin,
                range,
                targetLayers,
                QueryTriggerInteraction.Ignore);

            CharacterMotor bestTarget = null;
            float bestDistance = float.PositiveInfinity;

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
                    target.transform.position - caster.transform.position;

                float distance = direction.magnitude;

                if (distance > range || distance >= bestDistance)
                    continue;

                direction.y = 0f;

                if (direction.sqrMagnitude < 0.0001f)
                    continue;

                float angle = Vector3.Angle(
                    caster.transform.forward,
                    direction);

                if (angle > targetingAngle * 0.5f)
                    continue;

                if (Physics.Linecast(
                    origin,
                    hit.bounds.center,
                    obstacleLayers,
                    QueryTriggerInteraction.Ignore)) {
                    continue;
                }

                bestTarget = target;
                bestDistance = distance;
            }

            return bestTarget;
        }
    }
}