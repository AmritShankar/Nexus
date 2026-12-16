using Nexus.Characters;
using Nexus.Combat;
using UnityEngine;
using UnityEngine.Serialization;

namespace Nexus.Powers {
    [RequireComponent(typeof(CharacterMotor))]
    [RequireComponent(typeof(Health))]
    public sealed class PowerCaster : MonoBehaviour {
        [Header("Equipped Powers")]
        [FormerlySerializedAs("equippedAbility")]
        [SerializeField] private PowerAbility primaryAbility;

        [SerializeField] private PowerAbility secondaryAbility;

        private CharacterMotor motor;
        private Health health;
        private MeleeAttack melee;
        private CombatDefense defense;

        private float nextPrimaryCastTime;
        private float nextSecondaryCastTime;

        public float PrimaryCooldownRemaining =>
            Mathf.Max(0f, nextPrimaryCastTime - Time.time);

        public float SecondaryCooldownRemaining =>
            Mathf.Max(0f, nextSecondaryCastTime - Time.time);

        public bool CanUsePowers =>
            isActiveAndEnabled &&
            health.IsAlive &&
            !motor.IsDodging &&
            (melee == null || !melee.IsAttacking) &&
            (defense == null || !defense.IsBlocking) &&
            Time.timeScale > 0f;

        private void Awake() {
            motor = GetComponent<CharacterMotor>();
            health = GetComponent<Health>();
            melee = GetComponent<MeleeAttack>();
            defense = GetComponent<CombatDefense>();
        }

        public bool TryCastPrimary() {
            return TryCast(
                primaryAbility,
                ref nextPrimaryCastTime);
        }

        public bool TryCastSecondary() {
            return TryCast(
                secondaryAbility,
                ref nextSecondaryCastTime);
        }

        private bool TryCast(
            PowerAbility ability,
            ref float nextCastTime) {
            if (!CanUsePowers ||
                ability == null ||
                Time.time < nextCastTime) {
                return false;
            }

            if (!ability.TryExecute(gameObject))
                return false;

            nextCastTime = Time.time + ability.Cooldown;

            return true;
        }
    }
}