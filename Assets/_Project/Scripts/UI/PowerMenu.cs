using Nexus.Powers;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Nexus.UI {
    public sealed class PowerMenu : MonoBehaviour {
        [Header("Access")]
        [SerializeField] private PowerCollection collection;
        [SerializeField] private Transform station;

        [SerializeField, Min(0.1f)]
        private float interactionRange = 4f;

        [Header("Menu")]
        [SerializeField] private GameObject openButton;
        [SerializeField] private GameObject panel;

        [SerializeField] private TMP_Text pointsLabel;
        [SerializeField] private TMP_Text currentLabel;
        [SerializeField] private TMP_Text detailsLabel;

        [SerializeField] private Button learnButton;
        [SerializeField] private Button equipPrimaryButton;
        [SerializeField] private Button equipSecondaryButton;

        [Header("Events")]
        [SerializeField]
        private UnityEvent onOpened =
            new UnityEvent();

        [SerializeField]
        private UnityEvent onClosed =
            new UnityEvent();

        private bool isOpen;
        private int selectedIndex;

        private PowerAbility SelectedAbility =>
            collection.GetAbility(selectedIndex);

        private void Update() {
            bool available = IsNearStation();

            if (!available && isOpen)
                Close();

            bool showOpenButton = available && !isOpen;

            if (openButton.activeSelf != showOpenButton)
                openButton.SetActive(showOpenButton);

            HandleKeyboard();

            if (isOpen)
                RefreshButtons();
        }

        private bool IsNearStation() {
            if (collection == null ||
                station == null ||
                !collection.IsAlive)
                return false;

            Vector3 difference =
                collection.transform.position - station.position;

            return difference.sqrMagnitude <=
                interactionRange * interactionRange;
        }

        private void HandleKeyboard() {
            Keyboard keyboard = Keyboard.current;

            if (keyboard == null)
                return;

            if (keyboard.uKey.wasPressedThisFrame) {
                if (isOpen)
                    Close();
                else
                    Open();
            } else if (isOpen && keyboard.escapeKey.wasPressedThisFrame) {
                Close();
            }
        }

        public void Open() {
            if (isOpen || !IsNearStation())
                return;

            isOpen = true;

            openButton.SetActive(false);
            panel.SetActive(true);

            onOpened.Invoke();

            Refresh();
        }

        public void Close() {
            if (!isOpen)
                return;

            isOpen = false;

            if (panel != null)
                panel.SetActive(false);

            if (openButton != null)
                openButton.SetActive(IsNearStation());

            onClosed.Invoke();
        }

        public void Previous() {
            MoveSelection(-1);
        }

        public void Next() {
            MoveSelection(1);
        }

        private void MoveSelection(int step) {
            int count = collection.AbilityCount;

            if (count == 0)
                return;

            selectedIndex =
                (selectedIndex + step + count) % count;

            Refresh();
        }

        public void Learn() {
            if (!isOpen || !IsNearStation())
                return;

            collection.TryLearn(SelectedAbility);

            Refresh();
        }

        public void EquipPrimary() {
            Equip(true);
        }

        public void EquipSecondary() {
            Equip(false);
        }

        private void Equip(bool primarySlot) {
            if (!isOpen || !IsNearStation())
                return;

            collection.TryEquip(SelectedAbility, primarySlot);

            Refresh();
        }

        private void Refresh() {
            pointsLabel.text =
                $"Upgrade Points: {collection.Progression.UpgradePoints}";

            currentLabel.text =
                $"P1: {AbilityName(collection.Caster.PrimaryAbility)} | " +
                $"P2: {AbilityName(collection.Caster.SecondaryAbility)}";

            PowerAbility ability = SelectedAbility;

            if (ability != null) {
                string status = collection.Knows(ability)
                    ? "Learned"
                    : "Locked";

                detailsLabel.text =
                    $"{ability.DisplayName}\n" +
                    $"{ability.Description}\n" +
                    $"{status} | {ability.EnergyCost} Energy | " +
                    $"{ability.Cooldown:0.#}s cooldown";
            } else {
                detailsLabel.text = "No ability available.";
            }

            RefreshButtons();
        }

        private void RefreshButtons() {
            PowerAbility ability = SelectedAbility;

            learnButton.interactable =
                collection.CanLearn(ability);

            bool canEquip = collection.CanEquip(ability);

            equipPrimaryButton.interactable =
                canEquip && ability != collection.Caster.PrimaryAbility;

            equipSecondaryButton.interactable =
                canEquip && ability != collection.Caster.SecondaryAbility;
        }

        private static string AbilityName(PowerAbility ability) {
            return ability != null ? ability.DisplayName : "Empty";
        }

        private void OnDisable() {
            Close();
        }
    }
}