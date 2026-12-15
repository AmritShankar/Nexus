
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nexus.Combat {
    public sealed class MeleeAttack : MonoBehaviour {
        [Header("Attacks")]
        [SerializeField]
        private AttackData[] combo;

        [Header("Hit Detection")]
        [SerializeField]
        private LayerMask targetLayers;

        [SerializeField]
        private LayerMask obstacleLayers;

        [SerializeField, Min(0f)]
        private float originHeight = 0.9f;

        private readonly Collider[] hitBuffer =
            new Collider[32];

        private readonly HashSet<Health> hitTargets =
            new HashSet<Health>(32);

        private AttackData activeAttack;

        private int comboIndex;
        private float attackStartTime;

        private bool hitApplied;
        private bool nextAttackQueued;
        private Health health;
        private CombatDefense defense;

        public event Action<AttackData> HitConfirmed;
        public bool IsAttacking => activeAttack != null;
        public AttackData CurrentAttack => activeAttack;
        public bool IsWindingUp => IsAttacking && !hitApplied;
        public uint AttackSequence { get; private set; }

        public AttackData FirstAttack =>
            combo != null && combo.Length > 0
            ? combo[0]
            : null;
        public bool CanBeginCombo =>
            isActiveAndEnabled &&
            CanStartAttack &&
            !IsAttacking &&
            FirstAttack != null;
        private bool CanStartAttack =>
        (health == null || health.IsAlive) &&
        (defense == null ||
         !defense.isActiveAndEnabled ||
         defense.CanAttack);

        private void Awake() {
            health = GetComponent<Health>();
            defense = GetComponent<CombatDefense>();
        }

        public void RequestAttack() {
            if (!isActiveAndEnabled ||
                !CanStartAttack ||
                combo == null ||
                combo.Length == 0) {
                return;
            }

            if (!IsAttacking) {
                BeginAttack(0);
                return;
            }

            if (comboIndex >= 0 && 
                comboIndex + 1 < combo.Length) 
            {
                nextAttackQueued = true;
            }
        }

        private void BeginAttack(int index) {
            BeginAttack(combo[index], index);
        }

        private void BeginAttack(AttackData attack, int index) {
            if (attack == null) {
                CancelAttack();
                return;
            }

            comboIndex = index;
            activeAttack = attack;

            attackStartTime = Time.time;

            hitApplied = false;
            nextAttackQueued = false;

            AttackSequence++;
        }

        private void LateUpdate() {
            if (!IsAttacking)
                return;

            if (health != null && !health.IsAlive) {
                CancelAttack();
                return;
            }

            AttackData attack = activeAttack;

            float elapsedTime =
                Time.time - attackStartTime;

            if (!hitApplied &&
                elapsedTime >= attack.WindUp) {
                hitApplied = true;

                ResolveHit(attack);
            }

            if (activeAttack != attack)
                return;

            if (elapsedTime >= attack.Duration) {
                if (nextAttackQueued &&
                    comboIndex >= 0 &&
                    comboIndex + 1 < combo.Length &&
                    CanStartAttack)
                {
                    BeginAttack(comboIndex + 1);
                } 
                else {
                    CancelAttack();
                }
            }
        }

        private void ResolveHit(AttackData attack) {
            hitTargets.Clear();
            bool landedHit = false;

            Vector3 origin =
                transform.position +
                Vector3.up * originHeight;

            Collider[] candidates = hitBuffer;

            int hitCount = Physics.OverlapSphereNonAlloc(
                origin,
                attack.Range,
                candidates,
                targetLayers,
                QueryTriggerInteraction.Collide);

            // Preserve hit detection if the buffer fills.
            if (hitCount == candidates.Length) {
                candidates = Physics.OverlapSphere(
                    origin,
                    attack.Range,
                    targetLayers,
                    QueryTriggerInteraction.Collide);

                hitCount = candidates.Length;
            }

            float minimumDot = Mathf.Cos(
                attack.Angle * 0.5f * Mathf.Deg2Rad);

            for (int i = 0; i < hitCount; i++) {
                Collider candidate = candidates[i];

                if (candidate == null)
                    continue;

                Health target =
                    candidate.GetComponentInParent<Health>();

                if (target == null ||
                    !target.IsAlive ||
                    target.transform == transform ||
                    target.transform.IsChildOf(transform) ||
                    hitTargets.Contains(target)) {
                    continue;
                }

                if (!IsWithinAngle(
                    candidate, origin, minimumDot)) {
                    continue;
                }

                if (IsObstructed(candidate, origin))
                    continue;

                hitTargets.Add(target);

                bool accepted = target.TryTakeDamage(
                    new DamageInfo(
                        attack.Damage,
                        gameObject,
                        attack.KnockbackSpeed,
                        attack.HitstopDuration));

                if (accepted)
                    landedHit = true;
            }

            if (landedHit)
                HitConfirmed?.Invoke(attack);
        }

        private bool IsWithinAngle(
            Collider candidate,
            Vector3 origin,
            float minimumDot) {
            Vector3 direction =
                candidate.bounds.center - origin;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                return true;

            float dot = Vector3.Dot(
                transform.forward,
                direction.normalized);

            return dot >= minimumDot;
        }

        private bool IsObstructed(
            Collider candidate,
            Vector3 origin) {
            Vector3 targetPoint =
                candidate.ClosestPoint(origin);

            Vector3 direction = targetPoint - origin;

            float distance = direction.magnitude;

            if (distance <= 0.001f)
                return false;

            return Physics.Raycast(
                origin,
                direction / distance,
                distance,
                obstacleLayers,
                QueryTriggerInteraction.Ignore);
        }

        public void CancelAttack() {
            activeAttack = null;

            comboIndex = 0;
            hitApplied = false;
            nextAttackQueued = false;
        }

        public bool TryStartAttack(AttackData attack) {
            if (!isActiveAndEnabled ||
                !CanStartAttack ||
                IsAttacking ||
                attack == null) {
                return false;
            }

            BeginAttack(attack, -1);

            return true;
        }

        private void OnDisable() {
            CancelAttack();
        }
    }
}
