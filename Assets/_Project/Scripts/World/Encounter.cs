using System.Collections.Generic;
using Nexus.Combat;
using UnityEngine;
using UnityEngine.Events;

namespace Nexus.World {
    public enum EncounterState {
        Dormant,
        Active,
        Cleared
    }

    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
    public sealed class Encounter : MonoBehaviour {
        [Header("Detection")]
        [SerializeField] private LayerMask visitorLayers;

        [Header("Members")]
        [SerializeField] private Health[] enemies;

        [Header("Events")]
        [SerializeField]
        private UnityEvent onStarted =
            new UnityEvent();

        [SerializeField]
        private UnityEvent onCleared =
            new UnityEvent();

        private readonly HashSet<Health> members =
            new HashSet<Health>();

        public EncounterState State { get; private set; }
        public int RemainingEnemies { get; private set; }

        private void OnTriggerEnter(Collider other) {
            if ((visitorLayers.value &
                (1 << other.gameObject.layer)) == 0)
                return;

            Begin();
        }

        public void Begin() {
            if (State != EncounterState.Dormant)
                return;

            foreach (Health enemy in enemies) {
                if (enemy != null)
                    members.Add(enemy);
            }

            if (members.Count == 0) {
                Debug.LogWarning(
                    "Encounter has no assigned enemies.", this);

                return;
            }

            State = EncounterState.Active;
            RemainingEnemies = members.Count;

            foreach (Health enemy in members)
                enemy.Defeated += HandleDefeat;

            foreach (Health enemy in members)
                enemy.gameObject.SetActive(true);

            onStarted.Invoke();
        }

        private void HandleDefeat() {
            if (State != EncounterState.Active)
                return;

            RemainingEnemies = 0;

            foreach (Health enemy in members) {
                if (enemy != null && enemy.IsAlive)
                    RemainingEnemies++;
            }

            if (RemainingEnemies > 0)
                return;

            State = EncounterState.Cleared;

            RemoveListeners();

            onCleared.Invoke();
        }

        private void RemoveListeners() {
            foreach (Health enemy in members) {
                if (enemy != null)
                    enemy.Defeated -= HandleDefeat;
            }
        }

        private void OnDestroy() {
            RemoveListeners();
        }
    }
}