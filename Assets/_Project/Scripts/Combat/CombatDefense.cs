
using Nexus.Characters;
using UnityEngine;

namespace Nexus.Combat {
    [RequireComponent(typeof(CharacterMotor))]
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(MeleeAttack))]
    public sealed class CombatDefense : MonoBehaviour {
        [Header("Dodge")]
        [SerializeField, Min(0.1f)]
        private float dodgeSpeed = 10f;

        [SerializeField, Min(0.01f)]
        private float dodgeDuration = 0.24f;

        [SerializeField, Min(0f)]
        private float dodgeCooldown = 0.75f;

        [SerializeField, Min(0f)]
        private float invulnerabilityDuration = 0.16f;

        [Header("Block")]
        [SerializeField, Range(0f, 1f)]
        private float blockDamageMultiplier = 0.25f;

        [SerializeField, Range(0f, 1f)]
        private float blockMoveMultiplier = 0.45f;

        [SerializeField, Range(1f, 360f)]
        private float blockAngle = 120f;

        private CharacterMotor motor;
        private Health health;
        private MeleeAttack meleeAttack;

        private bool blockRequested;

        private float nextDodgeTime;
        private float invulnerableUntil;

        public bool IsAlive => health.IsAlive;

        public bool IsDodging => motor.IsDodging;

        public bool IsInvulnerable =>
            IsDodging &&
            Time.time < invulnerableUntil;

        public bool IsBlocking =>
            isActiveAndEnabled &&
            IsAlive &&
            blockRequested &&
            motor.IsGrounded &&
            !IsDodging &&
            !meleeAttack.IsAttacking;

        public bool CanAttack =>
            IsAlive &&
            !IsDodging &&
            !blockRequested;

        public float BlockMoveMultiplier =>
            blockMoveMultiplier;

        private void Awake() {
            motor = GetComponent<CharacterMotor>();
            health = GetComponent<Health>();
            meleeAttack = GetComponent<MeleeAttack>();
        }

        private void OnEnable() {
            health.Defeated += OnDefeated;
        }

        private void OnDisable() {
            health.Defeated -= OnDefeated;

            blockRequested = false;
            invulnerableUntil = 0f;

            motor.CancelDodge();
        }

        public void SetBlockRequested(bool requested) {
            blockRequested = requested && IsAlive;
        }

        public bool TryDodge(Vector3 direction) {
            if (!isActiveAndEnabled ||
                !IsAlive ||
                meleeAttack.IsAttacking ||
                Time.time < nextDodgeTime) {
                return false;
            }

            if (direction.sqrMagnitude < 0.0001f)
                direction = -transform.forward;

            bool started = motor.TryStartDodge(
                direction,
                dodgeSpeed,
                dodgeDuration);

            if (!started)
                return false;

            nextDodgeTime =
                Time.time + dodgeCooldown;

            invulnerableUntil =
                Time.time + Mathf.Min(
                    invulnerabilityDuration,
                    dodgeDuration);

            return true;
        }

        public int ResolveDamage(DamageInfo damage) {
            if (IsInvulnerable)
                return 0;

            if (!IsBlocking ||
                !IsSourceInFront(damage.Source)) {
                return damage.Amount;
            }

            return Mathf.Clamp(
                Mathf.CeilToInt(
                    damage.Amount * blockDamageMultiplier),
                0,
                damage.Amount);
        }

        private bool IsSourceInFront(GameObject source) {
            if (source == null || source == gameObject)
                return false;

            Vector3 direction =
                source.transform.position -
                transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                return false;

            float minimumDot = Mathf.Cos(
                blockAngle * 0.5f * Mathf.Deg2Rad);

            return Vector3.Dot(
                transform.forward,
                direction.normalized) >= minimumDot;
        }

        private void OnDefeated() {
            blockRequested = false;
            invulnerableUntil = 0f;

            motor.CancelDodge();
            meleeAttack.CancelAttack();
        }
    }
}
