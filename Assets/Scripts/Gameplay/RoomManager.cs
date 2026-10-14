using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [Header("Настройки комнаты")]
    [SerializeField] private int roomLevel = 1;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private List<Transform> spawnPoints;

    [Header("Награды")]
    [SerializeField] private int coinsPerKillBase = 10;
    [SerializeField] private int coinsPerKillPerLevel = 2;
    [SerializeField] private int roomClearBase = 20;
    [SerializeField] private int roomClearPerLevel = 10;

    private readonly List<EnemyController> _aliveEnemies = new List<EnemyController>();
    private bool _roomStarted;
    private bool _playerTookDamage;
    private PlayerHealth _playerHealth;

    public void StartRoom(Transform player)
    {
        if (_roomStarted) return;
        _roomStarted = true;

        _playerTookDamage = false;

        if (_playerHealth != null) _playerHealth.OnDamaged -= OnPlayerDamaged;
        _playerHealth = player.GetComponent<PlayerHealth>();
        if (_playerHealth != null) _playerHealth.OnDamaged += OnPlayerDamaged;

        _aliveEnemies.Clear();

        for (int i = 0; i < spawnPoints.Count; i++)
        {
            var enemy = SpawnEnemy(spawnPoints[i].position, player);
            if (enemy != null) _aliveEnemies.Add(enemy);
        }

        Debug.Log($"[RoomManager] Комната {roomLevel}: заспавнено {_aliveEnemies.Count} врагов");
    }

    private void OnPlayerDamaged()
    {
        _playerTookDamage = true;
    }

    private EnemyController SpawnEnemy(Vector3 pos, Transform player)
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("enemyPrefab не назначен в RoomManager!");
            return null;
        }

        var go = Instantiate(enemyPrefab, pos, Quaternion.identity);
        var controller = go.GetComponent<EnemyController>();
        if (controller == null)
        {
            Debug.LogError("У префаба нет EnemyController!");
            Destroy(go);
            return null;
        }

        controller.SetPlayer(player);
        controller.SetEnemyType(EnemyController.EnemyType.Passive);
        controller.OnDeath += HandleEnemyDeath;
        return controller;
    }

    private void HandleEnemyDeath(EnemyController enemy)
    {
        enemy.OnDeath -= HandleEnemyDeath;
        _aliveEnemies.Remove(enemy);

        int reward = coinsPerKillBase + coinsPerKillPerLevel * roomLevel;
        GameDataManager.Instance.AddCoins(reward);
        GameplayEvents.RaiseEnemyKilled((int)enemy.GetEnemyType());

        Debug.Log($"[RoomManager] +{reward} монет. Осталось врагов: {_aliveEnemies.Count}");

        if (_aliveEnemies.Count == 0)
            ClearRoom();
    }

    private void ClearRoom()
    {
        int clearBonus = roomClearBase + roomClearPerLevel * roomLevel;
        GameDataManager.Instance.AddCoins(clearBonus);
        GameplayEvents.RaiseRoomCleared(roomLevel);

        if (!_playerTookDamage)
            GameplayEvents.RaiseRoomNoDamageCleared();

        if (_playerHealth != null)
        {
            _playerHealth.OnDamaged -= OnPlayerDamaged;
            _playerHealth = null;
        }

        Debug.Log($"[RoomManager] Комната зачищена! +{clearBonus} бонус");
    }
}