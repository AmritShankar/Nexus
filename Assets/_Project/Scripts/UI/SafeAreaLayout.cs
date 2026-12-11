
using UnityEngine;

namespace Nexus.UI {
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaLayout : MonoBehaviour {
        private RectTransform rectTransform;

        private Rect previousSafeArea;
        private Vector2Int previousScreenSize;

        private void Awake() {
            rectTransform = GetComponent<RectTransform>();
        }

        private void OnEnable() {
            ApplySafeArea();
        }

        private void Update() {
            Vector2Int screenSize = new Vector2Int(
                Screen.width,
                Screen.height);

            if (previousSafeArea != Screen.safeArea ||
                previousScreenSize != screenSize) {
                ApplySafeArea();
            }
        }

        private void ApplySafeArea() {
            if (Screen.width <= 0 || Screen.height <= 0)
                return;

            Rect safeArea = Screen.safeArea;

            Vector2 anchorMin = safeArea.min;
            Vector2 anchorMax = safeArea.max;

            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;

            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;

            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;

            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            previousSafeArea = safeArea;

            previousScreenSize = new Vector2Int(
                Screen.width,
                Screen.height);
        }
    }
}
