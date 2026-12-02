using UnityEngine;

public class GameplayTracker : MonoBehaviour
{
    public static GameplayTracker Instance { get; private set; }

    [SerializeField] private RetentionConfig config;

    private int _runParries;
    private int _runRoomsCleared;
    private int _runBossKilled;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        GameplayEvents.SuccessfulParry += OnParry;
        GameplayEvents.RoomCleared += OnRoomCleared;
        GameplayEvents.BossKilled += OnBossKilled;
        GameplayEvents.EnemyKilled += OnEnemyKilled;
        GameplayEvents.CoinsCollected += OnCoinsCollected;
        GameplayEvents.CoinsSpent += OnCoinsSpent;
        GameplayEvents.RoomNoDamageCleared += OnRoomNoDamage;
        GameplayEvents.SkinPurchased += OnSkinPurchased;
        GameplayEvents.RunCompleted += OnRunCompleted;
    }

    void OnDestroy()
    {
        GameplayEvents.SuccessfulParry -= OnParry;
        GameplayEvents.RoomCleared -= OnRoomCleared;
        GameplayEvents.BossKilled -= OnBossKilled;
        GameplayEvents.EnemyKilled -= OnEnemyKilled;
        GameplayEvents.CoinsCollected -= OnCoinsCollected;
        GameplayEvents.CoinsSpent -= OnCoinsSpent;
        GameplayEvents.RoomNoDamageCleared -= OnRoomNoDamage;
        GameplayEvents.SkinPurchased -= OnSkinPurchased;
        GameplayEvents.RunCompleted -= OnRunCompleted;
    }

    public void ResetRunStats()
    {
        _runParries = 0;
        _runRoomsCleared = 0;
        _runBossKilled = 0;
    }

    private void OnParry()
    {
        _runParries++;
        UpdateMissions(MissionType.ParryCount, 1);
        UpdateAchievements(AchievementType.ParryCount, 1);
    }

    private void OnRoomCleared(int level)
    {
        _runRoomsCleared++;
        UpdateMissions(MissionType.RoomsCleared, 1);
        UpdateAchievements(AchievementType.RoomsCleared, 1);
    }

    private void OnBossKilled()
    {
        _runBossKilled++;
        UpdateMissions(MissionType.BossKilled, 1);
    }


    private void OnEnemyKilled(int type)
    {
        UpdateMissions(MissionType.EnemiesKilled, 1);
        UpdateAchievements(AchievementType.EnemiesKilled, 1);
    }

    private void OnCoinsCollected(int amount)
    {
        UpdateAchievements(AchievementType.CoinsCollected, amount);
    }

    private void OnCoinsSpent(int amount)
    {
        UpdateMissions(MissionType.CoinsSpent, amount);
    }

    private void OnRoomNoDamage()
    {
        UpdateAchievements(AchievementType.RoomNoDamage, 1);
    }

    private void OnSkinPurchased()
    {
        UpdateAchievements(AchievementType.SkinPurchased, 1);
    }

    private void OnRunCompleted()
    {
        UpdateAchievements(AchievementType.RunsCompleted, 1);
    }

    private void UpdateMissions(MissionType type, int delta)
    {
        if (config == null || GameDataManager.Instance == null) return;
        var gd = GameDataManager.Instance;

        for (int i = 0; i < config.missions.Count && i < 3; i++)
        {
            var m = config.missions[i];
            if (m.type != type) continue;

            if (gd.MissionCompleted[i]) continue;

            int newProgress = gd.MissionProgress[i] + delta;
            if (newProgress > m.target) newProgress = m.target;

            gd.SetMissionProgress(i, newProgress);

            if (newProgress >= m.target)
            {
                gd.SetMissionCompleted(i, true);

                gd.AddCoins(m.rewardCoins);

                gd.SetMissionClaimed(i, true);

                Debug.Log($"[MissionTracker] Миссия «{m.title}» выполнена! Автоматически начислено: +{m.rewardCoins} монет.");
            }
        }
    }

    private void UpdateAchievements(AchievementType type, int delta)
    {
        if (config == null || GameDataManager.Instance == null) return;
        var gd = GameDataManager.Instance;

        for (int i = 0; i < config.achievements.Count && i < 5; i++)
        {
            var a = config.achievements[i];
            if (a.type != type) continue;
            if (gd.AchievementUnlocked[i]) continue;

            int newProgress = gd.AchievementProgress[i] + delta;
            if (newProgress > a.target) newProgress = a.target;
            gd.SetAchievementProgress(i, newProgress);

            if (newProgress >= a.target)
                gd.SetAchievementUnlocked(i, true);
        }
    }
}
