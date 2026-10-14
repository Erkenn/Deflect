using System;
using System.Collections.Generic;
using UnityEngine;

public enum MissionType
{
    ParryCount,       // парирований
    RoomsCleared,     // зачищено комнат
    BossKilled,       // убито боссов
    EnemiesKilled,    // убито врагов
}

public enum AchievementType
{
    EnemiesKilled,    // всего убийств
    ParryCount,       // всего парирований
    RoomsCleared,     // всего комнат
    CoinsCollected,   // всего монет собрано
    RunsCompleted,    // забегов завершено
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
}

[CreateAssetMenu(fileName = "RetentionConfig", menuName = "Deflect/Retention Config")]
public class RetentionConfig : ScriptableObject
{
    public List<MissionDefinition> missions = new List<MissionDefinition>();
    public List<AchievementDefinition> achievements = new List<AchievementDefinition>();

    [Header("Daily Reward (монеты по дням 1..5)")]
    public int[] dailyRewardCoins = { 150, 0, 250, 300, 500 };
}
