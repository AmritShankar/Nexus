
using Unity.Cinemachine;
using UnityEngine;

namespace Nexus.Input {
    public sealed class MobileControlsMode : MonoBehaviour {
        [Header("Mobile Controls")]
        [SerializeField]
        private GameObject mobileControls;

        [Header("Desktop Camera")]
        [SerializeField]
        private DesktopCameraCursor desktopCameraCursor;

        [SerializeField]
        private CinemachineInputAxisController desktopCameraInput;

#if UNITY_EDITOR
        [Header("Editor Testing")]
        [SerializeField]
        private bool simulateMobileControls;
#endif

        private void Start() {
            if (mobileControls == null ||
                desktopCameraCursor == null ||
                desktopCameraInput == null) {
                Debug.LogError(
                    "Mobile control references are missing.",
                    this);

                return;
            }

            bool useMobileControls =
                Application.isMobilePlatform;

#if UNITY_EDITOR
            useMobileControls = simulateMobileControls;
#endif

            if (useMobileControls) {
                desktopCameraCursor.enabled = false;
                desktopCameraInput.enabled = false;
            }

            mobileControls.SetActive(useMobileControls);
        }
    }
}
