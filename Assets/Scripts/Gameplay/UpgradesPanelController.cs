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
        public TextMeshProUGUI price;
        public Button buyButton;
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

            if (row.title != null) row.title.text = MetaUpgradeConfig.Titles[i];
            if (row.description != null) row.description.text = MetaUpgradeConfig.Descriptions[i];
            if (row.level != null) row.level.text = $"{lvl}/{max}";

            if (price < 0)
            {
                if (row.price != null) row.price.text = "МАКС";
                if (row.buyButton != null) row.buyButton.interactable = false;
            }
            else
            {
                if (row.price != null) row.price.text = price.ToString();
                if (row.buyButton != null) row.buyButton.interactable = gd.Coins >= price;
            }
        }
    }
}
