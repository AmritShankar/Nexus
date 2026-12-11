
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Nexus.Input {
    [RequireComponent(typeof(CinemachineInputAxisController))]
    public sealed class DesktopCameraCursor : MonoBehaviour {
        private CinemachineInputAxisController cameraInput;
        private bool isCursorLocked;

        private void Awake() {
            cameraInput =
                GetComponent<CinemachineInputAxisController>();
        }

        private void OnEnable() {
            if (!Application.isMobilePlatform)
                SetCursorLocked(false);
        }

        private void Update() {
            if (Application.isMobilePlatform)
                return;

            if (isCursorLocked) {
                bool escapePressed =
                    Keyboard.current != null &&
                    Keyboard.current.escapeKey.wasPressedThisFrame;

                if (escapePressed ||
                    Cursor.lockState != CursorLockMode.Locked) {
                    SetCursorLocked(false);
                }

                return;
            }

            if (Application.isFocused &&
                Mouse.current != null &&
                Mouse.current.leftButton.wasPressedThisFrame) {
                SetCursorLocked(true);
            }
        }

        private void OnApplicationFocus(bool hasFocus) {
            if (!hasFocus && !Application.isMobilePlatform)
                SetCursorLocked(false);
        }

        private void OnDisable() {
            if (!Application.isMobilePlatform)
                SetCursorLocked(false);
        }

        private void SetCursorLocked(bool shouldLock) {
            isCursorLocked = shouldLock;

            Cursor.lockState = shouldLock
                ? CursorLockMode.Locked
                : CursorLockMode.None;

            Cursor.visible = !shouldLock;
            cameraInput.enabled = shouldLock;
        }
    }
}
