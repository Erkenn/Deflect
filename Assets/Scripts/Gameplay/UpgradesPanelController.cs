using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradesPanelController : MonoBehaviour
{
    [Serializable]
    public class Row
    {
        public TextMeshProUGUI title;
        public TextMeshProUGUI description;
        public TextMeshProUGUI level;

        public TextMeshProUGUI currentValue;
        public TextMeshProUGUI nextValue;

        // Вместо одной картинки теперь принимаем контейнер с полосочками
        public Transform progressSegmentsContainer;

        public TextMeshProUGUI price;
        public Button buyButton;

        [Header("Цвета полосочек")]
        public Color activeColor = new Color(1f, 0.8f, 0.2f); // Золотой/Желтый (заполненная)
        public Color inactiveColor = new Color(0.3f, 0.3f, 0.3f); // Темно-серый (пустая)
    }

    [SerializeField] private Row[] rows = new Row[5];

    void Start()
    {
        for (int i = 0; i < rows.Length; i++)
        {
            int index = i;
            if (rows[i].buyButton != null)
                rows[i].buyButton.onClick.AddListener(() => OnBuy(index));
        }
    }

    void OnEnable()
    {
        var gd = GameDataManager.Instance;
        if (gd == null) return;

        gd.OnCoinsChanged += OnCoins;
        gd.OnMetaUpgradeChanged += OnUpgrade;
        gd.OnDataLoaded += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        var gd = GameDataManager.Instance;
        if (gd == null) return;

        gd.OnCoinsChanged -= OnCoins;
        gd.OnMetaUpgradeChanged -= OnUpgrade;
        gd.OnDataLoaded -= Refresh;
    }

    private void OnCoins(int _) => Refresh();
    private void OnUpgrade(int _, int __) => Refresh();

    private void OnBuy(int index)
    {
        var gd = GameDataManager.Instance;
        if (gd != null) gd.UpgradeMeta(index);
    }

    public void Refresh()
    {
        var gd = GameDataManager.Instance;
        if (gd == null) return;

        for (int i = 0; i < rows.Length && i < gd.MetaUpgrades.Length; i++)
        {
            var row = rows[i];
            int lvl = gd.MetaUpgrades[i];
            int max = gd.GetMaxLevel(i);
            int price = gd.GetMetaPrice(i, lvl);

            // 1. Базовые тексты
            if (row.title != null) row.title.text = MetaUpgradeConfig.Titles[i];
            if (row.description != null) row.description.text = MetaUpgradeConfig.Descriptions[i];
            if (row.level != null) row.level.text = $"Ур. {lvl} / {max}";

            // 2. ОБНОВЛЯЕМ ПОЛОСОЧКИ (ШКАЛУ)
            if (row.progressSegmentsContainer != null)
            {
                // Проходимся по всем дочерним объектам (полосочкам)
                for (int s = 0; s < row.progressSegmentsContainer.childCount; s++)
                {
                    Image segmentImage = row.progressSegmentsContainer.GetChild(s).GetComponent<Image>();
                    if (segmentImage != null)
                    {
                        // Если индекс полосочки меньше текущего уровня — красим в активный цвет, иначе в неактивный
                        segmentImage.color = (s < lvl) ? row.activeColor : row.inactiveColor;
                    }
                }
            }

            // 3. Обновляем текущее и следующее значение
            string suffix = MetaUpgradeConfig.Suffixes[i];

            if (row.currentValue != null)
            {
                float val = MetaUpgradeConfig.GetValueForLevel(i, lvl);
                row.currentValue.text = val.ToString("0.00") + suffix;
            }

            // 4. Проверяем, прокачано ли по максимуму
            if (price < 0)
            {
                if (row.nextValue != null) row.nextValue.text = "MAX";
                if (row.price != null) row.price.text = "-";
                if (row.buyButton != null) row.buyButton.interactable = false;
            }
            else
            {
                if (row.nextValue != null)
                {
                    float nextVal = MetaUpgradeConfig.GetValueForLevel(i, lvl + 1);
                    row.nextValue.text = nextVal.ToString("0.00") + suffix;
                }
                if (row.price != null) row.price.text = price.ToString();
                if (row.buyButton != null) row.buyButton.interactable = gd.Coins >= price;
            }
        }
    }
}