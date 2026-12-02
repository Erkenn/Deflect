using System;

public static class GameplayEvents
{
    public static event Action<int> EnemyKilled;
    public static event Action SuccessfulParry;
    public static event Action SuccessfulDodge;
    public static event Action<int> CoinsCollected;
    public static event Action<int> CoinsSpent;
    public static event Action<int> RoomCleared;
    public static event Action RoomNoDamageCleared;
    public static event Action BossKilled;
    public static event Action PlayerDied;
    public static event Action RunCompleted;
    public static event Action RunWon;
    public static event Action SkinPurchased;

    public static void RaiseEnemyKilled(int enemyType) => EnemyKilled?.Invoke(enemyType);
    public static void RaiseSuccessfulParry() => SuccessfulParry?.Invoke();
    public static void RaiseSuccessfulDodge() => SuccessfulDodge?.Invoke();
    public static void RaiseCoinsCollected(int amount) => CoinsCollected?.Invoke(amount);
    public static void RaiseCoinsSpent(int amount) => CoinsSpent?.Invoke(amount);
    public static void RaiseRoomCleared(int roomLevel) => RoomCleared?.Invoke(roomLevel);
    public static void RaiseRoomNoDamageCleared() => RoomNoDamageCleared?.Invoke();
    public static void RaiseBossKilled() => BossKilled?.Invoke();
    public static void RaisePlayerDied() => PlayerDied?.Invoke();
    public static void RaiseRunCompleted() => RunCompleted?.Invoke();
    public static void RaiseRunWon() => RunWon?.Invoke();
    public static void RaiseSkinPurchased() => SkinPurchased?.Invoke();
}
