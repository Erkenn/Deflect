using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MissionItemUI : MonoBehaviour
{
    [Header("Тексты")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI rewardText;

    [Header("Прогресс-бар")]
    [SerializeField] private Image progressFill;
    [SerializeField] private Color barColorInProgress = Color.red;
    [SerializeField] private Color barColorCompleted = Color.green;

    [Header("Фон текста награды (Прямоугольник)")]
    [SerializeField] private Image rewardBgImage;
    [SerializeField] private Sprite rewardBgInProgress;
    [SerializeField] private Sprite rewardBgCompleted;

    [Header("Цвета текста награды")]
    [SerializeField] private Color rewardColorInProgress = Color.yellow;
    [SerializeField] private Color rewardColorCompleted = Color.green;

    public void Bind(int index, MissionDefinition def, GameDataManager gd)
    {
        titleText.text = def.title;
        descText.text = def.description;
        rewardText.text = $"+{def.rewardCoins} монет";

        int current = gd.MissionProgress[index];
        int target = def.target;
        bool isCompleted = current >= target;

        float progressPercent = target > 0 ? (float)current / target : 0f;
        progressFill.fillAmount = progressPercent;
        progressText.text = $"{current}/{target}";

        if (isCompleted)
        {
            progressFill.color = barColorCompleted;
            if (rewardBgImage != null && rewardBgCompleted != null) rewardBgImage.sprite = rewardBgCompleted;
            rewardText.color = rewardColorCompleted;
        }
        else
        {
            progressFill.color = barColorInProgress;
            if (rewardBgImage != null && rewardBgInProgress != null) rewardBgImage.sprite = rewardBgInProgress;
            rewardText.color = rewardColorInProgress;
        }
    }
}
