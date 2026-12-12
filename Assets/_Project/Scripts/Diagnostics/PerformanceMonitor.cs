
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Nexus.Diagnostics {
    public sealed class PerformanceMonitor : MonoBehaviour {
        [Header("References")]
        [SerializeField]
        private TMP_Text performanceText;

        [SerializeField]
        private GameObject frameRateButton;

        [Header("Sampling")]
        [SerializeField, Min(0.5f)]
        private float sampleInterval = 2f;

        private int frameCount;
        private int slowFrameCount;

        private float elapsedTime;
        private float worstFrameTime;

        private int originalTargetFrameRate;
        private bool targetChanged;
        private bool skipNextFrame;

        private string graphicsApi;

        private void Awake() {
            if (!Debug.isDebugBuild) {
                gameObject.SetActive(false);
                return;
            }

            if (performanceText == null) {
                Debug.LogError(
                    "Performance text is not assigned.",
                    this);

                enabled = false;
                return;
            }

            originalTargetFrameRate =
                Application.targetFrameRate;

            graphicsApi =
                SystemInfo.graphicsDeviceType.ToString();

            if (frameRateButton != null) {
                frameRateButton.SetActive(
                    Application.isMobilePlatform);
            }
        }

        private void OnEnable() {
            ResetMeasurements();
        }

        private void Update() {
            if (skipNextFrame) {
                skipNextFrame = false;
                return;
            }

            float frameTime = Time.unscaledDeltaTime;

            if (frameTime <= 0f)
                return;

            frameCount++;
            elapsedTime += frameTime;

            worstFrameTime = Mathf.Max(
                worstFrameTime,
                frameTime);

            if (frameTime > 0.05f)
                slowFrameCount++;

            if (elapsedTime >= sampleInterval) {
                UpdateDisplay();
                ClearMeasurements();
            }
        }

        private void UpdateDisplay() {
            float averageFps =
                frameCount / elapsedTime;

            float averageFrameTime =
                elapsedTime / frameCount * 1000f;

            float worstFrameMilliseconds =
                worstFrameTime * 1000f;

            string qualityName =
                QualitySettings.names[
                    QualitySettings.GetQualityLevel()];

            double refreshRate =
                Screen.currentResolution
                    .refreshRateRatio.value;

            float renderScale = 1f;

            if (GraphicsSettings.currentRenderPipeline
                is UniversalRenderPipelineAsset urpAsset) {
                renderScale = urpAsset.renderScale;
            }

            performanceText.text =
                $"FPS: {averageFps:F1}\n" +
                $"Average frame: {averageFrameTime:F1} ms\n" +
                $"Worst frame: {worstFrameMilliseconds:F1} ms\n" +
                $"Frames over 50 ms: {slowFrameCount}\n" +
                $"Target: {Application.targetFrameRate} | " +
                $"Display: {refreshRate:F0} Hz\n" +
                $"Resolution: {Screen.width} x {Screen.height}\n" +
                $"Quality: {qualityName} | Scale: {renderScale:F2}\n" +
                $"API: {graphicsApi}";
        }

        public void ToggleTargetFrameRate() {
            if (!Application.isMobilePlatform)
                return;

            Application.targetFrameRate =
                Application.targetFrameRate == 60
                    ? 30
                    : 60;

            targetChanged = true;

            ResetMeasurements();
        }

        private void ClearMeasurements() {
            frameCount = 0;
            slowFrameCount = 0;
            elapsedTime = 0f;
            worstFrameTime = 0f;
        }

        private void ResetMeasurements() {
            ClearMeasurements();
            skipNextFrame = true;
        }

        private void OnApplicationFocus(bool hasFocus) {
            if (hasFocus)
                ResetMeasurements();
        }

        private void OnApplicationPause(bool paused) {
            if (!paused)
                ResetMeasurements();
        }

        private void OnDisable() {
            if (targetChanged) {
                Application.targetFrameRate =
                    originalTargetFrameRate;

                targetChanged = false;
            }
        }
    }
}
