
using Nexus.Combat;
using UnityEngine;

namespace Nexus.Characters {
    [DefaultExecutionOrder(50)]
    [RequireComponent(typeof(CharacterMotor))]
    [RequireComponent(typeof(CharacterController))]
    public sealed class CharacterAnimator : MonoBehaviour {
        private enum VisualAction {
            Movement,
            Attack,
            Dodge,
            Block,
            Hit,
            Defeated
        }

        // Animator parameters
        private static readonly int MoveXId =
            Animator.StringToHash("MoveX");

        private static readonly int MoveYId =
            Animator.StringToHash("MoveY");

        private static readonly int VerticalSpeedId =
            Animator.StringToHash("VerticalSpeed");

        private static readonly int GroundedId =
            Animator.StringToHash("Grounded");

        private static readonly int AttackSpeedId =
            Animator.StringToHash("AttackSpeed");

        // Animator states
        private static readonly int LocomotionId =
            Animator.StringToHash("Base Layer.Locomotion");

        private static readonly int AirborneId =
            Animator.StringToHash("Base Layer.Airborne");

        private static readonly int DodgeForwardId =
            Animator.StringToHash("Base Layer.DodgeForward");

        private static readonly int DodgeBackwardId =
            Animator.StringToHash("Base Layer.DodgeBackward");

        private static readonly int DodgeLeftId =
            Animator.StringToHash("Base Layer.DodgeLeft");

        private static readonly int DodgeRightId =
            Animator.StringToHash("Base Layer.DodgeRight");

        private static readonly int BlockId =
            Animator.StringToHash("Base Layer.Block");

        private static readonly int HitId =
            Animator.StringToHash("Base Layer.Hit");

        private static readonly int DefeatId =
            Animator.StringToHash("Base Layer.Defeat");

        [Header("References")]
        [SerializeField] private Animator animator;

        [Header("Blending")]
        [SerializeField, Min(0f)]
        private float movementDampTime = 0.08f;

        [SerializeField, Min(0f)]
        private float attackBlendTime = 0.04f;

        [SerializeField, Min(0f)]
        private float returnBlendTime = 0.08f;

        [SerializeField, Min(0f)]
        private float actionBlendTime = 0.04f;

        [Header("Reactions")]
        [SerializeField, Min(0.01f)]
        private float hitReactionDuration = 0.25f;

        private CharacterMotor motor;
        private CharacterController characterController;
        private MeleeAttack melee;
        private CombatDefense defense;
        private Health health;

        private VisualAction currentAction;
        private uint lastAttackSequence;
        private float hitUntil;

        private bool IsAttacking =>
            melee != null && melee.IsAttacking;

        private bool IsBlocking =>
            defense != null && defense.IsBlocking;

        private bool IsDefeated =>
            health != null && !health.IsAlive;

        private void Awake() {
            motor = GetComponent<CharacterMotor>();
            characterController = GetComponent<CharacterController>();

            melee = GetComponent<MeleeAttack>();
            defense = GetComponent<CombatDefense>();
            health = GetComponent<Health>();

            if (animator == null ||
                animator.runtimeAnimatorController == null) {
                Debug.LogError("Character Animator is not configured.", this);
                enabled = false;
                return;
            }

            animator.applyRootMotion = false;
        }

        private void OnEnable() {
            if (health != null)
                health.Damaged += OnDamaged;
        }

        private void OnDisable() {
            if (health != null)
                health.Damaged -= OnDamaged;

            hitUntil = 0f;
        }

        private void Update() {
            float deltaTime = Time.deltaTime;

            if (deltaTime <= 0f)
                return;

            UpdateLocomotion(deltaTime);
            UpdateAction();
        }

        private void UpdateLocomotion(float deltaTime) {
            Vector3 velocity = characterController.velocity;
            velocity.y = 0f;

            Vector3 localVelocity =
                transform.InverseTransformDirection(velocity);

            animator.SetFloat(
                MoveXId, localVelocity.x,
                movementDampTime, deltaTime);

            animator.SetFloat(
                MoveYId, localVelocity.z,
                movementDampTime, deltaTime);

            animator.SetFloat(
                VerticalSpeedId, motor.VerticalVelocity);

            animator.SetBool(GroundedId, motor.IsGrounded);
        }

        // Higher-priority actions take precedence.
        private void UpdateAction() {
            if (IsDefeated) {
                hitUntil = 0f;
                PlayAction(VisualAction.Defeated, DefeatId);
                return;
            }

            if (motor.IsDodging) {
                hitUntil = 0f;
                UpdateDodgeAnimation();
                return;
            }

            if (IsAttacking) {
                hitUntil = 0f;
                UpdateAttackAnimation();
                return;
            }

            if (IsBlocking) {
                hitUntil = 0f;
                PlayAction(VisualAction.Block, BlockId);
                return;
            }

            if (Time.time < hitUntil) {
                PlayAction(VisualAction.Hit, HitId);
                return;
            }

            ReturnToMovement();
        }

        private void UpdateDodgeAnimation() {
            if (currentAction == VisualAction.Dodge)
                return;

            Vector3 direction = transform.InverseTransformDirection(
                motor.DodgeDirection);

            int dodgeState;

            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.z)) {
                dodgeState = direction.x > 0f
                    ? DodgeRightId
                    : DodgeLeftId;
            } else {
                dodgeState = direction.z > 0f
                    ? DodgeForwardId
                    : DodgeBackwardId;
            }

            PlayAction(VisualAction.Dodge, dodgeState);
        }

        private void UpdateAttackAnimation() {
            if (lastAttackSequence == melee.AttackSequence)
                return;

            lastAttackSequence = melee.AttackSequence;

            AttackData attack = melee.CurrentAttack;

            if (attack == null ||
                attack.AnimationClip == null ||
                string.IsNullOrEmpty(attack.AnimationState)) {
                Debug.LogWarning("Attack animation is not configured.", this);
                ReturnToMovement();
                return;
            }

            int stateId = Animator.StringToHash(
                "Base Layer." + attack.AnimationState);

            if (!animator.HasState(0, stateId)) {
                Debug.LogWarning(
                    $"Animation state '{attack.AnimationState}' does not exist.",
                    this);

                ReturnToMovement();
                return;
            }

            float playbackSpeed = attack.AnimationClip.length /
                                  Mathf.Max(0.01f, attack.Duration);

            animator.SetFloat(AttackSpeedId, playbackSpeed);

            animator.CrossFadeInFixedTime(
                stateId, attackBlendTime, 0, 0f);

            currentAction = VisualAction.Attack;
        }

        private void OnDamaged(DamageResult result) {
            // Damage reactions must not visually interrupt
            // actions that continue mechanically.
            if (IsDefeated ||
                motor.IsDodging ||
                IsAttacking ||
                IsBlocking ||
                result.WasReduced) {
                return;
            }

            hitUntil = Time.time + hitReactionDuration;
        }

        private void PlayAction(VisualAction action, int stateId) {
            if (currentAction == action)
                return;

            currentAction = action;

            animator.CrossFadeInFixedTime(
                stateId, actionBlendTime, 0, 0f);
        }

        private void ReturnToMovement() {
            if (currentAction == VisualAction.Movement)
                return;

            currentAction = VisualAction.Movement;

            animator.SetFloat(AttackSpeedId, 1f);

            int movementState = motor.IsGrounded
                ? LocomotionId
                : AirborneId;

            animator.CrossFadeInFixedTime(
                movementState, returnBlendTime, 0, 0f);
        }
    }
}
