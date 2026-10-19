using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DailyRewardWidget : MonoBehaviour
{
    [System.Serializable]
    public class DayUI
    {
        public Image cardImage;
        public TextMeshProUGUI dayLabel;
        public TextMeshProUGUI rewardLabel;
    }

    [Header("Система")]
    [SerializeField] private DailyRewardSystem dailySystem;

    [Header("Карточки дней (7 штук)")]
    [SerializeField] private DayUI[] days = new DayUI[7];

    [Header("Спрайты состояний")]
    [SerializeField] private Sprite spriteClaimed;
    [SerializeField] private Sprite spriteAvailable;
    [SerializeField] private Sprite spriteLocked;

    [Header("Цвета текста под цвет рамки")]
    [SerializeField] private Color colorClaimed = new Color(0.4f, 0.9f, 0.4f);
    [SerializeField] private Color colorAvailable = new Color(1f, 0.8f, 0.3f);
    [SerializeField] private Color colorLocked = new Color(0.6f, 0.6f, 0.6f);

    [Header("UI Элементы")]
    [SerializeField] private Button claimButton;
    [SerializeField] private TextMeshProUGUI claimLabel;
    [SerializeField] private TextMeshProUGUI hintText;

    private bool _isSubscribed = false;

    void Start()
    {
        Subscribe();
        Refresh();
    }

    void OnEnable()
    {
        if (GameDataManager.Instance != null)
        {
            Subscribe();
            Refresh();
        }
    }

    void OnDisable()
    {
        if (_isSubscribed && GameDataManager.Instance != null)
        {
            GameDataManager.Instance.OnDailyRewardChanged -= Refresh;
            _isSubscribed = false;
        }
    }

    private void Subscribe()
    {
        if (_isSubscribed || GameDataManager.Instance == null) return;
        GameDataManager.Instance.OnDailyRewardChanged += Refresh;
        _isSubscribed = true;
    }

    public void Refresh()
    {
        if (dailySystem == null || GameDataManager.Instance == null) return;

        var schedule = dailySystem.GetSchedule();

        for (int i = 0; i < days.Length && i < schedule.Length; i++)
        {
            var info = schedule[i];
            var ui = days[i];

            ui.dayLabel.text = $"ДЕНЬ {info.day}";

            string rewardText = "";
            if (info.coins > 0) rewardText += $"{info.coins} мон.";
            if (info.rerolls > 0) rewardText += (rewardText != "" ? " + " : "") + "+1 реролл";
            if (rewardText == "") rewardText = "БОНУС";

            ui.rewardLabel.text = rewardText;

            if (info.isClaimed)
            {
                ui.cardImage.sprite = spriteClaimed;
                ui.dayLabel.color = colorClaimed;
                ui.rewardLabel.color = colorClaimed;
            }
            else if (info.isCurrent)
            {
                ui.cardImage.sprite = spriteAvailable;
                ui.dayLabel.color = colorAvailable;
                ui.rewardLabel.color = colorAvailable;
            }
            else
            {
                ui.cardImage.sprite = spriteLocked;
                ui.dayLabel.color = colorLocked;
                ui.rewardLabel.color = colorLocked;
            }
        }

        bool canClaim = dailySystem.CanClaim;
        claimButton.interactable = canClaim;

        if (canClaim)
        {
            claimLabel.text = "ПОЛУЧИТЬ СЕЙЧАС";
            if (hintText != null) hintText.text = "Награда доступна!";
        }
        else
        {
            claimLabel.text = "УЖЕ ПОЛУЧЕНО";
            if (hintText != null) hintText.text = "Следующая награда — завтра. Не прерывай серию!";
        }
    }

    public void OnClaimPressed()
    {
        if (dailySystem == null) return;
        dailySystem.Claim();
        Refresh();
    }
}
