using System.Collections.Generic;
using Nexus.Combat;
using UnityEngine;

namespace Nexus.Characters {
    [DefaultExecutionOrder(-30)]
    [DisallowMultipleComponent]
    public sealed class CharacterModifiers : MonoBehaviour {
        private readonly struct ActiveModifier {
            public readonly CharacterModifier Definition;
            public readonly float ExpiresAt;

            public ActiveModifier(
                CharacterModifier definition,
                float expiresAt) {
                Definition = definition;
                ExpiresAt = expiresAt;
            }
        }

        private readonly List<ActiveModifier> activeModifiers = new();

        private Health health;

        public int ActiveCount => activeModifiers.Count;

        public float MovementSpeedMultiplier { get; private set; } = 1f;

        public float KnockbackReceivedMultiplier { get; private set; } = 1f;

        private void Awake() {
            health = GetComponent<Health>();
        }

        private void Update() {
            if (health != null && !health.IsAlive) {
                Clear();
                return;
            }

            RemoveExpiredModifiers();
        }

        private void OnDisable() {
            Clear();
        }

        public bool Apply(CharacterModifier modifier) {
            if (modifier == null ||
                !isActiveAndEnabled ||
                (health != null && !health.IsAlive)) {
                return false;
            }

            float expiresAt = Time.time + modifier.Duration;

            ActiveModifier newModifier =
                new ActiveModifier(modifier, expiresAt);

            for (int i = 0; i < activeModifiers.Count; i++) {
                if (activeModifiers[i].Definition != modifier)
                    continue;

                // Refresh an existing effect instead of duplicating it.
                activeModifiers[i] = newModifier;

                RecalculateMultipliers();
                return true;
            }

            activeModifiers.Add(newModifier);

            RecalculateMultipliers();
            return true;
        }

        private void RemoveExpiredModifiers() {
            bool changed = false;

            for (int i = activeModifiers.Count - 1; i >= 0; i--) {
                if (Time.time < activeModifiers[i].ExpiresAt)
                    continue;

                activeModifiers.RemoveAt(i);
                changed = true;
            }

            if (changed)
                RecalculateMultipliers();
        }

        private void RecalculateMultipliers() {
            float movement = 1f;
            float knockback = 1f;

            foreach (ActiveModifier modifier in activeModifiers) {
                movement *= modifier.Definition.MovementSpeed;
                knockback *= modifier.Definition.KnockbackReceived;
            }

            MovementSpeedMultiplier =
                Mathf.Clamp(movement, 0.1f, 3f);

            KnockbackReceivedMultiplier =
                Mathf.Clamp(knockback, 0f, 3f);
        }

        [ContextMenu("Clear Active Modifiers")]
        public void Clear() {
            activeModifiers.Clear();

            MovementSpeedMultiplier = 1f;
            KnockbackReceivedMultiplier = 1f;
        }
    }
}