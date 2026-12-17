using UnityEngine;

namespace Nexus.Powers {
    [RequireComponent(typeof(PowerCaster))]
    [DisallowMultipleComponent]
    public sealed class PowerFeedback : MonoBehaviour {
        [SerializeField] private ParticleSystem castParticles;
        [SerializeField] private AudioSource audioSource;

        private const float ParticleLifetime = 0.45f;

        private PowerCaster caster;

        private void Awake() {
            caster = GetComponent<PowerCaster>();
        }

        private void OnEnable() {
            caster.CastSucceeded += PlayFeedback;
        }

        private void OnDisable() {
            caster.CastSucceeded -= PlayFeedback;
        }

        private void PlayFeedback(PowerAbility ability) {
            if (audioSource != null && ability.CastSound != null)
                audioSource.PlayOneShot(ability.CastSound);

            if (castParticles == null ||
                ability.CastPattern == PowerCastPattern.None) {
                return;
            }

            if (!castParticles.isPlaying)
                castParticles.Play();

            switch (ability.CastPattern) {
                case PowerCastPattern.Outward:
                    EmitRadial(ability, false);
                    break;

                case PowerCastPattern.Inward:
                    EmitRadial(ability, true);
                    break;

                case PowerCastPattern.Forward:
                    EmitForward(ability);
                    break;

                case PowerCastPattern.Rise:
                    EmitRise(ability);
                    break;
            }
        }

        private void EmitRadial(
            PowerAbility ability,
            bool inward) {
            const int particleCount = 32;

            Vector3 origin = castParticles.transform.position;
            float radius = ability.CastEffectSize;

            for (int i = 0; i < particleCount; i++) {
                Vector3 direction = GetRadialDirection(
                    i,
                    particleCount);

                Vector3 position = inward
                    ? origin + direction * radius
                    : origin;

                Vector3 velocity = direction
                    * (radius / ParticleLifetime);

                if (inward)
                    velocity = -velocity;

                EmitParticle(
                    position,
                    velocity,
                    ability.CastColor);
            }
        }

        private void EmitForward(PowerAbility ability) {
            const int particleCount = 12;

            Vector3 origin = castParticles.transform.position;
            Vector3 forward = transform.forward;

            for (int i = 0; i < particleCount; i++) {
                Vector3 spread = GetRadialDirection(
                    i,
                    particleCount) * 0.6f;

                Vector3 velocity =
                    forward * (ability.CastEffectSize / ParticleLifetime)
                    + spread;

                EmitParticle(
                    origin + forward * 0.3f,
                    velocity,
                    ability.CastColor);
            }
        }

        private void EmitRise(PowerAbility ability) {
            const int particleCount = 16;

            Vector3 origin = transform.position;

            for (int i = 0; i < particleCount; i++) {
                Vector3 direction = GetRadialDirection(
                    i,
                    particleCount);

                Vector3 position =
                    origin + direction * 0.55f;

                Vector3 velocity =
                    Vector3.up *
                    (ability.CastEffectSize / ParticleLifetime);

                EmitParticle(
                    position,
                    velocity,
                    ability.CastColor);
            }
        }

        private void EmitParticle(
            Vector3 position,
            Vector3 velocity,
            Color color) {
            ParticleSystem.EmitParams parameters =
                new ParticleSystem.EmitParams {
                    position = position,
                    velocity = velocity,
                    startColor = color,
                    startLifetime = ParticleLifetime
                };

            castParticles.Emit(parameters, 1);
        }

        private static Vector3 GetRadialDirection(
            int index,
            int count) {
            float angle =
                index * Mathf.PI * 2f / count;

            return new Vector3(
                Mathf.Cos(angle),
                0f,
                Mathf.Sin(angle));
        }
    }
}