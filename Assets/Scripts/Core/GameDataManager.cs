using System;
using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }

    public int Coins { get; private set; }
    public int Rerolls { get; private set; }

    public int[] MetaUpgrades { get; private set; } = new int[5];
    public List<string> PurchasedSkins { get; private set; } = new List<string> { "default" };
    public string CurrentSkinId { get; private set; } = "default";
    public int NewGamePlusLevel { get; private set; }
    public bool TutorialCompleted { get; private set; }

    public int DailyRewardDay { get; private set; } = 1;
    public string LastRewardClaimDate { get; private set; } = "";

    public int[] MissionProgress { get; private set; } = new int[3];
    public bool[] MissionCompleted { get; private set; } = new bool[3];
    public bool[] MissionClaimed { get; private set; } = new bool[3];
    public string LastMissionRefreshDate { get; private set; } = "";

    public int[] AchievementProgress { get; private set; } = new int[5];
    public bool[] AchievementUnlocked { get; private set; } = new bool[5];
    public bool[] AchievementClaimed { get; private set; } = new bool[5];

    public event Action<int> OnCoinsChanged;
    public event Action<int> OnRerollsChanged;
    public event Action<int, int> OnMetaUpgradeChanged;
    public event Action OnDailyRewardChanged;
    public event Action OnMissionsChanged;
    public event Action OnAchievementsChanged;
    public event Action OnDataLoaded;

    public bool IsReady { get; private set; }

    private static readonly int[][] META_PRICES =
    {
        new[] { 250, 400, 600, 900, 1300, 1900 },
        new[] { 300, 500, 700, 1100, 1600 },
        new[] { 400, 600, 900, 1400, 2100 },
        new[] { 500, 800, 1200, 1700, 2500 },
        new[] { 400, 600, 900, 1400, 2100 },
    };

    private const string SAVE_KEY = "GameSave_v2";
    private const float SAVE_DEBOUNCE = 3f;
    private bool _dirty;
    private float _saveTimer;

    private const float CLOUD_SAVE_INTERVAL = 5f;
    private int _revision;
    private string _ownerId = "";
    private bool _cloudSyncEnabled;
    private string _pendingCloudJson;
    private float _cloudCooldown;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
        ConnectCloud();

        Application.focusChanged += OnFocusChanged;
        Application.quitting += SaveNow;
    }

    void OnDestroy()
    {
        Application.focusChanged -= OnFocusChanged;
        Application.quitting -= SaveNow;
        if (YandexSDK.Instance != null) YandexSDK.Instance.CloudStateChanged -= OnCloudStateChanged;
    }

    void Update()
    {
        if (_dirty)
        {
            _saveTimer -= Time.unscaledDeltaTime;
            if (_saveTimer <= 0f) ForceSave();
        }

        if (_cloudCooldown > 0f) _cloudCooldown -= Time.unscaledDeltaTime;
        if (_pendingCloudJson != null && _cloudCooldown <= 0f) FlushCloud();
    }

    private void OnFocusChanged(bool focused) { if (!focused) SaveNow(); }

    private void SaveNow()
    {
        ForceSave();
        FlushCloud();
    }

    public void CompleteTutorial()
    {
        if (TutorialCompleted) return;
        TutorialCompleted = true;
        MarkDirty();
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;
        Coins += amount;
        OnCoinsChanged?.Invoke(Coins);
        GameplayEvents.RaiseCoinsCollected(amount);
        MarkDirty();
    }
    //ВРЕМЕННО!!!!!
    [ContextMenu("Добавить 1000 монет (Тест)")]
    public void DebugAddCoins()
    {
        AddCoins(1000);
        Debug.Log("Тестовые монеты добавлены! Текущий баланс: " + Coins);
    }

    public bool TrySpendCoins(int amount)
    {
        if (amount < 0 || Coins < amount) return false;
        Coins -= amount;
        OnCoinsChanged?.Invoke(Coins);
        GameplayEvents.RaiseCoinsSpent(amount);
        MarkDirty();
        return true;
    }

    public void AddRerolls(int amount)
    {
        if (amount <= 0) return;
        Rerolls += amount;
        OnRerollsChanged?.Invoke(Rerolls);
        MarkDirty();
    }

    public bool TrySpendReroll()
    {
        if (Rerolls <= 0) return false;
        Rerolls--;
        OnRerollsChanged?.Invoke(Rerolls);
        MarkDirty();
        return true;
    }

    public bool IsSkinPurchased(string skinId) => PurchasedSkins.Contains(skinId);

    public bool PurchaseSkin(string skinId, int price)
    {
        if (IsSkinPurchased(skinId)) return false;
        if (!TrySpendCoins(price)) return false;
        PurchasedSkins.Add(skinId);
        GameplayEvents.RaiseSkinPurchased();
        MarkDirty();
        return true;
    }

    public void SetCurrentSkin(string skinId)
    {
        if (!IsSkinPurchased(skinId)) return;
        CurrentSkinId = skinId;
        MarkDirty();
    }

    public int GetMaxLevel(int index)
    {
        if (index < 0 || index >= META_PRICES.Length) return 0;
        return META_PRICES[index].Length;
    }

    public int GetMetaPrice(int index, int currentLevel)
    {
        if (index < 0 || index >= META_PRICES.Length) return -1;
        if (currentLevel < 0 || currentLevel >= META_PRICES[index].Length) return -1;
        return META_PRICES[index][currentLevel];
    }

    public bool UpgradeMeta(int index)
    {
        if (index < 0 || index >= MetaUpgrades.Length) return false;
        int price = GetMetaPrice(index, MetaUpgrades[index]);
        if (price < 0 || !TrySpendCoins(price)) return false;
        MetaUpgrades[index]++;
        OnMetaUpgradeChanged?.Invoke(index, MetaUpgrades[index]);
        MarkDirty();
        return true;
    }

    public bool CanClaimDailyReward() => LastRewardClaimDate != Today();

    public int GetCurrentRewardDay()
    {
        if (string.IsNullOrEmpty(LastRewardClaimDate)) return 1;
        DateTime last;
        if (!DateTime.TryParse(LastRewardClaimDate, out last)) return 1;

        int daysDiff = (DateTime.UtcNow.Date - last.Date).Days;
        if (daysDiff == 1) return DailyRewardDay >= 7 ? 1 : DailyRewardDay + 1;
        if (daysDiff > 1) return 1;
        return DailyRewardDay;
    }

    public void ClaimDailyReward(int coinsReward)
    {
        if (!CanClaimDailyReward()) return;
        DailyRewardDay = GetCurrentRewardDay();
        LastRewardClaimDate = Today();
        AddCoins(coinsReward);
        OnDailyRewardChanged?.Invoke();
        MarkDirty();
    }

    public void SetMissionProgress(int index, int progress)
    {
        if (index < 0 || index >= MissionProgress.Length) return;
        MissionProgress[index] = Mathf.Max(0, progress);
        OnMissionsChanged?.Invoke();
        MarkDirty();
    }

    public void SetMissionCompleted(int index, bool completed)
    {
        if (index < 0 || index >= MissionCompleted.Length) return;
        MissionCompleted[index] = completed;
        OnMissionsChanged?.Invoke();
        MarkDirty();
    }

    public void SetMissionClaimed(int index, bool claimed)
    {
        if (index < 0 || index >= MissionClaimed.Length) return;
        MissionClaimed[index] = claimed;
        OnMissionsChanged?.Invoke();
        MarkDirty();
    }

    public void RefreshMissionsIfNewDay()
    {
        if (LastMissionRefreshDate == Today()) return;
        MissionProgress = new int[3];
        MissionCompleted = new bool[3];
        MissionClaimed = new bool[3];
        LastMissionRefreshDate = Today();
        OnMissionsChanged?.Invoke();
        MarkDirty();
    }

    public void SetAchievementProgress(int index, int progress)
    {
        if (index < 0 || index >= AchievementProgress.Length) return;
        AchievementProgress[index] = Mathf.Max(0, progress);
        OnAchievementsChanged?.Invoke();
        MarkDirty();
    }

    public void SetAchievementUnlocked(int index, bool unlocked)
    {
        if (index < 0 || index >= AchievementUnlocked.Length) return;
        AchievementUnlocked[index] = unlocked;
        OnAchievementsChanged?.Invoke();
        MarkDirty();
    }

    public void SetAchievementClaimed(int index, bool claimed)
    {
        if (index < 0 || index >= AchievementClaimed.Length) return;
        AchievementClaimed[index] = claimed;
        OnAchievementsChanged?.Invoke();
        MarkDirty();
    }

    private static string Today() => DateTime.UtcNow.ToString("yyyy-MM-dd");

    private void MarkDirty() { _dirty = true; _saveTimer = SAVE_DEBOUNCE; }

    public void ForceSave()
    {
        if (!_dirty) return;
        _dirty = false;
        _revision++;

        string json = WriteLocal();
        if (_cloudSyncEnabled) _pendingCloudJson = json;
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY)) return;
        var data = ParseSave(PlayerPrefs.GetString(SAVE_KEY));
        if (data == null) return;

        ApplySaveData(data);
        _revision = data.rev;
        _ownerId = data.owner ?? "";
    }

    private string WriteLocal()
    {
        string json = JsonUtility.ToJson(BuildSaveData());
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
        return json;
    }

    private SaveData BuildSaveData()
    {
        return new SaveData
        {
            rev = _revision,
            owner = _ownerId,
            coins = Coins,
            rerolls = Rerolls,
            meta = MetaUpgrades,
            skins = PurchasedSkins.ToArray(),
            skin = CurrentSkinId,
            ng = NewGamePlusLevel,
            tutorialDone = TutorialCompleted,
            dailyRewardDay = DailyRewardDay,
            lastRewardClaim = LastRewardClaimDate,
            missionProgress = MissionProgress,
            missionCompleted = MissionCompleted,
            missionClaimed = MissionClaimed,
            lastMissionRefresh = LastMissionRefreshDate,
            achProgress = AchievementProgress,
            achUnlocked = AchievementUnlocked,
            achClaimed = AchievementClaimed
        };
    }

    private static SaveData ParseSave(string json)
    {
        if (string.IsNullOrEmpty(json)) return null;
        try
        {
            return JsonUtility.FromJson<SaveData>(json);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Save corrupted, resetting: {e.Message}");
            return null;
        }
    }

    private void ApplySaveData(SaveData data)
    {
        Coins = data.coins;
        Rerolls = data.rerolls;
        if (data.meta != null && data.meta.Length == MetaUpgrades.Length)
        {
            Array.Copy(data.meta, MetaUpgrades, MetaUpgrades.Length);
            for (int i = 0; i < MetaUpgrades.Length; i++)
                MetaUpgrades[i] = Mathf.Clamp(MetaUpgrades[i], 0, GetMaxLevel(i));
        }
        if (data.skins != null) PurchasedSkins = new List<string>(data.skins);
        CurrentSkinId = string.IsNullOrEmpty(data.skin) ? "default" : data.skin;
        NewGamePlusLevel = data.ng;
        TutorialCompleted = data.tutorialDone;

        DailyRewardDay = Mathf.Max(1, data.dailyRewardDay);
        LastRewardClaimDate = data.lastRewardClaim ?? "";

        if (data.missionProgress != null && data.missionProgress.Length == 3)
            MissionProgress = data.missionProgress;
        if (data.missionCompleted != null && data.missionCompleted.Length == 3)
            MissionCompleted = data.missionCompleted;
        if (data.missionClaimed != null && data.missionClaimed.Length == 3)
            MissionClaimed = data.missionClaimed;
        LastMissionRefreshDate = data.lastMissionRefresh ?? "";

        if (data.achProgress != null && data.achProgress.Length == 5)
            AchievementProgress = data.achProgress;
        if (data.achUnlocked != null && data.achUnlocked.Length == 5)
            AchievementUnlocked = data.achUnlocked;
        if (data.achClaimed != null && data.achClaimed.Length == 5)
            AchievementClaimed = data.achClaimed;
    }

    private void RaiseAllChanged()
    {
        OnCoinsChanged?.Invoke(Coins);
        OnRerollsChanged?.Invoke(Rerolls);
        for (int i = 0; i < MetaUpgrades.Length; i++)
            OnMetaUpgradeChanged?.Invoke(i, MetaUpgrades[i]);
        OnDailyRewardChanged?.Invoke();
        OnMissionsChanged?.Invoke();
        OnAchievementsChanged?.Invoke();
    }

    private void ConnectCloud()
    {
        var sdk = YandexSDK.Instance;
        if (sdk == null) { MarkReady(); return; }

        sdk.CloudStateChanged += OnCloudStateChanged;
        if (sdk.IsCloudResolved) OnCloudStateChanged();
    }

    private void OnCloudStateChanged()
    {
        var sdk = YandexSDK.Instance;

        _cloudSyncEnabled = false;
        _pendingCloudJson = null;

        if (!sdk.HasCloud)
        {
            MarkReady();
            return;
        }

        ForceSave();

        var cloud = ParseSave(sdk.CloudSave);
        bool keepLocal = cloud == null || (_ownerId == sdk.PlayerId && _revision > cloud.rev);

        _ownerId = sdk.PlayerId;
        _cloudSyncEnabled = true;

        if (keepLocal)
        {
            _pendingCloudJson = WriteLocal();
            FlushCloud();
        }
        else
        {
            ApplySaveData(cloud);
            _revision = cloud.rev;
            _dirty = false;
            WriteLocal();
            RaiseAllChanged();
        }

        MarkReady();
    }

    private void FlushCloud()
    {
        if (_pendingCloudJson == null) return;
        if (_cloudSyncEnabled && YandexSDK.Instance != null)
            YandexSDK.Instance.SaveToCloud(_pendingCloudJson, true);
        _pendingCloudJson = null;
        _cloudCooldown = CLOUD_SAVE_INTERVAL;
    }

    private void MarkReady()
    {
        IsReady = true;
        OnDataLoaded?.Invoke();
    }

    [Serializable]
    private class SaveData
    {
        public int rev;
        public string owner;

        public int coins;
        public int rerolls;
        public int[] meta;
        public string[] skins;
        public string skin;
        public int ng;
        public bool tutorialDone;

        public int dailyRewardDay;
        public string lastRewardClaim;
        public int[] missionProgress;
        public bool[] missionCompleted;
        public bool[] missionClaimed;
        public string lastMissionRefresh;
        public int[] achProgress;
        public bool[] achUnlocked;
        public bool[] achClaimed;
    }
}
