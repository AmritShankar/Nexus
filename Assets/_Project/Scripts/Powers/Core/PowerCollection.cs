using System;
using System.Collections.Generic;
using Nexus.Combat;
using Nexus.Progression;
using UnityEngine;

namespace Nexus.Powers {
    [RequireComponent(typeof(PowerCaster), typeof(PlayerProgression))]
    public sealed class PowerCollection : MonoBehaviour {
        [SerializeField]
        private PowerAbility[] catalog =
            Array.Empty<PowerAbility>();

        private readonly HashSet<PowerAbility> learned =
            new HashSet<PowerAbility>();

        private Health health;

        public PowerCaster Caster { get; private set; }
        public PlayerProgression Progression { get; private set; }

        public int AbilityCount => catalog.Length;
        public bool IsAlive => health != null && health.IsAlive;

        private void Awake() {
            health = GetComponent<Health>();
            Caster = GetComponent<PowerCaster>();
            Progression = GetComponent<PlayerProgression>();

            if (Caster.PrimaryAbility != null)
                learned.Add(Caster.PrimaryAbility);

            if (Caster.SecondaryAbility != null)
                learned.Add(Caster.SecondaryAbility);
        }

        public PowerAbility GetAbility(int index) {
            if (index < 0 || index >= catalog.Length)
                return null;

            return catalog[index];
        }

        public bool Knows(PowerAbility ability) {
            return ability != null && learned.Contains(ability);
        }

        public bool CanLearn(PowerAbility ability) {
            return IsAlive &&
                   ability != null &&
                   !Knows(ability) &&
                   Array.IndexOf(catalog, ability) >= 0 &&
                   Progression.UpgradePoints > 0;
        }

        public bool TryLearn(PowerAbility ability) {
            if (!CanLearn(ability))
                return false;

            if (!Progression.TrySpendUpgradePoint())
                return false;

            learned.Add(ability);

            return true;
        }

        public bool CanEquip(PowerAbility ability) {
            return IsAlive &&
                   Knows(ability) &&
                   Caster.CanChangeLoadout;
        }

        public bool TryEquip(PowerAbility ability, bool primarySlot) {
            if (!CanEquip(ability))
                return false;

            return Caster.TryEquip(ability, primarySlot);
        }
    }
}