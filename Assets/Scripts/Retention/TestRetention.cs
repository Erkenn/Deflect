using UnityEngine;

public class TestRetention : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) KillEnemy();
        if (Input.GetKeyDown(KeyCode.F2)) Parry();
        if (Input.GetKeyDown(KeyCode.F3)) SpendCoins();
        if (Input.GetKeyDown(KeyCode.F4)) BuySkin();
        if (Input.GetKeyDown(KeyCode.F5)) ShowState();
        if (Input.GetKeyDown(KeyCode.F6)) ClaimAll();
        if (Input.GetKeyDown(KeyCode.F7)) RoomNoDamage();
        if (Input.GetKeyDown(KeyCode.F8)) ResetSave();
    }

    void KillEnemy()
    {
        GameplayEvents.RaiseEnemyKilled(0);
        Debug.Log("[TEST] Убит враг");
    }

    void Parry()
    {
        GameplayEvents.RaiseSuccessfulParry();
        Debug.Log("[TEST] Парирование");
    }

    void SpendCoins()
    {
        GameDataManager.Instance.AddCoins(300);
        GameDataManager.Instance.TrySpendCoins(200);
        Debug.Log("[TEST] Потрачено 200 монет");
    }

    void BuySkin()
    {
        GameDataManager.Instance.AddCoins(1000);
        bool ok = GameDataManager.Instance.PurchaseSkin("test_skin", 500);
        Debug.Log($"[TEST] Покупка скина: {ok}");
    }

    void RoomNoDamage()
    {
        GameplayEvents.RaiseRoomNoDamageCleared();
        Debug.Log("[TEST] Комната без урона");
    }

    void ShowState()
    {
        var gd = GameDataManager.Instance;
        Debug.Log("=== СОСТОЯНИЕ ===");
        Debug.Log($"Coins={gd.Coins}, Rerolls={gd.Rerolls}");
        Debug.Log($"Daily: Day={gd.GetCurrentRewardDay()}, CanClaim={gd.CanClaimDailyReward()}, LastClaim={gd.LastRewardClaimDate}");
        Debug.Log("--- Missions ---");
        for (int i = 0; i < 3; i++)
            Debug.Log($"M{i}: progress={gd.MissionProgress[i]}, completed={gd.MissionCompleted[i]}, claimed={gd.MissionClaimed[i]}");
        Debug.Log("--- Achievements ---");
        for (int i = 0; i < 5; i++)
            Debug.Log($"A{i}: progress={gd.AchievementProgress[i]}, unlocked={gd.AchievementUnlocked[i]}, claimed={gd.AchievementClaimed[i]}");
    }

    void ClaimAll()
    {
        var missionSys = FindObjectOfType<MissionSystem>();
        var achSys = FindObjectOfType<AchievementSystem>();
        var dailySys = FindObjectOfType<DailyRewardSystem>();

        if (missionSys != null)
            for (int i = 0; i < 3; i++) missionSys.TryClaimReward(i);

        if (achSys != null)
            for (int i = 0; i < 5; i++) achSys.TryClaimReward(i);

        if (dailySys != null && dailySys.CanClaim)
            dailySys.Claim();

        Debug.Log("[TEST] Все награды забраны");
    }

    void ResetSave()
    {
        PlayerPrefs.DeleteKey("GameSave_v2");
        PlayerPrefs.Save();
        Debug.Log("[TEST] Сейв сброшен. Останови Play Mode и запусти снова.");
    }
}
