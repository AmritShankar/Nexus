using UnityEngine;

namespace Nexus.Progression {
    public sealed class ExperienceReward : MonoBehaviour {
        [Header("Reward")]
        [SerializeField] private PlayerProgression recipient;

        [SerializeField, Min(1)]
        private int experience = 50;

        [Header("Collection")]
        [SerializeField] private bool collectOnContact;
        [SerializeField] private bool hideAfterClaim;

        public bool IsClaimed { get; private set; }

        private void OnTriggerEnter(Collider other) {
            if (!collectOnContact || recipient == null)
                return;

            PlayerProgression visitor =
                other.GetComponentInParent<PlayerProgression>();

            if (visitor == recipient)
                Claim();
        }

        public void Claim() {
            if (IsClaimed || recipient == null)
                return;

            if (!recipient.TryAwardExperience(experience))
                return;

            IsClaimed = true;

            if (hideAfterClaim)
                gameObject.SetActive(false);
        }
    }
}