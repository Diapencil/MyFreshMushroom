using System;
using UnityEngine;
using UnityEngine.UI;

namespace MyFreshMushroom
{
    public sealed class ForestAreaPanel : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Text areaName;
        [SerializeField] private Text status;
        [SerializeField] private Image icon;
        [SerializeField] private Sprite lockedIcon;
        [SerializeField] private Sprite availableIcon;
        [SerializeField] private Sprite cooldownIcon;
        [SerializeField] private Color lockedColor = new Color32(198, 208, 202, 255);
        [SerializeField] private Color availableColor = Color.white;
        [SerializeField] private Color cooldownColor = new Color32(255, 167, 161, 255);
        private Color normalBackgroundColor;

        internal void Initialize(ForestAreaState area, KoreanUiFont font, WorldInteractionController input)
        {
            normalBackgroundColor = button.colors.normalColor;
            font.Apply(areaName);
            font.Apply(status);
            areaName.text = area.Definition.DisplayName;
            button.onClick.AddListener(() => input.SelectAreaFromPanel(area));
        }

        internal void SetSelected(bool selected)
        {
            var colors = button.colors;
            colors.normalColor = selected ? colors.highlightedColor : normalBackgroundColor;
            button.colors = colors;
        }

        internal void Refresh(ForestAreaState area)
        {
            if (!area.IsExplorationUnlocked)
            {
                string label = area.CompletedRestorationStages < area.Definition.RestorationStages.Count
                    ? "복원 필요" : "탐험 잠김";
                SetStatus(label, lockedIcon, lockedColor);
            }
            else if (area.RemainingCooldownSeconds > 0)
            {
                double seconds = Math.Ceiling(area.RemainingCooldownSeconds);
                SetStatus($"재탐험 {Math.Floor(seconds / 60):00}:{seconds % 60:00}", cooldownIcon, cooldownColor);
            }
            else
            {
                SetStatus("탐험 가능", availableIcon, availableColor);
            }
        }

        private void SetStatus(string label, Sprite sprite, Color color)
        {
            status.text = label;
            status.color = color;
            icon.sprite = sprite;
            icon.color = color;
        }
    }
}
