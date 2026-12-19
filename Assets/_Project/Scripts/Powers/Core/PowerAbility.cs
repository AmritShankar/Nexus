using UnityEngine;

namespace Nexus.Powers {
    public enum PowerCastPattern {
        None,
        Outward,
        Inward,
        Forward,
        Rise
    }

    public abstract class PowerAbility : ScriptableObject {

        [Header("Identity")]
        [SerializeField]
        private string displayName;

        [Header("Activation")]
        [SerializeField, Min(0f)]
        private float cooldown = 2f;

        [SerializeField, Min(0)]
        private int energyCost;

        [SerializeField]
        private bool allowAirborne = true;

        [SerializeField, TextArea(2, 3)]
        private string description;

        [Header("Feedback")]
        [SerializeField]
        private PowerCastPattern castPattern;

        [SerializeField]
        private Color castColor = Color.white;

        [SerializeField, Min(0.1f)]
        private float castEffectSize = 1f;

        [SerializeField]
        private AudioClip castSound;

        public float Cooldown => cooldown;
        public int EnergyCost => energyCost;
        public bool AllowAirborne => allowAirborne;

        public PowerCastPattern CastPattern => castPattern;
        public Color CastColor => castColor;
        public float CastEffectSize => castEffectSize;
        public AudioClip CastSound => castSound;
        public string DisplayName =>
            string.IsNullOrWhiteSpace(displayName)
                ? name
                : displayName;
        public string Description => description;

        public abstract bool TryExecute(GameObject caster);
    }
}