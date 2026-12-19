using Nexus.Progression;
using TMPro;
using UnityEngine;

namespace Nexus.UI {
    public sealed class ProgressView : MonoBehaviour {
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private RectTransform fill;
        [SerializeField] private TMP_Text label;

        private void OnEnable() {
            if (progression == null)
                return;

            progression.Changed += Refresh;

            Refresh();
        }

        private void OnDisable() {
            if (progression != null)
                progression.Changed -= Refresh;
        }

        private void Refresh() {
            if (fill != null) {
                fill.anchorMin = Vector2.zero;

                fill.anchorMax = new Vector2(
                    progression.ExperienceRatio, 1f);

                fill.offsetMin = Vector2.zero;
                fill.offsetMax = Vector2.zero;
            }

            if (label != null) {
                label.text =
                    $"Lv. {progression.Level} | " +
                    $"{progression.Experience}/" +
                    $"{progression.RequiredExperience} XP";
            }
        }
    }
}