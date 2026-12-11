
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Nexus.Input {
    public sealed class TouchLookArea : MonoBehaviour,
        IPointerDownHandler,
        IPointerUpHandler,
        IDragHandler,
        IInitializePotentialDragHandler {
        [SerializeField]
        private CinemachineOrbitalFollow orbitalFollow;

        [Header("Sensitivity")]
        [SerializeField, Min(0f)]
        private float horizontalSensitivity = 180f;

        [SerializeField, Min(0f)]
        private float verticalSensitivity = 120f;

        [SerializeField]
        private bool invertVertical;

        private int? activePointerId;
        private Vector2 previousPointerPosition;

        public void OnPointerDown(PointerEventData eventData) {
            if (activePointerId.HasValue ||
                eventData.button != PointerEventData.InputButton.Left) {
                return;
            }

            activePointerId = eventData.pointerId;
            previousPointerPosition = eventData.position;
        }

        public void OnInitializePotentialDrag(
            PointerEventData eventData) {
            eventData.useDragThreshold = false;
        }

        public void OnDrag(PointerEventData eventData) {
            if (activePointerId != eventData.pointerId ||
                orbitalFollow == null) {
                return;
            }

            Vector2 pointerDelta =
                eventData.position - previousPointerPosition;

            previousPointerPosition = eventData.position;

            ApplyLookDelta(pointerDelta);
        }

        public void OnPointerUp(PointerEventData eventData) {
            if (activePointerId == eventData.pointerId)
                activePointerId = null;
        }

        private void ApplyLookDelta(Vector2 pointerDelta) {
            float screenHeight = Mathf.Max(1f, Screen.height);

            Vector2 normalizedDelta =
                pointerDelta / screenHeight;

            float horizontalChange =
                normalizedDelta.x * horizontalSensitivity;

            float verticalChange =
                normalizedDelta.y * verticalSensitivity;

            if (!invertVertical)
                verticalChange = -verticalChange;

            orbitalFollow.HorizontalAxis.Value =
                orbitalFollow.HorizontalAxis.ClampValue(
                    orbitalFollow.HorizontalAxis.Value +
                    horizontalChange);

            orbitalFollow.VerticalAxis.Value =
                orbitalFollow.VerticalAxis.ClampValue(
                    orbitalFollow.VerticalAxis.Value +
                    verticalChange);
        }

        private void OnDisable() {
            activePointerId = null;
        }

        private void OnApplicationFocus(bool hasFocus) {
            if (!hasFocus)
                activePointerId = null;
        }

        private void OnApplicationPause(bool paused) {
            if (paused)
                activePointerId = null;
        }
    }
}
