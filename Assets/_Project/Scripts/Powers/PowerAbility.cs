using UnityEngine;

namespace Nexus.Powers {
    public abstract class PowerAbility : ScriptableObject {
        [Header("Activation")]
        [SerializeField, Min(0f)]
        private float cooldown = 2f;

        [SerializeField, Min(0)]
        private int energyCost;

        [SerializeField]
        private bool allowAirborne = true;

        public float Cooldown => cooldown;

        public int EnergyCost => energyCost;

        public bool AllowAirborne => allowAirborne;

        public abstract bool TryExecute(GameObject caster);
    }
}