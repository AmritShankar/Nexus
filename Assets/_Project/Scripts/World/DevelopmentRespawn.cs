
using Nexus.Characters;
using Unity.Cinemachine;
using UnityEngine;

namespace Nexus.World {
    [DefaultExecutionOrder(100)]
    public sealed class DevelopmentRespawn : MonoBehaviour {
        [Header("References")]
        [SerializeField]
        private CharacterMotor characterMotor;

        [SerializeField]
        private Transform spawnPoint;

        [SerializeField]
        private Transform cameraTarget;

        [Header("World Boundary")]
        [SerializeField]
        private float minimumWorldHeight = -8f;

        private void Awake() {
            if (characterMotor == null ||
                spawnPoint == null ||
                cameraTarget == null) {
                Debug.LogError(
                    "Development respawn references are missing.",
                    this);

                enabled = false;
            }
        }

        private void Update() {
            if (characterMotor.transform.position.y <
                minimumWorldHeight) {
                Respawn();
            }
        }

        public void Respawn() {
            Vector3 previousTargetPosition =
                cameraTarget.position;

            characterMotor.Teleport(
                spawnPoint.position,
                spawnPoint.rotation);

            Vector3 targetPositionDelta =
                cameraTarget.position -
                previousTargetPosition;

            CinemachineCore.OnTargetObjectWarped(
                cameraTarget,
                targetPositionDelta);
        }
    }
}
