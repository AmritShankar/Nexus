using UnityEngine;

namespace Nexus.Combat {
    public readonly struct DamageInfo {
        public int Amount { get; }
        public GameObject Source { get; }

        public DamageInfo(int amount, GameObject source = null) {
            Amount = amount;
            Source = source;
        }
    }
}