
using System;
using UnityEngine;

namespace Nexus.Combat {
    public sealed class Health : MonoBehaviour {
        [SerializeField, Min(1)]
        private int maxHealth = 100;
        private CombatDefense defense;

        public int MaxHealth => maxHealth;
        public int CurrentHealth { get; private set; }

        public bool IsAlive => CurrentHealth > 0;

        public float HealthRatio =>
            (float)CurrentHealth / maxHealth;

        public event Action<int, int> Changed;
        public event Action<DamageResult> Damaged;
        public event Action Defeated;

        private void Awake() {
            maxHealth = Mathf.Max(1, maxHealth);
            CurrentHealth = maxHealth;

            defense = GetComponent<CombatDefense>();
        }


        public bool TryTakeDamage(DamageInfo damage) {
            if (!IsAlive || damage.Amount <= 0)
                return false;

            int resolvedDamage = damage.Amount;

            if (defense != null &&
                defense.isActiveAndEnabled) {
                resolvedDamage = defense.ResolveDamage(damage);
            }

            if (resolvedDamage <= 0)
                return false;

            int appliedDamage =
                Mathf.Min(resolvedDamage, CurrentHealth);

            CurrentHealth -= appliedDamage;

            bool defeated = !IsAlive;

            Damaged?.Invoke(
                new DamageResult(
                    damage,
                    resolvedDamage,
                    appliedDamage));
            Changed?.Invoke(CurrentHealth, maxHealth);

            if (defeated)
                Defeated?.Invoke();

            return true;
        }

        public void RestoreFullHealth() {
            if (CurrentHealth == maxHealth)
                return;

            CurrentHealth = maxHealth;

            Changed?.Invoke(CurrentHealth, maxHealth);
        }

        public void IncreaseMaxHealth(int amount) {
            if (amount <= 0 || !IsAlive)
                return;

            maxHealth += amount;

            CurrentHealth = Mathf.Min(
                CurrentHealth + amount,
                maxHealth);

            Changed?.Invoke(CurrentHealth, maxHealth);
        }
    }
}
