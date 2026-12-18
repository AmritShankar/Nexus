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
            Vector3 origin = caster.transform.position
                             + Vector3.up * originHeight;

            PushCharacters(caster, origin);
            PushPhysicsObjects(caster, origin);

            return true;
        }

        private void PushCharacters(
            GameObject caster,
            Vector3 origin) {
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
                    !target.isActiveAndEnabled ||
                    affectedTargets.Contains(target)) {
                    continue;
                }

                Health health = target.GetComponent<Health>();

                if (health != null && !health.IsAlive)
                    continue;

                if (IsObstructed(origin, hit.bounds.center))
                    continue;

                Vector3 direction = GetOutwardDirection(
                    caster,
                    target.transform.position);

                target.AddKnockback(
                    direction,
                    knockbackSpeed);

                affectedTargets.Add(target);
            }
        }

        private void PushPhysicsObjects(
            GameObject caster,
            Vector3 origin) {
            Collider[] colliders = Physics.OverlapSphere(
                origin,
                radius,
                physicsLayers,
                QueryTriggerInteraction.Ignore);

            HashSet<Rigidbody> affectedBodies = new();

            foreach (Collider hit in colliders) {
                Rigidbody body = hit.attachedRigidbody;

                if (body == null ||
                    body.isKinematic ||
                    body.gameObject == caster ||
                    affectedBodies.Contains(body)) {
                    continue;
                }

                if (IsObstructed(origin, hit.bounds.center))
                    continue;

                Vector3 direction = GetOutwardDirection(
                    caster,
                    body.worldCenterOfMass);

                PhysicsForce.ApplyImpulse(
                    body,
                    direction,
                    physicsImpulse,
                    caster);

                affectedBodies.Add(body);
            }
        }

        private Vector3 GetOutwardDirection(
            GameObject caster,
            Vector3 targetPosition) {
            Vector3 direction =
                targetPosition - caster.transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                direction = caster.transform.forward;

            return direction.normalized;
        }

        private bool IsObstructed(
            Vector3 origin,
            Vector3 targetPosition) {
            return Physics.Linecast(
                origin,
                targetPosition,
                obstacleLayers,
                QueryTriggerInteraction.Ignore);
        }
    }
}