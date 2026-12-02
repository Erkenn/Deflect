using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RoomManager : MonoBehaviour
{
    [Header("Настройки комнат")]
    [SerializeField] private int roomLevel = 1;
    [SerializeField] private int roomsPerRun = 5;
    [SerializeField] private int enemiesInFirstRoom = 2;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private List<Transform> spawnPoints;
    [SerializeField] private Transform playerStartPoint;

    [Header("Награды")]
    [SerializeField] private int coinsPerKillBase = 10;
    [SerializeField] private int coinsPerKillPerLevel = 2;
    [SerializeField] private int roomClearBase = 20;
    [SerializeField] private int roomClearPerLevel = 10;

    [Header("UI")]
    [SerializeField] private TalentManager talentManager;
    [SerializeField] private GameObject roomClearedBanner;
    [SerializeField] private TextMeshProUGUI roomClearedText;
    [SerializeField] private TextMeshProUGUI roomLevelText;
    [SerializeField] private float bannerTime = 1.5f;
    [SerializeField] private TMP_FontAsset placeholderFont;

    private readonly List<EnemyController> _aliveEnemies = new List<EnemyController>();
    private bool _roomStarted;
    private bool _bossRoom;
    private bool _playerTookDamage;
    private Transform _player;
    private PlayerHealth _playerHealth;
    private PlayerStats _stats;

    private float CoinMult => _stats != null ? _stats.CoinMult : 1f;

    public void StartRoom(Transform player)
    {
        if (_roomStarted) return;
        _roomStarted = true;

        _player = player;
        _stats = player.GetComponent<PlayerStats>();

        if (_playerHealth != null) _playerHealth.OnDamaged -= OnPlayerDamaged;
        _playerHealth = player.GetComponent<PlayerHealth>();
        if (_playerHealth != null) _playerHealth.OnDamaged += OnPlayerDamaged;

        if (roomClearedBanner != null) roomClearedBanner.SetActive(false);
        BeginRoom();
    }

    void OnDestroy()
    {
        if (_playerHealth != null) _playerHealth.OnDamaged -= OnPlayerDamaged;
    }

    private void OnPlayerDamaged() => _playerTookDamage = true;

    private void BeginRoom()
    {
        _playerTookDamage = false;
        _aliveEnemies.Clear();
        _bossRoom = bossPrefab != null && roomLevel >= roomsPerRun;

        int count = _bossRoom ? 1 : Mathf.Min(spawnPoints.Count, enemiesInFirstRoom + roomLevel - 1);
        GameObject prefab = _bossRoom ? bossPrefab : enemyPrefab;

        for (int i = 0; i < count; i++)
        {
            var enemy = SpawnEnemy(prefab, spawnPoints[i].position);
            if (enemy != null) _aliveEnemies.Add(enemy);
        }

        if (roomLevelText != null) roomLevelText.text = $"Комната {roomLevel}/{roomsPerRun}";
        Debug.Log($"[RoomManager] Комната {roomLevel}: заспавнено {_aliveEnemies.Count} врагов");

        if (_aliveEnemies.Count == 0) ClearRoom();
    }

    private EnemyController SpawnEnemy(GameObject prefab, Vector3 pos)
    {
        if (prefab == null)
        {
            Debug.LogError("Префаб врага не назначен в RoomManager!");
            return null;
        }

        var go = Instantiate(prefab, pos, Quaternion.identity);
        var controller = go.GetComponent<EnemyController>();
        if (controller == null)
        {
            Debug.LogError("У префаба нет EnemyController!");
            Destroy(go);
            return null;
        }

        controller.SetPlayer(_player);
        controller.SetEnemyType(EnemyController.EnemyType.Passive);
        controller.SetLevel(roomLevel);
        controller.OnDeath += HandleEnemyDeath;
        return controller;
    }

    private void HandleEnemyDeath(EnemyController enemy)
    {
        enemy.OnDeath -= HandleEnemyDeath;
        _aliveEnemies.Remove(enemy);

        int reward = Mathf.RoundToInt((coinsPerKillBase + coinsPerKillPerLevel * roomLevel) * CoinMult);
        if (GameDataManager.Instance != null) GameDataManager.Instance.AddCoins(reward);
        GameplayEvents.RaiseEnemyKilled((int)enemy.GetEnemyType());
        if (_bossRoom) GameplayEvents.RaiseBossKilled();

        Debug.Log($"[RoomManager] +{reward} монет. Осталось врагов: {_aliveEnemies.Count}");

        if (_aliveEnemies.Count == 0)
            ClearRoom();
    }

    private void ClearRoom()
    {
        int clearBonus = Mathf.RoundToInt((roomClearBase + roomClearPerLevel * roomLevel) * CoinMult);
        if (GameDataManager.Instance != null) GameDataManager.Instance.AddCoins(clearBonus);
        GameplayEvents.RaiseRoomCleared(roomLevel);

        if (!_playerTookDamage)
            GameplayEvents.RaiseRoomNoDamageCleared();

        if (_stats != null) _stats.OnRoomCleared();

        Debug.Log($"[RoomManager] Комната зачищена! +{clearBonus} бонус");
        StartCoroutine(ClearedSequence());
    }

    private IEnumerator ClearedSequence()
    {
        bool lastRoom = roomLevel >= roomsPerRun;

        ShowBanner(lastRoom ? "ЗАБЕГ ПРОЙДЕН!" : "ЗАЧИЩЕНО!");
        yield return new WaitForSecondsRealtime(bannerTime);
        if (roomClearedBanner != null) roomClearedBanner.SetActive(false);

        if (lastRoom)
        {
            GameplayEvents.RaiseRunWon();
            yield break;
        }

        if (talentManager != null) talentManager.ShowSelection(NextRoom);
        else NextRoom();
    }

    private void NextRoom()
    {
        roomLevel++;

        if (playerStartPoint != null && _player != null)
        {
            _player.position = playerStartPoint.position;
            var rb = _player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }

        BeginRoom();
    }

    private void ShowBanner(string text)
    {
        if (roomClearedBanner == null) BuildPlaceholderBanner();
        if (roomClearedText != null) roomClearedText.text = text;
        if (roomClearedBanner != null) roomClearedBanner.SetActive(true);
    }

    private void BuildPlaceholderBanner()
    {
        var canvas = PlaceholderUI.CreateCanvas("BannerCanvas (заглушка)", transform, 300);
        roomClearedText = PlaceholderUI.CreateText(canvas.transform, "Banner", "", 130f, placeholderFont,
            TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.3f));
        PlaceholderUI.Stretch(roomClearedText.rectTransform, new Vector2(0f, 0.4f), new Vector2(1f, 0.7f), 20f);
        roomClearedBanner = roomClearedText.gameObject;
    }
}
