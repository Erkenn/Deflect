using UnityEngine;

public class AchievementSystem : MonoBehaviour
{
    [SerializeField] private RetentionConfig config;

    public int GetTotalCount() => config.achievements.Count;

    public AchievementDefinition GetAchievement(int index)
    {
        if (config == null || index < 0 || index >= config.achievements.Count) return null;
        return config.achievements[index];
    }

    public bool TryClaimReward(int index)
    {
        var gd = GameDataManager.Instance;
        var ach = GetAchievement(index);
        if (ach == null || gd == null) return false;
        if (!gd.AchievementUnlocked[index] || gd.AchievementClaimed[index]) return false;

        if (ach.rewardCoins > 0) gd.AddCoins(ach.rewardCoins);
        if (ach.rewardRerolls > 0) gd.AddRerolls(ach.rewardRerolls);

        gd.SetAchievementClaimed(index, true);
        Debug.Log($"[Achievement] «{ach.title}»: +{ach.rewardCoins} монет, +{ach.rewardRerolls} рероллов");
        return true;
    }
}
