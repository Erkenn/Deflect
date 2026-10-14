using TMPro;
using UnityEngine;

public class CoinsDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinsText;

    private int _lastCoins = -1;
    private bool _subscribed;

    void OnEnable() => Subscribe();
    void OnDisable() => Unsubscribe();

    private void Subscribe()
    {
        if (_subscribed || coinsText == null) return;
        if (GameDataManager.Instance == null) return;

        GameDataManager.Instance.OnCoinsChanged += UpdateCoins;
        UpdateCoins(GameDataManager.Instance.Coins);
        _subscribed = true;
    }

    private void Unsubscribe()
    {
        if (!_subscribed) return;
        if (GameDataManager.Instance != null)
            GameDataManager.Instance.OnCoinsChanged -= UpdateCoins;
        _subscribed = false;
    }

    private void UpdateCoins(int amount)
    {
        if (amount == _lastCoins) return;
        _lastCoins = amount;
        coinsText.text = FormatNumber(amount);
    }

    private static string FormatNumber(int n)
    {
        if (n < 1000) return n.ToString();
        if (n < 1_000_000) return (n / 1000f).ToString("0.#") + "K";
        return (n / 1_000_000f).ToString("0.#") + "M";
    }
}