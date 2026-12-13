
using Nexus.Characters;
using Nexus.Combat;
using UnityEngine;

namespace Nexus.AI {
    [RequireComponent(typeof(CharacterMotor))]
    [RequireComponent(typeof(MeleeAttack))]
    [RequireComponent(typeof(CombatDefense))]
    public sealed class EnemyAI : MonoBehaviour {
        public enum Personality {
            Aggressive,
            Guarded,
            Skirmisher
        }

        private enum State {
            Idle,
            Chase,
            Watching,
            Attacking,
            Recovering,
            Guarding,
            Dodging,
            Defeated
        }

        [Header("Behavior")]
        [SerializeField]
        private Personality personality;

        [SerializeField, Min(0f)]
        private float attackPause = 0.4f;

        [Header("Target")]
        [SerializeField]
        private Health target;

        [SerializeField]
        private LayerMask obstacleLayers;

        [SerializeField, Min(0.1f)]
        private float detectionRange = 10f;

        [SerializeField, Min(0.1f)]
        private float loseRange = 14f;

        [SerializeField, Min(0.05f)]
        private float senseInterval = 0.2f;

        [Header("Attacks")]
        [SerializeField]
        private AttackData quickAttack;

        [SerializeField]
        private AttackData heavyAttack;

        [Header("Defense")]
        [SerializeField, Min(0f)]
        private float reactionDelay = 0.18f;

        [SerializeField, Min(0f)]
        private float reactionRange = 3f;

        [SerializeField, Min(0f)]
        private float defenseCooldown = 1.5f;

        [SerializeField, Min(0.01f)]
        private float guardDuration = 0.45f;

        [Header("Runtime")]
        [SerializeField]
        private State state;

        private CharacterMotor motor;
        private Health health;
        private MeleeAttack melee;
        private CombatDefense defense;
        private MeleeAttack targetMelee;

        private bool engaged;
        private bool targetVisible;

        private float nextSenseTime;
        private float nextAttackTime;
        private float nextDefenseTime;
        private float guardUntil;

        private float threatSince = -1f;
        private int attackCount;

        private void Awake() {
            motor = GetComponent<CharacterMotor>();
            health = GetComponent<Health>();
            melee = GetComponent<MeleeAttack>();
            defense = GetComponent<CombatDefense>();

            if (target == null ||
                quickAttack == null ||
                heavyAttack == null) {
                Debug.LogError(
                    "Enemy target or attacks are missing.",
                    this);

                enabled = false;
                return;
            }

            targetMelee =
                target.GetComponent<MeleeAttack>();

            state = State.Idle;
        }

        private void Update() {
            Vector3 moveDirection = Decide();

            motor.Move(
                moveDirection,
                false,
                false,
                Time.deltaTime,
                false);
        }

        private Vector3 Decide() {
            if (!health.IsAlive) {
                ResetCombat();
                state = State.Defeated;

                return Vector3.zero;
            }

            if (target == null || !target.IsAlive) {
                ResetCombat();
                state = State.Idle;

                return Vector3.zero;
            }

            float now = Time.time;

            Vector3 offset =
                target.transform.position -
                transform.position;

            float heightDifference =
                Mathf.Abs(offset.y);

            offset.y = 0f;

            float distance = offset.magnitude;

            Vector3 direction = distance > 0.001f
                ? offset / distance
                : transform.forward;

            // Commit to attacks until they finish.
            if (melee.IsAttacking) {
                state = State.Attacking;
                return Vector3.zero;
            }

            if (state == State.Attacking) {
                nextAttackTime = now + attackPause;
                state = State.Recovering;
            }

            if (motor.IsDodging) {
                state = State.Dodging;
                return Vector3.zero;
            }

            UpdateSenses(distance, now);

            if (!engaged ||
                !targetVisible ||
                heightDifference > 1.5f) {
                defense.SetBlockRequested(false);

                threatSince = -1f;
                state = State.Idle;

                return Vector3.zero;
            }

            motor.FaceDirection(
                direction,
                Time.deltaTime);

            // Finish an active guard.
            if (state == State.Guarding &&
                now < guardUntil) {
                return Vector3.zero;
            }

            defense.SetBlockRequested(false);

            if (TryReact(direction, distance, now))
                return Vector3.zero;

            if (now < nextAttackTime) {
                state = State.Recovering;

                if (personality == Personality.Skirmisher &&
                    distance < quickAttack.Range + 0.4f) {
                    return -direction * 0.65f;
                }

                return Vector3.zero;
            }

            AttackData selectedAttack =
                SelectAttack(distance);

            if (distance > selectedAttack.Range) {
                state = State.Chase;
                return direction;
            }

            // Turn towards the target before attacking.
            if (Vector3.Dot(
                transform.forward,
                direction) < 0.98f) {
                state = State.Watching;
                return Vector3.zero;
            }

            if (melee.TryStartAttack(selectedAttack)) {
                attackCount++;
                state = State.Attacking;
            } else {
                state = State.Watching;
            }

            return Vector3.zero;
        }

        private void UpdateSenses(
            float distance,
            float now) {
            if (distance > loseRange) {
                engaged = false;
                targetVisible = false;
                return;
            }

            if (now < nextSenseTime)
                return;

            nextSenseTime = now + senseInterval;

            float range = engaged
                ? loseRange
                : detectionRange;

            if (distance > range) {
                targetVisible = false;
                return;
            }

            Vector3 origin =
                transform.position + Vector3.up * 0.9f;

            Vector3 targetPoint =
                target.transform.position +
                Vector3.up * 0.9f;

            targetVisible = !Physics.Linecast(
                origin,
                targetPoint,
                obstacleLayers,
                QueryTriggerInteraction.Ignore);

            if (targetVisible)
                engaged = true;
        }

        private AttackData SelectAttack(float distance) {
            bool useHeavy =
                attackCount % 3 == 2;

            if (personality == Personality.Skirmisher &&
                distance > quickAttack.Range) {
                useHeavy = true;
            }

            return useHeavy
                ? heavyAttack
                : quickAttack;
        }

        private bool TryReact(
            Vector3 direction,
            float distance,
            float now) {
            bool incomingThreat =
                targetMelee != null &&
                targetMelee.IsWindingUp &&
                distance <= reactionRange &&
                Vector3.Dot(
                    target.transform.forward,
                    -direction) >= 0.5f;

            if (personality == Personality.Aggressive ||
                now < nextDefenseTime ||
                !incomingThreat) {
                threatSince = -1f;
                return false;
            }

            if (threatSince < 0f)
                threatSince = now;

            if (now - threatSince < reactionDelay) {
                state = State.Watching;
                return true;
            }

            threatSince = -1f;

            nextDefenseTime =
                now + defenseCooldown;

            if (personality == Personality.Guarded &&
                motor.IsGrounded) {
                defense.SetBlockRequested(true);

                guardUntil = now + guardDuration;

                state = State.Guarding;
                return true;
            }

            if (personality == Personality.Skirmisher &&
                defense.TryDodge(-direction)) {
                state = State.Dodging;
                return true;
            }

            return false;
        }

        private void ResetCombat() {
            engaged = false;
            targetVisible = false;

            threatSince = -1f;
            nextSenseTime = 0f;
            nextAttackTime = 0f;
            nextDefenseTime = 0f;

            attackCount = 0;

            defense.SetBlockRequested(false);
            melee.CancelAttack();
            motor.CancelDodge();
        }

        private void OnDisable() {
            if (motor != null &&
                melee != null &&
                defense != null) {
                ResetCombat();
            }
        }
    }
}
