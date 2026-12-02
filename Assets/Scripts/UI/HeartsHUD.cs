using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeartsHUD : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;
    [SerializeField] private List<Image> heartImages = new List<Image>();

    private bool _subscribed;

    void OnEnable() => Subscribe();
    void OnDisable() => Unsubscribe();

    private void Subscribe()
    {
        if (_subscribed || playerHealth == null) return;
        playerHealth.OnHealthChanged += UpdateHearts;
        UpdateHearts(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        _subscribed = true;
    }

    private void Unsubscribe()
    {
        if (!_subscribed) return;
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= UpdateHearts;
        _subscribed = false;
    }

    private void UpdateHearts(int current, int max)
    {
        int hitsPerHeart = playerHealth.HitsPerHeart;
        int fullHearts = (current + hitsPerHeart - 1) / hitsPerHeart;
        int totalHearts = (max + hitsPerHeart - 1) / hitsPerHeart;

        for (int i = 0; i < heartImages.Count; i++)
        {
            if (heartImages[i] == null) continue;

            heartImages[i].gameObject.SetActive(i < totalHearts);

            bool isFull = i < fullHearts;
            heartImages[i].sprite = isFull ? fullHeartSprite : emptyHeartSprite;
            heartImages[i].color = isFull ? Color.white : new Color(1, 1, 1, 0.3f);
        }
    }
}
