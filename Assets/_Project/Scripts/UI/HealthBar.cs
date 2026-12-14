using Nexus.Combat;
using TMPro;
using UnityEngine;

namespace Nexus.UI {
    public sealed class HealthBar : MonoBehaviour {
        [SerializeField]
        private Health health;

        [SerializeField]
        private RectTransform fill;

        [SerializeField]
        private TMP_Text label;

        [SerializeField]
        private bool faceCamera;

        private Transform cameraTransform;

        private void Awake() {
            if (health == null)
                health = GetComponentInParent<Health>();

            if (health == null || fill == null) {
                Debug.LogError(
                    "Health bar references are missing.",
                    this);

                enabled = false;
                return;
            }

            if (faceCamera) {
                Camera mainCamera = Camera.main;

                if (mainCamera != null)
                    cameraTransform = mainCamera.transform;
            }
        }

        private void OnEnable() {
            if (health == null || fill == null)
                return;

            health.Changed += Refresh;

            Refresh(
                health.CurrentHealth,
                health.MaxHealth);
        }

        private void Start() {
            Refresh(
                health.CurrentHealth,
                health.MaxHealth);
        }

        private void OnDisable() {
            if (health != null)
                health.Changed -= Refresh;
        }

        private void Refresh(int current, int maximum) {
            float ratio = maximum > 0
                ? Mathf.Clamp01((float)current / maximum)
                : 0f;

            fill.anchorMax = new Vector2(ratio, 1f);

            if (label != null)
                label.SetText("{0} / {1}", current, maximum);
        }

        private void LateUpdate() {
            if (faceCamera && cameraTransform != null)
                transform.rotation = cameraTransform.rotation;
        }
    }
}