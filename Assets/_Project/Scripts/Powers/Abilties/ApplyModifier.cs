using Nexus.Characters;
using UnityEngine;

namespace Nexus.Powers {
    [CreateAssetMenu(
        fileName = "ApplyModifier",
        menuName = "NEXUS/Powers/Apply Modifier")]
    public sealed class ApplyModifier : PowerAbility {
        private enum TargetMode {
            Self,
            ForwardTarget
        }

        [Header("Effect")]
        [SerializeField]
        private CharacterModifier modifier;

        [SerializeField]
        private TargetMode targetMode = TargetMode.Self;

        [Header("Targeting (Forward Target Only)")]
        [SerializeField, Min(0.1f)]
        private float range = 8f;

        [SerializeField, Range(1f, 180f)]
        private float targetingAngle = 90f;

        [SerializeField, Min(0f)]
        private float originHeight = 0.9f;

        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private LayerMask obstacleLayers;

        public override bool TryExecute(GameObject caster) {
            if (modifier == null)
                return false;

            CharacterModifiers recipient = FindRecipient(caster);

            return recipient != null &&
                   recipient.Apply(modifier);
        }

        private CharacterModifiers FindRecipient(GameObject caster) {
            if (targetMode == TargetMode.Self)
                return caster.GetComponent<CharacterModifiers>();

            CharacterMotor target =
                PowerTargeting.FindClosestInCone(
                    caster,
                    range,
                    targetingAngle,
                    originHeight,
                    targetLayers,
                    obstacleLayers);

            return target != null
                ? target.GetComponent<CharacterModifiers>()
                : null;
        }
    }
}