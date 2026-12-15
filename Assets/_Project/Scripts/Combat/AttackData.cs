
using UnityEngine;

namespace Nexus.Combat {
    [CreateAssetMenu(
        fileName = "Attack",
        menuName = "Nexus/Combat/Attack")]
    public sealed class AttackData : ScriptableObject {
        [Header("Hit")]
        [SerializeField, Min(1)]
        private int damage = 20;

        [SerializeField, Min(0.1f)]
        private float range = 1.6f;

        [SerializeField, Range(1f, 360f)]
        private float angle = 80f;

        [Header("Timing")]
        [SerializeField, Min(0f)]
        private float windUp = 0.12f;

        [Header("Impact")]
        [SerializeField, Min(0f)]
        private float knockbackSpeed = 3f;

        [SerializeField, Range(0f, 0.15f)]
        private float hitstopDuration = 0.04f;

        [SerializeField, Min(0.01f)]
        private float recovery = 0.28f;

        [Header("Animation")]
        [SerializeField]
        private string animationState = "Quick";

        [SerializeField]
        private AnimationClip animationClip;

        public int Damage => damage;
        public float Range => range;
        public float Angle => angle;

        public float WindUp => windUp;
        public float Recovery => recovery;
        public float Duration => windUp + recovery;
        public float KnockbackSpeed => knockbackSpeed;
        public float HitstopDuration => hitstopDuration;
        public string AnimationState => animationState;
        public AnimationClip AnimationClip => animationClip;
    }
}
