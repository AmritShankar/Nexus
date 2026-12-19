using System;
using Nexus.Combat;
using Nexus.Powers;
using UnityEngine;

namespace Nexus.Progression {
    [RequireComponent(typeof(Health), typeof(PowerEnergy))]
    public sealed class PlayerProgression : MonoBehaviour {
        [Header("Experience")]
        [SerializeField, Min(1)]
        private int firstLevelExperience = 100;

        [SerializeField, Min(0)]
        private int experienceIncrease = 50;

        [Header("Level Rewards")]
        [SerializeField, Min(0)]
        private int healthPerLevel = 10;

        [SerializeField, Min(0)]
        private int energyPerLevel = 10;

        private Health health;
        private PowerEnergy energy;

        public int Level { get; private set; } = 1;
        public int Experience { get; private set; }
        public int UpgradePoints { get; private set; }

        public int RequiredExperience =>
            firstLevelExperience + (Level - 1) * experienceIncrease;

        public float ExperienceRatio =>
            (float)Experience / RequiredExperience;

        public event Action Changed;

        private void Awake() {
            health = GetComponent<Health>();
            energy = GetComponent<PowerEnergy>();
        }

        public bool TryAwardExperience(int amount) {
            if (amount <= 0 || !health.IsAlive)
                return false;

            Experience += amount;

            int levelsGained = 0;

            while (Experience >= RequiredExperience) {
                Experience -= RequiredExperience;

                Level++;
                levelsGained++;
            }

            if (levelsGained > 0)
                ApplyLevelRewards(levelsGained);

            Changed?.Invoke();

            return true;
        }

        public bool TrySpendUpgradePoint() {
            if (UpgradePoints <= 0 || !health.IsAlive)
                return false;

            UpgradePoints--;

            Changed?.Invoke();

            return true;
        }

        private void ApplyLevelRewards(int levelsGained) {
            UpgradePoints += levelsGained;

            health.IncreaseMaxHealth(
                healthPerLevel * levelsGained);

            energy.IncreaseMaxEnergy(
                energyPerLevel * levelsGained);
        }
    }
}