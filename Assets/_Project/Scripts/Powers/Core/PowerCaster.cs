using System;
using Nexus.Characters;
using Nexus.Combat;
using UnityEngine;
using UnityEngine.Serialization;

namespace Nexus.Powers {
    [RequireComponent(typeof(CharacterMotor))]
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(PowerEnergy))]
    public sealed class PowerCaster : MonoBehaviour {
        [Header("Equipped Powers")]
        [FormerlySerializedAs("equippedAbility")]
        [SerializeField] private PowerAbility primaryAbility;

        [SerializeField] private PowerAbility secondaryAbility;

        private CharacterMotor motor;
        private Health health;
        private MeleeAttack melee;
        private CombatDefense defense;
        private PowerEnergy energy;

        private float nextPrimaryCastTime;
        private float nextSecondaryCastTime;
        public event Action<PowerAbility> CastSucceeded;

        public float PrimaryCooldownRemaining =>
            Mathf.Max(0f, nextPrimaryCastTime - Time.time);

        public float SecondaryCooldownRemaining =>
            Mathf.Max(0f, nextSecondaryCastTime - Time.time);

        public bool CanCastPrimary =>
            CanCast(primaryAbility, nextPrimaryCastTime);

        public bool CanCastSecondary =>
            CanCast(secondaryAbility, nextSecondaryCastTime);

        public PowerAbility PrimaryAbility => primaryAbility;

        public PowerAbility SecondaryAbility => secondaryAbility;

        public bool CanUsePowers =>
            isActiveAndEnabled &&
            health.IsAlive &&
            !motor.IsDodging &&
            (melee == null || !melee.IsAttacking) &&
            (defense == null || !defense.IsBlocking) &&
            Time.timeScale > 0f;

        public bool CanChangeLoadout =>
            PrimaryCooldownRemaining <= 0f &&
            SecondaryCooldownRemaining <= 0f;

        private void Awake() {
            motor = GetComponent<CharacterMotor>();
            health = GetComponent<Health>();
            melee = GetComponent<MeleeAttack>();
            defense = GetComponent<CombatDefense>();
            energy = GetComponent<PowerEnergy>();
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

        private bool CanCast(
            PowerAbility ability,
            float nextCastTime) {
            if (!CanUsePowers ||
                ability == null ||
                energy == null ||
                !energy.isActiveAndEnabled) {
                return false;
            }

            if (Time.time < nextCastTime)
                return false;

            if (!ability.AllowAirborne && !motor.IsGrounded)
                return false;

            return energy.CanAfford(ability.EnergyCost);
        }

        private bool TryCast(
            PowerAbility ability,
            ref float nextCastTime) {
            if (!CanCast(ability, nextCastTime))
                return false;

            if (!ability.TryExecute(gameObject))
                return false;

            // Charge only after successful execution.
            energy.Spend(ability.EnergyCost);
            nextCastTime = Time.time + ability.Cooldown;

            CastSucceeded?.Invoke(ability);

            return true; 
        }

        public bool TryEquip(
            PowerAbility ability,
            bool primarySlot) {
            if (ability == null || !CanChangeLoadout)
                return false;

            if (primarySlot) {
                if (secondaryAbility == ability)
                    secondaryAbility = primaryAbility;

                primaryAbility = ability;
            } else {
                if (primaryAbility == ability)
                    primaryAbility = secondaryAbility;

                secondaryAbility = ability;
            }

            return true;
        }
    }
}