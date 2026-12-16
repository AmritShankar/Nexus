using UnityEngine;

namespace Nexus.Powers {
    public abstract class PowerAbility : ScriptableObject {
        [Header("Activation")]
        [SerializeField, Min(0f)]
        private float cooldown = 2f;

        public float Cooldown => cooldown;

        public abstract bool TryExecute(GameObject caster);
    }
}