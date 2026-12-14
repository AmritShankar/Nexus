using UnityEngine;

namespace Nexus.Combat {
    public readonly struct DamageInfo {
        public int Amount { get; }
        public GameObject Source { get; }

        public float KnockbackSpeed { get; }
        public float HitstopDuration { get; }

        public DamageInfo(
            int amount,
            GameObject source = null,
            float knockbackSpeed = 0f,
            float hitstopDuration = 0f) {
            Amount = amount;
            Source = source;
            KnockbackSpeed = knockbackSpeed;
            HitstopDuration = hitstopDuration;
        }
    }
}