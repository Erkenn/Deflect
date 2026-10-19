using System;
using System.Collections.Generic;
using UnityEngine;

public enum MissionType
{
    ParryCount,       // парирований
    RoomsCleared,     // зачищено комнат
    BossKilled,       // убито боссов
    EnemiesKilled,    // убито врагов
    CoinsSpent,       // монет потрачено
}

public enum AchievementType
{
    EnemiesKilled,    // всего убийств
    RoomNoDamage,     // комнат без урона
    ParryCount,       // всего парирований
    RoomsCleared,     // всего комнат
    CoinsCollected,   // всего монет собрано
    RunsCompleted,    // забегов завершено
    SkinPurchased,    // скинов приобретено
}

[Serializable]
public class MissionDefinition
{
    public string id;
    public string title;
    [TextArea] public string description;
    public MissionType type;
    public int target;
    public int rewardCoins;
}

[Serializable]
public class AchievementDefinition
{
    public string id;
    public string title;
    [TextArea] public string description;
    public AchievementType type;
    public int target;
    public int rewardCoins;
    public int rewardRerolls;
    public Sprite icon;
}

[CreateAssetMenu(fileName = "RetentionConfig", menuName = "Deflect/Retention Config")]
public class RetentionConfig : ScriptableObject
{
    public List<MissionDefinition> missions = new List<MissionDefinition>();
    public List<AchievementDefinition> achievements = new List<AchievementDefinition>();

    [Header("Daily Reward (монеты по дням 1..5)")]
    public int[] dailyRewardCoins = { 150, 0, 250, 300, 500, 400, 600 };
    public int[] dailyRewardRerolls = { 0, 1, 0, 1, 0, 0, 0 };
}
