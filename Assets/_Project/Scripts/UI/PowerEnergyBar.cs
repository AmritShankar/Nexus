using Nexus.Powers;
using TMPro;
using UnityEngine;

namespace Nexus.UI {
    public sealed class PowerEnergyBar : MonoBehaviour {
        [Header("References")]
        [SerializeField] private PowerEnergy energy;
        [SerializeField] private RectTransform fill;
        [SerializeField] private TMP_Text label;

        private int lastDisplayedEnergy = -1;

        private void Awake() {
            if (energy == null || fill == null) {
                Debug.LogError(
                    "Power energy bar is not configured.", this);

                enabled = false;
            }
        }

        private void LateUpdate() {
            UpdateFill();
            UpdateLabel();
        }

        private void UpdateFill() {
            Vector2 anchor = fill.anchorMax;
            float ratio = Mathf.Clamp01(energy.EnergyRatio);

            if (anchor.x == ratio)
                return;

            anchor.x = ratio;
            fill.anchorMax = anchor;
        }

        private void UpdateLabel() {
            if (label == null)
                return;

            int displayedEnergy =
                Mathf.FloorToInt(energy.CurrentEnergy);

            if (displayedEnergy == lastDisplayedEnergy)
                return;

            lastDisplayedEnergy = displayedEnergy;

            label.text =
                $"{displayedEnergy} / {energy.MaxEnergy}";
        }
    }
}