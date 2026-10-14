using UnityEngine;

public class MissionSystem : MonoBehaviour
{
    [SerializeField] private RetentionConfig config;

    public MissionDefinition GetMission(int index)
    {
        if (config == null || index < 0 || index >= config.missions.Count) return null;
        return config.missions[index];
    }

    public bool TryClaimReward(int index)
    {
        var gd = GameDataManager.Instance;
        var mission = GetMission(index);
        if (mission == null || gd == null) return false;
        if (!gd.MissionCompleted[index] || gd.MissionClaimed[index]) return false;

        gd.AddCoins(mission.rewardCoins);
        gd.SetMissionClaimed(index, true);
        Debug.Log($"[Mission] Награда {mission.rewardCoins} за «{mission.title}»");
        return true;
    }

    public void RefreshIfNewDay()
    {
        GameDataManager.Instance?.RefreshMissionsIfNewDay();
    }
}
