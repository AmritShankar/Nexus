using UnityEngine;

namespace Nexus.Characters {
    [CreateAssetMenu(
        fileName = "CharacterModifier",
        menuName = "NEXUS/Characters/Modifier")]
    public sealed class CharacterModifier : ScriptableObject {
        [Header("Duration")]
        [SerializeField, Min(0.1f)]
        private float duration = 5f;

        [Header("Multipliers")]
        [SerializeField, Min(0.1f)]
        private float movementSpeed = 1f;

        [SerializeField, Min(0f)]
        private float knockbackReceived = 1f;

        public float Duration => duration;

        public float MovementSpeed => movementSpeed;

        public float KnockbackReceived => knockbackReceived;
    }
}