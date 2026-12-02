using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TalentCardUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Image iconImage;             
    [SerializeField] private Button button;

    public void SetReferences(TextMeshProUGUI title, TextMeshProUGUI desc, TextMeshProUGUI level, Image icon, Button btn)
    {
        titleText = title;
        descText = desc;
        levelText = level;
        iconImage = icon;
        button = btn;
    }

    public void Bind(TalentDefinition def, int currentStacks, Sprite icon, Action onClick)
    {
        titleText.text = def.title;
        descText.text = def.description;

        if (levelText != null)
            levelText.text = def.maxStacks > 1 ? $"Уровень {currentStacks + 1}/{def.maxStacks}" : "";

        if (iconImage != null)
        {
            iconImage.sprite = icon;
            iconImage.gameObject.SetActive(icon != null);
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick?.Invoke());
    }
}
