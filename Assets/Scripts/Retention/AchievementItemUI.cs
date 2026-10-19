using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AchievementItemUI : MonoBehaviour
{
    [Header("Иконка (Слева)")]
    [SerializeField] private Image iconFrameImage;
    [SerializeField] private Image iconGraphicImage;

    [Header("Тексты")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descText;
    [SerializeField] private TextMeshProUGUI rewardTopText;

    [Header("Фоны карточки (Спрайты)")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite bgCompleted;
    [SerializeField] private Sprite bgInProgress;
    [SerializeField] private Sprite bgLocked;

    [Header("Цвета рамки иконки")]
    [SerializeField] private Color frameColorCompleted = new Color(0.2f, 0.8f, 0.2f);
    [SerializeField] private Color frameColorNormal = new Color(0.3f, 0.3f, 0.3f);

    [Header("Статус (Вместо кнопки)")]
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("Состояние В ПРОЦЕССЕ")]
    [SerializeField] private GameObject progressGroup;
    [SerializeField] private Image progressFill;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI rewardBottomText;

    public void Bind(int index, AchievementDefinition def, GameDataManager gd)
    {
        titleText.text = def.title;
        descText.text = def.description;
        rewardTopText.text = $"+{FormatNumber(def.rewardCoins)} XP";

        int current = gd.AchievementProgress[index];
        int target = def.target;
        bool isCompleted = gd.AchievementUnlocked[index];
        bool isBinary = (target <= 1);

        if (iconFrameImage != null)
            iconFrameImage.color = isCompleted ? frameColorCompleted : frameColorNormal;

        if (isCompleted)
        {
            backgroundImage.sprite = bgCompleted;
            if (progressGroup != null) progressGroup.SetActive(false);

            if (iconGraphicImage != null)
            {
                if (def.icon != null) { iconGraphicImage.sprite = def.icon; iconGraphicImage.gameObject.SetActive(true); }
                else iconGraphicImage.gameObject.SetActive(false);
            }

            if (statusText != null)
            {
                statusText.gameObject.SetActive(true);
                statusText.text = "ВЫПОЛНЕНО";
                statusText.color = new Color(0.4f, 0.9f, 0.4f);
            }
        }
        else if (!isBinary)
        {
            backgroundImage.sprite = bgInProgress;
            if (statusText != null) statusText.gameObject.SetActive(false);
            if (progressGroup != null) progressGroup.SetActive(true);

            if (iconGraphicImage != null)
            {
                if (def.icon != null) { iconGraphicImage.sprite = def.icon; iconGraphicImage.gameObject.SetActive(true); }
                else iconGraphicImage.gameObject.SetActive(false);
            }

            float progressPercent = target > 0 ? (float)current / target : 0f;
            progressFill.fillAmount = progressPercent;

            progressText.text = $"{FormatNumber(current)}/{FormatNumber(target)}";
            rewardBottomText.text = $"Награда: +{FormatNumber(def.rewardCoins)} XP";
        }
        else
        {
            backgroundImage.sprite = bgLocked;
            if (progressGroup != null) progressGroup.SetActive(false);

            if (iconGraphicImage != null) iconGraphicImage.gameObject.SetActive(false);

            if (statusText != null)
            {
                statusText.gameObject.SetActive(true);
                statusText.text = "ЗАПЕРТО 🔒";
                statusText.color = Color.gray;
            }
        }
    }

    private string FormatNumber(int num)
    {
        if (num >= 1000000) return (num / 1000000f).ToString("0.#") + "M";
        if (num >= 1000) return (num / 1000f).ToString("0.#") + "k";
        return num.ToString();
    }
}
