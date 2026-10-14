using UnityEngine;

public class DailyRewardSystem : MonoBehaviour
{
    [SerializeField] private RetentionConfig config;

    public const int TOTAL_DAYS = 7;

    public int CurrentDay => GameDataManager.Instance.GetCurrentRewardDay();
    public bool CanClaim => GameDataManager.Instance.CanClaimDailyReward();

    public int GetCoinsForDay(int day)
    {
        if (config == null || config.dailyRewardCoins == null) return 100;
        int idx = Mathf.Clamp(day - 1, 0, config.dailyRewardCoins.Length - 1);
        return config.dailyRewardCoins[idx];
    }

    public int GetRerollsForDay(int day)
    {
        if (config == null || config.dailyRewardRerolls == null) return 0;
        if (day < 1 || day > config.dailyRewardRerolls.Length) return 0;
        return config.dailyRewardRerolls[day - 1];
    }

    public string GetRewardDescription(int day)
    {
        int coins = GetCoinsForDay(day);
        int rerolls = GetRerollsForDay(day);

        if (coins > 0 && rerolls > 0) return $"{coins} монет + {rerolls} реролл";
        if (rerolls > 0) return $"+{rerolls} реролл";
        if (coins > 0) return $"{coins} монет";
        return "—";
    }

    public void Claim()
    {
        if (!CanClaim)
        {
            Debug.Log("[DailyReward] Награда уже получена сегодня");
            return;
        }

        int day = CurrentDay;
        int coins = GetCoinsForDay(day);
        int rerolls = GetRerollsForDay(day);

        var gd = GameDataManager.Instance;
        if (gd == null) return;

        if (coins > 0) gd.AddCoins(coins);
        if (rerolls > 0) gd.AddRerolls(rerolls);

        gd.ClaimDailyReward(0);

        Debug.Log($"[DailyReward] День {day}: +{coins} монет, +{rerolls} рероллов");
    }

    public DayInfo[] GetSchedule()
    {
        var schedule = new DayInfo[TOTAL_DAYS];
        int current = CurrentDay;

        for (int i = 0; i < TOTAL_DAYS; i++)
        {
            int day = i + 1;
            schedule[i] = new DayInfo
            {
                day = day,
                coins = GetCoinsForDay(day),
                rerolls = GetRerollsForDay(day),
                isClaimed = day < current || (day == current && !CanClaim),
                isCurrent = day == current && CanClaim
            };
        }
        return schedule;
    }

    [System.Serializable]
    public struct DayInfo
    {
        public int day;
        public int coins;
        public int rerolls;
        public bool isClaimed;
        public bool isCurrent;
    }
}