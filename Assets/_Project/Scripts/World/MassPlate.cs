using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Nexus.World {
    public sealed class MassPlate : MonoBehaviour {
        [Header("Detection")]
        [SerializeField] private LayerMask objectLayers;
        [SerializeField]
        private Vector3 detectionSize =
            new Vector3(4f, 1f, 4f);

        [Header("Activation")]
        [SerializeField, Min(0.01f)]
        private float requiredMass = 1f;

        [SerializeField, Min(0f)]
        private float settleDuration = 0.5f;

        [Header("Feedback")]
        [SerializeField] private Renderer indicator;
        [SerializeField] private Material solvedMaterial;

        [Header("Events")]
        [SerializeField]
        private UnityEvent onSolved =
            new UnityEvent();

        private const float SampleInterval = 0.1f;
        private const float SettledSpeed = 0.35f;

        private readonly Collider[] overlaps = new Collider[32];
        private readonly HashSet<Rigidbody> countedBodies =
            new HashSet<Rigidbody>(32);

        private float nextSampleTime;
        private float satisfiedSince = -1f;

        public bool IsSolved { get; private set; }

        private void Update() {
            if (IsSolved || Time.time < nextSampleTime)
                return;

            nextSampleTime = Time.time + SampleInterval;

            if (MeasureMass() < requiredMass) {
                satisfiedSince = -1f;
                return;
            }

            if (satisfiedSince < 0f)
                satisfiedSince = Time.time;

            if (Time.time - satisfiedSince >= settleDuration)
                Solve();
        }

        private float MeasureMass() {
            Vector3 center = transform.TransformPoint(
                Vector3.up * detectionSize.y * 0.5f);

            Vector3 halfExtents = Vector3.Scale(
                detectionSize * 0.5f,
                transform.lossyScale);

            int count = Physics.OverlapBoxNonAlloc(
                center,
                halfExtents,
                overlaps,
                transform.rotation,
                objectLayers,
                QueryTriggerInteraction.Ignore);

            countedBodies.Clear();

            float totalMass = 0f;

            for (int i = 0; i < count; i++) {
                Rigidbody body = overlaps[i].attachedRigidbody;

                if (body == null || body.isKinematic)
                    continue;

                if (body.linearVelocity.sqrMagnitude >
                    SettledSpeed * SettledSpeed)
                    continue;

                Vector3 localCenter = transform.InverseTransformPoint(
                    body.worldCenterOfMass);

                if (Mathf.Abs(localCenter.x) > detectionSize.x * 0.5f ||
                    Mathf.Abs(localCenter.z) > detectionSize.z * 0.5f)
                    continue;

                if (countedBodies.Add(body))
                    totalMass += body.mass;
            }

            return totalMass;
        }

        private void Solve() {
            IsSolved = true;

            if (indicator != null && solvedMaterial != null)
                indicator.sharedMaterial = solvedMaterial;

            enabled = false;

            onSolved.Invoke();
        }

        private void OnDisable() {
            satisfiedSince = -1f;
        }

        private void OnDrawGizmosSelected() {
            Matrix4x4 previousMatrix = Gizmos.matrix;
            Color previousColor = Gizmos.color;

            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = Color.cyan;

            Gizmos.DrawWireCube(
                Vector3.up * detectionSize.y * 0.5f,
                detectionSize);

            Gizmos.matrix = previousMatrix;
            Gizmos.color = previousColor;
        }
    }
}