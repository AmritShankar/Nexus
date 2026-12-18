using UnityEngine;

namespace Nexus.World {
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SlideDoor : MonoBehaviour {
        [SerializeField, Min(0.1f)]
        private float openHeight = 3.6f;

        [SerializeField, Min(0.1f)]
        private float moveSpeed = 2.5f;

        private Rigidbody body;
        private Vector3 openPosition;
        private bool isOpening;

        public bool IsOpen { get; private set; }

        private void Awake() {
            body = GetComponent<Rigidbody>();

            openPosition =
                body.position + Vector3.up * openHeight;
        }

        public void Open() {
            if (IsOpen || isOpening)
                return;

            isOpening = true;
        }

        private void FixedUpdate() {
            if (!isOpening)
                return;

            Vector3 nextPosition = Vector3.MoveTowards(
                body.position,
                openPosition,
                moveSpeed * Time.fixedDeltaTime);

            body.MovePosition(nextPosition);

            if (nextPosition == openPosition) {
                isOpening = false;
                IsOpen = true;
            }
        }
    }
}