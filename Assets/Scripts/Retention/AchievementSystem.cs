using UnityEngine;

public class AchievementSystem : MonoBehaviour
{
    [SerializeField] private RetentionConfig config;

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

        gd.AddCoins(ach.rewardCoins);
        gd.SetAchievementClaimed(index, true);
        Debug.Log($"[Achievement] Награда {ach.rewardCoins} за «{ach.title}»");
        return true;
    }
}
