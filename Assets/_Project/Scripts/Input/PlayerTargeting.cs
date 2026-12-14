
using Nexus.Characters;
using Nexus.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Nexus.Input {
    [DefaultExecutionOrder(-20)]
    [RequireComponent(typeof(CharacterMotor))]
    [RequireComponent(typeof(Health))]
    public sealed class PlayerTargeting : MonoBehaviour {
        [Header("Input")]
        [SerializeField]
        private InputActionReference lockOnAction;

        [SerializeField]
        private InputActionReference switchTargetAction;

        [Header("References")]
        [SerializeField]
        private Camera viewCamera;

        [SerializeField]
        private Transform marker;

        [Header("Detection")]
        [SerializeField]
        private LayerMask targetLayers;

        [SerializeField]
        private LayerMask obstacleLayers;

        [SerializeField, Min(0.1f)]
        private float lockRange = 12f;

        [SerializeField, Min(0.1f)]
        private float loseRange = 15f;

        [SerializeField, Min(0.05f)]
        private float visibilityInterval = 0.2f;

        [SerializeField, Min(0f)]
        private float obstructionGrace = 0.75f;

        [Header("Aim Assist")]
        [SerializeField, Range(0f, 45f)]
        private float assistAngle = 25f;

        private readonly Collider[] hitBuffer =
            new Collider[32];

        private CharacterMotor motor;
        private Health health;

        private Collider targetCollider;

        private float nextVisibilityCheck;
        private float lastVisibleTime;

        private bool inputsEnabled;

        public Health CurrentTarget { get; private set; }

        public bool HasTarget =>
            IsValidTarget(CurrentTarget, targetCollider);

        private Vector3 Origin =>
            transform.position + Vector3.up * 0.9f;

        private void Awake() {
            motor = GetComponent<CharacterMotor>();
            health = GetComponent<Health>();

            if (viewCamera == null)
                viewCamera = Camera.main;

            if (marker != null)
                marker.gameObject.SetActive(false);
        }

        private void OnEnable() {
            if (viewCamera == null ||
                lockOnAction == null ||
                lockOnAction.action == null ||
                switchTargetAction == null ||
                switchTargetAction.action == null) {
                Debug.LogError(
                    "Targeting references are missing.",
                    this);

                enabled = false;
                return;
            }

            lockOnAction.action.Enable();
            switchTargetAction.action.Enable();

            inputsEnabled = true;
        }

        private void Update() {
            if (!health.IsAlive) {
                ClearTarget();
                return;
            }

            ValidateTarget();

            if (lockOnAction.action.WasPressedThisFrame()) {
                if (HasTarget)
                    ClearTarget();
                else
                    SetTarget(FindCandidate(false));
            } else if (switchTargetAction.action
                           .WasPressedThisFrame() &&
                       HasTarget) {
                Collider candidate = FindCandidate(true);

                if (candidate != null)
                    SetTarget(candidate);
            }
        }

        private Collider FindCandidate(
            bool cycle,
            AttackData assistAttack = null) {
            bool assisting = assistAttack != null;

            float searchRange = assisting
                ? assistAttack.Range
                : lockRange;

            Collider[] candidates = hitBuffer;

            int count = Physics.OverlapSphereNonAlloc(
                Origin,
                searchRange,
                candidates,
                targetLayers,
                QueryTriggerInteraction.Collide);

            if (count == candidates.Length) {
                candidates = Physics.OverlapSphere(
                    Origin,
                    searchRange,
                    targetLayers,
                    QueryTriggerInteraction.Collide);

                count = candidates.Length;
            }

            Vector3 currentViewport = cycle && HasTarget
                ? viewCamera.WorldToViewportPoint(
                    targetCollider.bounds.center)
                : Vector3.zero;

            Collider bestCandidate = null;
            float bestScore = float.PositiveInfinity;

            for (int i = 0; i < count; i++) {
                Collider candidate = candidates[i];

                if (candidate == null)
                    continue;

                Health candidateHealth =
                    candidate.GetComponentInParent<Health>();

                if (!IsValidTarget(
                    candidateHealth, candidate)) {
                    continue;
                }

                if (cycle &&
                    candidateHealth == CurrentTarget) {
                    continue;
                }

                Vector3 point = candidate.bounds.center;

                Vector3 viewport =
                    viewCamera.WorldToViewportPoint(point);

                if (!IsOnScreen(viewport))
                    continue;

                float distance =
                    Vector3.Distance(Origin, point);

                if (!assisting &&
                    distance > lockRange) {
                    continue;
                }

                float score;

                if (assisting) {
                    Vector3 direction = point - Origin;
                    direction.y = 0f;

                    if (direction.sqrMagnitude < 0.0001f)
                        continue;

                    float angle = Vector3.Angle(
                        transform.forward,
                        direction);

                    if (angle > assistAngle)
                        continue;

                    score = angle + distance * 2f;
                } else if (cycle &&
                           IsOnScreen(currentViewport)) {
                    float offset =
                        viewport.x - currentViewport.x;

                    score = offset > 0.001f
                        ? offset
                        : offset + 2f;

                    score += distance * 0.0001f;
                } else {
                    float screenDistance =
                        Vector2.Distance(
                            new Vector2(
                                viewport.x,
                                viewport.y),
                            new Vector2(0.5f, 0.5f));

                    score = screenDistance * 2f +
                            distance / lockRange;
                }

                if (score >= bestScore ||
                    !IsVisible(point)) {
                    continue;
                }

                bestCandidate = candidate;
                bestScore = score;
            }

            return bestCandidate;
        }

        private bool IsValidTarget(
            Health candidate,
            Collider candidateCollider) {
            return candidate != null &&
                   candidate != health &&
                   candidate.isActiveAndEnabled &&
                   candidate.IsAlive &&
                   candidateCollider != null &&
                   candidateCollider.enabled &&
                   candidateCollider.gameObject
                       .activeInHierarchy;
        }

        private static bool IsOnScreen(Vector3 viewport) {
            return viewport.z > 0f &&
                   viewport.x >= 0f &&
                   viewport.x <= 1f &&
                   viewport.y >= 0f &&
                   viewport.y <= 1f;
        }

        private bool IsVisible(Vector3 point) {
            return !Physics.Linecast(
                Origin,
                point,
                obstacleLayers,
                QueryTriggerInteraction.Ignore);
        }

        private void SetTarget(Collider candidate) {
            if (candidate == null)
                return;

            Health candidateHealth =
                candidate.GetComponentInParent<Health>();

            if (!IsValidTarget(candidateHealth, candidate))
                return;

            CurrentTarget = candidateHealth;
            targetCollider = candidate;

            lastVisibleTime = Time.time;
            nextVisibilityCheck =
                Time.time + visibilityInterval;
        }

        private void ValidateTarget() {
            if (!HasTarget) {
                ClearTarget();
                return;
            }

            Vector3 point = targetCollider.bounds.center;

            if (Vector3.Distance(Origin, point) > loseRange) {
                ClearTarget();
                return;
            }

            float now = Time.time;

            if (now < nextVisibilityCheck)
                return;

            nextVisibilityCheck =
                now + visibilityInterval;

            if (IsVisible(point)) {
                lastVisibleTime = now;
            } else if (now - lastVisibleTime >
                       obstructionGrace) {
                ClearTarget();
            }
        }

        public bool TryGetDirection(out Vector3 direction) {
            direction = Vector3.zero;

            if (!HasTarget)
                return false;

            direction =
                targetCollider.bounds.center -
                transform.position;

            direction.y = 0f;

            return direction.sqrMagnitude > 0.0001f;
        }

        public void AssistAttack(AttackData attack) {
            if (HasTarget ||
                attack == null ||
                motor.IsDodging ||
                assistAngle <= 0f) {
                return;
            }

            Collider candidate =
                FindCandidate(false, attack);

            if (candidate == null)
                return;

            Vector3 direction =
                candidate.bounds.center -
                transform.position;

            motor.SnapFacing(direction);
        }

        public void ClearTarget() {
            CurrentTarget = null;
            targetCollider = null;

            if (marker != null &&
                marker.gameObject.activeSelf) {
                marker.gameObject.SetActive(false);
            }
        }

        private void LateUpdate() {
            if (!HasTarget) {
                ClearTarget();
                return;
            }

            if (marker == null)
                return;

            Bounds bounds = targetCollider.bounds;

            marker.position =
                bounds.center +
                Vector3.up * (bounds.extents.y + 0.3f);

            if (!marker.gameObject.activeSelf)
                marker.gameObject.SetActive(true);
        }

        private void OnDisable() {
            if (inputsEnabled) {
                lockOnAction.action.Disable();
                switchTargetAction.action.Disable();

                inputsEnabled = false;
            }

            ClearTarget();
        }
    }
}
