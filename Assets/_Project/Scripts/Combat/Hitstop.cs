using UnityEngine;

namespace Nexus.Combat {
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(MeleeAttack))]
    public sealed class Hitstop : MonoBehaviour {
        [SerializeField]
        private bool hitstopEnabled = true;

        private Health health;
        private MeleeAttack melee;

        private bool isFrozen;

        private float previousTimeScale;
        private float resumeTime;

        private void Awake() {
            health = GetComponent<Health>();
            melee = GetComponent<MeleeAttack>();
        }

        private void OnEnable() {
            health.Damaged += OnDamaged;
            melee.HitConfirmed += OnHitConfirmed;
        }

        private void OnDisable() {
            health.Damaged -= OnDamaged;
            melee.HitConfirmed -= OnHitConfirmed;

            RestoreTime();
        }

        private void OnDamaged(DamageResult result) {
            RequestHitstop(
                result.Damage.HitstopDuration);
        }

        private void OnHitConfirmed(AttackData attack) {
            RequestHitstop(attack.HitstopDuration);
        }

        private void RequestHitstop(float duration) {
            if (!hitstopEnabled || duration <= 0f)
                return;

            if (!isFrozen) {
                if (Time.timeScale <= 0f)
                    return;

                previousTimeScale = Time.timeScale;
                isFrozen = true;

                resumeTime =
                    Time.unscaledTime + duration;

                Time.timeScale = 0f;

                return;
            }

            resumeTime = Mathf.Max(
                resumeTime,
                Time.unscaledTime + duration);
        }

        private void Update() {
            if (isFrozen &&
                (!hitstopEnabled ||
                 Time.unscaledTime >= resumeTime)) {
                RestoreTime();
            }
        }

        private void RestoreTime() {
            if (!isFrozen)
                return;

            Time.timeScale = previousTimeScale;
            isFrozen = false;
        }
    }
}