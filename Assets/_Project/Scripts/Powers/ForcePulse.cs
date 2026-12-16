using System.Collections.Generic;
using Nexus.Characters;
using Nexus.Combat;
using UnityEngine;

namespace Nexus.Powers {
    [CreateAssetMenu(
        fileName = "ForcePulse",
        menuName = "NEXUS/Powers/Force Pulse")]
    public sealed class ForcePulse : PowerAbility {
        [Header("Pulse")]
        [SerializeField, Min(0.1f)]
        private float radius = 4f;

        [SerializeField, Min(0f)]
        private float knockbackSpeed = 12f;

        [SerializeField, Min(0f)]
        private float originHeight = 0.9f;

        [Header("Filtering")]
        [SerializeField]
        private LayerMask targetLayers;

        [SerializeField]
        private LayerMask obstacleLayers;

        public override bool TryExecute(GameObject caster) {
            Vector3 origin = caster.transform.position
                             + Vector3.up * originHeight;

            Collider[] colliders = Physics.OverlapSphere(
                origin,
                radius,
                targetLayers,
                QueryTriggerInteraction.Ignore);

            HashSet<CharacterMotor> affectedTargets = new();

            foreach (Collider hit in colliders) {
                CharacterMotor target =
                    hit.GetComponentInParent<CharacterMotor>();

                if (target == null ||
                    target.gameObject == caster ||
                    affectedTargets.Contains(target)) {
                    continue;
                }

                Health targetHealth = target.GetComponent<Health>();

                if (targetHealth != null && !targetHealth.IsAlive)
                    continue;

                if (Physics.Linecast(
                    origin,
                    hit.bounds.center,
                    obstacleLayers,
                    QueryTriggerInteraction.Ignore)) {
                    continue;
                }

                Vector3 direction = target.transform.position
                                    - caster.transform.position;

                direction.y = 0f;

                if (direction.sqrMagnitude < 0.0001f)
                    direction = caster.transform.forward;

                target.AddKnockback(
                    direction.normalized,
                    knockbackSpeed);

                affectedTargets.Add(target);
            }

            return true;
        }
    }
}