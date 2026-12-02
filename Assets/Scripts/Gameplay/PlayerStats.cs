using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerStats : MonoBehaviour
{
    public float MoveSpeedMult { get; private set; } = 1f;
    public float DamageMult { get; private set; } = 1f;
    public float FinisherMult { get; private set; } = 1f;
    public float AttackSpeedMult { get; private set; } = 1f;
    public float ParryCooldownMult { get; private set; } = 1f;
    public float DodgeCooldownMult { get; private set; } = 1f;
    public float CoinMult { get; private set; } = 1f;
    public float ReactionWindowBonus { get; private set; }
    public int HealOnParry { get; private set; }
    public int HealOnRoomClear { get; private set; }

    private readonly int[] _stacks = new int[TalentLibrary.Count];
    private PlayerHealth _health;

    void Awake() => _health = GetComponent<PlayerHealth>();
    void Start() => Recalculate();
    void OnEnable() => GameplayEvents.SuccessfulParry += OnParry;
    void OnDisable() => GameplayEvents.SuccessfulParry -= OnParry;

    public int GetStacks(TalentId id) => _stacks[(int)id];
    public bool CanTake(TalentId id) => _stacks[(int)id] < TalentLibrary.Get(id).maxStacks;

    public void AddTalent(TalentId id)
    {
        if (!CanTake(id)) return;
        _stacks[(int)id]++;
        Recalculate();
    }

    public void OnRoomCleared()
    {
        if (HealOnRoomClear > 0) _health.Heal(HealOnRoomClear);
    }

    private void OnParry()
    {
        if (HealOnParry > 0) _health.Heal(HealOnParry);
    }

    private void Recalculate()
    {
        int S(TalentId t) => _stacks[(int)t];

        float hp = MetaUpgradeConfig.Bonus(MetaUpgradeConfig.Health) + S(TalentId.Toughness) * 2;
        _health.SetBonusMaxHealth(Mathf.RoundToInt(hp));

        DamageMult = 1f + MetaUpgradeConfig.Bonus(MetaUpgradeConfig.Damage) + S(TalentId.SharpBlade) * 0.08f;
        FinisherMult = 1f + S(TalentId.Crusher) * 0.30f;
        AttackSpeedMult = 1f + S(TalentId.QuickHands) * 0.08f;
        MoveSpeedMult = 1f + MetaUpgradeConfig.Bonus(MetaUpgradeConfig.MoveSpeed) + S(TalentId.LightFeet) * 0.05f;

        ParryCooldownMult = Mathf.Max(0.4f, 1f - S(TalentId.ParryMaster) * 0.15f);
        DodgeCooldownMult = Mathf.Max(0.4f, 1f - S(TalentId.Shadow) * 0.15f);
        ReactionWindowBonus = MetaUpgradeConfig.Bonus(MetaUpgradeConfig.Reaction);

        CoinMult = 1f + MetaUpgradeConfig.Bonus(MetaUpgradeConfig.Coins) + S(TalentId.Greed) * 0.10f;
        HealOnParry = S(TalentId.ParryTrophy);
        HealOnRoomClear = S(TalentId.Respite) * 2;
    }
}
