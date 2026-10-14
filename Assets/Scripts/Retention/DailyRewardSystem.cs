using UnityEngine;

public class DailyRewardSystem : MonoBehaviour
{
    [SerializeField] private RetentionConfig config;

    public int CurrentDay => GameDataManager.Instance.GetCurrentRewardDay();
    public bool CanClaim => GameDataManager.Instance.CanClaimDailyReward();

    public int GetRewardForDay(int day)
    {
        if (config == null || config.dailyRewardCoins == null) return 100;
        int idx = Mathf.Clamp(day - 1, 0, config.dailyRewardCoins.Length - 1);
        return config.dailyRewardCoins[idx];
    }

    public void Claim()
    {
        if (!CanClaim) return;
        int reward = GetRewardForDay(CurrentDay);
        GameDataManager.Instance.ClaimDailyReward(reward);
        Debug.Log($"[DailyReward] Получено {reward} монет за день {CurrentDay}");
    }
}
