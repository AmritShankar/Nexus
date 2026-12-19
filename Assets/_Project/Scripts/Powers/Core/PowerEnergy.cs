using Nexus.Combat;
using UnityEngine;

namespace Nexus.Powers {
    [RequireComponent(typeof(Health))]
    public sealed class PowerEnergy : MonoBehaviour {
        [Header("Capacity")]
        [SerializeField, Min(1)]
        private int maxEnergy = 100;

        [Header("Recovery")]
        [SerializeField, Min(0f)]
        private float regenerationRate = 15f;

        [SerializeField, Min(0f)]
        private float regenerationDelay = 2.5f;

        private Health health;
        private float regenerationStartTime;

        public int MaxEnergy => maxEnergy;

        public float CurrentEnergy { get; private set; }

        public float EnergyRatio =>
            CurrentEnergy / MaxEnergy;

        private void Awake() {
            health = GetComponent<Health>();
            CurrentEnergy = MaxEnergy;
        }

        private void Update() {
            if (!health.IsAlive ||
                CurrentEnergy >= MaxEnergy ||
                Time.time < regenerationStartTime) {
                return;
            }

            Restore(regenerationRate * Time.deltaTime);
        }

        public bool CanAfford(float amount) {
            return amount >= 0f &&
                   CurrentEnergy >= amount;
        }

        internal void Spend(float amount) {
            if (amount <= 0f)
                return;

            CurrentEnergy = Mathf.Max(
                0f, CurrentEnergy - amount);

            regenerationStartTime =
                Time.time + regenerationDelay;
        }

        public void Restore(float amount) {
            if (amount <= 0f)
                return;

            CurrentEnergy = Mathf.Min(
                MaxEnergy, CurrentEnergy + amount);
        }

        public void IncreaseMaxEnergy(int amount) {
            if (amount <= 0)
                return;

            maxEnergy += amount;

            Restore(amount);
        }

        [ContextMenu("Restore Full Energy")]
        private void RestoreFullEnergy() {
            CurrentEnergy = MaxEnergy;
            regenerationStartTime = 0f;
        }
    }
}