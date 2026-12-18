using Nexus.Combat;
using UnityEngine;

namespace Nexus.Powers {
    [DefaultExecutionOrder(20)]
    [RequireComponent(typeof(PowerCaster))]
    [DisallowMultipleComponent]
    public sealed class EnemyPowerAI : MonoBehaviour {
        private enum CastType {
            None,
            Ranged,
            Counter
        }

        [Header("References")]
        [SerializeField] private Health target;
        [SerializeField] private GameObject powerCue;

        [Header("Ranged Power")]
        [SerializeField] private bool useRangedPower;

        [SerializeField, Min(0f)]
        private float minimumRange = 3f;

        [SerializeField, Min(0.1f)]
        private float maximumRange = 8f;

        [SerializeField, Range(1f, 90f)]
        private float aimingTolerance = 12f;

        [SerializeField, Min(0f)]
        private float rangedWindup = 0.45f;

        [Header("Projectile Counter")]
        [SerializeField] private bool counterProjectiles;

        [SerializeField, Min(0.1f)]
        private float counterRange = 3.8f;

        [SerializeField, Min(0f)]
        private float counterWindup = 0.12f;

        [SerializeField, Min(0.1f)]
        private float predictionTime = 0.45f;

        [SerializeField, Min(0.1f)]
        private float threatRadius = 0.8f;

        [Header("Detection")]
        [SerializeField, Min(0.02f)]
        private float decisionInterval = 0.15f;

        [SerializeField, Min(0f)]
        private float originHeight = 0.9f;

        [SerializeField] private LayerMask projectileLayers;
        [SerializeField] private LayerMask obstacleLayers;

        private PowerCaster caster;
        private CastType pendingCast;

        private float castTime;
        private float nextDecisionTime;

        private Vector3 Origin =>
            transform.position + Vector3.up * originHeight;

        private void Awake() {
            caster = GetComponent<PowerCaster>();
            CancelCast();
        }

        private void Update() {
            if (Time.timeScale <= 0f)
                return;

            if (target == null ||
                !target.IsAlive ||
                !caster.CanUsePowers) {
                CancelCast();
                return;
            }

            if (pendingCast != CastType.None) {
                UpdatePendingCast();
                return;
            }

            if (Time.time < nextDecisionTime)
                return;

            nextDecisionTime = Time.time + decisionInterval;

            EvaluatePowers();
        }

        private void EvaluatePowers() {
            if (counterProjectiles &&
                caster.CanCastSecondary &&
                HasIncomingProjectile()) {
                BeginCast(CastType.Counter, counterWindup);
                return;
            }

            if (useRangedPower &&
                caster.CanCastPrimary &&
                CanAimAtTarget()) {
                BeginCast(CastType.Ranged, rangedWindup);
            }
        }

        private void BeginCast(CastType type, float windup) {
            pendingCast = type;
            castTime = Time.time + windup;

            SetCueVisible(true);
        }

        private void UpdatePendingCast() {
            if (Time.time < castTime)
                return;

            CastType completedCast = pendingCast;

            CancelCast();

            switch (completedCast) {
                case CastType.Ranged:
                    if (CanAimAtTarget())
                        caster.TryCastPrimary();
                    break;

                case CastType.Counter:
                    if (HasIncomingProjectile())
                        caster.TryCastSecondary();
                    break;
            }

            nextDecisionTime = Time.time + decisionInterval;
        }

        private bool CanAimAtTarget() {
            Vector3 direction =
                target.transform.position - transform.position;

            direction.y = 0f;

            float distanceSquared = direction.sqrMagnitude;

            if (distanceSquared < minimumRange * minimumRange ||
                distanceSquared > maximumRange * maximumRange) {
                return false;
            }

            if (Vector3.Angle(transform.forward, direction) >
                aimingTolerance) {
                return false;
            }

            Vector3 targetPosition =
                target.transform.position + Vector3.up * originHeight;

            return !Physics.Linecast(
                Origin,
                targetPosition,
                obstacleLayers,
                QueryTriggerInteraction.Ignore);
        }

        private bool HasIncomingProjectile() {
            Collider[] colliders = Physics.OverlapSphere(
                Origin,
                counterRange,
                projectileLayers,
                QueryTriggerInteraction.Ignore);

            foreach (Collider hit in colliders) {
                Rigidbody body = hit.attachedRigidbody;

                if (body == null ||
                    !body.TryGetComponent(out ForceProjectile projectile) ||
                    projectile.Owner == gameObject ||
                    projectile.HasImpacted) {
                    continue;
                }

                if (!IsProjectileThreat(body))
                    continue;

                if (Physics.Linecast(
                    Origin,
                    body.worldCenterOfMass,
                    obstacleLayers,
                    QueryTriggerInteraction.Ignore)) {
                    continue;
                }

                return true;
            }

            return false;
        }

        private bool IsProjectileThreat(Rigidbody body) {
            Vector3 velocity = body.linearVelocity;

            float speedSquared = velocity.sqrMagnitude;

            if (speedSquared < 0.01f)
                return false;

            Vector3 toEnemy =
                Origin - body.worldCenterOfMass;

            float timeToClosestPoint =
                Vector3.Dot(toEnemy, velocity) / speedSquared;

            if (timeToClosestPoint <= 0f ||
                timeToClosestPoint > predictionTime) {
                return false;
            }

            Vector3 closestOffset =
                toEnemy - velocity * timeToClosestPoint;

            return closestOffset.sqrMagnitude <=
                   threatRadius * threatRadius;
        }

        private void CancelCast() {
            pendingCast = CastType.None;
            SetCueVisible(false);
        }

        private void SetCueVisible(bool visible) {
            if (powerCue != null &&
                powerCue.activeSelf != visible) {
                powerCue.SetActive(visible);
            }
        }

        private void OnDisable() {
            CancelCast();
        }
    }
}