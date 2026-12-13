
using Nexus.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Nexus.Diagnostics {
    [RequireComponent(typeof(MeleeAttack))]
    [RequireComponent(typeof(Health))]
    public sealed class AttackTest : MonoBehaviour {
        [SerializeField]
        private Health testTarget;

        [SerializeField, Min(1)]
        private int testDamage = 30;

        private MeleeAttack meleeAttack;
        private Health health;

        private void Awake() {
            meleeAttack = GetComponent<MeleeAttack>();
            health = GetComponent<Health>();
        }

        private void Update() {
            Keyboard keyboard = Keyboard.current;

            if (keyboard == null || !health.IsAlive)
                return;

            if (keyboard.gKey.wasPressedThisFrame &&
                !meleeAttack.IsAttacking) {
                meleeAttack.RequestAttack();

                Debug.Log("Dummy attack requested.", this);
            }

            if (keyboard.hKey.wasPressedThisFrame &&
                testTarget != null) {
                bool accepted = testTarget.TryTakeDamage(
                    new DamageInfo(
                        testDamage,
                        gameObject));

                Debug.Log(
                    $"Test damage accepted: {accepted} | " +
                    $"Target HP: {testTarget.CurrentHealth}",
                    this);
            }
        }
    }
}
