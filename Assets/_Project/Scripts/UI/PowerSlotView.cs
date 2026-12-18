using Nexus.Powers;
using TMPro;
using UnityEngine;

namespace Nexus.UI {
    public sealed class PowerSlotView : MonoBehaviour {
        private enum Slot {
            Primary,
            Secondary
        }

        [Header("Source")]
        [SerializeField] private PowerCaster caster;
        [SerializeField] private Slot slot;

        [Header("Display")]
        [SerializeField] private TMP_Text abilityLabel;
        [SerializeField] private TMP_Text statusLabel;
        [SerializeField] private RectTransform cooldownFill;

        private static readonly Color ReadyColor =
            new Color32(128, 213, 173, 255);

        private static readonly Color CooldownColor =
            new Color32(240, 197, 120, 255);

        private static readonly Color UnavailableColor =
            new Color32(220, 135, 135, 255);

        private PowerEnergy energy;

        private PowerAbility displayedAbility;
        private bool hasDisplayedAbility;

        private int displayedCooldown = -1;

        private void Awake() {
            if (caster == null ||
                abilityLabel == null ||
                statusLabel == null ||
                cooldownFill == null) {
                Debug.LogError(
                    "PowerSlotView has missing references.",
                    this);

                enabled = false;
                return;
            }

            energy = caster.GetComponent<PowerEnergy>();
        }

        private void LateUpdate() {
            bool isPrimary = slot == Slot.Primary;

            PowerAbility ability = isPrimary
                ? caster.PrimaryAbility
                : caster.SecondaryAbility;

            float remaining = isPrimary
                ? caster.PrimaryCooldownRemaining
                : caster.SecondaryCooldownRemaining;

            bool canCast = isPrimary
                ? caster.CanCastPrimary
                : caster.CanCastSecondary;

            UpdateAbilityLabel(ability);
            UpdateCooldownFill(ability, remaining);
            UpdateStatus(ability, remaining, canCast);
        }

        private void UpdateAbilityLabel(PowerAbility ability) {
            if (hasDisplayedAbility &&
                displayedAbility == ability) {
                return;
            }

            displayedAbility = ability;
            hasDisplayedAbility = true;

            string prefix = slot == Slot.Primary
                ? "P1"
                : "P2";

            string abilityName = ability != null
                ? ability.DisplayName
                : "Empty";

            abilityLabel.text = $"{prefix} · {abilityName}";
        }

        private void UpdateCooldownFill(
            PowerAbility ability,
            float remaining) {
            float ratio =
                ability != null && ability.Cooldown > 0f
                    ? remaining / ability.Cooldown
                    : 0f;

            Vector2 anchor = cooldownFill.anchorMax;
            float width = Mathf.Clamp01(ratio);

            if (Mathf.Approximately(anchor.x, width))
                return;

            anchor.x = width;
            cooldownFill.anchorMax = anchor;
        }

        private void UpdateStatus(
            PowerAbility ability,
            float remaining,
            bool canCast) {
            if (ability == null) {
                ShowStatus("EMPTY", UnavailableColor);
                return;
            }

            if (remaining > 0f) {
                ShowCooldown(remaining);
                return;
            }

            if (energy != null &&
                !energy.CanAfford(ability.EnergyCost)) {
                ShowStatus("LOW ENERGY", UnavailableColor);
                return;
            }

            if (!canCast) {
                ShowStatus("UNAVAILABLE", UnavailableColor);
                return;
            }

            ShowStatus("READY", ReadyColor);
        }

        private void ShowCooldown(float remaining) {
            int tenths = Mathf.CeilToInt(remaining * 10f);

            if (displayedCooldown == tenths)
                return;

            displayedCooldown = tenths;

            statusLabel.text =
                $"{tenths / 10}.{tenths % 10}s";

            statusLabel.color = CooldownColor;
        }

        private void ShowStatus(string message, Color color) {
            displayedCooldown = -1;

            if (statusLabel.text != message)
                statusLabel.text = message;

            statusLabel.color = color;
        }
    }
}