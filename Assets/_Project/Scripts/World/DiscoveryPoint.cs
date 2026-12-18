using UnityEngine;
using UnityEngine.Events;

namespace Nexus.World {
    [RequireComponent(typeof(SphereCollider), typeof(Rigidbody))]
    public sealed class DiscoveryPoint : MonoBehaviour {
        [SerializeField] private LayerMask visitorLayers;

        [Header("Feedback")]
        [SerializeField] private Renderer indicator;
        [SerializeField] private Material discoveredMaterial;

        [Header("Events")]
        [SerializeField]
        private UnityEvent onDiscovered =
            new UnityEvent();

        public bool IsDiscovered { get; private set; }

        private void OnTriggerEnter(Collider other) {
            if (IsDiscovered)
                return;

            if ((visitorLayers.value &
                (1 << other.gameObject.layer)) == 0)
                return;

            IsDiscovered = true;

            if (indicator != null && discoveredMaterial != null)
                indicator.sharedMaterial = discoveredMaterial;

            onDiscovered.Invoke();
        }
    }
}