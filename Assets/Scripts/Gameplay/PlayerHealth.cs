using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Здоровье")]
    [SerializeField] private int heartCount = 3;
    [SerializeField] private int hitsPerHeart = 3;

    public int CurrentHealth { get; private set; }
    public int MaxHealth { get; private set; }
    public int HeartCount => heartCount;
    public int HitsPerHeart => hitsPerHeart;
    public int HeartsNeeded => (MaxHealth + hitsPerHeart - 1) / hitsPerHeart;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDeath;
    public event Action OnDamaged;

    private bool _isDead;
    private int _bonusHealth;

    void Awake()
    {
        MaxHealth = heartCount * hitsPerHeart + _bonusHealth;
        CurrentHealth = MaxHealth;
    }

    void Start()
    {
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void SetBonusMaxHealth(int bonus)
    {
        bonus = Mathf.Max(0, bonus);
        int diff = bonus - _bonusHealth;
        _bonusHealth = bonus;
        MaxHealth = heartCount * hitsPerHeart + _bonusHealth;

        if (diff > 0 && !_isDead) CurrentHealth += diff;
        CurrentHealth = Mathf.Min(CurrentHealth, MaxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (_isDead || amount <= 0) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        OnDamaged?.Invoke();
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        Debug.Log($"[PlayerHealth] HP: {CurrentHealth}/{MaxHealth}");

        if (CurrentHealth == 0)
        {
            _isDead = true;
            OnDeath?.Invoke();
            GameplayEvents.RaisePlayerDied();
            GameplayEvents.RaiseRunCompleted();
            Debug.Log("[PlayerHealth] Игрок погиб");
        }
    }

    public void Heal(int amount)
    {
        if (_isDead || amount <= 0) return;
        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void ResetHealth()
    {
        _isDead = false;
        CurrentHealth = MaxHealth;
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }
}
