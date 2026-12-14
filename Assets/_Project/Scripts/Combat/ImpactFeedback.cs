using UnityEngine;

namespace Nexus.Combat {
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(AudioSource))]
    public sealed class ImpactFeedback : MonoBehaviour {
        [Header("Particles")]
        [SerializeField]
        private ParticleSystem impactParticles;

        [SerializeField, Min(0f)]
        private float impactHeight = 0.9f;

        [SerializeField, Min(0f)]
        private float surfaceOffset = 0.42f;

        [Header("Audio")]
        [SerializeField]
        private AudioClip lightHit;

        [SerializeField]
        private AudioClip heavyHit;

        [SerializeField]
        private AudioClip blockHit;

        [Header("Impact")]
        [SerializeField, Min(0f)]
        private float heavyThreshold = 6f;

        private Health health;
        private AudioSource audioSource;

        private void Awake() {
            health = GetComponent<Health>();
            audioSource = GetComponent<AudioSource>();
        }

        private void OnEnable() {
            health.Damaged += OnDamaged;
        }

        private void OnDisable() {
            health.Damaged -= OnDamaged;
        }

        private void OnDamaged(DamageResult result) {
            bool blocked = result.WasReduced;

            bool heavy =
                result.Damage.KnockbackSpeed >=
                heavyThreshold;

            PlayParticles(result, blocked, heavy);
            PlaySound(blocked, heavy);
        }

        private void PlayParticles(
            DamageResult result,
            bool blocked,
            bool heavy) {
            if (impactParticles == null)
                return;

            Vector3 position =
                transform.position +
                Vector3.up * impactHeight;

            GameObject source = result.Damage.Source;

            if (source != null) {
                Vector3 direction =
                    source.transform.position -
                    transform.position;

                direction.y = 0f;

                if (direction.sqrMagnitude > 0.0001f) {
                    position += direction.normalized *
                                surfaceOffset;
                }
            }

            impactParticles.transform.position = position;

            ParticleSystem.EmitParams parameters =
                new ParticleSystem.EmitParams();

            int count;

            if (blocked) {
                parameters.startColor =
                    new Color32(132, 217, 255, 255);

                count = 10;
            } else if (heavy) {
                parameters.startColor =
                    new Color32(255, 170, 80, 255);

                count = 16;
            } else {
                parameters.startColor =
                    new Color32(255, 228, 162, 255);

                count = 8;
            }

            if (!impactParticles.isPlaying)
                impactParticles.Play(false);

            impactParticles.Emit(parameters, count);
        }

        private void PlaySound(bool blocked, bool heavy) {
            AudioClip clip = blocked
                ? blockHit
                : heavy
                    ? heavyHit
                    : lightHit;

            if (clip != null)
                audioSource.PlayOneShot(clip);
        }
    }
}